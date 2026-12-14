---
title: Mehrkanal-Audio
description: Mischen Sie in Mono, Stereo, 5.1 oder 7.1, positionieren Sie Sounds mit dem Panner, weisen Sie Quellkanäle zu und exportieren Sie Surround-Audio.
sidebar_position: 11
---

Jede Szene mischt in einer einzigen Lautsprecherbelegung, und verschiedene Szenen desselben Projekts können unterschiedliche Belegungen verwenden. Standard ist Stereo; eine Stereo-Szene mit den Standardeinstellungen des Panners klingt genauso wie vor der Einführung der Mehrkanal-Unterstützung.

## Die Lautsprecherbelegung wählen {/* #choose-the-speaker-layout */}

| Belegung | Kanäle | Kanalreihenfolge |
|----------|--------|------------------|
| Mono | 1 | C |
| Stereo | 2 | L, R |
| 5.1-Surround | 6 | L, R, C, LFE, Ls, Rs |
| 7.1-Surround | 8 | L, R, C, LFE, Lrs, Rrs, Ls, Rs |

Wählen Sie die Belegung unter **Audiokanäle**, wenn Sie [ein Projekt erstellen](./create-project.md) (für die erste Szene) oder eine neue Szene anlegen. Um sie später zu ändern, öffnen Sie die [Szeneneinstellungen](../reference/tool-tabs/scene-settings.md), wählen eine neue Option unter **Audiokanäle** und klicken auf **Anwenden**. Die Änderung gilt nur für diese Szene, hält die Wiedergabe an und wird zusammen mit anderen Änderungen der Szeneneinstellungen als ein einziger Rückgängig-Schritt aufgezeichnet.

## Einen Sound mit dem Panner platzieren {/* #place-a-sound-with-the-panner */}

Jeder Sound hat im Tab [Elementeigenschaft](../reference/tool-tabs/element-property.md) unterhalb seiner Audioeffekte einen Abschnitt **Panner**. Klappen Sie ihn auf, um ein Lautsprecherdiagramm für die Belegung der Szene samt einem ziehbaren Puck zu sehen.

- Ziehen Sie den Puck, um **Panorama** und **Vorn / hinten** gemeinsam in einem Rückgängig-Schritt anzupassen. Ein Doppelklick auf das Diagramm setzt beide auf `0` zurück.
- Mit den Zahlenfeldern unter dem Diagramm legen Sie genaue Werte, Keyframes und Ausdrücke fest. Wenn Sie für **Panorama** oder **Vorn / hinten** einen Ausdruck setzen, lässt sich der Puck nicht mehr ziehen. Bei vorhandenen Keyframes aktualisiert das Ziehen den Keyframe zur aktuellen Zeit oder den nächsten danach.

| Eigenschaft | Bereich | Standard | Wirkung |
|-------------|---------|----------|---------|
| **Panorama** | `-100` bis `100` | `0` | Steuert die Links-rechts-Balance. Bei `0` spielen beide Seiten mit vollem Pegel; bei `100` ist die linke Seite stumm. |
| **Vorn / hinten** | `0` bis `100` | `0` | Verschiebt den Sound bei gleicher Leistung von den vorderen Lautsprechern zu den Surround-Lautsprechern. In 7.1 steuert `50` die seitlichen und `100` die hinteren Lautsprecher an. |
| **Center** | `0` bis `100` | `0` | Leitet einen Teil des vorderen Klangbilds an den Center-Lautsprecher (verringert sich, wenn **Panorama** von der Mitte abweicht). |
| **LFE** | `0` bis `100` | `0` | Sendet ein mit 120 Hz tiefpassgefiltertes Signal des Sounds an den LFE-Kanal. |

Welche Panner-Regler verfügbar sind, hängt sowohl von der Belegung der Szene als auch von der Kanalanzahl des Sounds ab. Auch wenn mehrere Sounds zum selben Element gehören, hat jeder Sound seinen eigenen Panner:

| Szene | Sound | Verfügbar |
|---------|------|-----------|
| Mono | Beliebig | Keine (der Panner hat keine Wirkung, daher sind seine Regler deaktiviert). |
| Stereo | Beliebig | **Panorama** |
| 5.1 oder 7.1 | 1 oder 2 Kanäle | Alle vier Eigenschaften |
| 5.1 oder 7.1 | 3+ Kanäle, Sound-Gruppe oder Szenenreferenz | Nur **Panorama** (vorhandene Kanäle behalten ihre ursprünglichen Lautsprecherpositionen). |

[Audioeffekte](../reference/library/audio-effects/index.md) werden nach dem Panner angewendet und verarbeiten in Surround-Szenen daher alle Kanäle der Szene. Der Master-Ausgang begrenzt die Samples auf Vollaussteuerung, sodass hohe Verstärkung oder 100 % Delay-Rückkopplung nie 0 dBFS überschreiten.

## Quellkanäle zuweisen {/* #assign-source-channels */}

Die integrierten Decoder lesen alle Kanäle einer Quelldatei und erhalten sie, bis der Panner sie der Belegung der Szene zuordnet. [Sound](../reference/library/sounds/sound.md)-Objekte enthalten außerdem einen einklappbaren Abschnitt **Kanalzuweisung**, mit dem Sie bestimmte Quellkanäle weiterleiten können – etwa um die Kanäle 3 und 4 einer Kameraaufnahme mit vier Kanälen als Stereo zu extrahieren.

