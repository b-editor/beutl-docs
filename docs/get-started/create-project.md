---
title: Creating a Project
description: How to create a project in Beutl and an explanation of the generated files
sidebar_position: 2
---

To create a project, go to the window menu and select __File > Create New > Project…__, or
![Menu Create New Project](_images/2.create-project/menu.png)

Click __Create new project__ on the start screen.  
![Start Screen Create New Project](_images/2.create-project/start.png)

The **Create new project** dialog has a single page: the [templates](#templates) on the left, and the project's name, location, format, and [dock layout](#dock-layouts) on the right.

![Project Name and Location](_images/2.create-project/name-location.png)

1. Choose a template. It fills in the size, frame rate, sample rate, and audio channels.
2. Enter the project's **Name** and **Location**. The line under them shows the folder that will be created.
3. Change **Size**, **Frame rate**, **Sample rate**, or **Audio channels** if necessary. The button beside the size swaps the width and height.
4. Choose a **Dock layout**.
5. Click __[Create New]__ to create the project.

![Settings](_images/2.create-project/options.png)

These values become the settings of the project's first scene. Each scene has its own frame rate, sample rate, and audio channels, and you can change them later in [Scene settings](../reference/tool-tabs/scene-settings.md). A scene's sample rate is used for its preview audio and as the default for new exports. Frame rate accepts a positive whole number or a fraction such as `30000/1001`, as well as the listed presets.

**Audio channels** sets the scene's speaker layout: **Mono**, **Stereo**, **5.1 surround**, or **7.1 surround**. See [Multichannel Audio](./multichannel-audio.md).

When Git is available, check **Track history with Git** at the bottom of the dialog to start recording versions when the project is created. See [Version Control](../reference/tool-tabs/version-control.md).

## Templates {/* #templates */}

**Built-in** lists the templates that come with Beutl. All of them use 44100 Hz and **Stereo**.

| Template | Size | Frame rate |
|----------|------|------------|
| Landscape Full HD | 1920 × 1080 | 30 |
| Vertical short | 1080 × 1920 | 30 |
| Square | 1080 × 1080 | 30 |
| 4K UHD | 3840 × 2160 | 30 |
| Gameplay 60 fps | 1920 × 1080 | 60 |
| Cinema 21:9 | 2560 × 1080 | 24 |

The dialog selects the template that your last project was created from, or **Landscape Full HD** the first time. The **Search** box keeps the templates that contain every word you type, ignoring case, full-width and half-width forms, and the difference between hiragana and katakana.

**My templates** lists your own templates. To add one, open a project and choose **File > Save as Template**. Beutl saves the project as a `.beutl` package, named after the project file, in the `project-templates` folder of Beutl's home folder (`~/.beutl` by default). A project created from one of your templates is a copy of that project under the new name, so the dialog shows its size, frame rate, sample rate, and audio channels but does not let you change them.

The **⋯** button on one of your templates renames it, shows it in the file manager, or deletes it. A deleted template leaves the list at once, and **Undo** puts it back. Its file is deleted when the dialog closes, or when you delete or rename another template.

## Dock layouts {/* #dock-layouts */}

**Dock layout** sets how the editor's tabs are arranged when the new project opens.

- **Landscape** and **Portrait** are the standard arrangements. Until you choose one, the dialog picks it from the size: **Portrait** when the height is greater than the width, **Landscape** otherwise.
- **Agent** puts the Agent tab on the left and the preview over the timeline, and opens the project list beside the editor.
- Layouts you saved in the [Dock layout](../reference/tool-tabs/dock-layout.md) tab follow, under their names.
- **Template** appears when the selected template keeps an arrangement of its own, and is chosen with it.

## The start screen and recent projects

The start screen offers **Create new project**, **Open Project**, **Clone Repository**, and **Tutorials**. Beside them, **Projects** shows the projects you opened, the most recently opened first, as a grid of thumbnails or as a list. Switch between them with the **Grid View** and **List View** buttons; Beutl remembers the choice.

- A single click on a project opens it, and `Enter` opens the selected one. A right click opens only the menu.
- A thumbnail is the frame on screen when the project was last closed, or, when nothing shows at the playhead, the frame from the middle of the scene's elements. A project that has not been closed since the update shows a placeholder. Thumbnails are kept in the project's `.beutl/thumbnails` folder.
- While you are signed in to Beutl, the list also shows your Beutl repositories. A project whose Git remote is one of them is labeled **Local copy**. A repository that is not on this computer comes after your projects, labeled **Cloud** with the time since it was last updated. Opening it opens the **Clone Repository** dialog with that repository selected; see [Cloning a repository](../reference/tool-tabs/version-control.md#cloning-a-repository). It shows the thumbnail uploaded by its last push from Beutl, or a cloud picture when there is none.

To open another kind of file, use **File > Open > File…**. To create a scene, use **File > Create New > Scene…** or **Scene > Create New…**; the dialog asks for the new scene's size, frame rate, sample rate, and audio channels. A new scene needs an open project.

Right-click a project for **Open**, **Open in Finder** (**Open in File Explorer** on Windows, **Open in File Manager** on Linux), **Remove**, and **Delete from Disk…**. Choose **Delete from Disk…** to permanently delete it. The confirmation dialog shows whether Beutl will delete the project's own folder and its contents, or only the project file when it is in a shared location. A project that is still loaded is closed once you confirm, and its unsaved changes are discarded. The menu of a **Cloud** repository has only **Clone…** and **Delete Remote Repository…**.

**Remove** only removes the entry from the recent list; it leaves the files on disk. A loaded project is closed first, and its changes are saved.

**Delete Remote Repository…**, on a **Cloud** repository or a **Local copy**, deletes the repository from Beutl after you confirm its name. A local copy stays on this computer and can still be opened.

## Switching between projects {/* #project-list */}

Opening or creating a project does not close the one you were working on. It stays loaded, and when you return to it, its tabs, unsaved edits, and undo history are as you left them.

The **Projects** list in the sidebar shows the same projects as the start screen. Open and close it with the **Expand project list** / **Collapse project list** button in the title bar, and click a project to switch to it. Projects that are not loaded are dimmed. The sidebar does not appear beside the start screen. In a window narrower than 1024 pixels it hides, and the title-bar button opens it over the editor.

Right-click a project in the list for **Open**, **Close project**, **Open in Finder** (**Open in File Explorer** on Windows, **Open in File Manager** on Linux), **Copy path**, **Remove from list**, **Delete from Disk…**, and **Delete Remote Repository…** for Beutl repositories. **Close project** unloads the project but keeps it in the list. With **Unload idle projects** in the [editor settings](../settings/editor.md), Beutl also unloads a background project that has been idle for a while, after saving its edits.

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
- [`EditorHostFallback.Repositories.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl/Views/EditorHostFallback.Repositories.cs) / [`RecentProjectItem.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/RecentProjectItem.cs) (Beutl repositories on the start screen)
