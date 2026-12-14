---
title: Esportare un video
description: Come esportare un progetto Beutl in un file video
sidebar_position: 7
---

:::note
Lavori in corso
:::

Questa pagina spiega come esportare in un file video un progetto creato con Beutl.

1. Seleziona **Visualizza > Strumenti > Esporta** per aprire la scheda Esporta.
2. Scegli il percorso del file di destinazione.
3. Seleziona un codificatore e, se necessario, regola le impostazioni dettagliate.
4. Fai clic sul pulsante **Esporta** per avviare l'esportazione.

Durante l'esportazione puoi continuare a lavorare al montaggio. La scheda Esporta mostra l'avanzamento, il tempo trascorso e quello rimanente, il numero di fotogrammi e la dimensione dell'output, e il pulsante **Esporta** diventa **Annulla** finché l'esportazione non termina. Vedi [Esporta](../reference/tool-tabs/output.md#progress).

Un'esportazione in corso compare anche in **Stato**, nella barra del titolo, dove puoi interromperla, e prosegue anche se chiudi la sua scheda o la scena. Beutl chiede conferma prima di chiudersi mentre è in corso un'esportazione. Vedi [Seguire le esportazioni nella barra del titolo](../reference/tool-tabs/output.md#title-bar).

Se una scena contiene contenuti 3D che non possono essere renderizzati (ad esempio perché Vulkan non è disponibile o perché una scena 3D richiede un buffer più grande di quello supportato dalla GPU), l'esportazione si interrompe con un errore che ne spiega la causa, invece di scrivere fotogrammi privi del contenuto 3D.

Le nuove impostazioni del codificatore ereditano la frequenza fotogrammi, la frequenza di campionamento audio e i canali audio della scena, quindi le scene 5.1 e 7.1 [esportano per impostazione predefinita i loro canali surround](./multichannel-audio.md#export-it). FFmpeg offre un selettore di codec con ricerca e editor di opzioni specifici per ogni codec, e su Windows è supportata anche la codifica con Media Foundation. Per tutte le opzioni e i preset, vedi [Esporta](../reference/tool-tabs/output.md).

## Sorgenti {/* #source */}

- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`Scene3DRenderNode.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Graphics3D/Scene3DRenderNode.cs) (3D content that cannot be rendered)
- [`MFEncodingExtension.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.MediaFoundation/Encoding/MFEncodingExtension.cs)
- [`EncoderOptionsEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.FFmpeg/PropertyEditors/EncoderOptionsEditor.cs)
- [`CodecPickerViewModel.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.FFmpeg/PropertyEditors/CodecPickerViewModel.cs)
- [`AudioEncoderSettings.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Media/Encoding/AudioEncoderSettings.cs)
