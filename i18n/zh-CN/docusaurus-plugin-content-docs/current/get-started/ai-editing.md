---
title: 使用 AI 代理编辑
description: 设置 AI 编码代理，并用自然语言编辑您的 Beutl 项目
sidebar_position: 8
---

Claude Code 和 Codex 等 **AI 编码代理** 可以直接编辑 Beutl 项目。只需用日常语言描述您的需求，例如“让标题淡入”或“给每个镜头加上暗角”，代理就会把这些编辑应用到您打开的项目中。更改会 **实时显示在预览和时间轴中**，每次编辑都会记录在撤销历史中，您可以随时还原任何内容。

## 前提条件 {/* #prerequisites */}

- 您的电脑上已安装 AI 编码代理（如 [Claude Code](https://code.claude.com/docs/) 或 Codex）。如果想在 Beutl 的“代理”选项卡中而不是终端里与其对话，请将其添加为[提供方](../advanced/ai-agents.md#providers)。
- 一个 Beutl 项目。如果还没有，请参阅[创建项目](./create-project.md)。

## 1. 安装集成 {/* #1-install-the-integration */}

1. 打开 **设置 → AI 代理**。
2. 选择您的 **代理**（支持 Claude Code、Codex、Cursor、Gemini CLI 等众多代理）。
3. 选择 **安装范围**：
   - **项目**：仅安装到单个项目文件夹中，适合试用。
   - **全局（用户配置文件）**：使集成在所有文件夹中都可用。
4. 保持勾选 **组件**（技能、子代理、MCP 服务器），然后单击 **安装**。

安装时会添加 Beutl 的编辑说明，并自动注册代理的 MCP 连接设置（通过写入配置文件或运行代理的注册命令）。如果无法自动注册或注册失败，请按照页面上显示的手动步骤操作。

如果您是从 preview.8 升级的，请重新安装集成。之前的 `beutl-live` 连接和令牌已被单一的 `beutl-agent` 服务器取代。Beutl 在覆盖之前会自动备份所有被修改过的技能或子代理文件。

## 2. 使用代理进行编辑 {/* #2-edit-with-the-agent */}

1. 在 Beutl 中打开您的项目。
2. 在项目文件夹中启动代理（内置的[终端选项卡](../reference/tool-tabs/terminal.md)会自动在项目文件夹中打开，使用 Claude Code 时运行 `claude` 即可）。
3. 描述您想要的编辑，例如：

```text
Add a dark blue background and a title that fades in over the first second.
```

代理会调用 `beutl-agent` 服务器的 `list_instances` 和 `list_scenes` 工具，找出正在运行的 Beutl 实例及其场景，然后在每次编辑调用中传入所选的 `instanceId` 和 `sceneId`。如果打开了多个项目或场景，请告诉代理要编辑哪一个。更改会实时更新到预览和时间轴中。

:::tip
在 **设置 → AI 代理** 中启用 **跟随 Live MCP 编辑（实验性）**，即可自动跟随代理的编辑，同步切换活动场景、播放头和属性编辑器。如果代理省略了 `instanceId`，编辑将以无界面方式作用于项目文件，而不会修改正在运行的编辑器。
:::

## 3. 检查结果 {/* #3-review-the-result */}

- 代理的每次编辑都会记录在 **撤销历史** 中，按 `Ctrl + Z`（macOS 上为 `Cmd + Z`）即可撤销不需要的更改。
- 虽然代理可以渲染静态画面和分镜来检查自己的工作，但在[导出](./encode.md)之前，请务必自己播放一遍场景。

## 了解更多 {/* #learn-more */}

- [使用 AI 代理编辑（进阶）](../advanced/ai-agents.md)：连接详情、无界面自动化以及完整的工具参考。

## 相关文档 {/* #related-documents */}

- [内置 AI 工作区](../reference/tool-tabs/ai-workspace.md)

## 源代码 {/* #source */}

- [`AiAgentSettingsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/SettingsPages/AiAgentSettingsPageViewModel.cs)
- [`LiveInstanceTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.AgentToolkit/Live/LiveInstanceTools.cs)
- [`AgentHostTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentHostTools.cs)
- [`AgentEditFollower.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentEditFollower.cs)
