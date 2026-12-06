---
title: Editing with AI Agents
description: Set up an AI coding agent and edit your Beutl project using natural language
sidebar_position: 8
---

**AI coding agents** such as Claude Code and Codex can edit Beutl projects directly. Describe what you want in plain language—for example, "make the title fade in" or "add a vignette to every shot"—and the agent applies those edits to your open project. Changes appear **live in the preview and timeline**, and every edit is recorded in the undo history so you can revert anything at any time.

## Prerequisites

- An AI coding agent installed on your computer (such as [Claude Code](https://code.claude.com/docs/) or Codex). To talk to it in Beutl's Agent tab instead of a terminal, add it as a [provider](../advanced/ai-agents.md#providers).
- A Beutl project. If you do not have one yet, see [Creating a Project](./create-project.md).

## 1. Install the integration

1. Open **Settings → AI Agents**.
2. Select your **Agent** (Claude Code, Codex, Cursor, Gemini CLI, and many others are supported).
3. Choose an **Install scope**:
   - **Project**: Installs into a single project folder—ideal for trying it out.
   - **Global (user profile)**: Makes the integration available across all folders.
4. Keep **Components** (Skills, Subagents, MCP server) checked and click **Install**.

Installation adds Beutl editing instructions and registers the agent's MCP connection settings automatically (by writing config files or running the agent's registration command). If automatic registration is unavailable or fails, follow the manual instructions shown on the page.

If you upgraded from preview.8, reinstall the integration. The previous `beutl-live` connection and token have been replaced by a single `beutl-agent` server. Beutl automatically backs up any modified skill or subagent files before overwriting them.

## 2. Edit with the agent

1. Open your project in Beutl.
2. Start your agent inside the project folder (the built-in [Terminal tab](../reference/tool-tabs/terminal.md) opens in the project folder automatically—for Claude Code, run `claude`).
3. Describe the edits you want, for example:

```text
Add a dark blue background and a title that fades in over the first second.
```

The agent calls the `beutl-agent` server's `list_instances` and `list_scenes` tools to discover running Beutl instances and their scenes, then passes the selected `instanceId` and `sceneId` with each edit call. If you have multiple projects or scenes open, tell the agent which one to edit. Changes update in real time in the preview and timeline.

:::tip
Enable **Follow live MCP edits (experimental)** in **Settings → AI Agents** to automatically follow the agent's edits across the active scene, playhead, and property editor. If the agent omits `instanceId`, the edit runs headlessly against project files instead of modifying the running editor.
:::

## 3. Review the result

- Every agent edit is recorded in the **undo history**—press `Ctrl + Z` (`Cmd + Z` on macOS) to undo any unwanted changes.
- Although agents can render stills and storyboards to inspect their work, always play back the scene yourself before [exporting](./encode.md).

## Learn more

- [Editing with AI Agents (advanced)](../advanced/ai-agents.md) — connection details, headless automation, and the full tool reference.

## Related documents

- [Built-in AI workspace](../reference/tool-tabs/ai-workspace.md)

## Source

- [`AiAgentSettingsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/SettingsPages/AiAgentSettingsPageViewModel.cs)
- [`LiveInstanceTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.AgentToolkit/Live/LiveInstanceTools.cs)
- [`AgentHostTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentHostTools.cs)
- [`AgentEditFollower.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentEditFollower.cs)
