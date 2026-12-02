---
title: "Extrusion"
description: "Extrudes the outline of 2D shapes and text into a solid with depth."
sidebar_position: 14
---

# Extrusion

:::caution Experimental

This 3D feature is under development and the API may change without notice.

:::

Turns the outline of 2D shapes and text into a solid with depth, for 3D titles and logos. Like [2D Drawable](./2d-drawable.md), it takes the 2D drawables that come before it in the flow, or its own `Children`, and lays them out on a canvas the size of the 3D scene. With the default camera, the front face lies where the drawables would be drawn in 2D, and the solid extends `Depth` away from the viewer. Position, rotation, and scale act about the solid's center.

The outline is the area the drawables fill and stroke, taken before their filter effects, and overlapping drawables are joined. Images, videos, backdrops, color emoji, clips, and masks add nothing to it.

## Library location

Library → 3D (Experimental) → Extrusion

## Properties

### Depth

How far the solid extends along Z.

- **Type:** `float`
- **Default:** `40`
- **Animatable:** Yes
- **Range:** `[0.001, ∞)`

### Side Material (SideMaterial)

The material of the side walls. When it is empty, the walls use the object's **Material**, which covers the front and back faces.

- **Type:** `Material3D?`
- **Default:** None (`null`)
- **Animatable:** No

### Children

2D drawables to extrude when supplying content directly.

- **Type:** `IListProperty<Drawable>`
- **Default:** Empty list
- **Animatable:** No

## Common properties

Inherits the [Object3D common properties](../common-properties.md#object3d). The fill colors of the 2D drawables are not carried over: the default **Material** is white and needs a light, as on a [Cube](./cube.md).

## Notes

- Animating `Depth`, the transform, or a material is cheap. A change to the input drawables rebuilds the solid, even when the outline stays the same, such as an animated fill color, and long text takes a moment to rebuild. Animate the extrusion rather than its input.
- A filter effect that draws copies from other times, such as [Echo](../filter-effects/echo.md), adds those copies to the outline too.

## Source

- [`Extrusion3D.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Graphics3D/Extrusion3D.cs)
