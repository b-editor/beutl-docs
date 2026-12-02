---
title: Performance
description: Settings for the GPU, the frame and node caches, and proxy storage
---

## GPU {/* #gpu */}

Selects the GPU that renders. The list shows **Auto** __(default value)__ and each GPU that Beutl finds. A change takes effect after Beutl restarts.

## Frame Cache

![](_images/frame-cache.png)

### Enable Frame Cache

When enabled, frame caching is activated.

The default setting is __"Off"__.

### Maximum Byte Size

Adjust the cache size to not exceed this byte size (in megabytes).

The default value is half of the memory available to the .NET runtime. This follows a container or job memory limit when one is configured, rather than always using the device's physical memory.

### Scale

When saving the cache to memory, use this setting to reduce resolution to save memory.

- Original
- Match preview screen __(default value)__
- Half
- Quarter

:::tip
If the preview screen size is equal to or larger than the original size, the resolution remains unchanged.
:::

### Color Space

When saving the cache to memory, use this setting to change the color space to save memory.

- RGBA __(default value)__
- YUV

:::tip
YUV uses I420.
:::

## Node Cache

![](_images/node-cache.png)

### Enable Node Cache

When enabled, node caching is activated.

The default setting is __"Off"__.

:::caution
The node cache can change what the preview renders, and it rarely helps while content is animating; it may slow rendering instead. Export always renders without it, so the preview may not match the exported result.
:::

### Maximum Pixel Count

Nodes exceeding this pixel count will not be cached.

The default value is __"1000000"__.

### Minimum Pixel Count

Nodes below this pixel count will not be cached.

The default value is __"1"__.

## Proxy Media

These settings control where the [proxy media](../reference/tool-tabs/proxies.md) is stored. Whether the preview uses proxies is set on the [Preview](./preview.md#preview-source) page.

### Store Location

Proxy files are stored in this folder.

The default location is the `proxies` folder in Beutl's home directory. A change takes effect after Beutl restarts.

### Maximum Store Size

When the store exceeds this size (in GiB), Beutl removes the least-recently-used proxies.

The default value is __"50"__ GiB (allowed range: 5–500). A change takes effect after Beutl restarts.

### Default Preset

Sets the quality preset initially selected in the Proxies tool tab.

- Half proxy (1/2)
- Quarter proxy (1/4) __(default value)__
- Eighth proxy (1/8)

## Source

- [`PerformanceSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/PerformanceSettingsPage.axaml) / [`PerformanceSettingsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/SettingsPages/PerformanceSettingsPageViewModel.cs)
- [`EditorConfig.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Configuration/EditorConfig.cs) / [`ProxyStoreConfig.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Configuration/ProxyStoreConfig.cs) / [`GraphicsConfig.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Configuration/GraphicsConfig.cs)
