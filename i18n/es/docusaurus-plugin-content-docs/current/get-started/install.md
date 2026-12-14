---
title: Instalación
description: Cómo instalar y actualizar Beutl
sidebar_position: 1
---

Esta página explica cómo instalar y actualizar Beutl.

En los comandos siguientes, sustituye `{version}` por la versión de Beutl que vayas a instalar.

## Requisitos del sistema {/* #system-requirements */}

Beutl es compatible con computadoras x64 y ARM64. En x64, tu procesador debe admitir x86-64-v2 (las instrucciones CX16, POPCNT, SSE3, SSSE3, SSE4.1 y SSE4.2). Todos los procesadores Intel y AMD que sus fabricantes todavía admiten incluyen estas instrucciones; los últimos procesadores que no las tenían dejaron de recibir soporte hacia 2013. Como el entorno de ejecución .NET 11 incluido [las requiere](https://learn.microsoft.com/dotnet/core/compatibility/jit/11/minimum-hardware-requirements), Beutl 2.0.0-preview.12 y posteriores no se iniciarán en procesadores x64 que no admitan x86-64-v2. Los requisitos de ARM64 no han cambiado.

## Para Windows {/* #for-windows */}

Hay compilaciones de Windows para x64 y para ARM64. En un dispositivo ARM64, usa un instalador que tenga `arm64` en el nombre del archivo.

### Usar el instalador independiente (recomendado) {/* #using-the-standalone-installer-recommended */}

1. Descarga y ejecuta `beutl-standalone-setup.exe` (o `beutl-standalone-arm64-setup.exe` en ARM64).
2. Sigue las instrucciones en pantalla para completar la instalación.
3. Inicia `Beutl.exe`.

El instalador pregunta quién debe tener acceso a Beutl:

- **Instalar solo para mí** (recomendado): no requiere privilegios de administrador e instala en `%LOCALAPPDATA%\Programs\Beutl`.
- **Instalar para todos los usuarios**: requiere privilegios de administrador e instala en `Program Files`.

Si Beutl ya está instalado, el instalador conserva el ámbito de instalación existente sin volver a preguntar.

Todos los paquetes de las versiones incluyen el entorno de ejecución de .NET. Ya no se distribuyen instaladores ligeros ni archivos que dependan del framework; si estás actualizando desde una instalación ligera o portátil anterior de Windows, descarga en su lugar el instalador independiente.

## Para Debian y Ubuntu {/* #for-debian-and-ubuntu */}

El paquete de Debian es compatible con Ubuntu 22.04, 24.04 y 26.04, así como con Debian 12 y 13.

### Instalar desde el paquete de Debian {/* #installing-from-debian-package */}

1. Descarga `beutl_{version}_amd64.deb` para x64 o `beutl_{version}_arm64.deb` para ARM64. Ajusta el nombre del archivo en el comando siguiente para que coincida con tu descarga.
2. Ejecuta los siguientes comandos:
```sh
sudo apt update
sudo apt install ./beutl_{version}_amd64.deb
```
3. La instalación ha terminado.

### Instalación manual {/* #manual-installation */}

1. Descarga y extrae `Beutl-linux-x64-standalone-{version}.zip` o `Beutl-linux-arm64-standalone-{version}.zip`, según tu arquitectura.
2. Usa `chmod` para conceder permiso de ejecución a `Beutl`, `Beutl.ExceptionHandler`, `Beutl.PackageTools.UI`, `Beutl.FFmpegWorker` y `Beutl.AgentToolkit.Mcp`.
3. Inicia `Beutl`.

## Para Linux (Flatpak) {/* #for-linux-flatpak */}

Flatpak te permite instalar Beutl en cualquier distribución de Linux sin depender de un paquete específico de la distribución.

:::note
Requiere `flatpak` con el repositorio remoto de Flathub configurado. En la primera instalación, el paquete descarga de Flathub el entorno de ejecución `org.gnome.Platform` 51.
:::

1. Descarga `Beutl-{version}.flatpak` para x64 o `Beutl-arm64-{version}.flatpak` para ARM64 desde la página de la versión. Ajusta el nombre del archivo en el comando siguiente para que coincida con tu descarga.
2. Instala el paquete para el usuario actual:
```sh
flatpak install --user Beutl-{version}.flatpak
```
3. Inicia Beutl:
```sh
flatpak run net.beditor.Beutl
```

Después de la instalación, Beutl también aparece en el menú de aplicaciones de tu entorno de escritorio.

### Actualizar una instalación de Flatpak {/* #updating-a-flatpak-installation */}

El actualizador integrado de Beutl descarga el nuevo paquete Flatpak y lo instala en tu instalación de usuario o de sistema existente para la arquitectura actual. Como las demás actualizaciones (consulta [Actualizar Beutl](#updating-beutl)), el paquete se descarga en segundo plano y la instalación espera tu confirmación: haz clic en **Instalar** en la notificación de que está listo o en el cuadro de diálogo de actualización. Si eliges **Más tarde**, el paquete descargado se conserva hasta que cierres Beutl, y podrás instalarlo después desde el cuadro de diálogo de actualización (accesible desde la ventana emergente de [Estado](../reference/index.md#application-status)). Cuando termine la actualización, reinicia Beutl para usar la nueva versión. La actualización a preview.20 también descarga una vez el entorno de ejecución GNOME 51 (unos 166 MB), a menos que ya esté instalado.

Las instalaciones para todo el sistema (la opción predeterminada de `flatpak install` y de GNOME Software) requieren privilegios de administrador. Después de hacer clic en **Instalar**, tu entorno de escritorio te pide la contraseña una vez. Si cancelas o la autenticación falla, haz clic en **Reintentar**, o abre **Notas de la versión** para descargar e instalar la actualización manualmente.

## Para macOS {/* #for-macos */}

1. Descarga `Beutl.osx_arm64.app.zip` (Apple Silicon) o `Beutl.osx_x64.app.zip` (Intel).
2. Haz doble clic en el archivo descargado para extraerlo.
3. Haz doble clic en `Beutl.app` para iniciar Beutl.

## Actualizar Beutl {/* #updating-beutl */}

Cuando Beutl detecta una versión nueva al iniciarse, descarga la actualización en segundo plano para que puedas seguir editando. Aparece brevemente una notificación **Descargando la actualización** (con un enlace a las **Notas de la versión**), y el botón de [Estado](../reference/index.md#application-status) de la barra de título muestra el progreso de la descarga. Las actualizaciones obligatorias se descargan del mismo modo, y se añade **Debes actualizar para continuar usando** a la notificación.

Si prefieres aprobar las descargas manualmente, desactiva **Descargar actualizaciones automáticamente** en la página **Información** de la Configuración. Entonces Beutl mostrará una notificación con los botones **Descargar** y **Notas de la versión**. Cuando hay varias instancias de Beutl en ejecución, solo una descarga automáticamente y las demás muestran un botón **Descargar**. Puedes abrir el cuadro de diálogo de actualización desde la ventana emergente de Estado en cualquier momento; haz clic en **En segundo plano** para ocultarlo, o pulsa `Esc` para cancelar la actualización.

Cuando la actualización está lista, una notificación muestra la versión con las siguientes opciones:

- **Reiniciar y actualizar**: cierra Beutl, instala la actualización y vuelve a iniciar Beutl. En Windows, el instalador se ejecuta en silencio, sin asistente, y solo muestra el progreso y los errores. En los paquetes de Debian, esta opción aparece como **Iniciar instalador**: Beutl se cierra e instala la actualización mediante `apt` en una terminal (que te pide la contraseña), y después puedes volver a iniciar Beutl.
- **Actualizar al salir**: instala la actualización después de que guardes tu trabajo y cierres Beutl, dejando Beutl cerrado.
- **Notas de la versión**: abre la página de la versión sin cerrar la notificación.

Las instalaciones de Flatpak muestran **Instalar** y **Notas de la versión** en su lugar. Consulta [Actualizar una instalación de Flatpak](#updating-a-flatpak-installation).

Si las extensiones instaladas se actualizan junto con Beutl, la notificación incluye el recuento, por ejemplo **Actualizaciones de extensiones incluidas (2)**. Consulta [Cuándo actualizar](../settings/extension.md#update-timing).

Si pospones una actualización, Beutl reutiliza el archivo en caché después de reiniciar en lugar de descargarlo de nuevo (los paquetes Flatpak se descargan de nuevo). Si falla la descarga o la preparación de la actualización, tanto la notificación como el cuadro de diálogo muestran **Reintentar** junto con el paso que falló.

La primera vez que inicias una versión recién publicada, una notificación ofrece un botón **Notas de la versión** para abrir la página de esa versión.

## Antes de actualizar {/* #before-updating */}

**Los proyectos guardados en 2.0.0-preview.16 requieren 2.0.0-preview.15 o posterior.** Si es posible que necesites volver a preview.14 o anterior, haz una copia de seguridad de toda la carpeta del proyecto antes de guardar en preview.16. Consulta [Estructura del proyecto](./project-structure.md#version-compatibility).

**Desde preview.12, las compilaciones x64 requieren un procesador compatible con x86-64-v2.** Consulta [Requisitos del sistema](#system-requirements).

Después de actualizar a preview.16, revisa las partes de tu proyecto que usen estas funciones:

- **Video**: los videos con velocidad animada con fotogramas clave pueden mostrar fotogramas de origen ligeramente distintos, porque ahora las curvas de velocidad se integran con exactitud. Consulta [Video](../reference/library/drawables/sources/video.md).
- **Coordenadas polares**: cambia por defecto el tamaño de la salida, empieza a envolver por arriba y asigna el borde superior del origen al borde exterior. Consulta [Coordenadas polares](../reference/library/filter-effects/polar-coordinates.md).
- **Retardo de animación**: la temporización de `Desde el centro` y el orden de `Aleatorio` pueden diferir. Consulta [Retardo de animación](../reference/library/filter-effects/delay-animation.md).
- **Proxies**: vuelve a generar los proxies existentes después de actualizar desde preview.15. Consulta [Proxies](../reference/tool-tabs/proxies.md).

Los proyectos existentes también pueden verse distintos después de actualizar a preview.15:

- **Las transiciones entre elementos [Fondo](../reference/library/drawables/sources/backdrop.md) (como dos capas de ajuste)** ahora mezclan las capas que hay debajo. Cada lado renderiza las capas subyacentes en su propio instante, lo que evita cortes bruscos en el límite de la transición. Un Fundido entre dos capas de ajuste ahora pasa por la transparencia en su punto medio, y las transiciones de movimiento, como Empujar, mueven las capas subyacentes junto con cada lado cuando **Borrar búfer** está desactivado. Consulta [Transiciones](../reference/library/transitions/index.md#usage).
- **Las transiciones entre grupos que usan un [Portal](../reference/library/portal/portal-object.md)** mezclan de la misma forma las capas subyacentes capturadas.
- **Los SVG en pinceles de imagen y en texturas 3D** ahora se renderizan a la densidad de la pantalla y pueden verse más nítidos. Consulta [Archivos SVG](../reference/library/drawables/sources/image.md#svg-files).

Los fotogramas clave y las expresiones ahora funcionan juntos: al agregar fotogramas clave a una propiedad con una expresión se conserva la expresión, y al agregar una expresión se conservan los fotogramas clave existentes. Consulta [Expresiones](./keyframe.md#expressions).

En Windows, **Reiniciar y actualizar** ahora instala sin mostrar el asistente de instalación y vuelve a iniciar Beutl automáticamente (actualizar *a* preview.15 todavía muestra el asistente, porque la versión anterior es la que inicia el instalador). Las instalaciones nuevas usan por defecto el usuario actual, mientras que las instalaciones existentes para todos los usuarios siguen siendo para todo el sistema. Consulta [Para Windows](#for-windows).

En Windows 11, los gestos de pellizco del panel táctil de precisión ahora acercan o alejan la línea de tiempo, el Editor de gráficos, el grafo de nodos, la vista previa, el editor de rutas y la forma de onda de **Dividir automáticamente por silencio**, igual que en el trackpad de macOS. En el resto de la ventana, el pellizco ya no equivale a `Ctrl` + rueda (lo que evita cambios de números o desplazamientos de listas no deseados). En Windows 10, el pellizco sigue actuando como `Ctrl` + rueda.

Si usas un agente de codificación de IA, [vuelve a instalar su integración con Beutl](../advanced/ai-agents.md) después de actualizar.

## Código fuente {/* #source */}

- [`FlatpakUpdater.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/FlatpakUpdater.cs)
- [`AppUpdateController.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/AppUpdateController.cs) / [`StartupNotificationService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/StartupNotificationService.cs)
- [`UpdateDialogViewModel.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/ViewModels/Dialogs/UpdateDialogViewModel.cs)
- [`release.yml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/.github/workflows/release.yml)
- [`build-debian-package.yml`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/.github/workflows/build-debian-package.yml)
- [`build-flatpak-package.yml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/.github/workflows/build-flatpak-package.yml)
- [`Build.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/nukebuild/Build.cs)
- [`global.json`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/global.json)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Core/Serialization/FileFormat.cs)
- [`AppUpdateController.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Services/AppUpdateController.cs) / [`UpdateConfig.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Configuration/UpdateConfig.cs) / [`InformationPage.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Pages/SettingsPages/InformationPage.axaml)
- [`BitmapColorSpaceMapping.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Engine/Media/BitmapColorSpaceMapping.cs)
- [`CheckForUpdatesTask.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/StartupTasks/CheckForUpdatesTask.cs) / [`AppUpdateController.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/AppUpdateController.cs) / [`UpdateDialogViewModel.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/ViewModels/Dialogs/UpdateDialogViewModel.cs) / [`UpdateDownloadCache.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/UpdateDownloadCache.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Core/Serialization/FileFormat.cs) / [`ProxyStoreIndex.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Engine/Media/Proxy/ProxyStoreIndex.cs) / [`UpdateConfig.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Configuration/UpdateConfig.cs)
- [`LayerEffect.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Engine/Graphics/FilterEffects/LayerEffect.cs) / [`Clipping.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Engine/Graphics/FilterEffects/Clipping.cs)
- [`beutl-setup.iss`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/nukebuild/beutl-setup.iss) / [`UpdateDialogViewModel.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl/ViewModels/Dialogs/UpdateDialogViewModel.cs) / [`DebianPackageInstaller.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl/Services/DebianPackageInstaller.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Core/Serialization/FileFormat.cs) / [`ElementTransitions.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.ProjectSystem/ProjectSystem/ElementTransitions.cs) / [`NativeScrollInput.Windows.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/Helpers/NativeScrollInput.Windows.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Core/Serialization/FileFormat.cs)
- [`net.beditor.Beutl.yml`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/packages/flatpak/net.beditor.Beutl.yml)
