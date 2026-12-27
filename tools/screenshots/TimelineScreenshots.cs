using System.Numerics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using Beutl.Animation;
using Beutl.Animation.Easings;
using Beutl.Editor.Components.TimelineTab.ViewModels;
using Beutl.Editor.Components.TimelineTab.Views;
using Beutl.Editor.Services;
using Beutl.Engine;
using Beutl.Graphics;
using Beutl.Graphics.Shapes;
using Beutl.Graphics.Transformation;
using Beutl.Graphics.Transitions;
using Beutl.Language;
using Beutl.Media;
using Beutl.ProjectSystem;
using Beutl.PropertyAdapters;
using Beutl.Services;
using Beutl.Testing.Headless;
using FluentAvalonia.UI.Controls;
using static Beutl.Docs.Screenshots.SampleProject;
using static Beutl.Docs.Screenshots.Scenarios;
using Point = Avalonia.Point;
using Rect = Avalonia.Rect;

namespace Beutl.Docs.Screenshots;

// The Timeline tab on sample projects, one feature per scenario.
internal static class TimelineScreenshots
{
    public static IReadOnlyDictionary<string, Func<string, Task>> All { get; } = new Dictionary<string, Func<string, Task>>
    {
        ["timeline-layers"] = Layers,
        ["timeline-element-menu"] = ElementMenu,
        ["timeline-panel-menu"] = PanelMenu,
        ["timeline-transition"] = Transition,
        ["timeline-follow"] = Follow,
        ["timeline-track-matte"] = TrackMatte,
        ["timeline-layer-headers"] = LayerHeaders,
        ["timeline-warning"] = Warning,
        ["timeline-portal"] = Portal,
        ["timeline-sound"] = Sound,
        ["timeline-keyframe-marks"] = output => Animation(inline: false, output),
        ["timeline-inline-animation"] = output => Animation(inline: true, output),
    };

    private static async Task Capture(SampleProject project, int width, int height, float scale, string output,
        Func<TimelineTabViewModel, TimelineTabView, CaptureHost, Task>? prepare = null, Func<TimelineTabView, CaptureHost, Rect?>? crop = null)
    {
        project.Editor.HistoryManager.Commit();
        using var model = new TimelineTabViewModel(project.Editor);
        model.Options.Value = model.Options.Value with { Scale = scale, Offset = Vector2.Zero };
        var view = new TimelineTabView { DataContext = model };
        using var host = new CaptureHost(view, width, height);
        if (prepare != null) await prepare(model, view, host);
        await host.WaitUntilStableAsync();
        await host.SaveAsync(output, () => crop?.Invoke(view, host));
        view.DataContext = null;
    }

    private static ElementView Find(TimelineTabView view, Element element) => view.GetVisualDescendants().OfType<ElementView>()
        .Single(item => (item.DataContext as ElementViewModel)?.Model == element);

    private static async Task Layers(string output)
    {
        await using var project = await SampleProject.Create(10);
        await project.AddStoryAsync();
        project.Seek(3.2);
        await Capture(project, 1200, 400, 0.6f, output);
    }

    private static async Task ElementMenu(string output)
    {
        await using var project = await SampleProject.Create(10);
        var story = await project.AddStoryAsync();
        project.Seek(3.2);
        // The window is tall enough for every item of the menu.
        await Capture(project, 900, 1100, 0.6f, output, async (_, view, host) =>
        {
            await host.WaitUntilStableAsync();
            OpenMenu(Find(view, story.Opening).FindControl<Border>("border")!, new Point(90, 12));
            host.MovePointerAway();
        }, CropToMenu);
    }

    private static async Task PanelMenu(string output)
    {
        await using var project = await SampleProject.Create(10);
        await project.AddStoryAsync();
        project.Seek(3.2);
        await Capture(project, 900, 860, 0.6f, output, async (_, view, host) =>
        {
            await host.WaitUntilStableAsync();
            OpenMenu(view.FindControl<Panel>("TimelinePanel")!, new Point(90, 200));
            host.MovePointerAway();
        }, CropToMenu);
    }

    private static void OpenMenu(Control target, Point point)
    {
        var flyout = (FAMenuFlyout)target.ContextFlyout!;
        flyout.Popup.ShouldUseOverlayLayer = true;
        HeadlessTestHelpers.Click(target, point, MouseButton.Right, move: true, ticks: 5);
        if (!flyout.IsOpen) throw new InvalidOperationException("The timeline's menu did not open.");
    }

