---
title: Media Providers and Audio Buffers
description: Consume sequential frames and samples, handle channel layouts, manage buffer ownership, and convert media time.
sidebar_position: 6
---

An `EncodingController.Encode` implementation receives `IFrameProvider` and `ISampleProvider` from `Beutl.Extensibility`. Both providers advance sequentially; reads do not accept a frame index or sample offset. Keep your output position in the encoder and await each read before starting the next one on that provider.

## Provider contracts {/* #provider-contracts */}

<div style={{ overflowX: 'auto' }}>

| Provider | Metadata | Read method |
| --- | --- | --- |
| `IFrameProvider` | `long FrameCount`, `Rational FrameRate` | `ValueTask<Bitmap?> ReadNextFrame()` |
| `ISampleProvider` | `long SampleCount`, `long SampleRate`, `AudioChannelLayout ChannelLayout` | `ValueTask<AudioBuffer?> ReadNextSamples(int length)` |

</div>

A read returns `null` after the stream ends. Sample counts and the requested `length` are per channel, not the number of interleaved values. The editor's sample provider returns the requested buffer length and fills any part beyond `SampleCount` with zeroes. Request only the remaining count when the output must end exactly at `SampleCount`.

`ISampleProvider.ChannelLayout` declares the layout of every returned buffer. It is a default member that returns stereo, so an existing provider still compiles, but a provider that returns anything else must declare its layout. An encoder should take its channel count from this property: a new export of a 5.1 or 7.1 scene writes the scene's channels by default.

`AudioEncoderSettings.Channels` selects the written layout, and `GetChannelLayout()` maps it to Beutl's default speaker order. The editor's provider composes in the scene's layout and converts each chunk to the layout from `GetChannelLayout()`. To change the count for an edit or a new export, call `SetChannels(channels)`, which keeps a positive total bitrate proportional to it; do not use it when restoring or copying saved settings.

For video color settings the user leaves unspecified, `VideoColorDefaults.Get(target, hdr, recordsColor)` returns the tags the built-in encoders write. Keep the values that were set, and translate the rest to your encoder's own tags.

### Preferred SDR frame color space {/* #preferred-sdr-frame-color-space */}

By default, frames reach the encoder as linear `RgbaF16` bitmaps. An encoder that consumes 8-bit BGRA frames can ask Beutl to convert them first by overriding `EncodingController.PreferredSdrFrameColorSpace`, new in preview.19, and returning the `BitmapColorSpace` that it wants. Beutl then draws each SDR frame into a premultiplied `Bgra8888` bitmap in that color space, on the GPU when there is one, with dithering, before it reads the frame back. The readback is half the size, and the encoder does not need to convert the frames itself. If Beutl cannot allocate the GPU surface for the export, it reads back the full frame and converts it on the CPU instead, without the half-size readback or the GPU dithering, so the encoder still receives frames in the requested format. The property returns `null` by default, which keeps the `RgbaF16` frames.

Beutl reads the property once, before it starts the export, so return a value that follows the selected settings and container, as `IsVideoEnabled` does, and return `null` when the video pass is off. The built-in Media Foundation encoder builds the space from the color tags that `VideoColorDefaults.Get` returns for its codec, with `BitmapColorSpaceMapping.BuildTargetColorSpace`:

```csharp
public override BitmapColorSpace? PreferredSdrFrameColorSpace
{
    get
    {
        if (!IsVideoEnabled)
            return null;

        VideoColorTags color = VideoColorDefaults.Get(VideoColorTarget.YCbCr, hdr: false, recordsColor: true);
        return BitmapColorSpaceMapping.BuildTargetColorSpace(color.Transfer, color.Primaries);
    }
}
```

Return `null` whenever the encoder cannot take that frame format: the conversion is for SDR frames only, so an encoder that can write HDR returns `null` while its settings are HDR, as the built-in FFmpeg encoder does for the PQ and HLG transfers and for RGB and JPEG codecs. An encoder that returns a space receives `Bgra8888` bitmaps in it and writes the tags of that space into the stream. Check `bitmap.ColorType` and convert when a bitmap arrives in another format, as the Media Foundation encoder does, since a caller that builds its own providers does not have to ask for the conversion.

