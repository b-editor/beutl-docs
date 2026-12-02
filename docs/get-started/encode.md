---
title: Encoding
description: Explains how to export a project created in Beutl to a video file
sidebar_position: 7
---

:::note
Work in progress
:::

This page explains how to export a project created in Beutl to a video file.

1. Click __View > Tools > Output__.
2. The export settings tab will open.
3. Select the file to save.
4. Specify the encoder and change the detailed settings if necessary.
5. Click the encode button.

The progress, elapsed and remaining time, frames, and size appear in the Output tab while you keep editing, and **Cancel** takes the place of the encode button until the export ends. See [Output](../reference/tool-tabs/output.md#progress).

If the scene has 3D content that cannot be rendered, because Vulkan is unavailable or a 3D scene needs a larger buffer than the GPU allows, the export stops with an error that gives the reason instead of writing frames without the 3D content.

New encoder settings start with the scene's frame rate, audio sample rate, and audio channels, so a 5.1 or 7.1 scene [exports its surround channels](./multichannel-audio.md#export-it) by default. FFmpeg offers a searchable codec picker and codec-specific option editors, and Windows also provides Media Foundation encoding. See [Output](../reference/tool-tabs/output.md) for these options and presets.

## Source

- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`Scene3DRenderNode.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Graphics3D/Scene3DRenderNode.cs) (3D content that cannot be rendered)
- [`MFEncodingExtension.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.MediaFoundation/Encoding/MFEncodingExtension.cs)
- [`EncoderOptionsEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.FFmpeg/PropertyEditors/EncoderOptionsEditor.cs)
- [`CodecPickerViewModel.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.FFmpeg/PropertyEditors/CodecPickerViewModel.cs)
- [`AudioEncoderSettings.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Media/Encoding/AudioEncoderSettings.cs)
