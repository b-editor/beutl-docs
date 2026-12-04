---
title: Multichannel Audio
description: Mix in mono, stereo, 5.1, or 7.1, position sounds with the panner, assign source channels, and export surround audio.
sidebar_position: 11
---

Each scene mixes in a single speaker layout, and different scenes within the same project can use different layouts. Stereo is the default; a stereo scene using default panner settings sounds identical to how it did before multichannel audio support was added.

## Choose the speaker layout

| Layout | Channels | Channel order |
|--------|----------|---------------|
| Mono | 1 | C |
| Stereo | 2 | L, R |
| 5.1 surround | 6 | L, R, C, LFE, Ls, Rs |
| 7.1 surround | 8 | L, R, C, LFE, Lrs, Rrs, Ls, Rs |

Select the layout under **Audio channels** when [creating a project](./create-project.md) (for the initial scene) or creating a new scene. To change it later, open [Scene settings](../reference/tool-tabs/scene-settings.md), pick a new **Audio channels** option, and click **Apply**. The change applies only to that scene, pauses playback, and is recorded as a single undo step alongside any other scene settings changes.

## Place a sound with the panner

Each sound has a **Panner** section below its audio effects in the [Element Property](../reference/tool-tabs/element-property.md) tab. Expand it to view a speaker diagram for the scene's layout along with a draggable puck.

- Drag the puck to adjust **Pan** and **Front / back** together in one undo step. Double-click the diagram to reset both to `0`.
- Use the numeric fields below the diagram for exact values, keyframes, and expressions. Setting an expression on **Pan** or **Front / back** disables puck dragging. When keyframed, dragging updates the keyframe at or after the current time.

| Property | Range | Default | What it does |
|----------|-------|---------|--------------|
| **Pan** | `-100` to `100` | `0` | Controls left/right balance. At `0`, both sides play at full level; at `100`, the left side is silent. |
| **Front / back** | `0` to `100` | `0` | Moves sound from the front speakers to the surrounds at equal power. In 7.1, `50` targets the side speakers and `100` targets the rear speakers. |
| **Center** | `0` to `100` | `0` | Routes part of the front image to the center speaker (reduced as **Pan** moves off-center). |
| **LFE** | `0` to `100` | `0` | Sends a 120 Hz low-pass signal of the sound to the LFE channel. |

Available panner controls depend on both the scene's layout and the sound's channel count. Even when multiple sounds belong to the same element, each sound has its own panner:

| Scene | Sound | Available |
|---------|------|-----------|
| Mono | Any | None (the panner has no effect, so its controls are disabled). |
| Stereo | Any | **Pan** |
| 5.1 or 7.1 | 1 or 2 channels | All four properties |
| 5.1 or 7.1 | 3+ channels, sound group, or scene reference | **Pan** only (existing channels keep their original speaker positions). |

[Audio effects](../reference/library/audio-effects/index.md) are applied after the panner, so in surround scenes they process all scene channels. The master output clamps samples within full scale so high gain or 100% delay feedback never exceeds 0 dBFS.

## Assign source channels

Built-in decoders read all channels from a source file and preserve them until the panner maps them to the scene's layout. [Sound](../reference/library/sounds/sound.md) objects also include a collapsible **Channel assignment** section that lets you route specific source channels—for example, extracting channels 3 and 4 from a four-channel camera recording as stereo.

