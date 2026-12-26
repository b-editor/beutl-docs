using System.Globalization;
using System.Reflection;
using Beutl.Animation;
using Beutl.Animation.Easings;
using Beutl.Api.Services;
using Beutl.Editor.Models;
using Beutl.Editor.Services;
using Beutl.Extensibility;
using Beutl.Graphics.Shapes;
using Beutl.ProjectSystem;
using Beutl.Services;
using Beutl.Services.StartupTasks;
using Beutl.Testing.Headless;
using Beutl.ViewModels;
using static Beutl.Docs.Screenshots.Scenarios;

namespace Beutl.Docs.Screenshots;

// The sample project shared by the screenshot and video scenarios: an 8 second scene with a blue
// rectangle (0-6s, layer 1) whose width is animated 180 -> 420 over 0-4s, and a title text (1-6s,
// layer 2). Video scenarios that start from an empty scene pass includeElements: false.
internal sealed class EditorFixture : IAsyncDisposable
{
    private readonly MainViewModel _main;
    private readonly ProjectService _projects;
    private readonly EditorService _editors;

    private EditorFixture(MainViewModel main, ProjectService projects, EditorService editors,
        EditViewModel editor, Scene scene, Element? element, RectShape? shape, KeyFrameAnimation<float>? animation)
    {
        _main = main;
        _projects = projects;
        _editors = editors;
        Editor = editor;
        Scene = scene;
        RectangleElement = element;
        RectShape = shape;
        WidthAnimation = animation;
    }

    private static bool Japanese => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ja";

    public MainViewModel Main => _main;
    public EditViewModel Editor { get; }
    public Scene Scene { get; }
    public Element? RectangleElement { get; }
    public RectShape? RectShape { get; }
    public KeyFrameAnimation<float>? WidthAnimation { get; }

    public static async Task<EditorFixture> Create(bool includeElements = true)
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
            ?? throw new InvalidOperationException("Could not create the sample project.");
        var scene = project.Items.OfType<Scene>().Single();
        scene.Duration.Value = MediaTime.FromSeconds(8);
        editors.ActivateTabItem(scene);
        Settle();
        var editor = (EditViewModel)editors.SelectedTabItem.Value!.Context.Value!;
        if (!includeElements)
        {
            Settle();
            return new EditorFixture(main, projects, editors, editor, scene, null, null, null);
        }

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
        return new EditorFixture(main, projects, editors, editor, scene, element, shape, animation);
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
