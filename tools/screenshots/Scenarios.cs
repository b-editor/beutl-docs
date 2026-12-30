using System.Diagnostics;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Beutl.Api.Services;
using Beutl.Controls;
using Beutl.Controls.Curves;
using Beutl.Editor.Components.ColorScopesTab.Views.Scopes;
using Beutl.Editor.Components.DockLayoutTab;
using Beutl.Editor.Components.Helpers;
using Beutl.Editor.Components.TimelineTab.Views;
using Beutl.Extensibility;
using Beutl.Extensions.FFmpeg.Decoding;
using Beutl.Language;
using Beutl.Pages.SettingsPages;
using Beutl.Services;
using Beutl.Services.StartupTasks;
using Beutl.Testing.Headless;
using Beutl.ViewModels;
using Beutl.ViewModels.Dialogs;
using Beutl.ViewModels.SettingsPages;
using Beutl.Views;
using Beutl.Views.Dialogs;
using FluentAvalonia.UI.Controls;
using SkiaSharp;

namespace Beutl.Docs.Screenshots;

internal static class Scenarios
{
    // Scenarios by what they show. The ones that are not in a group are in Render below and in EditorScreenshots.
    private static readonly IReadOnlyDictionary<string, Func<string, Task>>[] s_groups =
    [
        ToolTabScreenshots.All,
        TimelineScreenshots.All,
        PreviewScreenshots.All,
        PropertyScreenshots.All,
        SettingsScreenshots.All,
        LibrarySamples.All
    ];

