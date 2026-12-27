using System.Diagnostics;
using System.Numerics;
using System.Reactive.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Platform;
using Avalonia.Platform.Storage;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Beutl.Animation;
using Beutl.Animation.Easings;
using Beutl.Controls.PropertyEditors;
using Beutl.Editor.Components.GraphEditorTab.ViewModels;
using Beutl.Editor.Components.GraphEditorTab.Views;
using Beutl.Editor.Components.Helpers;
using Beutl.Editor.Components.LibraryTab.ViewModels;
using Beutl.Editor.Components.LibraryTab.Views;
using Beutl.Editor.Components.LibraryTab.Views.LibraryViews;
using Beutl.Editor.Components.PropertyEditors.ViewModels;
using Beutl.Editor.Components.PropertyEditors.Views;
using Beutl.Editor.Components.TimelineTab.ViewModels;
using Beutl.Editor.Components.TimelineTab.Views;
using Beutl.Editor.PropertyEditors;
using Beutl.Editor.Services;
using Beutl.Graphics.Effects;
using Beutl.Graphics.Shapes;
using Beutl.Graphics.Transformation;
using Beutl.Language;
using Beutl.ProjectSystem;
using Beutl.Services;
using Beutl.Testing.Headless;
using Beutl.ViewModels;
using Beutl.ViewModels.Dock;
using Beutl.Views;
using Beutl.Extensibility;
using FluentAvalonia.UI.Controls;
using SkiaSharp;
using static Beutl.Docs.Screenshots.Scenarios;
using Path = Avalonia.Controls.Shapes.Path;

namespace Beutl.Docs.Screenshots;

// The ten get-started operation videos. Each scenario starts from the sample project in a prepared
// state, then performs the documented operation with real pointer input on the actual editor window
// (frame-counted, see VideoRecorder), so a UI change breaks the scenario instead of silently
// recording something else. The one exception is file-drag-and-drop: there is no OS file manager in
// a headless window, so the drop is delivered through Avalonia's own DragDrop API with a real local
// file, which is the same entry point an OS drag uses.
internal static class VideoScenarios
{
    public static async Task Record(string id, string output)
    {
        switch (id)
        {
            case "timeline-drag-and-drop": await TimelineDragAndDrop(output); break;
            case "timeline-right-click": await TimelineRightClick(output); break;
            case "file-drag-and-drop": await FileDragAndDrop(output); break;
            case "add-effect-in-property-editor": await AddEffectInPropertyEditor(output); break;
            case "add-effect-via-library": await AddEffectViaLibrary(output); break;
            case "add-transform": await AddTransform(output); break;
            case "move-element": await MoveElement(output); break;
            case "enable-animation": await EnableAnimation(output); break;
            case "edit-keyframe": await EditKeyframe(output); break;
            case "easing": await Easing(output); break;
            default: throw new ArgumentException($"Unknown video scenario: {id}");
        }
    }

    private static async Task TimelineDragAndDrop(string output)
    {
        await using var fixture = await EditorFixture.Create(includeElements: false);
        await using var session = new VideoSession(fixture, output);
        session.SetTimelineScale();
        var item = await session.PrepareLibraryItemAsync(typeof(RectShape));
        var target = session.TimelinePoint(2, 1);
        await session.HoldAsync(0.8);
        await session.DragControlAsync(item, null, target, 1.8);
        await session.WaitUntilAsync(() => fixture.Scene.Children.Count == 1, "The dropped rectangle was not added to the scene.");
        await session.SeekPreviewAsync(3);
        await session.HoldAsync(1.6);
        var element = fixture.Scene.Children.Single();
        if (element.Objects.OfType<RectShape>().SingleOrDefault() == null
            || element.Start.Value != MediaTime.FromSeconds(2))
            throw new InvalidOperationException("The library drop did not create the rectangle element at 2s.");
    }

