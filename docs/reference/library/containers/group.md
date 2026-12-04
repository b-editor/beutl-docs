---
title: "Group"
description: "Transforms its children around a shared origin. Opacity and blending apply to the whole group."
sidebar_position: 2
---

# Group

Groups child drawables so that they transform around a shared origin. Opacity and blending apply to the whole group, and effects on the group can use the bounds of all its children. You can also combine it with [Portal](../portal/portal-object.md): objects flowing from the portal render behind the objects in `Children`.

## Library location

Library → Group

## Properties

### Children

The drawables that belong to the group. Transforms, blends and effects applied to the group cascade to every child in this list.

- **Type:** `IList<Drawable>`
- **Default:** Empty list
- **Animatable:** No

## Common properties

This object inherits from `Drawable` and exposes the [common properties](../common-properties.md) declared on its base classes. `Alignment X` and `Alignment Y` are hidden from the editor for this object.

## Usage

Add children, then apply transforms or effects to the group itself to move/animate everything together.

## Source

[`src/Beutl.Engine/Graphics/DrawableGroup.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Graphics/DrawableGroup.cs)
