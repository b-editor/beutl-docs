---
title: 安装
description: 如何安装和更新 Beutl
sidebar_position: 1
---

本页介绍如何安装和更新 Beutl。

在下面的命令中，请将 `{version}` 替换为您要安装的 Beutl 版本。

## 系统要求 {/* #system-requirements */}

Beutl 支持 x64 和 ARM64 电脑。在 x64 上，处理器必须支持 x86-64-v2（CX16、POPCNT、SSE3、SSSE3、SSE4.1 和 SSE4.2 指令）。制造商仍在支持的所有 Intel 和 AMD 处理器都包含这些指令；缺少这些指令的最后一批处理器大约在 2013 年停止支持。由于内置的 .NET 11 运行时[要求具备这些指令](https://learn.microsoft.com/dotnet/core/compatibility/jit/11/minimum-hardware-requirements)，Beutl 2.0.0-preview.12 及更高版本无法在不支持 x86-64-v2 的 x64 处理器上启动。ARM64 的要求没有变化。

## Windows {/* #for-windows */}

Windows 版本同时提供 x64 和 ARM64 构建。在 ARM64 设备上，请使用文件名中带有 `arm64` 的安装程序。

### 使用独立安装程序（推荐） {/* #using-the-standalone-installer-recommended */}

1. 下载并运行 `beutl-standalone-setup.exe`（在 ARM64 上为 `beutl-standalone-arm64-setup.exe`）。
2. 按照屏幕上的提示完成安装。
3. 启动 `Beutl.exe`。

安装程序会询问哪些用户可以使用 Beutl：

- **仅为我安装**（推荐）：无需管理员权限，安装到 `%LOCALAPPDATA%\Programs\Beutl`。
- **为所有用户安装**：需要管理员权限，安装到 `Program Files`。

如果已经安装了 Beutl，安装程序会沿用现有的安装范围，不会再次询问。

所有发行包都内置 .NET 运行时。不再分发轻量安装程序和依赖框架的压缩包；如果您是从旧的轻量版或便携版 Windows 安装更新，请改为下载独立安装程序。

## Debian 和 Ubuntu {/* #for-debian-and-ubuntu */}

Debian 软件包支持 Ubuntu 22.04、24.04 和 26.04，以及 Debian 12 和 13。

### 从 Debian 软件包安装 {/* #installing-from-debian-package */}

1. x64 请下载 `beutl_{version}_amd64.deb`，ARM64 请下载 `beutl_{version}_arm64.deb`。请根据您下载的文件调整下面命令中的文件名。
2. 运行以下命令：
```sh
sudo apt update
sudo apt install ./beutl_{version}_amd64.deb
```
3. 安装完成。

### 手动安装 {/* #manual-installation */}

1. 根据您的架构，下载并解压 `Beutl-linux-x64-standalone-{version}.zip` 或 `Beutl-linux-arm64-standalone-{version}.zip`。
2. 使用 `chmod` 为 `Beutl`、`Beutl.ExceptionHandler`、`Beutl.PackageTools.UI`、`Beutl.FFmpegWorker` 和 `Beutl.AgentToolkit.Mcp` 授予执行权限。
3. 启动 `Beutl`。

## Linux（Flatpak） {/* #for-linux-flatpak */}

借助 Flatpak，您可以在任何 Linux 发行版上安装 Beutl，而无需依赖特定发行版的软件包。

:::note
需要已配置 Flathub 远程仓库的 `flatpak`。首次安装时，该软件包会从 Flathub 下载 `org.gnome.Platform` 51 运行时。
:::

1. 从发布页面下载 `Beutl-{version}.flatpak`（x64）或 `Beutl-arm64-{version}.flatpak`（ARM64）。请根据您下载的文件调整下面命令中的文件名。
2. 为当前用户安装该软件包：
```sh
flatpak install --user Beutl-{version}.flatpak
```
3. 启动 Beutl：
```sh
flatpak run net.beditor.Beutl
```

安装后，Beutl 也会出现在桌面环境的应用程序菜单中。

### 更新 Flatpak 安装 {/* #updating-a-flatpak-installation */}

Beutl 内置的更新程序会下载新的 Flatpak 软件包，并将其安装到当前架构下现有的用户或系统安装中。与其他更新一样（请参阅[更新 Beutl](#updating-beutl)），软件包会在后台下载，安装则需等待您的确认：请在就绪通知或更新对话框中单击 **安装**。选择 **稍后** 会在您退出 Beutl 之前保留已下载的软件包，让您之后可以在更新对话框中安装（可通过[状态](../reference/index.md#application-status)弹出窗口打开）。更新完成后，请重新启动 Beutl 以使用新版本。更新到 preview.20 时还会下载一次 GNOME 51 运行时（约 166 MB），除非已经安装。

系统范围的安装（`flatpak install` 和 GNOME 软件的默认方式）需要管理员权限。单击 **安装** 后，桌面环境会提示您输入一次密码。如果您取消或验证失败，请单击 **重试**，或打开 **发行说明** 手动下载并安装更新。

## macOS {/* #for-macos */}

1. 下载 `Beutl.osx_arm64.app.zip`（Apple 芯片）或 `Beutl.osx_x64.app.zip`（Intel）。
2. 双击下载的压缩包将其解压。
3. 双击 `Beutl.app` 启动 Beutl。

## 更新 Beutl {/* #updating-beutl */}

当 Beutl 在启动时检测到新版本，会在后台下载更新，您可以继续编辑。屏幕上会短暂出现 **正在下载更新** 通知（附带 **发行说明** 链接），标题栏中的[状态](../reference/index.md#application-status)按钮会显示下载进度。强制更新以同样的方式下载，只是通知中会多出 **必须升级才能继续使用**。

如果您希望手动批准下载，请在“设置”的 **信息** 页面中禁用 **自动下载更新**。此后 Beutl 会显示带有 **下载** 和 **发行说明** 按钮的通知。当有多个 Beutl 实例同时运行时，只有一个会自动下载，其余实例会显示 **下载** 按钮。您可以随时从“状态”弹出窗口打开更新对话框；单击 **后台运行** 可将其隐藏，按 `Esc` 则会取消更新。

更新就绪后，通知会显示版本号，并提供以下选项：

- **重新启动并更新**：关闭 Beutl，安装更新，然后重新启动 Beutl。在 Windows 上，安装程序会在没有向导的情况下静默运行，只显示进度和错误。对于 Debian 软件包，此选项显示为 **启动安装程序**：Beutl 会关闭，并在终端中通过 `apt` 安装更新（会提示您输入密码），之后您可以重新启动 Beutl。
- **退出时更新**：在您保存工作并退出 Beutl 之后安装更新，Beutl 保持关闭状态。
- **发行说明**：打开发布页面，同时保留通知。

Flatpak 安装则显示 **安装** 和 **发行说明**。请参阅[更新 Flatpak 安装](#updating-a-flatpak-installation)。

如果已安装的扩展会随 Beutl 一起更新，通知中会包含数量，例如 **将同时更新 2 个扩展。**。请参阅[更新时机](../settings/extension.md#update-timing)。

如果您推迟了更新，Beutl 会在重新启动后重用缓存的文件，而不是重新下载（Flatpak 软件包会重新下载）。如果下载或准备更新失败，通知和对话框都会显示 **重试**，以及失败的步骤。

首次启动新发布的版本时，通知中会提供 **发行说明** 按钮，用于打开该版本的发布页面。

## 更新之前 {/* #before-updating */}

**在 2.0.0-preview.16 中保存的项目需要 2.0.0-preview.15 或更高版本。** 如果您可能需要回退到 preview.14 或更早版本，请在 preview.16 中保存之前备份整个项目文件夹。请参阅[项目结构](./project-structure.md#version-compatibility)。

**自 preview.12 起，x64 版本要求处理器支持 x86-64-v2。** 请参阅[系统要求](#system-requirements)。

更新到 preview.16 后，请检查项目中使用了以下功能的部分：

- **视频**：对速度设置了关键帧的视频，显示的源帧可能略有不同，因为速度曲线现在是精确积分的。请参阅[视频](../reference/library/drawables/sources/video.md)。
- **极坐标**：默认会调整输出大小，从顶部开始环绕，并将源的上边缘映射到外缘。请参阅[极坐标](../reference/library/filter-effects/polar-coordinates.md)。
- **延迟动画**：`From center` 的时间和 `Random` 的顺序可能不同。请参阅[延迟动画](../reference/library/filter-effects/delay-animation.md)。
- **代理**：从 preview.15 更新后，请重新生成现有的代理。请参阅[代理](../reference/tool-tabs/proxies.md)。

更新到 preview.15 后，现有项目的外观也可能有所不同：

- **[背景](../reference/library/drawables/sources/backdrop.md)元素之间的转场（例如两个调整图层）** 现在会混合其下方的图层。两侧会各自按自己的时间戳渲染下方的图层，避免在转场边界处出现突兀的切换。两个调整图层之间的淡入淡出现在会在中点经过透明状态；当 **清除缓冲区** 关闭时，推移等移动型转场会让下方的图层随各自一侧一起移动。请参阅[转场](../reference/library/transitions/index.md#usage)。
- **使用[传送门](../reference/library/portal/portal-object.md)的组之间的转场** 会以同样的方式混合所捕获的下方图层。
- **图像画笔和 3D 纹理中的 SVG** 现在以显示密度渲染，可能显得更清晰。请参阅 [SVG 文件](../reference/library/drawables/sources/image.md#svg-files)。

关键帧和表达式现在可以配合使用：为带有表达式的属性添加关键帧会保留该表达式，添加表达式也会保留现有的关键帧。请参阅[表达式](./keyframe.md#expressions)。

在 Windows 上，**重新启动并更新** 现在无需显示安装向导即可安装，并自动重新启动 Beutl（更新 *到* preview.15 时仍会显示向导，因为是由旧版本启动安装程序）。新安装默认仅供当前用户使用，而现有的所有用户安装仍保持系统范围。请参阅 [Windows](#for-windows)。

在 Windows 11 上，精确式触摸板的捏合手势现在可以缩放时间轴、图形编辑器、节点图、预览、路径编辑器以及 **按静音自动分割** 的波形，与 macOS 触控板的行为一致。在窗口的其他位置，捏合不再触发 `Ctrl` + 滚轮（避免意外更改数值或滚动列表）。在 Windows 10 上，捏合仍相当于 `Ctrl` + 滚轮。

如果您使用 AI 编码代理，请在更新后[重新安装其 Beutl 集成](../advanced/ai-agents.md)。

## 源代码 {/* #source */}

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