    private static async Task TimelineRightClick(string output)
    {
        await using var fixture = await EditorFixture.Create(includeElements: false);
        await using var session = new VideoSession(fixture, output);
        session.SetTimelineScale();
        var panel = session.TimelinePanel;
        if (panel.ContextFlyout is FAMenuFlyout flyout) flyout.Popup.ShouldUseOverlayLayer = true;
        var target = session.TimelinePoint(2, 1);
        await session.HoldAsync(0.8);
        await session.ClickPointAsync(target, MouseButton.Right, 0.7, 0.9);
        await session.WaitUntilAsync(() =>
            session.Window.GetVisualDescendants().OfType<FAMenuFlyoutSubItem>()
                .Any(item => item.IsEffectivelyVisible && item.Text == Strings.AddElement),
            "The timeline context menu did not open.");
        var addElement = session.Window.GetVisualDescendants().OfType<FAMenuFlyoutSubItem>()
            .Single(item => item.IsEffectivelyVisible && item.Text == Strings.AddElement);
        await session.ClickControlAsync(addElement, seconds: 0.6);
        await session.WaitUntilAsync(() =>
            session.Window.GetVisualDescendants().OfType<FAMenuFlyoutItem>()
                .Any(item => item.IsEffectivelyVisible && item.Text == GraphicsStrings.RectShape),
            "The Add Element submenu did not list Rectangle.");
        var rectangle = session.Window.GetVisualDescendants().OfType<FAMenuFlyoutItem>()
            .Single(item => item.IsEffectivelyVisible && item.Text == GraphicsStrings.RectShape);
        await session.ClickControlAsync(rectangle, seconds: 0.6);
        await session.WaitUntilAsync(() => fixture.Scene.Children.Count == 1, "The menu did not create an element.");
        await session.SeekPreviewAsync(3);
        await session.HoldAsync(1.6);
        var element = fixture.Scene.Children.Single();
        if (element.Objects.OfType<RectShape>().SingleOrDefault() == null
            || element.Start.Value != MediaTime.FromSeconds(2))
            throw new InvalidOperationException("The context menu did not create the rectangle element at 2s.");
    }

    private static async Task FileDragAndDrop(string output)
    {
        await using var fixture = await EditorFixture.Create(includeElements: false);
        await using var session = new VideoSession(fixture, output);
        session.SetTimelineScale();
        string file = CreateSampleImage();
        var target = session.TimelinePoint(2, 1);
        await session.HoldAsync(0.8);
        await session.MoveToAsync(new Point(500, 300), 0.8);
        await session.MoveToAsync(target, 1.6);
        await session.HoldAsync(0.5);

        // Avalonia's headless DragDrop entry point: the same DragOver/Drop routing an OS file drag
        // takes, with a real local PNG as the dragged file.
        using var storageFile = await session.Window.StorageProvider.TryGetFileFromPathAsync(file)
            ?? throw new InvalidOperationException($"The headless storage provider did not resolve '{file}'.");
        using var transfer = new DataTransfer();
        transfer.Add(DataTransferItem.CreateFile(storageFile));
        session.Window.DragDrop(target, RawDragEventType.DragOver, transfer, DragDropEffects.Copy);
        Settle();
        await session.HoldAsync(0.6);
        session.Window.DragDrop(target, RawDragEventType.Drop, transfer, DragDropEffects.Copy);
        await session.WaitUntilAsync(() => fixture.Scene.Children.Count == 1, "The dropped file was not added to the scene.", realSeconds: 30);
        await session.SeekPreviewAsync(3);
        await session.HoldAsync(1.6);
        var element = fixture.Scene.Children.Single();
        if (element.Start.Value != MediaTime.FromSeconds(2))
            throw new InvalidOperationException("The file drop did not create the element at 2s.");
    }

