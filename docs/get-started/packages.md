---
title: Materials and Templates
description: Install and manage materials, object templates, and extensions from the package store.
sidebar_position: 10
---

The package store distributes **Extensions**, **Materials**, and **Templates**. A single package can include both materials and templates.

## Install a package

1. Open the **Extensions** window via **View → Extensions** in the menu bar (this replaces the removed **Tools** menu).
2. On **Home**, select the **Extensions**, **Materials**, or **Templates** tab at the top.
3. Click a package card to open its details page.
4. Choose a release from the version picker below the header buttons and click **Install**.

The details page uses a single-column layout: a header with install/update/uninstall buttons and the version picker, followed by screenshots (if any), the description, release notes for the selected version, and an **Info** list showing the name, versions, website, and tags. Installed packages also provide update and uninstall buttons.

The **Library** view organizes your installed items into **Packages** and **Local Packages** tabs, with **Check update** on the tab bar.

To search by name, use the search box in the top-right corner of the window. Pressing **`Ctrl + F`** (**`Cmd + F`** on macOS) focuses the search box and selects its text without leaving your current page until you submit a search.

## Use the installed files

Open the [Files](../reference/tool-tabs/file-browser.md) tab and select the pinned **Materials** or **Templates** folder. Installed materials and object templates are grouped by package: each package has a folder of its own, which the Files tab shows by the name the store gives the package, in the app's language. On disk the folder keeps the package ID, which the tab also shows until Beutl has learned the package's name from the store. The template menus, such as the timeline's [Add from Template](../reference/tool-tabs/timeline.md#saving-clips-as-a-template), group templates by these folders too.

Drag any supported media file or object template directly onto the timeline. Object templates can display preview thumbnails in the file browser.

## Scheduled changes

Some install, update, or uninstall actions cannot finish while Beutl is running and are queued for application exit. While changes are queued, **Restart** appears on the package's row in **Library** and above **Cancel** on its details page.

- Clicking **Restart** saves your work and closes Beutl just like **Exit**. Package tools then apply all queued changes and clean up unneeded packages automatically (pausing only if a package requires license acceptance), ending with **Start Beutl** alongside **Close**.
- Closing Beutl normally opens the package tools and waits for you to click **Start**.

Queued changes persist across sessions. To cancel a scheduled change, select **Cancel** from the row's **…** menu or the package details page.

## Updating extensions {/* #updating-extensions */}

Extensions installed from the store update automatically by default: Beutl downloads updates in the background and applies them on the next launch before any project opens. To switch to notifications only, or to update extensions only alongside Beutl updates, adjust [Update timing](../settings/extension.md#update-timing) in **Settings → Extensions**.

Update notifications target the latest release compatible with your Beutl version, and the details page initially selects that release—while the details page's **Update** button updates to whichever compatible release you select. Packages whose newer releases only target other Beutl versions do not show an update.

## Extension compatibility

Extensions that depend on APIs missing from your installed Beutl version cannot be loaded, installed, or updated. Click **Details** on the error notification to view the affected package and compatibility report, then either choose a compatible extension release or update Beutl. A rejected update leaves the previously installed version intact.

If incompatible store packages have a newer compatible release available, Beutl consolidates them into a single **Package updates are required.** warning once the update check completes. Clicking **Open** jumps straight to **Library** and checks for updates so the update buttons are ready. Packages without an available update—as well as side-loaded packages—continue to show the full error.

## Related documents

- [Files](../reference/tool-tabs/file-browser.md)
- [Publishing packages](../extensions/publish.md)

## Source

- [`PackageKind.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageKind.cs)
- [`PackageInstaller.Data.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageInstaller.Data.cs)
- [`PackageDisplayNames.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Api/Services/PackageDisplayNames.cs) (package names)
- [`PackageDetailsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl/ViewModels/ExtensionsPages/DiscoverPages/PackageDetailsPageViewModel.cs)
- [`DiscoverPage.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl/Pages/ExtensionsPages/DiscoverPage.axaml)
- [`PackageDetailsPage.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl/Pages/ExtensionsPages/DiscoverPages/PackageDetailsPage.axaml)
- [`LibraryPage.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl/Pages/ExtensionsPages/LibraryPage.axaml)
- [`PackageChangesQueue.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Api/Services/PackageChangesQueue.cs)
- [`MainViewModel.Shutdown.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/MainViewModel.Shutdown.cs)
- [`PackageOperationHandler.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/ExtensionsPages/PackageOperationHandler.cs)
- [`PackageOperationHandler.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/ViewModels/ExtensionsPages/PackageOperationHandler.cs) / [`LibraryPage.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Pages/ExtensionsPages/LibraryPage.axaml) / [`PackageDetailsPage.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Pages/ExtensionsPages/DiscoverPages/PackageDetailsPage.axaml)
- [`ResultPage.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.PackageTools.UI/Views/ResultPage.axaml)
- [`AfterLoadingExtensionsTask.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/Services/StartupTasks/AfterLoadingExtensionsTask.cs)
- [`CheckForPackageUpdatesTask.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/StartupTasks/CheckForPackageUpdatesTask.cs)
- [`ExtensionsPage.axaml.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Pages/ExtensionsPage.axaml.cs) / [`Release.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Api/Objects/Release.cs) / [`PackageDetailsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/ViewModels/ExtensionsPages/DiscoverPages/PackageDetailsPageViewModel.cs)
- [`CheckForPackageUpdatesTask.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/StartupTasks/CheckForPackageUpdatesTask.cs) / [`PackageManager.ExtensionUpdates.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Api/Services/PackageManager.ExtensionUpdates.cs)
