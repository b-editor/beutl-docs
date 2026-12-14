---
title: Estructura del proyecto
description: Explicación de los archivos que se generan en un proyecto de Beutl
sidebar_position: 3
---

Cuando creas un proyecto llamado `MyProject`, Beutl crea esta estructura de directorios:

```text
MyProject/
├── MyProject.bep
└── MyProject/
    └── MyProject.scene
```

Los datos del proyecto, de las escenas y de los elementos son JSON. Los medios y los metadatos de Git tienen sus propios formatos.

## `MyProject.bep` {/* #myprojectbep */}

El archivo de proyecto registra las escenas del proyecto.

## `MyProject.palettes.json` {/* #palettes-file */}

Las [paletas de colores](../reference/tool-tabs/element-property.md#picking-colors-and-palettes) del proyecto, las que se guardan con **Guardar en este proyecto**, se conservan en este archivo, junto al archivo de proyecto y no dentro de él, ya que el archivo de proyecto solo contiene lo que el proyecto renderiza. Beutl crea el archivo cuando se guarda la primera de estas paletas y lo elimina con la última.

## `MyProject.scene` {/* #myprojectscene */}

El archivo de escena almacena el tamaño de la escena, la velocidad de fotogramas, la frecuencia de muestreo, la [disposición de altavoces](./multichannel-audio.md), los tiempos, el volumen maestro y los elementos de su línea de tiempo. Cada escena de un proyecto tiene su propia velocidad de fotogramas, frecuencia de muestreo y disposición de altavoces.

## `*.belm` {/* #belm */}

Cada archivo de elemento almacena su posición en la línea de tiempo, su duración, su capa, su nombre y su configuración de dibujo, sonido y efectos.

## `.beutl` {/* #beutl */}

Beutl guarda aquí el estado local de la interfaz, incluida la disposición de los paneles acoplables y el estado de la vista del editor, y la miniatura que la pantalla de inicio muestra para el proyecto, en `.beutl/thumbnails`.

Cuando se cierra un proyecto, Beutl registra la escena que estaba seleccionada en `.beutl/view-state/<nombre del archivo de proyecto>.config`, y la próxima vez el proyecto se abre en esa escena. Sin ese registro, o cuando el proyecto ya no contiene esa escena, el proyecto se abre en su última escena. El registro solo se escribe cuando se cierra el proyecto, así que, después de un cierre inesperado, el proyecto se abre en la escena de su último cierre correcto.

## Archivos de Git {/* #git-files */}

Cuando el [control de versiones](../reference/tool-tabs/version-control.md) está activado, el proyecto usa un repositorio Git estándar. Un repositorio creado para el proyecto tiene un directorio `.git`; un proyecto que está dentro de un repositorio existente puede usar ese repositorio que lo contiene.

El estado local de la interfaz de `.beutl` se excluye del historial del proyecto. Consulta [Control de versiones](../reference/tool-tabs/version-control.md) para registrar y restaurar versiones.

## Archivos modificados fuera de Beutl {/* #changed-on-disk */}

Otro programa, como Git, una herramienta de sincronización o las propias herramientas de un agente de IA, puede reescribir un archivo de escena o de elemento mientras el proyecto está abierto. Beutl lo comprueba cuando el proyecto vuelve a mostrarse y antes de cada guardado, incluido el guardado automático.

- Cuando el proyecto vuelve a mostrarse y la escena no tiene ediciones sin guardar, Beutl vuelve a leer los archivos y lo indica. Puedes deshacerlo como un solo paso.
- Cuando la escena tiene ediciones sin guardar, no se pueden leer los archivos o el cambio afecta a un elemento bloqueado, la advertencia **Cambiado en el disco** ofrece **Volver a leer** y **Sobrescribir**. La misma advertencia aparece en lugar de un guardado que sobrescribiría el otro cambio.

El archivo de proyecto (`.bep`), incluida su lista de escenas, no se vuelve a leer.

## Compatibilidad de versiones {/* #version-compatibility */}

**Los proyectos guardados en 2.0.0-preview.17 o posterior requieren 2.0.0-preview.17 o posterior.** Si necesitas abrir un proyecto en preview.16 o anterior, haz una copia de seguridad de toda la carpeta del proyecto antes de actualizar.

- **preview.20 (mínimo: 2.0.0-preview.17)**: La versión mínima no cambió, así que los proyectos guardados en preview.20 se siguen abriendo en preview.17. Las versiones anteriores a preview.20 ignoran el **Origen del contorno** de [Extrusión](../reference/library/3d-objects/extrusion.md) y extruyen solo formas y texto.
- **preview.18 (mínimo: 2.0.0-preview.17)**: La versión mínima no cambió, así que preview.17 abre los proyectos guardados en preview.18. Ignora la nueva configuración de bisel y de dibujo 2D de una [Extrusión](../reference/library/3d-objects/extrusion.md) y no puede dibujar una escena que [se muestra a sí misma](../reference/library/references/scene-reference-video.md#referenced-scene-referencedscene).
- **preview.17 (mínimo: 2.0.0-preview.17)**: La velocidad de fotogramas, la frecuencia de muestreo y la disposición de altavoces pasaron del nivel del proyecto a cada escena. Se subió la versión mínima porque preview.16 y las anteriores leían estos valores del archivo de proyecto y, de lo contrario, reproducirían todas las escenas a 30 fps, 44,1 kHz y estéreo. Cuando preview.17 abre un proyecto anterior, las escenas que no tienen configuración propia heredan los valores del proyecto, y el primer guardado actualiza los campos de versión del archivo de proyecto.
- **preview.16 (mínimo: 2.0.0-preview.15)**: Las expresiones de los componentes separados ahora pueden hacer referencia a `Value` y `ValueAtTime`, que preview.14 y las anteriores descartarían al guardar. Consulta [Separar componentes](./keyframe.md#separate-components).
- **preview.11 – preview.15 (mínimo: 2.0.0-preview.11)**: Las filas de propiedades unidas (como Traslación X e Y) guardan su expresión en un formato nuevo que las versiones anteriores perderían al guardar. Los archivos de proyecto, de escena y de elemento registran la versión mínima requerida para que las compilaciones anteriores se nieguen a abrirlos, aunque no se use ninguna expresión unida. Consulta [Valores mostrados en una sola fila](./keyframe.md#joined-rows).
- **preview.10**: El orden de dibujo del efecto [Contorno](../reference/library/filter-effects/stroke.md) pasó de `Style` al **Orden del trazo** del lápiz. Los valores `Style` guardados se convierten al cargar, pero las versiones anteriores ignoran la nueva configuración y dibujan los trazos sobre el contenido. Como el **Orden del trazo** no se puede animar, las propiedades `Style` animadas se cargan con su valor base.
- **preview.9**: Los tiempos de la línea de tiempo y de los medios se almacenan internamente como números enteros de flicks (las cadenas de tiempo heredadas se convierten al cargar, mientras que el editor sigue mostrando tiempos legibles). Desde preview.9 hasta preview.16, la velocidad de fotogramas y la frecuencia de muestreo se almacenaban como configuración del proyecto, conservando como números racionales las velocidades de fotogramas fraccionarias.

## Documentos relacionados {/* #related-documents */}

- [Crear un proyecto](./create-project.md)
- [Control de versiones](../reference/tool-tabs/version-control.md)
- [Recuperar elementos dañados](./edit-element.md#recovering-damaged-elements)

## Código fuente {/* #source */}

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
