---
title: Adding Elements
description: >-
  How to add videos, images, text, and other elements to a scene in Beutl
sidebar_position: 4
---

There are three ways to add elements to a project or scene in Beutl.

![Library categories used to add objects](../reference/tool-tabs/_images/library.png)

## Method 1

- Drag and drop the desired object type from the Library onto the target position on the timeline.

<video controls muted playsInline title="" src="_images/4.add-element/timeline-drag-and-drop.mp4" />

## Method 2

- Right-click the desired position on the timeline.
- Select **Add Element**.

<video controls muted playsInline title="" src="_images/4.add-element/timeline-right-click.mp4" />

This creates an empty element, so you will need to drag and drop a drawing object (such as a video, image, or text) from the Library into it afterward.

## Method 3

- Drag and drop a video, audio, or image file directly onto the desired position on the timeline.
- SVG files are added as vector-backed images that stay sharp at any scale.
- Dropping multiple files at once places them sequentially from the drop point, with audio-only files placed on their own layer.
- Subtitle files (SRT, WebVTT, or ASS/SSA) are imported as one text element per cue. See [Subtitle files](../reference/tool-tabs/timeline.md#subtitle-files).
- To select files through a dialog instead, choose **File → Import Media…** while a scene is open. The imported files are placed at the playhead just like a drag-and-drop.

<video controls muted playsInline title="" src="_images/4.add-element/file-drag-and-drop.mp4" />