    public static async Task Render(string id, string output)
    {
        switch (id)
        {
            case "create-project-menu":
                using (var model = ScreenshotApp.Instance.CreateMainViewModel())
                {
                    foreach (var extension in LoadPrimitiveExtensionTask.PrimitiveExtensions.OfType<ViewExtension>())
                        model.ContextCommandManager!.Register(extension);
                    AppHelper.GetContextCommandManager = () => model.ContextCommandManager;
                    var view = new MainView { DataContext = model };
                    // Tall enough for the whole File menu below the menu bar; in a shorter window the menu slides up
                    // over the bar to fit. The capture keeps the top 360 px.
                    using var host = new CaptureHost(view, 1100, 800);
                    var file = view.FindControl<Menu>("MenuBar")!.Items.OfType<MenuItem>()
                        .Single(item => Equals(item.Header, Strings.File));
                    file.IsSubMenuOpen = true;
                    Settle();
                    file.Items.OfType<MenuItem>().Single(item => Equals(item.Header, Strings.CreateNew))
                        .IsSubMenuOpen = true;
                    Settle();
                    await host.SaveAsync(output, () =>
                    {
                        double menuRight = host.Window.GetVisualDescendants().OfType<MenuItem>()
                            .Where(item => item.IsEffectivelyVisible)
                            .Select(item => CaptureHost.Bounds(item, host.Window).Right).Max();
                        return new Rect(0, 0, Math.Min(1100, Math.Max(700, menuRight + 24)), 360);
                    });
                    file.IsSubMenuOpen = false;
                    AppHelper.GetContextCommandManager = null;
                }
                break;
            case "create-project-start":
            {
                var view = new EditorHostFallback();
                using var host = new CaptureHost(view, 1100, 650);
                // Since b-editor/beutl#4095 the start screen has a Create new project button instead of a card
                // with a Project/Scene menu, so the screen is captured as it is. The crop leaves out the rail's
                // footer, whose version is a source build's placeholder.
                _ = view.FindControl<Button>("createNewButton")
                    ?? throw new InvalidOperationException("The start screen has no Create new project button.");
                Settle();
                await host.SaveAsync(output, new Rect(0, 0, 1100, 310));
                break;
            }
            case "create-project-name":
            case "create-project-options":
            {
                // Since b-editor/beutl#5054 the dialog is one page: the templates on the left, and the name, location,
                // format and dock layout on the right. It is built as the desktop's File menu builds it, with the user
                // templates and saved dock layouts of the isolated BEUTL_HOME, which has none.
                using var main = ScreenshotApp.Instance.CreateMainViewModel();
                object versionControl = DesktopInternals.Property<object>(main, "VersionControl");
                // Detect Git before the dialog does: the dialog's detection then finishes in its constructor
                // instead of overwriting the sample state below whenever the probe returns.
                await (Task)DesktopInternals.Method(versionControl.GetType(), "GetAvailabilityAsync")
                    .Invoke(versionControl, [CancellationToken.None])!;
                object templates = DesktopInternals.Method(DesktopInternals.Type("Beutl.Services.ProjectTemplateLibrary"),
                    "CreateDefault").Invoke(null, null)!;
                // Opened at a sample path, which is only displayed; screenshots never create a project there.
                using var model = DesktopInternals.Create<CreateNewProjectViewModel>(
                    DesktopInternals.Property<ProjectService>(main, "ProjectService"), versionControl,
                    ScreenshotApp.Instance.Configuration, "/home/user/Projects", templates,
                    DockLayoutPresetService.Instance.Items, null, 0d);
                await DesktopInternals.Property<Task>(model, "TemplatesLoading");
                model.Name.Value = "MyProject";
                model.IsGitAvailable.Value = true;
                model.TrackHistory.Value = true;
                var dialog = new CreateNewProject { DataContext = model, UseLayoutRounding = true };
                // The dialog takes 920 x 680, and shrinks in a window that leaves less than 24 px around it.
                using var host = new CaptureHost(new Border(), 1000, 760);
                Task<FAContentDialogResult> shown = dialog.ShowAsync(host.Window);
                try
                {
                    Settle();
                    if (id == "create-project-options")
                    {
                        // The format and the dock layout: the settings column from the size row down.
                        // Since b-editor/beutl#6574 the fields are a control of their own, which the new scene
                        // dialog shares.
                        var size = dialog.GetVisualDescendants().OfType<Control>().SingleOrDefault(part => part.Name == "SizeEditor")
                            ?? throw new InvalidOperationException("The new project dialog has no size editor.");
                        var layouts = dialog.FindControl<Control>("Layouts")
                            ?? throw new InvalidOperationException("The new project dialog has no dock layouts.");
                        await host.SaveAsync(output, () => CaptureHost.Bounds(size, host.Window)
                            .Union(CaptureHost.Bounds(layouts, host.Window))
                            .Inflate(12));
                    }
                    else
                    {
                        var background = dialog.GetVisualDescendants().OfType<Border>()
                            .Single(part => part.Name == "BackgroundElement");
                        await host.SaveAsync(output, () => CaptureHost.Bounds(background, host.Window).Inflate(12));
                    }
                }
                finally
                {
                    dialog.Hide();
                    await shown;
                }
                break;
            }
            case "view-settings":
            case "accent-color":
            {
                using var model = new ViewSettingsPageViewModel(ScreenshotApp.Instance.Configuration.ViewConfig);
                var view = new ViewSettingsPage { DataContext = model };
                // The accent row sits lower since the page gained rows above it, so its capture needs a taller window.
                using var host = new CaptureHost(view, 960, id == "accent-color" ? 900 : 760);
                if (id == "accent-color")
                {
                    var accent = view.GetVisualDescendants().OfType<OptionsDisplayItem>()
                        .Single(item => Equals(item.Header, SettingsStrings.AccentColor));
                    bool previous = model.UseCustomAccent.Value;
                    try
                    {
                        model.UseCustomAccent.Value = true;
                        accent.IsExpanded = true;
                        Settle();
                        await host.SaveAsync(output, accent);
                    }
                    finally
                    {
                        model.UseCustomAccent.Value = previous;
                    }
                }
                else
                {
                    var content = view.GetVisualDescendants().OfType<StackPanel>()
                        .First(panel => panel.Parent is ScrollViewer);
                    await host.SaveAsync(output, () => new Rect(0, 0, 960,
                        Math.Min(760, CaptureHost.Bounds(content.Children[^1], host.Window).Bottom + 24)));
                }
                break;
            }
            case "editor-settings":
            case "frame-cache":
            case "node-cache":
            case "gpu-settings":
            case "proxy-settings":
            case "property-editor":
            {
                // Since b-editor/beutl#4664 the caches are on the Performance page, and the Editor page's Timeline
                // section holds the rows its Editor section had.
                var configuration = ScreenshotApp.Instance.Configuration;
                // The default folder is in the isolated BEUTL_HOME of this run.
                using var proxies = SampleProject.Set(configuration.ProxyStoreConfig.StoreRootPath, "/home/user/.beutl/proxies");
                bool performance = id is "frame-cache" or "node-cache" or "gpu-settings" or "proxy-settings";
                using IDisposable model = performance
                    ? new PerformanceSettingsPageViewModel(configuration)
                    : new EditorSettingsPageViewModel(configuration);
                Control view = performance
                    ? new PerformanceSettingsPage { DataContext = model }
                    : new EditorSettingsPage { DataContext = model };
                using var host = new CaptureHost(view, 960, 800);
                string header = id switch
                {
                    "frame-cache" => Strings.FrameCache,
                    "node-cache" => SettingsStrings.NodeCache,
                    "gpu-settings" => SettingsStrings.Graphics,
                    "proxy-settings" => SettingsStrings.ProxyMedia,
                    "property-editor" => SettingsStrings.PropertyEditor,
                    _ => Strings.Timeline
                };
                var title = view.GetVisualDescendants().OfType<TextBlock>()
                    .First(block => block.Text == header && block.Parent is StackPanel);
                var group = ((StackPanel)title.Parent!).Children;
                var body = group[group.IndexOf(title) + 1];
                var scroll = view.GetVisualDescendants().OfType<ScrollViewer>().First();
                Point target = title.TranslatePoint(default, scroll)!.Value;
                scroll.Offset = new Vector(0, scroll.Offset.Y + target.Y - 16);
                Settle();
                await host.SaveAsync(output,
                    () => CaptureHost.Bounds(title, host.Window).Union(CaptureHost.Bounds(body, host.Window)));
                break;
            }
            case "font-settings-linux":
            case "font-settings-windows":
            {
                var config = ScreenshotApp.Instance.Configuration.FontConfig;
                config.FontDirectories.Clear();
                foreach (string path in id == "font-settings-linux"
                    ? new[] { "/usr/share/fonts", "/home/user/.local/share/fonts" }
                    : new[] { @"C:\Windows\Fonts", @"C:\Users\User\AppData\Local\Microsoft\Windows\Fonts" })
                    config.FontDirectories.Add(path);
                using var model = new FontSettingsPageViewModel(config);
                using var host = new CaptureHost(new FontSettingsPage { DataContext = model }, 960, 220);
                await host.SaveAsync(output);
                break;
            }
            case "extension-settings":
            case "decoder-priority":
            case "ffmpeg-decoder":
            {
                var app = ScreenshotApp.Instance;
                var provider = new ExtensionProvider(app.Configuration.ExtensionConfig, app.Notifications);
                var ffmpeg = new FFmpegDecodingExtension();
                Extension[] extensions = [.. LoadPrimitiveExtensionTask.PrimitiveExtensions, ffmpeg];
                DesktopInternals.Method(typeof(ExtensionProvider), "AddExtensions").Invoke(provider, [0, extensions]);
                // Settings and supported extensions do not require starting an FFmpeg worker.
                if (!app.Decoders.EnumerateDecoder().Any(info => info is FFmpegDecoderInfo))
                    app.Decoders.Register(ffmpeg.GetDecoderInfo());
                Action cleanup;
                Control view;
                if (id == "decoder-priority")
                {
                    var context = new DecoderPriorityPageViewModel(app.Configuration.ExtensionConfig, app.Decoders);
                    cleanup = context.Dispose;
                    view = new DecoderPriorityPage { DataContext = context };
                }
                else if (id == "ffmpeg-decoder")
                {
                    var context = new AnExtensionSettingsPageViewModel(ffmpeg, provider, app.Services);
                    cleanup = () =>
                    {
                        context.NavigateParent.Dispose();
                        foreach (var property in context.Properties.OfType<IDisposable>())
                            property.Dispose();
                    };
                    view = new AnExtensionSettingsPage { DataContext = context };
                }
                else
                {
                    var context = new ExtensionsSettingsPageViewModel(provider, app.Services);
                    cleanup = context.Dispose;
                    view = new ExtensionsSettingsPage { DataContext = context };
                }
                try
                {
                    using var host = new CaptureHost(view, 960, 680);
                    if (id == "extension-settings")
                    {
                        view.GetVisualDescendants().OfType<OptionsDisplayItem>()
                            .Single(item => Equals(item.Header, SettingsStrings.ExtensionsSettings)).IsExpanded = true;
                        Settle();
                    }
                    await host.SaveContentAsync(output, view);
                }
                finally
                {
                    cleanup();
                }
                break;
            }
            default:
                await (s_groups.FirstOrDefault(group => group.ContainsKey(id)) is { } scenarios
                    ? scenarios[id](output)
                    : EditorScreenshots.Render(id, output));
                break;
        }
    }

