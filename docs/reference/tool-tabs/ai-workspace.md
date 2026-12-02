---
title: "AI"
description: "Generate and edit images and videos, create subtitles, and manage AI jobs."
sidebar_position: 21
---

# AI

The AI workspace provides paid generation and editing tools inside Beutl. Available models, input types, and options depend on the selected task and model.

## Tab characteristics

- **Open by default**: No
- **Allow multiple instances**: Yes (each tab keeps its own work)

## How to open

Open **View → Tools → AI**. While a scene is open, you can also run an AI command from the [command palette](./timeline.md#command-palette): **AI image generation**, **AI image editing**, **AI video generation**, **Video editing**, **AI subtitles**, or **AI jobs** opens the workspace on that section. The menu bar no longer has an **AI** menu.

Sign in to your Beutl account. If your account cannot use AI, the workspace offers Pro-plan guidance. The plan button opens account management in your browser; returning to Beutl refreshes the account information.

A request stays with the account that started it. If you sign out or switch to another account while it runs, Beutl stops working on it and adds none of its results. Sign back in to the account that started it to recover an unfinished request.

## Sections

| Section | Purpose |
|---------|---------|
| Image generation | Generate an image from a prompt |
| Image editing | Remove a background or object, upscale, restyle from a reference image, or outpaint |
| Video generation | Generate video with references supported by the model |
| Video editing | Edit or extend a video, or apply motion using a video and a person/character image |
| Subtitles | Generate subtitles using a selected subtitle template |
| Jobs | Follow AI requests and their results |

Video generation can use the current scene frame or first/last-frame inputs where supported. General references may include images, videos, or audio; supported combinations are shown for the selected model. Editing an existing video uses its duration rather than a separate duration choice.

You can drag local files onto the corresponding input area: reference images, a source image or video, first/last frames, a character image, supported video-generation references, or subtitle imports. The active task and model determine which file types and how many references are accepted.

Subtitles take a **Text template**: the default look, or a saved template that holds text, whether of a TextBlock, an element, or several elements. Its formatting, effects, animation, and placement apply to every subtitle; see [Subtitle files](./timeline.md#subtitle-files) for how the elements of a template fit each cue. **Import captions** reads SRT, WebVTT, and ASS/SSA files, including UTF-16 files with a byte order mark and files in the system's legacy code page.

Image editing results offer **Add to scene** and **Save to file** actions. Review the result before adding it to your project.

## Related documents

- [Node Graph](./node-graph.md#ai-generation-nodes) — Connect AI generation steps in a graph
- [Editing with AI Agents](../../get-started/ai-editing.md) — Connect an external coding agent through MCP

## Source

- [`MainViewExtension.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Services/PrimitiveImpls/MainViewExtension.cs) (the AI commands in the command palette)
- [`AiWorkspaceTabExtension.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/AiWorkspaceTab/AiWorkspaceTabExtension.cs)
- [`AiWorkspaceViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/AiWorkspaceTab/ViewModels/AiWorkspaceViewModel.cs)
- [`AiPlanCoordinator.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/AiWorkspaceTab/Services/AiPlanCoordinator.cs)
- [`AiVideoEditingViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/AiWorkspaceTab/ViewModels/AiVideoEditingViewModel.cs)
- [`AiFileDrop.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/AiWorkspaceTab/Views/AiFileDrop.cs)
- [`ElementCaptionTemplateAdapter.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Editor/Services/Captions/ElementCaptionTemplateAdapter.cs)
- [`AiAccountJobScope.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/AiWorkspaceTab/Services/AiAccountJobScope.cs) / [`AiRecoveryState.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/AiWorkspaceTab/ViewModels/AiRecoveryState.cs) (requests and account changes)
