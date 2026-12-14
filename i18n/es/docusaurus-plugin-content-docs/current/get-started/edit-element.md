---
title: Editar elementos
description: 'Cómo agregar efectos y transformaciones a los elementos, ajustar los tiempos, dividirlos y recuperar elementos dañados'
sidebar_position: 5
---

Esta página explica cómo editar los elementos de la línea de tiempo, incluidos agregar efectos y transformaciones, ajustar los tiempos, dividirlos, renombrarlos y recuperar datos faltantes o dañados.

## Conocimientos previos {/* #prerequisite-knowledge */}

Esta página usa el término **objeto de dibujo**. Consulta [Proceso de renderizado](../advanced/rendering-process.md) para obtener más detalles.

![Editor de escenas con un rectángulo seleccionado](./_images/editor-overview.png)

## Agregar efectos {/* #adding-effects */}

Primero, selecciona el elemento de destino en la línea de tiempo para mostrar sus propiedades en el editor de propiedades de la derecha.

Para agregar un efecto directamente a un objeto de dibujo, haz clic en el botón `+` de **Efecto de filtro** y elige el efecto que quieras agregar.

<video controls muted playsInline title="" src="_images/5.edit-element/add-effect-in-property-editor.mp4" />

También puedes arrastrar y soltar un efecto desde la Biblioteca sobre **Efecto de filtro**.

<video controls muted playsInline title="" src="_images/5.edit-element/add-effect-via-library.mp4" />

## Transformación {/* #transform */}

Las transformaciones te permiten mover, rotar, escalar o distorsionar un objeto.

Para agregar una transformación directamente a un objeto de dibujo, haz clic en el botón `+` de **Transformación** y elige el tipo de transformación.

