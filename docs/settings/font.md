---
title: Fonts
Description: Set the directory to load fonts from
---

Configure the directories from which Beutl loads fonts.

**Example for Windows**
![Example of font settings screen on Windows](_images/font-settings-on-windows.png)

**Example for Linux**
![Example of font settings screen on Linux](_images/font-settings-on-linux.png)

## Adding fonts without a restart

Beutl watches its font folders: the system's font folders, the folders added here, the `materials` folder in Beutl's home folder, where packages put their fonts, and the open project's `resources/fonts` folder. A font file that appears in one of them can be used about 0.3 seconds after the last change to the files, and a deleted one goes away. The preview is drawn again, and the notice about missing fonts comes and goes accordingly. Adding or removing a folder here applies at once as well.

## Finding a font in the property editor

The font picker searches localized font family names across all languages embedded in each font, so searching for either `Yu Gothic` or `游ゴシック` finds the same family regardless of your UI language.

Search ignores letter case, full-width/half-width variants, and hiragana/katakana differences. You can omit spaces or hyphens (`notosans` matches `Noto Sans`) or enter multiple keywords to narrow results. Closer matches rank first, ahead of pinned fonts.

Each entry renders in its own typeface—including fonts from material packages, the current project, or custom folders added here. Hovering shows the plain-text name in a tooltip (helpful for symbol fonts), and long names scroll when hovered or selected. On macOS, unpinned dot-prefixed system UI fonts appear at the end of the list (when the search box is empty, pinned fonts still sort ahead of unpinned ones).

## Source

- [`FontFamilyNames.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Controls/PropertyEditors/FontFamilyNames.cs)
- [`FontFamilySearchQuery.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Controls/PropertyEditors/FontFamilySearchQuery.cs)
- [`FontFamilyPickerFlyoutViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Controls/PropertyEditors/FontFamilyPickerFlyoutViewModel.cs)
- [`FontWatcher.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Engine/Media/Font/FontWatcher.cs) / [`FontManager.Files.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Engine/Media/Font/FontManager.Files.cs) (fonts without a restart)
