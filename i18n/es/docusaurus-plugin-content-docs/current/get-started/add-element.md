---
title: Agregar elementos
description: >-
  Cómo agregar videos, imágenes, texto y otros elementos a una escena en Beutl
sidebar_position: 4
---

Hay tres formas de agregar elementos a un proyecto o a una escena en Beutl.

![Categorías de la biblioteca para agregar objetos](../reference/tool-tabs/_images/library.png)

## Método 1 {/* #method-1 */}

- Arrastra y suelta el tipo de objeto que quieras desde la Biblioteca hasta la posición deseada en la línea de tiempo.

<video controls muted playsInline title="" src="_images/4.add-element/timeline-drag-and-drop.mp4" />

## Método 2 {/* #method-2 */}

- Haz clic con el botón derecho en la posición deseada de la línea de tiempo.
- Selecciona **Agregar elemento**.

<video controls muted playsInline title="" src="_images/4.add-element/timeline-right-click.mp4" />

Esto crea un elemento vacío, por lo que después tendrás que arrastrar y soltar en él un objeto de dibujo (como un video, una imagen o un texto) desde la Biblioteca.

## Método 3 {/* #method-3 */}

- Arrastra y suelta un archivo de video, audio o imagen directamente en la posición deseada de la línea de tiempo.
- Los archivos SVG se agregan como imágenes vectoriales que se mantienen nítidas a cualquier escala.
- Si sueltas varios archivos a la vez, se colocan de forma consecutiva a partir del punto donde los sueltas, y los archivos que solo tienen audio van en su propia capa.
- Los archivos de subtítulos (SRT, WebVTT o ASS/SSA) se importan como un elemento de texto por cada subtítulo. Consulta [Archivos de subtítulos](../reference/tool-tabs/timeline.md#subtitle-files).
- Para seleccionar los archivos mediante un cuadro de diálogo, elige **Archivo → Importar medios…** con una escena abierta. Los archivos importados se colocan en el cabezal de reproducción, igual que al arrastrar y soltar.

<video controls muted playsInline title="" src="_images/4.add-element/file-drag-and-drop.mp4" />
