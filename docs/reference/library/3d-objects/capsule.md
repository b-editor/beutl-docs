---
title: "Capsule"
description: "A 3D capsule primitive, a cylinder with rounded ends, standing upright."
sidebar_position: 13
---

# Capsule

:::caution Experimental

This 3D feature is under development and the API may change without notice.

:::

A 3D capsule primitive, a cylinder with rounded ends, standing upright along the Y axis. `Height` is the total height, rounded ends included; below twice the `Radius`, the capsule is a sphere of that radius. `Segments` sets how smooth it is around, and `Rings` how smooth each rounded end is.

## Library location

Library → 3D (Experimental) → Capsule

## Properties

### Radius

Radius of the capsule and of its rounded ends.

- **Type:** `float`
- **Default:** `50`
- **Animatable:** Yes
- **Range:** `[0.001, ∞)`

### Height

Total height along the Y axis, rounded ends included.

- **Type:** `float`
- **Default:** `200`
- **Animatable:** Yes
- **Range:** `[0.001, ∞)`

### Segments

Number of subdivisions around the capsule.

- **Type:** `int`
- **Default:** `32`
- **Animatable:** Yes
- **Range:** `[3, 128]`

### Rings

Number of rings in each rounded end.

- **Type:** `int`
- **Default:** `8`
- **Animatable:** Yes
- **Range:** `[1, 64]`

## Common properties

This object inherits from `Object3D` and exposes the [common properties](../common-properties.md) declared on its base classes.

## Source

[`src/Beutl.Engine/Graphics3D/Primitives/Capsule3D.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Graphics3D/Primitives/Capsule3D.cs)
