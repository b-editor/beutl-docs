---
title: "Cylinder"
description: "A 3D cylinder primitive that stands upright and can be left open as a tube."
sidebar_position: 10
---

# Cylinder

:::caution Experimental

This 3D feature is under development and the API may change without notice.

:::

A 3D cylinder primitive standing upright along the Y axis, defined by `Radius` and `Height`. `Segments` sets how smooth its round side is. Turn off `Close Ends` to leave it open as a tube; the open ends show its inside.

## Library location

Library → 3D (Experimental) → Cylinder

## Properties

### Radius

Radius of the cylinder.

- **Type:** `float`
- **Default:** `100`
- **Animatable:** Yes
- **Range:** `[0.001, ∞)`

### Height

Height of the cylinder along the Y axis.

- **Type:** `float`
- **Default:** `200`
- **Animatable:** Yes
- **Range:** `[0.001, ∞)`

### Segments

Number of subdivisions around the cylinder.

- **Type:** `int`
- **Default:** `32`
- **Animatable:** Yes
- **Range:** `[3, 128]`

### Close Ends (Capped)

When `true`, the top and bottom are closed. When `false`, the cylinder is an open tube.

- **Type:** `bool`
- **Default:** `true`
- **Animatable:** Yes

## Common properties

This object inherits from `Object3D` and exposes the [common properties](../common-properties.md) declared on its base classes.

## Source

[`src/Beutl.Engine/Graphics3D/Primitives/Cylinder3D.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Graphics3D/Primitives/Cylinder3D.cs)
