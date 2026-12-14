---
title: Projektstruktur
description: Erläuterung der Dateien, die in einem Beutl-Projekt erzeugt werden
sidebar_position: 3
---

Wenn Sie ein Projekt mit dem Namen `MyProject` erstellen, legt Beutl diese Verzeichnisstruktur an:

```text
MyProject/
├── MyProject.bep
└── MyProject/
    └── MyProject.scene
```

Projekt-, Szenen- und Elementdaten liegen als JSON vor. Medien und Git-Metadaten haben ihre eigenen Formate.

## `MyProject.bep` {/* #myprojectbep */}

Die Projektdatei hält fest, welche Szenen zum Projekt gehören.

## `MyProject.palettes.json` {/* #palettes-file */}

Die [Farbpaletten](../reference/tool-tabs/element-property.md#picking-colors-and-palettes) des Projekts, also die mit **In diesem Projekt speichern** gesicherten, liegen in dieser Datei neben der Projektdatei und nicht in ihr, da die Projektdatei nur enthält, was das Projekt rendert. Beutl legt die Datei an, wenn die erste solche Palette gespeichert wird, und entfernt sie mit der letzten.

## `MyProject.scene` {/* #myprojectscene */}

Die Szenendatei speichert Szenengröße, Bildrate, Abtastrate, [Lautsprecherbelegung](./multichannel-audio.md), Zeitangaben, Master-Lautstärke und die Elemente auf der Zeitleiste der Szene. Jede Szene eines Projekts hat ihre eigene Bildrate, Abtastrate und Lautsprecherbelegung.

## `*.belm` {/* #belm */}

Jede Elementdatei speichert die Position auf der Zeitleiste, die Dauer, die Ebene, den Namen sowie die Einstellungen für Zeichnung, Ton und Effekte.

## `.beutl` {/* #beutl */}

Hier legt Beutl lokalen UI-Zustand ab, darunter die Anordnung der Dock-Bereiche und den Ansichtszustand des Editors, sowie in `.beutl/thumbnails` das Vorschaubild, das der Startbildschirm für das Projekt anzeigt.

Beim Schließen eines Projekts hält Beutl in `.beutl/view-state/<Projektdateiname>.config` fest, welche Szene ausgewählt war, und öffnet das Projekt beim nächsten Mal mit dieser Szene. Gibt es keinen solchen Eintrag oder enthält das Projekt die Szene nicht mehr, öffnet sich das Projekt mit seiner letzten Szene. Der Eintrag wird nur beim Schließen des Projekts geschrieben; nach einem Absturz öffnet sich das Projekt daher mit der Szene vom letzten sauberen Schließen.

## Git-Dateien {/* #git-files */}

Ist die [Versionskontrolle](../reference/tool-tabs/version-control.md) aktiviert, verwendet das Projekt ein Standard-Git-Repository. Ein für das Projekt angelegtes Repository hat ein Verzeichnis `.git`; ein Projekt innerhalb eines bestehenden Repositorys kann dieses umgebende Repository verwenden.

Der lokale UI-Zustand in `.beutl` ist vom Projektverlauf ausgeschlossen. Wie Sie Versionen aufzeichnen und wiederherstellen, steht unter [Versionskontrolle](../reference/tool-tabs/version-control.md).

## Außerhalb von Beutl geänderte Dateien {/* #changed-on-disk */}

Ein anderes Programm, etwa Git, ein Synchronisierungswerkzeug oder die eigenen Werkzeuge eines KI-Agenten, kann eine Szenendatei oder Elementdateien umschreiben, während das Projekt geöffnet ist. Beutl prüft das, wenn das Projekt wieder angezeigt wird und vor jedem Speichern, auch beim automatischen Speichern.

- Wird das Projekt wieder angezeigt und hat die Szene keine ungespeicherten Änderungen, liest Beutl die Dateien erneut ein und weist darauf hin. Dies können Sie in einem Schritt rückgängig machen.
- Hat die Szene ungespeicherte Änderungen, lassen sich die Dateien nicht lesen oder betrifft die Änderung ein gesperrtes Element, bietet die Warnung **Auf dem Datenträger geändert** die Optionen **Erneut lesen** und **Überschreiben** an. Dieselbe Warnung erscheint anstelle eines Speichervorgangs, der die andere Änderung überschreiben würde.

Die Projektdatei (`.bep`) einschließlich ihrer Szenenliste wird nicht erneut gelesen.

## Versionskompatibilität {/* #version-compatibility */}

**In 2.0.0-preview.17 oder neuer gespeicherte Projekte erfordern 2.0.0-preview.17 oder neuer.** Wenn Sie ein Projekt in preview.16 oder älter öffnen müssen, sichern Sie vor dem Upgrade den gesamten Projektordner.

- **preview.20 (Minimum: 2.0.0-preview.17)**: Die Mindestversion hat sich nicht geändert, daher lassen sich in preview.20 gespeicherte Projekte weiterhin in preview.17 öffnen. Versionen vor preview.20 ignorieren die **Umrissquelle** der [Extrusion](../reference/library/3d-objects/extrusion.md) und extrudieren nur Formen und Text.
- **preview.18 (Minimum: 2.0.0-preview.17)**: Die Mindestversion hat sich nicht geändert, daher öffnet preview.17 in preview.18 gespeicherte Projekte. Es ignoriert die neuen Abschrägungs- und 2D-Zeichnungseinstellungen einer [Extrusion](../reference/library/3d-objects/extrusion.md) und kann keine Szene zeichnen, die [sich selbst zeigt](../reference/library/references/scene-reference-video.md#referenced-scene-referencedscene).
- **preview.17 (Minimum: 2.0.0-preview.17)**: Bildrate, Abtastrate und Lautsprecherbelegung wurden von der Projektebene in die einzelnen Szenen verlegt. Die Mindestversion wurde angehoben, weil preview.16 und älter diese Werte aus der Projektdatei lesen und sonst alle Szenen mit 30 fps, 44,1 kHz und Stereo abspielen würden. Öffnet preview.17 ein älteres Projekt, übernehmen Szenen ohne eigene Einstellungen die Werte des Projekts, und das erste Speichern aktualisiert die Versionsfelder der Projektdatei.
- **preview.16 (Minimum: 2.0.0-preview.15)**: Ausdrücke auf getrennten Komponenten können jetzt auf `Value` und `ValueAtTime` verweisen, was preview.14 und älter beim Speichern verwerfen würden. Siehe [Getrennte Komponenten](./keyframe.md#separate-components).
- **preview.11 – preview.15 (Minimum: 2.0.0-preview.11)**: Verbundene Eigenschaftszeilen (etwa Verschiebung X und Y) speichern ihren Ausdruck in einem neuen Format, das ältere Versionen beim Speichern verlieren würden. Projekt-, Szenen- und Elementdateien halten die erforderliche Mindestversion fest, damit ältere Builds sie nicht öffnen, selbst wenn kein verbundener Ausdruck verwendet wird. Siehe [In einer Zeile angezeigte Werte](./keyframe.md#joined-rows).
- **preview.10**: Die Zeichenreihenfolge des Effekts [Umriss](../reference/library/filter-effects/stroke.md) wurde von `Style` zur **Konturreihenfolge** des Stifts verlegt. Gespeicherte `Style`-Werte werden beim Laden umgewandelt, ältere Versionen ignorieren die neue Einstellung jedoch und zeichnen Konturen über dem Inhalt. Da die **Konturreihenfolge** nicht animierbar ist, werden animierte `Style`-Eigenschaften mit ihrem Basiswert geladen.
- **preview.9**: Zeiten der Zeitleiste und der Medien werden intern als ganzzahlige Flick-Werte gespeichert (ältere Zeitzeichenfolgen werden beim Laden umgewandelt, während der Editor weiterhin lesbare Zeiten anzeigt). Von preview.9 bis preview.16 wurden Bildrate und Abtastrate als Projekteinstellungen gespeichert, wobei gebrochene Bildraten als rationale Zahlen erhalten blieben.

## Verwandte Dokumente {/* #related-documents */}

- [Ein Projekt erstellen](./create-project.md)
- [Versionskontrolle](../reference/tool-tabs/version-control.md)
- [Beschädigte Elemente wiederherstellen](./edit-element.md#recovering-damaged-elements)

## Quelle {/* #source */}

- [`ProjectService.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl/Services/ProjectService.cs)
- [`Project.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Core/Project.cs)
- [`Scene.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.ProjectSystem/ProjectSystem/Scene.cs)
- [`Element.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.ProjectSystem/ProjectSystem/Element.cs)
- [`EditorConstants.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Editor/EditorConstants.cs)
- [`GitCliVersionControlService.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Editor/VersionControl/GitCliVersionControlService.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Core/Serialization/FileFormat.cs)
- [`ProjectViewState.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Services/ProjectViewState.cs)
- [`ComponentExpression.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Engine/Engine/Expressions/ComponentExpression.cs)
- [`ProjectColorPaletteFile.cs`](https://github.com/b-editor/beutl/blob/48658e4918efab9d95204015c41a36864ca60dbc/src/Beutl.Core/ProjectColorPaletteFile.cs) / [`ProjectColorPaletteHost.cs`](https://github.com/b-editor/beutl/blob/48658e4918efab9d95204015c41a36864ca60dbc/src/Beutl/Services/ProjectColorPaletteHost.cs) / [`ProjectThumbnailService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/ProjectThumbnailService.cs)
- [`MediaTimeJsonConverter.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Core/JsonConverters/MediaTimeJsonConverter.cs)
- [`StrokeEffect.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Graphics/FilterEffects/StrokeEffect.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Core/Serialization/FileFormat.cs)
- [`EditViewModel.DiskChanges.cs`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/src/Beutl/ViewModels/EditViewModel.DiskChanges.cs)
