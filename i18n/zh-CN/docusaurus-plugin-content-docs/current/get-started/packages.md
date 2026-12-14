---
title: 素材和模板
description: 从包商店安装和管理素材、对象模板和扩展。
sidebar_position: 10
---

包商店分发 **扩展**、**素材** 和 **模板**。单个包可以同时包含素材和模板。

## 安装包 {/* #install-a-package */}

1. 通过菜单栏中的 **视图 → 扩展** 打开 **扩展** 窗口（它取代了已移除的 **工具** 菜单）。
2. 在 **主页** 上，选择顶部的 **扩展**、**素材** 或 **模板** 选项卡。
3. 单击包卡片，打开其详情页。
4. 在标题按钮下方的版本选择器中选择一个发行版本，然后单击 **安装**。

详情页采用单栏布局：顶部是带有安装、更新和卸载按钮以及版本选择器的标题区，其后依次是截图（如有）、说明、所选版本的发行说明，以及显示名称、版本、网站和标签的 **信息** 列表。已安装的包还提供更新和卸载按钮。

**库** 视图将已安装的项目整理到 **包** 和 **本地包** 选项卡中，选项卡栏上有 **检查更新**。

要按名称搜索，请使用窗口右上角的搜索框。按 **`Ctrl + F`**（macOS 上为 **`Cmd + F`**）会聚焦搜索框并选中其中的文本，在您提交搜索之前不会离开当前页面。

## 使用已安装的文件 {/* #use-the-installed-files */}

打开[文件](../reference/tool-tabs/file-browser.md)选项卡，选择固定的 **素材** 或 **模板** 文件夹。已安装的素材和对象模板按包分组：每个包都有各自的文件夹，“文件”选项卡会以商店提供的包名称（使用应用的语言）显示该文件夹。在磁盘上，文件夹保留的是包 ID；在 Beutl 从商店获知包名称之前，该选项卡也会显示包 ID。模板菜单（例如时间轴的[从模板添加](../reference/tool-tabs/timeline.md#saving-clips-as-a-template)）也按这些文件夹对模板进行分组。

可以将任何受支持的媒体文件或对象模板直接拖放到时间轴上。对象模板可以在文件浏览器中显示预览缩略图。

## 计划中的更改 {/* #scheduled-changes */}

某些安装、更新或卸载操作无法在 Beutl 运行时完成，会排入队列，在应用退出时执行。有更改排队时，**库** 中该包所在的行以及其详情页的 **取消** 上方会出现 **重新启动**。

- 单击 **重新启动** 会保存您的工作并关闭 Beutl，与 **退出** 一样。随后，包工具会自动应用所有排队的更改并清理不再需要的包（仅在包需要接受许可协议时暂停），最后会显示 **启动 Beutl** 以及 **关闭**。
- 正常关闭 Beutl 时会打开包工具，并等待您单击 **开始**。

排队的更改会跨会话保留。要取消计划中的更改，请在该行的 **…** 菜单或包详情页中选择 **取消**。

## 更新扩展 {/* #updating-extensions */}

从商店安装的扩展默认自动更新：Beutl 会在后台下载更新，并在下次启动时、打开任何项目之前应用。如果想改为仅通知，或仅在 Beutl 更新时才更新扩展，请在 **设置 → 扩展** 中调整[更新时机](../settings/extension.md#update-timing)。

更新通知针对与您的 Beutl 版本兼容的最新发行版本，详情页最初也会选中该版本；而详情页的 **更新** 按钮会更新到您所选的任何兼容发行版本。如果某个包的较新发行版本仅面向其他 Beutl 版本，则不会显示更新。

## 扩展兼容性 {/* #extension-compatibility */}

依赖于您所安装的 Beutl 版本中缺少的 API 的扩展无法加载、安装或更新。请单击错误通知上的 **详细信息**，查看受影响的包和兼容性报告，然后选择兼容的扩展发行版本，或更新 Beutl。被拒绝的更新不会影响之前已安装的版本。

如果不兼容的商店包有更新的兼容发行版本，Beutl 会在更新检查完成后，将它们合并为一条 **需要更新包。** 的警告。单击 **打开** 会直接跳转到 **库** 并检查更新，使更新按钮准备就绪。没有可用更新的包以及旁加载的包，仍会显示完整的错误信息。

## 相关文档 {/* #related-documents */}

- [文件](../reference/tool-tabs/file-browser.md)
- [发布包](../extensions/publish.md)

## 源代码 {/* #source */}

- [`PackageKind.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageKind.cs)
- [`PackageInstaller.Data.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageInstaller.Data.cs)
- [`PackageDisplayNames.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Api/Services/PackageDisplayNames.cs)（包名称）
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