The caller of `EncodingController.Encode` owns both providers and disposes them after encoding returns or throws. An encoder must **not dispose the providers**. It owns each returned `Bitmap` or `AudioBuffer` and disposes it after consumption. A custom provider's `Dispose` must observe any in-flight prefetch it started.

These consumer helpers accept synchronous callbacks that finish using each buffer before returning:

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using Beutl.Audio;
using Beutl.Extensibility;
using Beutl.Media;

public static class SequentialConsumers
{
    public static async ValueTask ReadFramesAsync(
        IFrameProvider provider, Action<Bitmap> encodeFrame,
        CancellationToken cancellationToken)
    {
        for (long frame = 0; frame < provider.FrameCount; frame++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            using Bitmap? bitmap = await provider.ReadNextFrame();
            if (bitmap is null)
                throw new InvalidOperationException("The frame stream ended early.");
            encodeFrame(bitmap);
        }
    }

    public static async ValueTask ReadSamplesAsync(
        ISampleProvider provider, Action<AudioBuffer> encodeSamples,
        CancellationToken cancellationToken)
    {
        for (long offset = 0; offset < provider.SampleCount;)
        {
            cancellationToken.ThrowIfCancellationRequested();
            int length = (int)Math.Min(1024L, provider.SampleCount - offset);
            using AudioBuffer? buffer = await provider.ReadNextSamples(length);
            if (buffer is null)
                throw new InvalidOperationException("The sample stream ended early.");
            encodeSamples(buffer);
            offset += length;
        }
    }
}
```

## Writing several files {/* #writing-several-files */}

When it exports, Beutl creates a new controller whose `OutputFile` has the name of the chosen file but lies in a temporary folder beside it, and moves what `Encode` wrote to the chosen folder after `Encode` returns. Since preview.11, an encoder can write several files, such as an image sequence: write each one directly in the folder of `OutputFile`, and return their paths from `OutputFiles`. It defaults to `OutputFile` alone, and it need not contain `OutputFile`.

Beutl reads `OutputFiles` after `Encode` returns, on any thread, and checks every file before it moves the first one: a file in another folder, or one that was not written, fails the export. Each file then reaches the chosen folder under its own name, and `OutputFile` under the chosen name. When a move fails part way, Beutl puts back, as far as it can, the files it replaced, and the error names any file it could not put back. Since preview.17, when the files cannot reach the chosen folder, Beutl keeps them in the temporary folder, and the error names that folder. If Beutl cannot undo the moves it already made, some new files can stay in the chosen folder, and the error names them. The **Export** tab shows the total size of the files.

```csharp
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Beutl.Extensibility;
using Beutl.Graphics;
using Beutl.Media;
using Beutl.Media.Encoding;

public sealed class FrameSequenceController(string outputFile) : EncodingController(outputFile)
{
    private readonly List<string> _files = [];

    public override VideoEncoderSettings VideoSettings { get; } = new();

    public override AudioEncoderSettings AudioSettings { get; } = new();

    public override bool IsAudioEnabled => false;

    public override IReadOnlyList<string> OutputFiles => _files;

