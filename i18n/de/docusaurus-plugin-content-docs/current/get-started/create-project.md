---
title: Ein Projekt erstellen
description: So erstellen und verwalten Sie Projekte in Beutl
sidebar_position: 2
---

Um ein Projekt zu erstellen, wählen Sie in der Menüleiste **Datei > Neu erstellen > Projekt…** oder klicken auf dem Startbildschirm auf **Neues Projekt erstellen**.

![Menü: Neues Projekt erstellen](_images/2.create-project/menu.png)

![Startbildschirm: Neues Projekt erstellen](_images/2.create-project/start.png)

Der Dialog **Neues Projekt erstellen** zeigt links die [Vorlagen](#templates) und rechts Name, Speicherort, Format und [Dock-Layout](#dock-layouts) des Projekts.

![Projektname und Speicherort](_images/2.create-project/name-location.png)

1. Wählen Sie eine Vorlage, um Größe, Bildrate, Abtastrate und Audiokanäle vorauszufüllen.
2. Geben Sie einen **Namen** und einen **Speicherort** für das Projekt ein. Die Vorschauzeile darunter zeigt den Ordnerpfad, der angelegt wird.
3. Passen Sie bei Bedarf **Größe**, **Bildrate**, **Abtastrate** oder **Audiokanäle** an. Mit der Schaltfläche neben den Größenfeldern vertauschen Sie Breite und Höhe.
4. Wählen Sie ein **Dock-Layout**.
5. Klicken Sie auf **[Neu erstellen]**, um das Projekt zu erstellen.

![Projektoptionen](_images/2.create-project/options.png)

Diese Einstellungen gelten für die erste Szene des Projekts. Jede Szene behält ihre eigene Bildrate, Abtastrate und ihre eigenen Audiokanäle, die Sie später in den [Szeneneinstellungen](../reference/tool-tabs/scene-settings.md) ändern können. Die Abtastrate bestimmt sowohl das Audio der Vorschau als auch die Standardeinstellung für neue Exporte. Für die Bildrate können Sie eine Voreinstellung wählen oder eine positive ganze Zahl bzw. einen Bruch (etwa `30000/1001`) eingeben.

**Audiokanäle** legen die Lautsprecherbelegung der Szene fest: **Mono**, **Stereo**, **5.1-Surround** oder **7.1-Surround**. Siehe [Mehrkanal-Audio](./multichannel-audio.md).

Ist Git installiert, aktivieren Sie unten im Dialog **Verlauf mit Git verfolgen**, um die Versionskontrolle bereits beim Erstellen des Projekts einzurichten. Siehe [Versionskontrolle](../reference/tool-tabs/version-control.md).

## Vorlagen {/* #templates */}

**Integriert** listet die mit Beutl gelieferten Vorlagen auf. Alle integrierten Vorlagen verwenden standardmäßig 44100 Hz und **Stereo**.

| Vorlage | Größe | Bildrate |
|---------|-------|----------|
| Querformat Full HD | 1920 × 1080 | 30 |
| Vertikaler Kurzclip | 1080 × 1920 | 30 |
| Quadratisch | 1080 × 1080 | 30 |
| 4K UHD | 3840 × 2160 | 30 |
| Gameplay 60 fps | 1920 × 1080 | 60 |
| Kino 21:9 | 2560 × 1080 | 24 |

Standardmäßig wählt der Dialog die Vorlage aus, die Sie zuletzt verwendet haben (bei der ersten Verwendung **Querformat Full HD**). Mit dem Feld **Suchen** filtern Sie Vorlagen, die alle eingegebenen Stichwörter enthalten; beim Abgleich werden Groß- und Kleinschreibung, Voll- und Halbbreite-Varianten sowie Hiragana/Katakana-Unterschiede ignoriert.

**Meine Vorlagen** listet Ihre eigenen Vorlagen auf. Um ein Projekt als Vorlage zu speichern, öffnen Sie es und wählen **Datei > Als Vorlage speichern**. Beutl speichert ein nach dem Projekt benanntes `.beutl`-Paket im Verzeichnis `project-templates` im Home-Ordner von Beutl (standardmäßig `~/.beutl`). Beim Erstellen eines Projekts aus einer eigenen Vorlage wird dieses Projekt unter dem neuen Namen dupliziert, daher werden Größe, Bildrate, Abtastrate und Audiokanäle schreibgeschützt angezeigt.

Über die Schaltfläche **⋯** an einer eigenen Vorlage können Sie sie umbenennen, in Ihrem Dateimanager anzeigen oder löschen. Das Löschen einer Vorlage entfernt sie sofort aus der Liste, und Sie können sie mit **Rückgängig** wiederherstellen, bis Sie den Dialog schließen oder eine andere Vorlage umbenennen bzw. löschen (dann wird die Datei endgültig entfernt).

## Dock-Layouts {/* #dock-layouts */}

Das **Dock-Layout** bestimmt, wie die Editor-Tabs angeordnet sind, wenn das neue Projekt geöffnet wird:

- **Querformat** und **Hochformat**: Standardlayouts, bei denen die [Projektliste](#project-list) geschlossen ist. Solange Sie nicht ausdrücklich eines wählen, wählt Beutl **Hochformat**, wenn die Höhe die Breite übersteigt, und sonst **Querformat**.
- **Agent**: Platziert den Agent-Tab links, stapelt die Vorschau über der Zeitleiste und öffnet die Projektliste neben dem Editor.
- **Gespeicherte Layouts**: Eigene Layouts, die im Tab [Dock-Layout](../reference/tool-tabs/dock-layout.md) gespeichert wurden, erscheinen unter ihren gespeicherten Namen. Ein in preview.18 oder neuer gespeichertes Layout öffnet oder schließt außerdem die Projektliste so, wie sie beim Speichern war.
- **Vorlage**: Erscheint und wird automatisch ausgewählt, wenn die gewählte Vorlage ein eigenes gespeichertes Layout enthält. Die Projektliste bleibt so, wie Sie sie zuletzt verwendet haben.

## Der Startbildschirm und zuletzt verwendete Projekte {/* #the-start-screen-and-recent-projects */}

Der Startbildschirm bietet **Neues Projekt erstellen**, **Projekt öffnen**, **Repository klonen** und **Tutorials**. Daneben listet **Projekte** Ihre zuletzt verwendeten Projekte auf (das neueste zuerst), entweder als Raster mit Vorschaubildern oder als Liste. Mit **Rasteransicht** und **Listenansicht** schalten Sie das Layout um; Beutl merkt sich Ihre Einstellung.

- Klicken Sie einmal auf ein Projekt (oder drücken Sie `Enter` bei einem ausgewählten Projekt), um es zu öffnen. Ein Rechtsklick öffnet das Kontextmenü, ohne das Projekt zu öffnen.
- Vorschaubilder zeigen das Bild, das beim letzten Schließen des Projekts zu sehen war (oder die Mitte der Elemente der Szene, falls an der Abspielposition nichts erschien). Projekte, die seit diesem Update noch nicht geschlossen wurden, zeigen einen Platzhalter. Die Vorschaubilder liegen im Ordner `.beutl/thumbnails` des Projekts.
- Wenn Sie bei Beutl angemeldet sind, zeigt die Liste auch Ihre Beutl-Repositories an. Projekte, die mit einem Beutl-Git-Remote verknüpft sind, tragen die Bezeichnung **Lokale Kopie**. Repositories, die noch nicht auf Ihrem Computer sind, erscheinen nach den lokalen Projekten mit der Bezeichnung **Cloud**, ihrer letzten Aktualisierungszeit und dem zuletzt gepushten Vorschaubild (oder einem Wolkensymbol, falls keines vorhanden ist). Ein Klick auf einen **Cloud**-Eintrag öffnet den Dialog **Repository klonen** mit vorausgewähltem Repository (siehe [Ein Repository klonen](../reference/tool-tabs/version-control.md#cloning-a-repository)).

Um andere Dateitypen zu öffnen, wählen Sie **Datei > Öffnen > Datei…**. Um einem geöffneten Projekt eine Szene hinzuzufügen, wählen Sie **Datei > Neu erstellen > Szene…** oder **Szene > Neu erstellen…** und geben Größe, Bildrate, Abtastrate und Audiokanäle an.

Ein Rechtsklick auf ein Projekt bietet **Öffnen**, **Umbenennen…**, **Im Finder öffnen** (unter Windows **Im Datei-Explorer öffnen**, unter Linux **Im Dateimanager öffnen**), **Entfernen** und **Vom Datenträger löschen…**.

- **Umbenennen…**: Benennt das Projekt um. Siehe [Projekte und Szenen umbenennen](#renaming).
- **Entfernen**: Entfernt das Projekt aus der Liste der zuletzt verwendeten Projekte, lässt seine Dateien aber auf dem Datenträger. Ist das Projekt gerade geladen, speichert Beutl zuerst seine Änderungen und schließt es.
- **Vom Datenträger löschen…**: Löscht das Projekt endgültig. Der Bestätigungsdialog zeigt an, ob Beutl den gesamten Projektordner oder nur die Projektdatei löscht (wenn sie in einem gemeinsam genutzten Verzeichnis liegt). Ist das Projekt geladen, wird es durch die Bestätigung geschlossen, und ungespeicherte Änderungen werden verworfen.
- **Remote-Repository löschen…** (bei **Cloud**-Repositories und **Lokale Kopie**-Projekten): Löscht das Repository bei Beutl, nachdem Sie seinen Namen bestätigt haben. Eine lokale Kopie bleibt auf Ihrem Computer unverändert erhalten.

Bei **Cloud**-Repositories enthält das Kontextmenü nur **Klonen…** und **Remote-Repository löschen…**.

## Projekte und Szenen umbenennen {/* #renaming */}

Um das geöffnete Projekt umzubenennen, wählen Sie **Datei > Projekt umbenennen…** oder klicken mit der rechten Maustaste auf den Projektnamen in der Titelleiste und wählen **Umbenennen…**. Mit **Umbenennen…** im Rechtsklickmenü des Startbildschirms und der [Projektliste](#project-list) benennen Sie jedes Projekt der Liste um, das sich auf Ihrem Computer befindet; **Cloud**-Repositories lassen sich dort nicht umbenennen.

Der Dialog zeigt den Pfad, den das Projekt erhalten wird. Liegt das Projekt in einem eigenen Ordner mit demselben Namen, etwa `MyProject/MyProject.bep`, werden der Ordner und die Projektdatei gemeinsam umbenannt; andernfalls nur die Projektdatei. Die Dateien daneben, etwa die [Palettendatei](./project-structure.md#palettes-file), das Vorschaubild des Startbildschirms und der Ansichtszustand, ziehen mit um, und die Listen der zuletzt verwendeten Projekte folgen. Ein geladenes Projekt wird gespeichert, geschlossen, umbenannt und wieder geöffnet. Das Umbenennen wird abgelehnt, solange ein Export, ein Speichervorgang oder ein Vorgang der Versionskontrolle die Dateien des Projekts verwendet.

Um eine Szene umzubenennen, wählen Sie **Szene > Szene umbenennen…** oder klicken in der Titelleiste auf den Namen der Szene und dann auf die Schaltfläche **Umbenennen** neben der Szene. Ebenso wird eine Szene in einem eigenen Ordner zusammen mit ihrem Ordner umbenannt, sonst nur ihre Szenendatei. Die Projektdatei wird so aktualisiert, dass sie auf die umbenannte Szene verweist.

## Zwischen Projekten wechseln {/* #project-list */}

Wenn Sie ein anderes Projekt öffnen oder erstellen, bleibt das aktuelle geöffnet. Es bleibt im Hintergrund geladen, wobei seine Tabs, ungespeicherte Änderungen und der Rückgängig-Verlauf erhalten bleiben. Ein im Agent-Tab laufender Durchgang läuft ebenfalls weiter, während sein Projekt im Hintergrund ist. Er endet, wenn Sie das Projekt schließen, in einem anderen Fenster öffnen oder umbenennen, und der Thread nennt den Grund.

Die Seitenleiste **Projekte** spiegelt die Projektliste des Startbildschirms. Sie schalten sie mit der Schaltfläche **Projektliste ausklappen** / **Projektliste einklappen** in der Titelleiste um und wechseln per Klick auf ein beliebiges Projekt dorthin (nicht geladene Projekte erscheinen abgedunkelt). Die Seitenleiste erscheint nicht neben dem Startbildschirm, und in Fenstern, die schmaler als 1024 Pixel sind, bleibt sie verborgen, bis sie über die Titelleiste als Überlagerung geöffnet wird.

Ziehen Sie den rechten Rand der Seitenleiste, um ihre Breite zwischen 180 und 512 Pixeln anzupassen. Neben dem Editor stoppt sie dort, wo der Editor schmaler als 768 Pixel würde. Wenn Sie den Rand unter 90 Pixel ziehen, schließt sich die Seitenleiste, und die Schaltfläche der Titelleiste öffnet sie wieder mit ihrer früheren Breite. Die Breite gilt für alle Projekte und wird nicht zwischen Computern synchronisiert. Auch ein [Dock-Layout](../reference/tool-tabs/dock-layout.md) kann die Seitenleiste öffnen oder schließen.

Ein Rechtsklick auf ein Projekt in der Seitenleiste bietet **Öffnen**, **Projekt schließen**, **Umbenennen…**, **Im Finder öffnen** (unter Windows **Im Datei-Explorer öffnen**, unter Linux **Im Dateimanager öffnen**), **Pfad kopieren**, **Aus Liste entfernen**, **Vom Datenträger löschen…** und (für Beutl-Repositories) **Remote-Repository löschen…**. **Projekt schließen** entlädt das Projekt aus dem Arbeitsspeicher, lässt es aber in der Liste. Ist in den [Editor-Einstellungen](../settings/editor.md) **Inaktive Projekte entladen** aktiviert, speichert und entlädt Beutl Hintergrundprojekte nach einer Zeit der Inaktivität außerdem automatisch.

## In mehreren Fenstern arbeiten {/* #windows */}

Ein Beutl kann mehrere Fenster haben, jedes mit eigenem Projekt, nebeneinander.

- **Neues Fenster**: **Datei > Neues Fenster** (auch in der Befehlspalette) öffnet neben dem aktuellen ein Fenster mit dem Startbildschirm. Es hat keine Standardtaste; weisen Sie ihm in der Tastenbelegung eine zu.
- **In neuem Fenster öffnen**: Klicken Sie in der Seitenleiste mit der rechten Maustaste auf ein Projekt und wählen Sie **In neuem Fenster öffnen**. Zeigt bereits ein anderes Fenster das Projekt, wird dieses Fenster in den Vordergrund gebracht. Ein Projekt dieses Fensters wird hier zuerst gespeichert und geschlossen und dann in einem neuen Fenster daneben geöffnet. Der Eintrag ist für ein noch nicht geklontes Repository ausgeblendet, und der Startbildschirm hat keine Seitenleiste.
- **Beutl erneut starten**: Wenn Sie Beutl starten, während es läuft, öffnet sich ein Fenster in der laufenden Beutl-Instanz statt in einem zweiten Prozess, und eine beim Start übergebene `.bep`-Datei wird in einem Fenster geöffnet. Das gilt für denselben Benutzer, dasselbe Beutl-Home und denselben Installationsordner; ein Entwicklungs-Build oder ein anderes `BEUTL_HOME` bleibt ein eigener Prozess. Unter macOS aktiviert ein erneutes Öffnen der App die laufende, doch wenn Sie die ausführbare Datei direkt aus einem Terminal starten, wird das übersprungen und ein eigener Prozess gestartet.
- **Fenster schließen**: **Datei > Fenster schließen** schließt das Fenster, in dem es verwendet wird, und das Schließen des letzten Fensters beendet Beutl, auch unter macOS. Unter Windows und Linux gilt dafür `Alt + F4`, unter macOS gibt es keine Standardtaste. **Beenden** beendet Beutl mit allen Fenstern und behält unter macOS `Cmd + Q`. Vor preview.19 gehörte `Alt + F4` unter Windows und Linux zu **Beenden**; eine Taste, die Sie **Beenden** selbst zugewiesen haben, bleibt erhalten. Laufen Exporte und wird eines von mehreren Fenstern geschlossen, lautet die Frage **Export abbrechen und Fenster schließen?** mit der Schaltfläche **Abbrechen und schließen**.
- **Szenen im eigenen Fenster**: **Szene > In eigenem Fenster öffnen** oder die Schaltfläche in einer Zeile der Szenenliste in der Titelleiste zeigt eine weitere Szene desselben Projekts in einem eigenen Fenster neben dem Hauptfenster, sodass Sie beide gleichzeitig bearbeiten können. Das Hauptfenster kehrt zu der Szene zurück, die es zuvor zeigte, und der Befehl ist für die letzte Szene des Hauptfensters nicht verfügbar. Wenn Sie die Szene in der Szenenliste auswählen, `Ctrl + Tab` drücken oder einem Link zur Szene folgen, kommt ihr Fenster in den Vordergrund. Schließen Sie dieses Fenster, wird die Szene mit demselben Editor und Rückgängig-Verlauf wieder im Hauptfenster angezeigt. Wechselt das Hauptfenster zu einem anderen Projekt, werden die Szenenfenster ausgeblendet, und beim Zurückwechseln erscheinen sie wieder; wird die Szene entfernt oder das Projekt geschlossen, schließt sich das Fenster. Auch dieser Befehl hat keine Standardtaste.
- **Fenster kommen zurück**: Beutl merkt sich im Ansichtszustand des Projekts (im Ordner `.beutl`), welche Szenen Fenster hatten und wo, und öffnet sie erneut, wenn Sie das Projekt öffnen. Nach einem Absturz bietet die Wiederherstellungsabfrage ein Kontrollkästchen für das Projekt jedes Fensters an, und jedes kommt in einem eigenen Fenster zurück; die Szenenfenster kehren so zurück, wie das Projekt sie zuletzt geschlossen hat, weil ein Absturz sie nicht speichert.

## Quelle {/* #source */}

- [`EditorHostFallback.axaml`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Views/EditorHostFallback.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Views/EditorHostFallback.axaml.cs)
- [`ProjectThumbnailService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/ProjectThumbnailService.cs)
- [`MainViewExtension.cs`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl/Services/PrimitiveImpls/MainViewExtension.cs) / [`WindowCommands.Menu.cs`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl/ViewModels/WindowCommands.Menu.cs) / [`Strings.resx`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl.Language/Strings.resx) (windows)
- [`ProjectDiskDeletion.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl/Services/ProjectDiskDeletion.cs) / [`ProjectListViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/ProjectListViewModel.cs) (removing and deleting a loaded project)
- [`ProjectListView.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Views/ProjectListView.axaml) (the **Projects** list in the sidebar)
- [`MainViewModel.Menu.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/MainViewModel.Menu.cs) (the **File** menu)
- [`CreateNewProject.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Views/Dialogs/CreateNewProject.axaml) / [`CreateNewProjectViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/CreateNewProjectViewModel.cs)
- [`ProjectTemplateItem.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/ProjectTemplateItem.cs) / [`ProjectTemplateLibrary.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Services/ProjectTemplateLibrary.cs) (templates)
- [`BuiltInDockLayout.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/DockLayoutTab/BuiltInDockLayout.cs) (dock layouts)
- [`EditViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/EditViewModel.cs)
- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`ProjectDiskRename.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/ProjectDiskRename.cs) / [`SceneDiskRename.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/SceneDiskRename.cs) / [`WindowCommands.Menu.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/WindowCommands.Menu.cs) (renaming)
- [`ProjectListViewModel.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/ProjectListViewModel.cs) (the sidebar's width) / [`BuiltInDockLayout.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/DockLayoutTab/BuiltInDockLayout.cs) (layouts and the project list)
- [`EditorHostFallback.Repositories.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl/Views/EditorHostFallback.Repositories.cs) / [`RecentProjectItem.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/RecentProjectItem.cs) (Beutl repositories on the start screen)
