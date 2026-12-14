---
title: Modificare gli elementi
description: 'Come aggiungere effetti e trasformazioni agli elementi, regolare i tempi, dividere e recuperare elementi danneggiati'
sidebar_position: 5
---

Questa pagina spiega come modificare gli elementi sulla timeline: aggiungere effetti e trasformazioni, regolare i tempi, dividere, rinominare e recuperare dati mancanti o danneggiati.

## Conoscenze preliminari {/* #prerequisite-knowledge */}

Questa pagina usa il termine **oggetto grafico**. Per i dettagli, vedi [Processo di rendering](../advanced/rendering-process.md).

![Editor della scena con un rettangolo selezionato](./_images/editor-overview.png)

## Aggiungere effetti {/* #adding-effects */}

Per prima cosa, seleziona l'elemento di destinazione sulla timeline per mostrarne le proprietà nell'editor delle proprietà a destra.

Per aggiungere un effetto direttamente a un oggetto grafico, fai clic sul pulsante `+` in **Effetti filtro** e scegli l'effetto da aggiungere.

<video controls muted playsInline title="" src="_images/5.edit-element/add-effect-in-property-editor.mp4" />

Puoi anche trascinare un effetto dalla Libreria su **Effetti filtro**.

<video controls muted playsInline title="" src="_images/5.edit-element/add-effect-via-library.mp4" />

## Trasformazione {/* #transform */}

Le trasformazioni permettono di spostare, ruotare, ridimensionare o distorcere un oggetto.

Per aggiungere una trasformazione direttamente a un oggetto grafico, fai clic sul pulsante `+` in **Trasformazione** e scegli il tipo di trasformazione.

Ogni nuovo oggetto include già le trasformazioni **Traslazione**, **Rotazione** e **Scala**, così puoi regolarne subito posizione, rotazione e scala. Facendo clic su `+` si aggiunge sempre un'ulteriore trasformazione invece di sostituire quelle esistenti. Vedi [Trasformazioni ed effetti](../reference/tool-tabs/element-property.md#transforms-and-effects).

### Modificare le trasformazioni nell'anteprima {/* #editing-transforms-on-the-preview */}

Quando lo strumento **Sposta** dell'anteprima è attivo e la riproduzione è ferma, Beutl mostra le maniglie di trasformazione attorno all'oggetto selezionato, così puoi regolarlo direttamente sullo schermo:

- Trascina il **centro** per spostarlo (aggiunge o aggiorna una trasformazione `Translate`).
- Trascina una maniglia d'**angolo o di lato** per ridimensionarlo (aggiunge o aggiorna una trasformazione `Scale`).
- Trascina la maniglia di **rotazione**, appena fuori da un angolo, per ruotarlo (aggiunge o aggiorna una trasformazione `Rotation`).

