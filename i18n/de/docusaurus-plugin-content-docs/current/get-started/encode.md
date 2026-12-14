---
title: Video exportieren
description: So exportieren Sie ein Beutl-Projekt in eine Videodatei
sidebar_position: 7
---

:::note
In Arbeit
:::

Diese Seite erklärt, wie Sie ein in Beutl erstelltes Projekt in eine Videodatei exportieren.

1. Wählen Sie **Ansicht > Werkzeuge > Export**, um den Tab „Export“ zu öffnen.
2. Wählen Sie den Zieldateipfad.
3. Wählen Sie einen Encoder und passen Sie bei Bedarf die detaillierten Einstellungen an.
4. Klicken Sie auf die Schaltfläche **Export**, um den Export zu starten.

Während des Exports können Sie weiterarbeiten. Der Tab „Export“ zeigt Fortschritt, verstrichene und verbleibende Zeit, Bildanzahl und Ausgabegröße an, und die Schaltfläche **Export** wechselt bis zum Abschluss des Exports zu **Abbrechen**. Siehe [Export](../reference/tool-tabs/output.md#progress).

Ein laufender Export erscheint außerdem im **Status** der Titelleiste, wo Sie ihn beenden können, und läuft weiter, wenn Sie seinen Tab oder die Szene schließen. Beutl fragt nach, bevor es sich beendet, solange ein Export läuft. Siehe [Exporte in der Titelleiste verfolgen](../reference/tool-tabs/output.md#title-bar).

Enthält eine Szene 3D-Inhalte, die nicht gerendert werden können – etwa weil Vulkan nicht verfügbar ist oder eine 3D-Szene einen größeren Puffer benötigt, als die GPU unterstützt –, bricht der Export mit einer Fehlermeldung ab, die die Ursache erklärt, statt Bilder ohne die 3D-Inhalte zu schreiben.

Neue Encoder-Einstellungen übernehmen die Bildrate, die Audio-Abtastrate und die Audiokanäle der Szene. 5.1- und 7.1-Szenen [exportieren daher standardmäßig ihre Surround-Kanäle](./multichannel-audio.md#export-it). FFmpeg bietet eine durchsuchbare Codec-Auswahl und codecspezifische Optionseditoren, und unter Windows wird zusätzlich die Kodierung über Media Foundation unterstützt. Alle Optionen und Voreinstellungen finden Sie unter [Export](../reference/tool-tabs/output.md).

## Quelle {/* #source */}

- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`Scene3DRenderNode.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Graphics3D/Scene3DRenderNode.cs) (3D-Inhalte, die nicht gerendert werden können)
- [`MFEncodingExtension.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.MediaFoundation/Encoding/MFEncodingExtension.cs)
- [`EncoderOptionsEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.FFmpeg/PropertyEditors/EncoderOptionsEditor.cs)
- [`CodecPickerViewModel.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.FFmpeg/PropertyEditors/CodecPickerViewModel.cs)
- [`AudioEncoderSettings.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Media/Encoding/AudioEncoderSettings.cs)
