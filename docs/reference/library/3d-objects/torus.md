---
title: "Torus"
description: "A 3D torus primitive that faces the camera as a ring."
sidebar_position: 12
---

# Torus

:::caution Experimental

This 3D feature is under development and the API may change without notice.

:::

A 3D torus (ring) primitive. Without rotation, it faces the camera as a ring. `Radius` is the distance from the center to the middle of the tube, and `Tube Radius` is the thickness of the tube. `Segments` and `Tube Segments` set how smooth it is around the ring and around the tube.

## Library location

Library → 3D (Experimental) → Torus

## Properties

### Radius

Radius of the ring, from the center to the middle of the tube.

- **Type:** `float`
- **Default:** `80`
- **Animatable:** Yes
- **Range:** `[0.001, ∞)`

### Tube Radius (TubeRadius)

Radius of the tube.

- **Type:** `float`
- **Default:** `20`
- **Animatable:** Yes
- **Range:** `[0.001, ∞)`

### Segments

Number of subdivisions around the ring.

- **Type:** `int`
- **Default:** `48`
- **Animatable:** Yes
- **Range:** `[3, 128]`

### Tube Segments (TubeSegments)

Number of subdivisions around the tube.

- **Type:** `int`
- **Default:** `24`
- **Animatable:** Yes
- **Range:** `[3, 128]`

## Common properties

This object inherits from `Object3D` and exposes the [common properties](../common-properties.md) declared on its base classes.

## Source

[`src/Beutl.Engine/Graphics3D/Primitives/Torus3D.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Graphics3D/Primitives/Torus3D.cs)