Todos los objetos nuevos ya incluyen las transformaciones **Traslación**, **Rotación** y **Escala**, para que puedas ajustar de inmediato su posición, su rotación y su escala. Al hacer clic en `+` siempre se agrega otra transformación en lugar de reemplazar las existentes. Consulta [Transformaciones y efectos](../reference/tool-tabs/element-property.md#transforms-and-effects).

### Editar transformaciones en la vista previa {/* #editing-transforms-on-the-preview */}

Cuando la herramienta **Mover** de la vista previa está activa y la reproducción está detenida, Beutl muestra manejadores de transformación alrededor del objeto seleccionado para que puedas ajustarlo directamente en pantalla:

- Arrastra el **centro** para moverlo (agrega o actualiza una transformación `Translate`).
- Arrastra un manejador de **esquina o de borde** para cambiar su tamaño (agrega o actualiza una transformación `Scale`).
- Arrastra el manejador de **rotación**, justo fuera de una esquina, para rotarlo (agrega o actualiza una transformación `Rotation`).

Al arrastrar un manejador, se agrega automáticamente la transformación correspondiente si el objeto todavía no la tiene. Las transformaciones colocadas dentro de un efecto de filtro no se pueden editar desde la vista previa. Los manejadores también aparecen sobre la [vista previa HDR](../settings/preview.md#hdr-preview). En un trackpad de macOS, el ajuste de la rotación con `Shift` ofrece [respuesta háptica](../reference/tool-tabs/timeline.md#trackpad-haptic-feedback).

<video controls muted playsInline title="" src="_images/5.edit-element/add-transform.mp4" />

## Elegir destinos de referencia {/* #reference-targets */}

Las propiedades que hacen referencia a una escena, un dibujable, un efecto, una transformación o un pincel existentes muestran un selector de destino. Haz clic en el campo de destino y elige en la lista un objeto compatible, o vuelve a hacer clic en el campo para cerrar la lista sin hacer cambios. Las referencias de escena muestran todas las escenas del proyecto, incluida la que estás editando; una escena que se muestra a sí misma dibuja [una copia de sí misma](../reference/library/references/scene-reference-video.md#referenced-scene-referencedscene). Las referencias de objetos muestran los destinos compatibles dentro de la escena actual, y los destinos que provocarían una referencia circular se excluyen automáticamente.

El campo muestra el nombre del destino referenciado. Para borrarlo, abre el menú de tres puntos y elige **Quitar referencia**. Al seleccionar un destino, se enlaza con el objeto existente en lugar de copiarlo.

## Unidades de las propiedades y campos de tiempo {/* #property-units-and-time-fields */}

Cuando una propiedad define una unidad, su etiqueta muestra **(%)** para porcentajes, **(°)** para grados o **(×)** para proporciones. Estas unidades también aparecen en los editores de puertos de nodos (por ejemplo, la escala 2D usa porcentajes, mientras que la escala 3D usa proporciones).

Las propiedades de tiempo siguen mostrando y aceptando cadenas de tiempo con formato, como `00:00:01.500`. Aunque preview.9 almacena internamente el tiempo de los medios como números enteros de flicks, no necesitas introducir flicks en estos campos.

## Editar el tiempo de un elemento {/* #editing-element-time */}

Arrastra un elemento o sus bordes en la línea de tiempo para cambiar su hora de inicio y su duración.

Mientras arrastras, los elementos se ajustan automáticamente a los bordes de otros elementos, al cabezal de reproducción, a los marcadores, al inicio y al final de la escena y a las líneas de la cuadrícula de BPM cuando no hay cerca otro destino de ajuste más próximo. Activa o desactiva el ajuste con el botón **Ajuste** situado sobre los encabezados de capa o con **Ajuste** en el menú contextual del área vacía de la línea de tiempo. Mantén pulsado `Alt` mientras arrastras para desactivar temporalmente el ajuste; mantener pulsado `Alt` mientras arrastras el cuerpo de un elemento también lo duplica. Consulta [Colocar, mover y cambiar el tamaño](../reference/tool-tabs/timeline.md#placing-moving-and-resizing).

<video controls muted playsInline title="" src="_images/5.edit-element/move-element.mp4" />

## Dividir elementos {/* #splitting-elements */}

Para dividir un elemento, haz clic con el botón derecho sobre él en la línea de tiempo y selecciona Dividir en el menú contextual, o pulsa `Ctrl + K` (`Cmd + K` en macOS) para dividir el elemento seleccionado en el fotograma actual.

![Resultado de dividir un elemento](_images/5.edit-element/split-element.webp)

Para dividir automáticamente un elemento de audio en los intervalos de silencio, haz clic con el botón derecho sobre él y selecciona **Dividir automáticamente por silencio…**. Consulta [Dividir automáticamente por silencio](../reference/tool-tabs/silence-split.md).

## Renombrar elementos {/* #renaming-elements */}

Puedes cambiar el nombre y el color de un elemento desde su menú contextual.

Para renombrar un elemento rápidamente, pulsa `F2` (`Enter` en macOS) o haz doble clic en su cuerpo. Ten en cuenta que, al hacer doble clic en una transición o en un límite compartido entre elementos adyacentes, se realiza en su lugar una [operación de transición](../reference/tool-tabs/transition.md).

## Volver a vincular medios faltantes {/* #relinking-missing-media */}

Si se ha movido un archivo de origen o no se encuentra, haz clic en **Abrir herramienta de reparación** en la notificación de medios faltantes. La pestaña [Volver a vincular medios faltantes](../reference/tool-tabs/missing-media.md) te permite elegir archivos de reemplazo, revisar las coincidencias sugeridas para otros archivos faltantes y aplicar las correcciones.

## Recuperar elementos dañados {/* #recovering-damaged-elements */}

Si los datos de un elemento están dañados o requieren una extensión que falta, las partes ilegibles aparecen como elementos u objetos marcadores de posición. Cuando Beutl puede conservar con seguridad los datos no reconocidos, el elemento sigue siendo editable y mantiene esos datos al guardar, incluidas las propiedades comunes admitidas en los marcadores de posición.

Si al guardar se corriera el riesgo de perder datos cargados, Beutl protege el archivo original haciendo que el elemento sea de solo lectura, y solo permite quitar o reemplazar el contenido ilegible. Restaura la extensión que falta o el archivo dañado y vuelve a abrir el proyecto, o repara el contenido afectado; el resto de la escena sigue siendo editable.

## Código fuente {/* #source */}

- [`SceneRecovery.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/SceneRecovery.cs)
- [`ReferencePropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/PropertyEditors/ViewModels/ReferencePropertyEditorViewModel.cs)
- [`ReferencePropertyEditor.axaml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/PropertyEditors/Views/ReferencePropertyEditor.axaml)
- [`PropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel.cs)
- [`MediaTimeEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Controls/PropertyEditors/MediaTimeEditor.cs)
- [`TimelineTabExtension.Commands.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/TimelineTab/TimelineTabExtension.Commands.cs)
- [`SceneRecovery.ElementRestore.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/SceneRecovery.ElementRestore.cs)
- [`Element.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/Element.cs)
- [`MediaTimeJsonConverter.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Core/JsonConverters/MediaTimeJsonConverter.cs)
- [`SnapHelper.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/Helpers/SnapHelper.cs) (destinos de ajuste)