    private static async Task AddEffectInPropertyEditor(string output)
    {
        await using var fixture = await EditorFixture.Create();
        await using var session = new VideoSession(fixture, output);
        var section = session.EffectSection();
        var add = section.FindControl<Button>("addButton")
            ?? throw new InvalidOperationException("The effects section has no add button.");
        await session.HoldAsync(0.8);
        await session.ClickControlAsync(add, seconds: 0.6, holdAfter: 0);
        await session.WaitUntilAsync(() =>
            session.Window.GetVisualDescendants().OfType<LibraryItemPickerFlyoutPresenter>().Any(p => p.IsEffectivelyVisible),
            "The filter effect picker did not open.");
        var presenter = session.Window.GetVisualDescendants().OfType<LibraryItemPickerFlyoutPresenter>()
            .Single(p => p.IsEffectivelyVisible);
        // Switch to the list display off-record: tile mode plays animated thumbnails from
        // background renders, whose progress cannot be reproduced frame-for-frame.
        var showTiles = presenter.GetVisualDescendants().OfType<ToggleButton>()
            .Single(button => button.Name == "ShowTilesButton");
        if (showTiles.IsChecked == true) HeadlessTestHelpers.Click(showTiles);
        // The picker's scrollbars fade on an idle timer, and long item names marquee-scroll:
        // both advance in wall-clock time and cannot be reproduced frame-for-frame.
        foreach (var scroll in presenter.GetVisualDescendants().OfType<ScrollViewer>())
        {
            scroll.HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden;
            scroll.VerticalScrollBarVisibility = ScrollBarVisibility.Hidden;
        }
        foreach (var marquee in presenter.GetVisualDescendants().OfType<Beutl.Controls.MarqueeTextBlock>())
            marquee.IsMarqueeActive = false;
        Settle();
        session.PumpAnimations();
        await session.HoldAsync(0.5);
        // Blur is the first row in list mode, so it is clicked directly: typing into the search
        // box would rest on its 100 ms wall-clock debounce, which lands on different recorded
        // frames depending on how fast each frame happened to render.
        await session.WaitUntilAsync(() => FindPickerItem(session, typeof(Blur)) != null && !presenter.IsBusy,
            "Blur did not appear in the effect picker.");
        session.PumpAnimations();
        // The list can rebuild while the pointer travels, so confirm the row is actually
        // selected before accepting. Retries click off-record: a recorded retry would change
        // the frame count between runs, which is exactly what reproducibility forbids.
        var blurRow = FindPickerItem(session, typeof(Blur))!;
        await session.ClickControlAsync(blurRow, seconds: 0.6);
        for (int attempt = 0; !blurRow.IsSelected && attempt < 3; attempt++)
        {
            blurRow = FindPickerItem(session, typeof(Blur))!;
            HeadlessTestHelpers.Click(blurRow);
            Settle();
        }
        if (!blurRow.IsSelected)
            throw new InvalidOperationException("Blur could not be selected in the effect picker.");
        var accept = presenter.GetVisualDescendants().OfType<Button>().Single(button => button.Name == "AcceptButton");
        await session.ClickControlAsync(accept, seconds: 0.6);
        try
        {
            await session.WaitUntilAsync(() => BlurChildren(fixture).Count() == 1, "Blur was not added to the rectangle.", realSeconds: 5);
        }
        catch (TimeoutException) when (presenter.IsEffectivelyVisible)
        {
            HeadlessTestHelpers.Click(accept);
            await session.WaitUntilAsync(() => BlurChildren(fixture).Count() == 1, "Blur was not added to the rectangle.");
        }
        await session.ScrollIntoViewAsync(session.EffectRow());
        await session.HoldAsync(1.6);
    }

    private static async Task AddEffectViaLibrary(string output)
    {
        await using var fixture = await EditorFixture.Create();
        await using var session = new VideoSession(fixture, output);
        var section = session.EffectSection();
        var item = await session.PrepareLibraryItemAsync(typeof(Blur));
        var target = CenterOf(section, session.Window);
        await session.HoldAsync(0.8);
        await session.DragControlAsync(item, null, target, 1.8);
        await session.WaitUntilAsync(() => BlurChildren(fixture).Count() == 1, "Dropping Blur did not add it to the rectangle.");
        await session.ScrollIntoViewAsync(session.EffectRow());
        await session.HoldAsync(1.6);
    }

    // The page shows this video beside the handles of the preview: a drag of the body moves the object, a corner
    // resizes it, and a drag just outside a corner rotates it.
    private static async Task AddTransform(string output)
    {
        await using var fixture = await EditorFixture.Create();
        await using var session = new VideoSession(fixture, output);
        await session.SeekPreviewAsync(2);
        await session.HoldAsync(0.8);

        // Left of the title, which lies over the middle of the rectangle.
        var corners = session.HandleCorners();
        var body = Between(Between(corners[0], corners[3], 0.8), Between(corners[1], corners[2], 0.8), 0.12);
        await session.DragPointAsync(body, body + new Avalonia.Vector(-70, -30));
        await session.HoldAsync(0.6);

        corners = session.HandleCorners();
        await session.DragPointAsync(corners[2], corners[2] + (corners[2] - corners[0]) * 0.3);
        await session.HoldAsync(0.6);

        corners = session.HandleCorners();
        var center = Between(corners[0], corners[2], 0.5);
        var outward = corners[1] - center;
        var from = corners[1] + outward * (12 / Math.Sqrt(outward.X * outward.X + outward.Y * outward.Y));
        var turned = from - center;
        double angle = Math.PI / 9;
        await session.DragPointAsync(from, center + new Avalonia.Vector(
            turned.X * Math.Cos(angle) - turned.Y * Math.Sin(angle),
            turned.X * Math.Sin(angle) + turned.Y * Math.Cos(angle)));
        await session.HoldAsync(1.6);

        var transforms = Transforms(fixture).ToArray();
        var translate = transforms.OfType<TranslateTransform>().SingleOrDefault();
        var scale = transforms.OfType<ScaleTransform>().SingleOrDefault();
        var rotation = transforms.OfType<RotationTransform>().SingleOrDefault();
        if (translate is null || translate.X.Value >= 0 || scale is null || scale.ScaleX.Value <= 100
            || rotation is null || rotation.Rotation.Value <= 5)
            throw new InvalidOperationException("The handles did not move, resize and rotate the rectangle: "
                + $"{translate?.X.Value}, {scale?.ScaleX.Value}, {rotation?.Rotation.Value}.");

        static Point Between(Point a, Point b, double at) => a + (b - a) * at;
    }

