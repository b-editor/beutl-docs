---
title: "Extrusion"
description: "Extrudes the outline of 2D shapes, text, and other drawables into a solid with depth."
sidebar_position: 14
---

# Extrusion

:::caution Experimental

This 3D feature is under development and the API may change without notice.

:::

Turns the outline of 2D shapes, text, and other drawables into a solid with depth, for 3D titles and logos. Like [2D Drawable](./2d-drawable.md), it takes the 2D drawables that come before it in the flow, or its own `Children`, and lays them out on a canvas the size of the 3D scene. With the default camera, the front face lies where the drawables would be drawn in 2D, and the solid extends `Depth` away from the viewer. Position, rotation, and scale act about the solid's center.

By default, the outline is the area that shapes and text fill and stroke, taken before their filter effects, and overlapping drawables are joined. Images, videos, backdrops, color emoji, clips, and masks add nothing to it. To extrude those too, set [**Outline Source**](#outline-source) to **Pixels**.

## Library location

Library → 3D (Experimental) → Extrusion

## Properties

### Depth

How far the solid extends along Z.

- **Type:** `float`
- **Default:** `40`
- **Animatable:** Yes
- **Range:** `[0.001, ∞)`

### Outline Source (OutlineSource) {/* #outline-source */}

What the outline is taken from.

- **Shapes** (`Shapes`): the outlines of shapes and text as exact curves, before filter effects.
- **Pixels** (`Pixels`): the opaque part of what the drawables draw in 2D, so images, videos, filter effects, and masks shape the solid too. Beutl traces a render at one pixel per canvas unit, so the preview and the export build the same solid at any preview resolution. What the drawables draw past the canvas edges is included. A render longer than 8192 pixels, or larger than 4096 × 4096 pixels, is scaled down before tracing, and islands and holes smaller than 4 × 4 units are left out.

- **Type:** `ExtrusionOutlineSource`
- **Default:** `Shapes`
- **Animatable:** No

With **Pixels**, Beutl reads the render back from the GPU whenever the drawables change, which is slow for videos and animated effects.

### Bevel Size (BevelSize)

How far the bevel of the front and back edges reaches inward from the outline, in canvas units. `0`, the default, gives no bevel, and so does a size below `0.05`. The bevel is cut inward: the silhouette and the solid's placement stay as they are without a bevel, and the flat part of each face shrinks. Where the shape is narrower than twice the size, the bevels of its two sides meet in a ridge halfway across, so that part has no flat face left.

- **Type:** `float`
- **Default:** `0`
- **Animatable:** Yes
- **Range:** `[0, ∞)`

### Bevel Depth (BevelDepth)

How far the bevel reaches along Z, in canvas units. It takes effect once **Bevel Size** is above zero, and `0` gives no bevel. Each bevel is at most half of `Depth` deep, where the front and back bevels meet and no side wall is left.

- **Type:** `float`
- **Default:** `4`
- **Animatable:** Yes
- **Range:** `[0, ∞)`

### Bevel Profile (BevelProfile)

The shape of the bevel across its width: **Chamfer** (`Chamfer`), a flat slope, or **Round** (`Round`), a quarter of an ellipse whose radii are **Bevel Size** and **Bevel Depth**. A round bevel leaves the side wall along the wall and meets the face along the face, bulging outward, and has several times the triangles of a chamfer.

- **Type:** `ExtrusionBevelProfile`
- **Default:** `Chamfer`
- **Animatable:** No

### Show 2D Drawing on Front and Back (ShowPaintOnFaces)

Shows the drawables on the front and back faces as 2D draws them, with their fills, gradients, and strokes, in place of the color map of **Material**. The bevel belongs to the faces and shows the drawing too. The material's color multiplies the drawing, and a lit material lights it, while an [Unlit Material](../common-properties.md#object3d) shows the 2D colors as they are. The drawing's opacity is not carried, so the solid stays opaque. The back face shows the drawing at the same place on the canvas as the front face, so it reads mirrored from behind.

- **Type:** `bool`
- **Default:** `false`
- **Animatable:** Yes

### Show 2D Edge Colors on Sides (ShowPaintOnSides)

Shows on the side walls the color the 2D drawing has at each point of the outline, running straight back along the depth: the stroke's color where a stroke lies at the edge, and the fill's elsewhere. It takes the place of the color map of **Side Material**, or of **Material** when that is empty, and the material's color multiplies it. It works with or without **Show 2D Drawing on Front and Back**.

- **Type:** `bool`
- **Default:** `false`
- **Animatable:** Yes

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

Inherits the [Object3D common properties](../common-properties.md#object3d). Unless **Show 2D Drawing on Front and Back** or **Show 2D Edge Colors on Sides** is on, the colors of the 2D drawables are not carried over: the default **Material** is white and needs a light, as on a [Cube](./cube.md).

## Notes

- Animating `Depth`, the transform, or a material is cheap. A change to the input drawables that leaves their outline as it is, such as an animated fill color, keeps the solid. A change to the outline rebuilds it, and so does a change to **Bevel Size**, which takes a moment for long text. Animate the extrusion rather than the shape of its input.
- A filter effect that draws copies from other times, such as [Echo](../filter-effects/echo.md), adds those copies to the outline too.

## Source

- [`Extrusion3D.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Engine/Graphics3D/Extrusion3D.cs) / [`ExtrusionBevelProfile.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Engine/Graphics3D/ExtrusionBevelProfile.cs)
- [`Extrusion3D.cs`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/src/Beutl.Engine/Graphics3D/Extrusion3D.cs) / [`TracedArea.cs`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/src/Beutl.Engine/Graphics3D/Meshes/Extrusion/TracedArea.cs) (**Outline Source**)
