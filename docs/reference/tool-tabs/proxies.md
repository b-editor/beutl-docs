---
title: "Proxies"
description: "Describes the role of the Proxies tab and the proxy media workflow."
sidebar_position: 17
---

# Proxies

Use this tab to **generate and manage proxy media**. Proxies are low-resolution copies of heavy video source files that make preview and scrubbing smoother. The preview can use a proxy while you edit, but **export always uses the original media**.

## Tab characteristics

- **Open by default**: No
- **Allow multiple instances**: No

## How to open

Open it from the menu bar via **View → Tools → Proxies**.

## How proxies work

- Proxies are generated **manually** from this tab; adding a video element does not create one automatically.
- Only **video sources** are proxied; still images and audio are skipped.
- A proxy is an **H.264 (libx264) `.mp4`** encoded by the FFmpeg extension. Three quality presets are available:

| Preset | Scale | Long edge limit |
|--------|-------|-----------------|
| Half proxy (1/2) | 50% | 1920 px |
| Quarter proxy (1/4) | 25% | 1280 px |
| Eighth proxy (1/8) | 12.5% | 960 px |

- The source file's **path, size, and modification time** form the key for its proxy. If any of them change, the proxy becomes **Stale** and is treated as missing until you regenerate it. Multiple elements (and multiple projects) that reference the same file with the same deinterlacing settings share one proxy.
- An element that uses [deinterlacing](../library/drawables/sources/video.md#deinterlacing) gets a proxy made with its deinterlacing settings, so the preview shows deinterlaced frames through the proxy as well. After you change an element's deinterlacing settings, the preview uses the original until you generate a proxy for the new settings.
- Proxies made by an earlier version of Beutl whose proxy format has since changed are treated as missing; generate them again.
- A **machine-wide shared store** holds the proxies (default: the `proxies` folder in Beutl's home directory). When the store exceeds its size cap, Beutl automatically removes the least-recently-used proxies. See [Performance settings](../../settings/performance.md#proxy-media) to configure the store.

## Tab layout

- **Store metrics (top)**: project / store / cap usage.
- **Video sources**: one row per distinct video source file used in the open project (all scenes) and per set of deinterlacing settings that elements use with it. A row for deinterlaced use shows its settings under the file name, such as `Auto · BWDIF 1×`. Each row has:
  - a **state pill**: Ready / Generating / Stale / Failed / Missing / Partial
  - a **quality preset** dropdown (initialized from the *Default preset* setting)
  - **Generate** / **Regenerate** / **Delete** buttons and a progress bar with a cancel button while generating
- **Toolbar**: **Generate selected** / **Generate All** / **Regenerate Selected** / **Delete Selected** / **Delete Project Proxies…** / **Refresh**.

**Generate All** processes only video sources at or above 1920x1080 (or at least 32 MB when the resolution is unknown). For lighter sources, use the per-source **Generate** button. If nothing qualifies, a "No video sources met the bulk-generation threshold" notice is shown.

:::warning
The proxy store is shared machine-wide. **Delete Project Proxies…** also removes proxy files used by other projects that reference the same source files. A confirmation dialog warns about this before deletion.
:::

## Proxies in the editor

- On the timeline, each element with proxy state shows a small **colored dot** in its top-right corner (ready / generating / stale / failed); hover it for details.
- The **Preview source** option controls whether the preview uses proxies. Choose **Prefer proxy** (default) or **Force original** in **Settings → Preview → Preview source** or the editor's [Preview Settings tab](./preview-settings.md). The change takes effect on the next frame without reloading the project.
- When a proxy is missing, stale, or partial, the preview silently falls back to the original media.
- **Export never uses proxies.** If an original file is missing at export time, export fails with an error rather than using the proxy as a substitute.

## Related documents

- [Performance settings](../../settings/performance.md#proxy-media)
- [Timeline](./timeline.md)
- [Output](./output.md)

## Source

- [`ProxiesTabExtension.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor.Components/ProxiesTab/ProxiesTabExtension.cs)
- [`ProxiesTabViewModel.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor.Components/ProxiesTab/ViewModels/ProxiesTabViewModel.cs)
- [`ProxiesTabView.axaml`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor.Components/ProxiesTab/Views/ProxiesTabView.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor.Components/ProxiesTab/Views/ProxiesTabView.axaml.cs)
- [`ProxyPresetDefinitions.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Media/Proxy/ProxyPresetDefinitions.cs) (encode parameters)
- [`ProxyStore.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Media/Proxy/ProxyStore.cs) / [`ProxyResolver.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Media/Proxy/ProxyResolver.cs) / [`ProxyEvictionService.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Media/Proxy/ProxyEvictionService.cs)
- [`FFmpegProxyGenerator.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensions.FFmpeg/Proxy/FFmpegProxyGenerator.cs)
- [`ProxyStoreConfig.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Configuration/ProxyStoreConfig.cs)
- [`ExportSourceValidator.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor/ExportSourceValidator.cs) (export always uses originals)
- [`ProxyClipViewModel.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/ProxiesTab/ViewModels/ProxyClipViewModel.cs) / [`ProxyPathUtilities.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Media/Proxy/ProxyPathUtilities.cs) / [`ProxyStoreIndex.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Media/Proxy/ProxyStoreIndex.cs) (deinterlacing settings and the proxy format)
