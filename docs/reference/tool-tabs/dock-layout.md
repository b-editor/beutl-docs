---
title: "Dock layout"
description: "Save the current tab arrangement under a name and re-apply it to any scene."
sidebar_position: 18
---

# Dock layout

A tab that saves the **current arrangement of tool tabs** under a name so you can re-apply it later. Saved layouts are stored per user, not per scene, so a layout you save while editing one scene can be applied to any other scene in any project.

## Tab characteristics

- **Open by default**: No
- **Allow multiple instances**: No

## How to open

Open it from the menu bar via **View → Manage Dock Layouts**, or via **View → Tools → Dock layout**.

## Layout

- **Save the current layout (`+` button, top)**: Opens a name field prefilled with a suggested name and saves the current arrangement under it. Saving with the name of an existing layout overwrites it.
- **Reset Dock Layout (top)**: Restores the tab arrangement of the current scene to its initial state, the same as **View → Reset Dock Layout**.
- **Built-in**: The **Landscape**, **Portrait**, and **Agent** layouts that come with Beutl, the ones a [new project](../../get-started/create-project.md#dock-layouts) can start from. Each row has an **Apply Dock Layout** button. Built-in layouts cannot be renamed or removed.
- **Saved layouts**: One row per saved layout. Hover a row (or select it) to reveal the **Apply**, **Rename**, and **Remove** buttons.

## Apply a layout

Click the row's **Apply Dock Layout** button, or double-click the row. **View → Apply Dock Layout** lists the built-in layouts and then, under a separator, the saved ones, so you can switch without opening this tab. The command palette's **Apply Dock Layout** lists both too, with the built-in layouts marked **Built-in**.

Applying a layout replaces the tabs of the current editor: the tabs that were open are closed and the ones the layout names are opened fresh.

A layout also decides whether the [project list](../../get-started/create-project.md#project-list) is open. **Landscape** and **Portrait** close it, and **Agent** opens it. A saved layout records whether the project list was open when you saved it and puts it back that way; a layout saved before preview.18 leaves the project list as it is.

:::note
Only the arrangement is stored — which tabs are open, where they are docked, and how the panes are split. Per-tab state such as the selected element or a search box's contents belongs to the scene it was captured from and is not saved with the layout.
:::

## Storage

Saved layouts are written to `dock-layout-presets.json` in the Beutl home directory (`~/.beutl` by default), so they are shared by every project on the machine. With [settings sync](../../settings/settings-sync.md) on, the **Dock layouts** category carries them to your other computers.

## Default layout

A new scene starts from one of two default arrangements, chosen from the scene's frame size: a landscape layout, or a portrait-specific one when the frame is taller than it is wide.

## Source

- [`DockLayoutTabExtension.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor.Components/DockLayoutTab/DockLayoutTabExtension.cs)
- [`DockLayoutViewModel.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor.Components/DockLayoutTab/ViewModels/DockLayoutViewModel.cs)
- [`DockLayoutPresetService.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor.Components/DockLayoutTab/DockLayoutPresetService.cs)
- [`DockLayoutView.axaml`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor.Components/DockLayoutTab/Views/DockLayoutView.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor.Components/DockLayoutTab/Views/DockLayoutView.axaml.cs)
- [`WindowCommands.Menu.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/WindowCommands.Menu.cs) (**View → Apply Dock Layout**) / [`DockLayoutTabExtension.Commands.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/DockLayoutTab/DockLayoutTabExtension.Commands.cs) (command palette)
- [`BuiltInDockLayout.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/DockLayoutTab/BuiltInDockLayout.cs) / [`DockLayoutProjectList.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/DockLayoutTab/DockLayoutProjectList.cs) (the project list)
