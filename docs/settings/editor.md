---
title: Editor
description: Settings related to the editor screen
---
![](_images/editor-settings.png)

Settings for the preview, tone mapping, and guides are on the [Preview](./preview.md) page, and settings for the GPU, caches, and proxy storage are on the [Performance](./performance.md) page. Version-control settings have a page of their own; see [Version Control](../reference/tool-tabs/version-control.md).

## Automatically Adjust Scene Duration

Automatically extends the scene duration when you add an element that goes past the current end.

## Auto-Save

Changes are saved automatically as soon as edits are committed. Auto-save is always enabled (the previous **Enable Auto-Save** switch has been removed).

See [Editing Elements](../get-started/edit-element.md#recovering-damaged-elements) for how Beutl protects element files that cannot be fully restored.

## Move the Playhead with a Click on the Timeline

When enabled, clicking anywhere on the timeline moves the playhead. When disabled, the playhead moves only via the ruler or by dragging the playhead line—preventing accidental clicks on empty space from moving it, and letting you drag on empty space to select elements without holding a modifier key. See [Timeline](../reference/tool-tabs/timeline.md#selection).

Default: **On**

## Time Display Format {/* #time-display-format */}

Controls how time is formatted in the preview, timeline and graph editor rulers, and marker lists. You can also switch formats by right-clicking the time display in the preview.

- **Time (`00:00:02.50`)**: Hours, minutes, seconds, and hundredths of a second.
- **Timecode (`00:00:02:15`)** **(default)**: Hours, minutes, seconds, and frames.
- **Frame Number (`75`)**: Frame count from the start of the timeline.

At 29.97 and 59.94 fps, timecode uses drop-frame numbering with a semicolon before the frame count (such as `00:01:00;02`) to stay within two frames of real time. Other frame rates (including 23.976 fps) use non-drop-frame counting. When jumping to a position, enter the value in the active format; see [Playback and playhead navigation](../reference/tool-tabs/timeline.md#playback-and-playhead-navigation).

## Show Timeline Thumbnails by Default

Displays video filmstrips and audio waveforms on timeline elements. When disabled, thumbnails are hidden unless you uncheck **Disable Thumbnails** in an element's right-click menu, which helps keep zooming responsive on media-heavy timelines. Per-element overrides are stored only when they differ from this setting, so untouched elements follow changes here automatically.

Default: **On**

## Timeline Layer Height {/* #timeline-layer-height */}

Sets the row height on the timeline and in [inline animation](../reference/tool-tabs/timeline.md#inline-animation-editing) lanes. Taller rows make filmstrips, waveforms, and inline curves easier to read.

- Small **(default)**
- Medium
- Large

## Property Editor

![](_images/property-editor.png)

### Enable Pointer Lock

Hides the mouse cursor while dragging a numeric value, property label, or [Color Grading](../reference/tool-tabs/color-grading.md) color wheel, then restores the cursor to its starting position on release. Supported on Windows and macOS.

Default: **On**

## Unload Idle Projects {/* #unload-idle-projects */}

Beutl can keep multiple projects loaded at once. When **Unload idle projects** is enabled, background projects that remain inactive for the duration set in **Minutes before an idle project is unloaded** are saved and unloaded from memory, and reloaded when selected again.

Default: **On**, **10** minutes (minimum: 1 minute).

## Source

- [`EditorConfig.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Configuration/EditorConfig.cs)
- [`EditViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/EditViewModel.cs)
- [`AutoSaveService.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor/AutoSaveService.cs)
- [`EditorSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl/Pages/SettingsPages/EditorSettingsPage.axaml)
- [`TimeDisplayFormat.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Configuration/TimeDisplayFormat.cs) / [`TimeDisplayFormatter.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.ProjectSystem/TimeDisplayFormatter.cs)
- [`PointerLockHelper.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Controls/PointerLockHelper.cs)
- [`EditorConfig.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Configuration/EditorConfig.cs) / [`EditorSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl/Pages/SettingsPages/EditorSettingsPage.axaml) / [`SettingsStrings.resx`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Language/SettingsStrings.resx) (timeline layer height)
- [`EditorSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/EditorSettingsPage.axaml) / [`EditorConfig.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Configuration/EditorConfig.cs) / [`SettingsDialog.axaml.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsDialog.axaml.cs) (pages of the settings dialog, idle projects)
