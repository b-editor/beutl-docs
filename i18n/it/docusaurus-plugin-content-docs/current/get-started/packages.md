---
title: Materiali e modelli
description: Installa e gestisci materiali, modelli di oggetti ed estensioni dallo store dei pacchetti.
sidebar_position: 10
---

Lo store dei pacchetti distribuisce **Estensioni**, **Materiali** e **Modelli**. Un singolo pacchetto può includere sia materiali sia modelli.

## Installare un pacchetto {/* #install-a-package */}

1. Apri la finestra **Estensioni** da **Visualizza → Estensioni** nella barra dei menu (sostituisce il menu **Strumenti**, che è stato rimosso).
2. In **Home**, seleziona in alto la scheda **Estensioni**, **Materiali** o **Modelli**.
3. Fai clic sulla scheda di un pacchetto per aprirne la pagina dei dettagli.
4. Scegli una release dal selettore delle versioni sotto i pulsanti dell'intestazione e fai clic su **Installa**.

La pagina dei dettagli usa un layout a colonna singola: un'intestazione con i pulsanti di installazione/aggiornamento/disinstallazione e il selettore delle versioni, seguita dagli screenshot (se presenti), dalla descrizione, dalle note di rilascio della versione selezionata e da un elenco **Info** con nome, versioni, sito web e tag. I pacchetti installati offrono anche i pulsanti di aggiornamento e disinstallazione.

La vista **Libreria** organizza gli elementi installati nelle schede **Pacchetti** e **Pacchetti locali**, con **Verifica aggiornamenti** nella barra delle schede.

Per cercare per nome, usa la casella di ricerca nell'angolo in alto a destra della finestra. Premendo **`Ctrl + F`** (**`Cmd + F`** su macOS) il focus passa alla casella di ricerca e il suo testo viene selezionato, senza lasciare la pagina corrente finché non invii una ricerca.

## Usare i file installati {/* #use-the-installed-files */}

Apri la scheda [File](../reference/tool-tabs/file-browser.md) e seleziona la cartella fissata **Materiali** o **Modelli**. I materiali e i modelli di oggetti installati sono raggruppati per pacchetto: ogni pacchetto ha una cartella propria, che la scheda File mostra con il nome assegnato al pacchetto dallo store, nella lingua dell'app. Su disco la cartella mantiene l'ID del pacchetto, che la scheda mostra anche finché Beutl non ha appreso il nome del pacchetto dallo store. Anche i menu dei modelli, come [Aggiungi da modello](../reference/tool-tabs/timeline.md#saving-clips-as-a-template) della timeline, raggruppano i modelli in base a queste cartelle.

Trascina direttamente sulla timeline qualsiasi file multimediale o modello di oggetto supportato. I modelli di oggetti possono mostrare miniature di anteprima nel browser dei file.

## Modifiche pianificate {/* #scheduled-changes */}

Alcune azioni di installazione, aggiornamento o disinstallazione non possono completarsi mentre Beutl è in esecuzione e vengono messe in coda per l'uscita dall'applicazione. Finché ci sono modifiche in coda, **Riavvia** compare sulla riga del pacchetto in **Libreria** e sopra **Annulla** nella pagina dei dettagli.

- Facendo clic su **Riavvia** il lavoro viene salvato e Beutl si chiude proprio come con **Esci**. Gli strumenti dei pacchetti applicano poi tutte le modifiche in coda e puliscono automaticamente i pacchetti non necessari (fermandosi solo se un pacchetto richiede l'accettazione di una licenza), terminando con **Avvia Beutl** accanto a **Chiudi**.
- Chiudendo Beutl normalmente si aprono gli strumenti dei pacchetti, che attendono che tu faccia clic su **Avvia**.

Le modifiche in coda persistono tra le sessioni. Per annullare una modifica pianificata, seleziona **Annulla** dal menu **…** della riga o dalla pagina dei dettagli del pacchetto.

## Aggiornare le estensioni {/* #updating-extensions */}

Le estensioni installate dallo store vengono aggiornate automaticamente per impostazione predefinita: Beutl scarica gli aggiornamenti in background e li applica al successivo avvio, prima che si apra qualsiasi progetto. Per passare alle sole notifiche, o per aggiornare le estensioni solo insieme agli aggiornamenti di Beutl, regola la [Tempistica degli aggiornamenti](../settings/extension.md#update-timing) in **Impostazioni → Estensioni**.

Le notifiche di aggiornamento riguardano l'ultima release compatibile con la tua versione di Beutl, e la pagina dei dettagli seleziona inizialmente quella release, mentre il pulsante **Aggiorna** della pagina dei dettagli aggiorna alla release compatibile che selezioni. I pacchetti le cui release più recenti sono destinate solo ad altre versioni di Beutl non mostrano alcun aggiornamento.

## Compatibilità delle estensioni {/* #extension-compatibility */}

Le estensioni che dipendono da API assenti nella tua versione di Beutl non possono essere caricate, installate o aggiornate. Fai clic su **Dettagli** nella notifica di errore per vedere il pacchetto interessato e il rapporto di compatibilità, poi scegli una release dell'estensione compatibile oppure aggiorna Beutl. Un aggiornamento rifiutato lascia intatta la versione installata in precedenza.

Se per i pacchetti dello store incompatibili è disponibile una release compatibile più recente, Beutl li riunisce in un unico avviso **Sono necessari aggiornamenti dei pacchetti.** al termine del controllo degli aggiornamenti. Facendo clic su **Apri** si passa direttamente a **Libreria** e si verificano gli aggiornamenti, così i pulsanti di aggiornamento sono pronti. I pacchetti senza un aggiornamento disponibile, così come quelli installati manualmente, continuano a mostrare l'errore completo.

## Documenti correlati {/* #related-documents */}

- [File](../reference/tool-tabs/file-browser.md)
- [Pubblicare pacchetti](../extensions/publish.md)

## Sorgenti {/* #source */}

- [`PackageKind.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageKind.cs)
- [`PackageInstaller.Data.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageInstaller.Data.cs)
- [`PackageDisplayNames.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Api/Services/PackageDisplayNames.cs) (package names)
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
