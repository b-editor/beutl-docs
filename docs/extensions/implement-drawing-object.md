---
title: Implementing a Drawing Object
description: Implement a star-shaped drawing object using the EngineObject pattern.
---

This guide walks through implementing a custom drawing object using Beutl 2.x's extension API, using a star shape as the example.

If you have not read the [EngineObject reference](engine-object.md) yet, start there. This page assumes a basic understanding of `partial class` declarations, the `IExpressionProperty<T>` factory, and the auto-generated `Resource` class.

A drawing object needs two pieces: a class that derives from `Drawable`, and an `Extension` class that registers it. Because a star shape can be expressed entirely as a `Geometry`, we inherit from `Shape` so that fills, pens, and bounds are handled by the `Shape` base class for free.

## 1. Create the `StarShape` class

```cs
using System.ComponentModel.DataAnnotations;
using Beutl;
using Beutl.Engine;
using Beutl.Graphics.Shapes;

namespace MyExtension;

public sealed partial class StarShape : Shape
{
    public StarShape()
    {
        ScanProperties<StarShape>();
    }
}
```

Steps 1 and 2 show the parts of the class. The complete implementation to compile is in step 3. Two things to keep in mind:

- Mark the class as `partial` so the source generator can emit the matching `Resource` class.
- Call `ScanProperties<StarShape>()` from the constructor so the editor picks up the `IExpressionProperty<>` members declared below.

## 2. Add a `Size` property

```cs
public sealed partial class StarShape : Shape
{
    public StarShape()
    {
        ScanProperties<StarShape>();
    }

    [Display(Name = "Size")]
    [Range(0, float.MaxValue)]
    public IExpressionProperty<float> Size { get; } = Property.CreateAnimatable<float>(100);
}
```

`Property.CreateAnimatable<float>(100)` creates an animatable property with a default value of `100`. The `Shape` base class already exposes `Fill`, `Pen`, `Transform`, `Opacity`, `BlendMode`, and so on, so this derived class only needs to declare its own properties.

## 3. Build the geometry inside `Resource`

Geometry construction belongs at the render-time layer so that the result reflects animated values and is rebuilt only when the inputs change. Add a `partial class Resource`, rebuild the geometry in `PostReconcile`, and return it from `GetGeometry()` (the abstract method `Shape.Resource` requires).

```cs
using System;
using System.ComponentModel.DataAnnotations;
using Beutl;
using Beutl.Composition;
using Beutl.Engine;
using Beutl.Graphics;
using Beutl.Graphics.Rendering;
using Beutl.Graphics.Shapes;
using Beutl.Media;

namespace MyExtension;

public sealed partial class StarShape : Shape
{
    public StarShape()
    {
        ScanProperties<StarShape>();
    }

    [Display(Name = "Size")]
    [Range(0, float.MaxValue)]
    public IExpressionProperty<float> Size { get; } = Property.CreateAnimatable<float>(100);

    public new partial class Resource
    {
        private readonly PathGeometry _geometry = new();
        private PathGeometry.Resource? _geometryResource;
        private float _builtForSize = float.NaN;

        partial void PostReconcile(StarShape obj, CompositionContext context)
        {
            float size = Math.Max(Size, 0);
            if (size != _builtForSize)
            {
                BuildStar(size);
                _builtForSize = size;
            }

            bool changed = false;
            ResourceReconciler.ReconcileResource(context, _geometry, ref _geometryResource, ref changed);
            if (changed)
                Version++;
        }

        partial void PostDispose(bool disposing)
        {
            if (disposing)
                _geometryResource?.Dispose();
        }

        public override Geometry.Resource? GetGeometry() => _geometryResource;

        private void BuildStar(float size)
        {
            _geometry.Figures.Clear();

            var center = new Point(size / 2, size / 2);
            float radius = 0.45f * size;

            var figure = new PathFigure();
            figure.StartPoint.Value = new Point(size / 2, size / 2 - radius);

            for (int i = 1; i < 5; i++)
            {
                float angle = i * 4 * MathF.PI / 5;
                figure.Segments.Add(new LineSegment(
                    center + new Point(radius * MathF.Sin(angle), -radius * MathF.Cos(angle))));
            }

            figure.IsClosed.Value = true;
            _geometry.Figures.Add(figure);
        }
    }
}
```

Key points:

