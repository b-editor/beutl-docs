using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.VisualTree;
using Beutl.Audio;
using Beutl.Audio.Effects;
using Beutl.Audio.Effects.Equalizer;
using Beutl.Controls.PropertyEditors;
using Beutl.Editor.Components.ChannelMapProperties.Views;
using Beutl.Editor.Components.ElementPropertyTab.ViewModels;
using Beutl.Editor.Components.ElementPropertyTab.Views;
using Beutl.Editor.Components.PropertyEditors.ViewModels;
using Beutl.Editor.Components.PropertyEditors.Views;
using Beutl.Editor.Components.SoundPannerProperties.Views;
using Beutl.Editor.PropertyEditors;
using Beutl.Editor.Services;
using Beutl.Graphics.Effects;
using Beutl.Graphics.Shapes;
using Beutl.Language;
using Beutl.Media;
using Beutl.ProjectSystem;
using Beutl.Testing.Headless;
using FluentAvalonia.UI.Controls;
using static Beutl.Docs.Screenshots.SampleProject;
using static Beutl.Docs.Screenshots.Scenarios;
using Point = Avalonia.Point;
using Rect = Avalonia.Rect;

namespace Beutl.Docs.Screenshots;

// The Element Property tab: the editors and pickers of one kind of property per scenario.
internal static class PropertyScreenshots
{
    public static IReadOnlyDictionary<string, Func<string, Task>> All { get; } = new Dictionary<string, Func<string, Task>>
    {
        ["property-effect-picker"] = EffectPicker,
        ["property-transforms"] = Transforms,
        ["property-color-picker"] = output => ColorPicker(palette: false, output),
        ["property-color-palette"] = output => ColorPicker(palette: true, output),
        ["property-multi-edit"] = MultiEdit,
        ["property-expression"] = Expression,
        ["property-equalizer"] = Equalizer,
        ["property-compressor"] = Compressor,
        ["property-panner"] = Panner,
        ["property-channel-map"] = ChannelMap,
    };

    private static async Task Capture(SampleProject project, Element element, int width, int height, string output,
        Func<ElementPropertyTabView, CaptureHost, Task>? prepare = null, Func<ElementPropertyTabView, CaptureHost, Rect?>? crop = null)
    {
        project.Editor.HistoryManager.Commit();
        project.Select(element);
        using var model = new ElementPropertyTabViewModel(project.Editor);
        // The tab shows what it is opened with; the editor opens the selected element in it.
        model.Element.Value = element;
        var view = new ElementPropertyTabView { DataContext = model };
        using var host = new CaptureHost(view, width, height);
        if (prepare != null) await prepare(view, host);
        await host.WaitUntilStableAsync();
        await host.SaveAsync(output, () => crop?.Invoke(view, host));
        view.DataContext = null;
    }

    private static T Find<T>(Visual root, Func<T, bool>? condition = null) where T : Control
        => root.GetVisualDescendants().OfType<T>().FirstOrDefault(control => control.IsEffectivelyVisible && (condition?.Invoke(control) ?? true))
            ?? throw new InvalidOperationException($"No {typeof(T).Name} is shown.");

    private static void Expand(Control editor)
    {
        var toggle = editor.FindControl<ToggleButton>("expandToggle") ?? throw new InvalidOperationException($"{editor.GetType().Name} does not expand.");
        toggle.IsChecked = true;
        Settle();
    }

    // The full width of the tab, from the top of one editor to the bottom of another.
    private static Rect Rows(CaptureHost host, Control first, Control last)
    {
        double top = Math.Max(0, CaptureHost.Bounds(first, host.Window).Top - 2);
        return new Rect(0, top, host.Window.ClientSize.Width, CaptureHost.Bounds(last, host.Window).Bottom + 2 - top);
    }

    private static async Task EffectPicker(string output)
    {
        await using var project = await SampleProject.Create();
        var element = await project.AddPictureAsync("Meadow.png", SamplePicture.Meadow, 0, 8, 0);
        await project.RenderPreviewAsync(2);
        await Capture(project, element, 560, 900, output, async (view, host) =>
        {
            HeadlessTestHelpers.Click(Find<ObjectListSection>(view).FindControl<Button>("addButton")!);
            LibraryItemPickerFlyoutPresenter? picker = null;
            await HeadlessTestHelpers.WaitUntilAsync(() =>
            {
                picker = host.Window.GetVisualDescendants().OfType<LibraryItemPickerFlyoutPresenter>().SingleOrDefault(item => item.IsEffectivelyVisible && !item.IsBusy);
                return picker != null;
            }, TimeSpan.FromSeconds(30), "The filter effect picker did not open.");
            // The selected tile plays its effect.
            foreach (var list in picker!.GetVisualDescendants().OfType<ListBox>()) list.SelectedItem = null;
            host.MovePointerAway();
            // The search box has the keyboard, and its caret blinks.
            host.Window.FocusManager?.Focus(null);
        }, (view, host) => Rows(host, Find<ObjectListSection>(view), Find<LibraryItemPickerFlyoutPresenter>(host.Window)));
    }

    private static async Task Transforms(string output)
    {
        await using var project = await SampleProject.Create();
        var element = await project.AddObjectAsync(new RectShape(), Text("Rectangle", "長方形"), 0, 8, 0);
        await Capture(project, element, 520, 700, output,
            crop: (view, host) => Rows(host, Placement(view), Placement(view)));

        // The section of the panel that holds the position, the size and the rotation.
        static UserControl Placement(Visual view) => Find<UserControl>(view, control => control.GetType().Name == "PlacementSection");
    }

