---
title: Settings Sync
description: Keep your settings the same on every computer you sign in to.
---

Settings sync keeps your settings the same in every environment you sign in to with your Beutl account. Each computer that syncs is an environment.

## Turning sync on

Open **Settings → Account** and sign in. Sync needs a sign-in; while you are signed out, sync pauses, and changes made in the meantime are uploaded when you sign in again.

In the **Settings sync** section, click **Turn on sync**. When the cloud already holds synced data, choose how to start:

- **Use the cloud's settings**
- **Replace the cloud with this environment's settings**

Either way, other environments keep their own values.

## What to sync

Choose the categories to sync under **What to sync**:

- **Settings**: the values in the Settings dialog. The **Font** and **Privacy** settings never leave the computer.
- **Keymap**: your keyboard shortcuts.
- **Prompt Library**: the templates and pinned prompts of the AI prompt library. Unpinned prompts are not synced.
- **Color Palette**: your color palettes. Recent colors and the palettes saved in a project are not synced.

## Values for each environment

Some settings depend on the computer, such as the GPU, the frame cache, and the node cache. Each environment keeps its own value of them, and their rows show the **Per environment** icon after the name. A change to them applies to this environment only.

While sync is on, the pages with synced settings show **Apply changes to** at the right of the page title. **All environments** changes the shared value, which every environment uses unless it has a value of its own. **This environment** gives this computer a value of its own. The dialog opens on **All environments**.

When environments use different values, a mark appears on the row (**Differs between environments**). Its menu lists each value with the environments that use it. For a shared setting, it also offers **Use the default on this environment** and **Set every environment to this value**.

## Managing sync

- **Sync now** syncs at once. The status line shows the time of the last sync, or why the last one failed.
- The **More actions** button holds **Turn off sync** and **Delete synced data in the cloud**. Deleting the data turns sync off here; other environments stop syncing and keep their settings.
- **Environments** lists this environment first. Use **Rename** to change its name. **Remove** on another environment deletes that environment's own values, and that computer stops syncing and asks to turn sync on again.

When a sync changes the language, a notification says that it applies after you restart Beutl.

## Source

- [`SettingsSyncSection.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/SettingsSyncSection.axaml) / [`SettingsSyncSectionViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/SettingsPages/SettingsSyncSectionViewModel.cs)
- [`SettingsSyncScopeSelector.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/SettingsSyncScopeSelector.axaml) / [`SettingsSyncRowIndicator.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/SettingsSyncRowIndicator.axaml) / [`SettingsSyncScopeViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/SettingsPages/SettingsSyncScopeViewModel.cs)
- [`SettingSyncScope.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Configuration/SettingSyncScope.cs) / [`SettingsSyncService.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Api/Services/SettingsSync/SettingsSyncService.cs)
- [`SettingsSyncPromptLibraryDocument.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/SettingsSync/SettingsSyncPromptLibraryDocument.cs) / [`SettingsSyncColorPalettesDocument.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/SettingsSync/SettingsSyncColorPalettesDocument.cs)
- [`SettingsStrings.resx`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Language/SettingsStrings.resx)
