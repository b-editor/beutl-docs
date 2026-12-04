---
title: Rendering Process
description: Explanation of the rendering flow in Beutl
sidebar_position: 1
---

## Elements

Elements are placed on the timeline and evaluated in order from top to bottom. During evaluation, each element creates or transforms drawing objects, applies animations, and passes the results to the drawing layer.

## Drawing Objects

Drawing objects include shapes (ellipses, rectangles, rounded rectangles), videos, images, and text. Common properties include:

- Transform (move, rotate, scale, etc.)
- Pen
- Fill
- Effects

## Drawing Scene / Drawing Layer

A drawing scene and its drawing layers represent the visual hierarchy independent of the timeline. A drawing layer can hold multiple drawing objects, and a drawing scene can hold multiple drawing layers.

When a drawing layer receives drawing objects from elements, it builds a tree of drawing nodes—tracking changes and rebuilding nodes only when needed:

```
1. Drawing Node
2. └ Transform Node
3. 　 └ Effect Node
4. 　 　 └ Shape Node
```

These nodes describe the drawing content, effects, and transforms that produce the final image. This tree structure makes caching straightforward: for example, when an object with a heavy effect animates in from off-screen, caching the output after the effect avoids recomputing the effect on every frame:

```
1. Drawing Node
2. └ Transform Node
3. 　 └ Draw cached image
```

## Resolution-independent rendering

Changing the preview's rendering resolution does not affect the scene's dimensions or object layout. This allows the editor to render previews at a lower **working density**—Half, Quarter, or fit-to-previewer—for smoother playback and scrubbing. Vector shapes, text, and most effects are re-rasterized at the working density rather than stretched, keeping them crisp at smaller sizes. Exports always render at full project resolution (scale 1.0).

Select the preview density in the [Preview Settings](../reference/tool-tabs/preview-settings.md) tab. Custom shaders receive the working density via uniforms; see [GLSL Script](../reference/library/filter-effects/script/glsl-script.md) and [SKSL Script](../reference/library/filter-effects/script/sksl-script.md) to keep custom shaders resolution-independent.

## Source

- [`RenderNodeRenderer.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Engine/Graphics/Rendering/RenderNodeRenderer.cs)
