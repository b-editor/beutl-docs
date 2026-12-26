using System.Globalization;
using System.Reactive.Disposables;
using Beutl.Audio;
using Beutl.Editor.Services;
using Beutl.Engine;
using Beutl.Extensibility;
using Beutl.Graphics;
using Beutl.Graphics.Shapes;
using Beutl.Graphics.Transitions;
using Beutl.Media;
using Beutl.Media.Source;
using Beutl.ProjectSystem;
using Beutl.Testing.Headless;
using Beutl.ViewModels;
using static Beutl.Docs.Screenshots.Scenarios;

namespace Beutl.Docs.Screenshots;

// An open project whose scene the scenario fills itself, with sample footage and sound to put in it. Scenarios that
// only need a shape and a title use EditorFixture directly.
internal sealed class SampleProject : IAsyncDisposable
{
    private readonly EditorFixture _fixture;
    private readonly SampleMedia.VideoDecoder _decoder = new();

    private SampleProject(EditorFixture fixture)
    {
        _fixture = fixture;
        MediaFolder = Path.Combine(ProjectFolder, "resources");
        ScreenshotApp.Instance.Decoders.Register(_decoder);
    }

    public static bool Japanese => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ja";

    public MainViewModel Main => _fixture.Main;

    public EditViewModel Editor => _fixture.Editor;

    public Scene Scene => _fixture.Scene;

    public string ProjectFolder => Path.GetDirectoryName(Path.GetDirectoryName(Scene.Uri!.LocalPath)!)!;

    // The project's own media folder, resources, which the Files tab lists.
    public string MediaFolder { get; }

    public static async Task<SampleProject> Create(double seconds = 8)
    {
        var project = new SampleProject(await EditorFixture.Create(includeElements: false));
        project.Scene.Duration.Value = MediaTime.FromSeconds(seconds);
        return project;
    }

    public static string Text(string english, string japanese) => Japanese ? japanese : english;

    public T Service<T>() where T : class => (T)(Editor.GetService(typeof(T))
        ?? throw new InvalidOperationException($"The editor has no {typeof(T).Name}."));

    public Task<Element> AddVideoAsync(string name, SamplePicture picture, double start, double length, int layer,
        int width = 1280, int height = 720, long fileSize = 0)
        => AddAsync(new ElementSource.EngineObject(() =>
        {
            var source = new VideoSource();
            source.ReadFrom(new Uri(SampleMedia.WriteVideo(MediaFolder, name, picture, length + 4, width, height, fileSize)));
            return new SourceVideo { Source = { Value = source } };
        }), Path.GetFileNameWithoutExtension(name), start, length, layer);

    public Task<Element> AddPictureAsync(string name, SamplePicture picture, double start, double length, int layer)
        => AddAsync(new ElementSource.EngineObject(() =>
        {
            var source = new ImageSource();
            source.ReadFrom(new Uri(SampleMedia.WritePicture(MediaFolder, name, picture)));
            return new SourceImage { Source = { Value = source } };
        }), Path.GetFileNameWithoutExtension(name), start, length, layer);

    public Task<Element> AddSoundAsync(string path, double start, double length, int layer)
        => AddAsync(new ElementSource.EngineObject(() =>
        {
            var source = new SoundSource();
            source.ReadFrom(new Uri(path));
            return new SourceSound { Source = { Value = source } };
        }), Path.GetFileNameWithoutExtension(path), start, length, layer);

    public Task<Element> AddObjectAsync(EngineObject value, string name, double start, double length, int layer)
        => AddAsync(new ElementSource.EngineObject(() => value), name, start, length, layer);

    public Task<Element> AddTitleAsync(double start, double length, int layer, string text = "Beutl", float size = 96)
        => AddObjectAsync(CreateText(text, size), Text("Title", "タイトル"), start, length, layer);

    public static TextBlock CreateText(string text, float size) => new()
    {
        Text = { Value = text },
        Size = { Value = size },
        FontFamily = { Value = new FontFamily("Noto Sans JP") },
        FontWeight = { Value = FontWeight.Bold }
    };

    // Two clips with a transition between them, a title over each, music and a narration, on named layers.
    public async Task<(Element Opening, Element Title, Element Music)> AddStoryAsync()
    {
        var opening = await AddVideoAsync("Lake.mp4", SamplePicture.Lake, 0, 5, 0);
        var meadow = await AddVideoAsync("Meadow.mp4", SamplePicture.Meadow, 5, 5, 0);
        Service<IElementAttributeService>().ApplyTransition(meadow, ElementEdge.Start, typeof(CrossDissolveTransition));
        var title = await AddTitleAsync(0.8, 3.2, 1);
        await AddObjectAsync(CreateText(Text("Up in the air", "空の旅"), 72), Text("Caption", "字幕"), 6, 3, 1);
        var music = await AddSoundAsync(SampleMedia.WriteMusic(MediaFolder, "Music.wav", 10), 0, 10, 2);
        await AddSoundAsync(SampleMedia.WriteNarration(MediaFolder, "Narration.wav", 7), 1.5, 7, 3);
        string[] names = [Text("Footage", "映像"), Text("Titles", "タイトル"), Text("Music", "音楽"), Text("Narration", "ナレーション")];
        Color[] colors = [Colors.SteelBlue, Colors.Orange, Colors.MediumSeaGreen, Colors.MediumPurple];
        for (int i = 0; i < names.Length; i++)
            Scene.Layers.Add(new TimelineLayer { ZIndex = { Value = i }, Name = { Value = names[i] }, Color = { Value = colors[i] } });
        Scene.Markers.Add(new SceneMarker(MediaTime.FromSeconds(0.8), Text("Title", "タイトル"), Colors.Orange));
        Scene.Markers.Add(new SceneMarker(MediaTime.FromSeconds(5), Text("Meadow", "草原"), Colors.MediumSeaGreen));
        Select(title);
        return (opening, title, music);
    }

    // Sets a value for the length of a scenario. The scenarios of a run share the desktop's configuration.
    public static IDisposable Set<T>(IProperty<T> property, T value)
    {
        T previous = property.Value;
        property.Value = value;
        return Disposable.Create(() => property.Value = previous);
    }

    private async Task<Element> AddAsync(ElementSource source, string name, double start, double length, int layer)
    {
        Element[] before = [.. Scene.Children];
        await Service<IElementAdder>().AddAsync(
            [new ElementDescription(MediaTime.FromSeconds(start), MediaTime.FromSeconds(length), layer, source, name)],
            CancellationToken.None);
        Settle();
        return Scene.Children.Except(before).SingleOrDefault()
            ?? throw new InvalidOperationException($"The sample element {name} was not added.");
    }

    public void Select(Element element) => Service<IEditorSelection>().Select(element);

    public void Seek(double seconds) => Service<IEditorClock>().Seek(MediaTime.FromSeconds(seconds));

    // Moves the playhead and waits for the preview, which is rendered on another thread.
    public async Task RenderPreviewAsync(double seconds)
    {
        Editor.HistoryManager.Commit();
        Settle();
        // A seek renders only when it moves the playhead.
        Seek(seconds > 0 ? 0 : 1);
        Seek(seconds);
        Settle();
        await HeadlessTestHelpers.WaitUntilAsync(
            () => Editor.Player.PreviewImage.Value != null && !DesktopInternals.IsRenderingPreview(Editor.Player),
            TimeSpan.FromSeconds(60), "The preview was not rendered.");
        Settle();
    }

    public async ValueTask DisposeAsync()
    {
        await _fixture.DisposeAsync();
        ScreenshotApp.Instance.Decoders.Unregister(_decoder);
    }
}
