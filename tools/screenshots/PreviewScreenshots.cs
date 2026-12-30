using Avalonia.VisualTree;
using Avalonia.Input;
using Avalonia.Headless;
using System.Numerics;
using Avalonia.Controls;
using Beutl.Animation;
using Beutl.Animation.Easings;
using Beutl.Collections;
using Beutl.Configuration;
using Beutl.Editor.Services;
using Beutl.Graphics;
using Beutl.Graphics.Effects;
using Beutl.Graphics.Shapes;
using Beutl.Graphics.Transformation;
using Beutl.Graphics3D;
using Beutl.Graphics3D.Camera;
using Beutl.Graphics3D.Gizmo;
using Beutl.Graphics3D.Lighting;
using Beutl.Graphics3D.Materials;
using Beutl.Graphics3D.Primitives;
using Beutl.Graphics3D.Skyboxes;
using Beutl.Media;
using Beutl.ProjectSystem;
using Beutl.ViewModels;
using Beutl.Views;
using static Beutl.Docs.Screenshots.SampleProject;
using static Beutl.Docs.Screenshots.Scenarios;

namespace Beutl.Docs.Screenshots;

// The preview of the editor: its controls, overlays and handles.
internal static class PreviewScreenshots
{
    private static EditorConfig Config => ScreenshotApp.Instance.Configuration.EditorConfig;

    public static IReadOnlyDictionary<string, Func<string, Task>> All { get; } = new Dictionary<string, Func<string, Task>>
    {
        ["preview-controls"] = Controls,
        ["preview-guides"] = Guides,
        ["preview-onion-skin"] = OnionSkin,
        ["preview-checkerboard"] = Checkerboard,
        ["preview-effect-comparison"] = EffectComparison,
        ["preview-effect-handles"] = EffectHandles,
        ["preview-3d-editing"] = Edit3D,
        ["preview-action-bar"] = ActionBar,
        ["preview-motion-path"] = MotionPath,
    };

    private static async Task Capture(SampleProject project, double seconds, string output, Func<PlayerView, Task>? prepare = null)
    {
        var view = new PlayerView { DataContext = project.Editor.Player };
        using var host = new CaptureHost(view, 960, 600);
        await project.RenderPreviewAsync(seconds);
        if (prepare != null) await prepare(view);
        await host.WaitUntilStableAsync();
        await host.SaveAsync(output);
        view.DataContext = null;
    }

    private static async Task Controls(string output)
    {
        await using var project = await SampleProject.Create();
        await project.AddPictureAsync("Lake.png", SamplePicture.Lake, 0, 8, 0);
        var title = await project.AddTitleAsync(0, 8, 1, size: 180);
        project.Scene.Markers.Add(new SceneMarker(MediaTime.FromSeconds(1.5), "Title", Colors.Orange));
        project.Scene.Markers.Add(new SceneMarker(MediaTime.FromSeconds(6), "Ending", Colors.MediumSeaGreen));
        project.Select(title);
        await Capture(project, 3, output);
    }

    // The bar shows beside what is selected in the preview itself, so the title is clicked there.
    private static async Task ActionBar(string output)
    {
        await using var project = await SampleProject.Create();
        await project.AddPictureAsync("Lake.png", SamplePicture.Lake, 0, 8, 0);
        await project.AddTitleAsync(0, 8, 1, size: 180);
        var view = new PlayerView { DataContext = project.Editor.Player };
        using var host = new CaptureHost(view, 960, 600);
        await project.RenderPreviewAsync(3);
        await host.WaitUntilStableAsync();
        var frame = view.GetVisualDescendants().OfType<Control>().Single(part => part.Name == "framePanel" || part.Name == "image");
        var middle = CaptureHost.Bounds(frame, host.Window).Center;
        // On the stem of the B: between the letters, the click would pick the picture behind.
        middle = middle.WithX(middle.X - 145);
        host.Window.MouseDown(middle, MouseButton.Left);
        host.Window.MouseUp(middle, MouseButton.Left);
        Settle();
        host.MovePointerAway();
        await host.WaitUntilStableAsync();
        if (!view.GetVisualDescendants().OfType<Control>().Any(part => part.Name == "selectionBar" && part.IsEffectivelyVisible))
            throw new InvalidOperationException("The preview shows no action bar.");
        await host.SaveAsync(output);
        view.DataContext = null;
    }