    private static async Task ColorPicker(bool palette, string output)
    {
        await using var project = await SampleProject.Create();
        var text = CreateText("Beutl", 96);
        text.Fill.Value = new SolidColorBrush(0xFF2F7BD6);
        var element = await project.AddObjectAsync(text, Text("Title", "タイトル"), 0, 8, 0);
        await Capture(project, element, 520, 900, output, (view, host) =>
        {
            HeadlessTestHelpers.Click(FillEditor(view).GetVisualDescendants().OfType<Button>().Single(button => button.Name == "fieldButton"));
            if (palette) HeadlessTestHelpers.Click(Find<BrushEditorFlyoutPresenter>(host.Window).GetVisualDescendants().OfType<ToggleButton>().Single(button => button.Name == "PaletteButton"));
            host.MovePointerAway();
            return Task.CompletedTask;
        }, (view, host) =>
        {
            // The window of the brush opens below its field or above it, as there is room.
            var window = Find<BrushEditorFlyoutPresenter>(host.Window);
            var field = FillEditor(view);
            bool above = CaptureHost.Bounds(window, host.Window).Top < CaptureHost.Bounds(field, host.Window).Top;
            return above ? Rows(host, window, field) : Rows(host, field, window);
        });

        static BrushEditor FillEditor(Visual view) => Find<BrushEditor>(view,
            editor => editor.DataContext is BrushEditorViewModel { PropertyAdapter.DisplayName: { } name } && name == GraphicsStrings.Fill);
    }

    private static async Task MultiEdit(string output)
    {
        await using var project = await SampleProject.Create();
        var first = await project.AddTitleAsync(0, 8, 0);
        var second = await project.AddTitleAsync(0, 8, 1, "Docs", 72);
        await Capture(project, first, 520, 620, output, (_, _) =>
        {
            project.Service<IEditorSelection>().SelectedElements.Add(second);
            Settle();
            return Task.CompletedTask;
        }, (_, _) => new Rect(0, 0, 520, 424));
    }

    private static async Task Expression(string output)
    {
        await using var project = await SampleProject.Create();
        var shape = new RectShape { Width = { Value = 240 }, Height = { Value = 180 } };
        shape.Width.Expression = Beutl.Engine.Expressions.Expression.Create<float>("Value + 60 * Sin(Time * 2)");
        var element = await project.AddObjectAsync(shape, Text("Rectangle", "長方形"), 0, 8, 0);
        await Capture(project, element, 560, 520, output, (view, host) =>
        {
            var menu = Find<PropertyEditorMenu>(view, item => item.DataContext is PropertyEditorViewModel { PropertyAdapter.DisplayName: { } name } && name == GraphicsStrings.Width);
            // On a property that has an expression, the button opens its editor rather than the menu.
            HeadlessTestHelpers.Click(menu.FindControl<Button>("menuButton")!);
            host.MovePointerAway();
            return Task.CompletedTask;
        });
    }

    private static async Task Equalizer(string output)
    {
        var equalizer = new EqualizerEffect();
        float[] gains = [4, 5.5f, 3, 0, -2.5f, -3, -1, 1.5f, 3.5f, 4];
        for (int i = 0; i < gains.Length; i++) equalizer.Bands[i].Gain.Value = gains[i];
        await AudioEffect(equalizer, output);
    }

    // The values of the audio-compressor sample, which the page shows below this.
    private static Task Compressor(string output) => AudioEffect(LibrarySamples.CreateCompressor(), output);

    private static async Task AudioEffect(AudioEffect effect, string output)
    {
        await using var project = await SampleProject.Create();
        var element = await project.AddSoundAsync(SampleMedia.WriteMusic(project.MediaFolder, "Music.wav", 8), 0, 8, 0);
        ((AudioEffectGroup)element.Objects.OfType<Sound>().Single().Effect.Value!).Children.Add(effect);
        await Capture(project, element, 560, 1000, output, (view, _) =>
        {
            Find<UserControl>(view, control => control.GetType().Name == "ObjectRow").FindControl<ToggleButton>("reorderHandle")!.IsChecked = true;
            Settle();
            return Task.CompletedTask;
        }, (view, host) => Rows(host, Find<ObjectListSection>(view), Find<ObjectListSection>(view)));
    }

    // A surround scene, where the panner moves a sound to the back as well.
    private static Task Panner(string output) => Sound<SoundPannerEditor>((scene, sound) =>
    {
        scene.ChannelLayout.Value = SpeakerLayout.Surround51;
        sound.Pan.Value = -35;
        sound.SurroundPan.Value = 40;
    }, output);

    private static Task ChannelMap(string output) => Sound<ChannelMapEditor>(
        (_, sound) => ((SourceSound)sound).ChannelMap.Value = AudioChannelMap.CreateDefault(AudioChannelFormat.Stereo, AudioChannelLayout.Stereo), output);

    private static async Task Sound<TEditor>(Action<Scene, Sound> prepare, string output) where TEditor : UserControl
    {
        await using var project = await SampleProject.Create();
        var element = await project.AddSoundAsync(SampleMedia.WriteMusic(project.MediaFolder, "Music.wav", 8), 0, 8, 0);
        prepare(project.Scene, element.Objects.OfType<Sound>().Single());
        await Capture(project, element, 560, 900, output, (view, _) =>
        {
            Expand(Find<TEditor>(view));
            return Task.CompletedTask;
        }, (view, host) => Rows(host, Find<TEditor>(view), Find<TEditor>(view)));
    }
}
