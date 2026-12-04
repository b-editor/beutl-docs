---
title: Fonts
Description: Set the directory to load fonts from
---

Configure the directories from which Beutl loads fonts.

**Example for Windows**
![Example of font settings screen on Windows](_images/font-settings-on-windows.png)

**Example for Linux**
![Example of font settings screen on Linux](_images/font-settings-on-linux.png)

## Finding a font in the property editor

The font picker searches localized font family names across all languages embedded in each font, so searching for either `Yu Gothic` or `游ゴシック` finds the same family regardless of your UI language.

Search ignores letter case, full-width/half-width variants, and hiragana/katakana differences. You can omit spaces or hyphens (`notosans` matches `Noto Sans`) or enter multiple keywords to narrow results. Closer matches rank first, ahead of pinned fonts.

Each entry renders in its own typeface—including fonts from material packages, the current project, or custom folders added here. Hovering shows the plain-text name in a tooltip (helpful for symbol fonts), and long names scroll when hovered or selected. On macOS, unpinned dot-prefixed system UI fonts appear at the end of the list (when the search box is empty, pinned fonts still sort ahead of unpinned ones).

## Source

- [`FontFamilyNames.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Controls/PropertyEditors/FontFamilyNames.cs)
- [`FontFamilySearchQuery.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Controls/PropertyEditors/FontFamilySearchQuery.cs)
- [`FontFamilyPickerFlyoutViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Controls/PropertyEditors/FontFamilyPickerFlyoutViewModel.cs)
