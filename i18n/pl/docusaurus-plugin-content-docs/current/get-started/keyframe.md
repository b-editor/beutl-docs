---
title: Klatki kluczowe
description: Jak używać animacji opartej na klatkach kluczowych w Beutl
sidebar_position: 6
---

W Beutl możesz animować właściwości obiektów za pomocą klatek kluczowych i wyrażeń.

Ten przewodnik zakłada, że znasz już podstawowe pojęcie klatek kluczowych.

## Przygotowanie {/* #preparation */}

Aby włączyć animację właściwości:

1. Kliknij ︙ (pionowy wielokropek) obok właściwości, którą chcesz animować.
2. Wybierz **Edytuj animację w widoku wbudowanym** lub **Edytuj animację**.
3. Animacja zostaje włączona, a ikona ︙ zmienia się w ◇ (romb). W dowolnym momencie kliknij prawym przyciskiem myszy ikonę ◇, aby otworzyć menu animacji.

<video controls muted playsInline title="" src="_images/6.keyframe/enable-animation.mp4" />

## Dodawanie i usuwanie klatek kluczowych {/* #addingremoving-keyframes */}

Aby dodać klatkę kluczową w bieżącej klatce, kliknij ikonę ◇. Zmienia się ona w ◆, pokazując, że klatka kluczowa istnieje. Klatkę kluczową możesz też dodać, przeciągając i upuszczając easing z listy easingów.

Kliknij ikonę ◆ ponownie, aby usunąć klatkę kluczową.

<video controls muted playsInline title="" src="_images/6.keyframe/edit-keyframe.mp4" />

## Przechodzenie do klatek kluczowych {/* #navigating-to-keyframes */}

Gdy dla właściwości włączona jest animacja, obok ikony klatki kluczowej pojawiają się przyciski nawigacji:

![Właściwości z włączoną animacją w edytorze](_images/6.keyframe/property.png)

Kliknij `<` lub `>`, aby przejść do poprzedniej lub następnej klatki kluczowej.

## Easing {/* #easing */}

![Easing: ustawienia wstępne dostępne w Bibliotece](../reference/tool-tabs/_images/easings.png)

![Klatki kluczowe i krzywa spline w Edytorze wykresów](../reference/tool-tabs/_images/graph-editor.png)

Otwórz edytor animacji z menu **Edytuj animację**, aby dostosować krzywe easingu. Aby zmienić easing istniejącej klatki kluczowej, przeciągnij na nią easing z listy easingów i upuść go.

Domyślnym easingiem jest easing typu spline, który pozwala precyzyjnie dostroić przyspieszanie i zwalnianie za pomocą zielonych okrągłych punktów kontrolnych.

Lista easingów zawiera też easing **Przytrzymanie**, który utrzymuje stałą wartość do następnej klatki kluczowej (interpolacja schodkowa). Użyj go, gdy chcesz natychmiastowych przełączeń między stanami bez ruchu pośredniego.

<video controls muted playsInline title="" src="_images/6.keyframe/easing.mp4" />

:::tip
Jeśli punkt kontrolny nakłada się na znacznik klatki kluczowej i trudno go chwycić, przytrzymaj `Alt` podczas przeciągania, aby przesunąć punkt kontrolny.
:::

## Animowanie składowych osobno {/* #separate-components */}

Właściwości z kilkoma wartościami, takie jak X i Y położenia albo kanały koloru, domyślnie mają wspólny zestaw czasów klatek kluczowych i easingów. Aby nadać każdej wartości własną animację:

1. Kliknij ︙ przy właściwości. Jeśli jest już animowana, kliknij zamiast tego prawym przyciskiem myszy ◇.
2. Kliknij __Rozdziel składowe__.

Każda składowa ma wtedy własny wiersz i własne menu klatek kluczowych, easingu i wyrażeń. Istniejące klatki kluczowe i easing są zachowywane. Punkty i prostokąty z wartościami względnymi zachowują wspólny wybór jednostki, **Względna (1 = 100%)** lub **Bezwzględna (px)**.

