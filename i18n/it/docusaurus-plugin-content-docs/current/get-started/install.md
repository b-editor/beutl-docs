---
title: Installazione
description: Come installare e aggiornare Beutl
sidebar_position: 1
---

Questa pagina spiega come installare e aggiornare Beutl.

Nei comandi seguenti, sostituisci `{version}` con la versione di Beutl che stai installando.

## Requisiti di sistema {/* #system-requirements */}

Beutl supporta computer x64 e ARM64. Su x64, il processore deve supportare x86-64-v2 (le istruzioni CX16, POPCNT, SSE3, SSSE3, SSE4.1 e SSE4.2). Tutti i processori Intel e AMD ancora supportati dai rispettivi produttori includono queste istruzioni; gli ultimi processori che ne erano privi hanno raggiunto la fine del supporto intorno al 2013. Poiché il runtime .NET 11 incluso [le richiede](https://learn.microsoft.com/dotnet/core/compatibility/jit/11/minimum-hardware-requirements), Beutl 2.0.0-preview.12 e le versioni successive non si avviano sui processori x64 privi di x86-64-v2. I requisiti per ARM64 non sono cambiati.

## Per Windows {/* #for-windows */}

Le build per Windows sono disponibili sia per x64 sia per ARM64. Su un dispositivo ARM64, usa un programma di installazione con `arm64` nel nome del file.

### Usare il programma di installazione standalone (consigliato) {/* #using-the-standalone-installer-recommended */}

1. Scarica ed esegui `beutl-standalone-setup.exe` (oppure `beutl-standalone-arm64-setup.exe` su ARM64).
2. Segui le istruzioni a schermo per completare l'installazione.
3. Avvia `Beutl.exe`.

Il programma di installazione chiede chi deve avere accesso a Beutl:

- **Installa solo per me** (consigliato): non richiede privilegi di amministratore e installa in `%LOCALAPPDATA%\Programs\Beutl`.
- **Installa per tutti gli utenti**: richiede privilegi di amministratore e installa in `Program Files`.

Se Beutl è già installato, il programma di installazione mantiene l'ambito di installazione esistente senza chiederlo di nuovo.

Tutti i pacchetti di release includono il runtime .NET. I programmi di installazione leggeri e gli archivi dipendenti dal framework non vengono più distribuiti; se stai aggiornando da una vecchia installazione leggera o portatile per Windows, scarica invece il programma di installazione standalone.

## Per Debian e Ubuntu {/* #for-debian-and-ubuntu */}

Il pacchetto Debian supporta Ubuntu 22.04, 24.04 e 26.04, oltre a Debian 12 e 13.

### Installare dal pacchetto Debian {/* #installing-from-debian-package */}

1. Scarica `beutl_{version}_amd64.deb` per x64 oppure `beutl_{version}_arm64.deb` per ARM64. Adatta il nome del file nel comando seguente a quello che hai scaricato.
2. Esegui i comandi seguenti:
```sh
sudo apt update
sudo apt install ./beutl_{version}_amd64.deb
```
3. L'installazione è completata.

### Installazione manuale {/* #manual-installation */}

1. Scarica ed estrai `Beutl-linux-x64-standalone-{version}.zip` oppure `Beutl-linux-arm64-standalone-{version}.zip`, a seconda della tua architettura.
2. Usa `chmod` per concedere il permesso di esecuzione a `Beutl`, `Beutl.ExceptionHandler`, `Beutl.PackageTools.UI`, `Beutl.FFmpegWorker` e `Beutl.AgentToolkit.Mcp`.
3. Avvia `Beutl`.

## Per Linux (Flatpak) {/* #for-linux-flatpak */}

Flatpak permette di installare Beutl su qualsiasi distribuzione Linux senza dipendere da un pacchetto specifico della distribuzione.

:::note
Richiede `flatpak` con il remote Flathub configurato. Alla prima installazione, il bundle scarica da Flathub il runtime `org.gnome.Platform` 51.
:::

1. Dalla pagina delle release, scarica `Beutl-{version}.flatpak` per x64 oppure `Beutl-arm64-{version}.flatpak` per ARM64. Adatta il nome del file nel comando seguente a quello che hai scaricato.
2. Installa il bundle per l'utente corrente:
```sh
flatpak install --user Beutl-{version}.flatpak
```
3. Avvia Beutl:
```sh
flatpak run net.beditor.Beutl
```

Dopo l'installazione, Beutl compare anche nel menu delle applicazioni del tuo ambiente desktop.

### Aggiornare un'installazione Flatpak {/* #updating-a-flatpak-installation */}

L'aggiornamento integrato di Beutl scarica il nuovo bundle Flatpak e lo installa nell'installazione utente o di sistema esistente per l'architettura corrente. Come per gli altri aggiornamenti (vedi [Aggiornare Beutl](#updating-beutl)), il bundle viene scaricato in background e l'installazione attende la tua conferma: fai clic su **Installa** nella notifica di aggiornamento pronto o nella finestra di dialogo dell'aggiornamento. Scegliendo **Più tardi**, il bundle scaricato viene conservato fino a quando esci da Beutl, così puoi installarlo in seguito dalla finestra di dialogo dell'aggiornamento (accessibile dal popup [Stato](../reference/index.md#application-status)). Al termine dell'aggiornamento, riavvia Beutl per usare la nuova versione. L'aggiornamento a preview.20 scarica anche una volta il runtime GNOME 51 (circa 166 MB), a meno che non sia già installato.

Le installazioni a livello di sistema (quelle predefinite per `flatpak install` e GNOME Software) richiedono privilegi di amministratore. Dopo aver fatto clic su **Installa**, il tuo ambiente desktop ti chiede la password una sola volta. Se annulli o l'autenticazione non riesce, fai clic su **Riprova**, oppure apri le **Note di rilascio** per scaricare e installare l'aggiornamento manualmente.

## Per macOS {/* #for-macos */}

1. Scarica `Beutl.osx_arm64.app.zip` (Apple Silicon) oppure `Beutl.osx_x64.app.zip` (Intel).
2. Fai doppio clic sull'archivio scaricato per estrarlo.
3. Fai doppio clic su `Beutl.app` per avviare Beutl.

## Aggiornare Beutl {/* #updating-beutl */}

Quando all'avvio Beutl rileva una nuova versione, scarica l'aggiornamento in background così puoi continuare a lavorare. Compare una breve notifica **Download dell'aggiornamento** (con un link alle **Note di rilascio**) e il pulsante [Stato](../reference/index.md#application-status) nella barra del titolo mostra l'avanzamento del download. Gli aggiornamenti obbligatori vengono scaricati allo stesso modo, con l'aggiunta di **Aggiornamento necessario per continuare a usare l'app** nella notifica.

Se preferisci approvare manualmente i download, disattiva **Scarica automaticamente gli aggiornamenti** nella pagina **Info** delle Impostazioni. Beutl mostrerà allora una notifica con i pulsanti **Scarica** e **Note di rilascio**. Quando sono in esecuzione più istanze di Beutl, solo una scarica automaticamente, mentre le altre mostrano un pulsante **Scarica**. Puoi aprire la finestra di dialogo dell'aggiornamento dal popup Stato in qualsiasi momento; fai clic su **Esegui in background** per nasconderla, oppure premi `Esc` per annullare l'aggiornamento.

Quando l'aggiornamento è pronto, una notifica mostra la versione con le opzioni seguenti:

- **Riavvia e aggiorna**: chiude Beutl, installa l'aggiornamento e riavvia Beutl. Su Windows, il programma di installazione viene eseguito in modo silenzioso, senza procedura guidata, e mostra solo l'avanzamento e gli errori. Per i pacchetti Debian, questa opzione compare come **Avvia programma di installazione**: Beutl si chiude e installa l'aggiornamento tramite `apt` in un terminale (chiedendo la password), dopodiché puoi riavviare Beutl.
- **Aggiorna all'uscita**: installa l'aggiornamento dopo che hai salvato il lavoro e chiuso Beutl, lasciando Beutl chiuso.
- **Note di rilascio**: apre la pagina della release mantenendo visibile la notifica.

Le installazioni Flatpak mostrano invece **Installa** e **Note di rilascio**. Vedi [Aggiornare un'installazione Flatpak](#updating-a-flatpak-installation).

Se le estensioni installate vengono aggiornate insieme a Beutl, la notifica include il conteggio, ad esempio **Aggiornamenti delle estensioni inclusi (2)**. Vedi [Tempi di aggiornamento](../settings/extension.md#update-timing).

Se rimandi un aggiornamento, Beutl riutilizza il file in cache dopo un riavvio invece di scaricarlo di nuovo (i bundle Flatpak vengono scaricati di nuovo). Se il download o la preparazione dell'aggiornamento non riescono, sia la notifica sia la finestra di dialogo mostrano **Riprova** insieme al passaggio che non è riuscito.

La prima volta che avvii una versione appena pubblicata, una notifica offre un pulsante **Note di rilascio** per aprire la pagina della release di quella versione.

## Prima di aggiornare {/* #before-updating */}

**I progetti salvati in 2.0.0-preview.16 richiedono 2.0.0-preview.15 o successiva.** Se potresti dover tornare a preview.14 o a una versione precedente, esegui il backup dell'intera cartella del progetto prima di salvare in preview.16. Vedi [Struttura del progetto](./project-structure.md#version-compatibility).

**Da preview.12, le build x64 richiedono un processore con supporto x86-64-v2.** Vedi [Requisiti di sistema](#system-requirements).

Dopo l'aggiornamento a preview.16, controlla le parti del progetto che usano queste funzioni:

- **Video**: i video con velocità a fotogrammi chiave possono mostrare fotogrammi sorgente leggermente diversi, perché le curve di velocità ora vengono integrate in modo esatto. Vedi [Video](../reference/library/drawables/sources/video.md).
- **Coordinate polari**: ridimensiona l'output per impostazione predefinita, inizia l'avvolgimento dall'alto e mappa il bordo superiore della sorgente sul bordo esterno. Vedi [Coordinate polari](../reference/library/filter-effects/polar-coordinates.md).
- **Animazione ritardata**: la temporizzazione di `From center` e l'ordine di `Random` possono differire. Vedi [Animazione ritardata](../reference/library/filter-effects/delay-animation.md).
- **Proxy**: rigenera i proxy esistenti dopo l'aggiornamento da preview.15. Vedi [Proxy](../reference/tool-tabs/proxies.md).

Anche i progetti esistenti possono apparire diversi dopo l'aggiornamento a preview.15:

- **Le transizioni tra elementi [Sfondo](../reference/library/drawables/sources/backdrop.md) (come due livelli di regolazione)** ora fondono i livelli sottostanti. Ogni lato renderizza i livelli sottostanti al proprio istante, evitando tagli bruschi al confine della transizione. Una dissolvenza tra due livelli di regolazione ora passa per la trasparenza a metà, e le transizioni con movimento come Push spostano i livelli sottostanti insieme a ciascun lato quando **Svuota buffer** è disattivato. Vedi [Transizioni](../reference/library/transitions/index.md#usage).
- **Le transizioni tra gruppi che usano un [Portale](../reference/library/portal/portal-object.md)** fondono allo stesso modo i livelli sottostanti acquisiti.
- **Gli SVG nei pennelli a immagine e nelle texture 3D** ora vengono renderizzati alla densità dello schermo e possono apparire più nitidi. Vedi [File SVG](../reference/library/drawables/sources/image.md#svg-files).

Fotogrammi chiave ed espressioni ora funzionano insieme: aggiungere fotogrammi chiave a una proprietà con un'espressione mantiene l'espressione, e aggiungere un'espressione mantiene i fotogrammi chiave esistenti. Vedi [Espressioni](./keyframe.md#expressions).

Su Windows, **Riavvia e aggiorna** ora installa senza mostrare la procedura guidata e riavvia Beutl automaticamente (l'aggiornamento *a* preview.15 mostra ancora la procedura guidata perché a lanciare il programma di installazione è la versione precedente). Le nuove installazioni usano per impostazione predefinita l'utente corrente, mentre le installazioni esistenti per tutti gli utenti restano a livello di sistema. Vedi [Per Windows](#for-windows).

Su Windows 11, i gesti di pizzico del touchpad di precisione ora ingrandiscono la timeline, il Graph Editor, il grafo di nodi, l'anteprima, l'editor dei tracciati e la forma d'onda di **Dividi automaticamente per silenzio**, come con il trackpad di macOS. Altrove nella finestra, il pizzico non attiva più `Ctrl` + rotellina (evitando modifiche involontarie ai numeri o lo scorrimento delle liste). Su Windows 10, il pizzico continua ad agire come `Ctrl` + rotellina.

Se usi un agente IA di programmazione, [reinstalla la sua integrazione con Beutl](../advanced/ai-agents.md) dopo l'aggiornamento.

## Sorgenti {/* #source */}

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
