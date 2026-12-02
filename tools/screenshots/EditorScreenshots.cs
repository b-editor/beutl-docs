using System.Globalization;
using System.Numerics;
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.VisualTree;
using Beutl.Animation;
using Beutl.Animation.Easings;
using Beutl.Api.Services;
using Beutl.Editor.Components.ElementPropertyTab.ViewModels;
using Beutl.Editor.Components.ElementPropertyTab.Views;
using Beutl.Editor.Components.GraphEditorTab.ViewModels;
using Beutl.Editor.Components.GraphEditorTab.Views;
using Beutl.Editor.Components.LibraryTab.ViewModels;
using Beutl.Editor.Components.LibraryTab.Views;
using Beutl.Editor.Components.NodeGraphTab.ViewModels;
using Beutl.Editor.Components.NodeGraphTab.Views;
using Beutl.Editor.Components.PreviewSettingsTab.ViewModels;
using Beutl.Editor.Components.PreviewSettingsTab.Views;
using Beutl.Editor.Components.SceneSettingsTab.ViewModels;
using Beutl.Editor.Components.SceneSettingsTab.Views;
using Beutl.Editor.Components.TimelineTab.ViewModels;
using Beutl.Editor.Components.TimelineTab.Views;
using Beutl.Editor.Models;
using Beutl.Editor.Services;
using Beutl.Extensibility;
using Beutl.Graphics.Shapes;
using Beutl.NodeGraph;
using Beutl.NodeGraph.Nodes;
using Beutl.Pages.SettingsPages;
using Beutl.ProjectSystem;
using Beutl.Services;
using Beutl.Services.StartupTasks;
using Beutl.Testing.Headless;
using Beutl.ViewModels;
using Beutl.ViewModels.SettingsPages;
using Beutl.Views;
using static Beutl.Docs.Screenshots.Scenarios;

namespace Beutl.Docs.Screenshots;

internal static class EditorScreenshots
{
    private static bool Japanese => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ja";

