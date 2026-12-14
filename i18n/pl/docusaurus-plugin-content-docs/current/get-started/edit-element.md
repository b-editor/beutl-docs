---
title: Edycja elementów
description: 'Jak dodawać efekty i przekształcenia do elementów, dostosowywać czas, dzielić i odzyskiwać uszkodzone elementy'
sidebar_position: 5
---

Ta strona wyjaśnia, jak edytować elementy na osi czasu, w tym dodawać efekty i przekształcenia, dostosowywać czas, dzielić elementy, zmieniać ich nazwy oraz odzyskiwać brakujące lub uszkodzone dane.

## Wiedza wstępna {/* #prerequisite-knowledge */}

Ta strona używa terminu **obiekt rysowalny**. Szczegóły znajdziesz w [Procesie renderowania](../advanced/rendering-process.md).

![Edytor sceny z zaznaczonym prostokątem](./_images/editor-overview.png)

## Dodawanie efektów {/* #adding-effects */}

Najpierw zaznacz docelowy element na osi czasu, aby wyświetlić jego właściwości w edytorze właściwości po prawej stronie.

Aby dodać efekt bezpośrednio do obiektu rysowalnego, kliknij przycisk `+` w sekcji **Efekty filtrów** i wybierz efekt, który chcesz dodać.

<video controls muted playsInline title="" src="_images/5.edit-element/add-effect-in-property-editor.mp4" />

Możesz też przeciągnąć efekt z Biblioteki na **Efekty filtrów** i go upuścić.

<video controls muted playsInline title="" src="_images/5.edit-element/add-effect-via-library.mp4" />

## Przekształcenie {/* #transform */}

Przekształcenia pozwalają przesuwać, obracać, skalować lub zniekształcać obiekt.

Aby dodać przekształcenie bezpośrednio do obiektu rysowalnego, kliknij przycisk `+` w sekcji **Przekształcenie** i wybierz typ przekształcenia.

