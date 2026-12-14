---
title: 关键帧
description: 如何在 Beutl 中使用关键帧动画
sidebar_position: 6
---

在 Beutl 中，您可以使用关键帧和表达式为对象的属性制作动画。

本指南假定您已经熟悉关键帧的基本概念。

## 准备工作 {/* #preparation */}

要为属性启用动画：

1. 单击想要制作动画的属性旁边的 ︙（竖向省略号）。
2. 选择 **在内联视图中编辑动画** 或 **编辑动画**。
3. 动画随即启用，︙ 图标变为 ◇（菱形）。随时可以右键单击 ◇ 图标打开动画菜单。

<video controls muted playsInline title="" src="_images/6.keyframe/enable-animation.mp4" />

## 添加/删除关键帧 {/* #addingremoving-keyframes */}

要在当前帧添加关键帧，请单击 ◇ 图标，它会变为 ◆，表示此处存在关键帧。也可以将缓动从缓动列表拖放到属性上来添加关键帧。

再次单击 ◆ 图标即可删除该关键帧。

<video controls muted playsInline title="" src="_images/6.keyframe/edit-keyframe.mp4" />

## 跳转到关键帧 {/* #navigating-to-keyframes */}

当属性启用了动画时，关键帧图标旁边会出现导航按钮：

![启用动画的属性编辑器](_images/6.keyframe/property.png)

单击 `<` 或 `>` 可跳转到上一个或下一个关键帧。

## 缓动 {/* #easing */}

![库中可用的缓动预设](../reference/tool-tabs/_images/easings.png)

![图形编辑器中的关键帧和样条曲线](../reference/tool-tabs/_images/graph-editor.png)

通过 **编辑动画** 菜单打开动画编辑器，即可调整缓动曲线。要更改现有关键帧的缓动，请将缓动列表中的缓动拖放到该关键帧上。

默认缓动为样条缓动，您可以使用绿色圆形控制点来精细调整加速和减速。

缓动列表中还包含 **保持** 缓动，它会让值在下一个关键帧之前保持不变（阶梯式插值）。当您希望状态之间瞬间切换、没有中间过渡时，可以使用它。

<video controls muted playsInline title="" src="_images/6.keyframe/easing.mp4" />

:::tip
如果控制点与关键帧标记重叠而难以抓取，请在拖动时按住 `Alt` 来移动控制点。
:::

## 分别为各分量制作动画 {/* #separate-components */}

包含多个值的属性，例如位置的 X 和 Y 或颜色的各通道，默认共用同一组关键帧时间和缓动。若要让每个值拥有各自的动画：

1. 单击该属性上的 ︙。如果它已有动画，请改为右键单击 ◇。
2. 单击 __分离分量__。

此后每个分量都有自己的行，以及用于关键帧、缓动和表达式的菜单。现有的关键帧和缓动会保留。使用相对值的点和矩形会保留一个共用的单位选择器，即 **相对 (1 = 100%)** 或 **绝对 (px)**。

__取消分离分量__ 会保留当前时间的值，并删除各分量的关键帧和表达式。撤销可将它们恢复。

