---
title: Elemente bearbeiten
description: 'So fügen Sie Elementen Effekte und Transformationen hinzu, passen das Timing an, teilen Elemente und stellen beschädigte Elemente wieder her'
sidebar_position: 5
---

Diese Seite erklärt, wie Sie Elemente auf der Zeitleiste bearbeiten: Effekte und Transformationen hinzufügen, das Timing anpassen, Elemente teilen und umbenennen sowie fehlende oder beschädigte Daten wiederherstellen.

## Vorkenntnisse {/* #prerequisite-knowledge */}

Auf dieser Seite wird der Begriff **Drawable** (Zeichenobjekt) verwendet. Details finden Sie unter [Rendering-Prozess](../advanced/rendering-process.md).

![Szeneneditor mit einem ausgewählten Rechteck](./_images/editor-overview.png)

## Effekte hinzufügen {/* #adding-effects */}

Wählen Sie zuerst das gewünschte Element auf der Zeitleiste aus, damit seine Eigenschaften rechts im Eigenschafteneditor angezeigt werden.

Um einem Drawable direkt einen Effekt hinzuzufügen, klicken Sie bei **Filtereffekte** auf die Schaltfläche `+` und wählen den gewünschten Effekt aus.

<video controls muted playsInline title="" src="_images/5.edit-element/add-effect-in-property-editor.mp4" />

Sie können einen Effekt auch aus der Bibliothek per Drag-and-drop auf **Filtereffekte** ziehen.

<video controls muted playsInline title="" src="_images/5.edit-element/add-effect-via-library.mp4" />

## Transformation {/* #transform */}

Mit Transformationen verschieben, drehen, skalieren oder verzerren Sie ein Objekt.

Um einem Drawable direkt eine Transformation hinzuzufügen, klicken Sie bei **Transformation** auf die Schaltfläche `+` und wählen den Transformationstyp aus.

