---
title: Audio multicanale
description: Mixa in mono, stereo, 5.1 o 7.1, posiziona i suoni con il panner, assegna i canali sorgente ed esporta audio surround.
sidebar_position: 11
---

Ogni scena mixa con un'unica disposizione degli altoparlanti, e scene diverse all'interno dello stesso progetto possono usare disposizioni diverse. Stereo è l'impostazione predefinita; una scena stereo con le impostazioni predefinite del panner suona in modo identico a come suonava prima dell'introduzione del supporto all'audio multicanale.

## Scegliere la disposizione degli altoparlanti {/* #choose-the-speaker-layout */}

| Disposizione | Canali | Ordine dei canali |
|--------|----------|---------------|
| Mono | 1 | C |
| Stereo | 2 | L, R |
| Surround 5.1 | 6 | L, R, C, LFE, Ls, Rs |
| Surround 7.1 | 8 | L, R, C, LFE, Lrs, Rrs, Ls, Rs |

Seleziona la disposizione in **Canali audio** quando [crei un progetto](./create-project.md) (per la scena iniziale) o crei una nuova scena. Per cambiarla in seguito, apri le [Impostazioni della scena](../reference/tool-tabs/scene-settings.md), scegli una nuova opzione di **Canali audio** e fai clic su **Applica**. La modifica si applica solo a quella scena, mette in pausa la riproduzione e viene registrata come un singolo passaggio di annullamento insieme a eventuali altre modifiche alle impostazioni della scena.

## Posizionare un suono con il panner {/* #place-a-sound-with-the-panner */}

