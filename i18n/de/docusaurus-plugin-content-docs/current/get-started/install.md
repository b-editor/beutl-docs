---
title: Installation
description: So installieren und aktualisieren Sie Beutl
sidebar_position: 1
---

Diese Seite erklärt, wie Sie Beutl installieren und aktualisieren.

Ersetzen Sie in den folgenden Befehlen `{version}` durch die Version von Beutl, die Sie installieren.

## Systemanforderungen {/* #system-requirements */}

Beutl unterstützt x64- und ARM64-Computer. Unter x64 muss Ihr Prozessor x86-64-v2 unterstützen (die Befehlssätze CX16, POPCNT, SSE3, SSSE3, SSE4.1 und SSE4.2). Alle Intel- und AMD-Prozessoren, die von ihren Herstellern noch unterstützt werden, enthalten diese Befehle; die letzten Prozessoren ohne sie liefen etwa 2013 aus dem Support. Da die mitgelieferte Laufzeitumgebung .NET 11 sie [voraussetzt](https://learn.microsoft.com/dotnet/core/compatibility/jit/11/minimum-hardware-requirements), startet Beutl 2.0.0-preview.12 und neuer nicht auf x64-Prozessoren ohne x86-64-v2. Die Anforderungen für ARM64 haben sich nicht geändert.

## Unter Windows {/* #for-windows */}

Für Windows gibt es Builds für x64 und ARM64. Verwenden Sie auf einem ARM64-Gerät ein Installationsprogramm, dessen Dateiname `arm64` enthält.

### Das eigenständige Installationsprogramm verwenden (empfohlen) {/* #using-the-standalone-installer-recommended */}

1. Laden Sie `beutl-standalone-setup.exe` herunter (unter ARM64 `beutl-standalone-arm64-setup.exe`) und führen Sie die Datei aus.
2. Folgen Sie den Anweisungen auf dem Bildschirm, um die Installation abzuschließen.
3. Starten Sie `Beutl.exe`.

Das Installationsprogramm fragt, wer auf Beutl zugreifen soll:

- **Nur für mich installieren** (empfohlen): Erfordert keine Administratorrechte und installiert nach `%LOCALAPPDATA%\Programs\Beutl`.
- **Für alle Benutzer installieren**: Erfordert Administratorrechte und installiert nach `Program Files`.

Ist Beutl bereits installiert, behält das Installationsprogramm den bisherigen Installationsbereich bei, ohne erneut zu fragen.

Alle Release-Pakete enthalten die .NET-Laufzeitumgebung. Schlanke Installationsprogramme und Framework-abhängige Archive werden nicht mehr angeboten. Wenn Sie von einer älteren schlanken oder portablen Windows-Installation aus aktualisieren, laden Sie stattdessen das eigenständige Installationsprogramm herunter.

## Unter Debian und Ubuntu {/* #for-debian-and-ubuntu */}

Das Debian-Paket unterstützt Ubuntu 22.04, 24.04 und 26.04 sowie Debian 12 und 13.

### Aus dem Debian-Paket installieren {/* #installing-from-debian-package */}

1. Laden Sie `beutl_{version}_amd64.deb` für x64 oder `beutl_{version}_arm64.deb` für ARM64 herunter. Passen Sie den Dateinamen im folgenden Befehl an Ihren Download an.
2. Führen Sie die folgenden Befehle aus:
```sh
sudo apt update
sudo apt install ./beutl_{version}_amd64.deb
```
3. Die Installation ist abgeschlossen.

### Manuelle Installation {/* #manual-installation */}

1. Laden Sie `Beutl-linux-x64-standalone-{version}.zip` oder `Beutl-linux-arm64-standalone-{version}.zip` für Ihre Architektur herunter und entpacken Sie die Datei.
2. Erteilen Sie `Beutl`, `Beutl.ExceptionHandler`, `Beutl.PackageTools.UI`, `Beutl.FFmpegWorker` und `Beutl.AgentToolkit.Mcp` mit `chmod` die Ausführungsberechtigung.
3. Starten Sie `Beutl`.

## Unter Linux (Flatpak) {/* #for-linux-flatpak */}

Mit Flatpak können Sie Beutl auf jeder Linux-Distribution installieren, ohne auf ein distributionsspezifisches Paket angewiesen zu sein.

:::note
Erfordert `flatpak` mit konfiguriertem Flathub-Remote. Bei der ersten Installation lädt das Bundle die Laufzeitumgebung `org.gnome.Platform` 51 von Flathub herunter.
:::

1. Laden Sie von der Release-Seite `Beutl-{version}.flatpak` für x64 oder `Beutl-arm64-{version}.flatpak` für ARM64 herunter. Passen Sie den Dateinamen im folgenden Befehl an Ihren Download an.
2. Installieren Sie das Bundle für den aktuellen Benutzer:
```sh
flatpak install --user Beutl-{version}.flatpak
```
3. Starten Sie Beutl:
```sh
flatpak run net.beditor.Beutl
```

Nach der Installation erscheint Beutl auch im Anwendungsmenü Ihrer Desktop-Umgebung.

### Eine Flatpak-Installation aktualisieren {/* #updating-a-flatpak-installation */}

Der integrierte Updater von Beutl lädt das neue Flatpak-Bundle herunter und installiert es in Ihre bestehende Benutzer- oder systemweite Installation für die aktuelle Architektur. Wie andere Updates (siehe [Beutl aktualisieren](#updating-beutl)) wird das Bundle im Hintergrund heruntergeladen, und die Installation wartet auf Ihre Bestätigung: Klicken Sie in der Benachrichtigung, dass das Update bereit ist, oder im Update-Dialog auf **Installieren**. Wenn Sie **Später** wählen, bleibt das heruntergeladene Bundle bis zum Beenden von Beutl erhalten, sodass Sie es später im Update-Dialog installieren können (erreichbar über das Popup [Status](../reference/index.md#application-status)). Starten Sie Beutl nach Abschluss des Updates neu, um die neue Version zu verwenden. Das Update auf preview.20 lädt außerdem einmalig die GNOME-51-Laufzeitumgebung herunter (etwa 166 MB), sofern sie nicht bereits installiert ist.

Systemweite Installationen (die Voreinstellung von `flatpak install` und GNOME Software) erfordern Administratorrechte. Nachdem Sie auf **Installieren** geklickt haben, fragt Ihre Desktop-Umgebung einmal nach Ihrem Passwort. Wenn Sie abbrechen oder die Authentifizierung fehlschlägt, klicken Sie auf **Wiederholen** oder öffnen Sie die **Versionshinweise**, um das Update manuell herunterzuladen und zu installieren.

## Unter macOS {/* #for-macos */}

1. Laden Sie `Beutl.osx_arm64.app.zip` (Apple Silicon) oder `Beutl.osx_x64.app.zip` (Intel) herunter.
2. Doppelklicken Sie auf das heruntergeladene Archiv, um es zu entpacken.
3. Doppelklicken Sie auf `Beutl.app`, um Beutl zu starten.

## Beutl aktualisieren {/* #updating-beutl */}

Erkennt Beutl beim Start eine neue Version, lädt es das Update im Hintergrund herunter, sodass Sie weiterarbeiten können. Es erscheint kurz die Benachrichtigung **Das Update wird heruntergeladen** (mit einem Link **Versionshinweise**), und die Schaltfläche [Status](../reference/index.md#application-status) in der Titelleiste zeigt den Download-Fortschritt an. Verpflichtende Updates werden auf die gleiche Weise heruntergeladen, wobei die Benachrichtigung zusätzlich den Hinweis **Für die weitere Nutzung ist ein Upgrade erforderlich** enthält.

Wenn Sie Downloads lieber manuell freigeben, deaktivieren Sie auf der Seite **Info** in den Einstellungen die Option **Updates automatisch herunterladen**. Beutl zeigt dann stattdessen eine Benachrichtigung mit den Schaltflächen **Herunterladen** und **Versionshinweise** an. Laufen mehrere Beutl-Instanzen, lädt nur eine automatisch herunter, während die anderen eine Schaltfläche **Herunterladen** zeigen. Den Update-Dialog können Sie jederzeit über das Status-Popup öffnen. Mit **Im Hintergrund ausführen** blenden Sie ihn aus, mit `Esc` brechen Sie das Update ab.

Sobald das Update bereit ist, zeigt eine Benachrichtigung die Version mit den folgenden Optionen an:

- **Neu starten und aktualisieren**: Schließt Beutl, installiert das Update und startet Beutl neu. Unter Windows läuft das Installationsprogramm still ohne Assistenten und zeigt nur Fortschritt und Fehler an. Bei Debian-Paketen heißt diese Option **Installer starten**: Beutl wird geschlossen und installiert das Update über `apt` in einem Terminal (mit Passwortabfrage), danach können Sie Beutl wieder starten.
- **Beim Beenden aktualisieren**: Installiert das Update, nachdem Sie Ihre Arbeit gespeichert und Beutl beendet haben, und lässt Beutl geschlossen.
- **Versionshinweise**: Öffnet die Release-Seite, während die Benachrichtigung sichtbar bleibt.

Flatpak-Installationen zeigen stattdessen **Installieren** und **Versionshinweise** an. Siehe [Eine Flatpak-Installation aktualisieren](#updating-a-flatpak-installation).

Werden installierte Erweiterungen zusammen mit Beutl aktualisiert, enthält die Benachrichtigung deren Anzahl, etwa **Erweiterungsupdates enthalten (2)**. Siehe [Zeitpunkt der Updates](../settings/extension.md#update-timing).

Wenn Sie ein Update aufschieben, verwendet Beutl nach einem Neustart die zwischengespeicherte Datei, statt sie erneut herunterzuladen (Flatpak-Bundles werden erneut heruntergeladen). Schlägt das Herunterladen oder Vorbereiten des Updates fehl, zeigen sowohl die Benachrichtigung als auch der Dialog **Wiederholen** zusammen mit dem fehlgeschlagenen Schritt an.

Wenn Sie eine neu veröffentlichte Version zum ersten Mal starten, bietet eine Benachrichtigung die Schaltfläche **Versionshinweise** an, die die Release-Seite dieser Version öffnet.

## Vor dem Aktualisieren {/* #before-updating */}

**In 2.0.0-preview.16 gespeicherte Projekte erfordern 2.0.0-preview.15 oder neuer.** Falls Sie eventuell auf preview.14 oder älter zurückwechseln müssen, sichern Sie den gesamten Projektordner, bevor Sie in preview.16 speichern. Siehe [Projektstruktur](./project-structure.md#version-compatibility).

**Seit preview.12 erfordern x64-Builds einen Prozessor mit x86-64-v2-Unterstützung.** Siehe [Systemanforderungen](#system-requirements).

Prüfen Sie nach dem Update auf preview.16 alle Teile Ihres Projekts, die diese Funktionen verwenden:

- **Video**: Videos mit Keyframe-Geschwindigkeit zeigen möglicherweise leicht abweichende Quellbilder, da Geschwindigkeitskurven jetzt exakt integriert werden. Siehe [Video](../reference/library/drawables/sources/video.md).
- **Polarkoordinaten**: Ändern standardmäßig die Ausgabegröße, beginnen den Umlauf oben und bilden die Oberkante der Quelle auf den äußeren Rand ab. Siehe [Polarkoordinaten](../reference/library/filter-effects/polar-coordinates.md).
- **Verzögerte Animation**: Das Timing bei `Von der Mitte` und die Reihenfolge bei `Zufällig` können abweichen. Siehe [Verzögerte Animation](../reference/library/filter-effects/delay-animation.md).
- **Proxys**: Erzeugen Sie vorhandene Proxys nach dem Update von preview.15 neu. Siehe [Proxys](../reference/tool-tabs/proxies.md).

Auch bestehende Projekte können nach dem Update auf preview.15 anders aussehen:

- **Übergänge zwischen [Hintergrund](../reference/library/drawables/sources/backdrop.md)-Elementen (etwa zwei Einstellungsebenen)** mischen jetzt die darunterliegenden Ebenen. Jede Seite rendert die darunterliegenden Ebenen zu ihrem eigenen Zeitpunkt, sodass an der Übergangsgrenze keine abrupten Schnitte entstehen. Eine Ausblendung zwischen zwei Einstellungsebenen läuft nun in der Mitte durch die Transparenz, und bewegte Übergänge wie „Schieben“ bewegen die darunterliegenden Ebenen mit jeder Seite mit, wenn **Puffer leeren** ausgeschaltet ist. Siehe [Übergänge](../reference/library/transitions/index.md#usage).
- **Übergänge zwischen Gruppen mit einem [Portal](../reference/library/portal/portal-object.md)** mischen die erfassten darunterliegenden Ebenen auf die gleiche Weise.
- **SVGs in Bildpinseln und 3D-Texturen** werden jetzt in der Anzeigedichte gerendert und wirken möglicherweise schärfer. Siehe [SVG-Dateien](../reference/library/drawables/sources/image.md#svg-files).

Keyframes und Ausdrücke funktionieren jetzt zusammen: Wenn Sie einer Eigenschaft mit einem Ausdruck Keyframes hinzufügen, bleibt der Ausdruck erhalten, und wenn Sie einen Ausdruck hinzufügen, bleiben vorhandene Keyframes erhalten. Siehe [Ausdrücke](./keyframe.md#expressions).

Unter Windows installiert **Neu starten und aktualisieren** jetzt, ohne den Setup-Assistenten anzuzeigen, und startet Beutl automatisch neu (das Update *auf* preview.15 zeigt den Assistenten weiterhin, weil die ältere Version das Installationsprogramm startet). Neue Installationen gelten standardmäßig für den aktuellen Benutzer, während bestehende Installationen für alle Benutzer systemweit bleiben. Siehe [Unter Windows](#for-windows).

Unter Windows 11 zoomen Pinch-Gesten auf dem Präzisions-Touchpad jetzt die Zeitleiste, den Graph-Editor, den Knotengraphen, die Vorschau, den Pfad-Editor und die Wellenform von **Automatisch bei Stille teilen**, entsprechend dem Verhalten des macOS-Trackpads. An anderen Stellen im Fenster löst das Pinchen nicht mehr `Ctrl` + Mausrad aus (so werden unbeabsichtigte Zahlenänderungen oder Listenscrollen vermieden). Unter Windows 10 wirkt das Pinchen weiterhin wie `Ctrl` + Mausrad.

Wenn Sie einen KI-Coding-Agenten verwenden, [installieren Sie dessen Beutl-Integration nach dem Update neu](../advanced/ai-agents.md).

## Quelle {/* #source */}


- [`FlatpakUpdater.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/FlatpakUpdater.cs)
- [`AppUpdateController.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/AppUpdateController.cs) / [`StartupNotificationService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/StartupNotificationService.cs)
- [`UpdateDialogViewModel.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/ViewModels/Dialogs/UpdateDialogViewModel.cs)
- [`release.yml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/.github/workflows/release.yml)
- [`build-debian-package.yml`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/.github/workflows/build-debian-package.yml)
- [`build-flatpak-package.yml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/.github/workflows/build-flatpak-package.yml)
- [`Build.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/nukebuild/Build.cs)
- [`global.json`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/global.json)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Core/Serialization/FileFormat.cs)
- [`AppUpdateController.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Services/AppUpdateController.cs) / [`UpdateConfig.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Configuration/UpdateConfig.cs) / [`InformationPage.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Pages/SettingsPages/InformationPage.axaml)
- [`BitmapColorSpaceMapping.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Engine/Media/BitmapColorSpaceMapping.cs)
- [`CheckForUpdatesTask.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/StartupTasks/CheckForUpdatesTask.cs) / [`AppUpdateController.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/AppUpdateController.cs) / [`UpdateDialogViewModel.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/ViewModels/Dialogs/UpdateDialogViewModel.cs) / [`UpdateDownloadCache.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/UpdateDownloadCache.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Core/Serialization/FileFormat.cs) / [`ProxyStoreIndex.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Engine/Media/Proxy/ProxyStoreIndex.cs) / [`UpdateConfig.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Configuration/UpdateConfig.cs)
- [`LayerEffect.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Engine/Graphics/FilterEffects/LayerEffect.cs) / [`Clipping.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Engine/Graphics/FilterEffects/Clipping.cs)
- [`beutl-setup.iss`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/nukebuild/beutl-setup.iss) / [`UpdateDialogViewModel.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl/ViewModels/Dialogs/UpdateDialogViewModel.cs) / [`DebianPackageInstaller.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl/Services/DebianPackageInstaller.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Core/Serialization/FileFormat.cs) / [`ElementTransitions.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.ProjectSystem/ProjectSystem/ElementTransitions.cs) / [`NativeScrollInput.Windows.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/Helpers/NativeScrollInput.Windows.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Core/Serialization/FileFormat.cs)
- [`net.beditor.Beutl.yml`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/packages/flatpak/net.beditor.Beutl.yml)
