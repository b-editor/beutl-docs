---
title: Types of Extensions You Can Develop
description: List of extension types that can be added to Beutl.
sidebar_position: 3
---

In Beutl, you can extend the editor with the following extension types:

<div style={{ overflowX: 'auto' }}>

| Type Name | Description |
| --- | --- |
| [DecodingExtension](media-providers.md#decoders) | Adds video/audio decoding and input file support |
| [ControllableEncodingExtension](media-providers.md) | Adds video/audio encoding and output file support |
| EditorExtension | Adds a UI for editing files |
| OutputExtension | Adds a kind of profile to the **Export** tab |
| [Extension](sample-extensions.md#sugarshaker) | Base class for extensions (override `Load(IExtensionContext)` to register features) |
| [ToolWindowExtension](editor-integration.md#commands) | Adds a tool window to the View menu (supports custom keyboard commands since preview.17) |
| [PropertyEditorExtension](editor-integration.md#property-editors) | Adds a UI for editing specific property types |
| [ToolTabExtension](sample-extensions.md#tooltabextension) | Adds tabs to the scene editor |
| [ThemeExtension](implement-theme.md) | Adds a theme to the picker in **Settings → View** |
| [ViewExtension](editor-integration.md#commands) | Registers commands with stable IDs and handlers |
| [McpToolExtension](editor-integration.md#mcp-tools) | Adds tools to the live MCP endpoint |
| [ElementSourceHandlerExtension](editor-integration.md#element-sources) | Creates timeline elements from custom source kinds |
| [BrowserDownloadExtension](editor-integration.md#browser-downloads) | Handles files downloaded from pages in the browser tab and the tab's **Download File…** command |
| ProxyExtension | Registers a media proxy-generator factory |
| TutorialExtension | Registers tutorials |

</div>

`ProjectItemExtension` has been removed. Extension classes must be marked with `[Export]`, be `public`, and provide a parameterless constructor. Make `Extension.Unload(IExtensionContext)` idempotent and safe after partial initialization, since Beutl also calls it to roll back a failed `Load`. Starting with preview.14, both methods receive an `IExtensionContext` whose `Services` property exposes host services; see [Services from the host](pitfalls.md#services-from-the-host).

## Source

- [`Extension.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/Extension.cs) and [`IExtensionContext.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/IExtensionContext.cs)
- [`BrowserDownloadExtension.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/BrowserDownloadExtension.cs)
- [`ProxyExtension.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/ProxyExtension.cs)
- [`TutorialExtension.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/TutorialExtension.cs)
- [`ViewExtension.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/ViewExtension.cs) and [`ToolWindowExtension.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/ToolWindowExtension.cs)
