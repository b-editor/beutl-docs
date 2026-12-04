---
title: View
description: 'Explanation of settings for language, theme, and more in Beutl.'
---
![Screenshot of view settings](_images/view-settings.png)
## Theme

- **Dark** **(default)**: Beutl's custom near-black theme.
- **Dark (Classic)**: Plain dark theme without the design overrides applied by **Dark**.
- **Light**
- **High Contrast**
- **Follow System**

Themes may include their own accent color, which is used unless you choose a custom [accent color](#accent-color). **Dark** uses a blue accent (`#2563EB`), while the other built-in themes follow the OS accent color.

Extensions can also register custom themes, which appear in this list alongside the built-in options. See [Types of Extensions You Can Develop](../extensions/available-extensions.md).

:::note
Settings from Beutl 1.x migrate automatically: profiles set to **Light**, **High Contrast**, or **Follow System** keep their choice, while profiles using the old default switch to the new **Dark** theme.
:::

## Language

- Japanese
- English
- Simplified Chinese
- Korean
- Spanish

## Accent Color

Choose any custom accent color for the UI.

![Screenshot of accent color settings](_images/accent-color.png)

## Use Native Context Menus

Renders right-click menus (including text box menus) as standard macOS native menus with system appearance, keyboard navigation, and accessibility. Changes apply to the next menu you open without requiring a restart.

Native menus follow the macOS light or dark appearance instead of Beutl's theme and do not display item icons. Menus containing elements unsupported by native menus (such as non-text headers) continue to use Beutl's custom style. Disable this option to use Beutl's menus everywhere.

macOS only. Default: **On**

## Source

- [`LocalizeService.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Language/LocalizeService.cs)
- [`ViewSettingsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/ViewModels/SettingsPages/ViewSettingsPageViewModel.cs)
- [`NativeContextMenus.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Controls/NativeContextMenu/NativeContextMenus.cs)
