---
title: "Compressor"
description: "Dynamic-range compressor that attenuates the signal above a threshold."
sidebar_position: 3
---

# Compressor

A dynamic-range compressor that reduces the level of the signal once it rises above `Threshold`. The amount of reduction is set by `Ratio`, `Attack` and `Release` shape how quickly compression follows the signal, `Knee` controls how gradually it engages around the threshold, and `Makeup Gain` brings the overall level back up afterwards.

## Library location

Library → Audio Effect → Dynamics → Compressor

## Properties

### Threshold (dB) (Threshold)

The level above which the signal is compressed.

- **Type:** `float`
- **Default:** `-20`
- **Animatable:** Yes
- **Range:** `[-60, 0]`

### Ratio (Ratio)

The amount of compression applied above the threshold. Higher values compress more strongly (e.g. `4` means 4:1).

- **Type:** `float`
- **Default:** `4`
- **Animatable:** Yes
- **Range:** `[1, 20]`

### Attack (ms) (Attack)

How quickly compression engages after the signal crosses the threshold.

- **Type:** `float`
- **Default:** `10`
- **Animatable:** Yes
- **Range:** `[0.1, 500]`

### Release (ms) (Release)

How quickly compression releases after the signal falls back below the threshold.

- **Type:** `float`
- **Default:** `100`
- **Animatable:** Yes
- **Range:** `[1, 5000]`

### Knee (dB) (Knee)

How gradually compression engages around the threshold. `0` is a hard knee; larger values make the transition smoother (soft knee).

- **Type:** `float`
- **Default:** `6`
- **Animatable:** Yes
- **Range:** `[0, 24]`

### Makeup Gain (dB) (MakeupGain)

Gain applied after compression to compensate for the reduced level.

- **Type:** `float`
- **Default:** `0`
- **Animatable:** Yes
- **Range:** `[-24, 24]`

## Transfer curve

The Properties tab shows the compressor's curve above its number rows: output level against input level, from −60 dB to 0 dB, with a faint 1:1 line for comparison. The curve follows the values at the playhead, including keyframes and the knee and makeup gain.

- Drag the handle on the curve to set `Threshold`.
- Drag the curve above the threshold to set `Ratio`; the point under the pointer follows it.

Each drag is one undo step, and with keyframes it changes the keyframe at the playhead, as the number rows do. While `Threshold` or `Ratio` has an expression, dragging it does nothing; its number row still edits the value under the expression.

## Notes

- Detection is peak-based: the loudest absolute sample across all channels drives a single gain factor that is applied to every channel, so the stereo image is preserved.
- A soft knee (`Knee > 0`) blends the transition around the threshold; setting `Knee` to `0` gives a hard knee that switches abruptly at the threshold.

## Usage

Set `Threshold` so that only the loudest parts of the signal exceed it, then dial in `Ratio` for the desired amount of gain reduction. Use a short `Attack` to catch transients or a longer one to let them through, and balance the result with `Makeup Gain`.

## Source

[`src/Beutl.Engine/Audio/Effects/CompressorEffect.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Audio/Effects/CompressorEffect.cs)

- [`CompressorCurveEditor.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/CompressorProperties/Views/CompressorCurveEditor.cs) / [`CompressorPropertiesViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/CompressorProperties/ViewModels/CompressorPropertiesViewModel.cs) (the transfer curve)