    // The timeline without the layer headers, to a little past the open menu.
    private static Rect? CropToMenu(TimelineTabView view, CaptureHost host)
    {
        Rect menu = host.Window.GetVisualDescendants().OfType<FAMenuFlyoutPresenter>().Where(item => item.IsEffectivelyVisible)
            .Select(item => CaptureHost.Bounds(item, host.Window)).Single();
        const double Left = TimelineTabViewModel.DefaultHeaderWidth;
        return new Rect(Left, 0, Math.Min(menu.Right + 160, host.Window.ClientSize.Width) - Left, Math.Min(menu.Bottom + 16, host.Window.ClientSize.Height));
    }

    private static async Task Transition(string output)
    {
        await using var project = await SampleProject.Create(8);
        using var rows = Set(ScreenshotApp.Instance.Configuration.EditorConfig.TimelineLayerSize, Configuration.TimelineLayerSize.Medium);
        // Without thumbnails, which would hide the ramps.
        var outgoing = await project.AddObjectAsync(new RectShape(), Text("Scene A", "シーン A"), 0, 4, 0);
        var incoming = await project.AddObjectAsync(new EllipseShape(), Text("Scene B", "シーン B"), 4, 4, 0);
        var attributes = project.Service<IElementAttributeService>();
        attributes.ApplyTransition(incoming, ElementEdge.Start, typeof(CrossDissolveTransition));
        attributes.SetTransitionDuration(incoming, ElementEdge.Start, MediaTime.FromSeconds(0.6));
        attributes.SetTransitionDuration(outgoing, ElementEdge.End, MediaTime.FromSeconds(0.6));
        attributes.ApplyTransition(incoming, ElementEdge.End, typeof(FadeTransition));
        project.Seek(4);
        await Capture(project, 1200, 200, 0.74f, output, (model, _, _) =>
        {
            model.ClearSelected();
            return Task.CompletedTask;
        });
    }

    // Elements that keep their distance from a marker and from a beat of the grid.
    private static async Task Follow(string output)
    {
        await using var project = await SampleProject.Create(8);
        project.Scene.Markers.Add(new SceneMarker(MediaTime.FromSeconds(2), Text("Drop", "サビ"), Colors.OrangeRed));
        project.Scene.Markers.Add(new SceneMarker(MediaTime.FromSeconds(5), Text("Ending", "終わり"), Colors.MediumSeaGreen));
        var title = await project.AddTitleAsync(2, 2.5, 0);
        title.FollowMarker.Value = Text("Drop", "サビ");
        var flash = await project.AddObjectAsync(new RectShape(), Text("Flash", "フラッシュ"), 5, 1.5, 1);
        flash.FollowBeat.Value = 10;
        await Capture(project, 1200, 230, 0.74f, output, (model, _, _) =>
        {
            model.Options.Value = model.Options.Value with { BpmGrid = new BpmGridOptions(120, 4, MediaTime.Zero, true) };
            model.ClearSelected();
            Settle();
            return Task.CompletedTask;
        });
    }

    private static async Task TrackMatte(string output)
    {
        await using var project = await SampleProject.Create(8);
        using var rows = Set(ScreenshotApp.Instance.Configuration.EditorConfig.TimelineLayerSize, Configuration.TimelineLayerSize.Medium);
        var clip = await project.AddVideoAsync("Lake.mp4", SamplePicture.Lake, 0, 6, 0);
        var title = await project.AddTitleAsync(0, 6, 1);
        var attributes = project.Service<IElementAttributeService>();
        attributes.SetTrackMatte(clip, MatteSourceKind.Above, null, MatteMode.Alpha);
        attributes.SetVisibleInOutput(title, false);
        await Capture(project, 1100, 240, 0.74f, output, (model, _, _) =>
        {
            model.ClearSelected();
            return Task.CompletedTask;
        });
    }

    // One layer per state of the header's buttons.
    private static async Task LayerHeaders(string output)
    {
        await using var project = await SampleProject.Create(8);
        await project.AddVideoAsync("Lake.mp4", SamplePicture.Lake, 0, 8, 0);
        await project.AddTitleAsync(1, 5, 1);
        await project.AddSoundAsync(SampleMedia.WriteMusic(project.MediaFolder, "Music.wav", 8), 0, 8, 2);
        await project.AddSoundAsync(SampleMedia.WriteNarration(project.MediaFolder, "Narration.wav", 7), 0.5, 7, 3);
        project.Scene.Layers.Add(new TimelineLayer { ZIndex = { Value = 0 }, Name = { Value = Text("Footage", "映像") }, Color = { Value = Colors.SteelBlue }, IsLocked = { Value = true } });
        project.Scene.Layers.Add(new TimelineLayer { ZIndex = { Value = 1 }, Name = { Value = Text("Titles", "タイトル") }, Color = { Value = Colors.Orange }, IsVideoMuted = { Value = true } });
        project.Scene.Layers.Add(new TimelineLayer { ZIndex = { Value = 2 }, Name = { Value = Text("Music", "音楽") }, Color = { Value = Colors.MediumSeaGreen }, IsAudioMuted = { Value = true } });
        project.Scene.Layers.Add(new TimelineLayer { ZIndex = { Value = 3 }, Name = { Value = Text("Narration", "ナレーション") }, Color = { Value = Colors.MediumPurple } });
        await Capture(project, 900, 260, 0.5f, output, (model, _, _) =>
        {
            model.ClearSelected();
            return Task.CompletedTask;
        });
    }

