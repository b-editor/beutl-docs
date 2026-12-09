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

## App Icon

Choose the icon Beutl shows for itself.

- **Dark** **(default)**
- **Light**
- **Follow theme**: the light icon while the application's theme is light, and the dark icon otherwise. With **Follow System**, the system's appearance decides; on macOS, a change that happens while Beutl is closed shows in the Dock icon only after you start Beutl again.

The icon appears on every Beutl window, in the title bar, and on the **Information** page. Beutl also applies it where the operating system shows it: on Windows, shortcuts to the running `Beutl.exe` in the Start menu, on the desktop, and pinned to the taskbar, except a shortcut whose icon you chose yourself and shortcuts in shared folders that an all-users install created, which keep their original icon; on macOS, the Dock icon, also while Beutl is not running (tiles pinned before preview.19 need pinning again); and on Linux, the launcher of the Flatpak or `.deb` install. On GNOME the new icon in the launcher can appear only after the shell redraws its icons, at the next sign-in.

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

## Reduce Motion

With **Reduce motion** on, nothing in the interface slides, grows, or pushes its neighbors aside over time. Panels, cards, and rows that appear or leave fade in place, and everything else takes its new place and size at once: expanders, the project list, the pages of the Version Control tab, the Agent tab, sizes that change when you point at them, and on the timeline, clips, inline lanes, scrolling to a clip, and zoom to fit. The change applies at once, without a restart.

It does not reach every animation: the knob of a switch, selection indicators, and indicators that show work in progress, such as the title bar's status icon, keep moving. Beutl does not follow the operating system's reduce motion preference.

Default: **Off**

## Source

- [`LocalizeService.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Language/LocalizeService.cs)
- [`ViewSettingsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/ViewModels/SettingsPages/ViewSettingsPageViewModel.cs)
- [`ViewConfig.cs`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl.Configuration/ViewConfig.cs) / [`ViewSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl/Pages/SettingsPages/ViewSettingsPage.axaml) / [`SettingsStrings.resx`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl.Language/SettingsStrings.resx) (**App Icon**)
- [`NativeContextMenus.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Controls/NativeContextMenu/NativeContextMenus.cs)
- [`ViewSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Pages/SettingsPages/ViewSettingsPage.axaml) / [`ViewConfig.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Configuration/ViewConfig.cs) / [`UiMotion.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Controls/UiMotion.cs) (Reduce motion)