Trascinando una maniglia, la trasformazione corrispondente viene aggiunta automaticamente se l'oggetto non ne ha già una. Le trasformazioni collocate all'interno di un effetto filtro non possono essere modificate dall'anteprima. Le maniglie compaiono anche sopra l'[anteprima HDR](../settings/preview.md#hdr-preview). Sul trackpad di macOS, l'aggancio della rotazione con `Maiusc` offre un [feedback aptico](../reference/tool-tabs/timeline.md#trackpad-haptic-feedback).

<video controls muted playsInline title="" src="_images/5.edit-element/add-transform.mp4" />

## Scegliere le destinazioni di riferimento {/* #reference-targets */}

Le proprietà che fanno riferimento a una scena, un oggetto grafico, un effetto, una trasformazione o un pennello esistenti mostrano un selettore di destinazione. Fai clic sul campo della destinazione e scegli dall'elenco un oggetto compatibile, oppure fai di nuovo clic sul campo per chiudere l'elenco senza apportare modifiche. I riferimenti a una scena elencano tutte le scene del progetto, compresa quella che stai modificando; una scena che mostra sé stessa disegna [una copia di sé stessa](../reference/library/references/scene-reference-video.md#referenced-scene-referencedscene). I riferimenti a oggetti elencano le destinazioni compatibili all'interno della scena corrente, e le destinazioni che causerebbero un riferimento circolare vengono escluse automaticamente.

Il campo mostra il nome della destinazione referenziata. Per cancellarla, apri il menu a tre puntini e scegli **Rimuovi riferimento**. Selezionando una destinazione si crea un collegamento all'oggetto esistente anziché una copia.

## Unità delle proprietà e campi del tempo {/* #property-units-and-time-fields */}

Quando una proprietà definisce un'unità, la sua etichetta mostra **(%)** per le percentuali, **(°)** per i gradi o **(×)** per i rapporti. Queste unità compaiono anche negli editor delle porte dei nodi (ad esempio, la scala 2D usa le percentuali mentre la scala 3D usa i rapporti).

Le proprietà temporali continuano a mostrare e ad accettare stringhe di tempo formattate come `00:00:01.500`. Anche se preview.9 memorizza internamente il tempo dei media come numero intero di flick, non devi inserire valori in flick in questi campi.

## Modificare il tempo di un elemento {/* #editing-element-time */}

Trascina un elemento o i suoi bordi sulla timeline per cambiarne l'inizio e la durata.

Durante il trascinamento, gli elementi si agganciano automaticamente ai bordi degli altri elementi, all'indicatore di riproduzione, ai marcatori, all'inizio e alla fine della scena e alle linee della griglia BPM quando nelle vicinanze non c'è un bersaglio di aggancio più vicino. Attiva o disattiva l'aggancio con il pulsante **Aggancio** sopra le intestazioni dei livelli oppure con **Aggancio** nel menu contestuale dell'area vuota della timeline. Tieni premuto `Alt` durante il trascinamento per disattivare temporaneamente l'aggancio; tenendo premuto `Alt` mentre trascini il corpo di un elemento, lo duplichi. Vedi [Posizionare, spostare e ridimensionare](../reference/tool-tabs/timeline.md#placing-moving-and-resizing).

<video controls muted playsInline title="" src="_images/5.edit-element/move-element.mp4" />

## Dividere gli elementi {/* #splitting-elements */}

Per dividere un elemento, fai clic con il pulsante destro su di esso sulla timeline e seleziona Dividi dal menu contestuale, oppure premi `Ctrl + K` (`Cmd + K` su macOS) per dividere l'elemento selezionato al fotogramma corrente.

![Dividere gli elementi](_images/5.edit-element/split-element.webp)

Per dividere automaticamente un elemento audio negli intervalli di silenzio, fai clic con il pulsante destro su di esso e seleziona **Dividi automaticamente per silenzio…**. Vedi [Dividi automaticamente per silenzio](../reference/tool-tabs/silence-split.md).

## Rinominare gli elementi {/* #renaming-elements */}

Puoi cambiare il nome e il colore di un elemento dal suo menu contestuale.

Per rinominare rapidamente un elemento, premi `F2` (`Invio` su macOS) oppure fai doppio clic sul suo corpo. Nota che il doppio clic su una transizione o su un confine condiviso tra elementi adiacenti esegue invece un'[operazione di transizione](../reference/tool-tabs/transition.md).

## Ricollegare i media mancanti {/* #relinking-missing-media */}

Se un file sorgente è stato spostato o non si trova, fai clic su **Apri strumento di riparazione** nella notifica dei media mancanti. La scheda [Ricollega media mancanti](../reference/tool-tabs/missing-media.md) permette di scegliere i file sostitutivi, esaminare le corrispondenze suggerite per gli altri file mancanti e applicare le correzioni.

## Recuperare gli elementi danneggiati {/* #recovering-damaged-elements */}

Se i dati di un elemento sono danneggiati o richiedono un'estensione mancante, le parti illeggibili compaiono come elementi o oggetti segnaposto. Quando Beutl può conservare in sicurezza i dati non riconosciuti, l'elemento resta modificabile e mantiene quei dati al salvataggio, comprese le proprietà comuni supportate sui segnaposto.

Se il salvataggio rischiasse di far perdere dati caricati, Beutl protegge il file originale rendendo l'elemento di sola lettura e consentendo solo la rimozione o la sostituzione del contenuto illeggibile. Ripristina l'estensione mancante o il file danneggiato e riapri il progetto, oppure ripara il contenuto interessato; il resto della scena resta modificabile.

## Sorgenti {/* #source */}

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
