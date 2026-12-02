---
title: "Negaposi"
description: "Selectively inverts individual color channels."
sidebar_position: 22
---

# Negaposi

Subtracts the colors of the layer from a reference color set by `Red`, `Green`, and `Blue`, and mixes the result with the original by `Strength`. With the reference at white (`255`, `255`, `255`), the colors invert like a photo negative; with the defaults (`0`, `0`, `0`), the layer turns black. Transparency is kept.

## Library location

Library → Filter Effect → Color Correction → Negaposi

## Properties

### Red

Red value of the reference color. The red channel is subtracted from it: `255` inverts the channel, and `0` makes it black.

- **Type:** `int`
- **Default:** `0`
- **Animatable:** Yes

### Green

Green value of the reference color.

- **Type:** `int`
- **Default:** `0`
- **Animatable:** Yes

### Blue

Blue value of the reference color.

- **Type:** `int`
- **Default:** `0`
- **Animatable:** Yes

### Strength

Mix between the original and the inverted result.

- **Type:** `float`
- **Default:** `100`
- **Animatable:** Yes
- **Range:** `[0, 100]`

## Source

[`src/Beutl.Engine/Graphics/FilterEffects/Negaposi.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Graphics/FilterEffects/Negaposi.cs)
