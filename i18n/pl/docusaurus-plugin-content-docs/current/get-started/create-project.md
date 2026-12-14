---
title: Tworzenie projektu
description: Jak tworzyć projekty w Beutl i nimi zarządzać
sidebar_position: 2
---

Aby utworzyć projekt, wybierz z paska menu **Plik > Utwórz nowy > Projekt…** albo kliknij **Utwórz nowy projekt** na ekranie startowym.

![Menu Utwórz nowy projekt](_images/2.create-project/menu.png)

![Utwórz nowy projekt na ekranie startowym](_images/2.create-project/start.png)

Okno dialogowe **Utwórz nowy projekt** wyświetla [szablony](#templates) po lewej stronie, a po prawej nazwę projektu, jego lokalizację, format i [układ doków](#dock-layouts).

![Nazwa i lokalizacja projektu](_images/2.create-project/name-location.png)

1. Wybierz szablon, aby wstępnie wypełnić rozmiar, liczbę klatek na sekundę, częstotliwość próbkowania i kanały dźwięku.
2. Wpisz **Nazwę** i **Lokalizację** projektu. Wiersz podglądu poniżej pokazuje ścieżkę folderu, który zostanie utworzony.
3. W razie potrzeby dostosuj **Rozmiar**, **Liczbę klatek na sekundę**, **Częstotliwość próbkowania** lub **Kanały dźwięku**. Przycisk obok pól rozmiaru zamienia szerokość i wysokość miejscami.
4. Wybierz **Układ doków**.
5. Kliknij **[Utwórz nowy]**, aby utworzyć projekt.

![Ustawienia](_images/2.create-project/options.png)

Te ustawienia dotyczą początkowej sceny projektu. Każda scena ma własną liczbę klatek na sekundę, częstotliwość próbkowania i kanały dźwięku, które możesz później zmienić w [Ustawieniach sceny](../reference/tool-tabs/scene-settings.md). Częstotliwość próbkowania określa zarówno dźwięk podglądu, jak i domyślne ustawienie nowych eksportów. Liczbę klatek na sekundę możesz wybrać z ustawień wstępnych albo wpisać dodatnią liczbę całkowitą lub ułamek (na przykład `30000/1001`).

**Kanały dźwięku** określają układ głośników sceny: **Mono**, **Stereo**, **Dźwięk przestrzenny 5.1** lub **Dźwięk przestrzenny 7.1**. Zobacz [Dźwięk wielokanałowy](./multichannel-audio.md).

Jeśli Git jest zainstalowany, zaznacz u dołu okna dialogowego **Śledź historię w Git**, aby zainicjować kontrolę wersji podczas tworzenia projektu. Zobacz [Kontrola wersji](../reference/tool-tabs/version-control.md).

## Szablony {/* #templates */}

**Wbudowane** to lista szablonów dołączonych do Beutl. Wszystkie szablony wbudowane domyślnie używają 44100 Hz i **Stereo**.

| Szablon | Rozmiar | Liczba klatek na sekundę |
|---------|---------|--------------------------|
| Poziomy Full HD | 1920 × 1080 | 30 |
| Pionowy krótki film | 1080 × 1920 | 30 |
| Kwadrat | 1080 × 1080 | 30 |
| 4K UHD | 3840 × 2160 | 30 |
| Rozgrywka 60 kl./s | 1920 × 1080 | 60 |
| Kino 21:9 | 2560 × 1080 | 24 |

Domyślnie okno dialogowe wybiera szablon, którego użyto ostatnio (lub **Poziomy Full HD** przy pierwszym użyciu). Użyj pola **Szukaj**, aby przefiltrować szablony zawierające wszystkie wpisane słowa kluczowe; dopasowanie ignoruje wielkość liter, warianty pełnej i połówkowej szerokości oraz różnice między hiraganą a katakaną.

**Moje szablony** to lista Twoich własnych szablonów. Aby zapisać projekt jako szablon, otwórz go i wybierz **Plik > Zapisz jako szablon**. Beutl zapisuje pakiet `.beutl` o nazwie projektu w katalogu `project-templates` wewnątrz folderu domowego Beutl (domyślnie `~/.beutl`). Utworzenie projektu z własnego szablonu duplikuje ten projekt pod nową nazwą, więc jego rozmiar, liczba klatek na sekundę, częstotliwość próbkowania i kanały dźwięku są wyświetlane tylko do odczytu.

Kliknij przycisk **⋯** przy dowolnym własnym szablonie, aby zmienić jego nazwę, pokazać go w menedżerze plików lub go usunąć. Usunięcie szablonu od razu usuwa go z listy, a przywrócić go możesz przez **Cofnij**, dopóki nie zamkniesz okna dialogowego albo nie zmienisz nazwy lub nie usuniesz innego szablonu (wtedy plik zostaje trwale usunięty).

## Układy doków {/* #dock-layouts */}

**Układ doków** określa, jak są rozmieszczone karty edytora po otwarciu nowego projektu:

- **Pozioma** i **Pionowa**: Układy standardowe, z zamkniętą [listą projektów](#project-list). Dopóki nie wybierzesz jednego z nich jawnie, Beutl wybiera **Pionowa**, jeśli wysokość jest większa niż szerokość, a w przeciwnym razie **Pozioma**.
- **Agent**: Umieszcza kartę Agent po lewej stronie, ustawia podgląd nad osią czasu i otwiera listę projektów obok edytora.
- **Zapisane układy**: Własne układy zapisane na karcie [Układ doków](../reference/tool-tabs/dock-layout.md) pojawiają się pod zapisanymi nazwami. Układ zapisany w preview.18 lub nowszej otwiera lub zamyka też listę projektów tak, jak w chwili zapisu.
- **Szablon**: Pojawia się i jest wybierany automatycznie, gdy wybrany szablon zawiera własny zapisany układ. Lista projektów pozostaje taka, jak ostatnio jej używano.

## Ekran startowy i ostatnie projekty {/* #the-start-screen-and-recent-projects */}

Ekran startowy udostępnia **Utwórz nowy projekt**, **Otwórz projekt**, **Sklonuj repozytorium** i **Samouczki**. Obok nich **Projekty** wyświetlają ostatnie projekty (najnowsze na początku) jako siatkę miniatur lub listę. Przełączaj układy za pomocą **Widok siatki** i **Widok listy**; Beutl zapamiętuje Twój wybór.

- Kliknij projekt raz (lub naciśnij `Enter` na zaznaczonym projekcie), aby go otworzyć. Kliknięcie prawym przyciskiem myszy otwiera menu kontekstowe bez otwierania projektu.
- Miniatury przedstawiają klatkę widoczną w chwili ostatniego zamknięcia projektu (lub środek elementów sceny, jeśli w miejscu głowicy odtwarzania nic się nie pojawiało). Projekty, które nie zostały jeszcze zamknięte od tej aktualizacji, pokazują symbol zastępczy. Miniatury są przechowywane w folderze `.beutl/thumbnails` projektu.
- Gdy jesteś zalogowany do Beutl, lista wyświetla też Twoje repozytoria Beutl. Projekty powiązane ze zdalnym repozytorium Git Beutl są oznaczone jako **Kopia lokalna**. Repozytoria, których nie ma jeszcze na komputerze, pojawiają się po projektach lokalnych z etykietą **Chmura**, czasem ostatniej aktualizacji i ostatnio wysłaną miniaturą (lub ikoną chmury, jeśli jej nie ma). Kliknięcie wpisu **Chmura** otwiera okno **Sklonuj repozytorium** z wstępnie wybranym tym repozytorium (zobacz [Klonowanie repozytorium](../reference/tool-tabs/version-control.md#cloning-a-repository)).

Aby otworzyć inne typy plików, wybierz **Plik > Otwórz > Plik…**. Aby dodać scenę do otwartego projektu, wybierz **Plik > Utwórz nowy > Scena…** lub **Scena > Utwórz nowy…** i podaj jej rozmiar, liczbę klatek na sekundę, częstotliwość próbkowania i kanały dźwięku.

Kliknięcie projektu prawym przyciskiem myszy oferuje **Otwórz**, **Zmień nazwę…**, **Otwórz w Finderze** (**Otwórz w Eksploratorze plików** w systemie Windows, **Otwórz w menedżerze plików** w systemie Linux), **Usuń** i **Usuń z dysku…**.

- **Zmień nazwę…**: Zmienia nazwę projektu. Zobacz [Zmiana nazw projektów i scen](#renaming).
- **Usuń**: Usuwa projekt z listy ostatnich, pozostawiając jego pliki na dysku. Jeśli projekt jest aktualnie wczytany, Beutl najpierw zapisuje jego zmiany i go zamyka.
- **Usuń z dysku…**: Trwale usuwa projekt. Okno potwierdzenia wskazuje, czy Beutl usunie cały folder projektu, czy tylko plik projektu (gdy jest przechowywany we wspólnym katalogu). Jeśli projekt jest wczytany, potwierdzenie zamyka go i odrzuca niezapisane zmiany.
- **Usuń zdalne repozytorium…** (dla repozytoriów **Chmura** i projektów **Kopia lokalna**): Usuwa repozytorium z Beutl po potwierdzeniu jego nazwy. Każda lokalna kopia pozostaje nienaruszona na Twoim komputerze.

Dla repozytoriów **Chmura** menu kontekstowe zawiera tylko **Sklonuj…** i **Usuń zdalne repozytorium…**.

## Zmiana nazw projektów i scen {/* #renaming */}

Aby zmienić nazwę otwartego projektu, wybierz **Plik > Zmień nazwę projektu…** albo kliknij prawym przyciskiem myszy nazwę projektu na pasku tytułu i wybierz **Zmień nazwę…**. **Zmień nazwę…** w menu prawego przycisku myszy na ekranie startowym i na [liście projektów](#project-list) zmienia nazwę dowolnego projektu z listy, który znajduje się na Twoim komputerze; repozytoriów **Chmura** nie można tam przemianować.

Okno dialogowe pokazuje ścieżkę, jaką będzie miał projekt. Gdy projekt leży we własnym folderze o tej samej nazwie, na przykład `MyProject/MyProject.bep`, nazwa folderu i pliku projektu są zmieniane razem; w przeciwnym razie tylko plik projektu. Pliki obok niego, takie jak [plik palet](./project-structure.md#palettes-file), miniatura ekranu startowego i stan widoku, są przenoszone razem z nim, a listy ostatnich projektów to uwzględniają. Wczytany projekt jest zapisywany, zamykany, przemianowywany i otwierany ponownie. Zmiana nazwy jest odrzucana, gdy plików projektu używa eksport, zapis lub operacja kontroli wersji.

Aby zmienić nazwę sceny, wybierz **Scena > Zmień nazwę sceny…** albo kliknij nazwę sceny na pasku tytułu i naciśnij przycisk **Zmień nazwę** obok sceny. Podobnie scena we własnym folderze jest przemianowywana razem z folderem, a w przeciwnym razie tylko jej plik sceny. Plik projektu jest aktualizowany tak, aby wskazywał przemianowaną scenę.

## Przełączanie między projektami {/* #project-list */}

Otwarcie lub utworzenie innego projektu nie zamyka bieżącego. Pozostaje on wczytany w tle ze swoimi kartami, niezapisanymi zmianami i historią cofania. Tura uruchomiona na karcie Agent również trwa, gdy jej projekt jest w tle. Zatrzymuje się, gdy zamkniesz ten projekt, otworzysz go w innym oknie lub zmienisz jego nazwę, a wątek zapisuje powód.

Pasek boczny **Projekty** odzwierciedla listę projektów z ekranu startowego. Przełączaj go przyciskiem **Rozwiń listę projektów** / **Zwiń listę projektów** na pasku tytułu i kliknij dowolny projekt, aby do niego przejść (projekty niewczytane są wyszarzone). Pasek boczny nie pojawia się obok ekranu startowego, a w oknach węższych niż 1024 piksele pozostaje ukryty, dopóki nie zostanie otwarty jako nakładka z paska tytułu.

Przeciągnij prawą krawędź paska bocznego, aby zmienić jego szerokość w zakresie od 180 do 512 pikseli. Obok edytora zatrzymuje się tam, gdzie edytor stałby się węższy niż 768 pikseli. Przeciągnięcie krawędzi poniżej 90 pikseli zamyka pasek boczny, a przycisk na pasku tytułu otwiera go ponownie z poprzednią szerokością. Szerokość dotyczy każdego projektu i nie jest synchronizowana między komputerami. [Układ doków](../reference/tool-tabs/dock-layout.md) może także otwierać lub zamykać pasek boczny.

Kliknięcie projektu na pasku bocznym prawym przyciskiem myszy oferuje **Otwórz**, **Zamknij projekt**, **Zmień nazwę…**, **Otwórz w Finderze** (**Otwórz w Eksploratorze plików** w systemie Windows, **Otwórz w menedżerze plików** w systemie Linux), **Kopiuj ścieżkę**, **Usuń z listy**, **Usuń z dysku…** oraz (dla repozytoriów Beutl) **Usuń zdalne repozytorium…**. **Zamknij projekt** zwalnia projekt z pamięci, pozostawiając go na liście. Gdy w [ustawieniach edytora](../settings/editor.md) włączone jest **Wyładowuj bezczynne projekty**, Beutl zapisuje i wyładowuje też projekty w tle automatycznie po okresie bezczynności.

## Praca w kilku oknach {/* #windows */}

Jedna instancja Beutl może mieć kilka okien, każde z własnym projektem, ułożonych obok siebie.

- **Nowe okno**: **Plik > Nowe okno** (dostępne także w palecie poleceń) otwiera okno z ekranem startowym obok bieżącego. Nie ma domyślnego skrótu klawiszowego; przypisz go w mapie klawiszy.
- **Otwórz w nowym oknie**: Kliknij projekt na pasku bocznym prawym przyciskiem myszy i wybierz **Otwórz w nowym oknie**. Projekt, który już pokazuje inne okno, wysuwa to okno na wierzch. Projekt tego okna jest najpierw zapisywany i zamykany tutaj, a potem otwierany w nowym oknie obok. Pozycja jest ukryta dla repozytorium, które nie zostało jeszcze sklonowane, a ekran startowy nie ma paska bocznego.
- **Ponowne uruchomienie Beutl**: Uruchomienie Beutl, gdy już działa, otwiera okno w działającej instancji zamiast drugiego procesu, a plik `.bep` podany przy uruchomieniu otwiera się w oknie. Dotyczy to tego samego użytkownika, katalogu domowego Beutl i folderu instalacji; kompilacja deweloperska lub inny `BEUTL_HOME` pozostaje osobnym procesem. W macOS ponowne otwarcie aplikacji aktywuje działającą, ale bezpośrednie uruchomienie pliku wykonywalnego z terminala pomija to i uruchamia osobny proces.
- **Zamknij okno**: **Plik > Zamknij okno** zamyka okno, w którym zostało użyte, a zamknięcie ostatniego okna kończy pracę Beutl, także w macOS. W systemach Windows i Linux używa `Alt + F4`, a w macOS nie ma domyślnego skrótu. **Zakończ** zamyka wszystkie okna i zachowuje `Cmd + Q` w macOS. Przed preview.19 `Alt + F4` należał do **Zakończ** w systemach Windows i Linux; skrót przypisany do **Zakończ** samodzielnie jest zachowywany. Gdy trwają eksporty i zamykane jest jedno z kilku okien, pytanie brzmi **Zatrzymać eksport i zamknąć okno?** z przyciskiem **Zatrzymaj i zamknij**.
- **Sceny we własnym oknie**: **Scena > Otwórz we własnym oknie** lub przycisk w wierszu listy scen na pasku tytułu pokazuje inną scenę tego samego projektu w osobnym oknie obok głównego, dzięki czemu możesz edytować obie jednocześnie. Główne okno wraca do sceny, którą pokazywało wcześniej, a polecenie jest niedostępne dla ostatniej sceny, jaką ma okno główne. Wybranie sceny na liście scen, `Ctrl + Tab` lub link do sceny wysuwa jej okno na wierzch. Zamknięcie tego okna pokazuje scenę z powrotem w oknie głównym z tym samym edytorem i historią cofania. Przełączenie okna głównego na inny projekt ukrywa okna scen, a powrót pokazuje je ponownie; usunięcie sceny lub zamknięcie projektu zamyka okno. To polecenie również nie ma domyślnego skrótu.
- **Okna wracają**: Beutl zapamiętuje w stanie widoku projektu (folder `.beutl`), które sceny miały okna i gdzie, i otwiera je ponownie po otwarciu projektu. Po awarii monit odzyskiwania oferuje jedno pole wyboru dla projektu każdego okna, a każdy wraca we własnym oknie; okna scen wracają w takim stanie, w jakim projekt ostatnio zamknięto, ponieważ awaria ich nie zapisuje.
## Źródło {/* #source */}

- [`EditorHostFallback.axaml`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Views/EditorHostFallback.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Views/EditorHostFallback.axaml.cs)
- [`ProjectThumbnailService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/ProjectThumbnailService.cs)
- [`MainViewExtension.cs`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl/Services/PrimitiveImpls/MainViewExtension.cs) / [`WindowCommands.Menu.cs`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl/ViewModels/WindowCommands.Menu.cs) / [`Strings.resx`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl.Language/Strings.resx) (okna)
- [`ProjectDiskDeletion.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl/Services/ProjectDiskDeletion.cs) / [`ProjectListViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/ProjectListViewModel.cs) (usuwanie i kasowanie wczytanego projektu)
- [`ProjectListView.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Views/ProjectListView.axaml) (lista **Projekty** na pasku bocznym)
- [`MainViewModel.Menu.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/MainViewModel.Menu.cs) (menu **Plik**)
- [`CreateNewProject.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Views/Dialogs/CreateNewProject.axaml) / [`CreateNewProjectViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/CreateNewProjectViewModel.cs)
- [`ProjectTemplateItem.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/ProjectTemplateItem.cs) / [`ProjectTemplateLibrary.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Services/ProjectTemplateLibrary.cs) (szablony)
- [`BuiltInDockLayout.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/DockLayoutTab/BuiltInDockLayout.cs) (układy doków)
- [`EditViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/EditViewModel.cs)
- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`ProjectDiskRename.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/ProjectDiskRename.cs) / [`SceneDiskRename.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/SceneDiskRename.cs) / [`WindowCommands.Menu.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/WindowCommands.Menu.cs) (zmiana nazw)
- [`ProjectListViewModel.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/ProjectListViewModel.cs) (szerokość paska bocznego) / [`BuiltInDockLayout.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/DockLayoutTab/BuiltInDockLayout.cs) (układy i lista projektów)
- [`EditorHostFallback.Repositories.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl/Views/EditorHostFallback.Repositories.cs) / [`RecentProjectItem.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/RecentProjectItem.cs) (repozytoria Beutl na ekranie startowym)
