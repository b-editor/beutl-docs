---
title: "Text on Path"
description: "Lays out the characters of a split text along a path."
sidebar_position: 59
---

# Text on Path

Lays out the characters of a [Text](../drawables/shapes/text.md) along a path, one by one, using the spacing of the shaped text. It works on the characters as separate parts, so turn on `Split by characters` on the text. The text's alignment sets where the line sits on the path: at the start, in the middle, or at the end. Each further line follows the same path, shifted to the side as the line spacing gives.

## Library location

Library → Filter Effect → Time & Animation → Text on Path

## Properties

### Path

The path the characters follow. A new effect starts with a straight line 480 px long. Edit the path in the [Path Editor](../../tool-tabs/path-editor.md) tab or in the preview.

- **Type:** `Geometry?`
- **Default:** A straight line from `(0, 72)` to `(480, 72)`
- **Animatable:** No

### Path Offset (px) (PathOffset)

Moves the characters along the path by this distance. Animate it to run the text along the path. Characters that would go past either end of the path are hidden.

- **Type:** `float`
- **Default:** `0`
- **Animatable:** Yes

### Follow Rotation (FollowRotation)

When `true`, turns each character to the direction of the path where it sits. When `false`, the characters stay upright.

- **Type:** `bool`
- **Default:** `true`
- **Animatable:** Yes

## Usage

Add a Text, turn on `Split by characters`, add Text on Path, and edit the path into a curve. Keyframe `Path Offset` from a negative value to bring the text in along the path. Put [Delay Animation](./delay-animation.md) or [Range Animator](./range-animator.md) after it to animate the characters one after another; they keep counting the characters in their original order.

## Source

[`src/Beutl.Engine/Graphics/FilterEffects/TextOnPathEffect.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Graphics/FilterEffects/TextOnPathEffect.cs)
