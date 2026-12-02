---
title: "Filter Effects"
description: "Filter effects that post-process a drawable's rendered output, grouped by purpose as in the library. Effects can be chained and animated, and the Scripts & Nodes group adds custom shaders."
---

# Filter Effects

Filter effects that post-process a drawable's rendered output. Effects can be chained and animated, and the **Scripts & Nodes** group adds custom shaders. The library groups the effects by purpose, in the groups below. The **Filter Effect** tab of the [Library](../../tool-tabs/library.md#filter-effect-and-transition) shows each one as a moving thumbnail, under the same group headings.

## Blur & Sharpen

- [**Blur**](./blur.md) — Applies a Gaussian blur to the layer.
- [**Sharpen**](./sharpen.md) — Makes details stand out by strengthening the difference between each pixel and its surroundings.
- [**Radial Blur**](./radial-blur.md) — Blurs outward from, or around, a center point.
- [**Motion Blur**](./motion-blur.md) — Averages the drawable at several times within a shutter interval to blur its motion.
- [**Bokeh**](./bokeh.md) — Blurs the layer into the shape of a lens aperture, so bright points stand out as circles or polygons.

## Color Correction

- [**Brightness**](./brightness.md) — Adjusts overall brightness.
- [**High Contrast**](./high-contrast.md) — Increases contrast with optional grayscale or invert modes.
- [**Lighting**](./lighting.md) — Adjusts brightness using a multiplier and an additive term.
- [**Gamma**](./gamma.md) — Applies gamma correction to the layer.
- [**Hue Rotate**](./hue-rotate.md) — Rotates the colors of the layer in hue space.
- [**Saturate**](./saturate.md) — Adjusts color saturation.
- [**Luma Color**](./lumacolor.md) — Maps the layer's luminance to alpha to produce a luma matte.
- [**Threshold**](./threshold.md) — Converts the layer to two tones based on luminance threshold.
- [**Color Grading**](./color-grading.md) — Performs professional color grading with curves, lift/gamma/gain, temperature and tint.
- [**Curves**](./curves.md) — Adjusts tone with master, RGB and HSV curves.
- [**LUT (Cube File)**](./lut-cube-file.md) — Applies a 3D LUT loaded from a .cube file.
- [**Invert**](./invert.md) — Inverts the colors of the layer.
- [**Negaposi**](./negaposi.md) — Selectively inverts individual color channels.

## Light & Shadow

- [**Bloom**](./bloom.md) — Adds a linear-light glow around the bright parts of the layer.
- [**Light Rays**](./light-rays.md) — Stretches the layer's highlights away from a center point.
- [**Drop Shadow**](./drop-shadow.md) — Casts a shadow behind the layer.
- [**Inner Shadow**](./inner-shadow.md) — Adds a shadow inside the edges of the layer.
- [**Flat Shadow**](./flat-shadow.md) — Projects a flat (long) shadow from the layer.
- [**Vignette**](./vignette.md) — Darkens or lightens the layer toward its edges.

## Masking & Keying

- [**Clipping**](./clipping.md) — Clips the layer to a rectangular region.
- [**Diagonal Clipping**](./diagonal-clipping.md) — Clips the layer along an angled line or band.
- [**Chroma Key**](./chroma-key.md) — Removes a hue range to perform green/blue screen keying.
- [**Color Key**](./color-key.md) — Removes a specific color range based on RGB distance.
- [**Luma Key**](./luma-key.md) — Keeps the parts of the layer whose brightness lies between two limits and makes the rest transparent.

## Transform & Distort

- [**Transform**](./transform.md) — Applies a 2D transform as a filter effect (separately from the layer's own Transform).
- [**Split Equally**](./split-equally.md) — Splits the layer into a regular grid of tiles with spacing.
- [**Split by Parts**](./split-by-parts.md) — Splits the layer into separate sub-targets per connected part.
- [**Repeat**](./repeat.md) — Repeats the layer in a grid of copies, with spacing, an offset, and flipping every other copy.
- [**Wave Refraction**](./wave-refraction.md) — Refracts the layer through a wave field.
- [**Polar Coordinates**](./polar-coordinates.md) — Bends the layer's horizontal bands into rings around its center, or unrolls rings into bands.
- [**Displacement Map**](./displacement-map.md) — Distorts the layer using another layer as a displacement map.
- [**Mesh Warp**](./mesh-warp.md) — Deforms the layer by dragging the control points of a grid in the preview.
- [**Corner Pin**](./corner-pin.md) — Moves the layer's four corners and stretches the picture between them in perspective.
- [**Puppet**](./puppet.md) — Bends the layer around pins that you place and drag in the preview.

## Time & Animation

- [**Echo**](./echo.md) — Draws fading copies of the layer from earlier or later moments together with the current one.
- [**Stepped Motion**](./stepped-motion.md) — Holds each picture of the layer for a while, so it moves in steps like stop-motion.
- [**Shake**](./shake.md) — Applies a randomized shake / jitter to the layer.
- [**Path Follow**](./path-follow.md) — Warps the layer so that it follows a path geometry.
- [**Text on Path**](./text-on-path.md) — Lays out the characters of a split text along a path.
- [**Delay Animation**](./delay-animation.md) — Runs an effect chain on each part of the layer in turn, each part later than the one before.
- [**Range Animator**](./range-animator.md) — Moves, scales, rotates, fades, blurs or tints a selected range of the layer's parts, such as the characters of a split text.

## Stylize

- [**Outline**](./stroke.md) — Draws an outline (stroke) around the layer.
- [**Dilate**](./dilate.md) — Expands opaque regions (morphological dilation).
- [**Erode**](./erode.md) — Shrinks opaque regions (morphological erosion).
- [**Edge Detection**](./edge-detection.md) — Draws lines where the layer's lightness, color, or transparency changes, for line art and masks.
- [**Film Grain**](./film-grain.md) — Adds film-like grain that shows most in the midtones.
- [**Mosaic**](./mosaic.md) — Pixelates the layer into mosaic blocks.
- [**Color Shift**](./color-shift.md) — Shifts each RGB and alpha channel independently to create a chromatic aberration look.
- [**Lens Chromatic Aberration**](./lens-chromatic-aberration.md) — Separates the red and blue channels around a center, like the color fringes of a lens.
- [**Pixel Sort**](./pixel-sort.md) — Sorts pixels by brightness or hue along a specified direction.

## Compositing

- [**Opacity**](./opacity.md) — Makes the layer more transparent, as a filter effect that can fade each part on its own.
- [**Blend**](./blend.md) — Composites the layer with a configurable blend mode.
- [**Layer**](./layer.md) — Applies a chain of filter effects to a referenced layer instead of the current one.

## Scripts & Nodes

- [**Node Graph (Effect)**](./node-graph-effect.md) — Uses a node graph as a custom filter effect.
- [**C# Script**](./script/csharp-script.md) — Defines a custom filter effect in C#.
- [**SKSL Script**](./script/sksl-script.md) — Defines a custom filter effect with a SkiaSharp Shading Language (SKSL) shader.
- [**GLSL Script**](./script/glsl-script.md) — Defines a custom filter effect with a GLSL shader.
