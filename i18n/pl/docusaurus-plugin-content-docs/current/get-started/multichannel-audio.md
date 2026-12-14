---
title: Dźwięk wielokanałowy
description: Miksuj w mono, stereo, 5.1 lub 7.1, rozmieszczaj dźwięki za pomocą panoramy, przypisuj kanały źródłowe i eksportuj dźwięk przestrzenny.
sidebar_position: 11
---

Każda scena miksuje dźwięk w jednym układzie głośników, a różne sceny w tym samym projekcie mogą używać różnych układów. Domyślne jest stereo; scena stereo z domyślnymi ustawieniami panoramy brzmi tak samo jak przed dodaniem obsługi dźwięku wielokanałowego.

## Wybierz układ głośników {/* #choose-the-speaker-layout */}

| Układ | Kanały | Kolejność kanałów |
|-------|--------|-------------------|
| Mono | 1 | C |
| Stereo | 2 | L, R |
| Dźwięk przestrzenny 5.1 | 6 | L, R, C, LFE, Ls, Rs |
| Dźwięk przestrzenny 7.1 | 8 | L, R, C, LFE, Lrs, Rrs, Ls, Rs |

Wybierz układ w polu **Kanały dźwięku** podczas [tworzenia projektu](./create-project.md) (dla sceny początkowej) lub tworzenia nowej sceny. Aby zmienić go później, otwórz [Ustawienia sceny](../reference/tool-tabs/scene-settings.md), wybierz nową opcję **Kanały dźwięku** i kliknij **Zastosuj**. Zmiana dotyczy tylko tej sceny, wstrzymuje odtwarzanie i jest zapisywana jako jeden krok cofania razem z innymi zmianami ustawień sceny.

## Rozmieść dźwięk za pomocą panoramy {/* #place-a-sound-with-the-panner */}

Każdy dźwięk ma sekcję **Panorama** pod swoimi efektami dźwiękowymi na karcie [Właściwości elementu](../reference/tool-tabs/element-property.md). Rozwiń ją, aby zobaczyć schemat głośników dla układu sceny wraz z przeciągalnym punktem.

- Przeciągnij punkt, aby dostosować **Panoramę** i **Przód / tył** razem w jednym kroku cofania. Kliknij schemat dwukrotnie, aby zresetować obie wartości do `0`.
- Użyj pól liczbowych pod schematem dla dokładnych wartości, klatek kluczowych i wyrażeń. Ustawienie wyrażenia dla **Panoramy** lub **Przód / tył** wyłącza przeciąganie punktu. Gdy są klatki kluczowe, przeciąganie aktualizuje klatkę kluczową w bieżącym czasie lub po nim.

| Właściwość | Zakres | Domyślnie | Co robi |
|------------|--------|-----------|---------|
| **Panorama** | od `-100` do `100` | `0` | Steruje balansem lewo/prawo. Przy `0` obie strony grają z pełnym poziomem; przy `100` lewa strona jest wyciszona. |
| **Przód / tył** | od `0` do `100` | `0` | Przenosi dźwięk z głośników przednich do głośników otaczających z zachowaniem równej mocy. W 7.1 `50` kieruje do głośników bocznych, a `100` do tylnych. |
| **Środek** | od `0` do `100` | `0` | Kieruje część obrazu przedniego do głośnika centralnego (zmniejszana, gdy **Panorama** oddala się od środka). |
| **LFE** | od `0` do `100` | `0` | Wysyła do kanału LFE sygnał dźwięku przefiltrowany dolnoprzepustowo na 120 Hz. |

Dostępne elementy sterowania panoramą zależą zarówno od układu sceny, jak i liczby kanałów dźwięku. Nawet gdy do tego samego elementu należy wiele dźwięków, każdy dźwięk ma własną panoramę:

| Scena | Dźwięk | Dostępne |
|-------|--------|----------|
| Mono | Dowolny | Brak (panorama nie ma wpływu, więc jej elementy sterowania są wyłączone). |
| Stereo | Dowolny | **Panorama** |
| 5.1 lub 7.1 | 1 lub 2 kanały | Wszystkie cztery właściwości |
| 5.1 lub 7.1 | 3+ kanały, grupa dźwięków lub odwołanie do sceny | Tylko **Panorama** (istniejące kanały zachowują swoje pierwotne położenia głośników). |

[Efekty dźwiękowe](../reference/library/audio-effects/index.md) są stosowane po panoramie, więc w scenach przestrzennych przetwarzają wszystkie kanały sceny. Wyjście główne ogranicza próbki do pełnej skali, więc duże wzmocnienie lub 100% sprzężenia zwrotnego opóźnienia nigdy nie przekracza 0 dBFS.

## Przypisz kanały źródłowe {/* #assign-source-channels */}

Wbudowane dekodery odczytują wszystkie kanały z pliku źródłowego i zachowują je, dopóki panorama nie przypisze ich do układu sceny. Obiekty [Dźwięk](../reference/library/sounds/sound.md) zawierają także zwijaną sekcję **Przypisanie kanałów**, która pozwala kierować wybrane kanały źródłowe — na przykład wyodrębnić kanały 3 i 4 z czterokanałowego nagrania z kamery jako stereo.

