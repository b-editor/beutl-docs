---
title: Performance
description: Settings for the GPU, the frame and node caches, and proxy storage
---

## GPU {/* #gpu */}

Selects the GPU used for rendering. Choose **Auto** **(default)** or any detected GPU. Changes take effect after restarting Beutl.

## Frame Cache

![](_images/frame-cache.png)

### Enable Frame Cache

Enables or disables in-memory frame caching.

Default: **Off**

### Maximum Byte Size

Sets the upper limit for the frame cache in megabytes.

By default, this is half the memory available to the .NET runtime (respecting container or job memory limits when configured, rather than always using total physical RAM).

### Scale

Reduces cached frame resolution to save memory:

- Original
- Match preview screen **(default)**
- Half
- Quarter

:::tip
If the preview viewport is equal to or larger than the original resolution, the resolution is kept unchanged.
:::

### Color Space

Changes the color space of cached frames to reduce memory usage:

- RGBA **(default)**
- YUV

:::tip
YUV uses I420 format.
:::

## Node Cache

![](_images/node-cache.png)

### Enable Node Cache

Enables or disables render-node caching.

Default: **Off**

:::caution
Node caching can alter preview rendering and rarely helps while content is animating—it may even reduce performance. Because exports never use the node cache, the preview may differ from the exported video.
:::

### Maximum Pixel Count

Nodes larger than this pixel count are not cached.

Default: **`1000000`**

### Minimum Pixel Count

Nodes smaller than this pixel count are not cached.

Default: **`1`**

## Proxy Media

Configures storage for [proxy media](../reference/tool-tabs/proxies.md). To control whether the preview uses proxies, see [Preview](./preview.md#preview-source).

### Store Location

Folder where proxy files are saved. Defaults to the `proxies` folder inside Beutl's home directory. Changes take effect after restarting Beutl.

### Maximum Store Size

Maximum total storage size for proxies in GiB. When exceeded, Beutl evicts the least-recently-used proxies.

Default: **`50`** GiB (range: 5–500). Changes take effect after restarting Beutl.

### Default Preset

Sets the quality preset initially selected in the Proxies tool tab:

- Half proxy (1/2)
- Quarter proxy (1/4) **(default)**
- Eighth proxy (1/8)

## Source

- [`PerformanceSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/PerformanceSettingsPage.axaml) / [`PerformanceSettingsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/SettingsPages/PerformanceSettingsPageViewModel.cs)
- [`EditorConfig.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Configuration/EditorConfig.cs) / [`ProxyStoreConfig.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Configuration/ProxyStoreConfig.cs) / [`GraphicsConfig.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Configuration/GraphicsConfig.cs)
