---
title: "3D Scene"
description: "A 3D rendering container with camera and lighting."
sidebar_position: 1
---

# 3D Scene

:::caution Experimental

This 3D feature is under development and the API may change without notice.

:::

A 3D rendering container that hosts cameras, lights and 3D objects, and renders the result as a 2D drawable. The 3D feature set is experimental.

## Library location

Library → 3D (Experimental) → 3D Scene

## Properties

### Camera

Camera used to render the scene.

- **Type:** `Camera3D?`
- **Default:** `PerspectiveCamera`
- **Animatable:** No

### Ambient Color (AmbientColor)

Color of the global ambient light.

- **Type:** `Color`
- **Default:** `#FFFFFFFF` (white)
- **Animatable:** Yes

### Ambient Intensity (AmbientIntensity)

Strength of the ambient light.

- **Type:** `float`
- **Default:** `0.2`
- **Animatable:** Yes
- **Range:** `[0, 1]`

### Render Width (RenderWidth)

Width in pixels at which the scene is rasterized.

- **Type:** `float`
- **Default:** `1920`
- **Animatable:** Yes
- **Range:** `[1, 8192]`

### Render Height (RenderHeight)

Height in pixels at which the scene is rasterized.

- **Type:** `float`
- **Default:** `1080`
- **Animatable:** Yes
- **Range:** `[1, 8192]`

In the property panel, **Render Width** and **Render Height** share one **Render Size** row. See [Values shown in one row](../../../get-started/keyframe.md#joined-rows).

### Anti-aliasing (AntiAliasing)

Smooths the edges of 3D objects with multisampling. **2x**, **4x**, and **8x** take that many samples per pixel: more samples look smoother but use more GPU memory and time. Only the edges of polygons are averaged, so the inside of an object looks as it does with **Off**. Preview and export use the same setting.

- **Type:** `AntiAliasingMode` (`Off`, `Msaa2x`, `Msaa4x`, `Msaa8x`)
- **Default:** `Msaa4x` (**4x**)
- **Animatable:** No

When the GPU does not support the chosen count, Beutl uses the highest count it supports. When there is not enough GPU memory, Beutl lowers the count and the preview shows a warning.

Projects saved by earlier versions have no value for this property, so their 3D scenes render at **4x** after updating. Choose **Off** to get the earlier pixels back.

### Background Color (BackgroundColor)

Background fill color of the rendered scene.

- **Type:** `Color`
- **Default:** `Colors.Transparent`
- **Animatable:** Yes

### Skybox (Skybox)

A background at infinity, drawn over **Background Color** and behind every 3D object. Moving the camera does not bring it closer, and turning the camera shows another part of it. Choose one of three types:

- **Procedural Skybox** needs no image. It blends from **Sky Color** at the top through **Horizon Color** to **Ground Color** below, with **Horizon Exponent** (default `0.65`, range `[0.01, 64]`) shaping the blend, and draws a sun set by **Sun Direction**, **Sun Color**, **Sun Angular Radius** (degrees, default `3`, range `[0, 90]`), and **Sun Intensity** (default `2`).
- **Equirectangular Skybox** wraps a 360° panorama, **Panorama Texture**, around the scene, with the zenith at the top of the picture and the nadir at the bottom.
- **Cubemap Skybox** uses six pictures, **+X Face** to **−Z Face**, one for each side of a cube.

Every type also has **Rotation** (X pitch, Y yaw, Z roll, in degrees), **Tint** (default white), **Intensity** (default `1`), and **Opacity** (default `1`, range `[0, 1]`), all animatable.

- **Type:** `Skybox3D?`
- **Default:** None (`null`)
- **Animatable:** No (the skybox's own properties are animatable)

## Common properties

This object inherits from `Drawable` and exposes the [common properties](../common-properties.md) declared on its base classes.

## Usage

When you add a **3D Scene** on its own from the Library, by dropping it on the timeline or the preview or with **Add Element**, Beutl also adds a **Cube** on the layer just below it, so the scene shows something right away. The 3D Scene's element takes in the 3D objects and lights on the five layers below it through its [portal](../portal/portal-object.md), so you can add more of them on the next layers. Both elements are added in one undo step, on neighboring layers; when a layer there is taken or locked, they go to free layers together. When no 3D object on those layers overlaps the scene in time and the scene has no skybox, its element shows a [warning](../../tool-tabs/timeline.md#element-warnings).

## Source

[`src/Beutl.Engine/Graphics3D/Scene3D.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Graphics3D/Scene3D.cs)

- [`Skyboxes`](https://github.com/b-editor/beutl/tree/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Graphics3D/Skyboxes) (`Skybox3D`, `ProceduralSkybox`, `EquirectangularSkybox`, `CubemapSkybox`)
- [`AntiAliasingMode.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Graphics3D/AntiAliasingMode.cs) / [`Renderer3D.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Graphics3D/Renderer3D.cs) (anti-aliasing and the sample count the GPU supports)
- [`LibraryElementDescription.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/Helpers/LibraryElementDescription.cs) (the sample cube and the portal)
