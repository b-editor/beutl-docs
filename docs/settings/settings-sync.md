---
title: Settings Sync
description: Keep your settings the same on every computer you sign in to.
---

Settings sync keeps your Beutl settings consistent across every computer where you sign in with your Beutl account. Each synced computer is called an environment.

## Turning sync on

Open **Settings → Account** and sign in. While signed out, sync pauses, and any changes you make are uploaded when you sign back in to the same account.

In the **Settings sync** section, click **Turn on sync**. If synced data already exists in the cloud, choose how to initialize this computer:

- **Use the cloud's settings**
- **Replace the cloud with this environment's settings**

In either case, other environments retain their per-environment values.

## What to sync

Select which categories to synchronize under **What to sync**:

- **Settings**: Values from the Settings dialog. **Font** and **Privacy** settings always stay local.
- **Keymap**: Custom keyboard shortcuts.
- **Prompt Library**: AI prompt library templates and pinned prompts (unpinned prompts stay local).
- **Color Palette**: Global color palettes (recent colors and project-scoped palettes stay local).

## Values for each environment

Hardware-dependent settings—such as GPU, frame cache, and node cache—are stored per environment and marked with a **Per environment** icon after their label. Changes to these settings apply only to the current computer.

While sync is enabled, pages containing synced settings show **Apply changes to** beside the page title. It resets to **All environments** each time you open the Settings dialog, and your selection persists as you switch between settings pages:

- **All environments**: Updates the shared value used by every environment that does not have a local override.
- **This environment**: Saves a custom value for this computer only.

When environments have different values for a setting, a **Differs between environments** indicator appears on that row. Open its menu to inspect each environment's value, or—for shared settings—choose **Use the default on this environment** or **Set every environment to this value**.

## Managing sync

- **Sync now**: Triggers an immediate sync. The status line displays the last sync timestamp or the reason the last attempt failed.
- **More actions**: Provides **Turn off sync** and **Delete synced data in the cloud**. Deleting cloud data disables sync on this computer and stops syncing on other environments while preserving their local settings.
- **Environments**: Lists the current environment first. Click **Rename** to change its name, or **Remove** on another environment to delete its stored overrides and disconnect it from sync.

If syncing changes the display language, a notification lets you know that the change takes effect after restarting Beutl.

## Source

- [`SettingsSyncSection.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/SettingsSyncSection.axaml) / [`SettingsSyncSectionViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/SettingsPages/SettingsSyncSectionViewModel.cs)
- [`SettingsSyncScopeSelector.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/SettingsSyncScopeSelector.axaml) / [`SettingsSyncRowIndicator.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/SettingsSyncRowIndicator.axaml) / [`SettingsSyncScopeViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/SettingsPages/SettingsSyncScopeViewModel.cs)
- [`SettingSyncScope.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Configuration/SettingSyncScope.cs) / [`SettingsSyncService.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Api/Services/SettingsSync/SettingsSyncService.cs)
- [`SettingsSyncPromptLibraryDocument.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/SettingsSync/SettingsSyncPromptLibraryDocument.cs) / [`SettingsSyncColorPalettesDocument.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/SettingsSync/SettingsSyncColorPalettesDocument.cs)
- [`SettingsStrings.resx`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Language/SettingsStrings.resx)