    private static async Task MoveElement(string output)
    {
        await using var fixture = await EditorFixture.Create();
        await using var session = new VideoSession(fixture, output);
        var timeline = session.SetTimelineScale();
        var element = fixture.RectangleElement!;
        var view = session.ElementView(element);
        var border = view.FindControl<Border>("border")
            ?? throw new InvalidOperationException("The rectangle element has no clip border.");
        var from = CenterOf(border, session.Window);
        double pixels = (MediaTime.FromSeconds(1)).TimeToPixel(timeline.Options.Value.Scale);
        var to = new Point(from.X + pixels, from.Y);
        await session.HoldAsync(0.8);
        await session.DragControlAsync(border, null, to, 1.8);
        await session.WaitUntilAsync(() => element.Start.Value == MediaTime.FromSeconds(1),
            "Dragging the element did not move it to 1s.");
        await session.HoldAsync(1.6);
    }

    private static async Task EnableAnimation(string output)
    {
        await using var fixture = await EditorFixture.Create();
        await using var session = new VideoSession(fixture, output);
        var shape = fixture.RectShape!;
        var menu = session.PropertyMenu(shape.Id.Value, "Height");
        var button = menu.GetVisualDescendants().OfType<Button>().Single();
        await session.HoldAsync(0.8);
        // The diamond beside a number turns animation on, with a keyframe at the playhead.
        await session.ClickControlAsync(button, seconds: 0.7);
        await session.WaitUntilAsync(() => ((PropertyEditorViewModel)session.PropertyMenu(shape.Id.Value, "Height").DataContext!).HasAnimation.Value, "Animation was not enabled on Height.");
        await session.HoldAsync(1.6);
    }

    private static async Task EditKeyframe(string output)
    {
        await using var fixture = await EditorFixture.Create();
        await using var session = new VideoSession(fixture, output);
        var animation = fixture.WidthAnimation!;
        var menu = session.PropertyMenu(fixture.RectShape!.Id.Value, "Width");
        var button = menu.GetVisualDescendants().OfType<Button>().Single();
        await session.HoldAsync(0.8);
        // The playhead is at 2s in the fixture; clicking the diamond toggles the keyframe there.
        await session.ClickControlAsync(button, seconds: 0.7);
        await session.WaitUntilAsync(() => animation.KeyFrames.Count == 3, "Clicking the diamond did not add a keyframe at 2s.");
        if (animation.KeyFrames[1].KeyTime.Value != MediaTime.FromSeconds(2))
            throw new InvalidOperationException("The added keyframe is not at the playhead (2s).");
        await session.HoldAsync(1.2);
        await session.ClickControlAsync(button, seconds: 0.7);
        await session.WaitUntilAsync(() => animation.KeyFrames.Count == 2, "Clicking the diamond again did not remove the keyframe.");
        await session.HoldAsync(1.6);
    }

    private static async Task Easing(string output)
    {
        await using var fixture = await EditorFixture.Create();
        await using var session = new VideoSession(fixture, output);
        var editor = fixture.Editor;
        var graph = new GraphEditorTabViewModel(editor);
        graph.Element.Value = fixture.RectangleElement;
        graph.Select(fixture.WidthAnimation);
        graph.SelectedAnimation.Value!.Options.Value = graph.SelectedAnimation.Value.Options.Value
            with { Scale = 1.2f, Offset = Vector2.Zero };
        editor.DockHost.OpenToolTab(graph, editor.DockHost.Factory.GetAnchoredDock(DockAnchor.Bottom));
        Settle();
        await session.WaitUntilAsync(() =>
            session.Window.GetVisualDescendants().OfType<GraphEditorView>().Any(view => view.IsEffectivelyVisible),
            "The graph editor did not open.");
        var library = session.Window.GetVisualDescendants().OfType<LibraryTabView>().Single(view => view.IsEffectivelyVisible);
        library.FindControl<Carousel>("carousel")!.PageTransition = null;
        library.FindControl<TabStrip>("tabStrip")!.SelectedIndex = 1;
        Settle();
        DisableWindowAnimations(session.Window);
        await session.WaitUntilAsync(() =>
            session.Window.GetVisualDescendants().OfType<EasingsView>().Any(view => view.IsEffectivelyVisible),
            "The easings page did not open.");
        var (itemControl, easingType) = session.EasingItem();
        var graphView = session.Window.GetVisualDescendants().OfType<GraphEditorView>().Single(view => view.IsEffectivelyVisible);
        var key = graphView.GetVisualDescendants().OfType<Path>()
            .Where(path => path.Name == "KeyTimeIcon" && path.IsEffectivelyVisible)
            .OrderByDescending(path => ((GraphEditorKeyFrameViewModel)path.DataContext!).Model.KeyTime.Value.Flicks)
            .First();
        var target = CenterOf(key, session.Window);
        await session.HoldAsync(0.8);
        await session.DragControlAsync(itemControl, null, target, 1.8);
        await session.WaitUntilAsync(() =>
            fixture.WidthAnimation!.KeyFrames[1].Easing.Value?.GetType() == easingType,
            "Dropping the easing did not change the keyframe easing.");
        await session.HoldAsync(1.6);
    }