    public override async ValueTask Encode(
        IFrameProvider frameProvider, ISampleProvider sampleProvider, CancellationToken cancellationToken)
    {
        string folder = Path.GetDirectoryName(OutputFile)!;
        string name = Path.GetFileNameWithoutExtension(OutputFile);
        for (long frame = 0; frame < frameProvider.FrameCount; frame++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            using Bitmap? bitmap = await frameProvider.ReadNextFrame();
            if (bitmap is null)
                throw new InvalidOperationException("The frame stream ended early.");

            string file = Path.Combine(folder, $"{name}_{frame:D5}.png");
            if (!bitmap.Save(file, EncodedImageFormat.Png))
                throw new IOException($"Could not write '{file}'.");
            _files.Add(file);
        }
    }
}
```

## AudioBuffer

`Beutl.Audio.AudioBuffer` replaces `Pcm<T>`. Construct it with `(int sampleRate, int channelCount, int sampleCount)`. The sample rate and channel count must be positive; the per-channel sample count must be non-negative. A new buffer is zero-filled.

The storage is planar `float` data: `GetChannelData(channel)` returns a `Span<float>` for one channel, and `GetChannelMemory(channel)` returns its `Memory<float>`. Interleave or convert sample formats at the boundary of a codec that requires another layout. Do not retain a channel span or memory after disposing the buffer.

`CopyTo` requires matching sample rates and channel counts. The overload without an offset also requires matching sample counts. `AudioBuffer` does not resample or change channel layouts during a copy. To convert between layouts, use `AudioChannelMatrix.Create(input, output)` and `Apply`. It does not normalize or clip. Folding to stereo mixes the center and surrounds at 0.7071 and drops the LFE channel.

## Decoders and `MediaReader` {/* #decoders */}

A `DecodingExtension` returns an `IDecoderInfo` whose `Open` creates a `MediaReader`. `MediaReader.ReadAudio` returns `AudioStreamInfo.ChannelLayout` channels in that order, and the built-in WAV, Media Foundation, FFmpeg and AVFoundation decoders return their sources' native channels instead of stereo. The exception is an FFmpeg decoder that learns its channels only from the first frame, which stays stereo. `AudioStreamInfo.NumChannels` is the source's channel count as metadata and can differ from the layout, so do not size buffers from it.

Code that reads a `MediaReader` directly must handle any channel count. `AudioChannelMatrix.ConvertOrNull` converts a decoded buffer to the layout you need, and returns `null` when the buffer already has that layout:

```csharp
using Beutl.Audio;
using Beutl.Media.Decoding;

public static class StereoReader
{
    public static AudioBuffer? ReadStereo(MediaReader reader, int start, int length)
    {
        if (!reader.ReadAudio(start, length, out AudioBuffer? decoded))
            return null;

        AudioBuffer? converted = AudioChannelMatrix.ConvertOrNull(
            decoded, reader.AudioInfo.ChannelLayout, AudioChannelLayout.Stereo);
        if (converted is null)
            return decoded;

        decoded.Dispose();
        return converted;
    }
}
```

A third-party decoder declares what it returns by setting `ChannelLayout` on its `AudioStreamInfo`. The default is stereo, so a decoder that keeps returning stereo needs no change. `AudioChannelLayout.FromChannelMask(channelCount, mask)` builds a layout from a WAVEFORMATEXTENSIBLE mask, `GetDefault(count)` gives Beutl's assumed speaker order for a count, and `Discrete(count)` describes channels with no known positions.

For video, build the color space of a decoded frame from the source's tags with `BitmapColorSpaceMapping.BuildTargetColorSpace(transfer, primaries)`, or `BuildHdrColorSpace` when `IsHdrTransfer(transfer)` is `true`, as the built-in decoders and encoders do. Since preview.13, `GetTransferFunction` maps `BitmapColorTransfer.Bt709` and `Rec2020`, the tags of BT.709, BT.601 and BT.2020 SDR video, to the new `BitmapColorSpaceTransferFn.CoreMedia709`: gamma 1.9609375 with a slope of 1/16 near black, the curve QuickTime and AVFoundation use. Such video decodes with darker shadows than before, and an export writes brighter shadow codes, so it plays back in QuickTime as it was rendered. A decoder or encoder that goes through the mapping follows the built-in ones without change. `BitmapColorSpaceTransferFn.Bt709` and `Rec2020` keep their values, the exact inverse of the camera curve, for code that wants it; a decoder that uses them directly shows the shadows of such video lighter than Beutl's own decoders.

Since preview.16, the user can choose how a video element reads its source's transfer curve, and whether it deinterlaces the source, from **Transfer Curve** and **Deinterlace** in the menu of its **Source** property. A decoder takes part through the `VideoStreamInfo` it returns and the `MediaOptions` it receives:

- Set `ColorTags` to the stream's tags, the ones you build the frames' color space from. A **Transfer Curve** other than **Auto (Follow Tags)** reads the frames' code values in the color space of these tags, an untagged stream as sRGB, with the chosen curve in place of the tagged one; HDR video keeps its own. Set `HasIccProfile` when the frames carry the color space of an embedded ICC profile instead: Beutl then keeps that color space and replaces only its curve.
- `MediaOptions.Deinterlace` carries the element's deinterlacing settings. A decoder that can deinterlace declares what it supports in `IDecoderInfo.Capabilities`, such as `DeinterlaceAuto | DeinterlaceExplicit | DeinterlaceBwdif`, and reports in `DeinterlaceStatus` that it applied them (`Applied`) or, under **Auto**, that the frames are progressive (`NotNeededProgressive`), with the field order it found in `DetectedFieldOrder`. When an element asks for deinterlacing, the registry tries the decoders whose capabilities cover the settings first, and goes on to the next one when a reader reports neither. A decoder that declares nothing still opens the file, without deinterlacing, and the menu tells the user that the decoder does not support it.

### The decoder registry {/* #decoder-registry */}

Since preview.15, decoders belong to the host's `DecoderRegistry` instead of the process. `DecodingExtension.Load` registers the decoder that `GetDecoderInfo()` returns in the registry of its context, and `Unload` removes it from there. `EnumerateDecoder()` lists the registered decoders in the order of the user's decoder priority, and `GuessDecoder(file)` those whose `IsSupported(file)` is `true`. `FileExtensions.Classify(file)` tells video, audio and still-image files apart by extension, with the video and audio extensions that the registered decoders declare.

To read a file yourself, pass the registry to `MediaReader.Open(file, decoders)` or `MediaReader.Open(file, options, decoders)`. It tries the decoders in that order, and throws `FileNotFoundException` for a missing file and `UnsupportedMediaException` when none of them opens it. Take the registry from `context.Services` in `Load`, from the editor's `GetService`, or from `CompositionContext.Decoders` while a resource reconciles:

```csharp
using Beutl.Extensibility;
using Beutl.Media.Decoding;
using Microsoft.Extensions.DependencyInjection;

