---
title: Creare un progetto
description: Come creare e gestire i progetti in Beutl
sidebar_position: 2
---

Per creare un progetto, seleziona **File > Crea nuovo > Progetto…** dalla barra dei menu, oppure fai clic su **Crea nuovo progetto** nella schermata iniziale.

![Menu Crea nuovo progetto](_images/2.create-project/menu.png)

![Schermata iniziale Crea nuovo progetto](_images/2.create-project/start.png)

La finestra di dialogo **Crea nuovo progetto** mostra a sinistra i [modelli](#templates) e a destra il nome, la posizione, il formato e il [layout del dock](#dock-layouts) del progetto.

![Nome e posizione del progetto](_images/2.create-project/name-location.png)

1. Seleziona un modello per precompilare dimensione, frequenza fotogrammi, frequenza di campionamento e canali audio.
2. Inserisci il **Nome** e la **Posizione** del progetto. La riga di anteprima sottostante mostra il percorso della cartella che verrà creata.
3. Regola **Dimensione**, **Frequenza fotogrammi**, **Frequenza di campionamento** o **Canali audio** secondo le necessità. Usa il pulsante accanto ai campi della dimensione per scambiare larghezza e altezza.
4. Scegli un **Layout del dock**.
5. Fai clic su **[Crea nuovo]** per creare il progetto.

![Impostazioni](_images/2.create-project/options.png)

Queste impostazioni si applicano alla scena iniziale del progetto. Ogni scena mantiene la propria frequenza fotogrammi, frequenza di campionamento e canali audio, che puoi cambiare in seguito nelle [Impostazioni della scena](../reference/tool-tabs/scene-settings.md). La frequenza di campionamento controlla sia l'audio dell'anteprima sia l'impostazione predefinita delle nuove esportazioni. Per la frequenza fotogrammi puoi scegliere un preset oppure inserire un intero positivo o una frazione (ad esempio `30000/1001`).

**Canali audio** definisce la disposizione degli altoparlanti della scena: **Mono**, **Stereo**, **Surround 5.1** o **Surround 7.1**. Vedi [Audio multicanale](./multichannel-audio.md).

Se Git è installato, seleziona **Registra la cronologia con Git** in fondo alla finestra di dialogo per inizializzare il controllo di versione al momento della creazione del progetto. Vedi [Controllo di versione](../reference/tool-tabs/version-control.md).

## Modelli {/* #templates */}

**Integrati** elenca i modelli inclusi in Beutl. Tutti i modelli integrati usano per impostazione predefinita 44100 Hz e **Stereo**.

| Modello | Dimensione | Frequenza fotogrammi |
|----------|------|------------|
| Orizzontale Full HD | 1920 × 1080 | 30 |
| Video breve verticale | 1080 × 1920 | 30 |
| Quadrato | 1080 × 1080 | 30 |
| 4K UHD | 3840 × 2160 | 30 |
| Gameplay 60 fps | 1920 × 1080 | 60 |
| Cinema 21:9 | 2560 × 1080 | 24 |

Per impostazione predefinita, la finestra di dialogo seleziona l'ultimo modello che hai usato (oppure **Orizzontale Full HD** al primo utilizzo). Usa la casella **Cerca** per filtrare i modelli che contengono tutte le parole chiave inserite; la corrispondenza ignora maiuscole e minuscole, le varianti a larghezza piena e ridotta e le differenze tra hiragana e katakana.

**I miei modelli** elenca i tuoi modelli personalizzati. Per salvare un progetto come modello, aprilo e seleziona **File > Salva come modello**. Beutl salva un pacchetto `.beutl` con il nome del progetto nella cartella `project-templates` all'interno della cartella home di Beutl (per impostazione predefinita `~/.beutl`). Creando un progetto da un modello personalizzato si duplica quel progetto con il nuovo nome, quindi dimensione, frequenza fotogrammi, frequenza di campionamento e canali audio vengono mostrati in sola lettura.

Fai clic sul pulsante **⋯** di un qualsiasi modello personalizzato per rinominarlo, mostrarlo nel gestore file o eliminarlo. L'eliminazione di un modello lo rimuove subito dall'elenco, e puoi ripristinarlo con **Annulla** finché non chiudi la finestra di dialogo o non rinomini/elimini un altro modello (a quel punto il file viene rimosso definitivamente).

## Layout del dock {/* #dock-layouts */}

**Layout del dock** determina come sono disposte le schede dell'editor quando si apre il nuovo progetto:

- **Orizzontale** e **Verticale**: layout standard, con l'[elenco dei progetti](#project-list) chiuso. Finché non ne scegli uno esplicitamente, Beutl seleziona **Verticale** se l'altezza supera la larghezza e **Orizzontale** negli altri casi.
- **Agente**: colloca la scheda Agente a sinistra, impila l'anteprima sopra la timeline e apre l'elenco dei progetti accanto all'editor.
- **Layout salvati**: i layout personalizzati salvati nella scheda [Layout del dock](../reference/tool-tabs/dock-layout.md) compaiono con il nome con cui sono stati salvati. Un layout salvato in preview.18 o successiva apre o chiude l'elenco dei progetti come era al momento del salvataggio.
- **Modello**: compare ed è selezionato automaticamente quando il modello scelto include un proprio layout salvato. L'elenco dei progetti resta come lo hai usato l'ultima volta.

## La schermata iniziale e i progetti recenti {/* #the-start-screen-and-recent-projects */}

La schermata iniziale offre **Crea nuovo progetto**, **Apri progetto**, **Clona repository** e **Tutorial**. Accanto a questi, **Progetti** elenca i tuoi progetti recenti (dal più recente) come griglia di miniature o come elenco. Cambia visualizzazione con **Vista a griglia** e **Vista a elenco**; Beutl ricorda la tua preferenza.

- Fai clic una volta su un progetto (oppure premi `Invio` su un progetto selezionato) per aprirlo. Il clic con il pulsante destro apre il menu contestuale senza aprire il progetto.
- Le miniature catturano il fotogramma mostrato quando il progetto è stato chiuso l'ultima volta (oppure il punto medio degli elementi della scena se alla indicatore di riproduzione non appariva nulla). I progetti non ancora chiusi dopo questo aggiornamento mostrano un segnaposto. Le miniature sono salvate nella cartella `.beutl/thumbnails` del progetto.
- Quando hai effettuato l'accesso a Beutl, l'elenco mostra anche i tuoi repository Beutl. I progetti collegati a un remoto Git di Beutl sono contrassegnati da **Copia locale**. I repository non ancora presenti sul tuo computer compaiono dopo i progetti locali, contrassegnati da **Cloud** con l'ora dell'ultimo aggiornamento e la miniatura dell'ultimo push (oppure un'icona di nuvola se non esiste). Facendo clic su una voce **Cloud** si apre la finestra di dialogo **Clona repository** con quel repository preselezionato (vedi [Clonare un repository](../reference/tool-tabs/version-control.md#cloning-a-repository)).

Per aprire altri tipi di file, seleziona **File > Apri > File…**. Per aggiungere una scena a un progetto aperto, seleziona **File > Crea nuovo > Scena…** oppure **Scena > Crea nuovo…** e specificane dimensione, frequenza fotogrammi, frequenza di campionamento e canali audio.

Facendo clic con il pulsante destro su un progetto si ottengono **Apri**, **Rinomina…**, **Apri nel Finder** (**Apri in Esplora file** su Windows, **Apri nel gestore file** su Linux), **Rimuovi** ed **Elimina dal disco…**.

- **Rinomina…**: rinomina il progetto. Vedi [Rinominare progetti e scene](#renaming).
- **Rimuovi**: rimuove il progetto dall'elenco dei recenti lasciando i suoi file sul disco. Se il progetto è attualmente caricato, Beutl ne salva le modifiche e lo chiude prima.
- **Elimina dal disco…**: elimina definitivamente il progetto. La finestra di dialogo di conferma indica se Beutl eliminerà l'intera cartella del progetto o solo il file del progetto (quando si trova in una cartella condivisa). Se il progetto è caricato, la conferma lo chiude e scarta le modifiche non salvate.
- **Elimina repository remoto…** (sui repository **Cloud** e sui progetti **Copia locale**): elimina il repository da Beutl dopo che hai confermato il suo nome. Qualsiasi copia locale resta intatta sul tuo computer.

Per i repository **Cloud**, il menu contestuale contiene solo **Clona…** ed **Elimina repository remoto…**.

## Rinominare progetti e scene {/* #renaming */}

Per rinominare il progetto aperto, scegli **File > Rinomina progetto…**, oppure fai clic con il pulsante destro sul nome del progetto nella barra del titolo e scegli **Rinomina…**. **Rinomina…** nel menu contestuale della schermata iniziale e dell'[elenco dei progetti](#project-list) rinomina qualsiasi progetto presente nell'elenco che si trovi sul tuo computer; i repository **Cloud** non possono essere rinominati da lì.

La finestra di dialogo mostra il percorso che avrà il progetto. Quando il progetto si trova in una cartella propria con lo stesso nome, ad esempio `MyProject/MyProject.bep`, la cartella e il file del progetto vengono rinominati insieme; altrimenti viene rinominato solo il file del progetto. Anche i file accanto ad esso, come il [file delle palette](./project-structure.md#palettes-file), la miniatura della schermata iniziale e lo stato della vista, vengono spostati di conseguenza, e gli elenchi dei recenti si aggiornano. Un progetto caricato viene salvato, chiuso, rinominato e riaperto. La ridenominazione viene rifiutata mentre un'esportazione, un salvataggio o un'operazione di controllo di versione usano i file del progetto.

Per rinominare una scena, scegli **Scena > Rinomina scena…**, oppure fai clic sul nome della scena nella barra del titolo e premi il pulsante **Rinomina** accanto alla scena. Allo stesso modo, una scena in una cartella propria viene rinominata insieme alla sua cartella, altrimenti solo il suo file di scena. Il file del progetto viene aggiornato in modo che punti alla scena rinominata.

## Passare da un progetto all'altro {/* #project-list */}

Aprire o creare un altro progetto non chiude quello corrente. Resta caricato in background con le sue schede, le modifiche non salvate e la cronologia di annullamento preservate. Anche un turno in esecuzione nella scheda Agente prosegue mentre il suo progetto è in background. Si interrompe quando chiudi quel progetto, lo apri in un'altra finestra o lo rinomini, e il thread ne indica il motivo.

La barra laterale **Progetti** rispecchia l'elenco dei progetti della schermata iniziale. Mostrala o nascondila con il pulsante **Espandi elenco progetti** / **Comprimi elenco progetti** nella barra del titolo e fai clic su un progetto qualsiasi per passare a quello (i progetti non caricati appaiono attenuati). La barra laterale non compare insieme alla schermata iniziale e, nelle finestre più strette di 1024 pixel, resta nascosta finché non viene aperta come sovrapposizione dalla barra del titolo.

Trascina il bordo destro della barra laterale per ridimensionarla tra 180 e 512 pixel. Accanto all'editor, si ferma nel punto in cui l'editor diventerebbe più stretto di 768 pixel. Trascinando il bordo sotto i 90 pixel la barra laterale si chiude, e il pulsante della barra del titolo la riapre con la larghezza precedente. La larghezza vale per tutti i progetti e non viene sincronizzata tra i computer. Anche un [layout del dock](../reference/tool-tabs/dock-layout.md) può aprire o chiudere la barra laterale.

Facendo clic con il pulsante destro su un progetto nella barra laterale si ottengono **Apri**, **Chiudi progetto**, **Rinomina…**, **Apri nel Finder** (**Apri in Esplora file** su Windows, **Apri nel gestore file** su Linux), **Copia percorso**, **Rimuovi dall'elenco**, **Elimina dal disco…** e (per i repository Beutl) **Elimina repository remoto…**. **Chiudi progetto** scarica il progetto dalla memoria mantenendolo nell'elenco. Quando **Scarica i progetti inattivi** è attivo nelle [impostazioni dell'editor](../settings/editor.md), Beutl salva e scarica automaticamente anche i progetti in background dopo un periodo di inattività.

## Lavorare con più finestre {/* #windows */}

Una singola istanza di Beutl può avere più finestre affiancate, ciascuna con il proprio progetto.

- **Nuova finestra**: **File > Nuova finestra** (disponibile anche nella palette dei comandi) apre una finestra con la schermata iniziale accanto a quella corrente. Non ha un tasto predefinito; assegnagliene uno nella mappa dei tasti.
- **Apri in una nuova finestra**: fai clic con il pulsante destro su un progetto nella barra laterale e scegli **Apri in una nuova finestra**. Un progetto che un'altra finestra mostra già porta in primo piano quella finestra. Un progetto di questa finestra viene prima salvato e chiuso qui, poi aperto in una nuova finestra accanto. La voce è nascosta per un repository non ancora clonato, e la schermata iniziale non ha barra laterale.
- **Avviare di nuovo Beutl**: avviando Beutl mentre è già in esecuzione si apre una finestra nell'istanza in esecuzione invece di un secondo processo, e un file `.bep` passato all'avvio si apre in una finestra. Questo vale per lo stesso utente, la stessa home di Beutl e la stessa cartella di installazione; una build di sviluppo o un altro `BEUTL_HOME` resta un processo a sé. Su macOS, riaprire l'app attiva quella in esecuzione, ma avviare direttamente l'eseguibile da un terminale salta questo comportamento e avvia un processo separato.
- **Chiudi finestra**: **File > Chiudi finestra** chiude la finestra in cui viene usato, e chiudere l'ultima finestra termina Beutl, anche su macOS. Usa `Alt + F4` su Windows e Linux e non ha un tasto predefinito su macOS. **Esci** chiude con tutte le finestre e mantiene `Cmd + Q` su macOS. Prima di preview.19, `Alt + F4` apparteneva a **Esci** su Windows e Linux; un tasto che hai assegnato tu a **Esci** viene mantenuto. Quando ci sono esportazioni in corso e viene chiusa una di più finestre, la domanda è **Interrompere l'esportazione e chiudere la finestra?** con **Interrompi e chiudi**.
- **Scene in una finestra separata**: **Scena > Apri in una finestra separata**, oppure il pulsante su una riga dell'elenco delle scene nella barra del titolo, mostra un'altra scena dello stesso progetto in una finestra propria accanto alla finestra principale, così puoi modificarle entrambe contemporaneamente. La finestra principale torna alla scena che mostrava prima, e il comando non è disponibile per l'ultima scena che la finestra principale possiede. Scegliere la scena nell'elenco delle scene, `Ctrl + Tab` o un link alla scena porta in primo piano la sua finestra. Chiudere quella finestra mostra di nuovo la scena nella finestra principale con lo stesso editor e la stessa cronologia di annullamento. Passando la finestra principale a un altro progetto, le finestre delle scene vengono nascoste, e tornando indietro vengono mostrate di nuovo; rimuovere la scena o chiudere il progetto chiude la finestra. Anche questo comando non ha un tasto predefinito.
- **Le finestre ritornano**: Beutl ricorda quali scene avevano finestre, e dove, nello stato della vista del progetto (la cartella `.beutl`), e le riapre quando apri il progetto. Dopo un arresto anomalo, la richiesta di ripristino offre una casella per il progetto di ogni finestra, e ciascuno ritorna in una finestra propria; le finestre delle scene ritornano come il progetto le aveva lasciate l'ultima volta che è stato chiuso, perché un arresto anomalo non le salva.

## Sorgenti {/* #source */}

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