    private static IEnumerable<Blur> BlurChildren(EditorFixture fixture)
    {
        var group = fixture.RectShape!.FilterEffect.Value as FilterEffectGroup;
        return group?.Children.OfType<Blur>() ?? [];
    }

    private static IEnumerable<Transform> Transforms(EditorFixture fixture)
    {
        var drawable = (Beutl.Graphics.Drawable)fixture.RectangleElement!.Objects[0];
        var group = (TransformGroup)drawable.Transform.Value!;
        return group.Children;
    }

    private static ListBoxItem? FindPickerItem(VideoSession session, Type implementationType)
    {
        return session.Window.GetVisualDescendants().OfType<ListBoxItem>()
            .SingleOrDefault(item => item.IsEffectivelyVisible
                && item.DataContext is PinnableLibraryItem { UserData: SingleTypeLibraryItem single }
                && single.ImplementationType == implementationType);
    }

    private static Point CenterOf(Control control, Window window)
    {
        Point center = control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), window)
            ?? throw new InvalidOperationException("The control is not attached to the window.");
        if (!new Rect(window.ClientSize).Contains(center))
            throw new InvalidOperationException($"The control center {center} is outside the window.");
        return center;
    }

    private static string CreateSampleImage()
    {
        string path = System.IO.Path.Combine(BeutlHomeIsolation.CurrentHome!, "samples", "sample.png");
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path)!);
        using var bitmap = new SKBitmap(320, 240);
        using (var canvas = new SKCanvas(bitmap))
        {
            canvas.Clear(new SKColor(0xFF, 0xFF, 0xFF));
            using var paint = new SKPaint { Color = new SKColor(0x25, 0x63, 0xEB), Style = SKPaintStyle.Fill };
            canvas.DrawRect(new SKRect(80, 60, 240, 180), paint);
        }
        using var stream = File.Create(path);
        using var encoded = bitmap.Encode(SKEncodedImageFormat.Png, 100);
        encoded.SaveTo(stream);
        return path;
    }

    private sealed class VideoSession : IAsyncDisposable
    {
        public VideoSession(EditorFixture fixture, string output)
        {
            Fixture = fixture;
            var view = new EditView { DataContext = fixture.Editor };
            Window = new Window
            {
                Width = 1500,
                Height = 900,
                WindowDecorations = WindowDecorations.None,
                Content = view
            };
            ScreenshotApp.Instance.SetHostServices(Window);
            // Flyouts render into the captured window instead of their own top level.
            Window.Styles.Add(new Style(style => style.OfType<Popup>())
            {
                Setters = { new Setter(Popup.ShouldUseOverlayLayerProperty, true) }
            });
            // Tooltips open after a real-time delay, so a run-dependent one could cover the result.
            ToolTip.SetServiceEnabled(Window, false);
            Window.SetRenderScaling(1);
            Window.Show();
            Settle();
            DisableWindowAnimations(Window);
            // Let attach-time motion (panel reveals, scrollbar fades) finish in real time before
            // the recorder stops the animation clock: freezing it mid-flight would record a
            // wall-clock dependent phase in the first frames. Pumping render ticks (not sleeping,
            // which would stall the dispatcher) lets the animations actually progress.
            var settleWatch = Stopwatch.StartNew();
            while (settleWatch.ElapsedMilliseconds < 4000)
            {
                Settle();
                HeadlessTestHelpers.Render(1);
            }
            Settle();
            Pointer = new Point(500, 300);
            Recorder = new VideoRecorder(Window, output, () => Pointer);
        }

        public EditorFixture Fixture { get; }
        public Window Window { get; }
        public VideoRecorder Recorder { get; }
        public Point Pointer { get; private set; }

        public async ValueTask DisposeAsync()
        {
            // The window must close even when publishing the recording failed.
            Exception? failure = null;
            try
            {
                await Recorder.DisposeAsync();
            }
            catch (Exception exception)
            {
                failure = exception;
            }
            Window.Close();
            Window.Content = null;
            Dispatcher.UIThread.RunJobs();
            if (failure != null) throw failure;
        }

        public Panel TimelinePanel => TimelineView().FindControl<Panel>("TimelinePanel")!;

        public TimelineTabViewModel SetTimelineScale()
        {
            var timeline = Fixture.Editor.FindToolTab<TimelineTabViewModel>()
                ?? throw new InvalidOperationException("The editor's Timeline tab is missing.");
            timeline.Options.Value = timeline.Options.Value with { Scale = 1.2f, Offset = Vector2.Zero };
            TimelineView().FindControl<ScrollViewer>("ContentScroll")!.Offset = default;
            Settle();
            return timeline;
        }

        public Point TimelinePoint(double seconds, int layer)
        {
            var timeline = Fixture.Editor.FindToolTab<TimelineTabViewModel>()!;
            double x = MediaTime.FromSeconds(seconds).TimeToPixel(timeline.Options.Value.Scale);
            double y = (layer + 0.5) * timeline.LayerRowHeight.Value;
            return TimelinePanel.TranslatePoint(new Point(x, y), Window)
                ?? throw new InvalidOperationException("The timeline panel is not attached.");
        }

        public ElementView ElementView(Element element) => Window.GetVisualDescendants().OfType<ElementView>()
            .Single(view => view.IsEffectivelyVisible
                && view.DataContext is ElementViewModel model && model.Model == element);

        // The "Effects" section of the element panel, and the row of the effect that was added to it.
        public ObjectListSection EffectSection() => Window.GetVisualDescendants().OfType<ObjectListSection>()
            .Single(view => view.IsEffectivelyVisible);

        public Control EffectRow() => EffectSection().GetVisualDescendants().OfType<UserControl>()
            .Single(view => view.IsEffectivelyVisible && view.GetType().Name == "ObjectRow");

        // The corners of the handles around the selected object in the preview, clockwise from the top left.
        public Point[] HandleCorners()
        {
            var overlay = Window.GetVisualDescendants().OfType<Control>()
                .Single(view => view.IsEffectivelyVisible && view.GetType().Name == "TransformHandlesOverlay");
            return DesktopInternals.Field<Point[]>(overlay, "_imageCorners")
                .Select(point => overlay.TranslatePoint(point, Window)
                    ?? throw new InvalidOperationException("The preview handles are not attached."))
                .ToArray();
        }

        public async Task DragPointAsync(Point from, Point destination, double seconds = 1.2)
        {
            await MoveToAsync(from, 0.6);
            await DragFromPointerAsync(destination, seconds);
        }

        public PropertyEditorMenu PropertyMenu(Guid owner, string name) => Window.GetVisualDescendants()
            .OfType<PropertyEditorMenu>().Single(view => view.IsEffectivelyVisible
                && view.DataContext is PropertyEditorViewModel vm
                && vm.PropertyAdapter.GetEngineProperty() is { } property
                && property.Name == name && property.GetOwnerObject()?.Id.Value == owner);

        public (Control Item, Type EasingType) EasingItem()
        {
            var easings = Window.GetVisualDescendants().OfType<EasingsView>().Single(view => view.IsEffectivelyVisible);
            var items = easings.FindControl<ItemsControl>("itemsControl")!;
            foreach (object? item in items.ItemsSource!)
            {
                if (item?.GetType() == typeof(SplineEasing)) continue;
                if (item != null && items.ContainerFromItem(item) is { } container && container.IsEffectivelyVisible)
                {
                    container.BringIntoView();
                    Settle();
                    return (container, item.GetType());
                }
            }
            throw new InvalidOperationException("No easing item is realized in the library.");
        }

        // Opens the library's Library page, expands the groups above the item, and returns its row.
        // The demos do not use the Search page: the tree shows viewers where the item is.
        // This is preparation done before recording starts; the recorded operation is the drag.
        public async Task<TreeViewItem> PrepareLibraryItemAsync(Type implementationType)
        {
            var library = Fixture.Editor.FindToolTab<LibraryTabViewModel>()
                ?? throw new InvalidOperationException("The editor's Library tab is missing.");
            var path = FindLibraryPath(library.LibraryItems, implementationType)
                ?? throw new InvalidOperationException($"The library does not list {implementationType.Name}.");
            var view = Window.GetVisualDescendants().OfType<LibraryTabView>().Single(v => v.IsEffectivelyVisible);
            var carousel = view.FindControl<Carousel>("carousel")!;
            carousel.PageTransition = null;
            var page = carousel.Items.OfType<LibraryView>().Single();
            carousel.SelectedItem = page;
            Settle();
            await WaitUntilAsync(() => page.IsEffectivelyVisible, "The library page did not open.");
            ItemsControl parent = page.FindControl<TreeView>("LibraryTree")!;
            foreach (var item in path)
            {
                await WaitUntilAsync(() => parent.ContainerFromItem(item) is TreeViewItem,
                    $"The library tree did not show {item.DisplayName}.");
                var row = (TreeViewItem)parent.ContainerFromItem(item)!;
                row.IsExpanded = item != path[^1];
                Settle();
                parent = row;
            }
            // In the middle of the page, the row shows with its group above and its neighbors below.
            var scroll = parent.GetVisualAncestors().OfType<ScrollViewer>().First();
            double contentY = (parent.TranslatePoint(new Point(0, parent.Bounds.Height / 2), scroll)
                ?? throw new InvalidOperationException("The library row is not attached.")).Y + scroll.Offset.Y;
            scroll.Offset = new Avalonia.Vector(0, Math.Round(Math.Clamp(contentY - scroll.Viewport.Height / 2,
                0, Math.Max(0, scroll.Extent.Height - scroll.Viewport.Height))));
            Settle();
            PumpAnimations();
            return (TreeViewItem)parent;
        }

        // The groups that lead to the item, then the item itself.
        private static LibraryItemViewModel[]? FindLibraryPath(
            IEnumerable<LibraryItemViewModel> items, Type implementationType)
        {
            foreach (var item in items)
            {
                if (item.TryDragDrop().Any(type => type.Item2 == implementationType)) return [item];
                if (FindLibraryPath(item.Children, implementationType) is { } path) return [item, .. path];
            }
            return null;
        }

        public TimelineTabView TimelineView() => Window.GetVisualDescendants().OfType<TimelineTabView>()
            .Single(view => view.IsEffectivelyVisible);

        public Task HoldAsync(double seconds) => Recorder.HoldAsync(seconds);

        // Finishes animations started by the last input (flyout fades, editor reveals) so the
        // following recorded frames start from their end state. Both clocks are advanced:
        // the held animation clock by pumped frames, and wall-clock driven motion by letting
        // real time pass while rendering. Either alone leaves some animations mid-flight,
        // with a run-dependent phase in the next recorded frames.
        public void PumpAnimations()
        {
            var watch = Stopwatch.StartNew();
            while (watch.ElapsedMilliseconds < 500)
            {
                Recorder.PumpClock(2);
                Settle();
                HeadlessTestHelpers.Render(1);
            }
            Settle();
        }

        public async Task WaitUntilAsync(Func<bool> condition, string message, double realSeconds = 15)
        {
            // Polling must not tick the render timer: a variable number of ticks here would shift
            // frame-driven animation phase (flyout fades, editor reveals) by a run-dependent
            // amount and make the recording irreproducible. Settling the dispatcher is enough for
            // layout and async completions to progress; the held animation clock only advances
            // when frames are recorded.
            var watch = Stopwatch.StartNew();
            while (!condition())
            {
                if (watch.Elapsed.TotalSeconds > realSeconds) throw new TimeoutException(message);
                Settle();
                await Task.Delay(10);
            }
        }

        // Re-renders the preview at the given time off-record, like the demos' SeekAsync: the playhead
        // move itself is not part of the recorded operation, and waiting here keeps frame counts fixed.
        public async Task SeekPreviewAsync(double seconds)
        {
            var player = Fixture.Editor.Player;
            var rendered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            using var subscription = player.AfterRendered.Subscribe(_ => rendered.TrySetResult());
            player.CurrentFrame.Value = MediaTime.FromSeconds(seconds);
            player.QueuePreviewRender();
            for (int i = 0; i < 600 && !rendered.Task.IsCompleted; i++)
            {
                Recorder.PumpClock(2);
                Settle();
            }
            await rendered.Task.WaitAsync(TimeSpan.FromSeconds(15));
            if (player.PreviewRenderError.Value is { } error)
                throw new InvalidOperationException($"Preview render failed: {error}");
            Settle();
        }

        // Brings the target into the property panel's viewport: the panel is shorter than its
        // content, so newly added effect/transform rows start below its fold. The offset is set
        // directly instead of wheeling: smooth wheel scrolling animates over frames, and where it
        // settles depends on animation progress, which would make the recording irreproducible.
        // Transitions from editors created after the window showed are disabled first for the same
        // reason (their reveal motion would otherwise be part of the recorded frames).
        public async Task ScrollIntoViewAsync(Control target)
        {
            DisableWindowAnimations(Window);
            var scroll = target.GetVisualAncestors().OfType<ScrollViewer>().First();
            double contentY = (target.TranslatePoint(default, scroll)
                ?? throw new InvalidOperationException("The added row is not attached.")).Y + scroll.Offset.Y;
            double desired = Math.Round(Math.Clamp(contentY - 24, 0, Math.Max(0, scroll.Extent.Height - scroll.Viewport.Height)));
            if (Math.Abs(desired - scroll.Offset.Y) < 1) return;
            await MoveToAsync(CenterOf(scroll, Window), 0.6);
            scroll.Offset = new Avalonia.Vector(0, desired);
            Settle();
            // The presenter may animate towards the new offset; finish that off-record so the
            // recorded hold starts from the resting position in every run.
            PumpAnimations();
            await Recorder.HoldAsync(0.8);
        }

        public async Task MoveToAsync(Point destination, double seconds = 0.6)
        {
            Point from = Pointer;
            int frames = Math.Max(1, (int)Math.Round(seconds * Recorder.FrameRate));
            for (int frame = 1; frame <= frames; frame++)
            {
                double t = (double)frame / frames;
                t = t * t * (3 - 2 * t);
                Pointer = from + (destination - from) * t;
                Window.MouseMove(Pointer);
                await Recorder.FrameAsync();
            }
        }

        public async Task ClickPointAsync(Point destination, MouseButton button = MouseButton.Left,
            double seconds = 0.6, double holdAfter = 0.5)
        {
            await MoveToAsync(destination, seconds);
            Window.MouseDown(Pointer, button);
            await Recorder.FrameAsync();
            Window.MouseUp(Pointer, button);
            Settle();
            // Animations started by the click (flyout fades, editor reveals) finish off-record:
            // their start tick depends on when the first frame callback happens to fire, which
            // would otherwise shift their phase by a tick between runs.
            PumpAnimations();
            await Recorder.HoldAsync(holdAfter);
        }

        public async Task ClickControlAsync(Control control, Point? local = null, MouseButton button = MouseButton.Left,
            double seconds = 0.6, double holdAfter = 0.5)
        {
            Point PointOf() => local is { } position
                ? control.TranslatePoint(position, Window) ?? throw new InvalidOperationException("The control is not attached.")
                : CenterOf(control, Window);
            await MoveToAsync(PointOf(), seconds);
            // Flyout entrance motion can shift the item while the pointer travels; aim again before
            // pressing. The correction always spends the same number of frames (moving, or holding
            // when a picker list recycled its containers and the pointer already rests on the slot),
            // so the recorded frame count never depends on how far the motion had progressed.
            try
            {
                await MoveToAsync(PointOf(), 0.25);
            }
            catch (InvalidOperationException)
            {
                await Recorder.HoldAsync(0.25);
            }
            Window.MouseDown(Pointer, button);
            await Recorder.FrameAsync();
            Window.MouseUp(Pointer, button);
            Settle();
            PumpAnimations();
            await Recorder.HoldAsync(holdAfter);
        }

        // Presses on the control, moves to the destination with the button held (the library and
        // easing drags start on pointer press), then releases.
        public async Task DragControlAsync(Control source, Point? sourceLocal, Point destination, double seconds = 1.4)
        {
            Point from = sourceLocal is { } position
                ? source.TranslatePoint(position, Window) ?? throw new InvalidOperationException("The drag source is not attached.")
                : CenterOf(source, Window);
            await MoveToAsync(from, 0.6);
            await DragFromPointerAsync(destination, seconds);
        }

        private async Task DragFromPointerAsync(Point destination, double seconds)
        {
            Point from = Pointer;
            Window.MouseDown(Pointer, MouseButton.Left);
            await Recorder.FrameAsync();
            int frames = Math.Max(1, (int)Math.Round(seconds * Recorder.FrameRate));
            for (int frame = 1; frame <= frames; frame++)
            {
                double t = (double)frame / frames;
                t = t * t * (3 - 2 * t);
                Pointer = from + (destination - from) * t;
                Window.MouseMove(Pointer, RawInputModifiers.LeftMouseButton);
                await Recorder.FrameAsync();
            }
            Window.MouseUp(Pointer, MouseButton.Left);
            Settle();
            PumpAnimations();
            await Recorder.HoldAsync(0.6);
        }
    }
}