Każdy nowy obiekt ma już przekształcenia **Przesunięcie**, **Obrót** i **Skala**, więc możesz od razu dostosować jego położenie, obrót i skalę. Kliknięcie `+` zawsze dołącza kolejne przekształcenie zamiast zastępować istniejące. Zobacz [Przekształcenia i efekty](../reference/tool-tabs/element-property.md#transforms-and-effects).

### Edycja przekształceń w podglądzie {/* #editing-transforms-on-the-preview */}

Gdy w podglądzie aktywne jest narzędzie **Przenieś** i odtwarzanie jest zatrzymane, Beutl wyświetla uchwyty przekształceń wokół zaznaczonego obiektu, abyś mógł go dostosowywać bezpośrednio na ekranie:

- Przeciągnij **środek**, aby go przesunąć (dodaje lub aktualizuje przekształcenie `Translate`).
- Przeciągnij uchwyt **narożnika lub krawędzi**, aby zmienić rozmiar (dodaje lub aktualizuje przekształcenie `Scale`).
- Przeciągnij uchwyt **obrotu** tuż za narożnikiem, aby go obrócić (dodaje lub aktualizuje przekształcenie `Rotation`).

Przeciągnięcie uchwytu automatycznie dodaje odpowiednie przekształcenie, jeśli obiekt jeszcze go nie ma. Przekształceń umieszczonych wewnątrz efektu filtra nie można edytować z podglądu. Uchwyty pojawiają się także nad [podglądem HDR](../settings/preview.md#hdr-preview). Na trackpadzie macOS przyciąganie obrotu z klawiszem `Shift` daje [wibracyjną informację zwrotną](../reference/tool-tabs/timeline.md#trackpad-haptic-feedback).

<video controls muted playsInline title="" src="_images/5.edit-element/add-transform.mp4" />

## Wybieranie celów odwołań {/* #reference-targets */}

Właściwości, które odwołują się do istniejącej sceny, obiektu rysowalnego, efektu, przekształcenia lub pędzla, wyświetlają selektor celu. Kliknij pole celu i wybierz zgodny obiekt z listy albo kliknij pole ponownie, aby zamknąć listę bez wprowadzania zmian. Odwołania do scen wymieniają każdą scenę w projekcie, także tę, którą edytujesz; scena, która pokazuje samą siebie, rysuje [jedną swoją kopię](../reference/library/references/scene-reference-video.md#referenced-scene-referencedscene). Odwołania do obiektów wymieniają zgodne cele w bieżącej scenie, a cele, które spowodowałyby odwołanie cykliczne, są automatycznie wykluczane.

Pole wyświetla nazwę wskazanego celu. Aby je wyczyścić, otwórz menu z trzema kropkami i wybierz **Wyczyść odwołanie**. Wybranie celu tworzy powiązanie z istniejącym obiektem zamiast jego kopiowania.

## Jednostki właściwości i pola czasu {/* #property-units-and-time-fields */}

Gdy właściwość definiuje jednostkę, jej etykieta pokazuje **(%)** dla wartości procentowych, **(°)** dla stopni lub **(×)** dla stosunków. Te jednostki pojawiają się także w edytorach portów węzłów (na przykład skala 2D używa procentów, a skala 3D stosunków).

Właściwości czasu nadal wyświetlają i przyjmują sformatowane ciągi czasu, takie jak `00:00:01.500`. Mimo że preview.9 przechowuje czas multimediów wewnętrznie jako całkowite liczby flicków, nie musisz wpisywać liczby flicków w tych polach.

## Edycja czasu elementu {/* #editing-element-time */}

Przeciągaj element lub jego krawędzie na osi czasu, aby zmienić czas rozpoczęcia i czas trwania.

Podczas przeciągania elementy automatycznie przyciągają się do krawędzi innych elementów, głowicy odtwarzania, znaczników, początku i końca sceny oraz linii siatki BPM, gdy w pobliżu nie ma bliższego celu przyciągania. Przyciąganie włączysz lub wyłączysz przyciskiem **Przyciąganie** nad nagłówkami warstw albo pozycją **Przyciąganie** w menu prawego przycisku myszy pustego obszaru osi czasu. Przytrzymaj `Alt` podczas przeciągania, aby tymczasowo wyłączyć przyciąganie; przytrzymanie `Alt` podczas przeciągania treści elementu dodatkowo go duplikuje. Zobacz [Umieszczanie, przesuwanie i zmiana rozmiaru](../reference/tool-tabs/timeline.md#placing-moving-and-resizing).

<video controls muted playsInline title="" src="_images/5.edit-element/move-element.mp4" />

## Dzielenie elementów {/* #splitting-elements */}

Aby podzielić element, kliknij go prawym przyciskiem myszy na osi czasu i wybierz z menu kontekstowego **Podziel** albo naciśnij `Ctrl + K` (`Cmd + K` w macOS), aby podzielić zaznaczony element w bieżącej klatce.

![Podział elementów](_images/5.edit-element/split-element.webp)

Aby automatycznie podzielić element dźwiękowy w momentach ciszy, kliknij go prawym przyciskiem myszy i wybierz **Automatyczny podział według ciszy…**. Zobacz [Automatyczny podział według ciszy](../reference/tool-tabs/silence-split.md).

## Zmiana nazw elementów {/* #renaming-elements */}

Nazwę i kolor elementu możesz zmienić z jego menu prawego przycisku myszy.

Aby szybko zmienić nazwę elementu, naciśnij `F2` (`Enter` w macOS) lub kliknij dwukrotnie jego treść. Pamiętaj, że dwukrotne kliknięcie przejścia lub wspólnej granicy sąsiednich elementów wykonuje zamiast tego [operację przejścia](../reference/tool-tabs/transition.md).

## Ponowne łączenie brakujących multimediów {/* #relinking-missing-media */}

Jeśli plik źródłowy został przeniesiony lub nie można go znaleźć, kliknij **Otwórz narzędzie naprawy** w powiadomieniu o brakujących multimediach. Karta [Połącz ponownie brakujące multimedia](../reference/tool-tabs/missing-media.md) pozwala wybrać pliki zastępcze, przejrzeć sugerowane dopasowania dla innych brakujących plików i zastosować poprawki.

## Odzyskiwanie uszkodzonych elementów {/* #recovering-damaged-elements */}

Jeśli dane elementu są uszkodzone lub wymagają brakującego rozszerzenia, wszystkie nieczytelne części pojawiają się jako elementy lub obiekty zastępcze. Gdy Beutl może bezpiecznie zachować nierozpoznane dane, element pozostaje edytowalny i zachowuje te dane przy zapisie, w tym obsługiwane wspólne właściwości na obiektach zastępczych.

Jeśli zapis groziłby utratą wczytanych danych, Beutl chroni oryginalny plik, ustawiając element tylko do odczytu i zezwalając wyłącznie na usunięcie lub zastąpienie nieczytelnej zawartości. Przywróć brakujące rozszerzenie lub uszkodzony plik i otwórz projekt ponownie albo napraw dotkniętą zawartość; reszta sceny pozostaje edytowalna.
## Źródło {/* #source */}

- [`SceneRecovery.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/SceneRecovery.cs)
- [`ReferencePropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/PropertyEditors/ViewModels/ReferencePropertyEditorViewModel.cs)
- [`ReferencePropertyEditor.axaml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/PropertyEditors/Views/ReferencePropertyEditor.axaml)
- [`PropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel.cs)
- [`MediaTimeEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Controls/PropertyEditors/MediaTimeEditor.cs)
- [`TimelineTabExtension.Commands.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/TimelineTab/TimelineTabExtension.Commands.cs)
- [`SceneRecovery.ElementRestore.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/SceneRecovery.ElementRestore.cs)
- [`Element.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/Element.cs)
- [`MediaTimeJsonConverter.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Core/JsonConverters/MediaTimeJsonConverter.cs)
- [`SnapHelper.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/Helpers/SnapHelper.cs) (cele przyciągania)