__Połącz składowe__ zachowuje wartość w bieżącym czasie i usuwa klatki kluczowe oraz wyrażenia składowych. Cofnięcie je przywraca.

W [Edytorze wykresów](../reference/tool-tabs/graph-editor.md#properties-with-multiple-components) przełącznik po lewej stronie przycisku zegara właściwości robi to samo.

## Wartości pokazane w jednym wierszu {/* #joined-rows */}

Niektóre wartości, które do siebie należą, są przechowywane jako osobne właściwości, takie jak X i Y przesunięcia albo Szerokość i Wysokość kształtu. Panel właściwości pokazuje je w jednym wierszu z polem dla każdej, a widok wbudowany i [Edytor wykresów](../reference/tool-tabs/graph-editor.md) pokazują je jako jeden pas lub wiersz z kanałem dla każdej wartości. Każda właściwość nadal zachowuje własną wartość, klatki kluczowe i wyrażenie.

- Wpisana wartość trafia do własnej właściwości i podlega jej zakresowi.
- Resetowanie i polecenia klatek kluczowych wiersza (przycisk ◇, przyciski `<` i `>` oraz edycja lub usuwanie animacji) działają na wszystkie wartości jako jeden krok cofania.
- Wiersz przyjmuje jedno wyrażenie, które zwraca wartości razem, takie jak `new Point(Sin(Time) * 100, 0)` dla położenia lub `new Size(Sin(Time) * 100, 100)` dla rozmiaru. Trzy wartości Obrotu 3D przyjmują `System.Numerics.Vector3`, na przykład `new System.Numerics.Vector3((float)Sin(Time) * 100, 100, 100)`.
- W menu wiersza **Kopiuj ścieżkę właściwości** i **Kopiuj kod GetProperty** otwierają podmenu z listą każdej właściwości.

Gdy wartości różnią się czasami klatek kluczowych, easingami lub zegarem albo nie mają wspólnego wyrażenia, są rozdzielone: panel właściwości wyświetla je jako zwykłe wiersze, takie jak **Szerokość** i **Wysokość**, a widok wbudowany i Edytor wykresów pokazują pas lub wiersz dla każdej z nich. Łączą się ponownie, gdy znów się zgadzają. Możesz też wybrać __Rozdziel składowe__ z menu wiersza, aby pokazać je osobno; zmienia to tylko widok i nie tworzy kroku cofania. Aby połączyć je ponownie, wybierz __Połącz składowe__ z menu któregokolwiek wiersza. Jest to dostępne, gdy wartości mają te same czasy klatek kluczowych i easingi i mają jedno wspólne wyrażenie albo żadnego, i zachowuje każdą wartość oraz klatkę kluczową. W grafie węzłów każda właściwość zachowuje własny wiersz i port.

| Wiersz | Właściwości | Obiekty |
|--------|-------------|---------|
| Położenie | X, Y | Przesunięcie, przesunięcie w Mapie przemieszczeń |
| Skala XY | Skala X, Skala Y | Skala, skala w Mapie przemieszczeń |
| Pochylenie | Pochylenie X, Pochylenie Y | Pochylenie |
| Obrót | Obrót X, Obrót Y, Obrót Z | Obrót 3D |
| Środek | Środek X, Środek Y (i Środek Z) | Obrót 3D, skala i obrót w Mapie przemieszczeń |
| Rozmiar | Szerokość, Wysokość | Prostokąt, Elipsa, Prostokąt z zaokrąglonymi rogami, ich geometrie, wizualizatory dźwięku, Płaszczyzna |
| Rozmiar emitera | Szerokość emitera, Wysokość emitera | Emiter cząsteczek |
| Rozmiar renderowania | Szerokość renderowania, Wysokość renderowania | Scena 3D |
| Rozmiar tekstury | Szerokość tekstury, Wysokość tekstury | Tekstura obiektu rysowalnego |
| Promień | Promień X, Promień Y | Rozszerzanie, Erozja |
| Siła | Siła X, Siła Y | Drżenie |
| Częstotliwość bazowa | Częstotliwość bazowa X, Częstotliwość bazowa Y | Pędzel szumu Perlina |

Połączone wyrażenie jest zapisywane jako nowy rodzaj wyrażenia, dlatego projekty zapisane w 2.0.0-preview.11 nie otwierają się we wcześniejszych wersjach. Zobacz [Zgodność wersji](./project-structure.md#version-compatibility).

## Usuwanie animacji {/* #deleting-animation */}

Aby usunąć wszystkie klatki kluczowe i wyłączyć animację, kliknij prawym przyciskiem myszy ikonę ◇ i wybierz z menu __Usuń animację__.

W złożonych scenach usunięcie nieużywanych animacji może przyspieszyć renderowanie.

## Wyrażenia {/* #expressions */}

Wyrażenie oblicza wartość właściwości za pomocą jednej linii C#, takiej jak `Sin(Time) * 100`. Aby je ustawić:

1. Kliknij ︙ przy właściwości. Jeśli jest animowana, kliknij zamiast tego prawym przyciskiem myszy ◇.
2. Kliknij __Edytuj wyrażenie…__, wpisz wyrażenie i zatwierdź je za pomocą ✓ lub `Ctrl + Enter` (`Cmd + Enter` w macOS).

Przy właściwości bez klatek kluczowych ︙ zmienia się wtedy w ikonę fx; kliknij ją, aby ponownie edytować wyrażenie. Zatwierdzenie pustego wyrażenia usuwa je, tak samo jak __Usuń wyrażenie__ w menu.

Karta **Pomoc** edytora wymienia to, czego może używać wyrażenie. Wśród nich:

| Nazwa | Znaczenie |
|-------|-----------|
| `Value` | Wartość właściwości bez wyrażenia: jej klatki kluczowe w bieżącym czasie albo ustawiona wartość, gdy ich nie ma |
| `ValueAtTime(time)` | To samo w innym czasie |
| `Time`, `Start`, `Duration` | Czas od początku elementu, początek elementu i jego długość, w sekundach |
| `Progress` | Jak daleko bieżący czas jest w elemencie, od `0` do `1` |
| `GetProperty<T>(path)`, `GetProperty<T>(path, time)` | Wartość innej właściwości, teraz lub w innym czasie. __Kopiuj kod GetProperty__ w menu właściwości kopiuje wywołanie dla niej. |
| `Wiggle(frequency, amplitude, octaves = 1, seed = null)` | Płynne losowe przesunięcie |
| `WiggleValue(frequency, amplitude, octaves = 1, seed = null)` | `Value` z płynnym losowym przesunięciem każdej ze swoich składowych |
| `LoopOut(mode = LoopMode.Cycle, keyframes = 0)`, `LoopIn(mode = LoopMode.Cycle, keyframes = 0)` | Klatki kluczowe powtórzone po ostatniej lub przed pierwszą. Zobacz [Zapętlanie klatek kluczowych](#looping-keyframes). |

Czasy są podawane w sekundach od początku elementu, tak jak `Time`. `Value + 10` podnosi animację o 10, a `ValueAtTime(Time - 0.5)` podąża za własną animacją właściwości z półsekundowym opóźnieniem.

Aby powiązać właściwość z inną bez wpisywania wywołania, wybierz w jej menu __Połącz z inną właściwością__, a następnie kliknij właściwość, z którą chcesz ją powiązać, także na innym elemencie. Można wybrać tylko właściwości z tym samym typem wartości, a `Esc` anuluje. Beutl ustawia wyrażenie na odpowiadające mu wywołanie `GetProperty`; __Usuń wyrażenie__ usuwa powiązanie. Pozycja pojawia się, gdy edytowany jest jeden element.

`Wiggle` zmienia się około `frequency` razy na sekundę i mieści się w zakresie `amplitude` w obie strony, więc `Value + Wiggle(2, 10)` potrząsa wartością do 10 wokół jej animacji. Więcej `octaves`, do 16, dodaje drobniejsze szczegóły. Każda właściwość drży na swój sposób i w taki sam sposób w podglądzie i w eksporcie. Aby kilka właściwości drżało razem, nadaj im to samo `seed`.

`Wiggle` daje pojedynczą liczbę, a wywołania z tymi samymi argumentami dają tę samą, więc dodanie go do X i Y przesuwa położenie tylko po przekątnej. `WiggleValue(frequency, amplitude, octaves = 1, seed = null)` zwraca `Value` z osobnym przesunięciem każdej składowej, więc `WiggleValue(2, 40)` na położeniu przesuwa X i Y niezależnie, każde o najwyżej 40. Działa na liczbach i wartościach złożonych z liczb, takich jak położenia, rozmiary, prostokąty i kolory, a dla innych rodzajów wartości zatrzymuje wyrażenie z błędem. Kolor drży w czerwieni, zieleni i błękicie o najwyżej `amplitude` w skali od 0 do 255 i zachowuje przezroczystość. Dla pojedynczej liczby `WiggleValue(2, 10)` daje taki sam wynik jak `Value + Wiggle(2, 10)`.

W wierszu łączącym kilka wartości `Value` trzyma je razem, na przykład jako `Point` dla położenia, więc `Value + new Point(10, 0)` przesuwa animowane położenie o 10 pikseli w prawo.

### Klatki kluczowe i wyrażenie razem {/* #keyframes-and-expressions */}

Właściwość może mieć jednocześnie klatki kluczowe i wyrażenie. Dodanie klatek kluczowych do właściwości z wyrażeniem zachowuje wyrażenie, a pierwsza klatka kluczowa przyjmuje wartość spod niego, więc na ekranie nic się nie zmienia. Ustawienie wyrażenia zachowuje klatki kluczowe. O wartości decyduje wyrażenie; wpisz w nim `Value`, aby oprzeć się na klatkach kluczowych.

Przycisk właściwości pokazuje wtedy ◇ z małą odznaką fx, a jego podpowiedź informuje, że ustawione są obie rzeczy. Kliknięcie nadal dodaje lub usuwa klatkę kluczową w miejscu głowicy odtwarzania, a kliknięcie prawym przyciskiem myszy otwiera menu. W [Edytorze wykresów](../reference/tool-tabs/graph-editor.md) drzewo właściwości oznacza również symbolem fx właściwość, która ma wyrażenie.

### Zapętlanie klatek kluczowych {/* #looping-keyframes */}

`LoopOut` powtarza klatki kluczowe właściwości po ostatniej klatce kluczowej, a `LoopIn` przed pierwszą, więc kilka klatek kluczowych może podtrzymać ruch przez cały element. Ustaw jedną z nich jako wyrażenie właściwości z klatkami kluczowymi:

- `LoopOut(mode = LoopMode.Cycle, keyframes = 0)`
- `LoopIn(mode = LoopMode.Cycle, keyframes = 0)`

`LoopOut` zwraca `Value` do ostatniej klatki kluczowej, a `LoopIn` od pierwszej klatki kluczowej, więc klatki kluczowe odtwarzają się bez zmian. `mode` wybiera, jak animacja toczy się poza nimi:

- `LoopMode.Cycle`: odtwarza klatki kluczowe w kółko.
- `LoopMode.PingPong`: odtwarza je na przemian wstecz i do przodu.
- `LoopMode.Offset`: odtwarza je ponownie, za każdym razem zaczynając od miejsca, w którym skończył poprzedni raz, więc zmiana się sumuje.
- `LoopMode.Continue`: porusza się dalej z prędkością i w kierunku, które animacja ma w ostatniej klatce kluczowej, albo w pierwszej dla `LoopIn`. Jeśli animacja tam wyhamowuje do zatrzymania, wartość pozostaje bez zmian.

`keyframes` ogranicza pętlę do tylu czasów klatek kluczowych od końca dla `LoopOut` lub od początku dla `LoopIn`; `0` używa ich wszystkich. Gdy składowe są animowane osobno albo wiersz łączy kilka wartości, liczą się razem czasy klatek kluczowych wszystkich z nich. Przy mniej niż dwóch czasach klatek kluczowych obie funkcje zwracają `Value`.

Na przykład:

- `LoopOut()` powtarza całą animację do końca elementu.
- `LoopOut(LoopMode.PingPong)` kołysze się tam i z powrotem między pierwszą a ostatnią klatką kluczową.
- `LoopOut(LoopMode.Offset)` na obrocie z klatkami kluczowymi od `0` do `90` obraca się za każdym razem o kolejne 90 stopni.
- `LoopOut(LoopMode.Cycle, 2)` odtwarza wcześniejsze klatki kluczowe raz, a potem powtarza tylko dwie ostatnie.
- `LoopIn(LoopMode.Continue)` podtrzymuje ruch przed pierwszą klatką kluczową z jego prędkością początkową.

`Offset` i `Continue` sumują wartości, więc działają na liczbach i wartościach złożonych z liczb, takich jak położenia, rozmiary i kolory. Dla innych rodzajów wartości, takich jak przełączniki, zatrzymują wyrażenie z błędem, a właściwość pokazuje swoją wartość bez wyrażenia. `Cycle` i `PingPong` działają na każdym rodzaju wartości.

### Edycja pod wyrażeniem {/* #editing-under-an-expression */}

Gdy właściwość ma wyrażenie, jej pole pokazuje wynik wyrażenia, a nadal możesz edytować wartość pod nim:

- Wpisana lub wybrana wartość zastępuje wartość pod wyrażeniem: klatkę kluczową w miejscu głowicy odtwarzania, a między klatkami kluczowymi następną, albo ustawioną wartość, gdy nie ma klatek kluczowych. Między klatkami kluczowymi pole pokazuje wynik w edytowanej klatce kluczowej.
- Wpisanie wartości w jedno pole punktu, rozmiaru lub prostokąta albo w jedno z pól R, G i B koła kolorów zmienia tylko tę składową wartości pod wyrażeniem. Pozostałe składowe zachowują własne wartości.
- Przeciąganie pola przesuwa wartość pod wyrażeniem o przeciągniętą wartość. Przy `Value + 50` nad `100` pole pokazuje `150`, a przeciągnięcie go do `160` ustawia wartość `110`.
- Gdy klikniesz w pole, aby wpisać wartość, pokazuje ono wartość pod wyrażeniem, a po wyjściu z niego znów pokazuje wynik.

Działa to dla liczb, pól punktów, rozmiarów i prostokątów, kolorów i kół kolorów karty [Korekcja kolorów](../reference/tool-tabs/color-grading.md), przełączników, wyborów, czasów, czcionek i easingów. Edytory, które zmieniają obiekt, takie jak pędzle, pióra, przekształcenia i listy, oraz pola tekstowe pozostają wyłączone, gdy ustawione jest wyrażenie.

## Źródło {/* #source */}

- [`ComponentAnimations.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Animation/ComponentAnimations.cs)
- [`PropertyEditorMenu.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml)
- [`CombinedEditorAttribute.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Core/CombinedEditorAttribute.cs) / [`PropertyPair.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Editor.Components/PropertyEditors/ViewModels/PropertyPair.cs)
- [`ComponentExpression.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Engine/Engine/Expressions/ComponentExpression.cs)
- [`ExpressionGlobals.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals.cs) / [`ExpressionGlobals{T}.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals%7BT%7D.cs) / [`WiggleNoise.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/WiggleNoise.cs)
- [`ExpressionGlobals{T}.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals%7BT%7D.cs) / [`LoopMode.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Engine/LoopMode.cs) / [`KeyFrameContinuation.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Animation/KeyFrameContinuation.cs) / [`ComponentAnimations.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Animation/ComponentAnimations.cs) (`LoopOut`, `LoopIn` i `WiggleValue`)
- [`VectorValues.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/PropertyEditors/VectorValues.cs) / [`GradingColorComponentsEditor.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/PropertyEditors/GradingColorComponentsEditor.cs) (edycja jednej składowej pod wyrażeniem)
- [`PropertyEditorMenu.axaml.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml.cs) / [`ExpressionEditorFlyout.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/PropertyEditors/Views/ExpressionEditorFlyout.cs) / [`PropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel.cs)
- [`Strings.resx`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Language/Strings.resx)
