---
title: "Ducking"
description: "Lowers this sound while audio on the layers you choose is above a threshold."
sidebar_position: 12
---

# Ducking

Lowers the sound it is on while audio plays on other layers, for example to bring background music down under narration. Choose those layers in `Source layers`. While the loudest of them is above `Threshold`, the sound is lowered by `Reduction`, and `Attack` and `Release` set how quickly it goes down and comes back.

## Library location

Library → Audio Effect → Dynamics → Ducking

## Properties

### Source layers (SourceLayers)

The layers whose audio lowers this sound. The editor lists the other layers of the scene, each with a check box, by name, or as **Layer** and its number when it has no name. The effect's own layer is not listed. Check any number of layers. The effect keeps the layers themselves, so moving them to other rows keeps the selection. With no layer checked, the effect does nothing.

- **Type:** `IList<Reference<TimelineLayer>>`
- **Default:** None checked
- **Animatable:** No

### Threshold (dBFS) (Threshold)

Ducking starts when the loudest of the source layers rises above this level.

- **Type:** `float`
- **Default:** `-24`
- **Animatable:** Yes
- **Range:** `[-80, 0]`

### Reduction (dB) (Reduction)

How far this sound is lowered while ducking.

- **Type:** `float`
- **Default:** `12`
- **Animatable:** Yes
- **Range:** `[0, 60]`

### Attack (ms) (Attack)

The time to reach the full reduction after a source rises above the threshold.

- **Type:** `float`
- **Default:** `30`
- **Animatable:** Yes
- **Range:** `[0, 1000]`

### Release (ms) (Release)

The time to come back to the original level after the sources fall quiet.

- **Type:** `float`
- **Default:** `250`
- **Animatable:** Yes
- **Range:** `[0, 5000]`

## Notes

- At each moment, the loudest source layer decides; the levels of the source layers are not added together.
- A layer that cannot be heard, because its audio is muted or solo leaves it out, does not lower the sound.
- When two Ducking effects would lower each other through their source layers, that loop is ignored, and their other sources still work.
- Preview and export give the same result.

## Usage

Add Ducking to the background music and check the narration's layer in `Source layers`. Lower `Threshold` if quiet words do not lower the music, and raise `Release` if the music comes back up too quickly between phrases.

## Source

- [`DuckingEffect.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.ProjectSystem/ProjectSystem/DuckingEffect.cs) / [`DuckingNode.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Audio/Graph/Nodes/DuckingNode.cs) / [`Composer.Ducking.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Audio/Composing/Composer.Ducking.cs)
- [`DuckingSourceLayersEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/PropertyEditors/ViewModels/DuckingSourceLayersEditorViewModel.cs)
