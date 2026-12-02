---
title: "Mesh Warp"
description: "Deforms the layer by dragging the control points of a grid in the preview."
sidebar_position: 52
---

# Mesh Warp

Deforms the layer by moving the control points of a grid laid over it. You drag the points in the preview, and the picture stretches with them. The whole mesh is one value, so keyframes on `Mesh` change the layer from one shape to the next.

The outer edges of the warped picture are smoothed over about a pixel, so a side that the mesh slants shows no jagged steps, even while it moves. When an earlier effect has split the layer into parts, Mesh Warp bends them as one picture and leaves the sides where the parts meet as they are, so the parts still join without a gap.

## Library location

Library → Filter Effect → Transform & Distort → Mesh Warp

## Editing the mesh in the preview

1. In the Properties tab, click **Edit in Frame**, the crosshair button left of the effect's eye. See [Editing an effect's handles in the preview](../../tool-tabs/element-property.md#effect-handles).
2. The preview shows the grid over the layer: lines between the points, orange dots at the four corners, and blue dots for the other points. The object's own transform handles hide meanwhile. When effects come after Mesh Warp, the preview hides them meanwhile, so the grid stays on the picture that Mesh Warp makes even when a later effect would move it, and a note at the bottom of the preview says **Editing mesh points. Later effects are hidden in the preview.** They show again during playback, with a tool other than **Move**, or once you select something else.
3. Drag a point. A point can go outside the layer's bounds, and the picture stretches out to it. Each drag is one undo step, and `Esc` cancels it.

The handles show the mesh as you shaped it whatever the `Strength`, even at `0`. When `Mesh` has keyframes, a drag changes the keyframe at the current frame, or adds one there with spline easing. While `Mesh` has an expression, dragging does nothing.

In the property panel, the **Mesh** row shows the size of the grid, such as `4 × 4`, and a **Reset mesh** button. The button returns the mesh to an even grid. When `Mesh` has keyframes, it resets the keyframe at the current frame, adding one there if needed.

## Properties

### Rows

Number of rows of cells. Changing it resamples the mesh and all of its keyframes, so the shape stays as close as the new grid allows.

- **Type:** `int`
- **Default:** `4`
- **Animatable:** No
- **Range:** `[1, 32]`

### Columns

Number of columns of cells. Changing it resamples the mesh and all of its keyframes, as `Rows` does.

- **Type:** `int`
- **Default:** `4`
- **Animatable:** No
- **Range:** `[1, 32]`

### Strength

How much of the deformation applies, in percent. `0` leaves the layer unchanged and `100` applies the mesh as it is.

- **Type:** `float`
- **Default:** `100`
- **Animatable:** Yes

### Interpolation

How the picture bends between the control points.

- **Type:** `MeshWarpInterpolation`
- **Default:** `MeshWarpInterpolation.Smooth`
- **Animatable:** Yes

The choices are:

- `Linear`: each cell stretches between its four points with straight edges.
- `Smooth`: the picture bends in smooth curves through the points.

### Mesh

The positions of the control points. Edit them by dragging in the preview.

- **Type:** `MeshWarpGrid`
- **Default:** An even 4 × 4 grid
- **Animatable:** Yes

## Usage

Click **Edit in Frame**, then drag the points to bend a logo, bulge a face, or fit a picture to a surface. For a moving deformation, add keyframes to `Mesh` and drag the points at each keyframe, or animate `Strength` to fade a fixed deformation in and out.

## Source

[`src/Beutl.Engine/Graphics/FilterEffects/MeshWarp.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Graphics/FilterEffects/MeshWarp.cs)

- [`MeshWarpGrid.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Graphics/MeshWarpGrid.cs) / [`MeshWarpInterpolation.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Graphics/FilterEffects/MeshWarpInterpolation.cs)
- [`MeshWarpGridEditor.axaml`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/PropertyEditors/Views/MeshWarpGridEditor.axaml) / [`TransformHandlesOverlay.EditingHandles.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl/Views/TransformHandlesOverlay.EditingHandles.cs)
- [`TriangleWarpRenderer.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Graphics/FilterEffects/TriangleWarpRenderer.cs) / [`PlayerViewModel.EditingStage.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl/ViewModels/PlayerViewModel.EditingStage.cs)
- [`GraphicsStrings.resx`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Language/GraphicsStrings.resx)
