using System.Diagnostics;
using System.Reflection;
using System.Text;
using System.Text.Json.Nodes;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.VisualTree;
using Beutl.Api.Services;
using Beutl.Controls.PropertyEditors;
using Beutl.Editor;
using Beutl.Editor.Components.DockLayoutTab;
using Beutl.Editor.Components.DockLayoutTab.ViewModels;
using Beutl.Editor.Components.ElementPropertyTab.ViewModels;
using Beutl.Editor.Components.FileBrowserTab;
using Beutl.Editor.Components.FileBrowserTab.ViewModels;
using Beutl.Editor.Components.HistoryTab;
using Beutl.Editor.Components.MissingMediaTab;
using Beutl.Editor.Components.MissingMediaTab.ViewModels;
using Beutl.Editor.Components.OutputTab;
using Beutl.Editor.Components.PathEditorTab;
using Beutl.Editor.Components.PathEditorTab.ViewModels;
using Beutl.Editor.Components.PropertyEditors.Services;
using Beutl.Editor.Components.ProxiesTab.ViewModels;
using Beutl.Editor.Components.ProxiesTab.Views;
using Beutl.Editor.Components.Scene3DTab;
using Beutl.Editor.Components.SilenceSplitTab;
using Beutl.Editor.Components.SilenceSplitTab.ViewModels;
using Beutl.Editor.Components.TerminalTab.Views;
using Beutl.Editor.Components.TransitionTab;
using Beutl.Editor.Components.TransitionTab.ViewModels;
using Beutl.Editor.Components.UndisplayableDataTab;
using Beutl.Editor.Components.VersionControlTab;
using Beutl.Editor.Components.WebBrowserTab;
using Beutl.Editor.Services;
using Beutl.Extensibility;
using Beutl.Extensions.FFmpeg.Encoding;
using Beutl.Graphics;
using Beutl.Graphics.Effects;
using Beutl.Graphics.Shapes;
using Beutl.Graphics.Transitions;
using Beutl.Graphics3D;
using Beutl.Graphics3D.Lighting;
using Beutl.Graphics3D.Primitives;
using Beutl.Graphics3D.Skyboxes;
using Beutl.Language;
using Beutl.Media;
using Beutl.Media.Decoding;
using Beutl.Media.Proxy;
using Beutl.Media.Source;
using Beutl.ProjectSystem;
using Beutl.Services.PrimitiveImpls;
using Beutl.Testing.Headless;
using Beutl.ViewModels;
using Beutl.ViewModels.Tools;
using QRCoder;
using Reactive.Bindings;
using RoyalTerminal.Avalonia.Controls;
using static Beutl.Docs.Screenshots.SampleProject;
using static Beutl.Docs.Screenshots.Scenarios;
using PixelSize = Beutl.Media.PixelSize;
using Rect = Avalonia.Rect;
using TextBlock = Beutl.Graphics.Shapes.TextBlock;

namespace Beutl.Docs.Screenshots;