public static class AudioFiles
{
    // Opens the audio of a file with the decoders that the editor uses.
    public static MediaReader Open(IEditorContext editor, string file)
        => MediaReader.Open(file, new MediaOptions(MediaMode.Audio), editor.GetRequiredService<DecoderRegistry>());
}
```

Rendering carries the registry in `CompositionContext.Decoders`, beside `Fonts`. A `VideoSource` or `SoundSource` that has a file throws `InvalidOperationException` when it reconciles without one, so code that renders a scene or reads a source outside Beutl's own renderer passes the host's registry to the APIs that take one, such as `ExportRendererFactory.Create(scene, fonts, decoders)` and `SourceSound.TryGetOriginalDuration(out duration, decoders)`, which require it since preview.17, and in the `SceneRenderServices` of a [scene renderer](#rendering-a-scene). A test makes a registry of its own with `new DecoderRegistry(new ExtensionConfig())` and registers its decoders in it; `BuiltInDecoders.Register(decoders)` adds the built-in WAV and animated image decoders.

### Rendering a scene {/* #rendering-a-scene */}

Since preview.16, `SceneRenderer`, `SceneComposer`, `SceneCompositor` and `ObjectTemplateService` take a `SceneRenderServices` (namespace `Beutl`), which holds the `Fonts`, `Decoders`, `EditorConfig` and `ProxyConfig` that a scene renders with. Build it from the services of the editor whose scene you render, so that the render resolves the project's fonts and media, and follows the user's preview settings, as the preview does:

```csharp
using Beutl;
using Beutl.Configuration;
using Beutl.Extensibility;
using Beutl.Graphics.Rendering;
using Beutl.Media;
using Beutl.Media.Decoding;
using Beutl.ProjectSystem;
using Microsoft.Extensions.DependencyInjection;