    internal static void Settle()
    {
        // Fixed render ticks, with Fluent animations disabled, avoid wall-clock timing races.
        HeadlessTestHelpers.Settle(3);
        HeadlessTestHelpers.Render(3);
    }

    internal static void DisableWindowAnimations(Window window)
    {
        // Settings cards use a CrossFade and animated chevrons independently of FAUISettings.
        // Apply this before state changes and again for controls created by expanded content.
        foreach (var control in window.GetVisualDescendants().OfType<Control>())
        {
            control.Transitions = null;
            if (control is OptionsDisplayItem item)
                item.ContentTransition = null;
        }
    }

    internal sealed class CaptureHost : IDisposable
    {
        public Window Window { get; }

        public CaptureHost(Control content, int width, int height)
        {
            Window = new Window
            {
                Width = width,
                Height = height,
                WindowDecorations = WindowDecorations.None,
                Content = content
            };
            ScreenshotApp.Instance.SetHostServices(Window);
            Window.SetRenderScaling(1);
            Window.Show();
            Settle();
            DisableAnimations();
        }

        public static Rect Bounds(Control control, Window window) => new(
            control.TranslatePoint(default, window) ?? throw new InvalidOperationException("Detached screenshot target."),
            control.Bounds.Size);

        public Task SaveAsync(string output, Control target) => SaveAsync(output, () => Bounds(target, Window));

