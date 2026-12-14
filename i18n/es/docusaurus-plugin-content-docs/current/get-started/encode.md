---
title: Exportar un video
description: Cómo exportar un proyecto de Beutl a un archivo de video
sidebar_position: 7
---

:::note
Trabajo en curso
:::

Esta página explica cómo exportar a un archivo de video un proyecto creado en Beutl.

1. Selecciona **Ver > Herramientas > Exportación** para abrir la pestaña Exportación.
2. Elige la ruta del archivo de destino.
3. Selecciona un codificador y ajusta la configuración detallada si es necesario.
4. Haz clic en el botón **Exportar** para iniciar la exportación.

Mientras se exporta, puedes seguir editando. La pestaña Exportación muestra el progreso, el tiempo transcurrido y restante, el número de fotogramas y el tamaño de la salida, y el botón **Exportar** cambia a **Cancelar** hasta que termina la exportación. Consulta [Exportación](../reference/tool-tabs/output.md#progress).

Una exportación en curso también aparece en el **Estado** de la barra de título, donde puedes detenerla, y continúa aunque cierres su pestaña o su escena. Beutl pregunta antes de salir mientras hay una exportación en curso. Consulta [Seguimiento de las exportaciones en la barra de título](../reference/tool-tabs/output.md#title-bar).

Si una escena contiene contenido 3D que no se puede renderizar (por ejemplo, porque Vulkan no está disponible o porque una escena 3D necesita un búfer mayor del que admite la GPU), la exportación se detiene con un error que explica la causa, en lugar de escribir fotogramas sin el contenido 3D.

La configuración de los codificadores nuevos hereda la velocidad de fotogramas, la frecuencia de muestreo de audio y los canales de audio de la escena, de modo que las escenas 5.1 y 7.1 [exportan sus canales envolventes](./multichannel-audio.md#export-it) de forma predeterminada. FFmpeg ofrece un selector de códecs con búsqueda y editores de opciones específicos de cada códec, y Windows también admite la codificación con Media Foundation. Consulta [Exportación](../reference/tool-tabs/output.md) para ver todas las opciones y los ajustes preestablecidos.

## Código fuente {/* #source */}

- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`Scene3DRenderNode.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Graphics3D/Scene3DRenderNode.cs) (contenido 3D que no se puede renderizar)
- [`MFEncodingExtension.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.MediaFoundation/Encoding/MFEncodingExtension.cs)
- [`EncoderOptionsEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.FFmpeg/PropertyEditors/EncoderOptionsEditor.cs)
- [`CodecPickerViewModel.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.FFmpeg/PropertyEditors/CodecPickerViewModel.cs)
- [`AudioEncoderSettings.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Media/Encoding/AudioEncoderSettings.cs)
