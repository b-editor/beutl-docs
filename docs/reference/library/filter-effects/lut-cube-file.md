---
title: "LUT (Cube File)"
description: "Applies a 3D LUT loaded from a .cube file."
sidebar_position: 20
---

# LUT (Cube File)

Applies a 3D LUT (Look-Up Table) loaded from a `.cube` file to the layer. `Strength` blends the LUT with the original.

## Library location

Library → Filter Effect → Color Correction → LUT (Cube File)

## Properties

### Source

The `.cube` LUT file to apply.

- **Type:** `CubeSource?`
- **Default:** `null`
- **Animatable:** No

### Strength

How much of the LUT is mixed in (0 = original, 100 = full LUT).

- **Type:** `float`
- **Default:** `100`
- **Animatable:** Yes
- **Range:** `[0, 100]`

## Picking a LUT from the library

The **LUT library** button on the `Source` row opens a picker of the `.cube` files in the `luts` folder of the Beutl home directory (`~/.beutl` by default) and in folders you add. It works like the picker that adds effects: search, pin, and switch between a list and tiles. Each tile shows the element's frame at the playhead through that LUT. A file that cannot be read as a LUT shows why and cannot be applied. Choosing a file sets `Source` in one undo step, as the file picker does.

Add folders with **Add folder…** in the picker. **LUT folders** in the row's ⋮ menu lists the added folders, with **Remove folder** for each. Beutl comes with no LUTs.

## Usage

Assign a `.cube` file to `Source`. Starting with a `Strength` of 50–80% rather than full intensity often looks more natural.

## Source

[`src/Beutl.Engine/Graphics/FilterEffects/LutEffect.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Graphics/FilterEffects/LutEffect.cs)

- [`CubeSourceEditor.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/PropertyEditors/Views/CubeSourceEditor.axaml) / [`CubeSourceEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/PropertyEditors/ViewModels/CubeSourceEditorViewModel.cs) / [`PropertyEditorMenu.axaml.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml.cs) (the LUT library)
