using Avalonia;
using Avalonia.Controls;
using Beutl.Editor.Components.AudioVisualizerTab;
using Beutl.Editor.Components.AudioVisualizerTab.ViewModels;
using Beutl.Editor.Components.ColorGradingTab;
using Beutl.Editor.Components.ColorGradingTab.ViewModels;
using Beutl.Editor.Components.ColorScopesTab;
using Beutl.Editor.Components.ColorScopesTab.ViewModels;
using Beutl.Editor.Components.CurvesTab;
using Beutl.Editor.Components.CurvesTab.ViewModels;
using Beutl.Extensibility;
using Beutl.Graphics;
using Beutl.Graphics.Effects;
using Beutl.Media;
using Beutl.Testing.Headless;
using Beutl.ViewModels;
using static Beutl.Docs.Screenshots.SampleProject;
using static Beutl.Docs.Screenshots.Scenarios;

namespace Beutl.Docs.Screenshots;

// One tool tab per scenario, on a sample project. A tab is made by its extension, as the editor's dock makes it, so
// this needs no access to the view models that the desktop keeps internal.
internal static partial class ToolTabScreenshots
{
    public static IReadOnlyDictionary<string, Func<string, Task>> All { get; } = new Dictionary<string, Func<string, Task>>
    {
        ["audio-visualizer-waveform"] = output => AudioVisualizer(AudioVisualizerMode.Waveform, output),
        ["audio-visualizer-spectrum"] = output => AudioVisualizer(AudioVisualizerMode.Spectrum, output),
        ["audio-visualizer-meter"] = output => AudioVisualizer(AudioVisualizerMode.Meter, output),
        ["audio-visualizer-spectrogram"] = output => AudioVisualizer(AudioVisualizerMode.Spectrogram, output),
        ["audio-visualizer-phase-scope"] = output => AudioVisualizer(AudioVisualizerMode.PhaseScope, output),
        ["scopes-waveform"] = output => Scope(ColorScopeType.Waveform, output),
        ["scopes-histogram"] = output => Scope(ColorScopeType.Histogram, output),
        ["scopes-vectorscope"] = output => Scope(ColorScopeType.Vectorscope, output),
        ["scopes-false-color"] = output => Scope(ColorScopeType.FalseColor, output),
        ["scopes-zebra"] = output => Scope(ColorScopeType.Zebra, output),
        ["color-grading-tab"] = output => ColorGradingTab(1, output),
        ["color-grading-tonal-range"] = output => ColorGradingTab(0, output),
        ["curves-tab"] = output => CurvesTab(CurveGroup.Custom, output),
        ["curves-hue"] = output => CurvesTab(CurveGroup.HueVsSaturation, output),
        ["history-tab"] = History,
        ["dock-layout-tab"] = DockLayout,
        ["file-browser-home"] = output => FileBrowser(openFolder: false, output),
        ["file-browser-folder"] = output => FileBrowser(openFolder: true, output),
        ["file-browser-this-device"] = FileBrowserPlaces,
        ["export-tab"] = ExportPage,
        ["export-progress"] = output => ExportQueue(running: true, output),
        ["export-profiles"] = output => ExportQueue(running: false, output),
        ["path-editor-tab"] = PathEditor,
        ["proxies-tab"] = Proxies,
        ["silence-split-tab"] = SilenceSplit,
        ["terminal-tab"] = Terminal,
        ["transition-tab"] = TransitionTab,
        ["undisplayable-data-tab"] = UndisplayableData,
        ["missing-media-tab"] = MissingMedia,
        ["mobile-preview-tab"] = MobilePreview,
        ["web-browser-tab"] = WebBrowser,
        ["version-control-tab"] = VersionControl,
        ["scene-3d-tab"] = Scene3DTree,
        ["library-search"] = output => Library("Elements", output, Text("blur", "ブラー")),
        ["library-filter-effects"] = output => Library("Effects", output),
        ["library-transitions"] = output => Library("Transitions", output),
        ["graph-editor-spring"] = GraphSpring,
        ["graph-editor-speed"] = GraphSpeed,
        ["node-graph-shader"] = NodeGraphShader,
    };

    // Shows the tab in a window of its own. prepare runs once it is laid out.
    private static async Task Capture(EditViewModel editor, ToolTabExtension extension, int width, int height, string output,
        Func<IToolContext, Control, CaptureHost, Task>? prepare = null)
    {
        if (!extension.TryCreateContext(editor, out IToolContext? context)
            || !extension.TryCreateContent(editor, out Control? view))
            throw new InvalidOperationException($"{extension.Name} did not open.");
        using (context)
        {
            view.DataContext = context;
            using var host = new CaptureHost(view, width, height);
            context.IsSelected.Value = true;
            Settle();
            if (prepare != null) await prepare(context, view, host);
            await host.WaitUntilStableAsync();
            await host.SaveAsync(output);
            view.DataContext = null;
        }
    }

