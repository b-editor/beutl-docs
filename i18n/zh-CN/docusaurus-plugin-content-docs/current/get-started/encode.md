---
title: 导出视频
description: 如何将 Beutl 项目导出为视频文件
sidebar_position: 7
---

:::note
编写中
:::

本页介绍如何将在 Beutl 中创建的项目导出为视频文件。

1. 选择 **视图 > 工具 > 导出**，打开“导出”选项卡。
2. 选择输出文件路径。
3. 选择编码器，并按需调整详细设置。
4. 单击 **导出** 按钮开始导出。

导出期间可以继续编辑。“导出”选项卡会显示进度、已用时间和剩余时间、帧数以及输出大小，并且在导出结束前，**导出** 按钮会变为 **取消**。请参阅[导出](../reference/tool-tabs/output.md#progress)。

正在进行的导出也会显示在标题栏的 **状态** 中，您可以在那里停止导出；关闭其选项卡或场景后，导出仍会继续。导出进行期间退出时，Beutl 会先进行确认。请参阅[在标题栏中查看导出进度](../reference/tool-tabs/output.md#title-bar)。

如果场景包含无法渲染的 3D 内容（例如 Vulkan 不可用，或 3D 场景所需的缓冲区超出 GPU 支持的范围），导出会停止并显示说明原因的错误，而不会写出缺少 3D 内容的帧。

新建的编码器设置会继承场景的帧率、音频采样率和音频声道，因此 5.1 和 7.1 场景默认会[导出其环绕声声道](./multichannel-audio.md#export-it)。FFmpeg 提供可搜索的编解码器选择器和各编解码器专属的选项编辑器，Windows 还支持 Media Foundation 编码。完整的选项和预设请参阅[导出](../reference/tool-tabs/output.md)。

## 源代码 {/* #source */}

- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`Scene3DRenderNode.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Graphics3D/Scene3DRenderNode.cs)（无法渲染的 3D 内容）
- [`MFEncodingExtension.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.MediaFoundation/Encoding/MFEncodingExtension.cs)
- [`EncoderOptionsEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.FFmpeg/PropertyEditors/EncoderOptionsEditor.cs)
- [`CodecPickerViewModel.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.FFmpeg/PropertyEditors/CodecPickerViewModel.cs)
- [`AudioEncoderSettings.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Media/Encoding/AudioEncoderSettings.cs)
