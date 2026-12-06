---
title: "Element Property"
description: "Explains the role of the Element Property tab and how it is typically used."
sidebar_position: 4
---

# Element Property

This tab stacks the **drawables, sounds, and other engine objects** contained in the element selected on the timeline (the unit corresponding to a `*.belm` file) and lets you edit them vertically.
The element's own name, color, start time, and other timeline-level attributes are managed from the timeline; this tab is where you build out the element's contents.

## Tab characteristics

- **Open by default**: Yes
- **Allow multiple instances**: Yes

## How to open

Select an element on the timeline to open this tab and show its contents. It is not listed in **View → Tools** or the empty-tab picker.

Use **Pin Tab** in the tab header's right-click menu to keep that element visible. Selecting another element then uses another unpinned tab, or opens one when needed. See [Keeping a tab on one object](./index.md#keeping-a-tab-on-one-object).

![Expanded rectangle properties with animated width](_images/element-properties.png)

## Layout

The objects contained in the selected element are listed vertically as **expandable panels**.
Each panel consists of the following parts.

- **Reorder handle** (dots at the far left): Drag vertically to change the object's order
- **Visibility toggle**: Enable or disable the object
- **Name label**: The object's type name (hover to see a tooltip with its description)
- **Expand/collapse button**: Click to open or close the property area
- **Property area**: Shows a dedicated editor for each property when expanded

If the element contains many objects, scroll the tab vertically to browse them all.

Lists inside a panel, such as transforms, filter effects, audio effects, and path figures, show their items the same way. An expanded item's rows start under its name, and a line under its grip runs beside them. The items of a nested group start under their group's name, with a line for each level.

## Working with objects

### Reordering

Drag the handle on the left edge of a panel up or down to rearrange objects within the same element. The order directly affects the order in which drawing and effects are applied.

### Toggling enabled / disabled

Use the eye icon in the header (the visibility toggle) to enable or disable the object. Disabled objects are excluded from drawing and processing.

### Expanding / collapsing

Click the button at the right end of the header to open or close the property area. The expand/collapse state is saved per element and restored the next time you open the same element.

### Right-click menu (on a panel header)

| Item | Action |
|------|--------|
| **Remove** | Removes this object from the element |
| **Save as Template…** | Names the object and registers it in the library as a template |

## Adding objects

### Drag and drop from the library

Drop items (drawables, sounds, etc.) from the [Library](./library.md) onto this tab to add objects to the selected element. The drop position determines where the new object is inserted.

## Transforms and effects

### Starting transforms

A new object starts with **Translate**, **Rotation**, and **Scale** transforms, whether you add it from the timeline, the preview, or the library, drop it on this tab, or paste an image. The position you drop it at goes into its Translate. When you expand the **Transform** section, each of these transforms is open.

### Adding with `+`

The `+` button and drops always add. On a **Transform**, **Filter Effect**, or **Audio Effect** section, a single transform or effect moves into a new group together with the new one, in one undo step, so nothing is replaced. A new transform goes where the preview's handles would put it: the first Translate on top, the first Rotation right below it, and anything else at the end, so the order you add them in gives the same result. While an expression decides the value, adding from the panel does nothing. **Replace Effect…** (**Change Transform Type** on a transform section) and **Clear Value** appear in the section's right-click menu only to repair a value that could not be loaded.

### Picking from tiles {/* #picking-from-tiles */}

The picker that the `+` button opens on a **Filter Effect** section shows the effects as tiles. Each tile has a moving thumbnail of the effect on the object you add it to, as the object looks at the playhead, drawn on its own. A tile plays while you point at it or while it is selected, and the arrow keys move between tiles and rows. The grid button at the top of the picker switches between tiles and a list, and Beutl remembers the choice for every picker. With nothing to draw, the tiles use sample pictures that come with Beutl.

The [Transition](./transition.md) tab's type picker shows its transitions the same way, on the elements at the edge it sets. Pickers for other kinds of items, such as transforms and audio effects, show a list.

### Transforms in a list

An open transform shows its first property beside its type's icon, in place of a name row, and its other properties below it, beside a line. Click the icon to close or open the transform, and drag the icon to reorder it. Right-click anywhere on the transform for **Visible** and **Remove**, along with copy, paste, and templates. A hidden transform is dimmed.

A closed transform, a group, and a transform whose type could not be loaded keep the row with the name, the eye, and the trash button. In a node, a transform also keeps that row.

### Editing an effect's handles in the preview {/* #effect-handles */}