internal static partial class ToolTabScreenshots
{
    private static async Task History(string output)
    {
        await using var project = await SampleProject.Create();
        var history = project.Editor.HistoryManager;
        history.Commit();
        history.Clear();
        var picture = await project.AddPictureAsync("Lake.png", SamplePicture.Lake, 0, 6, 0);
        var title = await project.AddTitleAsync(1, 4, 1);
        var attributes = project.Service<IElementAttributeService>();
        attributes.SetName(picture, Text("Opening", "オープニング"));
        title.Start.Value = MediaTime.FromSeconds(1.5);
        history.Commit(CommandNames.MoveElement);
        attributes.SetAccentColor(title, Colors.Orange);
        project.Scene.Markers.Add(new SceneMarker(MediaTime.FromSeconds(1.5), "Title"));
        history.Commit(CommandNames.AddMarker);
        // The steps after the current one show dimmed, as the ones to redo.
        history.Undo();
        history.Undo();
        Settle();
        // The entries hold the time of day they were made at, which differs in every run.
        var time = new DateTime(2026, 1, 1, 14, 20, 5);
        FieldInfo timestamp = typeof(HistoryEntry).GetField("<Timestamp>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("Desktop history entries changed.");
        foreach (HistoryEntry entry in history.GetEntriesSnapshot())
        {
            timestamp.SetValue(entry, time);
            time = time.AddSeconds(17);
        }
        await Capture(project.Editor, HistoryTabExtension.Instance, 420, 340, output);
    }

    private static async Task DockLayout(string output)
    {
        await using var project = await SampleProject.Create();
        var service = DockLayoutPresetService.Instance;
        string[] names = [Text("Rough cut", "粗編集"), Text("Color", "カラー調整"), Text("Sound", "音声編集")];
        try
        {
            foreach (string name in names) service.Save(name, new JsonObject());
            await Capture(project.Editor, DockLayoutTabExtension.Instance, 420, 340, output, (context, _, _) =>
            {
                var model = (DockLayoutViewModel)context;
                model.SelectedItem.Value = model.Items[0];
                Settle();
                return Task.CompletedTask;
            });
        }
        finally
        {
            foreach (var item in service.Items.ToArray()) service.Remove(item);
        }
    }

    private static async Task FileBrowser(bool openFolder, string output)
    {
        await using var project = await SampleProject.Create();
        string media = project.MediaFolder;
        SampleMedia.WriteVideo(media, "Lake.mp4", SamplePicture.Lake, 12);
        SampleMedia.WriteVideo(media, "City.mp4", SamplePicture.City, 9);
        SampleMedia.WritePicture(media, "Meadow.png", SamplePicture.Meadow);
        SampleMedia.WriteMusic(media, "Music.wav", 2);
        SampleMedia.WriteNarration(media, "Narration.wav", 2);
        Directory.CreateDirectory(Path.Combine(media, "fonts"));
        await Capture(project.Editor, FileBrowserTabExtension.Instance, 560, openFolder ? 260 : 470, output, async (context, _, host) =>
        {
            var model = (FileBrowserTabViewModel)context;
            if (openFolder)
            {
                model.RootPath.Value = media;
                await HeadlessTestHelpers.WaitUntilAsync(() => model.Items.Count == 6, message: "The folder was not listed.");
                await host.WaitUntilStableAsync();
                // The path ends in the temporary folders of this run, one of which is named after a new ID each time.
                var crumb = host.Window.GetVisualDescendants().OfType<Avalonia.Controls.TextBlock>()
                    .SingleOrDefault(text => Guid.TryParseExact(text.Text, "N", out var id))
                    ?? throw new InvalidOperationException("The path of the folder does not show the sample's folder.");
                crumb.Text = "Videos";
                host.Window.GetVisualDescendants().OfType<Avalonia.Controls.TextBlock>().Single(text => text.Text == "samples").Text = "user";
            }
            else
            {
                await HeadlessTestHelpers.WaitUntilAsync(() => model.MediaFileItems.Count == 5, message: "The media files were not found.");
                // They are listed in the order the file system gives, which differs between computers.
                await host.WaitUntilStableAsync();
                foreach (var (item, index) in model.MediaFileItems.OrderBy(file => file.Name.Value, StringComparer.Ordinal).Select((item, index) => (item, index)).ToArray())
                    model.MediaFileItems.Move(model.MediaFileItems.IndexOf(item), index);
            }
        });
    }

    // The favorites and the locations of this device, which is the other page of the file tab.
    private static async Task FileBrowserPlaces(string output)
    {
        await using var project = await SampleProject.Create();
        await Capture(project.Editor, FileBrowserTabExtension.Instance, 560, 470, output, (context, _, _) =>
        {
            DesktopInternals.Property<IReactiveProperty<bool>>(context, "ShowsPlaces").Value = true;
            Settle();
            return Task.CompletedTask;
        });
    }

    // The panel that the export button of the title bar opens. The image keeps the name it had as the Export tab.
    private static Task ExportPage(string output) => ExportPanel(output, async (panel, _) =>
    {
        object thumbnail = DesktopInternals.Property<object>(panel, "Thumbnail");
        var picture = DesktopInternals.Property<object>(thumbnail, "Image");
        await HeadlessTestHelpers.WaitUntilAsync(() => picture.GetType().GetProperty("Value")!.GetValue(picture) != null,
            TimeSpan.FromSeconds(30), "The export panel did not draw its picture.");
    });

    // The queue of the panel with three entries. An export needs FFmpeg, so the running one is only set to look so.
    private static Task ExportQueue(bool running, string output) => ExportPanel(output, async (panel, checking) =>
    {
        foreach (string purpose in (string[])["Mp4", "YouTube", "X"])
        {
            object choice = DesktopInternals.Property<System.Collections.IEnumerable>(panel, "Purposes").Cast<object>()
                .Single(item => DesktopInternals.Property<object>(item, "Purpose").ToString() == purpose);
            DesktopInternals.Method(choice.GetType(), "Select").Invoke(choice, null);
            await checking();
            DesktopInternals.Method(panel.GetType(), "AddToQueue").Invoke(panel, null);
            Settle();
        }

        object[] jobs = DesktopInternals.Property<System.Collections.IEnumerable>(panel, "ActiveJobs").Cast<object>().ToArray();
        if (jobs.Length != 3) throw new InvalidOperationException($"The export queue has {jobs.Length} entries.");
        if (!running) return;

        Type state = DesktopInternals.Type("Beutl.ViewModels.Export.ExportJobState");
        for (int i = 0; i < jobs.Length; i++)
            DesktopInternals.Method(jobs[i].GetType(), "Update").Invoke(jobs[i], [Enum.Parse(state, i == 0 ? "Running" : "Waiting")]);

        Assembly components = typeof(Beutl.Editor.Components.OutputTab.OutputService).Assembly;
        object progress = DesktopInternals.Create(DesktopInternals.Type(components, "Beutl.Editor.Components.OutputTab.OutputProgress"),
            Enum.Parse(DesktopInternals.Type(components, "Beutl.Editor.Components.OutputTab.OutputStage"), "Running"),
            0.42, TimeSpan.FromSeconds(16), null);
        DesktopInternals.Method(jobs[0].GetType(), "Show").Invoke(jobs[0], [progress]);
        DesktopInternals.Property<IReactiveProperty<bool>>(panel, "IsQueueRunning").Value = true;

        Type format = DesktopInternals.Type(components, "Beutl.Editor.Components.OutputTab.ExportFormat");
        object time = DesktopInternals.Method(format, "Time").Invoke(null, [TimeSpan.FromSeconds(52)])!;
        object about = DesktopInternals.Method(format, "About").Invoke(null, [time])!;
        var remaining = (string)DesktopInternals.Type(typeof(Strings).Assembly, "Beutl.Language.ExportStrings")
            .GetProperty("Remaining", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!;
        DesktopInternals.Property<IReactiveProperty<string>>(panel, "QueueText").Value = string.Format(remaining, about);
    });

    private static async Task ExportPanel(string output, Func<object, Func<Task>, Task> prepare)
    {
        await using var project = await SampleProject.Create();
        AddEncoder(project);
        // An empty scene cannot be exported.
        await project.AddPictureAsync("Lake.png", SamplePicture.Lake, 0, project.Scene.Duration.Value.ToSeconds(), 0);
        project.Editor.HistoryManager.Commit();
        object panel = DesktopInternals.Property<object>(project.Editor, "ExportPanel");
        Task Checking() => DesktopInternals.Property<Task>(panel, "Checking");
        DesktopInternals.Method(panel.GetType(), "Toggle").Invoke(panel, null);
        // A folder of this run stands for the one of the computer that renders it. The panel shows only its name.
        string folder = Path.Combine(project.ProjectFolder, "Videos");
        Directory.CreateDirectory(folder);
        DesktopInternals.Method(panel.GetType(), "SetFolder").Invoke(panel, [folder]);
        await Checking();

        var view = (Control)DesktopInternals.Create(DesktopInternals.Type("Beutl.Views.Export.ExportPanelView"));
        view.DataContext = panel;
        view.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center;
        view.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top;
        view.Margin = new Avalonia.Thickness(16);
        using var host = new CaptureHost(view, 452, 900);
        await prepare(panel, Checking);
        await Checking();
        host.MovePointerAway();
        await host.WaitUntilStableAsync();
        await host.SaveAsync(output, () => CaptureHost.Bounds(view, host.Window).Inflate(16));
        view.DataContext = null;
    }

    // The FFmpeg encoder comes from an extension that the desktop adds at startup. Its settings need no FFmpeg.
    private static FFmpegControlledEncodingExtension AddEncoder(SampleProject project)
    {
        var encoder = new FFmpegControlledEncodingExtension();
        var provider = DesktopInternals.Property<ExtensionProvider>(project.Main, "ExtensionProvider");
        DesktopInternals.Method(typeof(ExtensionProvider), "AddExtensions").Invoke(provider, [1, new Extension[] { encoder }]);
        return encoder;
    }

    private static async Task PathEditor(string output)
    {
        await using var project = await SampleProject.Create();
        var shape = new GeometryShape();
        var geometry = PathGeometry.Parse("M 60 210 C 60 90 190 40 250 130 C 300 30 460 60 440 200 C 425 300 320 340 250 400 C 180 340 60 310 60 210 Z");
        shape.Data.Value = geometry;
        shape.Fill.Value = new SolidColorBrush(0xFF2563EB);
        var element = await project.AddObjectAsync(shape, Text("Heart", "ハート"), 0, 6, 0);
        project.Select(element);
        using var properties = new ElementPropertyTabViewModel(project.Editor);
        properties.Element.Value = element;
        Settle();
        var editor = properties.Items.SelectMany(item => item.Properties).OfType<IGeometryEditorContext>().Single();
        editor.ExpandForEditing();
        Settle();
        var figure = editor.FindPathFigureContext(geometry.Figures[0])
            ?? throw new InvalidOperationException("The path has no editor.");
        await Capture(project.Editor, PathEditorTabExtension.Instance, 900, 520, output, async (context, view, host) =>
        {
            var model = (PathEditorTabViewModel)context;
            model.StartOrFinishEdit(figure);
            Settle();
            // The geometry is made on the render thread, and the outline is drawn after the next preview.
            await HeadlessTestHelpers.WaitUntilAsync(() => model.GeometryResource.Value != null, message: "The path has no geometry.");
            await project.RenderPreviewAsync(1);
            var outline = view.FindControl<Avalonia.Controls.Shapes.Path>("path")!;
            await HeadlessTestHelpers.WaitUntilAsync(() => outline.Data != null, message: "The outline of the path was not drawn.");
            var fit = view.GetVisualDescendants().OfType<Button>()
                .Single(button => Equals(Avalonia.Automation.AutomationProperties.GetName(button), Strings.PathEditor_Fit));
            HeadlessTestHelpers.Click(fit);
            host.MovePointerAway();
            model.SelectedOperation.Value = geometry.Figures[0].Segments[1];
            Settle();
        });
    }

    private static async Task Proxies(string output)
    {
        await using var project = await SampleProject.Create();
        string root = Path.Combine(project.ProjectFolder, "proxy-store");
        var store = new ProxyStore(root);
        var queue = new SampleProxyQueue();
        await Add("Lake.mp4", SamplePicture.Lake, 0, ProxyState.Ready);
        await Add("City.mp4", SamplePicture.City, 1, ProxyState.Ready);
        await Add("Meadow.mov", SamplePicture.Meadow, 2, ProxyState.Stale);
        await Add("Interview.mov", SamplePicture.City, 3, null);
        using var model = new ProxiesTabViewModel(new EditorContextWith(project.Editor, store, queue));
        var view = new ProxiesTabView { DataContext = model };
        using var host = new CaptureHost(view, 620, 780);
        var generating = model.Clips.Single(clip => clip.FileName == "City.mp4");
        queue.Report(await queue.EnqueueAsync(generating.Source, ProxyPreset.Quarter), 0.42);
        await host.SaveAsync(output);
        view.DataContext = null;

        async Task Add(string name, SamplePicture picture, int layer, ProxyState? state)
        {
            // The tab shows the size and the time of the file.
            await project.AddVideoAsync(name, picture, 0, 6, layer, 3840, 2160, 48L * 1024 * 1024 + layer * 7_340_032);
            string path = Path.Combine(project.MediaFolder, name);
            File.SetLastWriteTime(path, new DateTime(2026, 1, 1, 10, 15 + layer, 0));
            if (state is not { } value) return;
            string relative = name + ".proxy.mp4";
            Directory.CreateDirectory(store.StoreRootPath);
            File.WriteAllBytes(Path.Combine(store.StoreRootPath, relative), new byte[6 * 1024 * 1024]);
            store.Register(new ProxyEntry(ProxyFingerprint.FromFile(path), ProxyPreset.Quarter, value, relative, 6 * 1024 * 1024,
                new PixelSize(3840, 2160), new PixelSize(960, 540), DateTime.UtcNow, DateTime.UtcNow, null));
        }
    }

    private static async Task SilenceSplit(string output)
    {
        await using var project = await SampleProject.Create(12);
        var element = await project.AddSoundAsync(SampleMedia.WriteNarration(project.MediaFolder, "Narration.wav", 12), 0, 12, 0);
        await Capture(project.Editor, SilenceSplitTabExtension.Instance, 760, 640, output, async (context, _, _) =>
        {
            var model = (SilenceSplitTabViewModel)context;
            model.Show(element);
            var analysis = model.Analysis.Value ?? throw new InvalidOperationException("The sound was not analyzed.");
            await HeadlessTestHelpers.WaitUntilAsync(() => !analysis.IsBusy.Value, TimeSpan.FromSeconds(30), "The analysis did not finish.");
        });
    }

    // Shows the terminal with sample output instead of starting the shell of the computer that renders it.
    private static async Task Terminal(string output)
    {
        using var view = new TerminalTabView();
        using var host = new CaptureHost(view, 760, 260);
        string prompt = "\u001b[36m~/Videos/Storyboard\u001b[0m $ ";
        string[] lines =
        [
            prompt + "ls",
            "Storyboard  Storyboard.bep  resources",
            prompt + "git log --oneline -3",
            "\u001b[33m3f2a91c\u001b[0m Fade the title in",
            "\u001b[33mb81d0e4\u001b[0m Trim the lake clip",
            "\u001b[33m90c7d52\u001b[0m Create the project",
            prompt + "ffprobe -hide_banner resources/Lake.mp4",
            "Input #0, mov,mp4,m4a,3gp,3g2,mj2, from 'resources/Lake.mp4':",
            "  Duration: 00:00:12.00, start: 0.000000, bitrate: 7948 kb/s",
            "  Stream #0:0: Video: h264 (High), yuv420p(tv, bt709), 1280x720, 30 fps",
            prompt
        ];
        view.FindControl<TerminalControl>("Terminal")!.WriteOutput(Encoding.UTF8.GetBytes(string.Join("\r\n", lines)));
        await host.SaveAsync(output);
    }

    private static async Task TransitionTab(string output)
    {
        await using var project = await SampleProject.Create();
        await project.AddVideoAsync("Lake.mp4", SamplePicture.Lake, 0, 4, 0);
        var incoming = await project.AddVideoAsync("Meadow.mp4", SamplePicture.Meadow, 4, 4, 0);
        project.Service<IElementAttributeService>().ApplyTransition(incoming, ElementEdge.Start, typeof(WipeTransition));
        await project.RenderPreviewAsync(4);
        await Capture(project.Editor, TransitionTabExtension.Instance, 480, 400, output, (context, _, _) =>
        {
            ((TransitionTabViewModel)context).Show(incoming, ElementEdge.Start);
            Settle();
            return Task.CompletedTask;
        });
    }

    private static async Task UndisplayableData(string output)
    {
        await using var project = await SampleProject.Create();
        var title = await project.AddTitleAsync(1, 4, 1);
        var effects = (FilterEffectGroup)title.Objects.OfType<Drawable>().Single().FilterEffect.Value!;
        effects.Children.Add(new FallbackFilterEffect { Json = Missing("Beutl.Extensions.Glow", "NeonGlow", ("Radius", 24), ("Strength", 80)) });
        await project.AddObjectAsync(new FallbackDrawable { Json = Missing("Beutl.Extensions.Charts", "PieChart", ("Values", "3,5,2")) },
            Text("Chart", "グラフ"), 2, 5, 2);
        await Capture(project.Editor, UndisplayableDataTabExtension.Instance, 620, 560, output, async (_, view, host) =>
        {
            await HeadlessTestHelpers.WaitUntilAsync(() => view.GetVisualDescendants().OfType<ToggleButton>()
                .Any(toggle => toggle.Name == "DetailsToggle" && toggle.IsEffectivelyVisible), message: "No row is listed.");
            HeadlessTestHelpers.Click(view.GetVisualDescendants().OfType<ToggleButton>()
                .First(toggle => toggle.Name == "DetailsToggle" && toggle.IsEffectivelyVisible));
            host.MovePointerAway();
            host.ShowSamplePaths(project.ProjectFolder);
        });

        static JsonObject Missing(string assembly, string type, params (string Name, JsonNode Value)[] values)
        {
            var json = new JsonObject { ["$type"] = $"[{assembly}]:{type}" };
            foreach ((string name, JsonNode value) in values) json[name] = value;
            return json;
        }
    }

    private static async Task MissingMedia(string output)
    {
        await using var project = await SampleProject.Create();
        await project.AddVideoAsync("Lake.mp4", SamplePicture.Lake, 0, 5, 0);
        await project.AddPictureAsync("Logo.png", SamplePicture.Meadow, 1, 4, 1);
        await project.AddSoundAsync(SampleMedia.WriteNarration(project.MediaFolder, "Narration.wav", 5), 0, 5, 2);
        // The files moved to another folder, one of them under a new name.
        string moved = Path.Combine(project.ProjectFolder, "archive");
        Directory.CreateDirectory(moved);
        File.Move(Path.Combine(project.MediaFolder, "Lake.mp4"), Path.Combine(moved, "Lake-graded.mp4"));
        File.Move(Path.Combine(project.MediaFolder, "Logo.png"), Path.Combine(moved, "Logo.png"));
        File.Move(Path.Combine(project.MediaFolder, "Narration.wav"), Path.Combine(moved, "Narration.wav"));
        await Capture(project.Editor, MissingMediaTabExtension.Instance, 620, 560, output, async (context, _, _) =>
        {
            var model = (MissingMediaViewModel)context;
            await HeadlessTestHelpers.WaitUntilAsync(() => !model.IsBusy.Value && model.Rows.Count == 3, message: "The missing files were not listed.");
            await model.SetReplacementAsync(model.Rows.Single(row => row.Name == "Lake.mp4"), Path.Combine(moved, "Lake-graded.mp4"));
            await HeadlessTestHelpers.WaitUntilAsync(() => model.CanUseCandidates.Value, message: "No candidate was found.");
        });
    }

    // Sharing needs an account and a network, so the sample values are set where the running service would set them.
    private static async Task MobilePreview(string output)
    {
        await using var project = await SampleProject.Create();
        const string Address = "https://beutl.beditor.net/preview/sample";
        using var data = QRCodeGenerator.GenerateQrCode(Address, QRCodeGenerator.ECCLevel.M);
        using var code = new PngByteQRCode(data);
        using var image = new Avalonia.Media.Imaging.Bitmap(new MemoryStream(code.GetGraphic(6)));
        await Capture(project.Editor, MobilePreviewTabExtension.Instance, 420, 400, output, (context, _, _) =>
        {
            var model = (MobilePreviewTabViewModel)context;
            model.QrImage.Value = image;
            model.Address.Value = Address;
            model.Code.Value = "482 915";
            model.Expiry.Value = string.Format(Strings.MobilePreviewExpires, "4:32");
            model.IsSharing.Value = true;
            Settle();
            return Task.CompletedTask;
        });
    }

    private static async Task WebBrowser(string output)
    {
        await using var project = await SampleProject.Create();
        await Capture(project.Editor, WebBrowserTabExtension.Instance, 760, 380, output, (context, view, host) =>
        {
            // The renderer has no web engine, which the tab reports over the bookmarks.
            DesktopInternals.Field<IReactiveProperty<string?>>(context, "_errorMessage").Value = null;
            // Hosts that cannot exist, so that no icon is fetched.
            (string Url, string Name)[] bookmarks =
            [
                ("https://sounds.example/", Text("Sound effects", "効果音")),
                ("https://footage.example/", Text("Stock footage", "動画素材")),
                ("https://fonts.example/", Text("Fonts", "フォント"))
            ];
            foreach ((string url, string name) in bookmarks)
            {
                var add = view.FindControl<Button>("AddAnotherBookmarkButton")!;
                HeadlessTestHelpers.Click(add.IsEffectivelyVisible ? add : view.FindControl<Button>("AddBookmarkButton")!);
                view.FindControl<TextBox>("BookmarkUrlInput")!.Text = url;
                view.FindControl<TextBox>("BookmarkNameInput")!.Text = name;
                HeadlessTestHelpers.Click(view.FindControl<Button>("SaveBookmarkButton")!);
            }
            host.MovePointerAway();
            return Task.CompletedTask;
        });
    }

    private static async Task VersionControl(string output)
    {
        await using var project = await SampleProject.Create();
        string home = BeutlHomeIsolation.CurrentHome!;
        string config = Path.Combine(home, "gitconfig");
        File.WriteAllText(config, "[user]\n\tname = User\n\temail = user@example.com\n[init]\n\tdefaultBranch = main\n");
        using var environment = new EnvironmentScope(("GIT_CONFIG_GLOBAL", config), ("GIT_CONFIG_NOSYSTEM", "1"));
        var settings = ScreenshotApp.Instance.Configuration.VersionControlConfig;
        using var save = Set(settings.AutoCommitOnSave, false);
        using var close = Set(settings.AutoCommitOnClose, false);
        using var lfs = Set(settings.UseLfsWhenAvailable, false);
        object coordinator = DesktopInternals.Property<object>(DesktopInternals.Property<object>(project.Main, "VersionControl"), "Current");
        MethodInfo commit = DesktopInternals.Method(coordinator.GetType(), "CommitManualAsync");
        DateTimeOffset now = DateTimeOffset.UtcNow;
        if (!await (Task<bool>)DesktopInternals.Method(coordinator.GetType(), "InitializeCurrentProjectAsync")
                .Invoke(coordinator, [project.Scene.FindHierarchicalParent<Project>(), CancellationToken.None])!)
            throw new InvalidOperationException("Version control was not enabled.");
        SetCommitTime(now.AddDays(-2));
        var clip = await project.AddPictureAsync("Lake.png", SamplePicture.Lake, 0, 6, 0);
        await RecordAsync(Text("Add the opening shot", "オープニングの映像を追加"), now.AddDays(-1));
        var title = await project.AddTitleAsync(1, 4, 1);
        await RecordAsync(Text("Add the title", "タイトルを追加"), now.AddHours(-3));
        title.Objects.OfType<TextBlock>().Single().Size.Value = 120;
        title.Start.Value = MediaTime.FromSeconds(1.5);
        clip.Length.Value = MediaTime.FromSeconds(7);
        await RecordAsync(Text("Make the title larger", "タイトルを大きくする"), now.AddMinutes(-25));
        await Capture(project.Editor, VersionControlTabExtension.Instance, 1000, 560, output, async (_, view, host) =>
        {
            ListBox? versions = null;
            await HeadlessTestHelpers.WaitUntilAsync(() =>
            {
                versions = view.GetVisualDescendants().OfType<ListBox>().FirstOrDefault(list => list.IsEffectivelyVisible && list.ItemCount >= 4);
                return versions != null;
            }, TimeSpan.FromSeconds(30), "The versions were not listed.");
            await host.WaitUntilStableAsync();
            HeadlessTestHelpers.Click(versions!.GetVisualDescendants().OfType<ListBoxItem>().First());
            host.MovePointerAway();
        });

        async Task RecordAsync(string message, DateTimeOffset time)
        {
            project.Editor.HistoryManager.Commit();
            Settle();
            // The picture is hashed in the background, and only a save after that writes the file with the hashes. Save
            // here, so that the version that adds the picture holds the file.
            await HeadlessTestHelpers.WaitUntilAsync(() => project.Scene.MediaFingerprints.Count > 0, TimeSpan.FromSeconds(30),
                "The sample picture was not hashed.");
            if (!await project.Editor.SaveAsync() || Directory.GetFiles(project.ProjectFolder, "media-fingerprints.json", SearchOption.AllDirectories).Length != 1)
                throw new InvalidOperationException("The hash of the sample picture was not saved.");
            await (Task)commit.Invoke(coordinator, [message, CancellationToken.None])!;
            SetCommitTime(time);
        }

        // The list says how long ago each version was recorded. The desktop keeps the date variables of Git to itself.
        void SetCommitTime(DateTimeOffset time)
        {
            string date = $"{time.ToUnixTimeSeconds()} +0000";
            var amend = new ProcessStartInfo("git") { WorkingDirectory = project.ProjectFolder, RedirectStandardOutput = true, RedirectStandardError = true };
            // Names the sample repository, so that Git never looks for one in the folders above it.
            string repository = Path.Combine(project.ProjectFolder, ".git");
            foreach (string argument in new[] { "--git-dir", repository, "--work-tree", project.ProjectFolder,
                "commit", "--amend", "--no-edit", "--allow-empty", "--no-verify", "--date", date })
                amend.ArgumentList.Add(argument);
            amend.Environment["GIT_COMMITTER_DATE"] = date;
            using var process = Process.Start(amend)!;
            string errors = process.StandardError.ReadToEnd();
            process.WaitForExit();
            if (process.ExitCode != 0) throw new InvalidOperationException($"Git could not date the sample version: {errors}");
        }
    }

    private static async Task Scene3DTree(string output)
    {
        await using var project = await SampleProject.Create();
        var scene = new Scene3D();
        scene.Skybox.Value = new ProceduralSkybox();
        scene.Lights.Add(new DirectionalLight3D());
        // The number of layers that a scene added from the library takes in.
        var portal = new PortalObject { Count = { Value = 5 } };
        var group = new Group3D { Name = { Value = Text("Table", "テーブル") } };
        group.Children.Add(new Cylinder3D { Name = { Value = Text("Top", "天板") } });
        group.Children.Add(new Cylinder3D { Name = { Value = Text("Leg", "脚") } });
        scene.Objects.Add(group);
        var element = await project.AddObjectAsync(scene, Text("3D Scene", "3D シーン"), 0, 8, 0);
        element.Objects.Insert(0, portal);
        await project.AddObjectAsync(new Sphere3D(), Text("Ball", "ボール"), 0, 8, 1);
        await project.AddObjectAsync(new PointLight3D(), Text("Lamp", "ランプ"), 0, 8, 2);
        project.Editor.HistoryManager.Commit();
        project.Seek(1);
        await Capture(project.Editor, Scene3DTabExtension.Instance, 420, 320, output, async (_, view, host) =>
        {
            await host.WaitUntilStableAsync();
            foreach (var item in view.GetVisualDescendants().OfType<TreeViewItem>().ToArray()) item.IsExpanded = true;
            Settle();
        });
    }

    // The editor with services of its own, for the ones that the desktop's startup registers.
    private sealed class EditorContextWith(EditViewModel editor, params object[] services) : IEditorContext
    {
        public CoreObject Object => ((IEditorContext)editor).Object;

        public EditorExtension Extension => ((IEditorContext)editor).Extension;

        public IReactiveProperty<bool> IsEnabled => ((IEditorContext)editor).IsEnabled;

        public T? FindToolTab<T>(Func<T, bool> condition) where T : IToolContext => editor.FindToolTab(condition);

        public T? FindToolTab<T>() where T : IToolContext => editor.FindToolTab<T>();

        public bool OpenToolTab(IToolContext item) => editor.OpenToolTab(item);

        public void CloseToolTab(IToolContext item) => editor.CloseToolTab(item);

        public object? GetService(Type serviceType) => services.FirstOrDefault(serviceType.IsInstanceOfType) ?? editor.GetService(serviceType);
    }

    // Holds jobs without running them, as generating a proxy takes FFmpeg.
    private sealed class SampleProxyQueue : IProxyJobQueue
    {
        private readonly List<ProxyJob> _pending = [];

        public event EventHandler<ProxyJobChangedEventArgs>? JobChanged;

        public int MaxConcurrency => 1;

        public IReadOnlyList<ProxyJob> Pending() => [.. _pending];

        public ValueTask<ProxyJob> EnqueueAsync(ProxyFingerprint source, ProxyPreset preset, int priority = 0,
            CancellationToken cancellationToken = default, VideoDeinterlaceOptions deinterlace = default)
        {
            var job = new ProxyJob(source, preset, priority: priority, deinterlace: deinterlace);
            _pending.Add(job);
            JobChanged?.Invoke(this, new ProxyJobChangedEventArgs { Job = job, Kind = ProxyJobChangeKind.Enqueued });
            return ValueTask.FromResult(job);
        }

        public void Report(ProxyJob job, double progress)
        {
            typeof(ProxyJob).GetProperty(nameof(ProxyJob.Status))!.SetValue(job, ProxyJobStatus.Running);
            typeof(ProxyJob).GetProperty(nameof(ProxyJob.LatestProgress))!
                .SetValue(job, (ProxyJobProgress?)new ProxyJobProgress(progress, TimeSpan.FromSeconds(18)));
            JobChanged?.Invoke(this, new ProxyJobChangedEventArgs { Job = job, Kind = ProxyJobChangeKind.Progressed });
        }

        public void Cancel(Guid jobId) => _pending.RemoveAll(job => job.JobId == jobId);

        public void CancelAll() => _pending.Clear();

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

    // Keeps the user's Git settings out of the sample repository.
    private sealed class EnvironmentScope : IDisposable
    {
        private readonly Dictionary<string, string?> _previous = [];

        public EnvironmentScope(params (string Name, string Value)[] values)
        {
            foreach ((string name, string value) in values) Set(name, value);
        }

        private void Set(string name, string value)
        {
            _previous.TryAdd(name, Environment.GetEnvironmentVariable(name));
            Environment.SetEnvironmentVariable(name, value);
        }

        public void Dispose()
        {
            foreach ((string name, string? value) in _previous) Environment.SetEnvironmentVariable(name, value);
        }
    }
}
