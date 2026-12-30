using System.Numerics;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.VisualTree;
using Beutl.Animation;
using Beutl.Animation.Easings;
using Beutl.Editor.Components.GraphEditorTab;
using Beutl.Editor.Components.GraphEditorTab.ViewModels;
using Beutl.Editor.Components.GraphEditorTab.Views;
using Beutl.Editor.Components.LibraryTab;
using Beutl.Editor.Components.LibraryTab.Views;
using Beutl.Editor.Components.NodeGraphTab.ViewModels;
using Beutl.Editor.Components.NodeGraphTab.Views;
using Beutl.Graphics.Effects;
using Beutl.Graphics.Shapes;
using Beutl.Media;
using Beutl.NodeGraph;
using Beutl.NodeGraph.Nodes;
using Beutl.NodeGraph.Nodes.Shaders;
using Beutl.Testing.Headless;
using static Beutl.Docs.Screenshots.SampleProject;
using static Beutl.Docs.Screenshots.Scenarios;

namespace Beutl.Docs.Screenshots;

// The tabs that pick and connect things: the library, the graph editor and the node graph.
internal static partial class ToolTabScreenshots
{
    private static async Task Library(string kind, string output, string? search = null)
    {
        await using var project = await SampleProject.Create();
        // The galleries draw their tiles on what the scene holds.
        await project.AddPictureAsync("Lake.png", SamplePicture.Lake, 0, 4, 0);
        var second = await project.AddPictureAsync("Meadow.png", SamplePicture.Meadow, 4, 4, 0);
        project.Select(second);
        await project.RenderPreviewAsync(5);
        await Capture(project.Editor, LibraryTabExtension.Instance, 620, 560, output, (_, view, _) =>
        {
            ShowLibraryTab(view, kind);
            if (search != null)
                view.GetVisualDescendants().OfType<TextBox>().Single(box => box.Name == "SearchBox").Text = search;
            return Task.CompletedTask;
        });
    }

    // Since b-editor/beutl#6479 the library has a tab for each kind of entry. The tabs are found by the kind they list.
    public static void ShowLibraryTab(Control view, string kind)
    {
        view.FindControl<Carousel>("carousel")!.PageTransition = null;
        var tabs = view.FindControl<TabStrip>("tabStrip")!;
        tabs.SelectedItem = tabs.Items.OfType<TabStripItem>()
            .Single(item => DesktopInternals.Property<object>(item.Tag!, "Kind").ToString() == kind);
        Settle();
    }

    // A shape that springs into place, with the curve and the values of the spring.
    private static async Task GraphSpring(string output)
    {
        await using var project = await SampleProject.Create();
        var shape = new RectShape();
        var animation = TimelineScreenshots.Keys((0, 80, null), (3, 420, new SpringEasing(1, 60, 5)));
        shape.Width.SetKeyFrameAnimation(animation);
        var element = await project.AddObjectAsync(shape, Text("Rectangle", "長方形"), 0, 6, 0);
        project.Editor.HistoryManager.Commit();
        using var model = new GraphEditorTabViewModel(project.Editor);
        model.Element.Value = element;
        model.Select(animation);
        var graph = model.SelectedAnimation.Value!;
        graph.Options.Value = graph.Options.Value with { Scale = 1.4f, Offset = Vector2.Zero };
        graph.SelectedView.Value!.SetSelection([animation.KeyFrames[1]]);
        var view = new GraphEditorTabView { DataContext = model };
        using var host = new CaptureHost(view, 1120, 560);
        HeadlessTestHelpers.Click(host.Window.GetVisualDescendants().OfType<Button>().Single(button => button.Name == "SpringButton"));
        host.MovePointerAway();
        await host.WaitUntilStableAsync();
        await host.SaveAsync(output);
        view.DataContext = null;
    }

    // The same move as a value and as a speed is easier to compare with an eased one.
    private static async Task GraphSpeed(string output)
    {
        await using var project = await SampleProject.Create();
        var shape = new RectShape();
        var animation = TimelineScreenshots.Keys((0, 120, null), (2, 420, new CubicEaseInOut()), (4, 180, new SineEaseInOut()));
        shape.Width.SetKeyFrameAnimation(animation);
        var element = await project.AddObjectAsync(shape, Text("Rectangle", "長方形"), 0, 6, 0);
        project.Editor.HistoryManager.Commit();
        using var model = new GraphEditorTabViewModel(project.Editor);
        model.Element.Value = element;
        model.Select(animation);
        var graph = model.SelectedAnimation.Value!;
        graph.Options.Value = graph.Options.Value with { Scale = 1.2f, Offset = Vector2.Zero };
        var view = new GraphEditorTabView { DataContext = model };
        using var host = new CaptureHost(view, 1120, 480);
        host.Window.GetVisualDescendants().OfType<ComboBox>().Single(box => box.Name == "GraphTypePicker").SelectedIndex = 1;
        Settle();
        await host.WaitUntilStableAsync();
        await host.SaveAsync(output);
        view.DataContext = null;
    }

    // The pass of the guide, with code that shifts the colors apart.
    private static async Task NodeGraphShader(string output)
    {
        await using var project = await SampleProject.Create();
        var element = await project.AddPictureAsync("Lake.png", SamplePicture.Lake, 0, 8, 0);
        var input = new FilterEffectInputNode { Position = { Value = (30, 60) } };
        var pass = new ShaderFullscreenPassNode { Position = { Value = (290, 30) } };
        var result = new OutputNode { Position = { Value = (720, 60) } };
        var effect = new NodeGraphFilterEffect();
        GraphModel graph = effect.Model.Value!;
        graph.Nodes.Clear();
        graph.Nodes.AddRange([input, pass, result]);
        graph.Connect(pass.Items.OfType<IInputPort>().Single(port => port.Name.Value.EndsWith("source")), input.Output);
        graph.Connect(result.InputPort, pass.Items.OfType<IOutputPort>().Single(port => port.Name.Value.EndsWith("color")));
        PreviewScreenshots.Effects(element).Add(effect);
        await project.RenderPreviewAsync(2);
        using var model = new NodeGraphViewModel(graph, project.Editor);
        var view = new NodeGraphView { DataContext = model };
        using var host = new CaptureHost(view, 980, 620);
        await host.WaitUntilStableAsync();
        await host.SaveAsync(output);
        view.DataContext = null;
    }
}