Some effects have handles of their own in the preview, such as the control points of [Mesh Warp](../library/filter-effects/mesh-warp.md), the corners of [Corner Pin](../library/filter-effects/corner-pin.md), the pins of [Puppet](../library/filter-effects/puppet.md), and the handles of some extensions' effects. Such an effect shows a crosshair button, **Edit in Frame**, left of its eye, both in a list and as the only effect of a section. Click it to select the effect. The preview then shows the effect's handles and hides the object's transform handles and pivot, so a drag edits only the effect. Click the object in the preview to select its element again and bring the transform handles back. The button is hidden while the tab edits several elements.

When effects come after Mesh Warp, Corner Pin, or Puppet, the preview hides them while that effect is selected, the **Move** tool is active, and playback is stopped. The effect's handles then stay on the picture that the effect makes, even when a later effect would move or reshape it, and a note at the bottom of the preview says that later effects are hidden. The export always includes every effect.

## Editing properties

Expanding an object reveals a per-property editor.

For animated properties, use the **vertical three-dot menu (⋮)** on the right side of the property to open the [Graph Editor](./graph-editor.md) or to inline-expand the animation onto the timeline.

The same menu sets an expression with **Edit Expression…**. While a property has an expression, its field shows the expression's result, and you can still type, drag, or pick a value for most kinds of property: the edit changes the value under the expression, which the expression reads as `Value`. See [Expressions](../../get-started/keyframe.md#expressions).

