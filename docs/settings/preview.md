---
title: Preview
description: Settings for the preview source, HDR and tone mapping, and guides
---

## Preview Source {/* #preview-source */}

Controls whether the preview uses [proxy media](../reference/tool-tabs/proxies.md). Export always uses the original files.

- Prefer proxy __(default value)__
- Force original

## Tone Mapping

These settings control how the preview fits frames to the display. They affect the preview, the [preview window](../reference/tool-tabs/preview-settings.md#show-the-preview-in-another-window), and the mobile preview's SDR stream, but not exports.

### HDR Preview

Uses HDR rendering for the preview, so values above SDR white can show on a display with headroom. The HDR preview works like the SDR one: transform handles, the path editor, [guides](#guides), and the crop rectangle appear over the frame, the frame zooms and pans, and the preview takes clicks, drags, the wheel, and its context menu. On macOS it draws at the display's device pixels.

The default setting is __"Off"__.

### Tone mapping

Selects how the preview fits values the display cannot show.

- Auto __(default value)__
- None
- Reinhard
- ACES
- Hable
- Fit to display

__Auto__ works as __Fit to display__ while the HDR preview is on a display that shows HDR, and as __None__ everywhere else: the SDR preview, the mobile preview's SDR stream, and the HDR preview on an SDR display. On macOS it follows the screen the preview is on, also when the window moves to another screen. On Windows a display in SDR mode counts as SDR.

__Fit to display__ rolls off only what the display cannot show and keeps hue, where the other modes clip each channel or compress the whole range. Colors outside the display's gamut move toward the gray of their own luminance, and colors the display can show stay as they are. It treats content as peaking at 1000 nits with reference white at 203 nits.

| Preview | Highlights | Colors |
|---------|------------|--------|
| HDR Preview on macOS | Core Animation tone maps the frame into the screen's current headroom and follows brightness changes. | Fit into the screen's own gamut, so P3 colors show on a P3 screen. |
| HDR Preview on Windows, display in HDR mode | Rolled off into the display's peak, or __Display peak luminance__ when set. | Fit into the display's primaries. |
| HDR Preview on Windows, display not in HDR mode | Rolled off into the display's white. | Fit into sRGB in SDR mode, or the display's primaries with Auto Color Management. |
| HDR Preview on Linux | Passed through, because the display's headroom is not known. | Left as they are. |
| Without HDR Preview, on a surface without HDR support, and the mobile preview's SDR stream | Rolled off into SDR white. | Fit into sRGB. |

:::note
__Auto__ uses __Fit to display__ only where the display shows HDR because on a display with no headroom the curve also lowers SDR white to about 0.78, so an SDR project would look darker in the preview than it exports. A __None__ saved by an earlier version, which was the old default, reads as __Auto__.
:::

On a Windows HDR display, the HDR preview shows reference white at the display's SDR white level in every mode, so it matches the white of the editor's UI.

### Exposure

Adjusts the exposure level for tone mapping, from `-5` to `5`.

The default value is __"0"__.

### Display peak luminance (nits)

The peak that __Fit to display__ rolls highlights off into on a Windows HDR display, for a monitor that reports a wrong peak or none. `0` uses the peak Windows reports. Values range from `0` to `10000`. The description shows what the display reports, or that it is not in HDR mode.

This setting appears on Windows only. The default value is __"0"__.

## Guides

The safe areas and composition guides over the preview. These are the same settings as in the [Preview Settings](../reference/tool-tabs/preview-settings.md#guides) tab, which describes each guide.

- __Show guides__: turns all guides on or off. The default setting is __"Off"__.
- __Guides to show__: Title safe, Action safe, Rule of thirds, Center cross, Diagonals, Custom grid, and Aspect ratios.
- __Guide color__, __Guide opacity__, __Grid columns__, __Grid rows__, and __Aspect ratio frames__.

## Source

- [`PreviewSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/PreviewSettingsPage.axaml) / [`EditorConfig.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Configuration/EditorConfig.cs) / [`ExportRendererFactory.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor/Models/ExportRendererFactory.cs) (export uses the original media)
- [`VulkanSwapchainRenderer.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Graphics/Backend/Vulkan/VulkanSwapchainRenderer.cs)
- [`WindowsDisplayLuminance.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Graphics/Backend/Vulkan/WindowsDisplayLuminance.cs)
- [`HdrBitmapView.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Controls/HdrBitmapView.cs)
- [`HdrOverlay.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Controls/HdrOverlay.cs)