    public static async Task Render(string id, string output)
    {
        if (id == "telemetry-settings")
        {
            // Since b-editor/beutl#4664 the telemetry switches are on the Privacy page.
            using var model = new PrivacySettingsPageViewModel(ScreenshotApp.Instance.Configuration.TelemetryConfig);
            var view = new PrivacySettingsPage { DataContext = model };
            using var host = new CaptureHost(view, 960, 650);
            await host.SaveContentAsync(output, view);
            return;
        }
        if (id is not ("editor-overview" or "library-tab" or "library-easings" or "timeline-tab"
            or "element-properties" or "keyframe-property" or "scene-settings-tab" or "preview-settings-tab"
            or "graph-editor-tab" or "node-graph-tab"))
            throw new ArgumentException($"Unknown screenshot scenario: {id}");

        await using var fixture = await EditorFixture.Create();
        var editor = fixture.Editor;
        switch (id)
        {
            case "editor-overview":
            {
                using var host = new CaptureHost(new EditView { DataContext = editor }, 1500, 900);
                await host.SaveAsync(output);
                break;
            }
            case "library-tab":
            case "library-easings":
            {
                using var model = new LibraryTabViewModel(editor);
                var view = new LibraryTabView { DataContext = model };
                using var host = new CaptureHost(view, 620, 650);
                if (id == "library-easings")
                {
                    view.FindControl<Carousel>("carousel")!.PageTransition = null;
                    view.FindControl<TabStrip>("tabStrip")!.SelectedIndex = 1;
                    Settle();
                }
                else
                {
                    foreach (var item in view.GetVisualDescendants().OfType<TreeViewItem>().Take(3))
                        item.IsExpanded = true;
                    Settle();
                }
                await host.SaveAsync(output);
                break;
            }
            case "timeline-tab":
            {
                using var model = new TimelineTabViewModel(editor);
                model.Options.Value = model.Options.Value with { Scale = 1.2f, Offset = Vector2.Zero };
                using var host = new CaptureHost(new TimelineTabView { DataContext = model }, 1200, 430);
                await host.SaveAsync(output);
                break;
            }
            case "element-properties":
            case "keyframe-property":
            {
                using var model = new ElementPropertyTabViewModel(editor);
                // The tab shows what it is opened with; the editor opens the selected element in it.
                model.Element.Value = fixture.RectangleElement;
                using var host = new CaptureHost(new ElementPropertyTabView { DataContext = model }, 520, 850);
                // These editors reveal with ExpandTransitionHelper's motion, including on initial attachment;
                // SaveAsync waits for it.
                if (id == "keyframe-property")
                    await host.SaveAsync(output, new Rect(0, 0, 520, 88));
                else
                    await host.SaveAsync(output);
                break;
            }
            case "scene-settings-tab":
            {
                using var model = new SceneSettingsTabViewModel(editor);
                var view = new SceneSettingsTabView { DataContext = model };
                // Since b-editor/beutl#4668 the tab also holds the frame rate, sample rate and audio channels. The
                // window has room for every row, and the capture ends below the Apply and Discard buttons.
                using var host = new CaptureHost(view, 520, 720);
                var buttons = view.FindControl<Control>("ActionButtons")
                    ?? throw new InvalidOperationException("The scene settings tab has no action buttons.");
                await host.SaveAsync(output, () => new Rect(0, 0, 520, CaptureHost.Bounds(buttons, host.Window).Bottom + 20));
                break;
            }
            case "preview-settings-tab":
            {
                using var model = new PreviewSettingsTabViewModel(editor);
                using var host = new CaptureHost(new PreviewSettingsTabView { DataContext = model }, 620, 1000);
                await host.SaveAsync(output);
                break;
            }
            case "graph-editor-tab":
            {
                using var model = new GraphEditorTabViewModel(editor);
                model.Element.Value = fixture.RectangleElement;
                model.Select(fixture.WidthAnimation);
                model.SelectedAnimation.Value!.Options.Value = model.SelectedAnimation.Value.Options.Value
                    with { Scale = 1.2f, Offset = Vector2.Zero };
                model.SelectedAnimation.Value.SelectedView.Value!.SetSelection(fixture.WidthAnimation.KeyFrames);
                using var host = new CaptureHost(new GraphEditorTabView { DataContext = model }, 1120, 650);
                await host.SaveAsync(output);
                break;
            }
            case "node-graph-tab":
            {
                var rectangle = new RectGeometryNode { Position = { Value = (28, 70) } };
                rectangle.Object.Value.Width.Value = 320;
                rectangle.Object.Value.Height.Value = 180;
                var shape = new GeometryShapeNode { Position = { Value = (340, 110) } };
                shape.Fill.Property!.SetValue(new Beutl.Media.SolidColorBrush(0xFF2563EB));
                var outputNode = new OutputNode { Position = { Value = (650, 150) } };
                var graph = new GraphModel();
                graph.Nodes.AddRange([rectangle, shape, outputNode]);
                graph.Connect(shape.Geometry, rectangle.OutputPort);
                graph.Connect(outputNode.InputPort, shape.Output);
                using var model = new NodeGraphViewModel(graph, editor);
                using var host = new CaptureHost(new NodeGraphView { DataContext = model }, 940, 600);
                await host.SaveAsync(output);
                break;
            }
        }
    }

    private sealed class EditorFixture : IAsyncDisposable
    {
        private readonly MainViewModel _main;
        private readonly ProjectService _projects;
        private readonly EditorService _editors;

        private EditorFixture(MainViewModel main, ProjectService projects, EditorService editors,
            EditViewModel editor, Element element, KeyFrameAnimation<float> animation)
        {
            _main = main;
            _projects = projects;
            _editors = editors;
            Editor = editor;
            RectangleElement = element;
            WidthAnimation = animation;
        }

        public EditViewModel Editor { get; }
        public Element RectangleElement { get; }
        public KeyFrameAnimation<float> WidthAnimation { get; }

