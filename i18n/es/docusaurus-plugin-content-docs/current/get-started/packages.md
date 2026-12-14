---
title: Materiales y plantillas
description: Instala y gestiona materiales, plantillas de objetos y extensiones desde la tienda de paquetes.
sidebar_position: 10
---

La tienda de paquetes distribuye **Extensiones**, **Materiales** y **Plantillas**. Un mismo paquete puede incluir materiales y plantillas a la vez.

## Instalar un paquete {/* #install-a-package */}

1. Abre la ventana **Extensiones** desde **Ver → Extensiones** en la barra de menús (sustituye al menú **Herramientas**, que se ha eliminado).
2. En **Inicio**, selecciona la pestaña **Extensiones**, **Materiales** o **Plantillas** de la parte superior.
3. Haz clic en la tarjeta de un paquete para abrir su página de detalles.
4. Elige una publicación en el selector de versiones situado debajo de los botones del encabezado y haz clic en **Instalar**.

La página de detalles usa un diseño de una sola columna: un encabezado con los botones de instalar, actualizar y desinstalar y el selector de versiones, seguido de las capturas de pantalla (si las hay), la descripción, las notas de la versión seleccionada y una lista de **Información** que muestra el nombre, las versiones, el sitio web y las etiquetas. Los paquetes instalados también ofrecen botones de actualizar y desinstalar.

La vista **Biblioteca** organiza los elementos instalados en las pestañas **Paquetes** y **Paquetes locales**, con **Buscar actualizaciones** en la barra de pestañas.

Para buscar por nombre, usa el cuadro de búsqueda de la esquina superior derecha de la ventana. Al pulsar **`Ctrl + F`** (**`Cmd + F`** en macOS), el cuadro de búsqueda recibe el foco y se selecciona su texto, sin salir de la página actual hasta que envíes una búsqueda.

## Usar los archivos instalados {/* #use-the-installed-files */}

Abre la pestaña [Archivos](../reference/tool-tabs/file-browser.md) y selecciona la carpeta fijada **Materiales** o **Plantillas**. Los materiales y las plantillas de objetos instalados se agrupan por paquete: cada paquete tiene su propia carpeta, que la pestaña Archivos muestra con el nombre que la tienda da al paquete, en el idioma de la aplicación. En el disco, la carpeta conserva el ID del paquete, que la pestaña también muestra hasta que Beutl conoce el nombre del paquete a través de la tienda. Los menús de plantillas, como [Agregar desde plantilla](../reference/tool-tabs/timeline.md#saving-clips-as-a-template) de la línea de tiempo, también agrupan las plantillas según estas carpetas.

Arrastra cualquier archivo multimedia compatible o plantilla de objetos directamente a la línea de tiempo. Las plantillas de objetos pueden mostrar miniaturas de vista previa en el explorador de archivos.

## Cambios programados {/* #scheduled-changes */}

Algunas acciones de instalación, actualización o desinstalación no pueden terminar mientras Beutl está en ejecución y se ponen en cola para aplicarse al salir. Mientras hay cambios en cola, aparece **Reiniciar** en la fila del paquete en la **Biblioteca** y encima de **Cancelar** en su página de detalles.

- Al hacer clic en **Reiniciar**, se guarda tu trabajo y Beutl se cierra igual que con **Salir**. Después, las herramientas de paquetes aplican todos los cambios en cola y limpian automáticamente los paquetes innecesarios (con una pausa solo si un paquete requiere aceptar una licencia), y terminan con **Iniciar Beutl** junto a **Cerrar**.
- Si cierras Beutl con normalidad, se abren las herramientas de paquetes y esperan a que hagas clic en **Iniciar**.

Los cambios en cola se conservan entre sesiones. Para cancelar un cambio programado, selecciona **Cancelar** en el menú **…** de la fila o en la página de detalles del paquete.

## Actualizar extensiones {/* #updating-extensions */}

De forma predeterminada, las extensiones instaladas desde la tienda se actualizan automáticamente: Beutl descarga las actualizaciones en segundo plano y las aplica en el siguiente inicio, antes de abrir ningún proyecto. Para pasar a recibir solo notificaciones, o para actualizar las extensiones únicamente junto con las actualizaciones de Beutl, ajusta [Cuándo actualizar](../settings/extension.md#update-timing) en **Configuración → Extensiones**.

Las notificaciones de actualización apuntan a la última publicación compatible con tu versión de Beutl, y la página de detalles selecciona inicialmente esa publicación, mientras que el botón **Actualizar** de la página de detalles actualiza a la publicación compatible que selecciones. Los paquetes cuyas publicaciones más recientes solo apuntan a otras versiones de Beutl no muestran ninguna actualización.

## Compatibilidad de las extensiones {/* #extension-compatibility */}

Las extensiones que dependen de API que no existen en tu versión instalada de Beutl no se pueden cargar, instalar ni actualizar. Haz clic en **Detalles** en la notificación de error para ver el paquete afectado y el informe de compatibilidad, y después elige una publicación compatible de la extensión o actualiza Beutl. Si se rechaza una actualización, se conserva intacta la versión instalada anteriormente.

Si hay paquetes de la tienda incompatibles que tienen disponible una publicación más reciente y compatible, Beutl los agrupa en una única advertencia **Es necesario actualizar paquetes.** cuando termina la búsqueda de actualizaciones. Al hacer clic en **Abrir**, se va directamente a la **Biblioteca** y se buscan actualizaciones para que los botones de actualizar estén listos. Los paquetes sin una actualización disponible, así como los instalados manualmente, siguen mostrando el error completo.

## Documentos relacionados {/* #related-documents */}

- [Archivos](../reference/tool-tabs/file-browser.md)
- [Publicar paquetes](../extensions/publish.md)

## Código fuente {/* #source */}

- [`PackageKind.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageKind.cs)
- [`PackageInstaller.Data.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageInstaller.Data.cs)
- [`PackageDisplayNames.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Api/Services/PackageDisplayNames.cs) (nombres de paquetes)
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
