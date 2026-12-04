---
title: Cache
description: How render caching can improve preview performance and where to configure it
sidebar_position: 4
---

## Cache

Reusing rendered output for unchanged drawing content avoids recalculating expensive effects on every frame.

For example, if a shape has a static outline and an animated shadow, Beutl can reuse the cached shape and outline while updating only the shadow. Caching delivers the greatest benefit when only part of a drawing changes between frames.

## Settings

Enable caching under **Settings → Performance → Node Cache**. Increasing the maximum pixel count allows larger drawing nodes to be cached at the cost of higher memory usage. See [Performance settings](../settings/performance.md#node-cache).

## Determining Cacheability

Beutl manages cache invalidation automatically: editing drawing content or effects, or animating their properties, redraws only the affected nodes. Content outside the configured pixel-count limits is skipped, so enabling caching does not speed up every scene.

## Source

- [`RenderNodeCache.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Engine/Graphics/Rendering/Cache/RenderNodeCache.cs)
- [`RenderNodeCacheLifecycle.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Engine/Graphics/Rendering/Cache/RenderNodeCacheLifecycle.cs)