        public Task SaveAsync(string output, Rect? crop = null) => SaveAsync(output, () => crop);

        public Task SaveContentAsync(string output, Control view) => SaveAsync(output, () =>
        {
            double bottom = view.GetVisualDescendants().OfType<TextBlock>()
                .Where(block => block.IsEffectivelyVisible && !string.IsNullOrWhiteSpace(block.Text))
                .Select(block => Bounds(block, Window).Bottom).Max();
            return new Rect(0, 0, Window.ClientSize.Width, Math.Min(Window.ClientSize.Height, bottom + 32));
        });

        // The crop is measured once the motion has ended: Bounds follows render transforms, which a motion moves.
        public async Task SaveAsync(string output, Func<Rect?> crop)
        {
            await SettleMotionAsync();
            Save(output, crop());
        }

        // Previews, thumbnails, waveforms and scopes are drawn on other threads. Waits until all of them are there and
        // the window stops changing.
        public async Task WaitUntilStableAsync()
        {
            byte[]? previous = null;
            int unchanged = 0;
            // A software renderer takes seconds for the first thumbnail of some effects.
            for (var elapsed = Stopwatch.StartNew(); elapsed.Elapsed < TimeSpan.FromMinutes(2); await Task.Delay(100))
            {
                DisableAnimations();
                Settle();
                byte[] pixels = HeadlessTestHelpers.CaptureFramePixels(Window).Pixels;
                unchanged = previous != null && pixels.AsSpan().SequenceEqual(previous) && !IsDrawing() ? unchanged + 1 : 0;
                if (unchanged == 8) return;
                previous = pixels;
            }
            throw new TimeoutException("The window did not stop changing.");
        }