1. Wybierz **Format**: **Auto** (domyślnie, zachowuje kanały źródła), **Mono**, **Stereo**, **5.1ch** lub **7.1ch**.
2. Beutl wypełnia domyślne mapowanie dla tego formatu (Mono używa kanału 1; Stereo używa kanałów 1 i 2 albo kanału 1 po obu stronach dla źródeł mono; 5.1 i 7.1 mapują każdy głośnik na odpowiadający mu kanał).
3. Zmień dowolny wiersz, aby wybrać inny kanał źródłowy lub **Brak** dla ciszy. Kanały źródłowe są wyświetlane z etykietami głośników, jeśli są dostępne (na przykład `3 (Ls)`), a w przeciwnym razie jako zwykłe liczby. Każda zmiana jest zapisywana jako jeden krok cofania.

Brakujące lub nieczytelne źródła oferują tylko **Auto**. Ponieważ każde przypisanie zapisuje układ kanałów źródła, zastąpienie pliku innym o innej konfiguracji kanałów wraca do **Auto** do czasu ponownego przypisania — dzięki temu zapisany „kanał 3” nie odczyta po cichu niewłaściwej ścieżki.

## Odtwarzanie {/* #play-it-back */}

Sceny mono i stereo zawsze są wyprowadzane jako stereo. W systemach Windows i Linux grają przez przedni lewy i prawy głośnik wyjścia przestrzennego.

Odtwarzanie scen 5.1 i 7.1 zależy od systemu operacyjnego:

- **Windows** (XAudio2) i **Linux** (dołączony OpenAL Soft): Wyprowadza bezpośrednio, gdy urządzenie dźwiękowe obsługuje wszystkie głośniki sceny; w przeciwnym razie Beutl miksuje w dół do układu urządzenia. Na urządzeniach stereo odtwarzanie używa tego samego miksowania w dół ITU-R BS.775 co eksporty stereo (środek i kanały otaczające z 0,7071, LFE pomijany).
- **macOS**: Używa `AVSampleBufferAudioRenderer`, aby przekazać pełny układ przestrzenny do macOS, co umożliwia Spatial Audio na AirPods. Jeśli renderer nie uruchomi się w ciągu dwóch sekund, odtwarzanie wraca do OpenAL Soft.

W scenach przestrzennych widok Miernika na karcie [Wizualizator dźwięku](../reference/tool-tabs/audio-visualizer.md#meter) pokazuje jeden pasek na kanał wraz z wielokanałową głośnością BS.1770. Przebiegi fal na osi czasu, [obiekty rysowalne wizualizatora dźwięku](../reference/library/drawables/audio-visualizers/index.md) i [podgląd mobilny](../reference/tool-tabs/mobile-preview.md) używają miksu stereo.

## Eksport {/* #export-it */}

Użyj pola **Kanały** na karcie [Eksport](../reference/tool-tabs/output.md#audio-channels), aby wybrać eksportowany układ (mono, stereo, dźwięk przestrzenny 5.1 lub 7.1). Nowe eksporty domyślnie używają układu sceny; wybranie innego układu stosuje to samo miksowanie w dół co podczas odtwarzania (co pozwala na przykład wyeksportować scenę 5.1 jako stereo).

Niektóre kodery i kontenery ograniczają obsługiwaną liczbę kanałów:

| Koder | Ograniczenie |
|-------|--------------|
| FFmpeg | AAC 7.1 nie można zapisać do `.aac` (ADTS) ani MPEG-TS. Użyj MP4, MOV lub MKV albo przełącz się na inny kodek, taki jak PCM. |
| AVFoundation | AAC obsługuje 1, 2 lub 6 kanałów. Apple Lossless nie obsługuje 4 ani 8 kanałów (7.1) z powodu różnic w kolejności głośników względem Beutl. Dla nieobsługiwanej liczby kanałów użyj Linear PCM lub kodera FFmpeg. |
| Media Foundation | AAC obsługuje 1, 2 lub 6 kanałów (6 kanałów wymaga systemu Windows 10 lub nowszego). PCM i float obsługują dowolną liczbę kanałów. |

Jeśli eksport przekracza te ograniczenia, Beutl zatrzymuje się z komunikatem o błędzie zamiast tworzyć plik z błędną kolejnością kanałów.

## Powiązane dokumenty {/* #related-documents */}

- [Tworzenie projektu](./create-project.md)
- [Ustawienia sceny](../reference/tool-tabs/scene-settings.md)
- [Eksport](../reference/tool-tabs/output.md)
- [Wizualizator dźwięku](../reference/tool-tabs/audio-visualizer.md)
- [Wspólne właściwości](../reference/library/common-properties.md#sound)

## Źródło {/* #source */}

- [`SpeakerLayout.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Core/SpeakerLayout.cs)
- [`AudioChannelLayout.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioChannelLayout.cs)
- [`AudioChannelMap.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioChannelMap.cs)
- [`PannerNode.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/Graph/Nodes/PannerNode.cs)
- [`AudioPlaybackOutput.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioPlaybackOutput.cs)
- [`SoundPannerViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/SoundPannerProperties/ViewModels/SoundPannerViewModel.cs)
- [`ChannelMapEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/ChannelMapProperties/ViewModels/ChannelMapEditorViewModel.cs)
- [`SceneSettingsService.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor/Services/SceneSettingsService.cs) / [`SceneRateExtensions.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.ProjectSystem/SceneRateExtensions.cs) / [`CreateNewSceneViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/CreateNewSceneViewModel.cs)
- [`AVFEncodingController.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Extensions.AVFoundation/Encoding/AVFEncodingController.cs)
- [`MFEncodingController.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.MediaFoundation/Encoding/MFEncodingController.cs)
- [`FFmpegEncodingController.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.FFmpegWorker/Encoding/FFmpegEncodingController.cs)
