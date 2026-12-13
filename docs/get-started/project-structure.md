---
title: Project Structure
description: Explanation of the files generated in a Beutl project
sidebar_position: 3
---

When you create a project named `MyProject`, Beutl creates this directory structure:

```text
MyProject/
├── MyProject.bep
└── MyProject/
    └── MyProject.scene
```

Project, scene, and element data are JSON. Media and Git metadata have their own formats.

## `MyProject.bep`

The project file records the scenes in the project.

## `MyProject.palettes.json` {/* #palettes-file */}

The project's [color palettes](../reference/tool-tabs/element-property.md#picking-colors-and-palettes), the ones saved with **Save in This Project**, are kept in this file beside the project file rather than in it, since the project file holds only what the project renders. Beutl creates the file when the first such palette is saved and removes it with the last one.

## `MyProject.scene`

The scene file stores the scene size, frame rate, sample rate, [speaker layout](./multichannel-audio.md), timing, master volume, and the elements on its timeline. Each scene of a project has its own frame rate, sample rate, and speaker layout.

## `*.belm`

Each element file stores its timeline position, duration, layer, name, and settings for drawing, sound, and effects.

## `.beutl`

Beutl stores local UI state here, including the dock arrangement and editor view state, and the thumbnail the start screen shows for the project, in `.beutl/thumbnails`.

When a project closes, Beutl records the scene that was selected in `.beutl/view-state/<project file name>.config`, and the project opens on that scene the next time. Without a record, or when the project no longer holds that scene, the project opens on its last scene. The record is written only when the project closes, so after a crash the project opens on the scene of its last clean close.

## Git files

When [version control](../reference/tool-tabs/version-control.md) is enabled, the project uses a standard Git repository. A repository created for the project has a `.git` directory; a project inside an existing repository can use that enclosing repository.

The local UI state in `.beutl` is excluded from project history. See [Version Control](../reference/tool-tabs/version-control.md) for recording and restoring versions.

## Files changed outside Beutl {/* #changed-on-disk */}

Another program, such as Git, a sync tool, or an AI agent's own tools, can rewrite a scene file or element files while the project is open. Beutl checks for this when the project is shown again and before each save, including auto-save.

- When the project is shown again and the scene has no unsaved edits, Beutl reads the files again and says so. You can undo this as one step.
- When the scene has unsaved edits, the files cannot be read, or the change touches a locked element, the **Changed on disk** warning offers **Read again** and **Overwrite**. The same warning appears instead of a save that would write over the other change.

The project file (`.bep`), including its list of scenes, is not read again.

## Version compatibility {/* #version-compatibility */}

**Projects saved in 2.0.0-preview.17 or later require 2.0.0-preview.17 or later.** If you need to open a project in preview.16 or earlier, back up the entire project folder before upgrading.

- **preview.20 (minimum: 2.0.0-preview.17)**: The minimum version did not change, so projects saved in preview.20 still open in preview.17. Versions before preview.20 ignore [Extrusion](../reference/library/3d-objects/extrusion.md)'s **Outline Source** and extrude only shapes and text.
- **preview.18 (Floor: 2.0.0-preview.17)**: The minimum version did not change, so preview.17 opens projects saved in preview.18. It ignores the new bevel and 2D drawing settings of an [Extrusion](../reference/library/3d-objects/extrusion.md), and cannot draw a scene that [shows itself](../reference/library/references/scene-reference-video.md#referenced-scene-referencedscene).
- **preview.17 (minimum: 2.0.0-preview.17)**: Frame rate, sample rate, and speaker layout moved from the project level to individual scenes. The minimum version was raised because preview.16 and earlier read these from the project file and would otherwise play all scenes at 30 fps, 44.1 kHz, and stereo. When preview.17 opens an older project, scenes without their own settings inherit the project's values, and the first save updates the project file's version fields.
- **preview.16 (minimum: 2.0.0-preview.15)**: Expressions on separated components can now reference `Value` and `ValueAtTime`, which preview.14 and earlier would discard on save. See [Separate components](./keyframe.md#separate-components).
- **preview.11 – preview.15 (minimum: 2.0.0-preview.11)**: Joined property rows (such as Translate X and Y) save their expression in a new format that older versions would lose on save. Project, scene, and element files record the minimum required version so older builds refuse to open them, even if no joined expression is used. See [Values shown in one row](./keyframe.md#joined-rows).
- **preview.10**: The [Outline](../reference/library/filter-effects/stroke.md) effect's draw order moved from `Style` to the pen's **Stroke order**. Saved `Style` values convert on load, but older versions ignore the new setting and draw strokes over content. Because **Stroke order** is not animatable, animated `Style` properties load using their base value.
- **preview.9**: Timeline and media times are stored internally as integer flick counts (legacy time strings convert on load, while the editor continues showing readable times). From preview.9 through preview.16, frame rate and sample rate were stored as project settings, preserving fractional frame rates as rational numbers.

## Related documents

- [Creating a Project](./create-project.md)
- [Version Control](../reference/tool-tabs/version-control.md)
- [Recovering damaged elements](./edit-element.md#recovering-damaged-elements)

## Source

- [`ProjectService.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl/Services/ProjectService.cs)
- [`Project.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Core/Project.cs)
- [`Scene.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.ProjectSystem/ProjectSystem/Scene.cs)
- [`Element.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.ProjectSystem/ProjectSystem/Element.cs)
- [`EditorConstants.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Editor/EditorConstants.cs)
- [`GitCliVersionControlService.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Editor/VersionControl/GitCliVersionControlService.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Core/Serialization/FileFormat.cs)
- [`ProjectViewState.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Services/ProjectViewState.cs)
- [`ComponentExpression.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Engine/Engine/Expressions/ComponentExpression.cs)
- [`ProjectColorPaletteFile.cs`](https://github.com/b-editor/beutl/blob/48658e4918efab9d95204015c41a36864ca60dbc/src/Beutl.Core/ProjectColorPaletteFile.cs) / [`ProjectColorPaletteHost.cs`](https://github.com/b-editor/beutl/blob/48658e4918efab9d95204015c41a36864ca60dbc/src/Beutl/Services/ProjectColorPaletteHost.cs) / [`ProjectThumbnailService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/ProjectThumbnailService.cs)
- [`MediaTimeJsonConverter.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Core/JsonConverters/MediaTimeJsonConverter.cs)
- [`StrokeEffect.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Graphics/FilterEffects/StrokeEffect.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Core/Serialization/FileFormat.cs)
- [`EditViewModel.DiskChanges.cs`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/src/Beutl/ViewModels/EditViewModel.DiskChanges.cs)
