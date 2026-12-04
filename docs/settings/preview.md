---
title: Preview
description: Settings for the preview source, HDR and tone mapping, and guides
---

## Preview Source {/* #preview-source */}

Controls whether the preview uses [proxy media](../reference/tool-tabs/proxies.md). Exports always use the original source files.

- Prefer proxy **(default)**
- Force original

## Tone Mapping

Controls how preview frames are mapped to your display. These settings affect the main preview, [detached preview windows](../reference/tool-tabs/preview-settings.md#show-the-preview-in-another-window), and the mobile preview's SDR stream, but do not affect exports.

### HDR Preview

Enables HDR rendering in the preview so highlights above SDR white can be shown on HDR-capable displays. All standard interactions work identically to SDR preview—including transform handles, the path editor, [guides](#guides), crop rectangles, zoom/pan, clicks, drags, wheel events, and context menus. On macOS, it renders at native device pixels.

Default: **Off**

### Tone mapping

Selects how values outside the display's range are mapped:

- Auto **(default)**
- None
- Reinhard
- ACES
- Hable
- Fit to display

**Auto** behaves as **Fit to display** when **HDR Preview** is shown on an HDR-capable display, and as **None** everywhere else (SDR preview, mobile preview's SDR stream, and HDR preview on an SDR display). On macOS, it dynamically tracks whichever monitor the preview window is on; on Windows, displays in SDR mode are treated as SDR.

**Fit to display** rolls off only highlights beyond the display's capability while preserving hue (whereas other modes clip channels or compress the full range). Out-of-gamut colors shift toward gray at matching luminance, while in-gamut colors remain untouched. Content is treated as peaking at 1000 nits with reference white at 203 nits.

| Preview | Highlights | Colors |
|---------|------------|--------|
| HDR Preview on macOS | Core Animation tone-maps frames to the display's current headroom and tracks brightness changes. | Mapped to the display's gamut (e.g., P3 colors on a P3 screen). |
| HDR Preview on Windows (HDR mode) | Rolled off to the display's peak luminance (or **Display peak luminance** if set). | Mapped to the display's primaries. |
| HDR Preview on Windows (non-HDR mode) | Rolled off to display white. | Mapped to sRGB in SDR mode, or display primaries with Auto Color Management. |
| HDR Preview on Linux | Passed through unchanged (display headroom is unknown). | Unchanged. |
| SDR preview, non-HDR surfaces, and mobile preview SDR stream | Rolled off to SDR white. | Mapped to sRGB. |

:::note
**Auto** enables **Fit to display** only on HDR displays because on displays without headroom the roll-off curve lowers SDR white to about 0.78, making SDR projects appear darker in preview than in exports. A **None** value saved by an older version (the former default) is migrated to **Auto**.
:::

On Windows HDR displays, HDR Preview always renders reference white at the display's SDR white level so it matches the editor UI.

### Exposure

Adjusts tone-mapping exposure from `-5` to `5`.

Default: **`0`**

### Display peak luminance (nits)

Overrides the peak luminance target used by **Fit to display** on Windows HDR displays—useful for monitors that report an inaccurate peak or none at all. `0` uses the value reported by Windows (range: `0`–`10000`). The description shows the display's reported peak or indicates that HDR mode is off.

Windows only. Default: **`0`**

## Guides

Configures safe areas and composition overlays on the preview. These mirror the settings in the [Preview Settings](../reference/tool-tabs/preview-settings.md#guides) tab, which documents each guide in detail:

- **Show guides**: Toggles all guides on or off. Default: **Off**.
- **Guides to show**: Title safe, Action safe, Rule of thirds, Center cross, Diagonals, Custom grid, and Aspect ratios.
- **Guide color**, **Guide opacity**, **Grid columns**, **Grid rows**, and **Aspect ratio frames**.

## Source

- [`PreviewSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/PreviewSettingsPage.axaml) / [`EditorConfig.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Configuration/EditorConfig.cs) / [`ExportRendererFactory.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor/Models/ExportRendererFactory.cs) (export uses the original media)
- [`VulkanSwapchainRenderer.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Graphics/Backend/Vulkan/VulkanSwapchainRenderer.cs)
- [`WindowsDisplayLuminance.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Graphics/Backend/Vulkan/WindowsDisplayLuminance.cs)
- [`HdrBitmapView.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Controls/HdrBitmapView.cs)
- [`HdrOverlay.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Controls/HdrOverlay.cs)
