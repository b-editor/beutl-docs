---
title: "Cone"
description: "A 3D cone primitive that stands upright with its apex up."
sidebar_position: 11
---

# Cone

:::caution Experimental

This 3D feature is under development and the API may change without notice.

:::

A 3D cone primitive standing upright along the Y axis with its apex up, defined by the `Radius` of its base and its `Height`. `Segments` sets how smooth its round side is. Turn off `Close Ends` to leave the base open; the open base shows its inside.

## Library location

Library → 3D (Experimental) → Cone

## Properties

### Radius

Radius of the base.

- **Type:** `float`
- **Default:** `100`
- **Animatable:** Yes
- **Range:** `[0.001, ∞)`

### Height

Height of the cone along the Y axis.

- **Type:** `float`
- **Default:** `200`
- **Animatable:** Yes
- **Range:** `[0.001, ∞)`

### Segments

Number of subdivisions around the cone.

- **Type:** `int`
- **Default:** `32`
- **Animatable:** Yes
- **Range:** `[3, 128]`

### Close Ends (Capped)

When `true`, the base is closed. When `false`, the base is open.

- **Type:** `bool`
- **Default:** `true`
- **Animatable:** Yes

## Common properties

This object inherits from `Object3D` and exposes the [common properties](../common-properties.md) declared on its base classes.

## Source

[`src/Beutl.Engine/Graphics3D/Primitives/Cone3D.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Graphics3D/Primitives/Cone3D.cs)