public static class SceneRenders
{
    // Renders a scene the way the editor's preview does.
    public static SceneRenderer CreatePreviewRenderer(IEditorContext editor, Scene scene)
    {
        var configuration = editor.GetRequiredService<GlobalConfiguration>();
        var services = new SceneRenderServices(
            editor.GetRequiredService<FontManager>(),
            editor.GetRequiredService<DecoderRegistry>(),
            configuration.EditorConfig,
            configuration.ProxyStoreConfig);
        return new SceneRenderer(scene, services, RenderIntent.Preview);
    }
}
```

Without `EditorConfig`, the renderer uses the default render cache and plays proxies where they exist, unless it is told to read the original media with `forceOriginalSource`; without `ProxyConfig`, it asks for proxies of the default preset. `services with { EditorConfig = null, ProxyConfig = null }` keeps the fonts and the registry and leaves both settings out; it replaces `WithoutConfiguration()`, which preview.17 removed. `SceneRenderServices.Empty` holds nothing, so a text element throws `InvalidOperationException` when it lays out its text, and a video or a sound that has a file when it reconciles. A nested scene renders with the services of the scene that holds it.

## Media time and scene rates {/* #media-time-and-project-rates */}

Timeline positions and durations use `Beutl.MediaTime`, a whole number of flicks, with `705,600,000` flicks per second. Use `MediaTime.FromFrames` and a `Rational` frame rate instead of converting through floating-point seconds. `ToFrame`, `RoundToFrame`, and `ToSamples` require an explicit `MidpointRounding` policy.

Since preview.17, each scene has its own frame rate, sample rate and channel layout, and the project has none. They are property objects: `scene.FrameRate.Value` is a `Rational`, 30 by default, `scene.SampleRate.Value` an `int`, 44100 by default, and `scene.ChannelLayout.Value` a `SpeakerLayout` (`Mono`, `Stereo`, `Surround51` or `Surround71`; `Stereo` by default). The extension methods of `SceneRateExtensions` read them for a `Scene?`: `GetFrameRate()` and `GetSampleRate()` return 30 and 44100 when the rate is not positive or there is no scene, and `GetChannelLayout()` turns the layout into an `AudioChannelLayout`. When Beutl opens a project saved by an earlier version, each scene takes the rates that the project had.

```csharp
using System;
using Beutl;
using Beutl.Audio;
using Beutl.ProjectSystem;

public static class MediaTiming
{
    public static void ConfigureRates(Scene scene)
    {
        scene.FrameRate.Value = new Rational(30000, 1001);
        scene.SampleRate.Value = 48000;
        scene.ChannelLayout.Value = SpeakerLayout.Surround51;
    }

    public static MediaTime FrameTime(Scene scene, long frame)
        => MediaTime.FromFrames(frame, scene.GetFrameRate());

    public static long SamplePosition(Scene scene, MediaTime time)
        => time.ToSamples(scene.GetSampleRate(), MidpointRounding.ToZero);

    public static int ChannelCount(Scene scene)
        => scene.GetChannelLayout().ChannelCount;

    public static string FormatTime(MediaTime time)
        => time.ToTimeSpan().ToString();
}
```

In an editor, change them through `ISceneSettingsService`, as the **Scene settings** tab does: ask the editor for it and pass the values to change, as in `settings.Apply(scene, SceneSettings.From(scene) with { FrameRate = new Rational(60) })`. It commits one undo step when a value differs, and returns `false` without one otherwise.

Use `MediaTime.FromTimeSpan` and `ToTimeSpan()` at an API or display boundary. `MediaTime.ToString()` displays the flick count, not a timecode. For audio processing ranges, use the sample-count helpers described in [Implementing Audio Effects](audio-effects.md).

Since preview.12, the editor shows times in the format the user picks in **Settings → Editor → Time display format**, timecode by default. To show a time the same way, call `TimeDisplayFormatter.Format(time, frameRate, format)` with `EditorConfig.TimeDisplayFormat.Value` of the host's `GlobalConfiguration`, which `context.Services` in `Load` and the editor's `GetService` provide since preview.14. `Time` writes 2.5 seconds as `00:00:02.50`, and at 30 fps `Timecode` writes `00:00:02:15` and `Frames` writes `75`. At 29.97 and 59.94 fps a timecode counts in drop-frame, with a semicolon before the frames. The `GotoTimecodeParser.TryParse` overload that takes a `TimeDisplayFormat` reads such times back.

```csharp
using Beutl;
using Beutl.Configuration;
using Beutl.ProjectSystem;

