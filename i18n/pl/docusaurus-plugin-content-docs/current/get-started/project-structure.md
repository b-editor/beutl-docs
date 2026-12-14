---
title: Struktura projektu
description: Wyjaśnienie plików generowanych w projekcie Beutl
sidebar_position: 3
---

Gdy tworzysz projekt o nazwie `MyProject`, Beutl tworzy taką strukturę katalogów:

```text
MyProject/
├── MyProject.bep
└── MyProject/
    └── MyProject.scene
```

Dane projektu, sceny i elementów to JSON. Multimedia i metadane Git mają własne formaty.

## `MyProject.bep` {/* #myprojectbep */}

Plik projektu zapisuje sceny należące do projektu.

## `MyProject.palettes.json` {/* #palettes-file */}

[Palety kolorów](../reference/tool-tabs/element-property.md#picking-colors-and-palettes) projektu, czyli te zapisane przez **Zapisz w tym projekcie**, są przechowywane w tym pliku obok pliku projektu, a nie w nim, ponieważ plik projektu zawiera tylko to, co projekt renderuje. Beutl tworzy plik przy zapisie pierwszej takiej palety i usuwa go razem z ostatnią.

## `MyProject.scene` {/* #myprojectscene */}

Plik sceny przechowuje rozmiar sceny, liczbę klatek na sekundę, częstotliwość próbkowania, [układ głośników](./multichannel-audio.md), czas, głośność główną i elementy na jej osi czasu. Każda scena projektu ma własną liczbę klatek na sekundę, częstotliwość próbkowania i układ głośników.

## `*.belm` {/* #belm */}

Każdy plik elementu przechowuje jego położenie na osi czasu, czas trwania, warstwę, nazwę oraz ustawienia rysowania, dźwięku i efektów.

## `.beutl` {/* #beutl */}

Beutl przechowuje tu lokalny stan interfejsu, w tym rozmieszczenie doków i stan widoku edytora, oraz miniaturę, którą ekran startowy pokazuje dla projektu, w `.beutl/thumbnails`.

Gdy projekt jest zamykany, Beutl zapisuje scenę, która była zaznaczona, w `.beutl/view-state/<nazwa pliku projektu>.config`, a projekt otwiera się następnym razem na tej scenie. Bez zapisu lub gdy projekt nie zawiera już tej sceny, projekt otwiera się na swojej ostatniej scenie. Zapis jest wykonywany tylko przy zamknięciu projektu, więc po awarii projekt otwiera się na scenie z ostatniego czystego zamknięcia.

## Pliki Git {/* #git-files */}

Gdy [kontrola wersji](../reference/tool-tabs/version-control.md) jest włączona, projekt używa standardowego repozytorium Git. Repozytorium utworzone dla projektu ma katalog `.git`; projekt wewnątrz istniejącego repozytorium może używać tego otaczającego repozytorium.

Lokalny stan interfejsu w `.beutl` jest wykluczony z historii projektu. Zobacz [Kontrola wersji](../reference/tool-tabs/version-control.md), aby dowiedzieć się, jak zapisywać i przywracać wersje.

## Pliki zmienione poza Beutl {/* #changed-on-disk */}

Inny program, taki jak Git, narzędzie synchronizacji lub własne narzędzia agenta AI, może zmienić plik sceny lub pliki elementów, gdy projekt jest otwarty. Beutl sprawdza to, gdy projekt jest ponownie wyświetlany, i przed każdym zapisem, w tym autozapisem.

- Gdy projekt jest ponownie wyświetlany, a scena nie ma niezapisanych zmian, Beutl odczytuje pliki ponownie i informuje o tym. Możesz to cofnąć jednym krokiem.
- Gdy scena ma niezapisane zmiany, pliki nie mogą zostać odczytane lub zmiana dotyczy zablokowanego elementu, ostrzeżenie **Zmieniono na dysku** oferuje **Odczytaj ponownie** i **Nadpisz**. To samo ostrzeżenie pojawia się zamiast zapisu, który nadpisałby cudzą zmianę.

Plik projektu (`.bep`), w tym jego lista scen, nie jest odczytywany ponownie.

## Zgodność wersji {/* #version-compatibility */}

**Projekty zapisane w 2.0.0-preview.17 lub nowszej wymagają 2.0.0-preview.17 lub nowszej.** Jeśli musisz otworzyć projekt w preview.16 lub wcześniejszej, utwórz kopię zapasową całego folderu projektu przed aktualizacją.

- **preview.20 (minimum: 2.0.0-preview.17)**: Wersja minimalna się nie zmieniła, więc projekty zapisane w preview.20 nadal otwierają się w preview.17. Wersje wcześniejsze niż preview.20 ignorują **Źródło konturu** w [Wytłoczeniu](../reference/library/3d-objects/extrusion.md) i wytłaczają tylko kształty i tekst.
- **preview.18 (dolna granica: 2.0.0-preview.17)**: Wersja minimalna się nie zmieniła, więc preview.17 otwiera projekty zapisane w preview.18. Ignoruje nowe ustawienia fazowania i rysowania 2D w [Wytłoczeniu](../reference/library/3d-objects/extrusion.md) i nie potrafi narysować sceny, która [pokazuje samą siebie](../reference/library/references/scene-reference-video.md#referenced-scene-referencedscene).
- **preview.17 (minimum: 2.0.0-preview.17)**: Liczba klatek na sekundę, częstotliwość próbkowania i układ głośników zostały przeniesione z poziomu projektu do poszczególnych scen. Wersję minimalną podniesiono, ponieważ preview.16 i wcześniejsze odczytują je z pliku projektu i inaczej odtwarzałyby wszystkie sceny w 30 kl./s, 44,1 kHz i stereo. Gdy preview.17 otwiera starszy projekt, sceny bez własnych ustawień dziedziczą wartości projektu, a pierwszy zapis aktualizuje pola wersji w pliku projektu.
- **preview.16 (minimum: 2.0.0-preview.15)**: Wyrażenia na rozdzielonych składowych mogą teraz odwoływać się do `Value` i `ValueAtTime`, które preview.14 i wcześniejsze odrzucałyby przy zapisie. Zobacz [Rozdziel składowe](./keyframe.md#separate-components).
- **preview.11 – preview.15 (minimum: 2.0.0-preview.11)**: Połączone wiersze właściwości (takie jak X i Y przesunięcia) zapisują swoje wyrażenie w nowym formacie, które starsze wersje utraciłyby przy zapisie. Pliki projektu, sceny i elementów zapisują minimalną wymaganą wersję, więc starsze kompilacje odmawiają ich otwarcia, nawet jeśli nie użyto połączonego wyrażenia. Zobacz [Wartości pokazane w jednym wierszu](./keyframe.md#joined-rows).
- **preview.10**: Kolejność rysowania efektu [Kontur](../reference/library/filter-effects/stroke.md) została przeniesiona z `Style` do **Kolejność obrysu** pióra. Zapisane wartości `Style` są konwertowane przy wczytaniu, ale starsze wersje ignorują nowe ustawienie i rysują obrysy nad zawartością. Ponieważ **Kolejność obrysu** nie jest animowalna, animowane właściwości `Style` są wczytywane z wartością bazową.
- **preview.9**: Czasy osi czasu i multimediów są przechowywane wewnętrznie jako całkowite liczby flicków (starsze ciągi czasu są konwertowane przy wczytaniu, a edytor nadal pokazuje czytelne czasy). Od preview.9 do preview.16 liczba klatek na sekundę i częstotliwość próbkowania były przechowywane jako ustawienia projektu, z zachowaniem ułamkowych liczb klatek jako liczb wymiernych.

## Powiązane dokumenty {/* #related-documents */}

- [Tworzenie projektu](./create-project.md)
- [Kontrola wersji](../reference/tool-tabs/version-control.md)
- [Odzyskiwanie uszkodzonych elementów](./edit-element.md#recovering-damaged-elements)

## Źródło {/* #source */}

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