        public static async Task<EditorFixture> Create()
        {
            var main = ScreenshotApp.Instance.CreateMainViewModel();
            var provider = DesktopInternals.Property<ExtensionProvider>(main, "ExtensionProvider");
            DesktopInternals.Method(typeof(ExtensionProvider), "AddExtensions")
                .Invoke(provider, [0, LoadPrimitiveExtensionTask.PrimitiveExtensions]);
            foreach (var extension in LoadPrimitiveExtensionTask.PrimitiveExtensions.OfType<ViewExtension>())
                main.ContextCommandManager!.Register(extension);
            var projects = DesktopInternals.Property<ProjectService>(main, "ProjectService");
            var editors = DesktopInternals.Property<EditorService>(main, "EditorService");
            string location = Path.Combine(BeutlHomeIsolation.CurrentHome!, "samples", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(location);
            var project = await projects.CreateProject(1280, 720, new Rational(30), 44100, "Storyboard", location)
                ?? throw new InvalidOperationException("Could not create the screenshot sample project.");
            var scene = project.Items.OfType<Scene>().Single();
            scene.Duration.Value = MediaTime.FromSeconds(8);
            editors.ActivateTabItem(scene);
            Settle();
            var editor = (EditViewModel)editors.SelectedTabItem.Value!.Context.Value!;
            var animation = new KeyFrameAnimation<float>();
            animation.KeyFrames.Add(new KeyFrame<float> { KeyTime = { Value = MediaTime.Zero }, Value = { Value = 180 } });
            animation.KeyFrames.Add(new KeyFrame<float>
            {
                KeyTime = { Value = MediaTime.FromSeconds(4) }, Value = { Value = 420 },
                Easing = { Value = new SplineEasing(0.25f, 0.1f, 0.75f, 0.9f) }
            });
            var shape = new RectShape();
            shape.Width.SetKeyFrameAnimation(animation);
            shape.Height.Value = 180;
            shape.Fill.Value = new Beutl.Media.SolidColorBrush(0xFF2563EB);
            var text = new Beutl.Graphics.Shapes.TextBlock();
            text.Text.Value = "Beutl";
            text.Size.Value = 72;
            text.FontFamily.Value = new Beutl.Media.FontFamily("Noto Sans JP");
            var adder = (IElementAdder)editor.GetService(typeof(IElementAdder))!;
            await adder.AddAsync([
                new ElementDescription(MediaTime.Zero, MediaTime.FromSeconds(6), 1, new ElementSource.EngineObject(() => shape)),
                new ElementDescription(MediaTime.FromSeconds(1), MediaTime.FromSeconds(5), 2, new ElementSource.EngineObject(() => text))
            ], CancellationToken.None);
            var element = scene.Children.Single(item => item.Objects.Contains(shape));
            element.Name.Value = Japanese ? "長方形" : "Rectangle";
            scene.Children.Single(item => item.Objects.Contains(text)).Name.Value = Japanese ? "タイトル" : "Title";
            ((IEditorSelection)editor.GetService(typeof(IEditorSelection))!).Select(element);
            ((IEditorClock)editor.GetService(typeof(IEditorClock))!).Seek(MediaTime.FromSeconds(2));
            editor.HistoryManager.Commit();
            Settle();
            return new EditorFixture(main, projects, editors, editor, element, animation);
        }

        public async ValueTask DisposeAsync()
        {
            foreach (var tab in _editors.TabItems.ToArray())
            {
                var close = typeof(EditorService).GetMethod("CloseTabItem", BindingFlags.Instance | BindingFlags.NonPublic,
                    [typeof(EditorTabItem), typeof(bool)])!;
                await (ValueTask)close.Invoke(_editors, [tab, false])!;
            }
            await (Task)DesktopInternals.Method(typeof(ProjectService), "CloseProjectAsync")
                .Invoke(_projects, [CancellationToken.None])!;
            _main.Dispose();
            Settle();
        }
    }
}