public static class EditorTimes
{
    // Writes a time the way the preview and the timeline show it.
    public static string Format(GlobalConfiguration configuration, Scene? scene, MediaTime time)
        => TimeDisplayFormatter.Format(
            time,
            scene.GetFrameRate(),
            configuration.EditorConfig.TimeDisplayFormat.Value);
}
```

## Source

- [`IFrameProvider.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/IFrameProvider.cs)
- [`ISampleProvider.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/ISampleProvider.cs)
- [`EncodingController.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/EncodingController.cs)
- [`ExportMediaProviders.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor/Models/ExportMediaProviders.cs) and [`FrameProviderImpl.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor/Models/FrameProviderImpl.cs)
- [`StagedOutputFile.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Core/IO/StagedOutputFile.cs)
- [`AudioEncoderSettings.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Media/Encoding/AudioEncoderSettings.cs)
- [`VideoColorDefaults.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Media/VideoColorDefaults.cs)
- [`SampleProviderImpl.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor/Models/SampleProviderImpl.cs)
- [`AudioBuffer.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Audio/AudioBuffer.cs)
- [`AudioChannelLayout.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Audio/AudioChannelLayout.cs)
- [`AudioChannelMatrix.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Audio/AudioChannelMatrix.cs)
- [`MediaReader.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Media/Decoding/MediaReader.cs)
- [`DecoderRegistry.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Media/Decoding/DecoderRegistry.cs), [`DecoderFileExtensions.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Media/Decoding/DecoderFileExtensions.cs), [`BuiltInDecoders.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Media/Decoding/BuiltInDecoders.cs) and [`DecodingExtension.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/DecodingExtension.cs)
- [`AudioStreamInfo.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Media/Decoding/AudioStreamInfo.cs)
- [`VideoStreamInfo.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Media/Decoding/VideoStreamInfo.cs), [`MediaOptions.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Media/Decoding/MediaOptions.cs), [`DecoderCapabilities.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Media/Decoding/DecoderCapabilities.cs) and [`VideoDeinterlaceOptions.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Media/Decoding/VideoDeinterlaceOptions.cs)
- [`VideoTransferInterpretation.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Media/VideoTransferInterpretation.cs) and [`VideoSource.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Media/Source/VideoSource.cs)
- [`SceneRenderServices.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.ProjectSystem/SceneRenderServices.cs), [`SceneRenderer.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.ProjectSystem/SceneRenderer.cs) and [`SceneCompositor.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.ProjectSystem/SceneCompositor.cs)
- [`MediaTime.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Core/MediaTime.cs)
- [`TimeDisplayFormatter.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.ProjectSystem/TimeDisplayFormatter.cs), [`GotoTimecodeParser.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.ProjectSystem/GotoTimecodeParser.cs) and [`TimeDisplayFormat.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Configuration/TimeDisplayFormat.cs)
- [`GlobalConfiguration.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Configuration/GlobalConfiguration.cs)
- [`Scene.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.ProjectSystem/ProjectSystem/Scene.cs) and [`Scene.Serialization.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.ProjectSystem/ProjectSystem/Scene.Serialization.cs)
- [`SceneRateExtensions.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.ProjectSystem/SceneRateExtensions.cs) and [`ISceneSettingsService.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor/Services/ISceneSettingsService.cs)
- [`ExportRendererFactory.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor/Models/ExportRendererFactory.cs)
- [`BitmapColorSpaceMapping.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Media/BitmapColorSpaceMapping.cs) and [`BitmapColorSpaceTransferFn.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Media/BitmapColorSpaceTransferFn.cs)
