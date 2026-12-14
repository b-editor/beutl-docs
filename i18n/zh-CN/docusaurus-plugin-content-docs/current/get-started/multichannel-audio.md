---
title: 多声道音频
description: 以单声道、立体声、5.1 或 7.1 混音，用声像调节放置声音，分配源声道，并导出环绕声音频。
sidebar_position: 11
---

每个场景使用单一的扬声器布局进行混音，同一项目中的不同场景可以使用不同的布局。默认是立体声；使用默认声像调节设置的立体声场景，听起来与添加多声道音频支持之前完全相同。

## 选择扬声器布局 {/* #choose-the-speaker-layout */}

| 布局 | 声道数 | 声道顺序 |
|--------|----------|---------------|
| 单声道 | 1 | C |
| 立体声 | 2 | L, R |
| 5.1 声道环绕声 | 6 | L, R, C, LFE, Ls, Rs |
| 7.1 声道环绕声 | 8 | L, R, C, LFE, Lrs, Rrs, Ls, Rs |

在[创建项目](./create-project.md)（针对初始场景）或创建新场景时，在 **音频声道** 下选择布局。如需日后更改，请打开[场景设置](../reference/tool-tabs/scene-settings.md)，选择新的 **音频声道** 选项，然后单击 **应用**。该更改仅应用于该场景，会暂停播放，并与其他场景设置更改一起记录为一个撤销步骤。

## 用声像调节放置声音 {/* #place-a-sound-with-the-panner */}

每个声音在[元素属性](../reference/tool-tabs/element-property.md)选项卡中其音频效果下方都有一个 **声像调节** 部分。展开它即可查看与场景布局对应的扬声器示意图，以及一个可拖动的圆点。

- 拖动圆点可同时调整 **声像** 和 **前后**，并记录为一个撤销步骤。双击示意图可将两者都重置为 `0`。
- 使用示意图下方的数值字段可输入精确值、设置关键帧和表达式。为 **声像** 或 **前后** 设置表达式后，将无法拖动圆点。设置了关键帧时，拖动会更新当前时间或其之后的关键帧。

| 属性 | 范围 | 默认值 | 作用 |
|----------|-------|---------|--------------|
| **声像** | `-100` 至 `100` | `0` | 控制左右平衡。为 `0` 时，两侧以满电平播放；为 `100` 时，左侧静音。 |
| **前后** | `0` 至 `100` | `0` | 以等功率方式将声音从前置扬声器移向环绕扬声器。在 7.1 中，`50` 对应侧置扬声器，`100` 对应后置扬声器。 |
| **中置** | `0` 至 `100` | `0` | 将部分前方声像送入中置扬声器（随 **声像** 偏离中心而减小）。 |
| **LFE** | `0` 至 `100` | `0` | 将声音经 120 Hz 低通后的信号送入 LFE 声道。 |

可用的声像调节控件取决于场景的布局以及声音的声道数。即使同一元素包含多个声音，每个声音也都有各自的声像调节：

| 场景 | 声音 | 可用项 |
|---------|------|-----------|
| 单声道 | 任意 | 无（声像调节不起作用，因此其控件被禁用）。 |
| 立体声 | 任意 | **声像** |
| 5.1 或 7.1 | 1 或 2 个声道 | 全部四个属性 |
| 5.1 或 7.1 | 3 个及以上声道、声音组或场景引用 | 仅 **声像**（现有声道保持其原有的扬声器位置）。 |

[音频效果](../reference/library/audio-effects/index.md)在声像调节之后应用，因此在环绕声场景中，它们会处理场景的所有声道。主输出会将采样限制在满量程以内，因此即使增益很高或延迟反馈为 100%，也不会超过 0 dBFS。

## 分配源声道 {/* #assign-source-channels */}

内置解码器会读取源文件的所有声道，并保留它们，直到声像调节将其映射到场景的布局。[声音](../reference/library/sounds/sound.md)对象还包含一个可折叠的 **声道分配** 部分，让您可以路由特定的源声道，例如从四声道摄像机录音中提取声道 3 和 4 作为立体声。

1. 选择 **格式**：**自动**（默认，保留源的声道）、**单声道**、**立体声**、**5.1ch** 或 **7.1ch**。
2. Beutl 会为该格式填充默认映射（单声道使用声道 1；立体声使用声道 1 和 2，对于单声道源则两侧都使用声道 1；5.1 和 7.1 将每个扬声器映射到与之对应的声道）。
3. 将任意一行更改为选择其他源声道，或选择 **无** 表示静音。源声道在可用时会附带扬声器标签（如 `3 (Ls)`），否则显示为纯数字。每次更改都记录为一个撤销步骤。

