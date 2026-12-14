---
title: Materiały i szablony
description: Instaluj materiały, szablony obiektów i rozszerzenia ze sklepu z pakietami i zarządzaj nimi.
sidebar_position: 10
---

Sklep z pakietami dystrybuuje **Rozszerzenia**, **Materiały** i **Szablony**. Jeden pakiet może zawierać zarówno materiały, jak i szablony.

## Zainstaluj pakiet {/* #install-a-package */}

1. Otwórz okno **Rozszerzenia** przez **Widok → Rozszerzenia** na pasku menu (zastępuje to usunięte menu **Narzędzia**).
2. Na stronie **Strona główna** wybierz u góry kartę **Rozszerzenia**, **Materiały** lub **Szablony**.
3. Kliknij kartę pakietu, aby otworzyć jego stronę ze szczegółami.
4. Wybierz wydanie z selektora wersji pod przyciskami nagłówka i kliknij **Zainstaluj**.

Strona szczegółów ma układ jednokolumnowy: nagłówek z przyciskami instalacji, aktualizacji i odinstalowania oraz selektorem wersji, następnie zrzuty ekranu (jeśli są), opis, informacje o wydaniu wybranej wersji i listę **Informacje** z nazwą, wersjami, stroną internetową i tagami. Zainstalowane pakiety mają także przyciski aktualizacji i odinstalowania.

Widok **Biblioteka** porządkuje zainstalowane elementy na kartach **Pakiety** i **Pakiety lokalne**, a na pasku kart znajduje się **Sprawdź aktualizacje**.

Aby szukać według nazwy, użyj pola wyszukiwania w prawym górnym rogu okna. Naciśnięcie **`Ctrl + F`** (**`Cmd + F`** w macOS) ustawia fokus w polu wyszukiwania i zaznacza jego tekst, nie opuszczając bieżącej strony, dopóki nie wyślesz wyszukiwania.

## Użyj zainstalowanych plików {/* #use-the-installed-files */}