- `Size` inside `Resource` is the snapshot value — the generator copies the current value of the `Size` property into a field for you.
- `ResourceReconciler.ReconcileResource` creates or reconciles the geometry resource; `Version++` propagates a detected change to the parent resource.
- `_geometry` is reused across frames; the figures are rebuilt only when `Size` changes. The `Geometry.Resource` is retained and reused; the helper calls `Geometry.Resource.Reconcile()`.
- Measurement, fill, pen, and bounds are all handled by `Shape.Resource`, whose `MeasureCore` and `OnDraw` use the geometry returned from `GetGeometry()`.

## 4. Register the class in your extension

```cs
using Beutl.Extensibility;
using Beutl.Services;
using Microsoft.Extensions.DependencyInjection;

namespace MyExtension;

[Export]
public sealed class StarShapeExtension : Extension
{
    public override string Name => "Star Shape";
    public override string DisplayName => "Star Shape";

    public override void Load(IExtensionContext context)
    {
        context.Services.GetRequiredService<LibraryService>().AddMultiple("Star Shape", item => item
            .BindDrawable<StarShape>());
    }
}
```

The `[Export]` attribute lets Beutl's loader discover the extension. `AddMultiple` plus `BindDrawable<T>()` is enough to expose `StarShape` in the library. `context.Services` is the host's service provider, which preview.14 passes to `Load`. See the [EngineObject reference](engine-object.md#registering-with-the-library) for the full set of registration helpers.

Since preview.11, when the user adds `StarShape` from the library, the timeline or the preview, Beutl gives its empty transform group a `TranslateTransform`, a `RotationTransform` and a `ScaleTransform`, so the property panel offers position, rotation and scale from the start. Set `Transform` in the constructor only when the shape needs another transform; Beutl then keeps it.

## Going further: a free-form `Drawable` without `Shape`

If you want to draw directly with `GraphicsContext2D` instead of using a geometry, derive from `Drawable` directly and override `MeasureCore` and `OnDraw` on the nested `Resource`. Inside `Resource`, a property name is the value evaluated at the rendered time, so read `Size` directly. `RequireOriginal()` returns the drawable when a method needs state that is not a property.

```cs
using Beutl;
using Beutl.Engine;
using Beutl.Graphics;
using Beutl.Graphics.Rendering;
using Beutl.Media;

namespace MyExtension;

public sealed partial class CustomDrawable : Drawable
{
    public CustomDrawable()
    {
        ScanProperties<CustomDrawable>();
    }

    public IExpressionProperty<float> Size { get; } = Property.CreateAnimatable<float>(100);

    public new partial class Resource
    {
        protected override Size MeasureCore(Size availableSize)
        {
            return new Size(Size, Size);
        }

        protected override void OnDraw(GraphicsContext2D context)
        {
            context.DrawRectangle(new Rect(0, 0, Size, Size), Brushes.Resource.White, null);
        }
    }
}
```

`Resource.Measure(availableSize)` and `Resource.Render(context)` are the public entry points. `Render` skips a disabled resource and lets an effect replace the drawable's time-sampled input before it falls back to `RenderCore`, so `RenderCore` does not check `IsEnabled`. The default `RenderCore` applies the blend mode, transform, opacity and filter effect around `OnDraw`; override it only to change how the content is placed or composited. To draw a child drawable from `OnDraw`, pass its resource to `context.DrawDrawable`.

If you implement a custom `RenderNode`, update its state and call `MarkChanged()` on the thread that records it. Its owner must explicitly call `Dispose()`. `RenderNode` has no finalizer, so an abandoned node does not receive `OnDispose(false)`.

### Migrating from preview.9 {/* #migrating-from-preview-9 */}

In preview.9 these overrides lived on the object class and received a `resource` argument. There are no compatibility shims: move each body into the nested `Resource`, replace `r.Property` with `Property`, and rebuild.

<div style={{ overflowX: 'auto' }}>

| Before | After |
| --- | --- |
| `override Size Drawable.MeasureCore(Size, Resource)` | `protected override Size MeasureCore(Size)` in the drawable's `Resource` |
| `override void Drawable.OnDraw(GraphicsContext2D, Resource)` | `protected override void OnDraw(GraphicsContext2D)` in the drawable's `Resource` |
| `override void Drawable.Render(GraphicsContext2D, Resource)` | `protected override void RenderCore(GraphicsContext2D)` in the drawable's `Resource` |
| `drawable.Render(context, resource)` | `resource.Render(context)` |

</div>

## Editing points in the preview {/* #editing-handles */}

Implement `IEditingHandleProvider` to show draggable points on the preview. The host asks the selected object first, so an effect inside a drawable can provide handles as well as the drawable itself. Positions are in the owning drawable's local logical coordinates; the host applies its transform and commits each drag to the history on release.

```cs
using System;
using System.Collections.Generic;
using Beutl;
using Beutl.Engine;
using Beutl.Graphics;
using Beutl.Graphics.Rendering;
using Beutl.Media;

namespace MyExtension;

public sealed partial class MarkerDrawable : Drawable, IEditingHandleProvider
{
    public MarkerDrawable()
    {
        ScanProperties<MarkerDrawable>();
    }

    public IExpressionProperty<Point> Marker { get; } = Property.CreateAnimatable(new Point(50, 50));

    public IReadOnlyList<EditingHandle> GetEditingHandles(EditingHandleQuery query)
        => [new EditingHandle("marker", Marker.Evaluate(new EvaluationContext(query.Time)), "Marker") { Property = Marker }];

    public IReadOnlyList<EditingGuideLine> GetEditingGuides(EditingHandleQuery query) => [];

    // The host writes Marker itself, so no drag reaches this.
    public Action<Point> BeginEditingHandleDrag(string id, EditingHandleQuery query) => _ => { };

    public new partial class Resource
    {
        protected override Size MeasureCore(Size availableSize) => new(100, 100);

        protected override void OnDraw(GraphicsContext2D context)
        {
            context.DrawEllipse(new Rect(Marker.X - 4, Marker.Y - 4, 8, 8), Brushes.Resource.White, null);
        }
    }
}
```

With `Property` set, the host writes that property and the keyframes surrounding the current time. For a handle without it, the host calls `BeginEditingHandleDrag(id, query)` when a drag starts, and then the action it returns with each position, inside its edit session, so the action can keep what the drag started from. `Color` replaces the host's default handle color.

Since preview.17, the host passes one `EditingHandleQuery` to each member, and a provider implements all three. `query.Time` is the time the preview shows. `query.FallbackBounds` is the drawable's local bounds, for a provider without a size of its own, such as an effect, or an empty rectangle when the host has none. `GetEditingGuides(query)` returns `EditingGuideLine`s, lines in the same coordinates that the preview draws beneath the handles, such as the grid of a warp; return `[]` for none. The `MediaTime` overloads and `MoveEditingHandle` of earlier versions are gone.

Since preview.14, the property panel shows an **Edit in Frame** button, a crosshair, beside the eye of an effect that implements `IEditingHandleProvider`, both in a list of effects and in the header of a single effect. It selects the effect through `IEditorSelection.Select`, so the preview shows the effect's handles. Meanwhile the preview neither draws nor hit-tests the drawable's transform box, scale handles and pivot, so a drag edits only the effect, until a click on the drawable's body selects its element again. The button does not show while several elements are selected.

Since preview.16, an effect whose handles sit on the picture it receives can implement `IEditingStageProvider`, an `IEditingHandleProvider` with one more member, `EditingStageHint`. While the effect is selected, the preview is paused with its **Move** tool active, and the path editor is closed, the preview renders without the effects after it and shows `EditingStageHint` as a note, so a later effect that moves the picture does not move it away from the handles. The **Puppet**, **Mesh Warp** and **Corner Pin** effects implement it.

## Source

- [`RectShape.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Graphics/Shapes/RectShape.cs) and [`Shape.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Graphics/Shapes/Shape.cs)
- [`ResourceReconciler.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Engine/ResourceReconciler.cs) and [`PathFigure.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Media/Geometry/PathFigure.cs)
- [`IEditingHandleProvider.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Engine/IEditingHandleProvider.cs), [`IEditingStageProvider.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Engine/IEditingStageProvider.cs) and [`drawing-on-resources-migration.md`](https://github.com/b-editor/beutl/blob/main/docs/extension-authoring/drawing-on-resources-migration.md)
- [`FilterEffectEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor.Components/PropertyEditors/ViewModels/FilterEffectEditorViewModel.cs)
- [`Drawable.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Graphics/Drawable.cs), [`GraphicsContext2D.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Graphics/Rendering/GraphicsContext2D.cs), and [`RenderNode.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Graphics/Rendering/RenderNode.cs)
