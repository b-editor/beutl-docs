---
title: Editor
description: Settings related to the editor screen
---
![](_images/editor-settings.png)

Settings for the preview, tone mapping, and guides are on the [Preview](./preview.md) page, and settings for the GPU, caches, and proxy storage are on the [Performance](./performance.md) page. Version-control settings have a page of their own; see [Version Control](../reference/tool-tabs/version-control.md).

## Automatically Adjust Scene Duration

When enabled, the scene length will be automatically adjusted when an element is added if necessary.

## Auto-Save

Edits are saved automatically after changes are committed. Auto-save is always enabled; the former **Enable Auto-Save** switch has been removed.

See [Editing Elements](../get-started/edit-element.md#recovering-damaged-elements) for how Beutl protects element files that could not be fully restored.

## Move the Playhead with a Click on the Timeline

When on, a click on the timeline moves the playhead. When off, the playhead moves only from the ruler or by dragging its line, so an accidental click on an empty part of the timeline leaves it where it is, and a plain drag on an empty part selects elements without a modifier key. See [Timeline](../reference/tool-tabs/timeline.md#selection).

The default setting is __"On"__.

## Time Display Format {/* #time-display-format */}

How times are shown in the preview, the rulers of the timeline and the graph editor, and the marker lists. You can also switch it by right-clicking the time in the preview.

- Time (00:00:02.50): hours, minutes, seconds, and hundredths of a second
- Timecode (00:00:02:15) __(default value)__: hours, minutes, seconds, and frames
- Frame Number (75): the number of the frame from the start of the timeline

At 29.97 and 59.94 fps, a timecode counts its frames in drop-frame and puts a semicolon before them, as in `00:01:00;02`, so it stays within two frames of the clock. Other frame rates, 23.976 fps included, count every frame. When you type a position to jump to, you can type it as it is shown; see [Playback and playhead navigation](../reference/tool-tabs/timeline.md#playback-and-playhead-navigation).

## Show Timeline Thumbnails by Default

Shows filmstrips and waveforms on timeline elements. When off, elements show none until you turn off **Disable Thumbnails** in an element's right-click menu, which keeps zooming a timeline full of media responsive. An element's own choice is kept only where it differs from this setting, so the other elements follow the setting when it changes.

The default setting is __"On"__.

## Timeline Layer Height {/* #timeline-layer-height */}

The height of the rows on the timeline, which the [inline animation](../reference/tool-tabs/timeline.md#inline-animation-editing) lanes share. Taller rows make filmstrips, waveforms, and the inline animation graphs easier to see.

- Small __(default value)__
- Medium
- Large

## Property Editor

![](_images/property-editor.png)

### Enable Pointer Lock

Hides the cursor while you drag a value, such as a number box or its label in the property editor or a color wheel in the [Color Grading](../reference/tool-tabs/color-grading.md) tab, and puts it back where the drag began. This works on Windows and macOS.

The default setting is __"On"__.

## Unload Idle Projects {/* #unload-idle-projects */}

Beutl can keep several projects loaded at once. When **Unload idle projects** is on, a project open in the background is unloaded after its edits are saved, once nothing has run for it for the time set in **Minutes before an idle project is unloaded**. Selecting the project again reads it from its file.

The default setting is __"On"__, and the default time is __"10"__ minutes. The shortest time is 1 minute.

## Source

- [`EditorConfig.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Configuration/EditorConfig.cs)
- [`EditViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/EditViewModel.cs)
- [`AutoSaveService.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor/AutoSaveService.cs)
- [`EditorSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl/Pages/SettingsPages/EditorSettingsPage.axaml)
- [`TimeDisplayFormat.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Configuration/TimeDisplayFormat.cs) / [`TimeDisplayFormatter.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.ProjectSystem/TimeDisplayFormatter.cs)
- [`PointerLockHelper.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Controls/PointerLockHelper.cs)
- [`EditorConfig.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Configuration/EditorConfig.cs) / [`EditorSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl/Pages/SettingsPages/EditorSettingsPage.axaml) / [`SettingsStrings.resx`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Language/SettingsStrings.resx) (timeline layer height)
- [`EditorSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/EditorSettingsPage.axaml) / [`EditorConfig.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Configuration/EditorConfig.cs) / [`SettingsDialog.axaml.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsDialog.axaml.cs) (pages of the settings dialog, idle projects)
