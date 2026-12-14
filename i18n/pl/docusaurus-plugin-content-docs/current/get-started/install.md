---
title: Instalacja
description: Jak zainstalować i zaktualizować Beutl
sidebar_position: 1
---

Ta strona wyjaśnia, jak zainstalować i zaktualizować Beutl.

W poniższych poleceniach zastąp `{version}` wersją Beutl, którą instalujesz.

## Wymagania systemowe {/* #system-requirements */}

Beutl obsługuje komputery x64 i ARM64. Na x64 procesor musi obsługiwać x86-64-v2 (instrukcje CX16, POPCNT, SSE3, SSSE3, SSE4.1 i SSE4.2). Wszystkie procesory Intel i AMD, które są nadal wspierane przez producentów, zawierają te instrukcje; ostatnie procesory bez nich przestały być wspierane około 2013 roku. Ponieważ dołączone środowisko uruchomieniowe .NET 11 [wymaga ich](https://learn.microsoft.com/dotnet/core/compatibility/jit/11/minimum-hardware-requirements), Beutl 2.0.0-preview.12 i nowsze nie uruchomią się na procesorach x64 bez x86-64-v2. Wymagania dla ARM64 nie uległy zmianie.

## Windows {/* #for-windows */}

Wersje dla systemu Windows są dostępne zarówno dla x64, jak i ARM64. Na urządzeniu z ARM64 użyj instalatora z `arm64` w nazwie pliku.

### Instalator samodzielny (zalecane) {/* #using-the-standalone-installer-recommended */}

1. Pobierz i uruchom `beutl-standalone-setup.exe` (lub `beutl-standalone-arm64-setup.exe` na ARM64).
2. Postępuj zgodnie z instrukcjami na ekranie, aby dokończyć instalację.
3. Uruchom `Beutl.exe`.

Instalator pyta, kto ma mieć dostęp do Beutl:

- **Zainstaluj tylko dla mnie** (zalecane): Nie wymaga uprawnień administratora i instaluje w `%LOCALAPPDATA%\Programs\Beutl`.
- **Zainstaluj dla wszystkich użytkowników**: Wymaga uprawnień administratora i instaluje w `Program Files`.

Jeśli Beutl jest już zainstalowany, instalator zachowuje dotychczasowy zakres instalacji i nie pyta ponownie.

Wszystkie pakiety wydań zawierają środowisko uruchomieniowe .NET. Lekkie instalatory i archiwa zależne od frameworka nie są już dystrybuowane; jeśli aktualizujesz starszą lekką lub przenośną instalację w systemie Windows, pobierz zamiast tego instalator samodzielny.

## Debian i Ubuntu {/* #for-debian-and-ubuntu */}

Pakiet Debian obsługuje Ubuntu 22.04, 24.04 i 26.04 oraz Debiana 12 i 13.

### Instalacja z pakietu Debian {/* #installing-from-debian-package */}

1. Pobierz `beutl_{version}_amd64.deb` dla x64 lub `beutl_{version}_arm64.deb` dla ARM64. Dostosuj nazwę pliku w poniższym poleceniu do pobranego pliku.
2. Uruchom następujące polecenia:
```sh
sudo apt update
sudo apt install ./beutl_{version}_amd64.deb
```
3. Instalacja jest zakończona.

### Instalacja ręczna {/* #manual-installation */}

1. Pobierz i rozpakuj `Beutl-linux-x64-standalone-{version}.zip` lub `Beutl-linux-arm64-standalone-{version}.zip` odpowiednio do swojej architektury.
2. Użyj `chmod`, aby nadać uprawnienie wykonywania plikom `Beutl`, `Beutl.ExceptionHandler`, `Beutl.PackageTools.UI`, `Beutl.FFmpegWorker` i `Beutl.AgentToolkit.Mcp`.
3. Uruchom `Beutl`.

## Linux (Flatpak) {/* #for-linux-flatpak */}

Flatpak pozwala zainstalować Beutl w dowolnej dystrybucji Linuksa bez polegania na pakiecie specyficznym dla dystrybucji.

:::note
Wymaga `flatpak` ze skonfigurowanym repozytorium Flathub. Przy pierwszej instalacji pakiet pobiera z Flathub środowisko uruchomieniowe `org.gnome.Platform` 51.
:::

1. Pobierz ze strony wydania `Beutl-{version}.flatpak` dla x64 lub `Beutl-arm64-{version}.flatpak` dla ARM64. Dostosuj nazwę pliku w poniższym poleceniu do pobranego pliku.
2. Zainstaluj pakiet dla bieżącego użytkownika:
```sh
flatpak install --user Beutl-{version}.flatpak
```
3. Uruchom Beutl:
```sh
flatpak run net.beditor.Beutl
```

Po instalacji Beutl pojawia się też w menu aplikacji Twojego środowiska graficznego.

### Aktualizowanie instalacji Flatpak {/* #updating-a-flatpak-installation */}

Wbudowany w Beutl aktualizator pobiera nowy pakiet Flatpak i instaluje go w istniejącej instalacji użytkownika lub systemowej dla bieżącej architektury. Tak jak inne aktualizacje (zobacz [Aktualizowanie Beutl](#updating-beutl)), pakiet pobiera się w tle, a instalacja czeka na Twoje potwierdzenie: kliknij **Zainstaluj** w powiadomieniu o gotowości lub w oknie aktualizacji. Wybranie **Później** zachowuje pobrany pakiet do czasu zamknięcia Beutl, dzięki czemu możesz zainstalować go później z okna aktualizacji (dostępnego z wyskakującego okna [Stan](../reference/index.md#application-status)). Po zakończeniu aktualizacji uruchom Beutl ponownie, aby korzystać z nowej wersji. Aktualizacja do preview.20 pobiera też jednorazowo środowisko uruchomieniowe GNOME 51 (około 166 MB), o ile nie jest już zainstalowane.

Instalacje ogólnosystemowe (domyślne dla `flatpak install` i GNOME Software) wymagają uprawnień administratora. Po kliknięciu **Zainstaluj** Twoje środowisko graficzne jednorazowo poprosi o hasło. Jeśli anulujesz lub uwierzytelnienie się nie powiedzie, kliknij **Ponów** albo otwórz **Informacje o wydaniu**, aby pobrać i zainstalować aktualizację ręcznie.

## macOS {/* #for-macos */}

1. Pobierz `Beutl.osx_arm64.app.zip` (Apple Silicon) lub `Beutl.osx_x64.app.zip` (Intel).
2. Kliknij dwukrotnie pobrane archiwum, aby je rozpakować.
3. Kliknij dwukrotnie `Beutl.app`, aby uruchomić Beutl.

## Aktualizowanie Beutl {/* #updating-beutl */}

Gdy Beutl wykryje przy uruchomieniu nową wersję, pobiera aktualizację w tle, abyś mógł dalej edytować. Pojawia się krótkie powiadomienie **Pobieranie aktualizacji** (z linkiem **Informacje o wydaniu**), a przycisk [Stan](../reference/index.md#application-status) na pasku tytułu pokazuje postęp pobierania. Aktualizacje obowiązkowe są pobierane tak samo, a do powiadomienia dodawany jest komunikat **Wymagana aktualizacja, aby dalej korzystać**.

Jeśli wolisz zatwierdzać pobieranie ręcznie, wyłącz **Pobieraj aktualizacje automatycznie** na stronie **Informacje** w Ustawieniach. Beutl pokaże wtedy powiadomienie z przyciskami **Pobierz** i **Informacje o wydaniu**. Gdy działa kilka instancji Beutl, automatycznie pobiera tylko jedna, a pozostałe pokazują przycisk **Pobierz**. Okno aktualizacji możesz w każdej chwili otworzyć z wyskakującego okna Stan; kliknij **Uruchom w tle**, aby je ukryć, lub naciśnij `Esc`, aby anulować aktualizację.

Gdy aktualizacja jest gotowa, powiadomienie wyświetla wersję i następujące opcje:

- **Uruchom ponownie i zaktualizuj**: Zamyka Beutl, instaluje aktualizację i uruchamia Beutl ponownie. W systemie Windows instalator działa po cichu, bez kreatora, i pokazuje tylko postęp oraz błędy. W przypadku pakietów Debian ta opcja nazywa się **Uruchom instalator**: Beutl zamyka się i instaluje aktualizację przez `apt` w terminalu (prosząc o hasło), po czym możesz ponownie uruchomić Beutl.
- **Aktualizuj przy zamknięciu**: Instaluje aktualizację po zapisaniu pracy i zamknięciu Beutl, pozostawiając Beutl zamknięty.
- **Informacje o wydaniu**: Otwiera stronę wydania, pozostawiając powiadomienie widoczne.

Instalacje Flatpak pokazują zamiast tego **Zainstaluj** i **Informacje o wydaniu**. Zobacz [Aktualizowanie instalacji Flatpak](#updating-a-flatpak-installation).

Jeśli zainstalowane rozszerzenia są aktualizowane razem z Beutl, powiadomienie zawiera ich liczbę, na przykład **Dołączone aktualizacje rozszerzeń (2)**. Zobacz [Moment aktualizacji](../settings/extension.md#update-timing).

Jeśli odłożysz aktualizację, Beutl po ponownym uruchomieniu użyje pliku z pamięci podręcznej zamiast pobierać go jeszcze raz (pakiety Flatpak są pobierane ponownie). Jeśli pobieranie lub przygotowanie aktualizacji się nie powiedzie, zarówno powiadomienie, jak i okno wyświetlą **Ponów** wraz z krokiem, który się nie powiódł.

Przy pierwszym uruchomieniu nowo opublikowanej wersji powiadomienie oferuje przycisk **Informacje o wydaniu**, który otwiera stronę wydania tej wersji.

## Przed aktualizacją {/* #before-updating */}

**Projekty zapisane w 2.0.0-preview.16 wymagają 2.0.0-preview.15 lub nowszej.** Jeśli możesz potrzebować powrotu do preview.14 lub wcześniejszej, utwórz kopię zapasową całego folderu projektu przed zapisaniem w preview.16. Zobacz [Struktura projektu](./project-structure.md#version-compatibility).

**Od preview.12 kompilacje x64 wymagają procesora z obsługą x86-64-v2.** Zobacz [Wymagania systemowe](#system-requirements).

Po aktualizacji do preview.16 sprawdź fragmenty projektu, które korzystają z tych funkcji:

- **Wideo**: Filmy z animowaną w klatkach kluczowych prędkością mogą wyświetlać nieco inne klatki źródłowe, ponieważ krzywe prędkości są teraz całkowane dokładnie. Zobacz [Wideo](../reference/library/drawables/sources/video.md).
- **Współrzędne biegunowe**: Domyślnie zmieniają rozmiar wyniku, zaczynają zawijanie od góry i mapują górną krawędź źródła na zewnętrzny brzeg. Zobacz [Współrzędne biegunowe](../reference/library/filter-effects/polar-coordinates.md).
- **Animacja z opóźnieniem**: Czas dla `From center` i kolejność dla `Random` mogą się różnić. Zobacz [Animacja z opóźnieniem](../reference/library/filter-effects/delay-animation.md).
- **Proxy**: Po aktualizacji z preview.15 wygeneruj istniejące proxy ponownie. Zobacz [Proxy](../reference/tool-tabs/proxies.md).

Istniejące projekty mogą też wyglądać inaczej po aktualizacji do preview.15:

- **Przejścia między elementami [Tło źródłowe](../reference/library/drawables/sources/backdrop.md) (takimi jak dwie warstwy dopasowania)** teraz mieszają znajdujące się pod nimi warstwy. Każda strona renderuje warstwy spod spodu w swoim własnym czasie, co zapobiega gwałtownym cięciom na granicy przejścia. Zanikanie między dwiema warstwami dopasowania przechodzi teraz w środku przez przezroczystość, a przejścia z ruchem, takie jak Wypychanie, przesuwają leżące pod spodem warstwy razem z każdą stroną, gdy **Wyczyść bufor** jest wyłączone. Zobacz [Przejścia](../reference/library/transitions/index.md#usage).
- **Przejścia między grupami używającymi [Portal](../reference/library/portal/portal-object.md)** w ten sam sposób mieszają przechwycone warstwy spod spodu.
- **SVG w pędzlach obrazu i teksturach 3D** są teraz renderowane w gęstości wyświetlania i mogą wyglądać ostrzej. Zobacz [Pliki SVG](../reference/library/drawables/sources/image.md#svg-files).

Klatki kluczowe i wyrażenia działają teraz razem: dodanie klatek kluczowych do właściwości z wyrażeniem zachowuje wyrażenie, a dodanie wyrażenia zachowuje istniejące klatki kluczowe. Zobacz [Wyrażenia](./keyframe.md#expressions).

W systemie Windows **Uruchom ponownie i zaktualizuj** instaluje teraz bez wyświetlania kreatora instalacji i automatycznie uruchamia Beutl ponownie (aktualizacja *do* preview.15 nadal pokazuje kreatora, ponieważ instalator uruchamia starsza wersja). Nowe instalacje domyślnie są przeznaczone dla bieżącego użytkownika, a istniejące instalacje dla wszystkich użytkowników pozostają ogólnosystemowe. Zobacz [Windows](#for-windows).

W systemie Windows 11 gesty szczypania na precyzyjnym touchpadzie przybliżają teraz oś czasu, Edytor wykresów, graf węzłów, podgląd, edytor ścieżek i przebieg fali **Automatycznego podziału według ciszy**, tak samo jak na trackpadzie macOS. W pozostałych miejscach okna szczypanie nie wywołuje już `Ctrl` + kółko (co zapobiega niezamierzonej zmianie liczb lub przewijaniu list). W systemie Windows 10 szczypanie nadal działa jak `Ctrl` + kółko.

Jeśli używasz agenta AI do kodowania, po aktualizacji [zainstaluj ponownie jego integrację z Beutl](../advanced/ai-agents.md).

## Źródło {/* #source */}

- [`FlatpakUpdater.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/FlatpakUpdater.cs)
- [`AppUpdateController.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/AppUpdateController.cs) / [`StartupNotificationService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/StartupNotificationService.cs)
- [`UpdateDialogViewModel.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/ViewModels/Dialogs/UpdateDialogViewModel.cs)
- [`release.yml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/.github/workflows/release.yml)
- [`build-debian-package.yml`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/.github/workflows/build-debian-package.yml)
- [`build-flatpak-package.yml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/.github/workflows/build-flatpak-package.yml)
- [`Build.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/nukebuild/Build.cs)
- [`global.json`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/global.json)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Core/Serialization/FileFormat.cs)
- [`AppUpdateController.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Services/AppUpdateController.cs) / [`UpdateConfig.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Configuration/UpdateConfig.cs) / [`InformationPage.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Pages/SettingsPages/InformationPage.axaml)
- [`BitmapColorSpaceMapping.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Engine/Media/BitmapColorSpaceMapping.cs)
- [`CheckForUpdatesTask.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/StartupTasks/CheckForUpdatesTask.cs) / [`AppUpdateController.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/AppUpdateController.cs) / [`UpdateDialogViewModel.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/ViewModels/Dialogs/UpdateDialogViewModel.cs) / [`UpdateDownloadCache.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/UpdateDownloadCache.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Core/Serialization/FileFormat.cs) / [`ProxyStoreIndex.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Engine/Media/Proxy/ProxyStoreIndex.cs) / [`UpdateConfig.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Configuration/UpdateConfig.cs)
- [`LayerEffect.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Engine/Graphics/FilterEffects/LayerEffect.cs) / [`Clipping.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Engine/Graphics/FilterEffects/Clipping.cs)
- [`beutl-setup.iss`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/nukebuild/beutl-setup.iss) / [`UpdateDialogViewModel.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl/ViewModels/Dialogs/UpdateDialogViewModel.cs) / [`DebianPackageInstaller.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl/Services/DebianPackageInstaller.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Core/Serialization/FileFormat.cs) / [`ElementTransitions.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.ProjectSystem/ProjectSystem/ElementTransitions.cs) / [`NativeScrollInput.Windows.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/Helpers/NativeScrollInput.Windows.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Core/Serialization/FileFormat.cs)
- [`net.beditor.Beutl.yml`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/packages/flatpak/net.beditor.Beutl.yml)