1. Wählen Sie ein **Format**: **Auto** (Standard, behält die Kanäle der Quelle), **Mono**, **Stereo**, **5.1ch** oder **7.1ch**.
2. Beutl füllt eine Standardzuordnung für dieses Format aus (Mono verwendet Kanal 1; Stereo verwendet die Kanäle 1 und 2 bzw. bei Mono-Quellen Kanal 1 auf beiden Seiten; 5.1 und 7.1 ordnen jeden Lautsprecher seinem passenden Kanal zu).
3. Ändern Sie eine beliebige Zeile, um einen anderen Quellkanal oder **Keine** für Stille auszuwählen. Quellkanäle werden, sofern verfügbar, mit Lautsprecherbezeichnungen angezeigt (etwa `3 (Ls)`), sonst als einfache Zahlen. Jede Änderung wird als ein Rückgängig-Schritt aufgezeichnet.

Bei fehlenden oder unlesbaren Quellen steht nur **Auto** zur Verfügung. Da jede Zuweisung die Kanalbelegung der Quelle speichert, fällt sie beim Ersetzen der Datei durch eine mit anderer Kanalkonfiguration auf **Auto** zurück, bis sie neu zugewiesen wird. So liest ein gespeicherter „Kanal 3“ nicht unbemerkt die falsche Spur.

## Wiedergabe {/* #play-it-back */}

Mono- und Stereo-Szenen werden immer als Stereo ausgegeben. Unter Windows und Linux werden sie über die vorderen linken und rechten Lautsprecher eines Surround-Ausgangs abgespielt.

Die Wiedergabe von 5.1- und 7.1-Szenen hängt vom Betriebssystem ab:

- **Windows** (XAudio2) und **Linux** (mitgeliefertes OpenAL Soft): Die Ausgabe erfolgt direkt, wenn das Audiogerät alle Lautsprecher der Szene unterstützt; andernfalls mischt Beutl auf die Belegung des Geräts herunter. Auf Stereo-Geräten verwendet die Wiedergabe dasselbe ITU-R-BS.775-Downmix wie Stereo-Exporte (Center und Surrounds mit 0,7071, LFE entfällt).
- **macOS**: Verwendet `AVSampleBufferAudioRenderer`, um die vollständige Surround-Belegung an macOS zu übergeben, was Spatial Audio auf AirPods ermöglicht. Startet der Renderer nicht innerhalb von zwei Sekunden, fällt die Wiedergabe auf OpenAL Soft zurück.

In Surround-Szenen zeigt die Pegelanzeige im Tab [Audio-Visualisierung](../reference/tool-tabs/audio-visualizer.md#meter) einen Balken pro Kanal sowie die Mehrkanal-Lautheit nach BS.1770. Wellenformen auf der Zeitleiste, [Drawables der Audio-Visualisierung](../reference/library/drawables/audio-visualizers/index.md) und die [mobile Vorschau](../reference/tool-tabs/mobile-preview.md) verwenden ein Stereo-Downmix.

## Exportieren {/* #export-it */}

Mit **Kanäle** im Tab [Export](../reference/tool-tabs/output.md#audio-channels) wählen Sie die exportierte Belegung (Mono, Stereo, 5.1-Surround oder 7.1-Surround). Neue Exporte verwenden standardmäßig die Belegung der Szene; wählen Sie eine andere Belegung, wird dasselbe Downmix wie bei der Wiedergabe angewendet (so lässt sich zum Beispiel eine 5.1-Szene als Stereo exportieren).

Manche Encoder und Container beschränken die unterstützten Kanalanzahlen:

| Encoder | Einschränkung |
|---------|---------------|
| FFmpeg | 7.1-AAC kann nicht in `.aac` (ADTS) oder MPEG-TS geschrieben werden. Verwenden Sie MP4, MOV oder MKV oder wechseln Sie zu einem anderen Codec wie PCM. |
| AVFoundation | AAC unterstützt 1, 2 oder 6 Kanäle. Apple Lossless unterstützt wegen unterschiedlicher Lautsprecherreihenfolgen gegenüber Beutl weder 4 noch 8 Kanäle (7.1). Verwenden Sie für nicht unterstützte Kanalanzahlen Linear PCM oder den FFmpeg-Encoder. |
| Media Foundation | AAC unterstützt 1, 2 oder 6 Kanäle (6 Kanäle erfordern Windows 10 oder neuer). PCM und Float unterstützen jede Kanalanzahl. |

Überschreitet ein Export diese Grenzen, bricht Beutl mit einer Fehlermeldung ab, statt eine Datei mit vertauschter Kanalreihenfolge zu erzeugen.

## Verwandte Dokumente {/* #related-documents */}

- [Ein Projekt erstellen](./create-project.md)
- [Szeneneinstellungen](../reference/tool-tabs/scene-settings.md)
- [Export](../reference/tool-tabs/output.md)
- [Audio-Visualisierung](../reference/tool-tabs/audio-visualizer.md)
- [Gemeinsame Eigenschaften](../reference/library/common-properties.md#sound)

## Quelle {/* #source */}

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
