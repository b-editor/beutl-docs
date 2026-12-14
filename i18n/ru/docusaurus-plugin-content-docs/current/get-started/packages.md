---
title: Материалы и шаблоны
description: Установка материалов, шаблонов объектов и расширений из магазина пакетов и управление ими.
sidebar_position: 10
---

Магазин пакетов распространяет **Расширения**, **Материалы** и **Шаблоны**. Один пакет может содержать и материалы, и шаблоны.

## Установка пакета {/* #install-a-package */}

1. Откройте окно **Расширения** через **Вид → Расширения** в строке меню (оно заменяет удалённое меню **Инструменты**).
2. На странице **Главная** выберите вверху вкладку **Расширения**, **Материалы** или **Шаблоны**.
3. Щёлкните карточку пакета, чтобы открыть страницу с подробностями.
4. Выберите выпуск в списке версий под кнопками в заголовке и нажмите **Установить**.

Страница с подробностями построена в один столбец: заголовок с кнопками установки, обновления и удаления и списком версий, затем скриншоты (если они есть), описание, примечания к выпуску выбранной версии и список **Сведения** с названием, версиями, сайтом и тегами. У установленных пакетов также есть кнопки обновления и удаления.

В представлении **Библиотека** установленные элементы разбиты на вкладки **Пакеты** и **Локальные пакеты**, а на панели вкладок есть кнопка **Проверить обновления**.

Для поиска по названию используйте поле поиска в правом верхнем углу окна. Сочетание **`Ctrl + F`** (**`Cmd + F`** в macOS) переводит фокус в поле поиска и выделяет его текст, не покидая текущую страницу, пока вы не отправите поисковый запрос.

## Использование установленных файлов {/* #use-the-installed-files */}

Откройте вкладку [«Файлы»](../reference/tool-tabs/file-browser.md) и выберите закреплённую папку **Материалы** или **Шаблоны**. Установленные материалы и шаблоны объектов сгруппированы по пакетам: у каждого пакета своя папка, которую вкладка «Файлы» показывает под названием, данным пакету в магазине, на языке приложения. На диске папка сохраняет ID пакета, который вкладка тоже показывает, пока Beutl не узнает название пакета из магазина. Меню шаблонов, такие как [«Добавить из шаблона»](../reference/tool-tabs/timeline.md#saving-clips-as-a-template) на таймлайне, также группируют шаблоны по этим папкам.

Перетащите любой поддерживаемый медиафайл или шаблон объекта прямо на таймлайн. Для шаблонов объектов в браузере файлов могут отображаться миниатюры предпросмотра.

## Отложенные изменения {/* #scheduled-changes */}

Некоторые действия по установке, обновлению или удалению нельзя завершить, пока Beutl работает, и они ставятся в очередь до выхода из приложения. Пока изменения стоят в очереди, на строке пакета в **Библиотеке** и над кнопкой **Отмена** на странице с подробностями появляется **Перезапустить**.

- Нажатие **Перезапустить** сохраняет вашу работу и закрывает Beutl так же, как **Выход**. Затем средства работы с пакетами применяют все изменения из очереди и автоматически очищают ненужные пакеты (останавливаясь только если пакет требует принять лицензию), а в конце показывают **Запустить Beutl** рядом с кнопкой **Закрыть**.
- Обычное закрытие Beutl открывает средства работы с пакетами и ждёт, пока вы нажмёте **Начало**.

Изменения в очереди сохраняются между сеансами. Чтобы отменить запланированное изменение, выберите **Отмена** в меню **…** строки или на странице с подробностями пакета.

## Обновление расширений {/* #updating-extensions */}

Расширения, установленные из магазина, по умолчанию обновляются автоматически: Beutl скачивает обновления в фоновом режиме и применяет их при следующем запуске, прежде чем откроется какой-либо проект. Чтобы получать только уведомления или обновлять расширения только вместе с обновлениями Beutl, измените [время обновления](../settings/extension.md#update-timing) в разделе **Настройки → Расширения**.

Уведомления об обновлении относятся к последнему выпуску, совместимому с вашей версией Beutl, и на странице с подробностями изначально выбран именно этот выпуск, тогда как кнопка **Обновить** на странице с подробностями обновляет до любого выбранного вами совместимого выпуска. Для пакетов, у которых более новые выпуски предназначены только для других версий Beutl, обновление не показывается.

## Совместимость расширений {/* #extension-compatibility */}

Расширения, которые зависят от API, отсутствующих в установленной версии Beutl, нельзя загрузить, установить или обновить. Нажмите **Подробности** в уведомлении об ошибке, чтобы увидеть затронутый пакет и отчёт о совместимости, а затем выберите совместимый выпуск расширения или обновите Beutl. Отклонённое обновление оставляет прежде установленную версию нетронутой.

Если для несовместимых пакетов магазина есть более новый совместимый выпуск, после завершения проверки обновлений Beutl объединяет их в одно предупреждение **Необходимы обновления пакетов.** Нажатие **Открыть** сразу переходит в **Библиотеку** и проверяет обновления, чтобы кнопки обновления были готовы. Для пакетов без доступного обновления, а также для пакетов, установленных вручную, по-прежнему показывается полное сообщение об ошибке.

## Связанные документы {/* #related-documents */}

- [Файлы](../reference/tool-tabs/file-browser.md)
- [Публикация пакетов](../extensions/publish.md)

## Источник {/* #source */}

- [`PackageKind.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageKind.cs)
- [`PackageInstaller.Data.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageInstaller.Data.cs)
- [`PackageDisplayNames.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Api/Services/PackageDisplayNames.cs) (названия пакетов)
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
