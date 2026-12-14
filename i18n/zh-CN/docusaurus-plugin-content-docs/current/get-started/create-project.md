---
title: 创建项目
description: 如何在 Beutl 中创建和管理项目
sidebar_position: 2
---

要创建项目，请在菜单栏中选择 **文件 > 新建 > 项目…**，或在起始屏幕上单击 **创建新项目**。

![新建项目菜单](_images/2.create-project/menu.png)

![起始屏幕上的新建项目](_images/2.create-project/start.png)

**创建新项目** 对话框的左侧显示[模板](#templates)，右侧显示项目的名称、位置、格式和[停靠布局](#dock-layouts)。

![项目名称和位置](_images/2.create-project/name-location.png)

1. 选择一个模板，预先填入大小、帧率、采样率和音频声道。
2. 输入项目的 **名称** 和 **位置**。下方的预览行会显示将要创建的文件夹路径。
3. 根据需要调整 **大小**、**帧率**、**采样率** 或 **音频声道**。使用大小字段旁边的按钮可以交换宽度和高度。
4. 选择 **停靠布局**。
5. 单击 **[新建]** 创建项目。

![设置](_images/2.create-project/options.png)

这些设置应用于项目的初始场景。每个场景都有各自的帧率、采样率和音频声道，您可以稍后在[场景设置](../reference/tool-tabs/scene-settings.md)中更改。采样率同时决定预览音频以及新导出的默认设置。对于帧率，您可以选择预设，或输入正整数或分数（如 `30000/1001`）。

**音频声道** 决定场景的扬声器布局：**单声道**、**立体声**、**5.1 声道环绕声** 或 **7.1 声道环绕声**。请参阅[多声道音频](./multichannel-audio.md)。

如果已安装 Git，请勾选对话框底部的 **使用 Git 跟踪历史记录**，以便在创建项目时初始化版本控制。请参阅[版本控制](../reference/tool-tabs/version-control.md)。

## 模板 {/* #templates */}

**内置** 列出 Beutl 自带的模板。所有内置模板默认使用 44100 Hz 和 **立体声**。

| 模板 | 大小 | 帧率 |
|----------|------|------------|
| 横向全高清 | 1920 × 1080 | 30 |
| 竖屏短视频 | 1080 × 1920 | 30 |
| 正方形 | 1080 × 1080 | 30 |
| 4K UHD | 3840 × 2160 | 30 |
| 游戏实况 60fps | 1920 × 1080 | 60 |
| 电影 21:9 | 2560 × 1080 | 24 |

默认情况下，对话框会选中您上次使用的模板（首次使用时为 **横向全高清**）。使用 **搜索** 框可以筛选出包含所有输入关键词的模板；匹配时忽略字母大小写、全角/半角的差异，以及平假名/片假名的差异。

**我的模板** 列出您的自定义模板。要将项目保存为模板，请打开该项目并选择 **文件 > 另存为模板**。Beutl 会在 Beutl 主文件夹（默认为 `~/.beutl`）内的 `project-templates` 目录中，保存一个以项目命名的 `.beutl` 包。基于自定义模板创建项目时，会以新名称复制该项目，因此其大小、帧率、采样率和音频声道会以只读方式显示。

单击任意自定义模板上的 **⋯** 按钮，可以重命名它、在文件管理器中显示它或删除它。删除模板会立即将其从列表中移除，在您关闭对话框，或重命名/删除另一个模板之前（此时文件会被永久删除），都可以通过 **撤销** 恢复。

## 停靠布局 {/* #dock-layouts */}

**停靠布局** 决定新项目打开时编辑器选项卡的排列方式：

- **横向** 和 **纵向**：标准布局，[项目列表](#project-list)处于关闭状态。在您明确选择之前，如果高度大于宽度，Beutl 会选择 **纵向**，否则选择 **横向**。
- **代理**：将“代理”选项卡放在左侧，把预览叠放在时间轴上方，并在编辑器旁边打开项目列表。
- **已保存的布局**：在[停靠布局](../reference/tool-tabs/dock-layout.md)选项卡中保存的自定义布局，会以其保存的名称显示。在 preview.18 或更高版本中保存的布局，还会按保存时的状态打开或关闭项目列表。
- **模板**：当所选模板自带已保存的布局时出现，并会被自动选中。项目列表保持您上次使用的状态。

## 起始屏幕和最近的项目 {/* #the-start-screen-and-recent-projects */}

起始屏幕提供 **创建新项目**、**打开项目**、**克隆仓库** 和 **教程**。在它们旁边，**项目** 以缩略图网格或列表的形式列出您最近的项目（最近的在前）。可通过 **网格视图** 和 **列表视图** 切换布局，Beutl 会记住您的偏好。

- 单击项目一次（或在选中的项目上按 `Enter`）即可将其打开。右键单击会打开上下文菜单，而不会打开项目。
- 缩略图截取的是项目上次关闭时显示的帧（如果播放头处没有任何内容，则取场景中各元素的中点）。自本次更新以来尚未关闭过的项目会显示占位图。缩略图保存在项目的 `.beutl/thumbnails` 文件夹中。
- 登录 Beutl 后，列表还会显示您的 Beutl 仓库。链接到 Beutl Git 远程仓库的项目会标有 **本地副本**。尚未在您电脑上的仓库会显示在本地项目之后，标有 **云端**，并附带其最后更新时间和最近推送的缩略图（如果没有则显示云图标）。单击 **云端** 条目会打开 **克隆仓库** 对话框，并预先选中该仓库（请参阅[克隆仓库](../reference/tool-tabs/version-control.md#cloning-a-repository)）。

要打开其他类型的文件，请选择 **文件 > 打开 > 文件…**。要向已打开的项目添加场景，请选择 **文件 > 新建 > 场景…** 或 **场景 > 新建…**，并指定其大小、帧率、采样率和音频声道。

右键单击项目会提供 **打开**、**重命名…**、**在访达中打开**（在 Windows 上为 **在文件资源管理器中打开**，在 Linux 上为 **在文件管理器中打开**）、**移除** 和 **从磁盘彻底删除…**。

- **重命名…**：重命名项目。请参阅[重命名项目和场景](#renaming)。
- **移除**：将项目从最近列表中移除，但保留其磁盘上的文件。如果项目当前已加载，Beutl 会先保存其更改并将其关闭。
- **从磁盘彻底删除…**：永久删除项目。确认对话框会说明 Beutl 将删除整个项目文件夹，还是仅删除项目文件（当项目存放在共享目录中时）。如果项目已加载，确认后会将其关闭并放弃未保存的更改。
- **删除远程仓库…**（位于 **云端** 仓库和 **本地副本** 项目上）：在您确认其名称后，从 Beutl 中删除该仓库。您电脑上的任何本地副本都保持不变。

对于 **云端** 仓库，上下文菜单中只有 **克隆…** 和 **删除远程仓库…**。

## 重命名项目和场景 {/* #renaming */}

要重命名已打开的项目，请选择 **文件 > 重命名项目…**，或右键单击标题栏中的项目名称并选择 **重命名…**。起始屏幕和[项目列表](#project-list)的右键菜单中的 **重命名…** 可以重命名列表中位于您电脑上的任何项目；**云端** 仓库无法在此处重命名。

对话框会显示项目将拥有的路径。当项目位于同名的独立文件夹中（例如 `MyProject/MyProject.bep`）时，文件夹和项目文件会一起重命名；否则只重命名项目文件。与之相邻的文件，例如[调色板文件](./project-structure.md#palettes-file)、起始屏幕缩略图和视图状态，会随之移动，最近列表也会跟着更新。已加载的项目会先被保存、关闭、重命名，然后重新打开。当导出、保存或版本控制操作正在使用项目的文件时，重命名会被拒绝。

要重命名场景，请选择 **场景 > 重命名场景…**，或单击标题栏中的场景名称，然后按场景旁边的 **重命名** 按钮。同样，位于独立文件夹中的场景会连同其文件夹一起重命名，否则只重命名其场景文件。项目文件会随之更新，指向重命名后的场景。

## 在项目之间切换 {/* #project-list */}

打开或创建另一个项目不会关闭当前项目。它会继续在后台保持加载状态，其选项卡、未保存的编辑和撤销历史都会保留。在“代理”选项卡中运行的回合，在其项目位于后台时也会继续进行。当您关闭该项目、在另一个窗口中打开它或重命名它时，它会停止，并且线程会注明原因。

**项目** 侧边栏与起始屏幕的项目列表保持一致。使用标题栏中的 **展开项目列表** / **折叠项目列表** 按钮可切换它，单击任意项目即可切换到该项目（未加载的项目显示为灰色）。侧边栏不会与起始屏幕同时出现；在宽度小于 1024 像素的窗口中，它会保持隐藏，直到从标题栏以浮层方式打开。

拖动侧边栏的右边缘可在 180 到 512 像素之间调整其大小。在编辑器旁边时，它会停在编辑器宽度将小于 768 像素的位置。将边缘拖到 90 像素以下会关闭侧边栏，标题栏按钮会以之前的宽度再次打开它。该宽度适用于所有项目，并且不会在电脑之间同步。[停靠布局](../reference/tool-tabs/dock-layout.md)也可以打开或关闭侧边栏。

右键单击侧边栏中的项目会提供 **打开**、**关闭项目**、**重命名…**、**在访达中打开**（在 Windows 上为 **在文件资源管理器中打开**，在 Linux 上为 **在文件管理器中打开**）、**复制路径**、**从列表中移除**、**从磁盘彻底删除…**，以及（对于 Beutl 仓库）**删除远程仓库…**。**关闭项目** 会将项目从内存中卸载，同时保留在列表中。当在[编辑器设置](../settings/editor.md)中启用 **卸载空闲的项目** 时，Beutl 还会在一段时间不活动后自动保存并卸载后台项目。

## 在多个窗口中工作 {/* #windows */}

一个 Beutl 可以有多个窗口，每个窗口各有自己的项目，并排显示。

- **新建窗口**：**文件 > 新建窗口**（命令面板中也有）会在当前窗口旁边打开一个显示起始屏幕的窗口。它没有默认快捷键，可以在键位映射中为其指定。
- **在新窗口中打开**：右键单击侧边栏中的项目并选择 **在新窗口中打开**。如果项目已在另一个窗口中显示，则会将该窗口带到最前面。属于本窗口的项目会先在此处保存并关闭，然后在旁边的新窗口中打开。尚未克隆的仓库不显示此条目，起始屏幕也没有侧边栏。
- **再次启动 Beutl**：在 Beutl 运行时再次启动它，会在正在运行的 Beutl 中打开一个窗口，而不是启动第二个进程；启动时指定的 `.bep` 文件会在一个窗口中打开。这适用于相同的用户、Beutl 主文件夹和安装文件夹；开发版本或另一个 `BEUTL_HOME` 则保持为独立的进程。在 macOS 上，再次打开应用会激活正在运行的那个，但在终端中直接启动可执行文件会跳过这一点，并启动单独的进程。
- **关闭窗口**：**文件 > 关闭窗口** 会关闭使用它的窗口，关闭最后一个窗口会退出 Beutl，在 macOS 上也是如此。在 Windows 和 Linux 上它使用 `Alt + F4`，在 macOS 上没有默认快捷键。**退出** 会连同所有窗口一起退出，并在 macOS 上保留 `Cmd + Q`。在 preview.19 之前，`Alt + F4` 在 Windows 和 Linux 上属于 **退出**；您自己为 **退出** 指定的快捷键会被保留。当导出正在进行，并关闭多个窗口之一时，提示会显示为 **要停止导出并关闭窗口吗？**，并带有 **停止并关闭** 按钮。
- **在独立窗口中打开场景**：**场景 > 在独立窗口中打开**，或标题栏场景列表某一行上的按钮，会在主窗口旁边的独立窗口中显示同一项目的另一个场景，让您可以同时编辑两者。主窗口会回到它此前显示的场景，并且当它只剩最后一个场景时，该命令不可用。在场景列表中选择该场景、按 `Ctrl + Tab` 或点击指向该场景的链接，会将其窗口带到最前面。关闭该窗口会在主窗口中再次显示该场景，并保持相同的编辑器和撤销历史。将主窗口切换到另一个项目会隐藏这些场景窗口，切换回来则会再次显示；删除该场景或关闭项目会关闭窗口。该命令同样没有默认快捷键。
- **窗口会恢复**：Beutl 会在项目的视图状态（`.beutl` 文件夹）中记住哪些场景有窗口以及它们的位置，并在您打开项目时再次将其打开。发生崩溃后，恢复提示会为每个窗口的项目提供一个复选框，每个项目都会在各自的窗口中恢复；场景窗口会恢复为项目上次关闭时的状态，因为崩溃时不会保存它们。

## 源代码 {/* #source */}

- [`EditorHostFallback.axaml`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Views/EditorHostFallback.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Views/EditorHostFallback.axaml.cs)
- [`ProjectThumbnailService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/ProjectThumbnailService.cs)
- [`MainViewExtension.cs`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl/Services/PrimitiveImpls/MainViewExtension.cs) / [`WindowCommands.Menu.cs`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl/ViewModels/WindowCommands.Menu.cs) / [`Strings.resx`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl.Language/Strings.resx) （窗口）
- [`ProjectDiskDeletion.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl/Services/ProjectDiskDeletion.cs) / [`ProjectListViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/ProjectListViewModel.cs) （移除和删除已加载的项目）
- [`ProjectListView.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Views/ProjectListView.axaml) （侧边栏中的 **项目** 列表）
- [`MainViewModel.Menu.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/MainViewModel.Menu.cs) （**文件** 菜单）
- [`CreateNewProject.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Views/Dialogs/CreateNewProject.axaml) / [`CreateNewProjectViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/CreateNewProjectViewModel.cs)
- [`ProjectTemplateItem.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/ProjectTemplateItem.cs) / [`ProjectTemplateLibrary.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Services/ProjectTemplateLibrary.cs) （模板）
- [`BuiltInDockLayout.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/DockLayoutTab/BuiltInDockLayout.cs) （停靠布局）
- [`EditViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/EditViewModel.cs)
- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`ProjectDiskRename.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/ProjectDiskRename.cs) / [`SceneDiskRename.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/SceneDiskRename.cs) / [`WindowCommands.Menu.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/WindowCommands.Menu.cs) （重命名）
- [`ProjectListViewModel.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/ProjectListViewModel.cs) （侧边栏的宽度） / [`BuiltInDockLayout.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/DockLayoutTab/BuiltInDockLayout.cs) （布局和项目列表）
- [`EditorHostFallback.Repositories.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl/Views/EditorHostFallback.Repositories.cs) / [`RecentProjectItem.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/RecentProjectItem.cs) （起始屏幕上的 Beutl 仓库）
