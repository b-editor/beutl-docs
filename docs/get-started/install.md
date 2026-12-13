---
title: Installation
description: How to install and update Beutl
sidebar_position: 1
---

This page explains how to install and update Beutl.

In the commands below, replace `{version}` with the version of Beutl you are installing.

## System requirements {/* #system-requirements */}

Beutl supports x64 and ARM64 computers. On x64, your processor must support x86-64-v2 (the CX16, POPCNT, SSE3, SSSE3, SSE4.1, and SSE4.2 instructions). All Intel and AMD processors still supported by their manufacturers include these instructions; the last processors without them reached end of support around 2013. Because the bundled .NET 11 runtime [requires them](https://learn.microsoft.com/dotnet/core/compatibility/jit/11/minimum-hardware-requirements), Beutl 2.0.0-preview.12 and later will not start on x64 processors that lack x86-64-v2. ARM64 requirements have not changed.

## For Windows

Windows builds are available for both x64 and ARM64. On an ARM64 device, use an installer with `arm64` in its file name.

### Using the standalone installer (recommended)

1. Download and run `beutl-standalone-setup.exe` (or `beutl-standalone-arm64-setup.exe` on ARM64).
2. Follow the on-screen instructions to complete installation.
3. Launch `Beutl.exe`.

The installer asks who should have access to Beutl:

- **Install for me only** (recommended): Requires no administrator privileges and installs to `%LOCALAPPDATA%\Programs\Beutl`.
- **Install for all users**: Requires administrator privileges and installs to `Program Files`.

If Beutl is already installed, the installer keeps your existing installation scope without asking again.

All release packages bundle the .NET runtime. Lightweight installers and framework-dependent archives are no longer distributed; if you are updating from an older lightweight or portable Windows installation, download the standalone installer instead.

## For Debian and Ubuntu

The Debian package supports Ubuntu 22.04, 24.04, and 26.04, as well as Debian 12 and 13.

### Installing from Debian package

1. Download `beutl_{version}_amd64.deb` for x64 or `beutl_{version}_arm64.deb` for ARM64. Adjust the filename in the command below to match your download.
2. Run the following commands:
```sh
sudo apt update
sudo apt install ./beutl_{version}_amd64.deb
```
3. Installation is complete.

### Manual installation

1. Download and extract `Beutl-linux-x64-standalone-{version}.zip` or `Beutl-linux-arm64-standalone-{version}.zip` for your architecture.
2. Use `chmod` to grant execute permission to `Beutl`, `Beutl.ExceptionHandler`, `Beutl.PackageTools.UI`, `Beutl.FFmpegWorker`, and `Beutl.AgentToolkit.Mcp`.
3. Launch `Beutl`.

## For Linux (Flatpak)

Flatpak lets you install Beutl on any Linux distribution without relying on a distribution-specific package.

:::note
Requires `flatpak` with the Flathub remote configured. On first install, the bundle downloads the `org.gnome.Platform` 51 runtime from Flathub.
:::

1. Download `Beutl-{version}.flatpak` for x64 or `Beutl-arm64-{version}.flatpak` for ARM64 from the release page. Adjust the filename in the command below to match your download.
2. Install the bundle for the current user:
```sh
flatpak install --user Beutl-{version}.flatpak
```
3. Launch Beutl:
```sh
flatpak run net.beditor.Beutl
```

After installation, Beutl also appears in your desktop environment's application menu.

### Updating a Flatpak installation

Beutl's built-in updater downloads the new Flatpak bundle and installs it into your existing user or system installation for the current architecture. Like other updates (see [Updating Beutl](#updating-beutl)), the bundle downloads in the background, and installation waits for your confirmation: click **Install** in the ready notification or in the update dialog. Choosing **Later** keeps the downloaded bundle until you quit Beutl, allowing you to install it later from the update dialog (accessible via the [Status](../reference/index.md#application-status) popup). Once the update finishes, restart Beutl to use the new version. The update to preview.20 also downloads the GNOME 51 runtime once (about 166 MB), unless it is already installed.

System-wide installations (the default for `flatpak install` and GNOME Software) require administrator privileges. After you click **Install**, your desktop environment prompts for your password once. If you cancel or authentication fails, click **Retry**, or open **Release notes** to download and install the update manually.

## For macOS

1. Download `Beutl.osx_arm64.app.zip` (Apple Silicon) or `Beutl.osx_x64.app.zip` (Intel).
2. Double-click the downloaded archive to extract it.
3. Double-click `Beutl.app` to launch Beutl.

## Updating Beutl

When Beutl detects a new version at startup, it downloads the update in the background so you can keep editing. A brief **Downloading the update** notification (with a **Release notes** link) appears, and the [Status](../reference/index.md#application-status) button in the title bar displays download progress. Mandatory updates download the same way, with **Must upgrade for continued use** added to the notification.

If you prefer to approve downloads manually, disable **Download updates automatically** on the **Info** page in Settings. Beutl will then show a notification with **Download** and **Release notes** buttons instead. When multiple Beutl instances are running, only one downloads automatically while the others show a **Download** button. You can open the update dialog from the Status popup at any time; click **Run in background** to hide it, or press `Esc` to cancel the update.

Once the update is ready, a notification displays the version with the following options:

- **Restart and update**: Closes Beutl, installs the update, and relaunches Beutl. On Windows, the installer runs silently without a wizard and shows only progress and errors. For Debian packages, this option appears as **Start installer**: Beutl closes and installs the update via `apt` in a terminal (prompting for your password), after which you can relaunch Beutl.
- **Update on quit**: Installs the update after you save your work and quit Beutl, leaving Beutl closed.
- **Release notes**: Opens the release page while keeping the notification visible.

Flatpak installations show **Install** and **Release notes** instead. See [Updating a Flatpak installation](#updating-a-flatpak-installation).

If installed extensions are updating alongside Beutl, the notification includes the count, such as **Extension updates included (2)**. See [Update timing](../settings/extension.md#update-timing).

If you postpone an update, Beutl reuses the cached file after a restart instead of downloading it again (Flatpak bundles are downloaded again). If downloading or preparing the update fails, both the notification and dialog display **Retry** along with the step that failed.

The first time you launch a newly published version, a notification offers a **Release notes** button to open that version's release page.

## Before updating

**Projects saved in 2.0.0-preview.16 require 2.0.0-preview.15 or later.** If you may need to revert to preview.14 or earlier, back up the entire project folder before saving in preview.16. See [Project Structure](./project-structure.md#version-compatibility).

**Since preview.12, x64 builds require a processor with x86-64-v2 support.** See [System requirements](#system-requirements).

After updating to preview.16, check any parts of your project that use these features:

- **Video**: Videos with keyframed speed may display slightly different source frames because speed curves are now integrated exactly. See [Video](../reference/library/drawables/sources/video.md).
- **Polar Coordinates**: Resizes the output by default, starts wrapping at the top, and maps the source's top edge to the outer rim. See [Polar Coordinates](../reference/library/filter-effects/polar-coordinates.md).
- **Delay Animation**: Timing for `From center` and ordering for `Random` may differ. See [Delay Animation](../reference/library/filter-effects/delay-animation.md).
- **Proxies**: Regenerate existing proxies after updating from preview.15. See [Proxies](../reference/tool-tabs/proxies.md).

Existing projects may also look different after updating to preview.15:

- **Transitions between [Backdrop](../reference/library/drawables/sources/backdrop.md) elements (such as two adjustment layers)** now blend the layers beneath them. Each side renders the underlying layers at its own timestamp, preventing abrupt cuts at the transition boundary. A Fade between two adjustment layers now passes through transparency at its midpoint, and moving transitions such as Push move the underlying layers with each side when **Clear Buffer** is off. See [Transitions](../reference/library/transitions/index.md#usage).
- **Transitions between groups using a [Portal](../reference/library/portal/portal-object.md)** blend the captured underlying layers in the same way.
- **SVGs in image brushes and 3D textures** are now rendered at display density and may appear sharper. See [SVG files](../reference/library/drawables/sources/image.md#svg-files).

Keyframes and expressions now work together: adding keyframes to a property with an expression preserves the expression, and adding an expression preserves existing keyframes. See [Expressions](./keyframe.md#expressions).

On Windows, **Restart and update** now installs without displaying the setup wizard and relaunches Beutl automatically (updating *to* preview.15 still shows the wizard because the older version launches the installer). New installations default to the current user, while existing all-user installations remain system-wide. See [For Windows](#for-windows).

On Windows 11, precision touchpad pinch gestures now zoom the timeline, Graph Editor, node graph, preview, path editor, and **Auto Split by Silence** waveform, matching macOS trackpad behavior. Elsewhere in the window, pinching no longer triggers `Ctrl` + wheel (preventing unintended number changes or list scrolling). On Windows 10, pinching still acts as `Ctrl` + wheel.

If you use an AI coding agent, [reinstall its Beutl integration](../advanced/ai-agents.md) after updating.

## Source

- [`FlatpakUpdater.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/FlatpakUpdater.cs)
- [`AppUpdateController.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/AppUpdateController.cs) / [`StartupNotificationService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/StartupNotificationService.cs)
- [`UpdateDialogViewModel.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/ViewModels/Dialogs/UpdateDialogViewModel.cs)
- [`release.yml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/.github/workflows/release.yml)
- [`build-debian-package.yml`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/.github/workflows/build-debian-package.yml)
- [`build-flatpak-package.yml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/.github/workflows/build-flatpak-package.yml)
- [`Build.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/nukebuild/Build.cs)
- [`global.json`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/global.json)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Core/Serialization/FileFormat.cs)
- [`AppUpdateController.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Services/AppUpdateController.cs) / [`UpdateConfig.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Configuration/UpdateConfig.cs) / [`InformationPage.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Pages/SettingsPages/InformationPage.axaml)
- [`BitmapColorSpaceMapping.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Engine/Media/BitmapColorSpaceMapping.cs)
- [`CheckForUpdatesTask.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/StartupTasks/CheckForUpdatesTask.cs) / [`AppUpdateController.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/AppUpdateController.cs) / [`UpdateDialogViewModel.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/ViewModels/Dialogs/UpdateDialogViewModel.cs) / [`UpdateDownloadCache.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/UpdateDownloadCache.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Core/Serialization/FileFormat.cs) / [`ProxyStoreIndex.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Engine/Media/Proxy/ProxyStoreIndex.cs) / [`UpdateConfig.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Configuration/UpdateConfig.cs)
- [`LayerEffect.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Engine/Graphics/FilterEffects/LayerEffect.cs) / [`Clipping.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Engine/Graphics/FilterEffects/Clipping.cs)
- [`beutl-setup.iss`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/nukebuild/beutl-setup.iss) / [`UpdateDialogViewModel.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl/ViewModels/Dialogs/UpdateDialogViewModel.cs) / [`DebianPackageInstaller.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl/Services/DebianPackageInstaller.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Core/Serialization/FileFormat.cs) / [`ElementTransitions.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.ProjectSystem/ProjectSystem/ElementTransitions.cs) / [`NativeScrollInput.Windows.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/Helpers/NativeScrollInput.Windows.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Core/Serialization/FileFormat.cs)
- [`net.beditor.Beutl.yml`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/packages/flatpak/net.beditor.Beutl.yml)