    private static async Task AudioVisualizer(AudioVisualizerMode mode, string output)
    {
        await using var project = await SampleProject.Create();
        await project.AddSoundAsync(SampleMedia.WriteMusic(project.MediaFolder, "Music.wav", 8), 0, 8, 0);
        project.Editor.HistoryManager.Commit();
        // On a beat, where the kick, the chord and the arpeggio sound together.
        project.Seek(6.04);
        await Capture(project.Editor, AudioVisualizerTabExtension.Instance, mode == AudioVisualizerMode.Meter ? 320 : 620, 340, output,
            async (context, _, _) =>
            {
                var model = (AudioVisualizerTabViewModel)context;
                model.SelectedMode.Value = mode;
                await HeadlessTestHelpers.WaitUntilAsync(() => model.RingBuffer.Version > 0, TimeSpan.FromSeconds(30),
                    "The scene's sound was not composed.");
            });
    }

    private static async Task Scope(ColorScopeType type, string output)
    {
        await using var project = await SampleProject.Create();
        await project.AddPictureAsync("Lake.png", SamplePicture.Lake, 0, 8, 0);
        await project.RenderPreviewAsync(2);
        await Capture(project.Editor, ColorScopesTabExtension.Instance, 620, 400, output, (context, _, _) =>
        {
            var model = (ColorScopesTabViewModel)context;
            model.SelectedScopeType.Value = type;
            // The picture is exposed well, so the zebra stripes need closer limits to show on it.
            model.ZebraHighThreshold.Value = 0.8f;
            model.ZebraLowThreshold.Value = 0.09f;
            return Task.CompletedTask;
        });
    }

    private static async Task ColorGradingTab(int wheelMode, string output)
    {
        await using var project = await SampleProject.Create();
        var grading = new ColorGrading();
        grading.Temperature.Value = 14;
        grading.Tint.Value = -4;
        grading.Exposure.Value = 0.25f;
        grading.Contrast.Value = 12;
        grading.Saturation.Value = 8;
        grading.Vibrance.Value = 15;
        grading.Shadows.Value = new GradingColor(-0.05f, 0.01f, 0.09f);
        grading.Midtones.Value = new GradingColor(0.03f, 0.01f, -0.02f);
        grading.Highlights.Value = new GradingColor(0.1f, 0.05f, -0.04f);
        grading.Lift.Value = new GradingColor(-0.03f, 0, 0.05f);
        grading.Gamma.Value = new GradingColor(1.04f, 1, 0.97f);
        grading.Gain.Value = new GradingColor(1.1f, 1.02f, 0.92f);
        await AddPictureWithEffect(project, grading);
        await project.RenderPreviewAsync(2);
        await Capture(project.Editor, ColorGradingTabExtension.Instance, 1080, 420, output, (context, _, _) =>
        {
            var model = (ColorGradingTabViewModel)context;
            model.Effect.Value = grading;
            model.WheelMode.Value = model.AvailableWheelModes[wheelMode];
            Settle();
            return Task.CompletedTask;
        });
    }

    private static async Task CurvesTab(CurveGroup group, string output)
    {
        await using var project = await SampleProject.Create();
        var curves = new Curves();
        curves.MasterCurve.Value = new CurveMap(
        [
            new CurveControlPoint(0, 0),
            new CurveControlPoint(new(0.28f, 0.19f), new(-0.1f, -0.09f), new(0.1f, 0.09f)),
            new CurveControlPoint(new(0.72f, 0.82f), new(-0.1f, -0.08f), new(0.1f, 0.08f)),
            new CurveControlPoint(1, 1)
        ]);
        // More saturation for the blues and purples of the picture.
        curves.HueVsSaturation.Value = new CurveMap(
        [
            new CurveControlPoint(0, 0.5f),
            new CurveControlPoint(new(0.58f, 0.5f), new(-0.06f, 0), new(0.06f, 0)),
            new CurveControlPoint(new(0.72f, 0.74f), new(-0.05f, 0), new(0.05f, 0)),
            new CurveControlPoint(new(0.86f, 0.5f), new(-0.06f, 0), new(0.06f, 0)),
            new CurveControlPoint(1, 0.5f)
        ]);
        await AddPictureWithEffect(project, curves);
        await project.RenderPreviewAsync(2);
        await Capture(project.Editor, CurvesTabExtension.Instance, 520, 440, output, (context, _, _) =>
        {
            var model = (CurvesTabViewModel)context;
            model.Effect.Value = curves;
            model.SelectedGroup.Value = group;
            Settle();
            return Task.CompletedTask;
        });
    }

    private static async Task AddPictureWithEffect(SampleProject project, FilterEffect effect)
    {
        var element = await project.AddPictureAsync("Lake.png", SamplePicture.Lake, 0, 8, 0);
        var picture = element.Objects.OfType<Drawable>().Single();
        ((FilterEffectGroup)picture.FilterEffect.Value!).Children.Add(effect);
    }
}