缺失或无法读取的源只提供 **自动**。由于每个分配都会保存源的声道布局，因此将文件替换为声道配置不同的文件后，会回退到 **自动**，直到重新分配，以免已保存的“声道 3”悄悄读取到错误的音轨。

## 播放 {/* #play-it-back */}

单声道和立体声场景始终以立体声输出。在 Windows 和 Linux 上，它们会通过环绕声输出的前置左右扬声器播放。

5.1 和 7.1 场景的播放取决于操作系统：

- **Windows**（XAudio2）和 **Linux**（内置的 OpenAL Soft）：当音频设备支持场景的所有扬声器时直接输出；否则 Beutl 会下混到设备的布局。在立体声设备上，播放使用与立体声导出相同的 ITU-R BS.775 下混（中置和环绕声道为 0.7071，丢弃 LFE）。
- **macOS**：使用 `AVSampleBufferAudioRenderer` 将完整的环绕声布局传递给 macOS，从而在 AirPods 上启用空间音频。如果渲染器在两秒内未能启动，播放会回退到 OpenAL Soft。

在环绕声场景中，[音频可视化](../reference/tool-tabs/audio-visualizer.md#meter)选项卡的电平表视图会为每个声道显示一个条形，并显示 BS.1770 多声道响度。时间轴波形、[音频可视化可绘制对象](../reference/library/drawables/audio-visualizers/index.md)和[移动端预览](../reference/tool-tabs/mobile-preview.md)使用立体声下混。

## 导出 {/* #export-it */}

使用[导出](../reference/tool-tabs/output.md#audio-channels)选项卡中的 **声道** 来选择导出的布局（单声道、立体声、5.1 声道环绕声或 7.1 声道环绕声）。新的导出默认使用场景的布局；选择其他布局时会应用与播放相同的下混（例如，可以将 5.1 场景导出为立体声）。

某些编码器和容器对支持的声道数有限制：

| 编码器 | 限制 |
|---------|-------|
| FFmpeg | 7.1 AAC 无法写入 `.aac`（ADTS）或 MPEG-TS。请使用 MP4、MOV 或 MKV，或改用 PCM 等其他编解码器。 |
| AVFoundation | AAC 支持 1、2 或 6 个声道。由于与 Beutl 的扬声器顺序不同，Apple Lossless 不支持 4 或 8 个声道（7.1）。对于不受支持的声道数，请使用线性 PCM 或 FFmpeg 编码器。 |
| Media Foundation | AAC 支持 1、2 或 6 个声道（6 个声道需要 Windows 10 或更高版本）。PCM 和浮点支持任意声道数。 |

如果导出超出这些限制，Beutl 会停止并显示错误消息，而不会生成声道顺序错误的文件。

## 相关文档 {/* #related-documents */}

- [创建项目](./create-project.md)
- [场景设置](../reference/tool-tabs/scene-settings.md)
- [导出](../reference/tool-tabs/output.md)
- [音频可视化](../reference/tool-tabs/audio-visualizer.md)
- [通用属性](../reference/library/common-properties.md#sound)

## 源代码 {/* #source */}

- [`SpeakerLayout.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Core/SpeakerLayout.cs)
- [`AudioChannelLayout.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioChannelLayout.cs)
- [`AudioChannelMap.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioChannelMap.cs)
- [`PannerNode.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/Graph/Nodes/PannerNode.cs)
- [`AudioPlaybackOutput.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioPlaybackOutput.cs)
- [`SoundPannerViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/SoundPannerProperties/ViewModels/SoundPannerViewModel.cs)
- [`ChannelMapEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/ChannelMapProperties/ViewModels/ChannelMapEditorViewModel.cs)
- [`SceneSettingsService.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor/Services/SceneSettingsService.cs) / [`SceneRateExtensions.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.ProjectSystem/SceneRateExtensions.cs) / [`CreateNewSceneViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/CreateNewSceneViewModel.cs)
- [`AVFEncodingController.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Extensions.AVFoundation/Encoding/AVFEncodingController.cs)
- [`MFEncodingController.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.MediaFoundation/Encoding/MFEncodingController.cs)
- [`FFmpegEncodingController.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.FFmpegWorker/Encoding/FFmpegEncodingController.cs)
