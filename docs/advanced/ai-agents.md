---
title: Editing with AI Agents
description: Let AI coding agents edit Beutl projects through MCP
sidebar_position: 6
---

# Editing with AI Agents

Beutl supports project editing by **AI coding agents** (Claude Code, Codex, Cursor, Gemini CLI, GitHub Copilot, and many others) through the **Model Context Protocol (MCP)**. An agent reads the scene as a declarative document, applies JSON Merge Patches through Beutl's undo history, and can render stills or storyboards to check the result.

Beutl installs one **`beutl-agent` MCP server** for both live editing and headless file editing. It communicates over stdio; each call chooses its target.

## Setting up from the app

Open **Settings → AI Agents**.

1. Choose the **Agent** and **Install scope**: **Project** or **Global (user profile)**. For a project installation, select the **Project folder**.
2. Under **Components**, select **Skills**, **Subagents** (where supported), and **MCP server**.
3. Press **Install**. Beutl writes the configuration or registers the server through the agent's CLI. If automatic registration is unavailable or fails, follow the instructions shown on the page.

The MCP executable ships with Beutl. If it cannot be found, reinstall Beutl or specify an existing server under **Advanced → Command** and **Arguments (one per line)**. The generated configuration sets `BEUTL_HOME` to Beutl's profile directory so the server can discover the editors in that profile. You do not need to copy a live URL or bearer token into the agent configuration.

:::note[Upgrading an older integration]

Reinstall the integration after updating Beutl. This replaces the split setup with `beutl-agent` and removes the separate `beutl-live` entry and its token. Edited skill and subagent files are backed up as `.bak` files before replacement. If a JSON configuration contains comments, Beutl leaves it unchanged and shows the entry to add and obsolete entries to remove manually.

:::

## Providers for the Agent tab {/* #providers */}

The Agent tab runs a coding agent CLI installed on your computer, and the CLI keeps its own sign-in. **Providers** in **Settings → AI Agents** lists the ones it can use:

- **Claude Code** and **Codex** are found where they are installed. Each row shows the version and path of the CLI it found, and whether it is **Installed**. A Claude Code older than Beutl supports shows **Update required**.
- Gemini CLI, Antigravity, GitHub Copilot CLI, Cursor, OpenCode, Qwen Code, Cline, Kimi Code CLI, and Mistral Vibe are presets: press **Add** on a row to use it.
- **Add provider** lists the presets whose CLI was not found, each with the command that installs it and a **Copy install command** button. **Add by command** below them adds any other agent that speaks the Agent Client Protocol (ACP), by its **ID**, **Display name**, **Command**, and **Arguments**.
- The **⋯** menu of Claude Code and Codex offers **Choose executable…**, and **Use the detected executable** once you have chosen one. The menu of an added provider offers **Remove**. **Re-check** looks for the CLIs again.

Each provider shows its own mark here and in the Agent tab. The tab's model picker also lists, dimmed, presets whose CLI is installed but not added; choosing one, or **Set up providers**, opens this page. The tab remembers the models each provider reported last, so their names and reasoning levels show as soon as it opens, and asks the provider again when you open the model picker.

## Editing a running editor

1. Call `list_instances` and identify the desired editor by its process ID, project, and active scene.
2. Pass its `instanceId` to `list_scenes` and choose a returned `sceneId`.
3. Include `instanceId` on every subsequent live call, including job polling. Include `sceneId` on scene reads, edits, history operations, and renders. Catalog queries and job polling do not need `sceneId`.

There is no attach step or shared selected scene. Scene calls normally preserve the visible editor selection. Enable **Follow live MCP edits (experimental)** in **Settings → AI Agents** to follow edits and still renders in the scene tab, selection, playhead, and property editor. Follow mode does not move into a project kept in the background.

Live tools reach the scenes of every project loaded in a window, not only the one on screen, and `list_scenes` lists them with each scene's project path. `open_project` and `create_project` show the project only while the window shows none; otherwise they load it in the background and leave your view as it is. A call from an Agent tab thread that has no `sceneId`, such as AI generation or opening a browser tab, works in the thread's own project.

After an agent or another program writes a loaded scene's files, `reload_from_disk` reads them again as one undoable edit.

If an instance becomes unavailable, rediscover it with `list_instances`. Omitting `instanceId` switches to headless file editing; it does not select the active editor.

## Editing files headlessly

Without `instanceId`, the same server uses a file-backed session. Start with `open_project` or `create_project`; these sessions do not use `sceneId`. Call `save_project` after successful edits.

File paths passed to tools must be **absolute**, including project, input media, and output paths. The old `BEUTL_WORKSPACE` setting is no longer used; there is no workspace root that supplies a base for relative paths.

Characters that the selected font lacks render with Beutl's bundled fallback fonts and color emoji, as in the app, so `render_still` and `export_video` show them as the editor does. The server orders the fallback fonts by the system's language, where the app follows its own language setting.

For manual registration, a typical JSON entry is:

```json
{
  "mcpServers": {
    "beutl-agent": {
      "type": "stdio",
      "command": "/absolute/path/to/Beutl.AgentToolkit.Mcp",
      "env": { "BEUTL_HOME": "/absolute/path/to/beutl-profile" }
    }
  }
}
```