Ogni suono ha una sezione **Panner** sotto i suoi effetti audio nella scheda [Proprietà dell'elemento](../reference/tool-tabs/element-property.md). Espandila per vedere un diagramma degli altoparlanti per la disposizione della scena insieme a un puntatore trascinabile.

- Trascina il puntatore per regolare **Pan** e **Avanti / indietro** insieme in un unico passaggio di annullamento. Fai doppio clic sul diagramma per riportare entrambi a `0`.
- Usa i campi numerici sotto il diagramma per valori esatti, fotogrammi chiave ed espressioni. Impostare un'espressione su **Pan** o **Avanti / indietro** disabilita il trascinamento del puntatore. Con i fotogrammi chiave, il trascinamento aggiorna il fotogramma chiave al tempo corrente o subito dopo.

| Proprietà | Intervallo | Predefinito | Che cosa fa |
|----------|-------|---------|--------------|
| **Pan** | da `-100` a `100` | `0` | Controlla il bilanciamento sinistra/destra. A `0`, entrambi i lati suonano a livello pieno; a `100`, il lato sinistro è silenzioso. |
| **Avanti / indietro** | da `0` a `100` | `0` | Sposta il suono dagli altoparlanti anteriori ai surround a potenza costante. In 7.1, `50` indirizza il suono agli altoparlanti laterali e `100` a quelli posteriori. |
| **Centro** | da `0` a `100` | `0` | Invia parte dell'immagine frontale all'altoparlante centrale (ridotta man mano che **Pan** si sposta dal centro). |
| **LFE** | da `0` a `100` | `0` | Invia al canale LFE un segnale del suono filtrato passa-basso a 120 Hz. |

I controlli del panner disponibili dipendono sia dalla disposizione della scena sia dal numero di canali del suono. Anche quando più suoni appartengono allo stesso elemento, ogni suono ha il proprio panner:

| Scena | Suono | Disponibili |
|---------|------|-----------|
| Mono | Qualsiasi | Nessuno (il panner non ha effetto, quindi i suoi controlli sono disabilitati). |
| Stereo | Qualsiasi | **Pan** |
| 5.1 o 7.1 | 1 o 2 canali | Tutte e quattro le proprietà |
| 5.1 o 7.1 | 3 o più canali, gruppo di suoni o riferimento a una scena | Solo **Pan** (i canali esistenti mantengono le posizioni originali degli altoparlanti). |

Gli [effetti audio](../reference/library/audio-effects/index.md) vengono applicati dopo il panner, quindi nelle scene surround elaborano tutti i canali della scena. L'uscita master limita i campioni entro il fondo scala, in modo che un guadagno elevato o un feedback del delay al 100% non superino mai 0 dBFS.

## Assegnare i canali sorgente {/* #assign-source-channels */}

I decodificatori integrati leggono tutti i canali da un file sorgente e li conservano finché il panner non li mappa sulla disposizione della scena. Gli oggetti [Suono](../reference/library/sounds/sound.md) includono anche una sezione comprimibile **Assegnazione dei canali** che permette di instradare canali sorgente specifici, ad esempio estraendo come stereo i canali 3 e 4 di una registrazione di una videocamera a quattro canali.

1. Seleziona un **Formato**: **Auto** (predefinito, mantiene i canali della sorgente), **Mono**, **Stereo**, **5.1ch** o **7.1ch**.
2. Beutl compila una mappatura predefinita per quel formato (Mono usa il canale 1; Stereo usa i canali 1 e 2, oppure il canale 1 su entrambi i lati per le sorgenti mono; 5.1 e 7.1 associano ogni altoparlante al canale corrispondente).
3. Cambia qualsiasi riga per selezionare un altro canale sorgente oppure **Nessuno** per il silenzio. I canali sorgente vengono mostrati con le etichette degli altoparlanti quando disponibili (ad esempio `3 (Ls)`), oppure come semplici numeri. Ogni modifica viene registrata come un passaggio di annullamento.

Le sorgenti mancanti o illeggibili offrono solo **Auto**. Poiché ogni assegnazione memorizza la disposizione dei canali della sorgente, sostituendo il file con uno con una configurazione di canali diversa si torna a **Auto** finché non si riassegna, evitando che un "canale 3" salvato legga in silenzio la traccia sbagliata.

## Riprodurlo {/* #play-it-back */}

Le scene mono e stereo escono sempre come stereo. Su Windows e Linux, vengono riprodotte tramite gli altoparlanti anteriori sinistro e destro di un'uscita surround.

La riproduzione delle scene 5.1 e 7.1 dipende dal sistema operativo:

- **Windows** (XAudio2) e **Linux** (OpenAL Soft incluso): emette direttamente quando il dispositivo audio supporta tutti gli altoparlanti della scena; altrimenti Beutl esegue il downmix sulla disposizione del dispositivo. Sui dispositivi stereo, la riproduzione usa lo stesso downmix ITU-R BS.775 delle esportazioni stereo (centro e surround a 0,7071, LFE scartato).
- **macOS**: usa `AVSampleBufferAudioRenderer` per passare a macOS la disposizione surround completa, abilitando l'audio spaziale sugli AirPods. Se il renderer non si avvia entro due secondi, la riproduzione ripiega su OpenAL Soft.

Nelle scene surround, la vista Misuratore della scheda [Visualizzatore audio](../reference/tool-tabs/audio-visualizer.md#meter) mostra una barra per canale insieme alla sonorità multicanale BS.1770. Le forme d'onda della timeline, gli [oggetti grafici del visualizzatore audio](../reference/library/drawables/audio-visualizers/index.md) e l'[anteprima su dispositivo mobile](../reference/tool-tabs/mobile-preview.md) usano un downmix stereo.

## Esportarlo {/* #export-it */}

Usa **Canali** nella scheda [Esporta](../reference/tool-tabs/output.md#audio-channels) per scegliere la disposizione esportata (mono, stereo, surround 5.1 o surround 7.1). Le nuove esportazioni usano per impostazione predefinita la disposizione della scena; selezionando una disposizione diversa si applica lo stesso downmix usato durante la riproduzione (permettendo, ad esempio, di esportare una scena 5.1 come stereo).

Alcuni codificatori e contenitori limitano il numero di canali supportati:

| Codificatore | Limite |
|---------|-------|
| FFmpeg | L'AAC 7.1 non può essere scritto in `.aac` (ADTS) o MPEG-TS. Usa MP4, MOV o MKV, oppure passa a un altro codec come PCM. |
| AVFoundation | L'AAC supporta 1, 2 o 6 canali. Apple Lossless non supporta 4 o 8 canali (7.1) a causa delle differenze nell'ordine degli altoparlanti rispetto a Beutl. Usa PCM lineare o il codificatore FFmpeg per i numeri di canali non supportati. |
| Media Foundation | L'AAC supporta 1, 2 o 6 canali (6 canali richiedono Windows 10 o successivo). PCM e float supportano qualsiasi numero di canali. |

Se un'esportazione supera questi limiti, Beutl si interrompe con un messaggio di errore invece di produrre un file con i canali in ordine errato.

## Documenti correlati {/* #related-documents */}

- [Creare un progetto](./create-project.md)
- [Impostazioni della scena](../reference/tool-tabs/scene-settings.md)
- [Esporta](../reference/tool-tabs/output.md)
- [Visualizzatore audio](../reference/tool-tabs/audio-visualizer.md)
- [Proprietà comuni](../reference/library/common-properties.md#sound)

## Sorgenti {/* #source */}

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
