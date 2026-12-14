---
title: Экспорт видео
description: Как экспортировать проект Beutl в видеофайл
sidebar_position: 7
---

:::note
Страница в разработке
:::

На этой странице объясняется, как экспортировать проект, созданный в Beutl, в видеофайл.

1. Выберите **Вид > Инструменты > Экспорт**, чтобы открыть вкладку «Экспорт».
2. Выберите путь к файлу назначения.
3. Выберите кодировщик и при необходимости настройте подробные параметры.
4. Нажмите кнопку **Экспорт**, чтобы начать экспорт.

Во время экспорта можно продолжать редактирование. На вкладке «Экспорт» отображаются ход выполнения, прошедшее и оставшееся время, число кадров и размер выходного файла, а кнопка **Экспорт** до завершения превращается в **Отмена**. См. [Экспорт](../reference/tool-tabs/output.md#progress).

Выполняющийся экспорт также отображается в разделе **Статус** в заголовке окна, где его можно остановить, и продолжается, если закрыть его вкладку или сцену. Перед выходом, пока идёт экспорт, Beutl спрашивает подтверждение. См. [Отслеживание экспорта в заголовке окна](../reference/tool-tabs/output.md#title-bar).

Если в сцене есть 3D-содержимое, которое невозможно отрисовать (например, из-за недоступности Vulkan или потому что для 3D-сцены нужен буфер больше, чем поддерживает GPU), экспорт останавливается с ошибкой, объясняющей причину, и не записывает кадры без 3D-содержимого.

Новые настройки кодировщика наследуют частоту кадров, частоту дискретизации и аудиоканалы сцены, поэтому сцены 5.1 и 7.1 по умолчанию [экспортируют свои каналы окружающего звука](./multichannel-audio.md#export-it). В FFmpeg доступны выбор кодека с поиском и редакторы параметров для конкретных кодеков, а в Windows также поддерживается кодирование через Media Foundation. Все параметры и пресеты см. в разделе [Экспорт](../reference/tool-tabs/output.md).

## Источник {/* #source */}

- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`Scene3DRenderNode.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Graphics3D/Scene3DRenderNode.cs) (3D-содержимое, которое невозможно отрисовать)
- [`MFEncodingExtension.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.MediaFoundation/Encoding/MFEncodingExtension.cs)
- [`EncoderOptionsEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.FFmpeg/PropertyEditors/EncoderOptionsEditor.cs)
- [`CodecPickerViewModel.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.FFmpeg/PropertyEditors/CodecPickerViewModel.cs)
- [`AudioEncoderSettings.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Media/Encoding/AudioEncoderSettings.cs)