1. Select a **Format**: **Auto** (default, keeps the source's channels), **Mono**, **Stereo**, **5.1ch**, or **7.1ch**.
2. Beutl populates a default mapping for that format (Mono uses channel 1; Stereo uses channels 1 and 2, or channel 1 on both sides for mono sources; 5.1 and 7.1 map each speaker to its matching channel).
3. Change any row to select a different source channel or **None** for silence. Source channels display with speaker labels when available (such as `3 (Ls)`), or as plain numbers otherwise. Each change is recorded as one undo step.

Missing or unreadable sources offer **Auto** only. Because each assignment stores the source's channel layout, replacing the file with one that has a different channel configuration falls back to **Auto** until reassigned—preventing a saved "channel 3" from silently reading the wrong track.

## Play it back

Mono and stereo scenes always output as stereo. On Windows and Linux, they play through the front left and right speakers of a surround output.

Playback for 5.1 and 7.1 scenes depends on the operating system:

- **Windows** (XAudio2) and **Linux** (bundled OpenAL Soft): Outputs directly when the audio device supports all scene speakers; otherwise Beutl downmixes to the device's layout. On stereo devices, playback uses the same ITU-R BS.775 downmix as stereo exports (center and surrounds at 0.7071, LFE dropped).
- **macOS**: Uses `AVSampleBufferAudioRenderer` to pass the full surround layout to macOS, enabling Spatial Audio on AirPods. If the renderer fails to start within two seconds, playback falls back to OpenAL Soft.

In surround scenes, the [Audio Visualizer](../reference/tool-tabs/audio-visualizer.md#meter) tab's Meter view shows one bar per channel along with BS.1770 multichannel loudness. Timeline waveforms, [audio visualizer drawables](../reference/library/drawables/audio-visualizers/index.md), and the [mobile preview](../reference/tool-tabs/mobile-preview.md) use a stereo downmix.

## Export it

Use **Channels** in the [Output](../reference/tool-tabs/output.md#audio-channels) tab to choose the exported layout (mono, stereo, 5.1 surround, or 7.1 surround). New exports default to the scene's layout; selecting a different layout applies the same downmix used during playback (allowing, for example, a 5.1 scene to be exported as stereo).

Some encoders and containers restrict supported channel counts:

| Encoder | Limit |
|---------|-------|
| FFmpeg | 7.1 AAC cannot be written to `.aac` (ADTS) or MPEG-TS. Use MP4, MOV, or MKV, or switch to another codec such as PCM. |
| AVFoundation | AAC supports 1, 2, or 6 channels. Apple Lossless does not support 4 or 8 channels (7.1) due to speaker-order differences with Beutl. Use Linear PCM or the FFmpeg encoder for unsupported channel counts. |
| Media Foundation | AAC supports 1, 2, or 6 channels (6 channels require Windows 10 or later). PCM and float support any channel count. |

If an export exceeds these limits, Beutl stops with an error message rather than producing a file with misordered channels.

## Related documents

- [Creating a Project](./create-project.md)
- [Scene settings](../reference/tool-tabs/scene-settings.md)
- [Output](../reference/tool-tabs/output.md)
- [Audio Visualizer](../reference/tool-tabs/audio-visualizer.md)
- [Common properties](../reference/library/common-properties.md#sound)

## Source

- [`SpeakerLayout.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Core/SpeakerLayout.cs)
- [`AudioChannelLayout.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioChannelLayout.cs)
- [`AudioChannelMap.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioChannelMap.cs)
- [`PannerNode.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/Graph/Nodes/PannerNode.cs)
- [`AudioPlaybackOutput.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioPlaybackOutput.cs)
- [`SoundPannerViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/SoundPannerProperties/ViewModels/SoundPannerViewModel.cs)
- [`ChannelMapEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/ChannelMapProperties/ViewModels/ChannelMapEditorViewModel.cs)
- [`SceneSettingsService.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor/Services/SceneSettingsService.cs) / [`SceneRateExtensions.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.ProjectSystem/SceneRateExtensions.cs) / [`CreateNewSceneViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/CreateNewSceneViewModel.cs)
- [`AVFEncodingController.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Extensions.AVFoundation/Encoding/AVFEncodingController.cs)
- [`MFEncodingController.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.MediaFoundation/Encoding/MFEncodingController.cs)
- [`FFmpegEncodingController.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.FFmpegWorker/Encoding/FFmpegEncodingController.cs)
