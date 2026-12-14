---
title: Materialien und Vorlagen
description: Installieren und verwalten Sie Materialien, Objektvorlagen und Erweiterungen aus dem Paket-Store.
sidebar_position: 10
---

Der Paket-Store verteilt **Erweiterungen**, **Materialien** und **Vorlagen**. Ein einzelnes Paket kann sowohl Materialien als auch Vorlagen enthalten.

## Ein Paket installieren {/* #install-a-package */}

1. Öffnen Sie über **Ansicht → Erweiterungen** in der Menüleiste das Fenster **Erweiterungen** (es ersetzt das entfernte Menü **Werkzeuge**).
2. Wählen Sie auf der Seite **Start** oben den Tab **Erweiterungen**, **Materialien** oder **Vorlagen**.
3. Klicken Sie auf eine Paketkarte, um die Detailseite zu öffnen.
4. Wählen Sie unter den Schaltflächen der Kopfzeile in der Versionsauswahl ein Release aus und klicken Sie auf **Installieren**.

Die Detailseite ist einspaltig aufgebaut: Oben steht eine Kopfzeile mit den Schaltflächen zum Installieren, Aktualisieren und Deinstallieren sowie der Versionsauswahl. Darunter folgen Screenshots (falls vorhanden), die Beschreibung, die Versionshinweise der ausgewählten Version und eine **Info**-Liste mit Name, Versionen, Website und Tags. Bei installierten Paketen gibt es außerdem Schaltflächen zum Aktualisieren und Deinstallieren.

Die Ansicht **Bibliothek** ordnet Ihre installierten Elemente in den Tabs **Pakete** und **Lokale Pakete** an; in der Tab-Leiste finden Sie **Auf Updates prüfen**.

Zum Suchen nach Namen verwenden Sie das Suchfeld oben rechts im Fenster. Mit **`Ctrl + F`** (**`Cmd + F`** unter macOS) setzen Sie den Fokus auf das Suchfeld und markieren dessen Text, ohne Ihre aktuelle Seite zu verlassen, bis Sie eine Suche abschicken.

## Die installierten Dateien verwenden {/* #use-the-installed-files */}