    // A group whose portal takes in the elements on the layers below it.
    private static async Task Portal(string output)
    {
        await using var project = await SampleProject.Create(8);
        var group = await project.AddObjectAsync(new DrawableGroup(), Text("Group", "グループ"), 0, 6, 0);
        group.Objects.Insert(0, new PortalObject { Count = { Value = 2 } });
        await project.AddObjectAsync(new RectShape(), Text("Rectangle", "長方形"), 0, 6, 1);
        await project.AddTitleAsync(1, 5, 2);
        await Capture(project, 1000, 200, 0.7f, output, (model, _, _) =>
        {
            model.ClearSelected();
            return Task.CompletedTask;
        });
    }

    private static async Task Sound(string output)
    {
        await using var project = await SampleProject.Create(8);
        using var rows = Set(ScreenshotApp.Instance.Configuration.EditorConfig.TimelineLayerSize, Configuration.TimelineLayerSize.Large);
        await project.AddSoundAsync(SampleMedia.WriteMusic(project.MediaFolder, "Music.wav", 8), 0, 8, 0);
        await project.AddSoundAsync(SampleMedia.WriteNarration(project.MediaFolder, "Narration.wav", 7), 0.5, 7, 1);
        await Capture(project, 1200, 190, 0.74f, output, (model, _, _) =>
        {
            model.ClearSelected();
            return Task.CompletedTask;
        });
    }

    // An element without anything to take in, and one that holds data of an extension that is not installed.
    private static async Task Warning(string output)
    {
        await using var project = await SampleProject.Create(8);
        await project.AddObjectAsync(new DrawableGroup(), Text("Group", "グループ"), 0, 4, 0);
        await project.AddObjectAsync(new FallbackDrawable
        {
            Json = new System.Text.Json.Nodes.JsonObject { ["$type"] = "[Beutl.Extensions.Charts]:PieChart" }
        }, Text("Chart", "グラフ"), 0.5, 4, 1);
        await Capture(project, 900, 230, 0.74f, output, (model, _, _) =>
        {
            model.ClearSelected();
            return Task.CompletedTask;
        });
    }

    private static async Task Animation(bool inline, string output)
    {
        await using var project = await SampleProject.Create(8);
        var shape = new RectShape();
        shape.Fill.Value = new SolidColorBrush(0xFF2563EB);
        var width = Keys((0, 180, null), (1.5, 420, new CubicEaseInOut()), (3.2, 240, new BackEaseOut()), (5, 520, new SineEaseInOut()));
        var opacity = Keys((0, 0, null), (0.8, 100, new SineEaseOut()), (5.2, 100, new LinearEasing()), (6, 0, new SineEaseIn()));
        shape.Width.SetKeyFrameAnimation(width);
        shape.Opacity.SetKeyFrameAnimation(opacity);
        var element = await project.AddObjectAsync(shape, Text("Rectangle", "長方形"), 0.5, 6, 0);
        await project.AddTitleAsync(1, 5, 1);
        project.Seek(3);
        await Capture(project, 1200, inline ? 260 : 200, 0.74f, output, (model, _, _) =>
        {
            if (inline)
            {
                model.AttachInline(Adapter(shape.Width, shape), element);
                model.AttachInline(Adapter(shape.Opacity, shape), element);
            }
            model.ClearSelected();
            Settle();
            return Task.CompletedTask;
        });

        static AnimatablePropertyAdapter<float> Adapter(IExpressionProperty<float> property, EngineObject owner)
            => new((AnimatableProperty<float>)property, owner);
    }

    internal static KeyFrameAnimation<float> Keys(params (double Time, float Value, Easing? Easing)[] keys)
    {
        var animation = new KeyFrameAnimation<float>();
        foreach ((double time, float value, Easing? easing) in keys)
        {
            var key = new KeyFrame<float> { KeyTime = { Value = MediaTime.FromSeconds(time) }, Value = { Value = value } };
            if (easing != null) key.Easing.Value = easing;
            animation.KeyFrames.Add(key);
        }
        return animation;
    }
}
