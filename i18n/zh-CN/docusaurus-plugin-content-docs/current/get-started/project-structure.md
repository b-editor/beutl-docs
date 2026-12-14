---
title: 项目结构
description: 说明 Beutl 项目中生成的文件
sidebar_position: 3
---

创建名为 `MyProject` 的项目时，Beutl 会创建如下目录结构：

```text
MyProject/
├── MyProject.bep
└── MyProject/
    └── MyProject.scene
```

项目、场景和元素的数据均为 JSON。媒体和 Git 元数据则有各自的格式。

## `MyProject.bep` {/* #myprojectbep */}

项目文件记录项目中的场景。

## `MyProject.palettes.json` {/* #palettes-file */}

项目的[调色板](../reference/tool-tabs/element-property.md#picking-colors-and-palettes)，即通过 **保存到此项目** 保存的那些，保存在项目文件旁边的这个文件中，而不是项目文件内，因为项目文件只包含项目渲染所需的内容。Beutl 会在保存第一个此类调色板时创建该文件，并在最后一个调色板被删除时一并删除它。

## `MyProject.scene` {/* #myprojectscene */}

场景文件保存场景大小、帧率、采样率、[扬声器布局](./multichannel-audio.md)、时间信息、主音量以及时间轴上的元素。项目中的每个场景都有各自的帧率、采样率和扬声器布局。

## `*.belm` {/* #belm */}

每个元素文件保存其时间轴位置、时长、图层、名称，以及绘制、声音和效果的设置。

## `.beutl` {/* #beutl */}

Beutl 在此保存本地 UI 状态，包括停靠布局和编辑器视图状态，以及起始屏幕为项目显示的缩略图（位于 `.beutl/thumbnails`）。

项目关闭时，Beutl 会将当时选中的场景记录在 `.beutl/view-state/<项目文件名>.config` 中，下次打开项目时会定位到该场景。如果没有记录，或项目中已不存在该场景，则会打开项目的最后一个场景。该记录仅在项目关闭时写入，因此发生崩溃后，项目会打开到上一次正常关闭时的场景。

## Git 文件 {/* #git-files */}

启用[版本控制](../reference/tool-tabs/version-control.md)后，项目会使用标准的 Git 仓库。为项目创建的仓库带有 `.git` 目录；位于现有仓库内的项目可以使用其所在的外层仓库。

`.beutl` 中的本地 UI 状态不会纳入项目历史。有关记录和还原版本，请参阅[版本控制](../reference/tool-tabs/version-control.md)。

## 在 Beutl 之外更改的文件 {/* #changed-on-disk */}

在项目打开期间，Git、同步工具或 AI 代理自带的工具等其他程序可能会改写场景文件或元素文件。Beutl 会在项目重新显示时以及每次保存（包括自动保存）之前检查这种情况。

- 项目重新显示且场景没有未保存的编辑时，Beutl 会重新读取这些文件并给出提示。您可以将此操作作为一个步骤撤销。
- 当场景有未保存的编辑、文件无法读取，或更改涉及已锁定的元素时，**磁盘上已更改** 警告会提供 **重新读取** 和 **覆盖** 两个选项。如果保存会覆盖对方所做的更改，也会显示同样的警告来代替保存。

项目文件（`.bep`）及其场景列表不会被重新读取。

## 版本兼容性 {/* #version-compatibility */}

**在 2.0.0-preview.17 或更高版本中保存的项目需要 2.0.0-preview.17 或更高版本。** 如果您需要在 preview.16 或更早版本中打开项目，请在升级之前备份整个项目文件夹。

- **preview.20（最低版本：2.0.0-preview.17）**：最低版本没有变化，因此在 preview.20 中保存的项目仍可在 preview.17 中打开。preview.20 之前的版本会忽略[挤出](../reference/library/3d-objects/extrusion.md)的 **轮廓来源**，只会挤出形状和文本。
- **preview.18（最低版本：2.0.0-preview.17）**：最低版本没有变化，因此 preview.17 可以打开在 preview.18 中保存的项目。它会忽略[挤出](../reference/library/3d-objects/extrusion.md)新增的倒角和 2D 绘制设置，并且无法绘制[显示自身](../reference/library/references/scene-reference-video.md#referenced-scene-referencedscene)的场景。
- **preview.17（最低版本：2.0.0-preview.17）**：帧率、采样率和扬声器布局从项目级别移到了各个场景。提高了最低版本，是因为 preview.16 及更早版本会从项目文件中读取这些设置，否则会以 30 fps、44.1 kHz 和立体声播放所有场景。preview.17 打开旧项目时，没有自身设置的场景会继承项目的值，并在首次保存时更新项目文件的版本字段。
- **preview.16（最低版本：2.0.0-preview.15）**：拆分分量上的表达式现在可以引用 `Value` 和 `ValueAtTime`，而 preview.14 及更早版本在保存时会丢弃它们。请参阅[拆分分量](./keyframe.md#separate-components)。
- **preview.11 – preview.15（最低版本：2.0.0-preview.11）**：合并的属性行（如平移 X 和 Y）以新格式保存其表达式，旧版本在保存时会丢失这些表达式。项目、场景和元素文件会记录所需的最低版本，因此即使没有使用合并表达式，旧版本也会拒绝打开它们。请参阅[在一行中显示的值](./keyframe.md#joined-rows)。
- **preview.10**：[轮廓](../reference/library/filter-effects/stroke.md)效果的绘制顺序从 `Style` 移到了画笔的 **描边顺序**。已保存的 `Style` 值会在加载时转换，但旧版本会忽略新设置，并将描边绘制在内容之上。由于 **描边顺序** 无法添加动画，带动画的 `Style` 属性会使用其基础值加载。
- **preview.9**：时间轴和媒体的时间在内部以整数 flick 计数存储（旧的时间字符串会在加载时转换，而编辑器仍显示易读的时间）。从 preview.9 到 preview.16，帧率和采样率作为项目设置存储，小数帧率以有理数形式保留。

## 相关文档 {/* #related-documents */}

- [创建项目](./create-project.md)
- [版本控制](../reference/tool-tabs/version-control.md)
- [恢复损坏的元素](./edit-element.md#recovering-damaged-elements)

## 源代码 {/* #source */}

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
