---
title: "Scene Reference (Video)"
description: "References another scene's rendered video output."
sidebar_position: 1
---

# Scene Reference (Video)

References another scene's rendered video output and renders it as a drawable in the current scene. The referenced scene is re-rendered whenever its inputs change.

## Library location

Library → Scene Reference (Video)

## Properties

### Referenced Scene (ReferencedScene)

The scene whose rendered output is composited. Use the [reference target picker](../../../get-started/edit-element.md#reference-targets) to select any scene in the project, including the scene this reference is in. A scene that shows itself draws one copy of itself, and the reference inside that copy draws nothing. Scenes that show each other end the same way, so each scene appears at most twice along a chain of references.

- **Type:** `Scene?`
- **Default:** `null`
- **Animatable:** No

### Offset Position (OffsetPosition)

Time offset within the referenced scene at which playback starts.

- **Type:** `MediaTime`
- **Default:** `00:00:00`
- **Animatable:** No

## Common properties

This object inherits from `Drawable` and exposes the [common properties](../common-properties.md) declared on its base classes.

## Usage

Use to compose multi-scene projects: render reusable elements (logos, lower-thirds, intros) once and instantiate them across scenes. Slip, roll, slide, edge trims, and **Change to Original Length** use the referenced scene's length. If an expression other than a plain reference picks the scene, its length is unknown, so slip and trim are refused.

## Source

[`src/Beutl.ProjectSystem/ProjectSystem/SceneDrawable.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.ProjectSystem/ProjectSystem/SceneDrawable.cs)

- [`ReferencePropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/PropertyEditors/ViewModels/ReferencePropertyEditorViewModel.cs)
- [`SceneDrawable.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.ProjectSystem/ProjectSystem/SceneDrawable.cs) / [`SceneEvaluationGuard.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.ProjectSystem/ProjectSystem/SceneEvaluationGuard.cs) (a scene that shows itself)
