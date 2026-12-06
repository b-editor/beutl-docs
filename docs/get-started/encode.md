---
title: Exporting a Video
description: How to export a Beutl project to a video file
sidebar_position: 7
---

:::note
Work in progress
:::

This page explains how to export a project created in Beutl to a video file.

1. Select **View > Tools > Export** to open the Export tab.
2. Choose the destination file path.
3. Select an encoder and adjust detailed settings if needed.
4. Click the **Export** button to start exporting.

While exporting, you can continue editing. The Export tab displays progress, elapsed and remaining time, frame count, and output size, and the **Export** button changes to **Cancel** until the export finishes. See [Export](../reference/tool-tabs/output.md#progress).

A running export also appears in the title bar's **Status**, where you can stop it, and goes on when you close its tab or scene. Beutl asks before it exits while an export runs. See [Following exports in the title bar](../reference/tool-tabs/output.md#title-bar).

If a scene contains 3D content that cannot be rendered—for example, because Vulkan is unavailable or a 3D scene requires a larger buffer than the GPU supports—the export stops with an error explaining the cause rather than writing frames without the 3D content.

New encoder settings inherit the scene's frame rate, audio sample rate, and audio channels, so 5.1 and 7.1 scenes [export their surround channels](./multichannel-audio.md#export-it) by default. FFmpeg provides a searchable codec picker and codec-specific option editors, and Windows also supports Media Foundation encoding. See [Export](../reference/tool-tabs/output.md) for full options and presets.

## Source

- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`Scene3DRenderNode.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Graphics3D/Scene3DRenderNode.cs) (3D content that cannot be rendered)
- [`MFEncodingExtension.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.MediaFoundation/Encoding/MFEncodingExtension.cs)
- [`EncoderOptionsEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.FFmpeg/PropertyEditors/EncoderOptionsEditor.cs)
- [`CodecPickerViewModel.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.FFmpeg/PropertyEditors/CodecPickerViewModel.cs)
- [`AudioEncoderSettings.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Media/Encoding/AudioEncoderSettings.cs)
