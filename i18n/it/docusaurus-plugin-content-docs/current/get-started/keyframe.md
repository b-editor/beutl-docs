---
title: Fotogrammi chiave
description: Come usare l'animazione a fotogrammi chiave in Beutl
sidebar_position: 6
---

In Beutl puoi animare le proprietà degli oggetti usando fotogrammi chiave ed espressioni.

Questa guida presuppone che tu conosca già il concetto di base di fotogramma chiave.

## Preparazione {/* #preparation */}

Per abilitare l'animazione su una proprietà:

1. Fai clic su ︙ (ellissi verticale) accanto alla proprietà che vuoi animare.
2. Seleziona **Modifica animazione nella vista in linea** oppure **Modifica animazione**.
3. L'animazione è abilitata e l'icona ︙ diventa ◇ (rombo). Fai clic con il pulsante destro sull'icona ◇ in qualsiasi momento per aprire il menu dell'animazione.

<video controls muted playsInline title="" src="_images/6.keyframe/enable-animation.mp4" />

## Aggiungere e rimuovere fotogrammi chiave {/* #addingremoving-keyframes */}

Per aggiungere un fotogramma chiave al fotogramma corrente, fai clic sull'icona ◇. Diventa ◆ per indicare che è presente un fotogramma chiave. Puoi aggiungere un fotogramma chiave anche trascinando un easing dall'elenco degli easing.

Fai di nuovo clic sull'icona ◆ per rimuovere il fotogramma chiave.

<video controls muted playsInline title="" src="_images/6.keyframe/edit-keyframe.mp4" />

## Spostarsi tra i fotogrammi chiave {/* #navigating-to-keyframes */}

Quando l'animazione è abilitata su una proprietà, accanto all'icona del fotogramma chiave compaiono i pulsanti di navigazione:

