---
title: Audio multicanal
description: Mezcla en mono, estéreo, 5.1 o 7.1, coloca los sonidos con el panoramizador, asigna canales de origen y exporta audio envolvente.
sidebar_position: 11
---

Cada escena se mezcla con una única disposición de altavoces, y distintas escenas de un mismo proyecto pueden usar disposiciones diferentes. Estéreo es la opción predeterminada; una escena estéreo con la configuración predeterminada del panoramizador suena igual que antes de que se añadiera la compatibilidad con audio multicanal.

## Elegir la disposición de altavoces {/* #choose-the-speaker-layout */}

| Disposición | Canales | Orden de los canales |
|--------|----------|---------------|
| Mono | 1 | C |
| Estéreo | 2 | L, R |
| Envolvente 5.1 | 6 | L, R, C, LFE, Ls, Rs |
| Envolvente 7.1 | 8 | L, R, C, LFE, Lrs, Rrs, Ls, Rs |

Selecciona la disposición en **Canales de audio** al [crear un proyecto](./create-project.md) (para la escena inicial) o al crear una escena nueva. Para cambiarla más adelante, abre la [Configuración de la escena](../reference/tool-tabs/scene-settings.md), elige una nueva opción de **Canales de audio** y haz clic en **Aplicar**. El cambio se aplica solo a esa escena, pausa la reproducción y se registra como un único paso de deshacer junto con cualquier otro cambio de la configuración de la escena.

## Colocar un sonido con el panoramizador {/* #place-a-sound-with-the-panner */}

Cada sonido tiene una sección **Panoramizador** debajo de sus efectos de audio en la pestaña [Propiedad del elemento](../reference/tool-tabs/element-property.md). Despliégala para ver un diagrama de altavoces de la disposición de la escena junto con un disco que se puede arrastrar.

- Arrastra el disco para ajustar **Panorama** y **Delante / detrás** a la vez en un único paso de deshacer. Haz doble clic en el diagrama para restablecer ambos a `0`.
- Usa los campos numéricos que hay debajo del diagrama para valores exactos, fotogramas clave y expresiones. Al establecer una expresión en **Panorama** o en **Delante / detrás**, se desactiva el arrastre del disco. Cuando hay fotogramas clave, al arrastrar se actualiza el fotograma clave en el instante actual o el posterior a él.

| Propiedad | Rango | Valor predeterminado | Qué hace |
|----------|-------|---------|--------------|
| **Panorama** | de `-100` a `100` | `0` | Controla el equilibrio izquierda/derecha. En `0`, ambos lados suenan a pleno nivel; en `100`, el lado izquierdo queda en silencio. |
| **Delante / detrás** | de `0` a `100` | `0` | Mueve el sonido de los altavoces frontales a los envolventes con la misma potencia. En 7.1, `50` apunta a los altavoces laterales y `100` a los traseros. |
| **Centro** | de `0` a `100` | `0` | Envía parte de la imagen frontal al altavoz central (se reduce a medida que **Panorama** se aleja del centro). |
| **LFE** | de `0` a `100` | `0` | Envía al canal LFE una señal de paso bajo de 120 Hz del sonido. |

Los controles del panoramizador disponibles dependen tanto de la disposición de la escena como del número de canales del sonido. Aunque varios sonidos pertenezcan al mismo elemento, cada sonido tiene su propio panoramizador:

| Escena | Sonido | Disponible |
|---------|------|-----------|
| Mono | Cualquiera | Ninguno (el panoramizador no tiene efecto, por lo que sus controles están desactivados). |
| Estéreo | Cualquiera | **Panorama** |
| 5.1 o 7.1 | 1 o 2 canales | Las cuatro propiedades |
| 5.1 o 7.1 | 3 o más canales, grupo de sonidos o referencia de escena | Solo **Panorama** (los canales existentes conservan sus posiciones originales de altavoz). |

Los [efectos de audio](../reference/library/audio-effects/index.md) se aplican después del panoramizador, por lo que en las escenas envolventes procesan todos los canales de la escena. La salida maestra limita las muestras a la escala completa, de modo que una ganancia alta o una realimentación del retardo del 100 % nunca superan los 0 dBFS.

## Asignar canales de origen {/* #assign-source-channels */}

Los decodificadores integrados leen todos los canales de un archivo de origen y los conservan hasta que el panoramizador los asigna a la disposición de la escena. Los objetos de [Sonido](../reference/library/sounds/sound.md) también incluyen una sección plegable de **Asignación de canales** que te permite enrutar canales de origen concretos; por ejemplo, extraer los canales 3 y 4 de una grabación de cámara de cuatro canales como estéreo.

1. Selecciona un **Formato**: **Automático** (predeterminado, conserva los canales del origen), **Mono**, **Estéreo**, **5.1ch** o **7.1ch**.
2. Beutl rellena una asignación predeterminada para ese formato (Mono usa el canal 1; Estéreo usa los canales 1 y 2, o el canal 1 en ambos lados para orígenes mono; 5.1 y 7.1 asignan cada altavoz a su canal correspondiente).
3. Cambia cualquier fila para seleccionar otro canal de origen o **Ninguno** para silencio. Los canales de origen se muestran con etiquetas de altavoz cuando están disponibles (como `3 (Ls)`) o, en caso contrario, como números simples. Cada cambio se registra como un paso de deshacer.

