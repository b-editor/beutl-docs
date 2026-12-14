---
title: Keyframes
description: So verwenden Sie die Keyframe-Animation in Beutl
sidebar_position: 6
---

In Beutl können Sie Eigenschaften von Objekten mit Keyframes und Ausdrücken animieren.

Diese Anleitung setzt voraus, dass Ihnen das Grundkonzept von Keyframes bereits vertraut ist.

## Vorbereitung {/* #preparation */}

So aktivieren Sie die Animation für eine Eigenschaft:

1. Klicken Sie neben der Eigenschaft, die Sie animieren möchten, auf das Symbol ︙ (vertikale Auslassungspunkte).
2. Wählen Sie **Animation in Inline-Ansicht bearbeiten** oder **Animation bearbeiten**.
3. Die Animation ist nun aktiviert, und das Symbol ︙ wird zu ◇ (Raute). Mit einem Rechtsklick auf das Symbol ◇ öffnen Sie jederzeit das Animationsmenü.

<video controls muted playsInline title="" src="_images/6.keyframe/enable-animation.mp4" />

## Keyframes hinzufügen und entfernen {/* #addingremoving-keyframes */}

Um am aktuellen Frame einen Keyframe hinzuzufügen, klicken Sie auf das Symbol ◇. Es wechselt zu ◆ und zeigt damit an, dass ein Keyframe vorhanden ist. Einen Keyframe können Sie auch hinzufügen, indem Sie einen Easing-Eintrag aus der Easing-Liste per Drag-and-drop ablegen.

Klicken Sie erneut auf das Symbol ◆, um den Keyframe zu entfernen.

<video controls muted playsInline title="" src="_images/6.keyframe/edit-keyframe.mp4" />

## Zu Keyframes navigieren {/* #navigating-to-keyframes */}

Ist für eine Eigenschaft die Animation aktiviert, erscheinen neben dem Keyframe-Symbol Navigationsschaltflächen:

![Navigationsschaltflächen im Eigenschafteneditor bei aktivierter Animation](_images/6.keyframe/property.png)

Mit `<` oder `>` springen Sie zum vorherigen bzw. nächsten Keyframe.

## Easing {/* #easing */}

![Easing-Voreinstellungen in der Bibliothek](../reference/tool-tabs/_images/easings.png)

![Keyframes und eine Spline-Kurve im Graph-Editor](../reference/tool-tabs/_images/graph-editor.png)

Öffnen Sie den Animationseditor über das Menü **Animation bearbeiten**, um Easing-Kurven anzupassen. Um das Easing eines vorhandenen Keyframes zu ändern, ziehen Sie einen Eintrag aus der Easing-Liste per Drag-and-drop darauf.

Das Standard-Easing ist das Spline-Easing, mit dem Sie Beschleunigung und Verzögerung über die grünen runden Kontrollpunkte fein einstellen können.

Die Easing-Liste enthält außerdem das Easing **Hold**, das einen Wert bis zum nächsten Keyframe konstant hält (stufenweise Interpolation). Verwenden Sie es, wenn Zustände sofort und ohne Zwischenbewegung wechseln sollen.

<video controls muted playsInline title="" src="_images/6.keyframe/easing.mp4" />

:::tip
Überlappt ein Kontrollpunkt eine Keyframe-Markierung und lässt sich schwer greifen, halten Sie beim Ziehen `Alt` gedrückt, um den Kontrollpunkt zu verschieben.
:::

## Komponenten getrennt animieren {/* #separate-components */}

Eigenschaften mit mehreren Werten, etwa X und Y einer Position oder die Kanäle einer Farbe, teilen sich standardmäßig einen Satz von Keyframe-Zeiten und Easings. So geben Sie jedem Wert eine eigene Animation:

1. Klicken Sie bei der Eigenschaft auf ︙. Ist sie bereits animiert, klicken Sie stattdessen mit der rechten Maustaste auf ◇.
2. Klicken Sie auf __Komponenten trennen__.

Jede Komponente hat dann eine eigene Zeile und ein eigenes Menü für Keyframes, Easing und Ausdrücke. Vorhandene Keyframes und Easings bleiben erhalten. Punkte und Rechtecke mit relativen Werten behalten eine gemeinsame Einheitenauswahl, **Relativ (1 = 100 %)** oder **Absolut (px)**.

