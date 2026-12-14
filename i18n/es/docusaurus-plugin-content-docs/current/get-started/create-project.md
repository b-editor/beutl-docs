---
title: Crear un proyecto
description: Cómo crear y gestionar proyectos en Beutl
sidebar_position: 2
---

Para crear un proyecto, selecciona **Archivo > Crear nuevo > Proyecto…** en la barra de menús, o haz clic en **Crear nuevo proyecto** en la pantalla de inicio.

![Menú: crear nuevo proyecto](_images/2.create-project/menu.png)

![Pantalla de inicio: crear nuevo proyecto](_images/2.create-project/start.png)

El cuadro de diálogo **Crear nuevo proyecto** muestra las [plantillas](#templates) a la izquierda y, a la derecha, el nombre, la ubicación, el formato y el [diseño de acoplamiento](#dock-layouts) del proyecto.

![Nombre y ubicación del proyecto](_images/2.create-project/name-location.png)

1. Selecciona una plantilla para rellenar de antemano el tamaño, la velocidad de fotogramas, la frecuencia de muestreo y los canales de audio.
2. Escribe un **Nombre** y una **Ubicación** para el proyecto. La línea de vista previa que aparece debajo muestra la ruta de la carpeta que se creará.
3. Ajusta el **Tamaño**, la **Velocidad de fotogramas**, la **Frecuencia de muestreo** o los **Canales de audio** según sea necesario. Usa el botón situado junto a los campos de tamaño para intercambiar el ancho y el alto.
4. Elige un **Diseño de acoplamiento**.
5. Haz clic en **[Crear nuevo]** para crear el proyecto.

![Opciones de configuración](_images/2.create-project/options.png)

Esta configuración se aplica a la escena inicial del proyecto. Cada escena mantiene su propia velocidad de fotogramas, frecuencia de muestreo y canales de audio, que puedes cambiar más adelante en la [Configuración de la escena](../reference/tool-tabs/scene-settings.md). La frecuencia de muestreo controla tanto el audio de la vista previa como el valor predeterminado de las exportaciones nuevas. Para la velocidad de fotogramas, puedes elegir un ajuste preestablecido o introducir un número entero positivo o una fracción (como `30000/1001`).

Los **Canales de audio** definen la disposición de altavoces de la escena: **Mono**, **Estéreo**, **Envolvente 5.1** o **Envolvente 7.1**. Consulta [Audio multicanal](./multichannel-audio.md).

Si Git está instalado, marca **Registrar el historial con Git** en la parte inferior del cuadro de diálogo para inicializar el control de versiones al crear el proyecto. Consulta [Control de versiones](../reference/tool-tabs/version-control.md).

## Plantillas {/* #templates */}

**Integradas** muestra las plantillas que se incluyen con Beutl. Todas las plantillas integradas usan por defecto 44100 Hz y **Estéreo**.

| Plantilla | Tamaño | Velocidad de fotogramas |
|----------|------|------------|
| Horizontal Full HD | 1920 × 1080 | 30 |
| Vídeo corto vertical | 1080 × 1920 | 30 |
| Cuadrado | 1080 × 1080 | 30 |
| 4K UHD | 3840 × 2160 | 30 |
| Partidas a 60 fps | 1920 × 1080 | 60 |
| Cine 21:9 | 2560 × 1080 | 24 |

De forma predeterminada, el cuadro de diálogo selecciona la última plantilla que usaste (o **Horizontal Full HD** la primera vez). Usa el cuadro **Buscar** para filtrar las plantillas que contengan todas las palabras clave escritas; la coincidencia no distingue entre mayúsculas y minúsculas, ni entre variantes de ancho completo y medio ancho, ni entre hiragana y katakana.

**Mis plantillas** muestra tus plantillas personalizadas. Para guardar un proyecto como plantilla, ábrelo y selecciona **Archivo > Guardar como plantilla**. Beutl guarda un paquete `.beutl` con el nombre del proyecto en el directorio `project-templates` dentro de la carpeta de inicio de Beutl (`~/.beutl` de forma predeterminada). Al crear un proyecto a partir de una plantilla personalizada, se duplica ese proyecto con el nombre nuevo, por lo que su tamaño, su velocidad de fotogramas, su frecuencia de muestreo y sus canales de audio se muestran como de solo lectura.

Haz clic en el botón **⋯** de cualquier plantilla personalizada para renombrarla, mostrarla en tu administrador de archivos o eliminarla. Al eliminar una plantilla, desaparece de la lista de inmediato, y puedes restaurarla con **Deshacer** hasta que cierres el cuadro de diálogo o renombres o elimines otra plantilla (en ese momento el archivo se elimina de forma permanente).

## Diseños de acoplamiento {/* #dock-layouts */}

El **Diseño de acoplamiento** determina cómo se organizan las pestañas del editor cuando se abre el proyecto nuevo:

- **Horizontal** y **Vertical**: diseños estándar, con la [lista de proyectos](#project-list) cerrada. Hasta que elijas uno explícitamente, Beutl selecciona **Vertical** si la altura supera al ancho y **Horizontal** en caso contrario.
- **Agente**: coloca la pestaña Agente a la izquierda, apila la vista previa sobre la línea de tiempo y abre la lista de proyectos junto al editor.
- **Diseños guardados**: los diseños personalizados guardados en la pestaña [Diseño de acoplamiento](../reference/tool-tabs/dock-layout.md) aparecen con los nombres con que los guardaste. Un diseño guardado en preview.18 o posterior también abre o cierra la lista de proyectos tal como estaba cuando lo guardaste.
- **Plantilla**: aparece y se selecciona automáticamente cuando la plantilla elegida incluye su propio diseño guardado. La lista de proyectos queda como la usaste por última vez.

## La pantalla de inicio y los proyectos recientes {/* #the-start-screen-and-recent-projects */}

La pantalla de inicio ofrece **Crear nuevo proyecto**, **Abrir proyecto**, **Clonar repositorio** y **Tutoriales**. Junto a ellos, **Proyectos** muestra tus proyectos recientes (los más recientes primero) en una cuadrícula de miniaturas o en una lista. Cambia entre las vistas con **Vista de cuadrícula** y **Vista de lista**; Beutl recuerda tu preferencia.

- Haz clic una vez en un proyecto (o pulsa `Enter` con un proyecto seleccionado) para abrirlo. Al hacer clic con el botón derecho se abre el menú contextual sin abrir el proyecto.
- Las miniaturas capturan el fotograma que se mostraba cuando el proyecto se cerró por última vez (o el punto medio de los elementos de la escena si no aparecía nada en el cabezal de reproducción). Los proyectos que aún no se han cerrado desde esta actualización muestran un marcador de posición. Las miniaturas se almacenan en la carpeta `.beutl/thumbnails` del proyecto.
- Mientras tienes la sesión iniciada en Beutl, la lista también muestra tus repositorios de Beutl. Los proyectos vinculados a un remoto Git de Beutl se etiquetan como **Copia local**. Los repositorios que todavía no están en tu computadora aparecen después de los proyectos locales, etiquetados como **Nube** con la hora de su última actualización y la miniatura enviada más recientemente (o un icono de nube si no existe ninguna). Al hacer clic en una entrada **Nube**, se abre el cuadro de diálogo **Clonar repositorio** con ese repositorio preseleccionado (consulta [Clonar un repositorio](../reference/tool-tabs/version-control.md#cloning-a-repository)).

Para abrir otros tipos de archivo, selecciona **Archivo > Abrir > Archivo…**. Para agregar una escena a un proyecto abierto, selecciona **Archivo > Crear nuevo > Escena…** o **Escena > Crear escena…** e indica su tamaño, su velocidad de fotogramas, su frecuencia de muestreo y sus canales de audio.

Al hacer clic con el botón derecho en un proyecto se ofrecen **Abrir**, **Renombrar…**, **Abrir en Finder** (**Abrir en el Explorador de archivos** en Windows, **Abrir en el gestor de archivos** en Linux), **Quitar** y **Eliminar del disco…**.

- **Renombrar…**: renombra el proyecto. Consulta [Renombrar proyectos y escenas](#renaming).
- **Quitar**: quita el proyecto de la lista de recientes y conserva sus archivos en el disco. Si el proyecto está cargado en ese momento, Beutl guarda sus cambios y lo cierra primero.
- **Eliminar del disco…**: elimina el proyecto de forma permanente. El cuadro de diálogo de confirmación indica si Beutl eliminará toda la carpeta del proyecto o solo el archivo de proyecto (cuando está almacenado en un directorio compartido). Si el proyecto está cargado, al confirmar se cierra y se descartan los cambios sin guardar.
- **Eliminar repositorio remoto…** (en los repositorios **Nube** y en los proyectos **Copia local**): elimina el repositorio de Beutl después de que confirmes su nombre. Cualquier copia local permanece intacta en tu computadora.

En los repositorios **Nube**, el menú contextual solo contiene **Clonar…** y **Eliminar repositorio remoto…**.

## Renombrar proyectos y escenas {/* #renaming */}

Para renombrar el proyecto abierto, elige **Archivo > Cambiar nombre del proyecto…**, o haz clic con el botón derecho en el nombre del proyecto en la barra de título y elige **Renombrar…**. **Renombrar…** en el menú contextual de la pantalla de inicio y de la [lista de proyectos](#project-list) renombra cualquier proyecto de la lista que esté en tu computadora; los repositorios **Nube** no se pueden renombrar ahí.

El cuadro de diálogo muestra la ruta que tendrá el proyecto. Cuando el proyecto está en una carpeta propia con el mismo nombre, como `MyProject/MyProject.bep`, la carpeta y el archivo de proyecto se renombran juntos; de lo contrario, solo se renombra el archivo de proyecto. Los archivos que están a su lado, como el [archivo de paletas](./project-structure.md#palettes-file), la miniatura de la pantalla de inicio y el estado de la vista, se mueven con él, y las listas de recientes lo siguen. Un proyecto cargado se guarda, se cierra, se renombra y se vuelve a abrir. No se permite renombrar mientras una exportación, un guardado o una operación de control de versiones usan los archivos del proyecto.

Para renombrar una escena, elige **Escena > Cambiar nombre de la escena…**, o haz clic en el nombre de la escena en la barra de título y pulsa el botón **Renombrar** que hay junto a la escena. Del mismo modo, una escena que está en una carpeta propia se renombra junto con su carpeta y, en caso contrario, solo se renombra su archivo de escena. El archivo de proyecto se actualiza para apuntar a la escena renombrada.

## Cambiar entre proyectos {/* #project-list */}

Abrir o crear otro proyecto no cierra el actual. Permanece cargado en segundo plano, con sus pestañas, sus ediciones sin guardar y su historial de deshacer conservados. Un turno que se esté ejecutando en la pestaña Agente también continúa mientras su proyecto está en segundo plano. Se detiene cuando cierras ese proyecto, lo abres en otra ventana o lo renombras, y el hilo anota el motivo.

La barra lateral **Proyectos** replica la lista de proyectos de la pantalla de inicio. Muéstrala u ocúltala con el botón **Expandir la lista de proyectos** / **Contraer la lista de proyectos** de la barra de título y haz clic en cualquier proyecto para cambiar a él (los proyectos sin cargar aparecen atenuados). La barra lateral no aparece junto a la pantalla de inicio y, en ventanas de menos de 1024 píxeles de ancho, permanece oculta hasta que se abre como superposición desde la barra de título.

Arrastra el borde derecho de la barra lateral para cambiar su tamaño entre 180 y 512 píxeles. Junto al editor, se detiene donde el editor quedaría con menos de 768 píxeles de ancho. Si arrastras el borde por debajo de 90 píxeles, la barra lateral se cierra, y el botón de la barra de título la vuelve a abrir con su ancho anterior. El ancho se aplica a todos los proyectos y no se sincroniza entre computadoras. Un [diseño de acoplamiento](../reference/tool-tabs/dock-layout.md) también puede abrir o cerrar la barra lateral.

Al hacer clic con el botón derecho en un proyecto de la barra lateral se ofrecen **Abrir**, **Cerrar proyecto**, **Renombrar…**, **Abrir en Finder** (**Abrir en el Explorador de archivos** en Windows, **Abrir en el gestor de archivos** en Linux), **Copiar ruta**, **Quitar de la lista**, **Eliminar del disco…** y (para los repositorios de Beutl) **Eliminar repositorio remoto…**. **Cerrar proyecto** descarga el proyecto de la memoria y lo mantiene en la lista. Cuando **Descargar proyectos inactivos** está activado en la [configuración del editor](../settings/editor.md), Beutl también guarda y descarga automáticamente los proyectos en segundo plano tras un período de inactividad.

## Trabajar con varias ventanas {/* #windows */}

Una sola instancia de Beutl puede tener varias ventanas, cada una con su propio proyecto, una junto a otra.

- **Nueva ventana**: **Archivo > Nueva ventana** (también en la paleta de comandos) abre una ventana con la pantalla de inicio junto a la actual. No tiene una tecla predeterminada; asígnale una en el mapa de teclas.
- **Abrir en una ventana nueva**: haz clic con el botón derecho en un proyecto de la barra lateral y elige **Abrir en una ventana nueva**. Un proyecto que otra ventana ya muestra trae esa ventana al frente. Un proyecto de esta ventana se guarda y se cierra aquí primero, y después se abre en una ventana nueva a su lado. La entrada se oculta para un repositorio que aún no está clonado, y la pantalla de inicio no tiene barra lateral.
- **Volver a iniciar Beutl**: al iniciar Beutl mientras ya está en ejecución, se abre una ventana en la instancia de Beutl en ejecución en lugar de un segundo proceso, y un archivo `.bep` que se pase al iniciar se abre en una ventana. Esto se cumple para el mismo usuario, la misma carpeta de inicio de Beutl y la misma carpeta de instalación; una compilación de desarrollo u otro `BEUTL_HOME` sigue siendo un proceso propio. En macOS, abrir la aplicación de nuevo activa la que está en ejecución, pero iniciar el ejecutable directamente desde una terminal se salta esto e inicia un proceso aparte.
- **Cerrar ventana**: **Archivo > Cerrar ventana** cierra la ventana en la que se usa, y al cerrar la última ventana se sale de Beutl, también en macOS. Usa `Alt + F4` en Windows y Linux y no tiene tecla predeterminada en macOS. **Salir** cierra todas las ventanas y mantiene `Cmd + Q` en macOS. Antes de preview.19, `Alt + F4` pertenecía a **Salir** en Windows y Linux; se conserva la tecla que tú mismo hayas asignado a **Salir**. Cuando hay exportaciones en curso y se cierra una de varias ventanas, la pregunta dice **¿Detener la exportación y cerrar la ventana?** con **Detener y cerrar**.
- **Escenas en su propia ventana**: **Escena > Abrir en su propia ventana**, o el botón de una fila de la lista de escenas de la barra de título, muestra otra escena del mismo proyecto en una ventana propia junto a la ventana principal, de modo que puedes editar ambas a la vez. La ventana principal vuelve a la escena que mostraba antes, y el comando no está disponible para la última escena que tiene la ventana principal. Al elegir la escena en la lista de escenas, con `Ctrl + Tab` o con un enlace a la escena, su ventana pasa al frente. Al cerrar esa ventana, la escena vuelve a mostrarse en la ventana principal con el mismo editor y el mismo historial de deshacer. Al cambiar la ventana principal a otro proyecto se ocultan las ventanas de escena, y al volver se muestran de nuevo; al quitar la escena o cerrar el proyecto se cierra la ventana. Este comando tampoco tiene una tecla predeterminada.
- **Las ventanas regresan**: Beutl recuerda qué escenas tenían ventanas, y dónde, en el estado de la vista del proyecto (la carpeta `.beutl`), y las vuelve a abrir cuando abres el proyecto. Después de un cierre inesperado, el aviso de recuperación ofrece una casilla para el proyecto de cada ventana, y cada uno regresa en su propia ventana; las ventanas de escena vuelven tal como el proyecto las tenía al cerrarse por última vez, porque un cierre inesperado no las guarda.

## Código fuente {/* #source */}

- [`EditorHostFallback.axaml`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Views/EditorHostFallback.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Views/EditorHostFallback.axaml.cs)
- [`ProjectThumbnailService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/ProjectThumbnailService.cs)
- [`MainViewExtension.cs`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl/Services/PrimitiveImpls/MainViewExtension.cs) / [`WindowCommands.Menu.cs`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl/ViewModels/WindowCommands.Menu.cs) / [`Strings.resx`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl.Language/Strings.resx) (ventanas)
- [`ProjectDiskDeletion.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl/Services/ProjectDiskDeletion.cs) / [`ProjectListViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/ProjectListViewModel.cs) (quitar y eliminar un proyecto cargado)
- [`ProjectListView.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Views/ProjectListView.axaml) (la lista de **Proyectos** de la barra lateral)
- [`MainViewModel.Menu.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/MainViewModel.Menu.cs) (el menú **Archivo**)
- [`CreateNewProject.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Views/Dialogs/CreateNewProject.axaml) / [`CreateNewProjectViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/CreateNewProjectViewModel.cs)
- [`ProjectTemplateItem.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/ProjectTemplateItem.cs) / [`ProjectTemplateLibrary.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Services/ProjectTemplateLibrary.cs) (plantillas)
- [`BuiltInDockLayout.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/DockLayoutTab/BuiltInDockLayout.cs) (diseños de acoplamiento)
- [`EditViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/EditViewModel.cs)
- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`ProjectDiskRename.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/ProjectDiskRename.cs) / [`SceneDiskRename.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/SceneDiskRename.cs) / [`WindowCommands.Menu.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/WindowCommands.Menu.cs) (renombrar)
- [`ProjectListViewModel.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/ProjectListViewModel.cs) (el ancho de la barra lateral) / [`BuiltInDockLayout.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/DockLayoutTab/BuiltInDockLayout.cs) (diseños y la lista de proyectos)
- [`EditorHostFallback.Repositories.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl/Views/EditorHostFallback.Repositories.cs) / [`RecentProjectItem.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/RecentProjectItem.cs) (repositorios de Beutl en la pantalla de inicio)