Los orígenes que faltan o que no se pueden leer ofrecen solo **Automático**. Como cada asignación almacena la disposición de canales del origen, al reemplazar el archivo por otro con una configuración de canales distinta se vuelve a **Automático** hasta que se reasigne, lo que evita que un «canal 3» guardado lea en silencio la pista equivocada.

## Reproducirlo {/* #play-it-back */}

Las escenas mono y estéreo siempre salen como estéreo. En Windows y Linux, se reproducen por los altavoces frontales izquierdo y derecho de una salida envolvente.

La reproducción de las escenas 5.1 y 7.1 depende del sistema operativo:

- **Windows** (XAudio2) y **Linux** (OpenAL Soft incluido): emite directamente cuando el dispositivo de audio admite todos los altavoces de la escena; si no, Beutl hace una mezcla descendente a la disposición del dispositivo. En dispositivos estéreo, la reproducción usa la misma mezcla descendente ITU-R BS.775 que las exportaciones estéreo (central y envolventes a 0,7071, LFE descartado).
- **macOS**: usa `AVSampleBufferAudioRenderer` para pasar a macOS la disposición envolvente completa, lo que habilita el audio espacial en los AirPods. Si el renderizador no logra iniciarse en dos segundos, la reproducción vuelve a OpenAL Soft.

En las escenas envolventes, la vista Medidor de la pestaña [Visualizador de audio](../reference/tool-tabs/audio-visualizer.md#meter) muestra una barra por canal junto con la sonoridad multicanal BS.1770. Las formas de onda de la línea de tiempo, los [dibujables de visualizador de audio](../reference/library/drawables/audio-visualizers/index.md) y la [vista previa móvil](../reference/tool-tabs/mobile-preview.md) usan una mezcla descendente estéreo.

## Exportarlo {/* #export-it */}

Usa **Canales** en la pestaña [Exportación](../reference/tool-tabs/output.md#audio-channels) para elegir la disposición exportada (mono, estéreo, envolvente 5.1 o envolvente 7.1). Las exportaciones nuevas usan por defecto la disposición de la escena; al seleccionar una disposición distinta se aplica la misma mezcla descendente que se usa en la reproducción (lo que permite, por ejemplo, exportar una escena 5.1 como estéreo).

Algunos codificadores y contenedores restringen los números de canales admitidos:

| Codificador | Límite |
|---------|-------|
| FFmpeg | El AAC 7.1 no se puede escribir en `.aac` (ADTS) ni en MPEG-TS. Usa MP4, MOV o MKV, o cambia a otro códec, como PCM. |
| AVFoundation | AAC admite 1, 2 o 6 canales. Apple Lossless no admite 4 ni 8 canales (7.1) por diferencias en el orden de los altavoces con Beutl. Usa PCM lineal o el codificador FFmpeg para los números de canales no admitidos. |
| Media Foundation | AAC admite 1, 2 o 6 canales (6 canales requieren Windows 10 o posterior). PCM y coma flotante admiten cualquier número de canales. |

Si una exportación supera estos límites, Beutl se detiene con un mensaje de error en lugar de generar un archivo con los canales desordenados.

## Documentos relacionados {/* #related-documents */}

- [Crear un proyecto](./create-project.md)
- [Configuración de la escena](../reference/tool-tabs/scene-settings.md)
- [Exportación](../reference/tool-tabs/output.md)
- [Visualizador de audio](../reference/tool-tabs/audio-visualizer.md)
- [Propiedades comunes](../reference/library/common-properties.md#sound)

## Código fuente {/* #source */}

- [`SpeakerLayout.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Core/SpeakerLayout.cs)
- [`AudioChannelLayout.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioChannelLayout.cs)
- [`AudioChannelMap.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioChannelMap.cs)
- [`PannerNode.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/Graph/Nodes/PannerNode.cs)
- [`AudioPlaybackOutput.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioPlaybackOutput.cs)
- [`SoundPannerViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/SoundPannerProperties/ViewModels/SoundPannerViewModel.cs)
- [`ChannelMapEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/ChannelMapProperties/ViewModels/ChannelMapEditorViewModel.cs)
- [`SceneSettingsService.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor/Services/SceneSettingsService.cs) / [`SceneRateExtensions.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.ProjectSystem/SceneRateExtensions.cs) / [`CreateNewSceneViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/CreateNewSceneViewModel.cs)
- [`AVFEncodingController.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Extensions.AVFoundation/Encoding/AVFEncodingController.cs)
- [`MFEncodingController.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.MediaFoundation/Encoding/MFEncodingController.cs)
- [`FFmpegEncodingController.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.FFmpegWorker/Encoding/FFmpegEncodingController.cs)