Öffnen Sie den Tab [Dateien](../reference/tool-tabs/file-browser.md) und wählen Sie den angehefteten Ordner **Materialien** oder **Vorlagen**. Installierte Materialien und Objektvorlagen sind nach Paketen gruppiert: Jedes Paket hat einen eigenen Ordner, den der Tab „Dateien“ unter dem vom Store vergebenen Paketnamen in der Sprache der App anzeigt. Auf dem Datenträger behält der Ordner die Paket-ID; diese zeigt der Tab ebenfalls an, bis Beutl den Namen des Pakets vom Store erfahren hat. Auch die Vorlagenmenüs, etwa [Aus Vorlage hinzufügen](../reference/tool-tabs/timeline.md#saving-clips-as-a-template) auf der Zeitleiste, gruppieren Vorlagen nach diesen Ordnern.

Ziehen Sie beliebige unterstützte Mediendateien oder Objektvorlagen direkt auf die Zeitleiste. Für Objektvorlagen können im Dateibrowser Vorschaubilder angezeigt werden.

## Geplante Änderungen {/* #scheduled-changes */}

Manche Installations-, Aktualisierungs- oder Deinstallationsvorgänge lassen sich nicht abschließen, solange Beutl läuft, und werden für das Beenden der Anwendung vorgemerkt. Solange Änderungen vorgemerkt sind, erscheint in der Zeile des Pakets in der **Bibliothek** sowie auf seiner Detailseite oberhalb von **Abbrechen** die Schaltfläche **Neu starten**.

- Ein Klick auf **Neu starten** speichert Ihre Arbeit und schließt Beutl, genau wie **Beenden**. Die Paketwerkzeuge wenden dann alle vorgemerkten Änderungen an und bereinigen nicht mehr benötigte Pakete automatisch (sie halten nur an, wenn ein Paket die Annahme einer Lizenz verlangt). Zum Schluss erscheinen **Beutl starten** und **Schließen**.
- Wenn Sie Beutl normal schließen, öffnen sich die Paketwerkzeuge und warten, bis Sie auf **Start** klicken.

Vorgemerkte Änderungen bleiben über Sitzungen hinweg erhalten. Um eine geplante Änderung abzubrechen, wählen Sie **Abbrechen** im Menü **…** der Zeile oder auf der Detailseite des Pakets.

## Erweiterungen aktualisieren {/* #updating-extensions */}

Aus dem Store installierte Erweiterungen werden standardmäßig automatisch aktualisiert: Beutl lädt Updates im Hintergrund herunter und wendet sie beim nächsten Start an, bevor ein Projekt geöffnet wird. Wenn Sie nur benachrichtigt werden oder Erweiterungen nur zusammen mit Beutl-Updates aktualisieren möchten, passen Sie unter **Einstellungen → Erweiterungen** den [Zeitpunkt der Updates](../settings/extension.md#update-timing) an.

Update-Benachrichtigungen beziehen sich auf das neueste Release, das mit Ihrer Beutl-Version kompatibel ist, und die Detailseite wählt zunächst dieses Release aus. Die Schaltfläche **Aktualisieren** auf der Detailseite aktualisiert dagegen auf das kompatible Release, das Sie auswählen. Für Pakete, deren neuere Releases nur andere Beutl-Versionen ansprechen, wird kein Update angezeigt.

## Kompatibilität von Erweiterungen {/* #extension-compatibility */}

Erweiterungen, die von APIs abhängen, die in Ihrer installierten Beutl-Version fehlen, können nicht geladen, installiert oder aktualisiert werden. Klicken Sie in der Fehlerbenachrichtigung auf **Details**, um das betroffene Paket und den Kompatibilitätsbericht anzuzeigen. Wählen Sie dann ein kompatibles Release der Erweiterung oder aktualisieren Sie Beutl. Wird ein Update abgelehnt, bleibt die zuvor installierte Version unverändert erhalten.

Gibt es für inkompatible Store-Pakete ein neueres, kompatibles Release, fasst Beutl sie nach Abschluss der Update-Prüfung in einer einzigen Warnung **Paket-Updates sind erforderlich.** zusammen. Ein Klick auf **Öffnen** führt direkt zur **Bibliothek** und sucht nach Updates, sodass die Update-Schaltflächen bereitstehen. Für Pakete ohne verfügbares Update sowie für per Sideloading hinzugefügte Pakete wird weiterhin die vollständige Fehlermeldung angezeigt.

## Verwandte Dokumente {/* #related-documents */}

- [Dateien](../reference/tool-tabs/file-browser.md)
- [Pakete veröffentlichen](../extensions/publish.md)

## Quelle {/* #source */}

- [`PackageKind.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageKind.cs)
- [`PackageInstaller.Data.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageInstaller.Data.cs)
- [`PackageDisplayNames.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Api/Services/PackageDisplayNames.cs) (Paketnamen)
- [`PackageDetailsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl/ViewModels/ExtensionsPages/DiscoverPages/PackageDetailsPageViewModel.cs)
- [`DiscoverPage.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl/Pages/ExtensionsPages/DiscoverPage.axaml)
- [`PackageDetailsPage.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl/Pages/ExtensionsPages/DiscoverPages/PackageDetailsPage.axaml)
- [`LibraryPage.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl/Pages/ExtensionsPages/LibraryPage.axaml)
- [`PackageChangesQueue.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Api/Services/PackageChangesQueue.cs)
- [`MainViewModel.Shutdown.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/MainViewModel.Shutdown.cs)
- [`PackageOperationHandler.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/ExtensionsPages/PackageOperationHandler.cs)
- [`PackageOperationHandler.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/ViewModels/ExtensionsPages/PackageOperationHandler.cs) / [`LibraryPage.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Pages/ExtensionsPages/LibraryPage.axaml) / [`PackageDetailsPage.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Pages/ExtensionsPages/DiscoverPages/PackageDetailsPage.axaml)
- [`ResultPage.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.PackageTools.UI/Views/ResultPage.axaml)
- [`AfterLoadingExtensionsTask.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/Services/StartupTasks/AfterLoadingExtensionsTask.cs)
- [`CheckForPackageUpdatesTask.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/StartupTasks/CheckForPackageUpdatesTask.cs)
- [`ExtensionsPage.axaml.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Pages/ExtensionsPage.axaml.cs) / [`Release.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Api/Objects/Release.cs) / [`PackageDetailsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/ViewModels/ExtensionsPages/DiscoverPages/PackageDetailsPageViewModel.cs)
- [`CheckForPackageUpdatesTask.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/StartupTasks/CheckForPackageUpdatesTask.cs) / [`PackageManager.ExtensionUpdates.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Api/Services/PackageManager.ExtensionUpdates.cs)