__Komponenten zusammenführen__ behält den Wert zur aktuellen Zeit und entfernt die Keyframes und Ausdrücke der Komponenten. Mit Rückgängig stellen Sie sie wieder her.

Im [Graph-Editor](../reference/tool-tabs/graph-editor.md#properties-with-multiple-components) bewirkt der Schalter links neben der Timer-Schaltfläche einer Eigenschaft dasselbe.

## In einer Zeile angezeigte Werte {/* #joined-rows */}

Manche zusammengehörigen Werte werden als getrennte Eigenschaften gespeichert, etwa X und Y einer Verschiebung oder Breite und Höhe einer Form. Das Eigenschaftenfenster zeigt sie in einer Zeile mit je einem Feld, und die Inline-Ansicht sowie der [Graph-Editor](../reference/tool-tabs/graph-editor.md) zeigen sie als eine Spur bzw. Zeile mit je einem Kanal pro Wert. Jede Eigenschaft behält weiterhin ihren eigenen Wert, ihre eigenen Keyframes und ihren eigenen Ausdruck.

- Ein eingegebener Wert geht an seine eigene Eigenschaft und folgt deren Wertebereich.
- Zurücksetzen und die Keyframe-Befehle der Zeile (die Schaltfläche ◇, die Schaltflächen `<` und `>` sowie das Bearbeiten oder Löschen der Animation) wirken als ein einziger Rückgängig-Schritt auf alle Werte.
- Eine Zeile nimmt einen Ausdruck entgegen, der die Werte gemeinsam zurückgibt, etwa `new Point(Sin(Time) * 100, 0)` für eine Position oder `new Size(Sin(Time) * 100, 100)` für eine Größe. Die drei Werte einer Rotation 3D nehmen einen `System.Numerics.Vector3` entgegen, etwa `new System.Numerics.Vector3((float)Sin(Time) * 100, 100, 100)`.
- Im Menü der Zeile öffnen **Eigenschaftspfad kopieren** und **GetProperty-Code kopieren** ein Untermenü, das jede Eigenschaft auflistet.

Unterscheiden sich die Werte in Keyframe-Zeiten, Easings oder Zeitgeber oder teilen sie keinen gemeinsamen Ausdruck, stehen sie für sich: Das Eigenschaftenfenster listet sie dann als einfache Zeilen auf, etwa **Breite** und **Höhe**, und die Inline-Ansicht sowie der Graph-Editor zeigen für jeden eine Spur oder Zeile. Sobald sie wieder übereinstimmen, werden sie erneut zusammengeführt. Sie können auch im Menü der Zeile __Komponenten trennen__ wählen, um sie getrennt darzustellen; das ändert nur die Ansicht und erzeugt keinen Rückgängig-Schritt. Um sie wieder zusammenzuführen, wählen Sie im Menü einer der beiden Zeilen __Komponenten zusammenführen__. Das ist möglich, solange die Werte dieselben Keyframe-Zeiten und Easings haben und einen gemeinsamen Ausdruck teilen oder keinen haben, und es behält jeden Wert und jeden Keyframe bei. In einem Knotengraphen behält jede Eigenschaft eine eigene Zeile und einen eigenen Port.

| Zeile | Eigenschaften | Objekte |
|-------|---------------|---------|
| Position | X, Y | Verschiebung, Verschiebung der Verschiebungsmap |
| Skalierung XY | Skalierung X, Skalierung Y | Skalierung, Skalierung der Verschiebungsmap |
| Neigung | Neigung X, Neigung Y | Neigung |
| Rotation | Rotation X, Rotation Y, Rotation Z | Rotation 3D |
| Mitte | Mitte X, Mitte Y (und Mitte Z) | Rotation 3D, Skalierung und Rotation der Verschiebungsmap |
| Größe | Breite, Höhe | Rechteck, Ellipse, Abgerundetes Rechteck, deren Geometrien, Audio-Visualisierungen, Ebene |
| Emittergröße | Emitterbreite, Emitterhöhe | Partikelemitter |
| Rendergröße | Renderbreite, Renderhöhe | 3D-Szene |
| Texturgröße | Texturbreite, Texturhöhe | Drawable-Textur |
| Radius | Radius X, Radius Y | Dilatation, Erosion |
| Stärke | Stärke X, Stärke Y | Wackeln |
| Basisfrequenz | Basisfrequenz X, Basisfrequenz Y | Perlin-Rauschen-Pinsel |

Ein verbundener Ausdruck wird als neue Art von Ausdruck gespeichert. Deshalb lassen sich mit 2.0.0-preview.11 gespeicherte Projekte in früheren Versionen nicht öffnen. Siehe [Versionskompatibilität](./project-structure.md#version-compatibility).

## Animation löschen {/* #deleting-animation */}

Um alle Keyframes zu löschen und die Animation zu deaktivieren, klicken Sie mit der rechten Maustaste auf das Symbol ◇ und wählen im Menü __Animation löschen__.

In komplexen Szenen kann das Löschen nicht verwendeter Animationen die Rendergeschwindigkeit verbessern.

## Ausdrücke {/* #expressions */}

Ein Ausdruck berechnet den Wert einer Eigenschaft mit einer Zeile C#, etwa `Sin(Time) * 100`. So legen Sie einen fest:

1. Klicken Sie bei der Eigenschaft auf ︙. Ist sie animiert, klicken Sie stattdessen mit der rechten Maustaste auf ◇.
2. Klicken Sie auf __Ausdruck bearbeiten…__, geben Sie den Ausdruck ein und bestätigen Sie ihn mit ✓ oder `Ctrl + Enter` (unter macOS `Cmd + Enter`).

Bei einer Eigenschaft ohne Keyframes wird ︙ danach zu einem fx-Symbol; klicken Sie darauf, um den Ausdruck erneut zu bearbeiten. Das Bestätigen eines leeren Ausdrucks entfernt ihn, ebenso wie __Ausdruck löschen__ im Menü.

Der Tab **Hilfe** des Editors listet auf, was ein Ausdruck verwenden kann. Dazu gehören:

| Name | Bedeutung |
|------|-----------|
| `Value` | Der Wert der Eigenschaft ohne den Ausdruck: ihre Keyframes zur aktuellen Zeit oder, wenn sie keine hat, ihr festgelegter Wert |
| `ValueAtTime(time)` | Dasselbe zu einer anderen Zeit |
| `Time`, `Start`, `Duration` | Die Zeit seit dem Start des Elements, der Start des Elements und seine Länge, in Sekunden |
| `Progress` | Wie weit die aktuelle Zeit im Element fortgeschritten ist, von `0` bis `1` |
| `GetProperty<T>(path)`, `GetProperty<T>(path, time)` | Der Wert einer anderen Eigenschaft, jetzt oder zu einer anderen Zeit. __GetProperty-Code kopieren__ im Menü einer Eigenschaft kopiert den passenden Aufruf. |
| `Wiggle(frequency, amplitude, octaves = 1, seed = null)` | Ein sanfter Zufallsversatz |
| `WiggleValue(frequency, amplitude, octaves = 1, seed = null)` | `Value` mit einem sanften Zufallsversatz auf jeder seiner Komponenten |
| `LoopOut(mode = LoopMode.Cycle, keyframes = 0)`, `LoopIn(mode = LoopMode.Cycle, keyframes = 0)` | Die Keyframes, nach dem letzten bzw. vor dem ersten wiederholt. Siehe [Keyframes wiederholen](#looping-keyframes). |

Zeiten sind wie bei `Time` Sekunden seit dem Start des Elements. `Value + 10` hebt eine Animation um 10 an, und `ValueAtTime(Time - 0.5)` folgt der eigenen Animation der Eigenschaft eine halbe Sekunde verzögert.

Um eine Eigenschaft mit einer anderen zu verknüpfen, ohne den Aufruf einzutippen, wählen Sie in ihrem Menü __Mit anderer Eigenschaft verknüpfen__ und klicken dann auf die Eigenschaft, mit der verknüpft werden soll – auch auf einem anderen Element. Es lassen sich nur Eigenschaften mit demselben Werttyp auswählen, und `Esc` bricht ab. Beutl setzt den Ausdruck auf den passenden Aufruf von `GetProperty`; __Ausdruck löschen__ entfernt die Verknüpfung. Der Eintrag erscheint, während ein einzelnes Element bearbeitet wird.

`Wiggle` ändert sich etwa `frequency`-mal pro Sekunde und bleibt in beide Richtungen innerhalb von `amplitude`, sodass `Value + Wiggle(2, 10)` einen Wert um bis zu 10 um seine Animation herum wackeln lässt. Mehr `octaves` (bis zu 16) fügen feinere Details hinzu. Jede Eigenschaft wackelt auf ihre eigene Weise, und zwar in der Vorschau und im Export gleich. Damit mehrere Eigenschaften gemeinsam wackeln, geben Sie ihnen denselben `seed`.

`Wiggle` liefert eine einzelne Zahl, und Aufrufe mit denselben Argumenten liefern dieselbe. Addieren Sie sie zu X und Y, bewegt sich eine Position daher nur entlang einer Diagonalen. `WiggleValue(frequency, amplitude, octaves = 1, seed = null)` gibt `Value` mit einem eigenen Versatz auf jeder Komponente zurück, sodass `WiggleValue(2, 40)` auf einer Position X und Y unabhängig voneinander um jeweils bis zu 40 bewegt. Es funktioniert bei Zahlen und bei aus Zahlen bestehenden Werten wie Positionen, Größen, Rechtecken und Farben und bricht den Ausdruck bei anderen Werttypen mit einem Fehler ab. Eine Farbe wackelt in Rot, Grün und Blau um bis zu `amplitude` auf ihrer Skala von 0 bis 255 und behält ihre Deckkraft. Bei einer einzelnen Zahl liefert `WiggleValue(2, 10)` dasselbe Ergebnis wie `Value + Wiggle(2, 10)`.

In einer Zeile, die mehrere Werte verbindet, enthält `Value` sie gemeinsam, etwa als `Point` bei einer Position, sodass `Value + new Point(10, 0)` eine animierte Position um 10 Pixel nach rechts verschiebt.

### Keyframes und ein Ausdruck gleichzeitig {/* #keyframes-and-expressions */}

Eine Eigenschaft kann gleichzeitig Keyframes und einen Ausdruck haben. Wenn Sie einer Eigenschaft mit Ausdruck Keyframes hinzufügen, bleibt der Ausdruck erhalten, und der erste Keyframe übernimmt den Wert darunter, sodass sich auf dem Bildschirm nichts ändert. Wenn Sie einen Ausdruck setzen, bleiben die Keyframes erhalten. Der Ausdruck bestimmt den Wert; schreiben Sie `Value` hinein, um auf den Keyframes aufzubauen.

Die Schaltfläche der Eigenschaft zeigt dann ◇ mit einem kleinen fx-Zeichen, und ihr Tooltip weist darauf hin, dass beides gesetzt ist. Ein Klick darauf fügt weiterhin den Keyframe an der Abspielposition hinzu oder entfernt ihn, und ein Rechtsklick öffnet das Menü. Auch im [Graph-Editor](../reference/tool-tabs/graph-editor.md) kennzeichnet der Eigenschaftenbaum eine Eigenschaft mit Ausdruck mit fx.

### Keyframes wiederholen {/* #looping-keyframes */}

`LoopOut` wiederholt die Keyframes einer Eigenschaft nach dem letzten Keyframe und `LoopIn` vor dem ersten, sodass wenige Keyframes eine Bewegung über das gesamte Element aufrechterhalten können. Setzen Sie eine der beiden als Ausdruck einer Eigenschaft mit Keyframes:

- `LoopOut(mode = LoopMode.Cycle, keyframes = 0)`
- `LoopIn(mode = LoopMode.Cycle, keyframes = 0)`

`LoopOut` gibt bis zum letzten Keyframe `Value` zurück und `LoopIn` ab dem ersten Keyframe, sodass die Keyframes unverändert abgespielt werden. `mode` legt fest, wie die Animation darüber hinaus weitergeht:

- `LoopMode.Cycle`: Spielt die Keyframes immer wieder ab.
- `LoopMode.PingPong`: Spielt sie abwechselnd rückwärts und vorwärts ab.
- `LoopMode.Offset`: Spielt sie erneut ab, wobei jeder Durchlauf dort beginnt, wo der vorige endete, sodass sich die Änderung aufsummiert.
- `LoopMode.Continue`: Bewegt sich mit der Geschwindigkeit und in der Richtung weiter, die die Animation am letzten Keyframe hat (bei `LoopIn` am ersten). Läuft die Animation dort sanft aus, bleibt der Wert stehen.

`keyframes` beschränkt die Schleife auf so viele Keyframe-Zeiten vom Ende (bei `LoopOut`) bzw. vom Anfang (bei `LoopIn`); `0` verwendet alle. Werden Komponenten getrennt animiert oder verbindet eine Zeile mehrere Werte, zählen die Keyframe-Zeiten aller zusammen. Bei weniger als zwei Keyframe-Zeiten geben beide Funktionen `Value` zurück.

Zum Beispiel:

- `LoopOut()` wiederholt die gesamte Animation, bis das Element endet.
- `LoopOut(LoopMode.PingPong)` pendelt zwischen dem ersten und dem letzten Keyframe hin und her.
- `LoopOut(LoopMode.Offset)` bei einer von `0` bis `90` animierten Rotation dreht sich bei jedem Durchlauf um weitere 90 Grad weiter.
- `LoopOut(LoopMode.Cycle, 2)` spielt die früheren Keyframes einmal ab und wiederholt dann nur die letzten zwei.
- `LoopIn(LoopMode.Continue)` setzt eine Bewegung vor dem ersten Keyframe mit ihrer Anfangsgeschwindigkeit fort.

`Offset` und `Continue` summieren Werte auf und funktionieren daher bei Zahlen und aus Zahlen bestehenden Werten wie Positionen, Größen und Farben. Bei anderen Werttypen, etwa Schaltern, brechen sie den Ausdruck mit einem Fehler ab, und die Eigenschaft zeigt ihren Wert ohne den Ausdruck. `Cycle` und `PingPong` funktionieren bei jedem Werttyp.

### Unter einem Ausdruck bearbeiten {/* #editing-under-an-expression */}

Solange eine Eigenschaft einen Ausdruck hat, zeigt ihr Feld das Ergebnis des Ausdrucks, und Sie können den darunterliegenden Wert weiterhin bearbeiten:

- Ein eingegebener oder ausgewählter Wert ersetzt den Wert unter dem Ausdruck: den Keyframe an der Abspielposition, zwischen Keyframes den nächsten oder, wenn es keine Keyframes gibt, den festgelegten Wert. Zwischen Keyframes zeigt das Feld das Ergebnis an dem Keyframe, den es bearbeitet.
- Wenn Sie in ein Feld eines Punkts, einer Größe oder eines Rechtecks oder in eines der Felder R, G und B eines Farbrads tippen, ändert sich nur diese Komponente des Werts unter dem Ausdruck. Die anderen Komponenten behalten ihre Werte.
- Wenn Sie ein Feld ziehen, verschiebt sich der Wert unter dem Ausdruck um den gezogenen Betrag. Bei `Value + 50` über `100` zeigt das Feld `150`, und ein Ziehen auf `160` macht den Wert zu `110`.
- Wenn Sie zum Tippen in ein Feld klicken, zeigt es den Wert unter dem Ausdruck, und beim Verlassen zeigt es wieder das Ergebnis.

Das funktioniert bei Zahlen, den Feldern von Punkten, Größen und Rechtecken, Farben und den Farbrädern des Tabs [Color Grading](../reference/tool-tabs/color-grading.md), Schaltern, Auswahlfeldern, Zeiten, Schriftarten und Easings. Editoren, die ein Objekt ändern, etwa Pinsel, Stifte, Transformationen und Listen, sowie Textfelder bleiben deaktiviert, solange ein Ausdruck gesetzt ist.

## Quelle {/* #source */}

- [`ComponentAnimations.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Animation/ComponentAnimations.cs)
- [`PropertyEditorMenu.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml)
- [`CombinedEditorAttribute.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Core/CombinedEditorAttribute.cs) / [`PropertyPair.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Editor.Components/PropertyEditors/ViewModels/PropertyPair.cs)
- [`ComponentExpression.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Engine/Engine/Expressions/ComponentExpression.cs)
- [`ExpressionGlobals.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals.cs) / [`ExpressionGlobals{T}.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals%7BT%7D.cs) / [`WiggleNoise.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/WiggleNoise.cs)
- [`ExpressionGlobals{T}.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals%7BT%7D.cs) / [`LoopMode.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Engine/LoopMode.cs) / [`KeyFrameContinuation.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Animation/KeyFrameContinuation.cs) / [`ComponentAnimations.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Animation/ComponentAnimations.cs) (`LoopOut`, `LoopIn`, and `WiggleValue`)
- [`VectorValues.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/PropertyEditors/VectorValues.cs) / [`GradingColorComponentsEditor.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/PropertyEditors/GradingColorComponentsEditor.cs) (editing one component under an expression)
- [`PropertyEditorMenu.axaml.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml.cs) / [`ExpressionEditorFlyout.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/PropertyEditors/Views/ExpressionEditorFlyout.cs) / [`PropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel.cs)
- [`Strings.resx`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Language/Strings.resx)
