---
title: 编辑元素
description: '如何为元素添加效果和变换、调整时间、分割以及恢复损坏的元素'
sidebar_position: 5
---

本页介绍如何在时间轴上编辑元素，包括添加效果和变换、调整时间、分割、重命名，以及恢复缺失或损坏的数据。

## 预备知识 {/* #prerequisite-knowledge */}

本页使用了 **绘制对象** 这一术语。详情请参阅[渲染流程](../advanced/rendering-process.md)。

![选中矩形的场景编辑器](./_images/editor-overview.png)

## 添加效果 {/* #adding-effects */}

首先在时间轴上选择目标元素，右侧的属性编辑器会显示其属性。

要直接为绘制对象添加效果，请单击 **滤镜效果** 中的 `+` 按钮，然后选择想要添加的效果。

<video controls muted playsInline title="" src="_images/5.edit-element/add-effect-in-property-editor.mp4" />

也可以将效果从库拖放到 **滤镜效果** 上。

<video controls muted playsInline title="" src="_images/5.edit-element/add-effect-via-library.mp4" />

## 变换 {/* #transform */}

变换可以让您移动、旋转、缩放或扭曲对象。

要直接为绘制对象添加变换，请单击 **变换** 中的 `+` 按钮，然后选择变换类型。

每个新对象都已包含 **平移**、**旋转** 和 **缩放** 变换，因此可以立即调整其位置、旋转和缩放。单击 `+` 始终是追加一个新的变换，而不会替换现有的变换。请参阅[变换和效果](../reference/tool-tabs/element-property.md#transforms-and-effects)。

### 在预览中编辑变换 {/* #editing-transforms-on-the-preview */}

当预览的 **移动** 工具处于启用状态且播放已停止时，Beutl 会在所选对象周围显示变换手柄，让您直接在屏幕上进行调整：

- 拖动 **中心** 可移动对象（添加或更新 `Translate` 变换）。
- 拖动 **角或边** 的手柄可调整大小（添加或更新 `Scale` 变换）。
- 拖动角外侧的 **旋转** 手柄可旋转对象（添加或更新 `Rotation` 变换）。

如果对象还没有对应的变换，拖动手柄时会自动添加。放置在滤镜效果内部的变换无法在预览中编辑。手柄同样会显示在 [HDR 预览](../settings/preview.md#hdr-preview)上。在 macOS 的触控板上，按住 `Shift` 进行吸附旋转时会有[触感反馈](../reference/tool-tabs/timeline.md#trackpad-haptic-feedback)。

<video controls muted playsInline title="" src="_images/5.edit-element/add-transform.mp4" />

## 选择引用目标 {/* #reference-targets */}

引用现有场景、可绘制对象、效果、变换或画笔的属性会显示目标选择器。单击目标字段，从列表中选择兼容的对象；再次单击该字段则会关闭列表而不做任何更改。场景引用会列出项目中的所有场景，包括您正在编辑的场景；显示自身的场景会绘制[自身的一个副本](../reference/library/references/scene-reference-video.md#referenced-scene-referencedscene)。对象引用会列出当前场景中兼容的目标，会造成循环引用的目标将被自动排除。

该字段显示所引用目标的名称。要清除引用，请打开三点菜单并选择 **清除引用**。选择目标是链接到现有对象，而不是复制它。

## 属性单位和时间字段 {/* #property-units-and-time-fields */}

当属性定义了单位时，其标签会显示 **(%)** 表示百分比、**(°)** 表示角度、**(×)** 表示倍率。这些单位也会出现在节点端口编辑器中（例如，2D 缩放使用百分比，而 3D 缩放使用倍率）。

时间属性仍然显示并接受 `00:00:01.500` 这样的格式化时间字符串。尽管 preview.9 在内部以整数 flick 计数存储媒体时间，但您无需在这些字段中输入 flick 计数。

## 编辑元素时间 {/* #editing-element-time */}

在时间轴上拖动元素或其边缘，即可更改其开始时间和时长。

拖动时，如果附近没有更近的吸附目标，元素会自动吸附到其他元素的边缘、播放头、标记、场景的起点和终点以及 BPM 网格线。可以使用图层标题上方的 **吸附** 按钮，或时间轴空白区域右键菜单中的 **吸附** 来切换吸附功能。拖动时按住 `Alt` 可暂时禁用吸附；拖动元素主体时按住 `Alt` 还会复制该元素。请参阅[放置、移动和调整大小](../reference/tool-tabs/timeline.md#placing-moving-and-resizing)。

<video controls muted playsInline title="" src="_images/5.edit-element/move-element.mp4" />

## 分割元素 {/* #splitting-elements */}

要分割元素，请在时间轴上右键单击该元素并从上下文菜单中选择“分割”，或按 `Ctrl + K`（macOS 上为 `Cmd + K`），在当前帧处分割所选元素。

![分割元素](_images/5.edit-element/split-element.webp)

要在静音区间自动分割音频元素，请右键单击该元素并选择 **按静音自动分割…**。请参阅[按静音自动分割](../reference/tool-tabs/silence-split.md)。

## 重命名元素 {/* #renaming-elements */}

您可以通过右键菜单更改元素的名称和颜色。

要快速重命名元素，请按 `F2`（macOS 上为 `Enter`）或双击其主体。请注意，双击转场或相邻元素之间的共享边界时，执行的是[转场操作](../reference/tool-tabs/transition.md)。

## 重新链接缺失的媒体 {/* #relinking-missing-media */}

如果源文件已被移动或找不到，请在缺失媒体通知中单击 **打开修复工具**。在[重新链接缺失媒体](../reference/tool-tabs/missing-media.md)选项卡中，您可以选择替换文件、查看针对其他缺失文件的建议匹配，并应用修复。

## 恢复损坏的元素 {/* #recovering-damaged-elements */}

如果元素的数据已损坏，或需要的扩展缺失，则无法读取的部分会显示为占位元素或占位对象。当 Beutl 能够安全地保留无法识别的数据时，该元素仍可编辑，并会在保存时保留这些数据，包括占位符上受支持的通用属性。

如果保存可能导致已加载的数据丢失，Beutl 会将该元素设为只读以保护原始文件，只允许删除或替换无法读取的内容。请恢复缺失的扩展或损坏的文件后重新打开项目，或修复受影响的内容；场景的其余部分仍可编辑。

## 源代码 {/* #source */}

- [`SceneRecovery.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/SceneRecovery.cs)
- [`ReferencePropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/PropertyEditors/ViewModels/ReferencePropertyEditorViewModel.cs)
- [`ReferencePropertyEditor.axaml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/PropertyEditors/Views/ReferencePropertyEditor.axaml)
- [`PropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel.cs)
- [`MediaTimeEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Controls/PropertyEditors/MediaTimeEditor.cs)
- [`TimelineTabExtension.Commands.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/TimelineTab/TimelineTabExtension.Commands.cs)
- [`SceneRecovery.ElementRestore.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/SceneRecovery.ElementRestore.cs)
- [`Element.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/Element.cs)
- [`MediaTimeJsonConverter.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Core/JsonConverters/MediaTimeJsonConverter.cs)
- [`SnapHelper.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/Helpers/SnapHelper.cs)（吸附目标）
