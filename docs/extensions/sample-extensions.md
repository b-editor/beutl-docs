---
title: Sample Extensions
description: Introduction to sample extensions
---

When adapting external samples, check them against the preview.18 APIs in [EngineObject](engine-object.md), [drawing objects](implement-drawing-object.md), [effects](implement-effect.md), [editor integration](editor-integration.md), and [media providers](media-providers.md). Specifically, drawing and filter overrides belong on the nested `Resource`, tool tab titles belong to `IToolContext.Header`, commands use definitions with IDs and handlers, and `Load` receives an `IExtensionContext` for host services instead of singletons like `LibraryService.Current` or the static `DecoderRegistry`.

## [SugarShaker](https://github.com/b-editor/SugarShaker)
A collection of extensions that simplify common workflows in Beutl, such as adding fade-in and fade-out animations without keyframes.

Use this repository as a reference when developing effects.

**Fade In/Out**

![sugar-shaker-fade](https://github.com/indigo-san/SugarShaker/assets/66758394/eac847f1-9c17-4ab6-bb5a-cfc7ddd8e695)

**Wipe**

![sugar-shaker-wipe](https://github.com/indigo-san/SugarShaker/assets/66758394/ab8510bc-b03d-44ee-a71f-0a13209826d7)

## [ToolTabExtension](https://github.com/b-editor/Beutl.Sample.Extension/tree/main/Beutl.CustomTabSample)
A sample using ToolTabExtension to add a meter to the tool tab.

![sample-tab-tool](https://github.com/b-editor/beutl-docs/assets/66758394/81d153f3-64ef-4420-b65d-75ddf283fbfe)
