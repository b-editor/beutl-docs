---
title: Extensions
description: Extension settings
---
![](_images/extension-settings.png)

## Update timing {/* #update-timing */}

Choose when store-installed extensions are updated. Automatic updates are applied on the next launch before any project opens.

- **Notify only**: Checks for updates at startup and shows **Package updates are available.** Clicking **Open** takes you to **Library** in the **Extensions** window to update manually.
- **With Beutl updates**: Downloads compatible extension updates whenever Beutl prepares an [application update](../get-started/install.md#updating-beutl), then applies them on the first launch of the new version (the ready notification shows how many are included). If you update Beutl manually, the new version checks on first launch. Between Beutl updates, behaves like **Notify only**.
- **Always update automatically** **(default)**: Downloads extension updates at startup, immediately when selected, and every six hours while running.

Extensions only update to releases compatible with your Beutl version, and every download is verified against the store's published digest. Extensions requiring license acceptance, as well as materials and templates, must be updated manually. After updates are applied on launch, a notification shows **Automatic extension update complete**.

![](_images/decoder-priority-settings.png)

Reorder decoders to change their priority—decoders higher in the list are tried first.

## Development builds {/* #development-builds */}

Extensions that an agent or a developer loaded from their build folders while making them are listed under **Development builds**. The section is shown only when there is such a build, and only for settings of this computer. Each row shows the extension's name and the folder it was built in. A development build loads every time Beutl starts, until you remove it with **Remove**. Removing it unloads the build if it is loaded, leaves its objects in open scenes as placeholders, clears the undo history of the scenes that used it, and deletes the copies Beutl made. Nothing asks for confirmation, because the next `reload_extension` call brings the extension back; rebuilding alone does not load it again.

## Extension Settings

Configure settings for individual extensions.

### FFmpeg Decoder

![](_images/ffmpeg-decoder-settings.png)

#### ThreadCount

Sets the number of threads used for decoding:

- Less than `0`: Uses the device's thread count (up to 16).
- `0`: Lets FFmpeg detect the thread count automatically.

Default: **`-1`**

#### Acceleration

Selects the hardware acceleration backend used for decoding:

- Software **(default)**
- Auto
- VDPAU
- CUDA
- VAAPI
- DXVA2
- QSV
- VideoToolbox
- D3D11VA
- DRM
- OpenCL
- MediaCodec
- Vulkan

### Media Foundation Decoding

![](_images/media-foundation-decoder-settings.png)

#### Use DXVA2

Uses DirectX Video Acceleration 2.0 for faster hardware-assisted video decoding.

Default: **On**

#### Video Stream Seek Threshold

Performs a seek when loading a frame farther away than this frame count.

Default: **`30`**

#### Audio Stream Seek Threshold

Performs a seek when loading a sample farther away than this sample count.

Default: **`30000`**

#### Number of Frames to Cache

Default: **`4`**

#### Number of Samples to Cache

Default: **`20`**

## Source

- [`ExtensionsSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl/Pages/SettingsPages/ExtensionsSettingsPage.axaml) / [`ExtensionsStrings.resx`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl.Language/ExtensionsStrings.resx) (**Development builds**)
- [`FFmpegDecodingSettings.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.FFmpeg.Core/Decoding/FFmpegDecodingSettings.cs)
- [`UpdateConfig.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Configuration/UpdateConfig.cs) / [`ExtensionsSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Pages/SettingsPages/ExtensionsSettingsPage.axaml)
- [`CheckForPackageUpdatesTask.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/StartupTasks/CheckForPackageUpdatesTask.cs) / [`LoadInstalledExtensionTask.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/StartupTasks/LoadInstalledExtensionTask.cs)
- [`PackageManager.ExtensionUpdates.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Api/Services/PackageManager.ExtensionUpdates.cs) / [`PackageInstaller.ExtensionUpdates.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Api/Services/PackageInstaller.ExtensionUpdates.cs)