Jedes neue Objekt enthält bereits die Transformationen **Verschiebung**, **Rotation** und **Skalierung**, sodass Sie Position, Drehung und Größe sofort anpassen können. Ein Klick auf `+` hängt immer eine weitere Transformation an, statt vorhandene zu ersetzen. Siehe [Transformationen und Effekte](../reference/tool-tabs/element-property.md#transforms-and-effects).

### Transformationen in der Vorschau bearbeiten {/* #editing-transforms-on-the-preview */}

Ist das Werkzeug **Verschieben** der Vorschau aktiv und die Wiedergabe angehalten, zeigt Beutl Transformationsgriffe um das ausgewählte Objekt an, mit denen Sie es direkt auf dem Bildschirm anpassen können:

- Ziehen Sie die **Mitte**, um es zu verschieben (fügt eine Transformation `Translate` hinzu oder aktualisiert sie).
- Ziehen Sie einen **Eck- oder Kantengriff**, um die Größe zu ändern (fügt eine Transformation `Scale` hinzu oder aktualisiert sie).
- Ziehen Sie den **Drehgriff** knapp außerhalb einer Ecke, um es zu drehen (fügt eine Transformation `Rotation` hinzu oder aktualisiert sie).

Beim Ziehen eines Griffs wird die passende Transformation automatisch hinzugefügt, falls das Objekt sie noch nicht hat. Transformationen innerhalb eines Filtereffekts lassen sich nicht in der Vorschau bearbeiten. Die Griffe erscheinen auch in der [HDR-Vorschau](../settings/preview.md#hdr-preview). Auf einem macOS-Trackpad gibt das Einrasten der Drehung mit `Shift` ein [haptisches Feedback](../reference/tool-tabs/timeline.md#trackpad-haptic-feedback).

<video controls muted playsInline title="" src="_images/5.edit-element/add-transform.mp4" />

## Referenzziele auswählen {/* #reference-targets */}

Eigenschaften, die auf eine vorhandene Szene, ein Drawable, einen Effekt, eine Transformation oder einen Pinsel verweisen, zeigen eine Zielauswahl an. Klicken Sie auf das Zielfeld und wählen Sie ein kompatibles Objekt aus der Liste, oder klicken Sie erneut auf das Feld, um die Liste ohne Änderung zu schließen. Szenenreferenzen listen jede Szene des Projekts auf, auch die gerade bearbeitete; eine Szene, die sich selbst zeigt, zeichnet [eine Kopie von sich selbst](../reference/library/references/scene-reference-video.md#referenced-scene-referencedscene). Objektreferenzen listen kompatible Ziele innerhalb der aktuellen Szene auf, wobei Ziele, die einen Zirkelbezug verursachen würden, automatisch ausgeschlossen werden.

Das Feld zeigt den Namen des referenzierten Ziels an. Um die Referenz zu entfernen, öffnen Sie das Menü mit den drei Punkten und wählen **Referenz löschen**. Wenn Sie ein Ziel auswählen, wird eine Verknüpfung zum vorhandenen Objekt hergestellt, statt es zu kopieren.

## Einheiten von Eigenschaften und Zeitfelder {/* #property-units-and-time-fields */}

Definiert eine Eigenschaft eine Einheit, zeigt ihre Beschriftung **(%)** für Prozentwerte, **(°)** für Grad oder **(×)** für Verhältnisse an. Diese Einheiten erscheinen auch in den Port-Editoren von Knoten (die 2D-Skalierung verwendet zum Beispiel Prozent, die 3D-Skalierung Verhältnisse).

Zeiteigenschaften zeigen weiterhin formatierte Zeitangaben wie `00:00:01.500` an und akzeptieren sie. Auch wenn preview.9 die Medienzeit intern als ganzzahlige Flick-Werte speichert, müssen Sie in diesen Feldern keine Flick-Werte eingeben.

## Elementzeit bearbeiten {/* #editing-element-time */}

Ziehen Sie ein Element oder seine Kanten auf der Zeitleiste, um Startzeit und Dauer zu ändern.

Beim Ziehen rasten Elemente automatisch an den Kanten anderer Elemente, an der Abspielposition, an Markern, an Anfang und Ende der Szene sowie an den Rasterlinien des BPM-Rasters ein, sofern kein näheres Einrastziel in der Nähe ist. Das Einrasten schalten Sie mit der Schaltfläche **Einrasten** oberhalb der Ebenenköpfe oder über **Einrasten** im Rechtsklickmenü des leeren Bereichs der Zeitleiste um. Halten Sie beim Ziehen `Alt` gedrückt, um das Einrasten vorübergehend zu deaktivieren; wenn Sie `Alt` gedrückt halten, während Sie den Körper eines Elements ziehen, wird dieses außerdem dupliziert. Siehe [Platzieren, Verschieben und Größe ändern](../reference/tool-tabs/timeline.md#placing-moving-and-resizing).

<video controls muted playsInline title="" src="_images/5.edit-element/move-element.mp4" />

## Elemente teilen {/* #splitting-elements */}

Um ein Element zu teilen, klicken Sie es auf der Zeitleiste mit der rechten Maustaste an und wählen im Kontextmenü „Teilen“. Alternativ drücken Sie `Ctrl + K` (`Cmd + K` unter macOS), um das ausgewählte Element am aktuellen Frame zu teilen.

![Teilen von Elementen](_images/5.edit-element/split-element.webp)

Um ein Audioelement automatisch an stillen Stellen zu teilen, klicken Sie es mit der rechten Maustaste an und wählen **Automatisch bei Stille teilen…**. Siehe [Automatisch bei Stille teilen](../reference/tool-tabs/silence-split.md).

## Elemente umbenennen {/* #renaming-elements */}

Name und Farbe eines Elements können Sie über sein Rechtsklickmenü ändern.

Um ein Element schnell umzubenennen, drücken Sie `F2` (unter macOS `Enter`) oder doppelklicken auf seinen Körper. Beachten Sie, dass ein Doppelklick auf einen Übergang oder auf eine gemeinsame Grenze benachbarter Elemente stattdessen eine [Übergangsoperation](../reference/tool-tabs/transition.md) ausführt.

## Fehlende Medien neu verknüpfen {/* #relinking-missing-media */}

Wurde eine Quelldatei verschoben oder kann nicht gefunden werden, klicken Sie in der Benachrichtigung über fehlende Medien auf **Reparaturwerkzeug öffnen**. Im Tab [Fehlende Medien neu verknüpfen](../reference/tool-tabs/missing-media.md) können Sie Ersatzdateien auswählen, vorgeschlagene Zuordnungen für weitere fehlende Dateien prüfen und die Korrekturen anwenden.

## Beschädigte Elemente wiederherstellen {/* #recovering-damaged-elements */}

Sind die Daten eines Elements beschädigt oder erfordern sie eine fehlende Erweiterung, erscheinen alle unlesbaren Teile als Platzhalterelemente oder -objekte. Kann Beutl die nicht erkannten Daten sicher bewahren, bleibt das Element bearbeitbar und behält diese Daten beim Speichern, einschließlich unterstützter gemeinsamer Eigenschaften auf Platzhaltern.

Würde das Speichern den Verlust geladener Daten riskieren, schützt Beutl die Originaldatei, indem es das Element schreibgeschützt macht und nur das Entfernen oder Ersetzen der unlesbaren Inhalte zulässt. Stellen Sie die fehlende Erweiterung oder die beschädigte Datei wieder her und öffnen Sie das Projekt erneut, oder reparieren Sie den betroffenen Inhalt; der Rest der Szene bleibt bearbeitbar.

## Quelle {/* #source */}

- [`SceneRecovery.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/SceneRecovery.cs)
- [`ReferencePropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/PropertyEditors/ViewModels/ReferencePropertyEditorViewModel.cs)
- [`ReferencePropertyEditor.axaml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/PropertyEditors/Views/ReferencePropertyEditor.axaml)
- [`PropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel.cs)
- [`MediaTimeEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Controls/PropertyEditors/MediaTimeEditor.cs)
- [`TimelineTabExtension.Commands.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/TimelineTab/TimelineTabExtension.Commands.cs)
- [`SceneRecovery.ElementRestore.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/SceneRecovery.ElementRestore.cs)
- [`Element.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/Element.cs)
- [`MediaTimeJsonConverter.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Core/JsonConverters/MediaTimeJsonConverter.cs)
- [`SnapHelper.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/Helpers/SnapHelper.cs) (snap targets)