Otwórz kartę [Pliki](../reference/tool-tabs/file-browser.md) i wybierz przypięty folder **Materiały** lub **Szablony**. Zainstalowane materiały i szablony obiektów są pogrupowane według pakietów: każdy pakiet ma własny folder, który karta Pliki pokazuje pod nazwą nadaną pakietowi przez sklep, w języku aplikacji. Na dysku folder zachowuje identyfikator pakietu, który karta też pokazuje, dopóki Beutl nie pozna nazwy pakietu ze sklepu. Menu szablonów, takie jak [Dodaj z szablonu](../reference/tool-tabs/timeline.md#saving-clips-as-a-template) na osi czasu, grupują szablony również według tych folderów.

Przeciągnij dowolny obsługiwany plik multimedialny lub szablon obiektu bezpośrednio na oś czasu. Szablony obiektów mogą wyświetlać miniatury podglądu w przeglądarce plików.

## Zaplanowane zmiany {/* #scheduled-changes */}

Niektórych akcji instalacji, aktualizacji lub odinstalowania nie można ukończyć, gdy Beutl działa, i są kolejkowane do zastosowania przy zamknięciu aplikacji. Gdy zmiany są w kolejce, w wierszu pakietu w **Bibliotece** oraz nad przyciskiem **Anuluj** na stronie szczegółów pojawia się **Uruchom ponownie**.

- Kliknięcie **Uruchom ponownie** zapisuje pracę i zamyka Beutl tak samo jak **Zakończ**. Narzędzia pakietów stosują następnie wszystkie zakolejkowane zmiany i automatycznie czyszczą niepotrzebne pakiety (zatrzymując się tylko wtedy, gdy pakiet wymaga akceptacji licencji), a kończą się przyciskiem **Uruchom Beutl** obok **Zamknij**.
- Zwykłe zamknięcie Beutl otwiera narzędzia pakietów i czeka, aż klikniesz **Uruchom**.

Zakolejkowane zmiany są zachowywane między sesjami. Aby anulować zaplanowaną zmianę, wybierz **Anuluj** z menu **…** wiersza lub ze strony szczegółów pakietu.

## Aktualizowanie rozszerzeń {/* #updating-extensions */}

Rozszerzenia zainstalowane ze sklepu domyślnie aktualizują się automatycznie: Beutl pobiera aktualizacje w tle i stosuje je przy następnym uruchomieniu, zanim zostanie otwarty jakikolwiek projekt. Aby przełączyć się na same powiadomienia albo aktualizować rozszerzenia tylko razem z aktualizacjami Beutl, dostosuj [Moment aktualizacji](../settings/extension.md#update-timing) w **Ustawienia → Rozszerzenia**.

Powiadomienia o aktualizacjach dotyczą najnowszego wydania zgodnego z Twoją wersją Beutl, a strona szczegółów początkowo wybiera to wydanie — natomiast przycisk **Aktualizuj** na stronie szczegółów aktualizuje do dowolnego zgodnego wydania, które wybierzesz. Pakiety, których nowsze wydania są przeznaczone tylko dla innych wersji Beutl, nie pokazują aktualizacji.

## Zgodność rozszerzeń {/* #extension-compatibility */}

Rozszerzeń, które zależą od interfejsów API nieobecnych w zainstalowanej wersji Beutl, nie można wczytać, zainstalować ani zaktualizować. Kliknij **Szczegóły** w powiadomieniu o błędzie, aby zobaczyć dotknięty pakiet i raport zgodności, a następnie wybierz zgodne wydanie rozszerzenia lub zaktualizuj Beutl. Odrzucona aktualizacja pozostawia wcześniej zainstalowaną wersję nienaruszoną.

Jeśli niezgodne pakiety ze sklepu mają dostępne nowsze zgodne wydanie, Beutl łączy je w jedno ostrzeżenie **Wymagane są aktualizacje pakietów.** po zakończeniu sprawdzania aktualizacji. Kliknięcie **Otwórz** przenosi prosto do **Biblioteki** i sprawdza aktualizacje, aby przyciski aktualizacji były gotowe. Pakiety bez dostępnej aktualizacji, a także pakiety instalowane z zewnątrz, nadal pokazują pełny błąd.

## Powiązane dokumenty {/* #related-documents */}

- [Pliki](../reference/tool-tabs/file-browser.md)
- [Publikowanie pakietów](../extensions/publish.md)

## Źródło {/* #source */}

- [`PackageKind.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageKind.cs)
- [`PackageInstaller.Data.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageInstaller.Data.cs)
- [`PackageDisplayNames.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Api/Services/PackageDisplayNames.cs) (nazwy pakietów)
- [`PackageDetailsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl/ViewModels/ExtensionsPages/DiscoverPages/PackageDetailsPageViewModel.cs)
- [`DiscoverPage.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl/Pages/ExtensionsPages/DiscoverPage.axaml)
- [`PackageDetailsPage.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl/Pages/ExtensionsPages/DiscoverPages/PackageDetailsPage.axaml)
- [`LibraryPage.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl/Pages/ExtensionsPages/LibraryPage.axaml)
- [`PackageChangesQueue.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Api/Services/PackageChangesQueue.cs)
- [`MainViewModel.Shutdown.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/MainViewModel.Shutdown.cs)
- [`PackageOperationHandler.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/ExtensionsPages/PackageOperationHandler.cs)
- [`PackageOperationHandler.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/ViewModels/ExtensionsPages/PackageOperationHandler.cs) / [`LibraryPage.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Pages/ExtensionsPages/LibraryPage.axaml) / [`PackageDetailsPage.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Pages/ExtensionsPages/DiscoverPages/PackageDetailsPage.axaml)
- [`ResultPage.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.PackageTools.UI/Views/ResultPage.axaml)
- [`AfterLoadingExtensionsTask.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/Services/StartupTasks/AfterLoadingExtensionsTask.cs)
- [`CheckForPackageUpdatesTask.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/StartupTasks/CheckForPackageUpdatesTask.cs)
- [`ExtensionsPage.axaml.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Pages/ExtensionsPage.axaml.cs) / [`Release.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Api/Objects/Release.cs) / [`PackageDetailsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/ViewModels/ExtensionsPages/DiscoverPages/PackageDetailsPageViewModel.cs)
- [`CheckForPackageUpdatesTask.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/StartupTasks/CheckForPackageUpdatesTask.cs) / [`PackageManager.ExtensionUpdates.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Api/Services/PackageManager.ExtensionUpdates.cs)
