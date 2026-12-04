---
title: "Decorator"
description: "Applies transforms, opacity, blending and effects to each child separately."
sidebar_position: 1
---

# Decorator

Applies transforms, opacity, blending, and effects to each child separately—using each child's own bounds and transform origin—without modifying the children themselves. You can also combine it with [Portal](../portal/portal-object.md): objects flowing from the portal render behind the objects in `Children`.

## Library location

Library → Decorator

## Properties

### Children

The drawables that the decorator wraps and applies its styling to.

- **Type:** `IList<Drawable>`
- **Default:** Empty list
- **Animatable:** No

## Common properties

This object inherits from `Drawable` and exposes the [common properties](../common-properties.md) declared on its base classes. `Alignment X` and `Alignment Y` are hidden from the editor for this object.

## Usage

Use to encapsulate styling so the same wrapper can be reused, or to apply a unique animation to a child without affecting siblings.

## Source

[`src/Beutl.Engine/Graphics/DrawableDecorator.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Graphics/DrawableDecorator.cs)
