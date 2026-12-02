---
title: "Scene settings"
description: "Role of the Scene settings tab and how to use it."
sidebar_position: 6
---

# Scene settings

A tab for configuring scene-wide settings of the open scene, such as **resolution, start time, duration, layer count, frame rate, sample rate, audio channels, and master volume**. Each scene in a project has its own values.
The values you enter are not applied to the scene immediately; they are committed together **when you press the Apply button**.

## Tab characteristics

- **Open by default**: No
- **Allow multiple instances**: No

## How to open

The Scene settings tab does not appear in the **View → Tools** menu. Open it in one of the following ways:

- From the menu bar via **Scene → Scene settings**
- From the context menu shown when you right-click on an empty area of the timeline, choose **Scene settings**

If it is already open, that tab will simply be selected.

![Scene size, duration, layer count, and Apply button](_images/scene-settings.png)

## Layout

The settings are listed vertically, with the **Apply** and **Discard changes** buttons at the bottom.

- **Size**: The width and height of the scene (in pixels).
- **Start Time**: The start time of the scene. Specified as a string in `hh:mm:ss` format.
- **Duration Time**: The length of the scene. Specified as a string in `hh:mm:ss` format.
- **Number of Layers**: The maximum number of layers available on the timeline.
- **Frame rate**: The scene's frame rate, in frames per second. Choose a preset (`23.976`, `24`, `25`, `29.97`, `30`, `50`, `59.94`, `60`) or type a whole number, a fraction such as `30000/1001`, or a decimal. A decimal close to an NTSC rate, such as `29.97`, is read as that rate (`30000/1001`).
- **Sample rate**: The rate, in Hz, at which the scene's audio is mixed. It is used for the preview audio and as the default for new exports.
- **Audio channels**: The speaker layout the scene mixes in: **Mono**, **Stereo**, **5.1 surround**, or **7.1 surround**. See [Multichannel Audio](../../get-started/multichannel-audio.md).
- **Master volume (%)**: The volume of the scene's whole mix, in percent (`100` by default). It applies before the master limiter, in the preview, in exports, and when the scene is embedded in another scene. A running preview picks up the change without stopping playback.
- **Apply**: Commits the entered values to the scene. Available only when every field holds a valid value.
- **Discard changes**: Reverts the entered values to those currently saved in the scene.

## Input constraints

Each field has the following constraints. If a value does not satisfy them, an error is shown and the **Apply** button cannot be pressed.

- **Width / Height / Number of Layers / Sample rate**: Integer of 1 or greater
- **Start Time**: A duration that can be parsed as `hh:mm:ss`, and must be 0 or greater.
- **Duration Time**: A duration that can be parsed as `hh:mm:ss`, and must be greater than 0.
- **Frame rate**: A number or fraction greater than 0.
- **Master volume**: 0 or greater.

## Apply and history

When you press **Apply**, if the size, start time, duration, frame rate, sample rate, audio channels, or master volume have changed, the change is recorded in the **undo/redo** history as one step. A change to any of them except the master volume pauses playback first. Changes to the number of layers are not recorded in the history and take effect immediately. The settings belong to the scene, so other scenes in the project keep their own.

## Related documents

- [Create a project](../../get-started/create-project.md)
- [Project structure](../../get-started/project-structure.md)
- [Timeline](./timeline.md)

## Source

- [`SceneSettingsTabExtension.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor.Components/SceneSettingsTab/SceneSettingsTabExtension.cs)
- [`SceneSettingsTabViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/SceneSettingsTab/ViewModels/SceneSettingsTabViewModel.cs) / [`FrameRateText.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/Helpers/FrameRateText.cs)
- [`SceneSettingsTabView.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/SceneSettingsTab/Views/SceneSettingsTabView.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor.Components/SceneSettingsTab/Views/SceneSettingsTabView.axaml.cs)
- [`SceneSettingsService.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor/Services/SceneSettingsService.cs) / [`Scene.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.ProjectSystem/ProjectSystem/Scene.cs)
- [`MenuBarViewModel.Scene.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl/ViewModels/MenuBarViewModel.Scene.cs) (launched from the menu)