Reference properties offer a picker for existing targets, and properties with unit metadata show `%`, `°`, or `×` in their labels. See [Choosing reference targets](../../get-started/edit-element.md#reference-targets) and the following section for details.

On properties with several values, such as a point or a color, the same menu offers **Separate Components** to animate each value on its own. See [Animating components separately](../../get-started/keyframe.md#separate-components). Values stored as separate properties, such as a Translate's X and Y, share one row; see [Values shown in one row](../../get-started/keyframe.md#joined-rows).

Sounds also have collapsible **Panner** and **Channel assignment** sections. See [Multichannel Audio](../../get-started/multichannel-audio.md).

File fields also accept drag-and-drop: drop a local file of a supported type onto the field to select it. Easing properties provide a preset selector and a curve preview; for spline easing, drag the curve's control points to adjust it directly. The selector names the built-in easings by family and variant, such as **Circular · Ease in-out**. The curve also takes the keyboard: `Tab` moves between its two control points and then on, the arrow keys move the selected one by `0.01`, and `Shift` makes that `0.1`. Each key press is one undo step. When the value column is too narrow, the curve spans the whole row.

A text field of several lines, such as the **Text** of a [Text](../library/drawables/shapes/text.md), wraps long lines at the field's width. Code fields keep each line as written and scroll sideways instead: the script of the [GLSL Script](../library/filter-effects/script/glsl-script.md), [SKSL Script](../library/filter-effects/script/sksl-script.md), and [C# Script](../library/filter-effects/script/csharp-script.md) effects, the **Code** of the shader pass nodes, and the script of the **C# expression** node. They use a monospace font, and `Tab` types a tab instead of moving to the next field, in this tab and on nodes alike; `Shift + Tab` still moves back to the previous field. The **C# expression** node's script holds several lines, so `Enter` starts a new line there.

### Scrubbing number values

Drag a number box, or its label, horizontally to scrub its value up or down. Hold **`Shift`** while scrubbing for coarse steps (10×) or **`Alt`** (`Command` on macOS) for fine steps (0.1×). With [Enable Pointer Lock](../../settings/editor.md#enable-pointer-lock) on, the cursor hides during the drag on Windows and macOS and comes back where the drag began. On a macOS trackpad, a scrub gives [haptic feedback](./timeline.md#trackpad-haptic-feedback) at zero and at the property's default value.

`Esc` or Undo during a drag puts the value back where the drag began. Starting playback ends the drag and keeps the value it reached.

A press on a box becomes a drag only after it moves 3 pixels sideways, so a click still edits the text, with all of it selected; `Enter` confirms the new value. While the box shows text that does not parse, a drag does not change the value, and the release edits the text so you can correct it.

A number that has a range, such as Opacity, shows where its value sits while you point at it: the box fills up to the value, from zero when the range spans zero and from the minimum otherwise, and a slim thumb marks the value. At rest it looks like any other box.

The boxes of points, sizes, vectors, thicknesses, corner radii, and color components take a drag too. Each box moves its own component, and the single box of a uniform value moves them all. Relative points and rectangles move by 1% per pixel for a relative value and by 1 per pixel for an absolute one. Number boxes in list items, nodes, and settings pages stay plain text boxes.

### Typing calculations {/* #typing-calculations */}

A number box also takes a calculation: type `1920 / 2`, and the value becomes `960`. When you press `Enter` or leave the box, it shows the result. You can use `+`, `-`, `*`, `/`, `%` for the remainder, `^` for a power, and parentheses. `*`, `/`, and `%` are worked out before `+` and `-`, and `^` before all of them. A box for whole numbers rounds the result to the nearest one, so `7 / 2` gives `4`.

Calculations work in number boxes, in the boxes of points, sizes, vectors, thicknesses, corner radii, and color components, and in the opacity box of the color picker. In the boxes of relative points and rectangles, such as **Transform Origin**, a `%` right after a number marks a percentage instead and makes the whole result one, so `50% + 25%` gives `75%`.

While the text cannot be calculated, as with `1 / 0`, the box is marked as invalid and the value does not change.

### Picking colors and palettes

A color field opens Beutl's color picker. The same picker opens for element, layer, and marker colors, gradient stops, the preview guide color, and the accent color. Its palette tab lists, under a **New palette** button:

- **Recent colors**: the last 20 colors a picker applied, newest first.
- The open project's palettes, marked **Saved in this project**.
- Your own palettes, which every project shows.
- **Default palette**: the CSS named colors and Transparent, from neutrals through red, orange, yellow, green, cyan, blue, purple, and pink, each from light to dark.

Click a color to pick it. Colors equal to the current one are ringed, a tooltip shows the color's name and hex value, and translucent colors show a checkerboard. In the brush editor, picking a color while the brush is unset makes a solid brush of it.

- **New palette** adds one of your own palettes, named **Palette 1**, **Palette 2**, and so on.
- **+** on a palette adds the current color.
- The palette's **…** button or right-click menu offers **Rename…**, **Move Up**, **Move Down**, **Save in This Project** or **Use in All Projects**, and **Delete**.
- Right-click a color of a palette for **Rename…**, **Replace with the Current Color**, **Move To** another palette, and **Delete**.
- Right-click a recent or default color for **Add to Palette** (or **Add to a New Palette…**). A recent color also offers **Remove from Recent Colors**, and the **Recent colors** menu offers **Clear Recent Colors**.

Your palettes and the recent colors are kept in Beutl's preferences. A project's palettes are written to [a file of their own beside the project file](../../get-started/project-structure.md#palettes-file) as soon as they change, and those edits cannot be undone.

From the keyboard, `Tab` stops once in each palette, at the color focused last. The arrow keys move between its colors, `Left` and `Right` in order and `Up` and `Down` a row at a time. `Enter` or `Space` picks the focused color, and the menu key opens its menu.

## Editing several elements together {/* #editing-several-elements */}

When several elements are selected on the timeline, a tab that is not pinned edits them together. It shows one of them with the same panels and editors as a single element, and each edit reaches every selected element as one undo step. A pinned tab keeps showing its own element.

- **Only what every element has is shown.** Properties match by name and type. Effects, transforms, and other list items match by type, in the order each element holds them, so the first blur of one element stands for the first blur of another. When a text and a rectangle are selected, the properties of a drawable that they share appear under a header such as **Text / Rectangle**.
- **Each element takes an edit as its own editor would.** Times move with the element: a value goes to the keyframe as far into each element as the playhead is into the one shown, or at the playhead itself in an animation that uses **Use the Global Clock**. When no keyframe sits at that time, the value goes to the next one, as it does when you edit one element. An element whose value an expression gives keeps its expression, and the edit goes to the value under it, where that kind of editor can [edit under an expression](../../get-started/keyframe.md#editing-under-an-expression); otherwise that element keeps its value. Adding a keyframe or setting an expression works on each element's own values.
- **Differing values are marked.** When the elements hold different values, a dot appears on the row's ⋮ button. Its tooltip lists each element's value, and its menu offers **Set All Elements to This Value**. Brush, pen, and texture rows offer the types to switch to instead.
- **Locked elements stay as they are.** A note above the properties says how many are left out, or that the selected elements have nothing in common to edit.
- **Some edits stay with the element shown.** The ⋮ menu does not offer the inline animation view, and edits inside a node graph reach only the element shown.

## Objects of unknown type

When the object's type cannot be resolved — for example because the providing extension is not installed — the view falls back to a placeholder. It shows the original type name along with a command bar for editing and saving the JSON directly, so you can still inspect and make minimal fixes on the spot.

Unrecognized data that can be preserved is kept on save. Common properties remain editable when the placeholder can save those changes. If an element is protected because some data could not be preserved, editing is restricted to repairing, replacing, or removing that content; see [Recovering damaged elements](../../get-started/edit-element.md#recovering-damaged-elements).

## Related documents

- [Edit an element](../../get-started/edit-element.md)
- [Project structure](../../get-started/project-structure.md)
- [Library](./library.md)
- [Graph Editor](./graph-editor.md)

## Source

- [`ElementPropertyTabExtension.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/ElementPropertyTab/ElementPropertyTabExtension.cs)
- [`ElementPropertyTabViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/ElementPropertyTab/ViewModels/ElementPropertyTabViewModel.cs)
- [`EngineObjectPropertyViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/ElementPropertyTab/ViewModels/EngineObjectPropertyViewModel.cs)
- [`ElementPropertyTabView.axaml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/ElementPropertyTab/Views/ElementPropertyTabView.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/ElementPropertyTab/Views/ElementPropertyTabView.axaml.cs)
- [`EngineObjectPropertyView.axaml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/ElementPropertyTab/Views/EngineObjectPropertyView.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/ElementPropertyTab/Views/EngineObjectPropertyView.axaml.cs)
- [`FallbackObjectView.axaml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/Views/FallbackObjectView.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/Views/FallbackObjectView.axaml.cs)
- [`StorageFileEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Controls/PropertyEditors/StorageFileEditor.cs)
- [`EasingEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Controls/PropertyEditors/EasingEditor.cs)
- [`EasingCurveEditor.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Controls/PropertyEditors/EasingCurveEditor.cs)
- [`GraphicsStrings.resx`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Language/GraphicsStrings.resx) (easing names)
- [`ComponentEditors.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/PropertyEditors/Views/ComponentEditors.cs)
- [`SoundPannerEditor.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/SoundPannerProperties/Views/SoundPannerEditor.axaml)
- [`ChannelMapEditor.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/ChannelMapProperties/Views/ChannelMapEditor.axaml)
- [`TransformListItemEditor.axaml`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Editor.Components/PropertyEditors/Views/TransformListItemEditor.axaml) / [`ListItemRowsPanel.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Editor.Components/PropertyEditors/Views/ListItemRowsPanel.cs)
- [`AddToGroupHelper.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Editor.Components/Helpers/AddToGroupHelper.cs) / [`CanonicalTransformLayout.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Engine/Graphics/Transformation/CanonicalTransformLayout.cs)
- [`ColorPaletteView.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Controls/PropertyEditors/ColorPaletteView.cs) / [`ColorPaletteService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Controls/PropertyEditors/ColorPaletteService.cs) / [`DefaultColorPalette.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Controls/PropertyEditors/DefaultColorPalette.cs)
- [`LibraryItemPickerFlyoutPresenter.axaml`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Controls/Styling/PropertyEditors/LibraryItemPickerFlyoutPresenter.axaml) / [`SelectLibraryItemDialogViewModel.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Editor.Components/PropertyEditors/ViewModels/SelectLibraryItemDialogViewModel.cs) / [`LibraryThumbnailCapture.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Editor.Components/LibraryThumbnails/LibraryThumbnailCapture.cs)
- [`NumberSliderEditor.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Controls/PropertyEditors/NumberSliderEditor.cs) / [`ValueSliderField.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Controls/PropertyEditors/ValueSliderField.cs) / [`NumberBoxDrag.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Controls/PropertyEditors/NumberBoxDrag.cs) / [`NumberEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Editor.Components/PropertyEditors/ViewModels/NumberEditorViewModel.cs)
- [`MultiElementEditSession.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Editor.Components/ElementPropertyTab/ViewModels/MultiElementEditSession.cs) / [`PropertyEditorMenu.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml)
- [`StringEditor.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Controls/Styling/PropertyEditors/StringEditor.axaml) / [`CustomDataTypes.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Core/CustomDataTypes.cs)
- [`VectorEditorBase.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Controls/PropertyEditors/VectorEditorBase.cs) / [`HeaderScrubGesture.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Controls/PropertyEditors/HeaderScrubGesture.cs)
- [`FilterEffectEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Editor.Components/PropertyEditors/ViewModels/FilterEffectEditorViewModel.cs) / [`FilterEffectListItemEditor.axaml`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Editor.Components/PropertyEditors/Views/FilterEffectListItemEditor.axaml) / [`TransformHandlesOverlay.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Views/TransformHandlesOverlay.cs)
- [`PropertyEditorMenu.axaml.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml.cs) / [`PropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel.cs) / [`MeshWarp.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Graphics/FilterEffects/MeshWarp.cs)
- [`IEditingStageProvider.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Engine/IEditingStageProvider.cs) / [`PlayerViewModel.EditingStage.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl/ViewModels/PlayerViewModel.EditingStage.cs)
- [`NumberEditorHelper.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/Helpers/NumberEditorHelper.cs) / [`NumericExpressionEvaluator.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/Helpers/NumericExpressionEvaluator.cs) / [`RelativeUnitParser.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/PropertyEditors/RelativeUnitParser.cs) / [`DragSession.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/Helpers/DragSession.cs)
