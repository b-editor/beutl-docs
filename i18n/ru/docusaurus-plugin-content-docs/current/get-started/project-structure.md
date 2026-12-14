---
title: Структура проекта
description: Описание файлов, создаваемых в проекте Beutl
sidebar_position: 3
---

Когда вы создаёте проект с именем `MyProject`, Beutl создаёт такую структуру каталогов:

```text
MyProject/
├── MyProject.bep
└── MyProject/
    └── MyProject.scene
```

Данные проекта, сцен и элементов хранятся в JSON. У медиа и метаданных Git есть собственные форматы.

## `MyProject.bep` {/* #myprojectbep */}

В файле проекта записаны сцены, входящие в проект.

## `MyProject.palettes.json` {/* #palettes-file */}

[Цветовые палитры](../reference/tool-tabs/element-property.md#picking-colors-and-palettes) проекта, сохранённые командой **Сохранить в этом проекте**, хранятся в этом файле рядом с файлом проекта, а не в нём самом, поскольку файл проекта содержит только то, что проект отрисовывает. Beutl создаёт этот файл при сохранении первой такой палитры и удаляет вместе с последней.

## `MyProject.scene` {/* #myprojectscene */}

В файле сцены хранятся размер сцены, частота кадров, частота дискретизации, [раскладка динамиков](./multichannel-audio.md), тайминг, основная громкость и элементы на её таймлайне. У каждой сцены проекта своя частота кадров, частота дискретизации и раскладка динамиков.

## `*.belm` {/* #belm */}

В каждом файле элемента хранятся его положение на таймлайне, длительность, слой, имя и параметры отрисовки, звука и эффектов.

## `.beutl` {/* #beutl */}

Здесь Beutl хранит локальное состояние интерфейса, в том числе расположение панелей и состояние представления редактора, а также миниатюру, которую стартовый экран показывает для проекта, в папке `.beutl/thumbnails`.

При закрытии проекта Beutl записывает выбранную сцену в `.beutl/view-state/<имя файла проекта>.config`, и при следующем открытии проект открывается на этой сцене. Если записи нет или в проекте больше нет этой сцены, проект открывается на последней сцене. Запись создаётся только при закрытии проекта, поэтому после сбоя проект открывается на сцене, выбранной при последнем штатном закрытии.

## Файлы Git {/* #git-files */}

Если включён [контроль версий](../reference/tool-tabs/version-control.md), проект использует стандартный репозиторий Git. У репозитория, созданного для проекта, есть каталог `.git`; проект внутри существующего репозитория может использовать этот охватывающий репозиторий.

Локальное состояние интерфейса в `.beutl` исключено из истории проекта. О записи и восстановлении версий см. [Контроль версий](../reference/tool-tabs/version-control.md).

## Файлы, изменённые вне Beutl {/* #changed-on-disk */}

Другая программа, например Git, средство синхронизации или собственные инструменты ИИ-агента, может переписать файл сцены или файлы элементов, пока проект открыт. Beutl проверяет это при повторном показе проекта и перед каждым сохранением, включая автосохранение.

- Когда проект показывается снова и в сцене нет несохранённых правок, Beutl заново читает файлы и сообщает об этом. Это действие можно отменить одним шагом.
- Если в сцене есть несохранённые правки, файлы не удаётся прочитать или изменение затрагивает заблокированный элемент, предупреждение **Изменён на диске** предлагает **Прочитать заново** и **Перезаписать**. То же предупреждение появляется вместо сохранения, которое перезаписало бы чужое изменение.

Файл проекта (`.bep`), включая список сцен, заново не читается.

## Совместимость версий {/* #version-compatibility */}

**Проекты, сохранённые в 2.0.0-preview.17 или новее, требуют версии 2.0.0-preview.17 или новее.** Если вам нужно открыть проект в preview.16 или более ранней версии, создайте резервную копию всей папки проекта перед обновлением.

- **preview.20 (минимум: 2.0.0-preview.17)**: минимальная версия не изменилась, поэтому проекты, сохранённые в preview.20, по-прежнему открываются в preview.17. Версии до preview.20 игнорируют **Источник контура** у [«Выдавливания»](../reference/library/3d-objects/extrusion.md) и выдавливают только фигуры и текст.
- **preview.18 (минимум: 2.0.0-preview.17)**: минимальная версия не изменилась, поэтому preview.17 открывает проекты, сохранённые в preview.18. Она игнорирует новые параметры фаски и 2D-рисования у [«Выдавливания»](../reference/library/3d-objects/extrusion.md) и не может отрисовать сцену, которая [показывает саму себя](../reference/library/references/scene-reference-video.md#referenced-scene-referencedscene).
- **preview.17 (минимум: 2.0.0-preview.17)**: частота кадров, частота дискретизации и раскладка динамиков перенесены с уровня проекта на уровень отдельных сцен. Минимальная версия была повышена, потому что preview.16 и более ранние версии читают их из файла проекта и иначе воспроизводили бы все сцены в 30 к/с, 44,1 кГц и стерео. Когда preview.17 открывает более старый проект, сцены без собственных настроек наследуют значения проекта, а при первом сохранении обновляются поля версий в файле проекта.
- **preview.16 (минимум: 2.0.0-preview.15)**: выражения для разделённых компонентов теперь могут ссылаться на `Value` и `ValueAtTime`, которые preview.14 и более ранние версии отбрасывают при сохранении. См. [Раздельная анимация компонентов](./keyframe.md#separate-components).
- **preview.11 – preview.15 (минимум: 2.0.0-preview.11)**: объединённые строки свойств (например, X и Y в «Перемещении») сохраняют выражение в новом формате, которое старые версии потеряли бы при сохранении. Файлы проекта, сцен и элементов записывают минимально необходимую версию, поэтому старые сборки отказываются их открывать, даже если объединённое выражение не используется. См. [Значения в одной строке](./keyframe.md#joined-rows).
- **preview.10**: порядок отрисовки эффекта [«Контур»](../reference/library/filter-effects/stroke.md) перенесён из `Style` в **Порядок обводки** пера. Сохранённые значения `Style` преобразуются при загрузке, но старые версии игнорируют новый параметр и рисуют обводку поверх содержимого. Поскольку **Порядок обводки** нельзя анимировать, анимированные свойства `Style` загружаются с базовым значением.
- **preview.9**: время таймлайна и медиа хранится внутри в виде целого числа флик (устаревшие строки времени преобразуются при загрузке, а редактор по-прежнему показывает понятное время). С preview.9 по preview.16 частота кадров и частота дискретизации хранились как настройки проекта, а дробные частоты кадров сохранялись в виде рациональных чисел.

## Связанные документы {/* #related-documents */}

- [Создание проекта](./create-project.md)
- [Контроль версий](../reference/tool-tabs/version-control.md)
- [Восстановление повреждённых элементов](./edit-element.md#recovering-damaged-elements)

## Источник {/* #source */}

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