    private static async Task MotionPath(string output)
    {
        await using var project = await SampleProject.Create();
        var position = new TranslateTransform();
        position.X.SetKeyFrameAnimation(TimelineScreenshots.Keys((0, -420, null), (3, 0, new SineEaseInOut()), (6, 420, new SineEaseInOut())));
        position.Y.SetKeyFrameAnimation(TimelineScreenshots.Keys((0, 180, null), (3, -200, new SineEaseInOut()), (6, 120, new SineEaseInOut())));
        var ball = new EllipseShape { Width = { Value = 150 }, Height = { Value = 150 }, Fill = { Value = new SolidColorBrush(0xFFF97316) } };
        ball.Transform.Value = position;
        var element = await project.AddObjectAsync(ball, Text("Ball", "ボール"), 0, 8, 0);
        project.Select(element);
        await Capture(project, 2, output);
    }

    private static async Task Guides(string output)
    {
        await using var project = await SampleProject.Create();
        using var enabled = Set(Config.IsPreviewGuideEnabled, true);
        using var kinds = Set(Config.PreviewGuideKinds,
            PreviewGuideKinds.TitleSafe | PreviewGuideKinds.ActionSafe | PreviewGuideKinds.CenterCross | PreviewGuideKinds.RuleOfThirds);
        await project.AddPictureAsync("Lake.png", SamplePicture.Lake, 0, 8, 0);
        await Capture(project, 3, output);
    }

    // A ball in flight, far enough from frame to frame to tell the ghosts apart.
    private static async Task OnionSkin(string output)
    {
        await using var project = await SampleProject.Create();
        using var enabled = Set(Config.IsOnionSkinEnabled, true);
        using var previous = Set(Config.OnionSkinPrevCount, 3);
        using var next = Set(Config.OnionSkinNextCount, 2);
        var position = new TranslateTransform();
        position.X.SetKeyFrameAnimation(TimelineScreenshots.Keys((0, -560, null), (1, 1960, new LinearEasing())));
        position.Y.SetKeyFrameAnimation(TimelineScreenshots.Keys((0, 220, null), (0.2, -180, new QuadraticEaseOut()), (0.4, 220, new QuadraticEaseIn())));
        var ball = new EllipseShape { Width = { Value = 150 }, Height = { Value = 150 }, Fill = { Value = new SolidColorBrush(0xFFF97316) } };
        ball.Transform.Value = position;
        await project.AddObjectAsync(ball, Text("Ball", "ボール"), 0, 8, 1);
        await Capture(project, 7 / 30d, output);
    }

    private static async Task Checkerboard(string output)
    {
        await using var project = await SampleProject.Create();
        using var enabled = Set(Config.IsPreviewCheckerboardEnabled, true);
        var text = CreateText("Beutl", 260);
        text.Fill.Value = new LinearGradientBrush
        {
            GradientStops = { new GradientStop(Color.Parse("#FF38BDF8"), 0), new GradientStop(Color.Parse("#FF6366F1"), 1) }
        };
        await project.AddObjectAsync(text, Text("Title", "タイトル"), 0, 8, 0);
        await Capture(project, 3, output);
    }