在[图形编辑器](../reference/tool-tabs/graph-editor.md#properties-with-multiple-components)中，属性计时器按钮左侧的开关具有相同的作用。

## 在一行中显示的值 {/* #joined-rows */}

某些属于一组的值是作为单独的属性存储的，例如平移的 X 和 Y，或形状的宽度和高度。属性面板会将它们显示在同一行，每个值各占一个输入框；内联视图和[图形编辑器](../reference/tool-tabs/graph-editor.md)则将它们显示为一条轨道或一行，每个值各占一个通道。每个属性仍保留各自的值、关键帧和表达式。

- 输入的值会写入其对应的属性，并遵循该属性的范围。
- 重置以及该行的关键帧命令（◇ 按钮、`<` 和 `>` 按钮，以及编辑或删除动画）会对所有值作为一个撤销步骤统一执行。
- 一行只接受一个能同时返回这些值的表达式，例如位置可用 `new Point(Sin(Time) * 100, 0)`，大小可用 `new Size(Sin(Time) * 100, 100)`。3D 旋转的三个值接受 `System.Numerics.Vector3`，例如 `new System.Numerics.Vector3((float)Sin(Time) * 100, 100, 100)`。
- 在该行的菜单中，**复制属性路径** 和 **复制 GetProperty 代码** 会打开一个子菜单，其中列出每个属性。

当这些值的关键帧时间、缓动或时钟不同，或者没有共用同一个表达式时，它们会分开显示：属性面板将它们列为普通的行，例如 **宽度** 和 **高度**，内联视图和图形编辑器则为每个值显示一条轨道或一行。当它们重新一致时，又会合并显示。您也可以在该行的菜单中选择 __分离分量__ 来分开显示；这只会改变视图，不占用撤销步骤。若要重新合并，请在任一行的菜单中选择 __取消分离分量__。当这些值的关键帧时间和缓动相同，并且共用同一个表达式或都没有表达式时，该选项可用，并且会保留每个值和关键帧。在节点图中，每个属性都保留各自的行和端口。

| 行 | 属性 | 对象 |
|-----|------------|---------|
| 位置 | X、Y | 平移、置换贴图的平移 |
| 缩放 XY | 缩放 X、缩放 Y | 缩放、置换贴图的缩放 |
| 倾斜 | 倾斜 X、倾斜 Y | 倾斜 |
| 旋转 | 旋转 X、旋转 Y、旋转 Z | 3D 旋转 |
| 中心 | 中心 X、中心 Y（以及中心 Z） | 3D 旋转、置换贴图的缩放和旋转 |
| 大小 | 宽度、高度 | 矩形、椭圆、圆角矩形、它们的几何图形、音频可视化、平面 |
| 发射器大小 | 发射器宽度、发射器高度 | 粒子发射器 |
| 渲染大小 | 渲染宽度、渲染高度 | 3D 场景 |
| 纹理大小 | 纹理宽度、纹理高度 | 可绘制纹理 |
| 半径 | 半径 X、半径 Y | 膨胀、腐蚀 |
| 强度 | 强度 X、强度 Y | 抖动 |
| 基础频率 | 基础频率 X、基础频率 Y | 柏林噪声画笔 |

合并表达式会保存为一种新的表达式类型，因此 2.0.0-preview.11 保存的项目无法在更早的版本中打开。请参阅[版本兼容性](./project-structure.md#version-compatibility)。

## 删除动画 {/* #deleting-animation */}
要删除所有关键帧并禁用动画，请右键单击 ◇ 图标，然后在菜单中单击 __删除动画__。

在复杂的场景中，删除不再使用的动画可以提高渲染速度。

## 表达式 {/* #expressions */}

表达式用一行 C# 来计算属性的值，例如 `Sin(Time) * 100`。设置方法如下：

1. 单击该属性上的 ︙。如果它有动画，请改为右键单击 ◇。
2. 单击 __编辑表达式…__，输入表达式，然后按 ✓ 或 `Ctrl + Enter`（macOS 上为 `Cmd + Enter`）确认。

在没有关键帧的属性上，︙ 随后会变成 fx 图标；单击它可再次编辑表达式。确认一个空表达式会将其移除，效果与菜单中的 __删除表达式__ 相同。

编辑器的 **帮助** 选项卡列出了表达式可以使用的内容。其中包括：

| 名称 | 含义 |
|------|---------|
| `Value` | 不含表达式的属性值：即其关键帧在当前时间的值，没有关键帧时为其设定值 |
| `ValueAtTime(time)` | 同上，但取自另一时间 |
| `Time`、`Start`、`Duration` | 自元素起点起的时间、元素的起点以及元素的长度，单位均为秒 |
| `Progress` | 当前时间在元素中进行到的程度，范围为 `0` 到 `1` |
| `GetProperty<T>(path)`、`GetProperty<T>(path, time)` | 另一个属性在当前或另一时间的值。属性菜单中的 __复制 GetProperty 代码__ 会复制对应的调用。 |
| `Wiggle(frequency, amplitude, octaves = 1, seed = null)` | 平滑的随机偏移 |
| `WiggleValue(frequency, amplitude, octaves = 1, seed = null)` | 在 `Value` 的每个分量上都加上平滑随机偏移 |
| `LoopOut(mode = LoopMode.Cycle, keyframes = 0)`、`LoopIn(mode = LoopMode.Cycle, keyframes = 0)` | 在最后一个关键帧之后或第一个关键帧之前重复关键帧。请参阅[循环关键帧](#looping-keyframes)。 |

时间与 `Time` 一样，以自元素起点起的秒数表示。`Value + 10` 会让动画整体增加 10，`ValueAtTime(Time - 0.5)` 则让属性自身的动画延后半秒。

要在不手写调用的情况下将一个属性链接到另一个属性，请在其菜单中选择 __链接到其他属性__，然后单击要链接的属性（也可以在其他元素上）。只能选择值类型相同的属性，按 `Esc` 可取消。Beutl 会将表达式设置为相应的 `GetProperty` 调用；__删除表达式__ 会移除该链接。该项仅在编辑单个元素时出现。

`Wiggle` 每秒大约变化 `frequency` 次，并且在正负 `amplitude` 范围内波动，因此 `Value + Wiggle(2, 10)` 会让值在其动画周围最多抖动 10。`octaves` 越多（最多 16），细节越细腻。每个属性的抖动方式各不相同，并且在预览和导出中的抖动方式一致。若要让多个属性一起抖动，请给它们相同的 `seed`。

`Wiggle` 只给出一个数值，且参数相同的调用得到的结果相同，因此将它同时加到 X 和 Y 上只会让位置沿对角线移动。`WiggleValue(frequency, amplitude, octaves = 1, seed = null)` 会返回在 `Value` 的每个分量上各加一个独立偏移的结果，因此在位置上使用 `WiggleValue(2, 40)` 时，X 和 Y 会各自独立移动，幅度最大为 40。它适用于数值以及由数值构成的值，例如位置、大小、矩形和颜色；对其他类型的值，表达式会因错误而停止。颜色会让其红、绿、蓝在 0 到 255 的范围内最多波动 `amplitude`，并保持其不透明度。对单个数值，`WiggleValue(2, 10)` 的结果与 `Value + Wiggle(2, 10)` 相同。

在合并了多个值的行中，`Value` 会把它们作为一个整体，例如位置对应一个 `Point`，因此 `Value + new Point(10, 0)` 会让带动画的位置向右移动 10 像素。

### 关键帧与表达式并用 {/* #keyframes-and-expressions */}

一个属性可以同时拥有关键帧和表达式。为已有表达式的属性添加关键帧时，表达式会保留，第一个关键帧会取其下方的值，因此屏幕上不会有任何变化。设置表达式时，关键帧也会保留。由表达式决定最终的值；在表达式中写入 `Value` 即可基于关键帧进行构建。

此时属性的按钮会显示带有小 fx 徽标的 ◇，其工具提示会说明两者均已设置。单击它仍然会在播放头处添加或删除关键帧，右键单击则会打开菜单。在[图形编辑器](../reference/tool-tabs/graph-editor.md)中，属性树也会用 fx 标记带有表达式的属性。

### 循环关键帧 {/* #looping-keyframes */}

`LoopOut` 会在最后一个关键帧之后重复属性的关键帧，`LoopIn` 则在第一个关键帧之前重复，因此只需少量关键帧就能让动作贯穿整个元素。请将其中之一设置为带有关键帧的属性的表达式：

- `LoopOut(mode = LoopMode.Cycle, keyframes = 0)`
- `LoopIn(mode = LoopMode.Cycle, keyframes = 0)`

`LoopOut` 在最后一个关键帧之前返回 `Value`，`LoopIn` 从第一个关键帧开始返回 `Value`，因此关键帧会按原样播放。`mode` 决定动画在此之外如何继续：

- `LoopMode.Cycle`：反复播放关键帧。
- `LoopMode.PingPong`：交替地倒放和正放。
- `LoopMode.Offset`：再次播放，每次都从上一次结束的位置开始，因此变化会累加。
- `LoopMode.Continue`：以动画在最后一个关键帧（`LoopIn` 则是第一个关键帧）处的速度和方向继续运动。如果动画在那里缓动至停止，值就保持不变。

`keyframes` 将循环限制在这么多个关键帧时间之内，`LoopOut` 从末尾算起，`LoopIn` 从开头算起；`0` 表示全部使用。当各分量分别设置动画，或某一行合并了多个值时，它们所有的关键帧时间会一起计算。如果关键帧时间少于两个，这两个函数都会返回 `Value`。

例如：

- `LoopOut()` 会重复整个动画，直到元素结束。
- `LoopOut(LoopMode.PingPong)` 会在第一个和最后一个关键帧之间来回摆动。
- 对从 `0` 到 `90` 设置关键帧的旋转使用 `LoopOut(LoopMode.Offset)`，每次都会再多转 90 度，持续转动。
- `LoopOut(LoopMode.Cycle, 2)` 会先播放一遍前面的关键帧，然后只重复最后两个。
- `LoopIn(LoopMode.Continue)` 会让动作在第一个关键帧之前以其起始速度继续。

`Offset` 和 `Continue` 会把值累加起来，因此适用于数值以及由数值构成的值，例如位置、大小和颜色。对开关等其他类型的值，表达式会因错误而停止，属性会显示不含表达式的值。`Cycle` 和 `PingPong` 适用于所有类型的值。

### 在表达式之下进行编辑 {/* #editing-under-an-expression */}

当属性带有表达式时，其字段会显示表达式的结果，您仍然可以编辑表达式之下的值：

- 您输入或选取的值会替换表达式之下的值：即播放头处的关键帧；在关键帧之间则是下一个关键帧；没有关键帧时则是设定值。在关键帧之间时，字段会显示被编辑的那个关键帧处的结果。
- 在点、大小或矩形的某个输入框，或颜色轮的 R、G、B 输入框之一中输入时，只会更改表达式之下的值的那个分量。其他分量保持各自的值。
- 拖动输入框会让表达式之下的值按拖动的量移动。例如在 `100` 之上使用 `Value + 50`，字段显示 `150`，将其拖到 `160` 会使值变为 `110`。
- 单击进入输入框开始输入时，它显示的是表达式之下的值，离开后又会显示结果。

这适用于数字、点、大小和矩形的输入框、[颜色分级](../reference/tool-tabs/color-grading.md)选项卡的颜色和颜色轮、开关、选项、时间、字体和缓动。会更改对象的编辑器（如画笔、笔、变换和列表）以及文本字段，在设置了表达式时保持禁用。

## 源代码 {/* #source */}

- [`ComponentAnimations.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Animation/ComponentAnimations.cs)
- [`PropertyEditorMenu.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml)
- [`CombinedEditorAttribute.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Core/CombinedEditorAttribute.cs) / [`PropertyPair.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Editor.Components/PropertyEditors/ViewModels/PropertyPair.cs)
- [`ComponentExpression.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Engine/Engine/Expressions/ComponentExpression.cs)
- [`ExpressionGlobals.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals.cs) / [`ExpressionGlobals{T}.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals%7BT%7D.cs) / [`WiggleNoise.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/WiggleNoise.cs)
- [`ExpressionGlobals{T}.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals%7BT%7D.cs) / [`LoopMode.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Engine/LoopMode.cs) / [`KeyFrameContinuation.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Animation/KeyFrameContinuation.cs) / [`ComponentAnimations.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Animation/ComponentAnimations.cs) （`LoopOut`、`LoopIn` 和 `WiggleValue`）
- [`VectorValues.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/PropertyEditors/VectorValues.cs) / [`GradingColorComponentsEditor.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/PropertyEditors/GradingColorComponentsEditor.cs) （在表达式之下编辑单个分量）
- [`PropertyEditorMenu.axaml.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml.cs) / [`ExpressionEditorFlyout.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/PropertyEditors/Views/ExpressionEditorFlyout.cs) / [`PropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel.cs)
- [`Strings.resx`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Language/Strings.resx)
