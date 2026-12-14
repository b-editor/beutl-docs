---
title: Eksport wideo
description: Jak wyeksportować projekt Beutl do pliku wideo
sidebar_position: 7
---

:::note
Praca w toku
:::

Ta strona wyjaśnia, jak wyeksportować projekt utworzony w Beutl do pliku wideo.

1. Wybierz **Widok > Narzędzia > Eksport**, aby otworzyć kartę Eksport.
2. Wybierz ścieżkę pliku docelowego.
3. Wybierz koder i w razie potrzeby dostosuj szczegółowe ustawienia.
4. Kliknij przycisk **Eksport**, aby rozpocząć eksportowanie.

Podczas eksportu możesz dalej edytować. Karta Eksport wyświetla postęp, czas, który upłynął i który pozostał, liczbę klatek oraz rozmiar wyjściowy, a przycisk **Eksport** zmienia się w **Anuluj**, dopóki eksport się nie zakończy. Zobacz [Eksport](../reference/tool-tabs/output.md#progress).

Trwający eksport pojawia się też w pozycji **Stan** na pasku tytułu, gdzie możesz go zatrzymać, i trwa dalej po zamknięciu jego karty lub sceny. Beutl pyta o potwierdzenie przed zakończeniem pracy, gdy trwa eksport. Zobacz [Śledzenie eksportów na pasku tytułu](../reference/tool-tabs/output.md#title-bar).

Jeśli scena zawiera zawartość 3D, której nie da się wyrenderować — na przykład dlatego, że Vulkan jest niedostępny lub scena 3D wymaga większego bufora, niż obsługuje GPU — eksport zatrzymuje się z błędem wyjaśniającym przyczynę, zamiast zapisywać klatki bez zawartości 3D.

Nowe ustawienia kodera dziedziczą liczbę klatek na sekundę, częstotliwość próbkowania dźwięku i kanały dźwięku sceny, więc sceny 5.1 i 7.1 domyślnie [eksportują kanały przestrzenne](./multichannel-audio.md#export-it). FFmpeg udostępnia wyszukiwalny wybór kodeka i edytory opcji specyficznych dla kodeka, a w systemie Windows obsługiwane jest też kodowanie Media Foundation. Pełne opcje i ustawienia wstępne znajdziesz w [Eksport](../reference/tool-tabs/output.md).

## Źródło {/* #source */}

- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`Scene3DRenderNode.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Graphics3D/Scene3DRenderNode.cs) (zawartość 3D, której nie da się wyrenderować)
- [`MFEncodingExtension.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.MediaFoundation/Encoding/MFEncodingExtension.cs)
- [`EncoderOptionsEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.FFmpeg/PropertyEditors/EncoderOptionsEditor.cs)
- [`CodecPickerViewModel.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.FFmpeg/PropertyEditors/CodecPickerViewModel.cs)
- [`AudioEncoderSettings.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Media/Encoding/AudioEncoderSettings.cs)
