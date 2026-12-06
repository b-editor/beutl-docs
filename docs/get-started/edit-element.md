---
title: Editing Elements
description: 'How to add effects and transforms to elements, adjust timing, split, and recover damaged elements'
sidebar_position: 5
---

This page explains how to edit elements on the timeline, including adding effects and transforms, adjusting timing, splitting, renaming, and recovering missing or damaged data.

## Prerequisite Knowledge

This page uses the term **Drawing Object**. See [Rendering Process](../advanced/rendering-process.md) for details.

![Scene editor with a selected rectangle](./_images/editor-overview.png)

## Adding Effects

First, select the target element on the timeline to display its properties in the property editor on the right.

To add an effect directly to a drawing object, click the `+` button in **Filter Effects** and choose the effect you want to add.

<video controls muted playsInline title="" src="_images/5.edit-element/add-effect-in-property-editor.mp4" />

You can also drag and drop an effect from the Library onto **Filter Effects**.

<video controls muted playsInline title="" src="_images/5.edit-element/add-effect-via-library.mp4" />

## Transform

Transforms let you move, rotate, scale, or distort an object.

To add a transform directly to a drawing object, click the `+` button in **Transform** and choose the transform type.

Every new object already includes **Translate**, **Rotation**, and **Scale** transforms so you can adjust its position, rotation, and scale right away. Clicking `+` always appends another transform instead of replacing existing ones. See [Transforms and effects](../reference/tool-tabs/element-property.md#transforms-and-effects).

### Editing transforms on the preview

When the preview's **Move** tool is active and playback is stopped, Beutl displays transform handles around the selected object so you can adjust it directly on screen:

- Drag the **center** to move it (adds or updates a `Translate` transform).
- Drag a **corner or edge** handle to resize it (adds or updates a `Scale` transform).
- Drag the **rotation** handle just outside a corner to rotate it (adds or updates a `Rotation` transform).

Dragging a handle automatically adds the matching transform if the object does not already have one. Transforms placed inside a filter effect cannot be edited from the preview. Handles also appear over the [HDR preview](../settings/preview.md#hdr-preview). On a macOS trackpad, snapping rotation with `Shift` provides [haptic feedback](../reference/tool-tabs/timeline.md#trackpad-haptic-feedback).

<video controls muted playsInline title="" src="_images/5.edit-element/add-transform.mp4" />

## Choosing reference targets {/* #reference-targets */}

Properties that reference an existing scene, drawable, effect, transform, or brush display a target picker. Click the target field and pick a compatible object from the list, or click the field again to close the list without making changes. Scene references list every scene in the project, including the one you are editing; a scene that shows itself draws [one copy of itself](../reference/library/references/scene-reference-video.md#referenced-scene-referencedscene). Object references list compatible targets within the current scene, and targets that would cause a circular reference are automatically excluded.

The field displays the referenced target's name. To clear it, open the three-dot menu and choose **Clear Reference**. Selecting a target links to the existing object rather than copying it.

## Property units and time fields

When a property defines a unit, its label shows **(%)** for percentages, **(°)** for degrees, or **(×)** for ratios. These units also appear in node-port editors (for example, 2D scale uses percentages while 3D scale uses ratios).

Time properties continue to display and accept formatted time strings such as `00:00:01.500`. Even though preview.9 stores media time internally as integer flick counts, you do not need to enter flick counts in these fields.

## Editing Element Time

Drag an element or its edges on the timeline to change its start time and duration.

While dragging, elements automatically snap to other elements' edges, the playhead, markers, the scene's start and end, and BPM grid lines when no closer snap target is nearby. Toggle snapping with the **Snap** button above the layer headers or via **Snap** in the timeline's empty-area right-click menu. Hold `Alt` while dragging to temporarily disable snapping; holding `Alt` while dragging an element's body also duplicates it. See [Placing, moving, and resizing](../reference/tool-tabs/timeline.md#placing-moving-and-resizing).

<video controls muted playsInline title="" src="_images/5.edit-element/move-element.mp4" />

## Splitting Elements

To split an element, right-click it on the timeline and select Split from the context menu, or press `Ctrl + K` (`Cmd + K` on macOS) to split the selected element at the current frame.

![Splitting Elements](_images/5.edit-element/split-element.webp)

To split an audio element at silent intervals automatically, right-click it and select **Auto Split by Silence…**. See [Auto Split by Silence](../reference/tool-tabs/silence-split.md).

## Renaming Elements

You can change an element's name and color from its right-click menu.

To rename an element quickly, press `F2` (`Enter` on macOS) or double-click its body. Note that double-clicking a transition or a shared boundary between adjacent elements performs a [transition operation](../reference/tool-tabs/transition.md) instead.

## Relinking missing media

If a source file has been moved or cannot be found, click **Open repair tool** in the missing-media notification. The [Relink Missing Media](../reference/tool-tabs/missing-media.md) tab lets you pick replacement files, review suggested matches for other missing files, and apply the fixes.

## Recovering damaged elements

If an element's data is damaged or requires a missing extension, any unreadable parts appear as placeholder elements or objects. When Beutl can safely preserve the unrecognized data, the element remains editable and keeps that data on save, including supported common properties on placeholders.

If saving would risk losing loaded data, Beutl protects the original file by making the element read-only, allowing only removal or replacement of the unreadable content. Restore the missing extension or damaged file and reopen the project, or repair the affected content; the rest of the scene remains editable.

## Source

- [`SceneRecovery.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/SceneRecovery.cs)
- [`ReferencePropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/PropertyEditors/ViewModels/ReferencePropertyEditorViewModel.cs)
- [`ReferencePropertyEditor.axaml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/PropertyEditors/Views/ReferencePropertyEditor.axaml)
- [`PropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel.cs)
- [`MediaTimeEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Controls/PropertyEditors/MediaTimeEditor.cs)
- [`TimelineTabExtension.Commands.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/TimelineTab/TimelineTabExtension.Commands.cs)
- [`SceneRecovery.ElementRestore.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/SceneRecovery.ElementRestore.cs)
- [`Element.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/Element.cs)
- [`MediaTimeJsonConverter.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Core/JsonConverters/MediaTimeJsonConverter.cs)
- [`SnapHelper.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/Helpers/SnapHelper.cs) (snap targets)