![Editor delle proprietà con l'animazione abilitata](_images/6.keyframe/property.png)

Fai clic su `<` o `>` per passare al fotogramma chiave precedente o successivo.

## Easing {/* #easing */}

![Preset di easing disponibili nella Libreria](../reference/tool-tabs/_images/easings.png)

![Fotogrammi chiave e una curva spline nell'Editor grafico](../reference/tool-tabs/_images/graph-editor.png)

Apri l'editor delle animazioni dal menu **Modifica animazione** per regolare le curve di easing. Per cambiare l'easing di un fotogramma chiave esistente, trascina un easing dall'elenco degli easing su di esso.

L'easing predefinito è l'easing spline, che permette di regolare con precisione accelerazione e decelerazione tramite i punti di controllo circolari verdi.

L'elenco degli easing comprende anche l'easing **Mantieni**, che mantiene un valore costante fino al fotogramma chiave successivo (interpolazione a gradini). Usalo quando vuoi passaggi istantanei da uno stato all'altro, senza movimento intermedio.

<video controls muted playsInline title="" src="_images/6.keyframe/easing.mp4" />

:::tip
Se un punto di controllo si sovrappone al marcatore di un fotogramma chiave ed è difficile da afferrare, tieni premuto `Alt` mentre trascini per spostare il punto di controllo.
:::

## Animare separatamente i componenti {/* #separate-components */}

Le proprietà con più valori, come X e Y di una posizione o i canali di un colore, condividono per impostazione predefinita un unico insieme di tempi ed easing dei fotogrammi chiave. Per dare a ciascun valore una propria animazione:

1. Fai clic su ︙ sulla proprietà. Se è già animata, fai invece clic con il pulsante destro su ◇.
2. Fai clic su __Separa componenti__.

Ogni componente ha quindi la propria riga e il proprio menu per fotogrammi chiave, easing ed espressioni. I fotogrammi chiave e l'easing esistenti vengono mantenuti. I punti e i rettangoli con valori relativi mantengono un selettore di unità condiviso, **Relativo (1 = 100%)** o **Assoluto (px)**.

__Unisci componenti__ mantiene il valore al tempo corrente e rimuove i fotogrammi chiave e le espressioni dei componenti. Annulla li ripristina.

Nell'[Editor grafico](../reference/tool-tabs/graph-editor.md#properties-with-multiple-components), l'interruttore a sinistra del pulsante timer di una proprietà fa la stessa cosa.

## Valori mostrati in una sola riga {/* #joined-rows */}

Alcuni valori che appartengono allo stesso gruppo sono memorizzati come proprietà separate, come X e Y di una Traslazione o Larghezza e Altezza di una forma. Il pannello delle proprietà li mostra in una sola riga con una casella per ciascuno, mentre la vista in linea e l'[Editor grafico](../reference/tool-tabs/graph-editor.md) li mostrano come un'unica corsia o riga con un canale per ogni valore. Ogni proprietà conserva comunque il proprio valore, i propri fotogrammi chiave e la propria espressione.

- Un valore digitato va alla sua proprietà e ne segue l'intervallo.
- Il ripristino e i comandi dei fotogrammi chiave della riga (il pulsante ◇, i pulsanti `<` e `>`, e la modifica o l'eliminazione dell'animazione) agiscono su tutti i valori come un unico passaggio di annullamento.
- Una riga accetta un'unica espressione che restituisce i valori insieme, come `new Point(Sin(Time) * 100, 0)` per una posizione o `new Size(Sin(Time) * 100, 100)` per una dimensione. I tre valori di una Rotazione 3D accettano un `System.Numerics.Vector3`, come `new System.Numerics.Vector3((float)Sin(Time) * 100, 100, 100)`.
- Nel menu della riga, **Copia percorso della proprietà** e **Copia codice GetProperty** aprono un sottomenu che elenca ciascuna proprietà.

Quando i valori differiscono per tempi dei fotogrammi chiave, easing o clock, oppure non condividono un'unica espressione, restano separati: il pannello delle proprietà li elenca come righe semplici, ad esempio **Larghezza** e **Altezza**, e la vista in linea e l'Editor grafico mostrano una corsia o una riga per ciascuno. Si uniscono di nuovo non appena coincidono. Puoi anche scegliere __Separa componenti__ dal menu della riga per mostrarli separati; questo cambia solo la vista e non crea un passaggio di annullamento. Per unirli di nuovo, scegli __Unisci componenti__ dal menu di una delle due righe. L'opzione è disponibile quando i valori hanno gli stessi tempi ed easing dei fotogrammi chiave e condividono una sola espressione oppure non ne hanno, e mantiene ogni valore e fotogramma chiave. In un grafo di nodi, ogni proprietà mantiene una riga e una porta proprie.

| Riga | Proprietà | Oggetti |
|-----|------------|---------|
| Posizione | X, Y | Traslazione, traslazione della Mappa di spostamento |
| Scala XY | Scala X, Scala Y | Scala, scala della Mappa di spostamento |
| Inclinazione | Inclinazione X, Inclinazione Y | Inclinazione |
| Rotazione | Rotazione X, Rotazione Y, Rotazione Z | Rotazione 3D |
| Centro | Centro X, Centro Y (e Centro Z) | Rotazione 3D, scala e rotazione della Mappa di spostamento |
| Dimensione | Larghezza, Altezza | Rettangolo, Ellisse, Rettangolo arrotondato, le loro geometrie, visualizzatori audio, Piano |
| Dimensione emettitore | Larghezza emettitore, Altezza emettitore | Emettitore di particelle |
| Dimensione di rendering | Larghezza di rendering, Altezza di rendering | Scena 3D |
| Dimensione texture | Larghezza texture, Altezza texture | Texture da oggetto grafico |
| Raggio | Raggio X, Raggio Y | Dilata, Erodi |
| Intensità | Intensità X, Intensità Y | Scuotimento |
| Frequenza base | Frequenza base X, Frequenza base Y | Pennello a rumore di Perlin |

Un'espressione unita viene salvata come un nuovo tipo di espressione, motivo per cui i progetti salvati da 2.0.0-preview.11 non si aprono nelle versioni precedenti. Vedi [Compatibilità delle versioni](./project-structure.md#version-compatibility).

## Eliminare l'animazione {/* #deleting-animation */}
Per eliminare tutti i fotogrammi chiave e disabilitare l'animazione, fai clic con il pulsante destro sull'icona ◇ e scegli __Elimina animazione__ dal menu.

Nelle scene complesse, eliminare le animazioni inutilizzate può migliorare la velocità di rendering.

## Espressioni {/* #expressions */}

Un'espressione calcola il valore di una proprietà con una riga di C#, come `Sin(Time) * 100`. Per impostarne una:

1. Fai clic su ︙ sulla proprietà. Se è animata, fai invece clic con il pulsante destro su ◇.
2. Fai clic su __Modifica espressione…__, digita l'espressione e confermala con ✓ oppure con `Ctrl + Invio` (`Cmd + Invio` su macOS).

Su una proprietà senza fotogrammi chiave, ︙ diventa quindi un'icona fx; fai clic su di essa per modificare di nuovo l'espressione. Confermare un'espressione vuota la rimuove, come fa __Elimina espressione__ nel menu.

La scheda **Aiuto** dell'editor elenca ciò che un'espressione può usare. Tra queste:

| Nome | Significato |
|------|---------|
| `Value` | Il valore della proprietà senza l'espressione: i suoi fotogrammi chiave al tempo corrente, oppure il valore impostato quando non ne ha |
| `ValueAtTime(time)` | Lo stesso a un altro tempo |
| `Time`, `Start`, `Duration` | Il tempo trascorso dall'inizio dell'elemento, l'inizio dell'elemento e la sua lunghezza, in secondi |
| `Progress` | A che punto dell'elemento si trova il tempo corrente, da `0` a `1` |
| `GetProperty<T>(path)`, `GetProperty<T>(path, time)` | Il valore di un'altra proprietà, ora o a un altro tempo. __Copia codice GetProperty__ nel menu di una proprietà ne copia la chiamata. |
| `Wiggle(frequency, amplitude, octaves = 1, seed = null)` | Uno scostamento casuale morbido |
| `WiggleValue(frequency, amplitude, octaves = 1, seed = null)` | `Value` con uno scostamento casuale morbido su ciascuno dei suoi componenti |
| `LoopOut(mode = LoopMode.Cycle, keyframes = 0)`, `LoopIn(mode = LoopMode.Cycle, keyframes = 0)` | I fotogrammi chiave ripetuti dopo l'ultimo, o prima del primo. Vedi [Ripetere i fotogrammi chiave](#looping-keyframes). |

I tempi sono in secondi dall'inizio dell'elemento, come `Time`. `Value + 10` alza un'animazione di 10, e `ValueAtTime(Time - 0.5)` segue l'animazione della proprietà stessa con mezzo secondo di ritardo.

Per collegare una proprietà a un'altra senza digitare la chiamata, scegli __Collega a un'altra proprietà__ nel suo menu, poi fai clic sulla proprietà da collegare, anche su un altro elemento. È possibile scegliere solo proprietà con lo stesso tipo di valore, e `Esc` annulla. Beutl imposta l'espressione sulla chiamata `GetProperty` corrispondente; __Elimina espressione__ rimuove il collegamento. La voce compare mentre è in modifica un solo elemento.

`Wiggle` cambia circa `frequency` volte al secondo e resta entro `amplitude` in entrambe le direzioni, quindi `Value + Wiggle(2, 10)` scuote un valore fino a 10 attorno alla sua animazione. Più `octaves`, fino a 16, aggiungono dettaglio più fine. Ogni proprietà oscilla a modo suo, e oscilla allo stesso modo nell'anteprima e nell'esportazione. Per far oscillare insieme più proprietà, assegna loro lo stesso `seed`.

`Wiggle` restituisce un singolo numero, e le chiamate con gli stessi argomenti restituiscono lo stesso numero, quindi aggiungerlo sia a X sia a Y sposta una posizione solo lungo una diagonale. `WiggleValue(frequency, amplitude, octaves = 1, seed = null)` restituisce `Value` con uno scostamento separato su ciascuno dei suoi componenti, quindi `WiggleValue(2, 40)` su una posizione sposta X e Y in modo indipendente, ciascuno fino a 40. Funziona con i numeri e con i valori composti da numeri, come posizioni, dimensioni, rettangoli e colori, e interrompe l'espressione con un errore sugli altri tipi di valori. Un colore fa oscillare rosso, verde e blu fino a `amplitude` sulla scala da 0 a 255 e mantiene l'opacità. Su un singolo numero, `WiggleValue(2, 10)` dà lo stesso risultato di `Value + Wiggle(2, 10)`.

In una riga che unisce più valori, `Value` li contiene insieme, ad esempio come un `Point` per una posizione, quindi `Value + new Point(10, 0)` sposta di 10 pixel a destra una posizione animata.

### Fotogrammi chiave ed espressione insieme {/* #keyframes-and-expressions */}

Una proprietà può avere contemporaneamente fotogrammi chiave ed espressione. Aggiungere fotogrammi chiave a una proprietà con un'espressione mantiene l'espressione, e il primo fotogramma chiave assume il valore sottostante, quindi sullo schermo non cambia nulla. Impostare un'espressione mantiene i fotogrammi chiave. È l'espressione a decidere il valore; scrivi `Value` al suo interno per basarti sui fotogrammi chiave.

Il pulsante della proprietà mostra allora il ◇ con un piccolo badge fx, e il suo suggerimento indica che entrambi sono impostati. Un clic su di esso aggiunge o rimuove comunque il fotogramma chiave sull'indicatore di riproduzione, e un clic con il pulsante destro apre il menu. Nell'[Editor grafico](../reference/tool-tabs/graph-editor.md), anche l'albero delle proprietà contrassegna con fx una proprietà che ha un'espressione.

### Ripetere i fotogrammi chiave {/* #looping-keyframes */}

`LoopOut` ripete i fotogrammi chiave di una proprietà dopo l'ultimo, e `LoopIn` prima del primo, così pochi fotogrammi chiave possono mantenere un movimento per tutta la durata dell'elemento. Imposta una delle due come espressione di una proprietà con fotogrammi chiave:

- `LoopOut(mode = LoopMode.Cycle, keyframes = 0)`
- `LoopIn(mode = LoopMode.Cycle, keyframes = 0)`

`LoopOut` restituisce `Value` fino all'ultimo fotogramma chiave, e `LoopIn` dal primo fotogramma chiave in poi, quindi i fotogrammi chiave vengono riprodotti così come sono. `mode` sceglie come prosegue l'animazione oltre di essi:

- `LoopMode.Cycle`: riproduce i fotogrammi chiave ancora e ancora.
- `LoopMode.PingPong`: li riproduce alternativamente all'indietro e in avanti.
- `LoopMode.Offset`: li riproduce di nuovo, ogni volta partendo da dove era finita la volta precedente, così la variazione si accumula.
- `LoopMode.Continue`: continua a muoversi con la velocità e nella direzione che l'animazione ha all'ultimo fotogramma chiave, oppure al primo per `LoopIn`. Se l'animazione rallenta fino a fermarsi lì, il valore resta fermo.

`keyframes` limita il ciclo a quel numero di tempi di fotogrammi chiave dalla fine per `LoopOut`, o dall'inizio per `LoopIn`; `0` li usa tutti. Quando i componenti sono animati separatamente, o una riga unisce più valori, i tempi dei fotogrammi chiave di tutti vengono conteggiati insieme. Con meno di due tempi di fotogrammi chiave, entrambe le funzioni restituiscono `Value`.

Ad esempio:

- `LoopOut()` ripete l'intera animazione fino alla fine dell'elemento.
- `LoopOut(LoopMode.PingPong)` oscilla avanti e indietro tra il primo e l'ultimo fotogramma chiave.
- `LoopOut(LoopMode.Offset)` su una rotazione con fotogrammi chiave da `0` a `90` continua a ruotare di altri 90 gradi a ogni ripetizione.
- `LoopOut(LoopMode.Cycle, 2)` riproduce una volta i fotogrammi chiave iniziali e poi ripete solo gli ultimi due.
- `LoopIn(LoopMode.Continue)` mantiene un movimento prima del primo fotogramma chiave alla sua velocità iniziale.

`Offset` e `Continue` sommano i valori, quindi funzionano con i numeri e con i valori composti da numeri, come posizioni, dimensioni e colori. Sugli altri tipi di valori, come gli interruttori, interrompono l'espressione con un errore, e la proprietà mostra il suo valore senza l'espressione. `Cycle` e `PingPong` funzionano con ogni tipo di valore.

### Modificare sotto un'espressione {/* #editing-under-an-expression */}

Finché una proprietà ha un'espressione, il suo campo mostra il risultato dell'espressione, e puoi comunque modificare il valore sottostante:

- Un valore che digiti o scegli sostituisce il valore sotto l'espressione: il fotogramma chiave sull'indicatore di riproduzione oppure, tra due fotogrammi chiave, il successivo, o il valore impostato quando non ci sono fotogrammi chiave. Tra due fotogrammi chiave, il campo mostra il risultato al fotogramma chiave che modifica.
- Digitando in una casella di un punto, di una dimensione o di un rettangolo, oppure in una delle caselle R, G e B di una ruota dei colori, cambia solo quel componente del valore sotto l'espressione. Gli altri componenti mantengono i propri valori.
- Trascinando una casella si sposta il valore sotto l'espressione della quantità trascinata. Con `Value + 50` su `100`, il campo mostra `150`, e trascinandolo a `160` il valore diventa `110`.
- Quando fai clic in una casella per digitare, mostra il valore sotto l'espressione, e mostra di nuovo il risultato quando ne esci.

Questo vale per numeri, caselle di punti, dimensioni e rettangoli, colori e ruote dei colori della scheda [Color grading](../reference/tool-tabs/color-grading.md), interruttori, scelte, tempi, font ed easing. Gli editor che modificano un oggetto, come pennelli, penne, trasformazioni ed elenchi, e i campi di testo restano disabilitati finché è impostata un'espressione.

## Sorgenti {/* #source */}

- [`ComponentAnimations.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Animation/ComponentAnimations.cs)
- [`PropertyEditorMenu.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml)
- [`CombinedEditorAttribute.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Core/CombinedEditorAttribute.cs) / [`PropertyPair.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Editor.Components/PropertyEditors/ViewModels/PropertyPair.cs)
- [`ComponentExpression.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Engine/Engine/Expressions/ComponentExpression.cs)
- [`ExpressionGlobals.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals.cs) / [`ExpressionGlobals{T}.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals%7BT%7D.cs) / [`WiggleNoise.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/WiggleNoise.cs)
- [`ExpressionGlobals{T}.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals%7BT%7D.cs) / [`LoopMode.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Engine/LoopMode.cs) / [`KeyFrameContinuation.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Animation/KeyFrameContinuation.cs) / [`ComponentAnimations.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Animation/ComponentAnimations.cs) (`LoopOut`, `LoopIn`, and `WiggleValue`)
- [`VectorValues.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/PropertyEditors/VectorValues.cs) / [`GradingColorComponentsEditor.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/PropertyEditors/GradingColorComponentsEditor.cs) (editing one component under an expression)
- [`PropertyEditorMenu.axaml.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml.cs) / [`ExpressionEditorFlyout.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/PropertyEditors/Views/ExpressionEditorFlyout.cs) / [`PropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel.cs)
- [`Strings.resx`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Language/Strings.resx)