        private bool IsDrawing() => Window.GetVisualDescendants().OfType<Control>().Where(control => control.IsEffectivelyVisible).Any(control => control switch
        {
            PlayerView { DataContext: PlayerViewModel player } => DesktopInternals.IsRenderingPreview(player),
            ScopeControlBase scope => DesktopInternals.Field<SemaphoreSlim>(scope, "_renderLock").CurrentCount == 0,
            // The histogram behind the curves.
            CurveEditor { VisualizationRenderer: { } histogram } => DesktopInternals.Field<bool>(histogram, "_isCounting"),
            // Only the ones on screen load their picture.
            AnimatedThumbnail thumbnail => thumbnail.Source is { Still: null } && DesktopInternals.Property<bool>(thumbnail, "IsOnScreen"),
            // The pictures and the waveform of an element on the timeline, which come in parts.
            TimelineMediaControl media => DesktopInternals.Method(media.GetType(), "ComputeVisibleRangeCore").Invoke(media, null) is (int start, int end)
                && start <= end && ((List<int>)DesktopInternals.Method(media.GetType(), "GetMissingIndices").Invoke(media, [start, end])!).Count > 0,
            _ => false
        });

        // Shows a sample path wherever the window names a file of the sample project, which is in the temporary folder
        // of this run.
        public void ShowSamplePaths(string projectFolder)
        {
            foreach (var control in Window.GetVisualDescendants())
            {
                if (control is TextBox { Text: { } path } box && path.StartsWith(projectFolder, StringComparison.Ordinal))
                    box.Text = Sample(path);
                else if (control is TextBlock { Text: { } text } block && text.StartsWith(projectFolder, StringComparison.Ordinal))
                    block.Text = Sample(text);
            }
            Settle();

            // An element's file is named after its ID, which is new in every run.
            string Sample(string path) => "/home/user/Videos/Storyboard" + Regex.Replace(path[projectFolder.Length..].Replace('\\', '/'),
                "[0-9a-f]{32}", "0123456789abcdef0123456789abcdef");
        }

        // Takes the pointer off the control clicked last, which would show as hovered and with its tooltip.
        public void MovePointerAway()
        {
            Window.MouseMove(new Point(Window.ClientSize.Width - 1, Window.ClientSize.Height - 1));
            Settle();
        }

        // Beutl's UI motion (UiMotion, ImplicitMotion, RevealMotion; 250 ms at most) and FluentAvalonia's dialog fade
        // follow the render clock, which keeps real time with Fluent's animations off: ticks forced back to back cover
        // a few milliseconds of it. The dispatcher runs its frame timers while it waits, so wait in real time.
        private async Task SettleMotionAsync()
        {
            DisableAnimations();
            Settle();
            await Task.Delay(TimeSpan.FromSeconds(1));
            Settle();
        }

        private void Save(string output, Rect? crop)
        {
            DisableAnimations();
            Settle();
            using var frame = Window.CaptureRenderedFrame()
                ?? throw new InvalidOperationException("The window did not render a frame.");
            using var stream = new MemoryStream();
            frame.Save(stream, new Avalonia.Media.Imaging.PngBitmapEncoderOptions());
            stream.Position = 0;
            using var bitmap = SKBitmap.Decode(stream);
            using var result = new SKBitmap();
            Rect rect = crop ?? new Rect(0, 0, bitmap.Width, bitmap.Height);
            if (rect.Width <= 0 || rect.Height <= 0 || rect.X < -1 || rect.Y < -1
                || rect.Right > bitmap.Width + 1 || rect.Bottom > bitmap.Height + 1)
                throw new InvalidOperationException($"Screenshot target is clipped: {rect} in {bitmap.Width}x{bitmap.Height}");
            var pixels = new SKRectI(Math.Max(0, (int)Math.Floor(rect.X)), Math.Max(0, (int)Math.Floor(rect.Y)),
                Math.Min(bitmap.Width, (int)Math.Ceiling(rect.Right)), Math.Min(bitmap.Height, (int)Math.Ceiling(rect.Bottom)));
            if (!bitmap.ExtractSubset(result, pixels))
                throw new InvalidOperationException("Could not crop the screenshot.");
            if (result.Pixels.Distinct().Take(2).Count() < 2)
                throw new InvalidOperationException("The screenshot is blank.");
            Directory.CreateDirectory(Path.GetDirectoryName(output)!);
            using var encoded = result.Encode(SKEncodedImageFormat.Png, 100);
            using var file = File.Create(output);
            encoded.SaveTo(file);
        }

        private void DisableAnimations() => DisableWindowAnimations(Window);

        public void Dispose()
        {
            Window.Close();
            Window.Content = null;
            Dispatcher.UIThread.RunJobs();
        }
    }
}
