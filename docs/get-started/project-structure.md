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

## Version compatibility {/* #version-compatibility */}

**Projects saved by 2.0.0-preview.17 require at least 2.0.0-preview.17.** Back up the whole project folder before upgrading if you need to open it in preview.16 or earlier.

Preview.17 raises the minimum because the frame rate, sample rate, and speaker layout moved from the project to each scene. Preview.16 and earlier read them from the project file, so they would play every scene of such a project at 30 fps, 44.1 kHz, and stereo. When preview.17 opens a project saved by an earlier version, each scene that has no settings of its own takes the project's frame rate, sample rate, and speaker layout. The minimum applies to all projects saved by preview.17: the first save of an older project rewrites the version fields of its project file.

Preview.16 raised the minimum to 2.0.0-preview.15 because an expression on a separate component can use `Value` or `ValueAtTime`. Preview.14 and earlier would discard that kind of expression when they saved the project. See [Separate components](./keyframe.md#separate-components).

Preview.11 through preview.15 used a project file format floor of 2.0.0-preview.11.

Project, scene, and element files record the minimum Beutl version needed to open them. Preview.11 raised the floor because a row that shows two or three values together, such as a Translate's X and Y, saves its expression as a new kind of expression. An older version would find no expression there and lose it the next time it saved, so it refuses such a project instead. The floor applies to every project that preview.11 saves, whether or not it uses such an expression. See [Values shown in one row](./keyframe.md#joined-rows).

Preview.10 raised the floor because the [Outline](../reference/library/filter-effects/stroke.md) effect's draw order moved from its `Style` property to the pen's **Stroke order**. A saved `Style` is converted when loaded, but an older version would ignore the new setting and draw the stroke over the content. Only the saved value carries over: **Stroke order** cannot be animated, so a `Style` driven by keyframes or an expression loads as its base value.

Preview.9 stores timeline and media times as integer flick counts. Older time strings are converted when loaded; the editor still shows readable time values. From preview.9 through preview.16, the frame rate and sample rate were stored as project settings, with fractional frame rates preserved as rational values.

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
