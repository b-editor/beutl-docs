---
title: Установка
description: Как установить и обновить Beutl
sidebar_position: 1
---

На этой странице описано, как установить и обновить Beutl.

В командах ниже замените `{version}` на версию Beutl, которую вы устанавливаете.

## Системные требования {/* #system-requirements */}

Beutl поддерживает компьютеры с архитектурой x64 и ARM64. На x64 процессор должен поддерживать x86-64-v2 (инструкции CX16, POPCNT, SSE3, SSSE3, SSE4.1 и SSE4.2). Эти инструкции есть во всех процессорах Intel и AMD, которые ещё поддерживаются производителями; последние процессоры без них перестали поддерживаться примерно в 2013 году. Поскольку встроенная среда выполнения .NET 11 [требует их](https://learn.microsoft.com/dotnet/core/compatibility/jit/11/minimum-hardware-requirements), Beutl 2.0.0-preview.12 и новее не запустится на процессорах x64 без x86-64-v2. Требования для ARM64 не изменились.

## Для Windows {/* #for-windows */}

Сборки для Windows доступны для x64 и ARM64. На устройстве с ARM64 используйте установщик, в имени файла которого есть `arm64`.

### Автономный установщик (рекомендуется) {/* #using-the-standalone-installer-recommended */}

1. Скачайте и запустите `beutl-standalone-setup.exe` (или `beutl-standalone-arm64-setup.exe` для ARM64).
2. Следуйте инструкциям на экране, чтобы завершить установку.
3. Запустите `Beutl.exe`.

Установщик спросит, для кого устанавливать Beutl.

- **Установить только для меня** (рекомендуется): не требует прав администратора и устанавливает Beutl в `%LOCALAPPDATA%\Programs\Beutl`.
- **Установить для всех пользователей**: требует прав администратора и устанавливает Beutl в `Program Files`.

Если Beutl уже установлен, установщик сохраняет прежнюю область установки и больше не спрашивает об этом.

Все пакеты выпусков содержат среду выполнения .NET. Лёгкие установщики и архивы, зависящие от установленной платформы, больше не распространяются; если вы обновляетесь с более старой лёгкой или переносной установки Windows, скачайте автономный установщик.

## Для Debian и Ubuntu {/* #for-debian-and-ubuntu */}

Пакет Debian поддерживает Ubuntu 22.04, 24.04 и 26.04, а также Debian 12 и 13.

### Установка из пакета Debian {/* #installing-from-debian-package */}

1. Скачайте `beutl_{version}_amd64.deb` для x64 или `beutl_{version}_arm64.deb` для ARM64. Измените имя файла в команде ниже в соответствии со скачанным файлом.
2. Выполните следующие команды:
```sh
sudo apt update
sudo apt install ./beutl_{version}_amd64.deb
```
3. Установка завершена.

### Ручная установка {/* #manual-installation */}

1. Скачайте и распакуйте `Beutl-linux-x64-standalone-{version}.zip` или `Beutl-linux-arm64-standalone-{version}.zip` в соответствии с вашей архитектурой.
2. С помощью `chmod` выдайте право на выполнение файлам `Beutl`, `Beutl.ExceptionHandler`, `Beutl.PackageTools.UI`, `Beutl.FFmpegWorker` и `Beutl.AgentToolkit.Mcp`.
3. Запустите `Beutl`.

## Для Linux (Flatpak) {/* #for-linux-flatpak */}

Flatpak позволяет установить Beutl в любом дистрибутиве Linux, не завися от пакетов конкретного дистрибутива.

:::note
Требуется `flatpak` с настроенным удалённым репозиторием Flathub. При первой установке пакет скачивает из Flathub среду выполнения `org.gnome.Platform` 51.
:::

1. Скачайте `Beutl-{version}.flatpak` для x64 или `Beutl-arm64-{version}.flatpak` для ARM64 со страницы выпуска. Измените имя файла в команде ниже в соответствии со скачанным файлом.
2. Установите пакет для текущего пользователя:
```sh
flatpak install --user Beutl-{version}.flatpak
```
3. Запустите Beutl:
```sh
flatpak run net.beditor.Beutl
```

После установки Beutl также появится в меню приложений вашей среды рабочего стола.

### Обновление установки Flatpak {/* #updating-a-flatpak-installation */}

Встроенное средство обновления Beutl скачивает новый пакет Flatpak и устанавливает его в существующую пользовательскую или системную установку для текущей архитектуры. Как и другие обновления (см. [Обновление Beutl](#updating-beutl)), пакет скачивается в фоновом режиме, а установка ждёт вашего подтверждения: нажмите **Установить** в уведомлении о готовности или в диалоге обновления. Если выбрать **Позже**, скачанный пакет сохраняется до выхода из Beutl, и позже его можно установить из диалога обновления (он открывается из всплывающего окна [«Статус»](../reference/index.md#application-status)). Когда обновление завершится, перезапустите Beutl, чтобы начать работать с новой версией. Обновление до preview.20 также один раз скачивает среду выполнения GNOME 51 (около 166 МБ), если она ещё не установлена.

Общесистемные установки (по умолчанию для `flatpak install` и GNOME Software) требуют прав администратора. После нажатия **Установить** ваша среда рабочего стола один раз запросит пароль. Если вы отмените запрос или аутентификация не удастся, нажмите **Повторить** либо откройте **Примечания к выпуску**, чтобы скачать и установить обновление вручную.

## Для macOS {/* #for-macos */}

1. Скачайте `Beutl.osx_arm64.app.zip` (Apple Silicon) или `Beutl.osx_x64.app.zip` (Intel).
2. Дважды щёлкните скачанный архив, чтобы распаковать его.
3. Дважды щёлкните `Beutl.app`, чтобы запустить Beutl.

## Обновление Beutl {/* #updating-beutl */}

Когда Beutl при запуске обнаруживает новую версию, он скачивает обновление в фоновом режиме, чтобы вы могли продолжать работу. Появляется краткое уведомление **Скачивание обновления** (со ссылкой **Примечания к выпуску**), а кнопка [«Статус»](../reference/index.md#application-status) в заголовке окна показывает ход скачивания. Обязательные обновления скачиваются так же, но в уведомлении дополнительно появляется надпись **Для дальнейшего использования нужно обновиться**.

Если вы хотите подтверждать скачивание вручную, отключите **Скачивать обновления автоматически** на странице **Сведения** в настройках. Тогда Beutl будет показывать уведомление с кнопками **Скачать** и **Примечания к выпуску**. Если запущено несколько экземпляров Beutl, автоматически скачивает обновление только один, а в остальных отображается кнопка **Скачать**. Диалог обновления можно открыть из всплывающего окна «Статус» в любой момент: нажмите **Выполнять в фоне**, чтобы скрыть его, или клавишу `Esc`, чтобы отменить обновление.

Когда обновление готово, в уведомлении отображается версия и следующие варианты:

- **Перезапустить и обновить**: закрывает Beutl, устанавливает обновление и снова запускает Beutl. В Windows установщик работает без мастера, в тихом режиме, и показывает только ход выполнения и ошибки. Для пакетов Debian этот вариант называется **Запустить установщик**: Beutl закрывается и устанавливает обновление через `apt` в терминале (с запросом пароля), после чего вы можете снова запустить Beutl.
- **Обновить при выходе**: устанавливает обновление после того, как вы сохраните работу и закроете Beutl; Beutl при этом остаётся закрытым.
- **Примечания к выпуску**: открывает страницу выпуска, не скрывая уведомление.

Для установок Flatpak вместо этого отображаются **Установить** и **Примечания к выпуску**. См. [Обновление установки Flatpak](#updating-a-flatpak-installation).

Если вместе с Beutl обновляются установленные расширения, в уведомлении указывается их число, например **Включены обновления расширений (2)**. См. [Время обновления](../settings/extension.md#update-timing).

Если вы отложите обновление, после перезапуска Beutl использует кэшированный файл, а не скачивает его снова (пакеты Flatpak скачиваются заново). Если скачать или подготовить обновление не удалось, в уведомлении и в диалоге отображаются **Повторить** и этап, на котором произошла ошибка.

При первом запуске только что опубликованной версии в уведомлении появляется кнопка **Примечания к выпуску**, которая открывает страницу выпуска этой версии.

## Перед обновлением {/* #before-updating */}

**Проекты, сохранённые в 2.0.0-preview.16, требуют версии 2.0.0-preview.15 или новее.** Если вам может понадобиться вернуться к preview.14 или более ранней версии, создайте резервную копию всей папки проекта, прежде чем сохранять его в preview.16. См. [Структура проекта](./project-structure.md#version-compatibility).

**Начиная с preview.12, сборки для x64 требуют процессор с поддержкой x86-64-v2.** См. [Системные требования](#system-requirements).

После обновления до preview.16 проверьте части проекта, где используются следующие возможности:

- **Видео**: видео с ключевыми кадрами скорости могут показывать немного другие исходные кадры, так как кривые скорости теперь интегрируются точно. См. [Видео](../reference/library/drawables/sources/video.md).
- **Полярные координаты**: по умолчанию изменяет размер выходного изображения, начинает разворачивать с верха и проецирует верхний край источника на внешний край. См. [Полярные координаты](../reference/library/filter-effects/polar-coordinates.md).
- **Задержка анимации**: время для режима **От центра** и порядок для режима **Случайно** могут отличаться. См. [Задержка анимации](../reference/library/filter-effects/delay-animation.md).
- **Прокси**: после обновления с preview.15 создайте существующие прокси заново. См. [Прокси](../reference/tool-tabs/proxies.md).

Существующие проекты после обновления до preview.15 также могут выглядеть иначе.

- **Переходы между элементами [Подложка](../reference/library/drawables/sources/backdrop.md) (например, между двумя корректирующими слоями)** теперь смешивают лежащие под ними слои. Каждая сторона отрисовывает нижние слои в собственный момент времени, что исключает резкие склейки на границе перехода. Переход «Затухание» между двумя корректирующими слоями теперь в середине проходит через прозрачность, а движущиеся переходы, такие как «Выталкивание», перемещают нижние слои вместе с каждой стороной, если **Очищать буфер** выключен. См. [Переходы](../reference/library/transitions/index.md#usage).
- **Переходы между группами, использующими [Портал](../reference/library/portal/portal-object.md)**, смешивают захваченные нижние слои таким же образом.
- **SVG в кистях-изображениях и 3D-текстурах** теперь отрисовываются с плотностью экрана и могут выглядеть чётче. См. [Файлы SVG](../reference/library/drawables/sources/image.md#svg-files).

Ключевые кадры и выражения теперь работают вместе: при добавлении ключевых кадров к свойству с выражением выражение сохраняется, а при добавлении выражения сохраняются существующие ключевые кадры. См. [Выражения](./keyframe.md#expressions).

В Windows **Перезапустить и обновить** теперь устанавливает обновление без показа мастера установки и автоматически снова запускает Beutl (обновление *до* preview.15 всё ещё показывает мастер, так как установщик запускает старая версия). Новые установки по умолчанию выполняются для текущего пользователя, а существующие установки для всех пользователей остаются общесистемными. См. [Для Windows](#for-windows).

В Windows 11 жесты масштабирования двумя пальцами на точной сенсорной панели теперь масштабируют таймлайн, редактор графиков, граф узлов, предпросмотр, редактор контуров и осциллограмму **Автоматическое разделение по тишине**, как трекпад в macOS. В остальных местах окна такой жест больше не вызывает `Ctrl` + колесо мыши (это исключает случайное изменение чисел или прокрутку списков). В Windows 10 такой жест по-прежнему работает как `Ctrl` + колесо мыши.

Если вы используете ИИ-агента для программирования, [переустановите его интеграцию с Beutl](../advanced/ai-agents.md) после обновления.

## Источник {/* #source */}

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