Use the executable and profile paths from your installation (`Beutl.AgentToolkit.Mcp.exe` on Windows). Configuration formats vary by agent; installation from **Settings → AI Agents** selects the appropriate format.

## Available tools (overview)

Call `get_started` first. The tool returns a compact usage guide.

| Group | Tools |
|-------|-------|
| Live discovery | `list_instances`, `list_scenes` |
| Session | `open_project`, `create_project`, `add_scene`, `remove_scene`, `save_project`, `reload_from_disk`, `read_operation_status` |
| Query / schema | `get_started`, `get_schema`, `read_document_summary`, `read_document`, `list_examples`, `get_examples`, `list_fonts`, `list_effects`, `list_effect_recipes`, `get_effect_recipe`, `list_compositions`, `get_composition`, `render_composition_patch`, `validate_shader`, `measure_object_bounds`, `read_scene3d` |
| Edit | `apply_edit`, `duplicate_object`, `plan_composition`, `apply_composition` |
| Timeline edits | `split_elements`, `slip_elements`, `ripple_delete`, `ripple_trim`, `roll_elements`, `slide_elements`, `close_gap`, `find_gaps`, `close_all_gaps`, `duplicate_elements`, `split_on_silence` |
| Markers | `list_markers`, `add_marker`, `edit_marker`, `remove_marker` |
| Templates | `list_templates`, `save_object_template`, `apply_object_template`, `list_element_templates`, `save_element_template`, `add_element_from_template` |
| Node graphs | `get_node_graph_guide`, `list_node_types`, `read_node_graph`, `edit_node_graph` |
| History | `undo`, `redo`, `read_history` |
| Render / inspection | `render_still`, `render_storyboard`, `measure_frame_differences`, `check_scene`, `analyze_audio_rhythm`, `measure_audio_loudness`, `export_video`, `read_render_job`, `cancel_render_job` |
| Media and assets | `scan_missing_media`, `relink_missing_media`, `inspect_project_assets`, `organize_project_assets` |
| Subtitles | `import_subtitles`, `list_subtitles`, `export_subtitles` |
| Version control | `read_version_control_status`, `read_version_control_history`, `commit_project` |
| Proxies (running editor) | `generate_proxies`, `read_proxy_status`, `remove_proxies` |
| AI generation (running editor) | `list_ai_models`, `generate_image`, `edit_image`, `generate_video`, `edit_video`, `transcribe_audio`, `list_ai_jobs`, `read_ai_job`, `cancel_ai_job` |
| Browser tab (running editor) | `list_browser_tabs`, `open_browser_tab`, `close_browser_tab`, `browser_navigate`, `browser_read_page`, `browser_find`, `browser_click`, `browser_hover`, `browser_type`, `browser_press_key`, `browser_scroll`, `browser_fill_form`, `browser_wait_for`, `browser_handle_dialog`, `browser_console_messages`, `browser_evaluate`, `browser_screenshot`, `browser_network_requests`, `browser_download`, `browser_upload_file` |
| Extensions (running editor) | `search_extensions`, `list_store_extensions`, `install_extension`, `list_installed_extensions` |
| Store publishing (running editor) | `publish_extension`, `list_store_projects`, `read_store_project`, `update_store_project`, `update_store_release`, `delete_store_release`, `delete_store_project` |
| Feedback | `send_feedback` |

AI generation uses the account signed in to the running Beutl app and its AI credits, and each call is a paid request. Generated media is saved next to the target scene and can be placed with `apply_edit`. After a timeout, poll the existing job with `read_ai_job` or locate it with `list_ai_jobs` instead of repeating the generation request. Loaded extensions can also contribute tools.

The Store publishing tools act with the account signed in to Beutl and **do not ask for your approval**. An agent can publish a release, creating a hidden Store project first when there is none, and can edit, make public, hide, or delete your Store projects and releases. Deletion takes effect at once. The version of a deleted release cannot be published to that project again, and the package ID of a deleted project that was ever published stays reserved. Beutl shows a notification for each change. See [Publishing packages](../extensions/publish.md).

The marker tools read and leave notes on the scene's timeline, at a point of the preview frame, on an element, or on a property of an object inside an element. `measure_audio_loudness` measures the loudness (BS.1770), loudness range, sample and true peaks, clipping, and silence of the scene's mix or of a media file, and reports numbers only, with no pass or fail. `export_video` reports the integrated loudness and true peak of the file it wrote. `read_scene3d` describes the 3D scenes in the scene, with their cameras, lights, objects, materials, and bounds, without a GPU.

`check_scene` sweeps a scene, or a time window of it, and reports objective findings without a score or a pass or fail verdict. Each finding carries a code, the time range, and the measured value beside its reference, plus the element or object ID for findings about one element or object (scene-wide findings such as `first_frame_empty`, `blank_span`, and `static_stretch` have none). It covers six categories, which `checks` can narrow: `text_bounds` (text outside the frame or outside the title-safe area, which is 90% of the frame by default), `text_overlap`, `reading_time` (text visible for less time than its length needs), `blank_frames`, `static_stretches` (an unchanged stretch of at least 3 seconds by default), and `audio` (missing or unreadable audio, and silent clips). `ignoreIds` lists element or object IDs (GUIDs) that are intended, such as an overlap or off-frame text on purpose.

