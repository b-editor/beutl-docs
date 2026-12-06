---
title: Creating a Project
description: How to create and manage projects in Beutl
sidebar_position: 2
---

To create a project, select **File > Create New > Project…** from the menu bar, or click **Create new project** on the start screen.

![Menu Create New Project](_images/2.create-project/menu.png)

![Start Screen Create New Project](_images/2.create-project/start.png)

The **Create new project** dialog displays [templates](#templates) on the left, and the project's name, location, format, and [dock layout](#dock-layouts) on the right.

![Project Name and Location](_images/2.create-project/name-location.png)

1. Select a template to prefill the size, frame rate, sample rate, and audio channels.
2. Enter a **Name** and **Location** for the project. The preview line underneath shows the folder path that will be created.
3. Adjust **Size**, **Frame rate**, **Sample rate**, or **Audio channels** as needed. Use the button next to the size fields to swap width and height.
4. Choose a **Dock layout**.
5. Click **[Create New]** to create the project.

![Settings](_images/2.create-project/options.png)

These settings apply to the project's initial scene. Each scene maintains its own frame rate, sample rate, and audio channels, which you can change later in [Scene settings](../reference/tool-tabs/scene-settings.md). The sample rate controls both preview audio and the default setting for new exports. For frame rate, you can pick a preset or enter a positive integer or fraction (such as `30000/1001`).

**Audio channels** defines the scene's speaker layout: **Mono**, **Stereo**, **5.1 surround**, or **7.1 surround**. See [Multichannel Audio](./multichannel-audio.md).

If Git is installed, check **Track history with Git** at the bottom of the dialog to initialize version control upon project creation. See [Version Control](../reference/tool-tabs/version-control.md).

## Templates {/* #templates */}

**Built-in** lists the templates included with Beutl. All built-in templates default to 44100 Hz and **Stereo**.

| Template | Size | Frame rate |
|----------|------|------------|
| Landscape Full HD | 1920 × 1080 | 30 |
| Vertical short | 1080 × 1920 | 30 |
| Square | 1080 × 1080 | 30 |
| 4K UHD | 3840 × 2160 | 30 |
| Gameplay 60 fps | 1920 × 1080 | 60 |
| Cinema 21:9 | 2560 × 1080 | 24 |

By default, the dialog selects the template you used last (or **Landscape Full HD** on first use). Use the **Search** box to filter templates containing all entered keywords; matching ignores letter case, full-width/half-width variants, and hiragana/katakana differences.

**My templates** lists your custom templates. To save a project as a template, open it and select **File > Save as Template**. Beutl saves a `.beutl` package named after the project in the `project-templates` directory inside Beutl's home folder (`~/.beutl` by default). Creating a project from a custom template duplicates that project under the new name, so its size, frame rate, sample rate, and audio channels are displayed as read-only.

Click the **⋯** button on any custom template to rename it, reveal it in your file manager, or delete it. Deleting a template removes it from the list immediately, and you can restore it with **Undo** until you close the dialog or rename/delete another template (at which point the file is permanently removed).

## Dock layouts {/* #dock-layouts */}

**Dock layout** determines how editor tabs are arranged when the new project opens:

- **Landscape** and **Portrait**: Standard layouts, with the [project list](#project-list) closed. Until you explicitly pick one, Beutl selects **Portrait** if height exceeds width, and **Landscape** otherwise.
- **Agent**: Places the Agent tab on the left, stacks the preview above the timeline, and opens the project list beside the editor.
- **Saved layouts**: Custom layouts saved in the [Dock layout](../reference/tool-tabs/dock-layout.md) tab appear under their saved names. A layout saved in preview.18 or later also opens or closes the project list as it was when you saved it.
- **Template**: Appears and is automatically selected when the chosen template includes its own saved layout. The project list stays as you last used it.

## The start screen and recent projects

The start screen provides **Create new project**, **Open Project**, **Clone Repository**, and **Tutorials**. Beside them, **Projects** lists your recent projects (most recent first) as either a thumbnail grid or a list. Toggle layouts with **Grid View** and **List View**; Beutl remembers your preference.

- Click a project once (or press `Enter` on a selected project) to open it. Right-clicking opens the context menu without opening the project.
- Thumbnails capture the frame shown when the project was last closed (or the midpoint of the scene's elements if nothing appeared at the playhead). Projects not yet closed since this update show a placeholder. Thumbnails are stored in the project's `.beutl/thumbnails` folder.
- While signed in to Beutl, the list also displays your Beutl repositories. Projects linked to a Beutl Git remote are labeled **Local copy**. Repositories not yet on your computer appear after local projects, labeled **Cloud** with their last-updated time and most recently pushed thumbnail (or a cloud icon if none exists). Clicking a **Cloud** entry opens the **Clone Repository** dialog with that repository preselected (see [Cloning a repository](../reference/tool-tabs/version-control.md#cloning-a-repository)).

To open other file types, select **File > Open > File…**. To add a scene to an open project, select **File > Create New > Scene…** or **Scene > Create New…** and specify its size, frame rate, sample rate, and audio channels.

Right-clicking a project offers **Open**, **Rename…**, **Open in Finder** (**Open in File Explorer** on Windows, **Open in File Manager** on Linux), **Remove**, and **Delete from Disk…**.

- **Rename…**: Renames the project. See [Renaming projects and scenes](#renaming).
- **Remove**: Removes the project from the recent list while keeping its files on disk. If the project is currently loaded, Beutl saves its changes and closes it first.
- **Delete from Disk…**: Permanently deletes the project. The confirmation dialog indicates whether Beutl will delete the entire project folder or only the project file (when stored in a shared directory). If the project is loaded, confirming closes it and discards unsaved changes.
- **Delete Remote Repository…** (on **Cloud** repositories and **Local copy** projects): Deletes the repository from Beutl after you confirm its name. Any local copy remains intact on your computer.

For **Cloud** repositories, the context menu contains only **Clone…** and **Delete Remote Repository…**.

## Renaming projects and scenes {/* #renaming */}

To rename the open project, choose **File > Rename Project…**, or right-click the project's name in the title bar and choose **Rename…**. **Rename…** in the right-click menu of the start screen and of the [project list](#project-list) renames any project in the list that is on your computer; **Cloud** repositories cannot be renamed there.

The dialog shows the path the project will have. When the project lies in a folder of its own with the same name, such as `MyProject/MyProject.bep`, the folder and the project file are renamed together; otherwise only the project file is. The files beside it, such as the [palette file](./project-structure.md#palettes-file), the start screen thumbnail, and the view state, move along, and the recent lists follow. A loaded project is saved, closed, renamed, and opened again. Renaming is refused while an export, a save, or a version control operation uses the project's files.

To rename a scene, choose **Scene > Rename Scene…**, or click the scene's name in the title bar and press the **Rename** button beside the scene. In the same way, a scene in a folder of its own is renamed with its folder, and otherwise only its scene file is. The project file is updated to point at the renamed scene.

## Switching between projects {/* #project-list */}

Opening or creating another project does not close your current one. It stays loaded in the background with its tabs, unsaved edits, and undo history preserved.

The **Projects** sidebar mirrors the start screen's project list. Toggle it with the **Expand project list** / **Collapse project list** button in the title bar and click any project to switch to it (unloaded projects appear dimmed). The sidebar does not appear alongside the start screen, and in windows narrower than 1024 pixels it stays hidden until opened as an overlay from the title bar.

Drag the sidebar's right edge to resize it between 180 and 512 pixels. Beside the editor, it stops where the editor would become narrower than 768 pixels. Dragging the edge below 90 pixels closes the sidebar, and the title bar button opens it again at its earlier width. The width applies to every project and is not synced between computers. A [dock layout](../reference/tool-tabs/dock-layout.md) can also open or close the sidebar.

Right-clicking a project in the sidebar offers **Open**, **Close project**, **Rename…**, **Open in Finder** (**Open in File Explorer** on Windows, **Open in File Manager** on Linux), **Copy path**, **Remove from list**, **Delete from Disk…**, and (for Beutl repositories) **Delete Remote Repository…**. **Close project** unloads the project from memory while keeping it in the list. When **Unload idle projects** is enabled in [editor settings](../settings/editor.md), Beutl also saves and unloads background projects automatically after a period of inactivity.

## Source

- [`EditorHostFallback.axaml`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Views/EditorHostFallback.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Views/EditorHostFallback.axaml.cs)
- [`ProjectThumbnailService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/ProjectThumbnailService.cs)
- [`ProjectDiskDeletion.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl/Services/ProjectDiskDeletion.cs) / [`ProjectListViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/ProjectListViewModel.cs) (removing and deleting a loaded project)
- [`ProjectListView.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Views/ProjectListView.axaml) (the **Projects** list in the sidebar)
- [`MainViewModel.Menu.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/MainViewModel.Menu.cs) (the **File** menu)
- [`CreateNewProject.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Views/Dialogs/CreateNewProject.axaml) / [`CreateNewProjectViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/CreateNewProjectViewModel.cs)
- [`ProjectTemplateItem.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/ProjectTemplateItem.cs) / [`ProjectTemplateLibrary.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Services/ProjectTemplateLibrary.cs) (templates)
- [`BuiltInDockLayout.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/DockLayoutTab/BuiltInDockLayout.cs) (dock layouts)
- [`EditViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/EditViewModel.cs)
- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`ProjectDiskRename.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/ProjectDiskRename.cs) / [`SceneDiskRename.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/SceneDiskRename.cs) / [`WindowCommands.Menu.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/WindowCommands.Menu.cs) (renaming)
- [`ProjectListViewModel.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/ProjectListViewModel.cs) (the sidebar's width) / [`BuiltInDockLayout.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/DockLayoutTab/BuiltInDockLayout.cs) (layouts and the project list)
- [`EditorHostFallback.Repositories.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl/Views/EditorHostFallback.Repositories.cs) / [`RecentProjectItem.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/RecentProjectItem.cs) (Beutl repositories on the start screen)
