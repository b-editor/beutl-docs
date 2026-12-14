---
title: 添加元素
description: >-
  如何在 Beutl 的场景中添加视频、图像、文本等元素
sidebar_position: 4
---

在 Beutl 中向项目或场景添加元素有三种方法。

![用于添加对象的库分类](../reference/tool-tabs/_images/library.png)

## 方法 1 {/* #method-1 */}

- 将所需类型的对象从库拖放到时间轴上的目标位置。

<video controls muted playsInline title="" src="_images/4.add-element/timeline-drag-and-drop.mp4" />

## 方法 2 {/* #method-2 */}

- 在时间轴上的目标位置单击鼠标右键。
- 选择 **添加元素**。

<video controls muted playsInline title="" src="_images/4.add-element/timeline-right-click.mp4" />

这样会创建一个空元素，之后需要将绘制对象（如视频、图像或文本）从库拖放到其中。

## 方法 3 {/* #method-3 */}

- 将视频、音频或图像文件直接拖放到时间轴上的目标位置。
- SVG 文件会作为矢量图像添加，在任何缩放比例下都保持清晰。
- 一次拖放多个文件时，文件会从放置点开始依次排列，仅含音频的文件会放在单独的图层上。
- 字幕文件（SRT、WebVTT 或 ASS/SSA）会按每条字幕导入为一个文本元素。请参阅[字幕文件](../reference/tool-tabs/timeline.md#subtitle-files)。
- 如果想通过对话框选择文件，请在打开场景的状态下选择 **文件 → 导入媒体…**。导入的文件与拖放一样，会放置在播放头所在的位置。

<video controls muted playsInline title="" src="_images/4.add-element/file-drag-and-drop.mp4" />