An export that an agent starts with `export_video` in a running editor appears with your own exports in the title bar and can be stopped there, as described in [Export](../reference/tool-tabs/output.md#title-bar).

`send_feedback` lets an agent report a defect, a missing capability, or confusing behavior in Beutl to its developers, on its own judgment. The report carries the title and message the agent writes, the Beutl version and OS, an ID of the Beutl session when there is one, and, when given, a tool name and an error code. The tool tells the agent to leave project content, file paths, media names, prompts, and account details out of what it writes, but the text is sent as written. The agent goes on with its work whether or not the report is sent.

`apply_edit` accepts either a complete `desired` document or a partial `patch` (not both). For targeted edits, send a JSON Merge Patch in `patch` along with the `schemaVersion` returned by `get_schema`. A full `desired` document replaces the whole state, so omitting child arrays can delete existing content.

The node graph tools create and edit [node graphs](../reference/tool-tabs/node-graph.md) without C#, including multi-pass GLSL GPU passes with custom inputs and intermediate images. Graphs created this way behave like standard Node Graph effects or drawables:

- `get_node_graph_guide` returns rules and examples; `list_node_types` lists available node types and their members.
- `read_node_graph` reads a graph's nodes, values, keyframes, connections, and diagnostics (such as shader compiler messages), or lists all graphs in the scene when no graph is specified.
- `edit_node_graph` applies `add`, `update`, `remove`, `connect`, and `disconnect` operations in order as a single undo step (`validateOnly` checks them without applying). If an edit fails to apply or introduces a new error (such as GLSL that fails to compile), nothing is applied and the scene and its history remain unchanged.
- `render_still`, `render_storyboard`, and `export_video` report any node failures during frame rendering in their warnings. Storyboards and video exports report each failure once, regardless of how many shots or frames it affects.

### The browser tab {/* #browser-tab */}

The browser tools open, read, and act on the [Browser](../reference/tool-tabs/web-browser.md) tabs of a running editor, so an agent can find media on the web and save it with `browser_download` into the project's `resources/downloads` folder. The tab shares your sign-ins, so it asks you the first time an agent uses it, and again before it gives a page files from outside the project's `resources` folder. See [Agents in the browser](../reference/tool-tabs/web-browser.md#agents).

## Edit and inspect

1. Call `get_started` to understand the session, then inspect its current state with `read_document_summary` or a targeted `get_schema` query.
2. Apply a patch and inspect the operation and validation results. Warnings are advisory.
3. Use `render_still` or `render_storyboard` to inspect the rendered result. Check that the appearance and motion match what you asked for before proceeding.
4. In a file-backed session, call `save_project` after major successful edits and final revisions. This tool does not save live-editor sessions; use the editor's auto-save or Beutl's save action there.

`undo` and `redo` reverse and replay edits through history. Live sessions share the user's history, so inspect `read_history` and its `nextUndo` before undoing. Save a file-backed session again after undoing.

## Source

- [`AgentToolkitMcpServer.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.AgentToolkit/AgentToolkitMcpServer.cs)
- [`LiveInstanceTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.AgentToolkit/Live/LiveInstanceTools.cs)
- [`AgentHostTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentHostTools.cs)
- [`AiAgentSettingsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/SettingsPages/AiAgentSettingsPageViewModel.cs)
- [`AgentToolkitInstallModels.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.AgentToolkit/Installation/AgentToolkitInstallModels.cs)
- [`ToolPaths.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.AgentToolkit/Common/ToolPaths.cs)
- [`RenderTools.CheckScene.cs`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl.AgentToolkit/Tools/RenderTools.CheckScene.cs) (`check_scene`)
- [`AgentHostAiTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentHostAiTools.cs)
- [`AgentEditFollower.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentEditFollower.cs)
- [`NodeGraphTools.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.AgentToolkit/Tools/NodeGraphTools.cs) / [`StillRenderer.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.AgentToolkit/Rendering/StillRenderer.cs)
- [`BundledFontRegistration.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.AgentToolkit/Rendering/BundledFontRegistration.cs)
- [`AgentProviders.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Agents/AgentProviders.cs) / [`AiAgentSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Pages/SettingsPages/AiAgentSettingsPage.axaml) (providers)
- [`mcp-tool-coverage.md`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/docs/agents/mcp-tool-coverage.md) (every built-in tool) / [`BrowserTools.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.AgentToolkit/Browser/BrowserTools.cs) / [`FeedbackTools.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.AgentToolkit/Tools/FeedbackTools.cs)
- [`RenderTools.Storyboard.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.AgentToolkit/Tools/RenderTools.Storyboard.cs) / [`VideoExporter.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.AgentToolkit/Rendering/VideoExporter.cs) (node failures in storyboards and exports)
- [`mcp-tool-coverage.md`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/docs/agents/mcp-tool-coverage.md) (background projects, `reload_from_disk`, Store tools)
