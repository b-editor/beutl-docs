---
title: Struttura del progetto
description: Spiegazione dei file generati in un progetto Beutl
sidebar_position: 3
---

Quando crei un progetto chiamato `MyProject`, Beutl crea questa struttura di directory:

```text
MyProject/
├── MyProject.bep
└── MyProject/
    └── MyProject.scene
```

I dati di progetto, scena ed elemento sono in JSON. I media e i metadati di Git hanno formati propri.

## `MyProject.bep` {/* #myprojectbep */}

Il file di progetto registra le scene presenti nel progetto.

## `MyProject.palettes.json` {/* #palettes-file */}

Le [palette di colori](../reference/tool-tabs/element-property.md#picking-colors-and-palettes) del progetto, quelle salvate con **Salva in questo progetto**, sono conservate in questo file accanto al file di progetto anziché al suo interno, perché il file di progetto contiene solo ciò che il progetto renderizza. Beutl crea il file quando viene salvata la prima palette di questo tipo e lo rimuove con l'ultima.

## `MyProject.scene` {/* #myprojectscene */}

Il file della scena memorizza dimensione, frequenza fotogrammi, frequenza di campionamento, [disposizione degli altoparlanti](./multichannel-audio.md), temporizzazione, volume master della scena e gli elementi sulla sua timeline. Ogni scena di un progetto ha una propria frequenza fotogrammi, una propria frequenza di campionamento e una propria disposizione degli altoparlanti.

## `*.belm` {/* #belm */}

Ogni file di elemento memorizza la posizione sulla timeline, la durata, il livello, il nome e le impostazioni per disegno, suono ed effetti.

## `.beutl` {/* #beutl */}

Beutl memorizza qui lo stato locale dell'interfaccia, comprese la disposizione del dock e lo stato della vista dell'editor, e la miniatura che la schermata iniziale mostra per il progetto, in `.beutl/thumbnails`.

Quando un progetto viene chiuso, Beutl registra la scena che era selezionata in `.beutl/view-state/<nome del file di progetto>.config`, e alla volta successiva il progetto si apre su quella scena. Senza una registrazione, o quando il progetto non contiene più quella scena, il progetto si apre sull'ultima scena. La registrazione viene scritta solo alla chiusura del progetto, quindi dopo un arresto anomalo il progetto si apre sulla scena dell'ultima chiusura regolare.

## File di Git {/* #git-files */}

Quando il [controllo di versione](../reference/tool-tabs/version-control.md) è abilitato, il progetto usa un repository Git standard. Un repository creato per il progetto ha una directory `.git`; un progetto all'interno di un repository esistente può usare quel repository che lo contiene.

Lo stato locale dell'interfaccia in `.beutl` è escluso dalla cronologia del progetto. Vedi [Controllo di versione](../reference/tool-tabs/version-control.md) per registrare e ripristinare le versioni.

## File modificati fuori da Beutl {/* #changed-on-disk */}

Un altro programma, come Git, uno strumento di sincronizzazione o gli strumenti propri di un agente IA, può riscrivere un file di scena o di elemento mentre il progetto è aperto. Beutl lo verifica quando il progetto viene mostrato di nuovo e prima di ogni salvataggio, compreso il salvataggio automatico.

- Quando il progetto viene mostrato di nuovo e la scena non ha modifiche non salvate, Beutl rilegge i file e lo segnala. Puoi annullare l'operazione come un unico passaggio.
- Quando la scena ha modifiche non salvate, i file non possono essere letti o la modifica riguarda un elemento bloccato, l'avviso **Modificato su disco** offre **Rileggi** e **Sovrascrivi**. Lo stesso avviso compare al posto di un salvataggio che sovrascriverebbe l'altra modifica.

Il file di progetto (`.bep`), compreso l'elenco delle sue scene, non viene riletto.

## Compatibilità delle versioni {/* #version-compatibility */}

**I progetti salvati in 2.0.0-preview.17 o successiva richiedono 2.0.0-preview.17 o successiva.** Se devi aprire un progetto in preview.16 o precedente, esegui il backup dell'intera cartella del progetto prima di aggiornare.

- **preview.20 (minimo: 2.0.0-preview.17)**: la versione minima non è cambiata, quindi i progetti salvati in preview.20 si aprono ancora in preview.17. Le versioni precedenti a preview.20 ignorano l'**Origine del contorno** di [Estrusione](../reference/library/3d-objects/extrusion.md) ed estrudono solo forme e testo.
- **preview.18 (minimo: 2.0.0-preview.17)**: la versione minima non è cambiata, quindi preview.17 apre i progetti salvati in preview.18. Ignora le nuove impostazioni di smusso e di disegno 2D di una [Estrusione](../reference/library/3d-objects/extrusion.md) e non può disegnare una scena che [mostra sé stessa](../reference/library/references/scene-reference-video.md#referenced-scene-referencedscene).
- **preview.17 (minimo: 2.0.0-preview.17)**: frequenza fotogrammi, frequenza di campionamento e disposizione degli altoparlanti sono passate dal livello del progetto alle singole scene. La versione minima è stata alzata perché preview.16 e precedenti leggevano questi valori dal file di progetto e altrimenti avrebbero riprodotto tutte le scene a 30 fps, 44,1 kHz e stereo. Quando preview.17 apre un progetto più vecchio, le scene prive di impostazioni proprie ereditano i valori del progetto, e il primo salvataggio aggiorna i campi della versione nel file di progetto.
- **preview.16 (minimo: 2.0.0-preview.15)**: le espressioni sui componenti separati ora possono fare riferimento a `Value` e `ValueAtTime`, che preview.14 e precedenti scartano al salvataggio. Vedi [Separare i componenti](./keyframe.md#separate-components).
- **preview.11 – preview.15 (minimo: 2.0.0-preview.11)**: le righe di proprietà unite (come X e Y della Traslazione) salvano la loro espressione in un nuovo formato che le versioni precedenti perderebbero al salvataggio. I file di progetto, scena ed elemento registrano la versione minima richiesta, così le build più vecchie rifiutano di aprirli, anche se non viene usata alcuna espressione unita. Vedi [Valori mostrati in una sola riga](./keyframe.md#joined-rows).
- **preview.10**: l'ordine di disegno dell'effetto [Contorno](../reference/library/filter-effects/stroke.md) è passato da `Style` all'**Ordine del contorno** della penna. I valori `Style` salvati vengono convertiti al caricamento, ma le versioni precedenti ignorano la nuova impostazione e disegnano i tratti sopra il contenuto. Poiché l'**Ordine del contorno** non è animabile, le proprietà `Style` animate vengono caricate con il loro valore di base.
- **preview.9**: i tempi della timeline e dei media sono memorizzati internamente come numeri interi di flick (le stringhe di tempo legacy vengono convertite al caricamento, mentre l'editor continua a mostrare tempi leggibili). Da preview.9 a preview.16, frequenza fotogrammi e frequenza di campionamento erano memorizzate come impostazioni del progetto, preservando le frequenze fotogrammi frazionarie come numeri razionali.

## Documenti correlati {/* #related-documents */}

- [Creare un progetto](./create-project.md)
- [Controllo di versione](../reference/tool-tabs/version-control.md)
- [Recuperare gli elementi danneggiati](./edit-element.md#recovering-damaged-elements)

## Sorgenti {/* #source */}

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