    private static async Task EffectComparison(string output)
    {
        await using var project = await SampleProject.Create();
        var element = await project.AddPictureAsync("Lake.png", SamplePicture.Lake, 0, 8, 0);
        var grading = new ColorGrading
        {
            Exposure = { Value = 0.2f },
            Saturation = { Value = -100 }
        };
        Effects(element).Add(grading);
        await Capture(project, 3, output, _ =>
        {
            PlayerViewModel player = project.Editor.Player;
            DesktopInternals.Method(typeof(PlayerViewModel), "ToggleEffectComparison").Invoke(player, null);
            // What a click on the effect's header in the property editor calls.
            if (!(bool)DesktopInternals.Method(typeof(PlayerViewModel), "Beutl.Editor.Components.PropertyEditors.IEffectComparisonSelection.TryChooseComparisonEffect")
                    .Invoke(player, [grading])!)
                throw new InvalidOperationException("The effect was not taken for the comparison.");
            return Task.CompletedTask;
        });
    }

    private static async Task EffectHandles(string output)
    {
        await using var project = await SampleProject.Create();
        var element = await project.AddPictureAsync("Meadow.png", SamplePicture.Meadow, 0, 8, 0);
        var picture = element.Objects.OfType<Drawable>().Single();
        picture.Transform.Value = new ScaleTransform { Scale = { Value = 70 } };
        var corners = new CornerPin
        {
            TopLeft = { Value = new RelativePoint(0.1f, 0.05f, RelativeUnit.Relative) },
            TopRight = { Value = new RelativePoint(0.98f, 0.2f, RelativeUnit.Relative) },
            BottomRight = { Value = new RelativePoint(0.94f, 0.86f, RelativeUnit.Relative) },
            BottomLeft = { Value = new RelativePoint(0.02f, 0.98f, RelativeUnit.Relative) }
        };
        Effects(element).Add(corners);
        project.Select(element);
        await Capture(project, 3, output, _ =>
        {
            project.Service<IEditorSelection>().Select(corners);
            return Task.CompletedTask;
        });
    }

    private static async Task Edit3D(string output)
    {
        await using var project = await SampleProject.Create();
        var (scene, cube) = CreateScene3D();
        await project.AddObjectAsync(scene, Text("3D Scene", "3D シーン"), 0, 8, 0);
        await Capture(project, 3, output, _ =>
        {
            PlayerViewModel player = project.Editor.Player;
            player.IsCameraMode.Value = true;
            player.SelectGizmoMode(GizmoMode.Translate);
            DesktopInternals.Method(typeof(PlayerViewModel), "Set3DSelection").Invoke(player, [scene, new Object3D[] { cube }, cube]);
            return Task.CompletedTask;
        });
    }

    internal static (Scene3D Scene, Cube3D Cube) CreateScene3D()
    {
        // One unit is a pixel, and Y points down.
        var scene = new Scene3D
        {
            Camera = { Value = new PerspectiveCamera { Position = { Value = new Vector3(420, -520, -900) }, Target = { Value = new Vector3(0, -70, 0) }, FieldOfView = { Value = 45 } } },
            Skybox = { Value = new ProceduralSkybox() }
        };
        scene.Lights.Add(new DirectionalLight3D { CastsShadow = { Value = true } });
        var cube = new Cube3D { Name = { Value = Text("Cube", "立方体") }, Material = { Value = Material(0xFF2563EB) }, Position = { Value = new Vector3(-170, -100, 0) } };
        scene.Objects.Add(new Plane3D { Material = { Value = Material(0xFFE2E8F0) } });
        scene.Objects.Add(cube);
        scene.Objects.Add(new Sphere3D { Material = { Value = Material(0xFFF97316) }, Position = { Value = new Vector3(170, -100, 60) } });
        return (scene, cube);
    }

    internal static PBRMaterial Material(uint color, float metallic = 0, float roughness = 0.45f)
        => new() { Albedo = { Value = Color.FromUInt32(color) }, Metallic = { Value = metallic }, Roughness = { Value = roughness } };

    internal static ICoreList<FilterEffect> Effects(Element element)
        => ((FilterEffectGroup)element.Objects.OfType<Drawable>().Single().FilterEffect.Value!).Children;
}
