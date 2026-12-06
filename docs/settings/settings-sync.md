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
- **Pinned items**: Items pinned in pickers: fonts, items in the Library item picker, FFmpeg video and audio codecs, and the profiles and presets in the Export tab's profile picker. When two environments change the same list, the one synced last wins. Names are kept even where this computer lacks them, such as a font that is not installed.
- **Browser**: The [Browser](../reference/tool-tabs/web-browser.md) tab's bookmarks and its [search and privacy settings](../reference/tool-tabs/web-browser.md#search-and-privacy): search engine, search suggestions, keeping the download history, ad blocking, and filter lists. The download history itself stays local, and so does **Let agents use the browser**.
- **Dock layouts**: [Saved dock layouts](../reference/tool-tabs/dock-layout.md). Saving, renaming, or removing a layout on one environment does the same on the others.
- **Export presets**: The presets you made in the [Export](../reference/tool-tabs/output.md) tab, without their destination file. The built-in platform presets are not synced.
- **Templates**: Object templates at the top level of the `templates` folder in Beutl's home folder, and node templates. Templates installed with packages are not synced. A template too large to sync goes without its preview image; if it is still too large, it stays on this computer and the status line says so.
- **Extension settings**: Settings of installed extensions whose authors declare that they sync.

Turning sync on, or a category back on, keeps the items of both sides in pinned items, bookmarks, dock layouts, and export presets. For a layout or preset that both sides have under the same name, your choice decides.

## Values for each environment

Hardware-dependent settings—such as GPU, frame cache, and node cache—are stored per environment and marked with a **Per environment** icon after their label. Changes to these settings apply only to the current computer.

While sync is enabled, pages containing synced settings show **Apply changes to** beside the page title. It resets to **All environments** each time you open the Settings dialog, and your selection persists as you switch between settings pages:

- **All environments**: Updates the shared value used by every environment that does not have a local override.
- **This environment**: Saves a custom value for this computer only.
- **Another environment, by its name**: The pages show that environment's values, and a change applies to that environment only. Nothing on this computer changes. Settings that only their own computer can change, such as the GPU and the Agent tab's **Default provider**, **Default model**, and **Default permission mode**, are shown read-only, and settings that are not synced are hidden.

When environments have different values for a setting, a **Differs between environments** indicator appears on that row. Open its menu to inspect each environment's value, or—for shared settings—choose **Use the default on this environment** or **Set every environment to this value**. With another environment selected, the first item acts on that environment.

## Managing sync

- **Sync now**: Triggers an immediate sync. The status line displays the last sync timestamp or the reason the last attempt failed.
- **More actions**: Provides **Turn off sync** and **Delete synced data in the cloud**. Deleting cloud data disables sync on this computer and stops syncing on other environments while preserving their local settings. It also provides **Export to a file…** and **Import from a file…**, which are there with sync off as well; see [Exporting settings to a file](#exporting-to-a-file).
- **Environments**: Lists the current environment first. Click **Rename** to change its name, or **Remove** on another environment to delete its stored overrides and disconnect it from sync.

Besides startup and **Sync now**, Beutl syncs about 2 seconds after you change something, when the main window becomes active more than 30 seconds after the last sync, and 10 minutes after the last sync. A change made on another environment therefore arrives without a restart.

If syncing changes the display language, a notification lets you know that the change takes effect after restarting Beutl.

While sync is on, Beutl lets you know with a notification when other environments of your account use extensions that this one does not have and that are in your account's library. Each extension is suggested once. **Open** shows the **Library** page of the Extensions window, where you can install them. Nothing is installed automatically.

## Exporting settings to a file {/* #exporting-to-a-file */}

**Export to a file…** saves the settings of this computer as one JSON file, named `beutl-settings-<date>.json` by default, as a backup or to carry them to a computer without the cloud. It holds every category above except **Templates**, and only what sync would upload: no file paths, secrets, window positions, or recent files.

**Import from a file…** reads the file first, and refuses a file that is too large, is not a Beutl settings file, comes from a newer version of Beutl, or is damaged, without changing anything. Otherwise it asks for confirmation, then:

- Overwrites the current settings with the file's. Settings kept per environment, such as the GPU and cache sizes, are imported only from a file this environment exported.
- Imports keyboard shortcuts only from a file exported on the same operating system.
- Adds the file's items to lists such as presets, layouts, and bookmarks. An item that both have takes the file's version, and nothing is removed.

While sync is on, the imported changes reach your other environments like any change you make.

## Source

- [`SettingsSyncSection.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/SettingsSyncSection.axaml) / [`SettingsSyncSectionViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/SettingsPages/SettingsSyncSectionViewModel.cs)
- [`SettingsSyncScopeSelector.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/SettingsSyncScopeSelector.axaml) / [`SettingsSyncRowIndicator.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/SettingsSyncRowIndicator.axaml) / [`SettingsSyncScopeViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/SettingsPages/SettingsSyncScopeViewModel.cs)
- [`SettingSyncScope.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Configuration/SettingSyncScope.cs) / [`SettingsSyncService.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Api/Services/SettingsSync/SettingsSyncService.cs)
- [`SettingsSyncPromptLibraryDocument.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/SettingsSync/SettingsSyncPromptLibraryDocument.cs) / [`SettingsSyncColorPalettesDocument.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/SettingsSync/SettingsSyncColorPalettesDocument.cs)
- [`SettingsStrings.resx`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Language/SettingsStrings.resx)
- [`SettingsSyncSectionViewModel.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/SettingsPages/SettingsSyncSectionViewModel.cs) / [`AppRuntime.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/AppRuntime.cs) (categories)
- [`SettingsSyncPickerPinsDocument.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Api/Services/SettingsSync/SettingsSyncPickerPinsDocument.cs) / [`SettingsSyncBrowserDocument.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/SettingsSync/SettingsSyncBrowserDocument.cs) / [`SettingsSyncDockLayoutsDocument.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/SettingsSync/SettingsSyncDockLayoutsDocument.cs) / [`SettingsSyncOutputPresetsDocument.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/SettingsSyncOutputPresetsDocument.cs) / [`SettingsSyncTemplatesDocument.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/SettingsSync/SettingsSyncTemplatesDocument.cs) / [`SettingsSyncExtensionSettingsDocument.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Api/Services/SettingsSync/SettingsSyncExtensionSettingsDocument.cs)
- [`SettingsSyncScopeViewModel.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/SettingsPages/SettingsSyncScopeViewModel.cs) / [`SettingsSyncScopes.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Api/Services/SettingsSync/SettingsSyncScopes.cs) (other environments)
- [`SettingsSyncService.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Api/Services/SettingsSync/SettingsSyncService.cs) (when it syncs) / [`SettingsSyncExtensionsNotifier.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/SettingsSyncExtensionsNotifier.cs)
- [`SettingsSyncExportFile.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Api/Services/SettingsSync/SettingsSyncExportFile.cs) (export and import)
