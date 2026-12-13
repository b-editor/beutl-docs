---
title: Publishing Extensions
description: Explanation of how to publish Beutl extensions to the store.
sidebar_position: 4
---

This guide explains how to publish Beutl extensions to the store.

_In this guide, the C# project name is `YOUR_PROJECT`._

## Creating a NuGet Package
Run the following command in the directory where `YOUR_PROJECT.csproj` is located:
```sh
dotnet pack -c Release
```

This will generate a `YOUR_PROJECT.1.0.0.nupkg` file as shown below:
```
YOUR_PROJECT
┣━ YOUR_PROJECT.csproj
┗━ bin
    ┗━ Release
        ┗━ YOUR_PROJECT.1.0.0.nupkg
```

## Creating a New Package
1. Open the [Developer](https://beutl.beditor.net/en/developer) page.
2. Sign in if you are not already signed in.
3. Click **[Create New Extension]**.
   ![Create New Extension](_images/4.publish/create-project-button.png)
4. Enter the package ID (in this case, `YOUR_PROJECT`).
5. Click **[Create]**.
   ![Create Package](_images/4.publish/create-project-page.png)

## Creating a Release

1. Click **[Create Release]**.
   ![Create Release](_images/4.publish/package-dev-page-1.png)
2. Enter the version.
   ![Create Release](_images/4.publish/create-release-dialog.png)
3. Click **[Create]**.
4. Confirm that the release appears in the list.
   ![Create Release](_images/4.publish/package-dev-page-2.png)
5. Click the edit button.
6. Click **[Select File]**.
   ![Edit Release](_images/4.publish/release-view.png)
7. Select `YOUR_PROJECT.1.0.0.nupkg`.
8. Click **[Publish]** (you also need to publish the package itself before users can download it).
9. Click **[Save]**.

## Publishing the Package
Click **[Publish]**.
![Publish Package](_images/4.publish/package-publish-button.png)

## Publishing from the agent {/* #publishing-from-the-agent */}

Since preview.19, an AI agent that is connected to Beutl, such as the one in the Agent tab, can publish a release for you with the `publish_extension` tool. Pack the extension first with `dotnet pack -c Release`, then pass the absolute path of the `.nupkg` file.

Since preview.20, Beutl publishes without asking you to approve it: the release is checked and sent at once, and a notification tells you what was published. In preview.19, a confirmation dialog appeared first.

- The release is added with the account that is signed in to Beutl, to your project with the same package ID. When you have no project with that ID, the tool creates one, which stays hidden. In preview.19, you had to create the project on the [Developer](https://beutl.beditor.net/en/developer) page first.
- The release takes its title from `Title` and its notes from `PackageReleaseNotes` in the project file, and its version from `Version`. A version that already exists returns `version_exists`, so raise `Version` and pack again. An archive larger than 90 MiB is refused.
- The result's `listed` is `true` only while the project and this release are both public. `projectCreated` tells whether the tool created the project, and `project.missing` names what the listing still lacks.

### Managing Store projects from the agent {/* #managing-store-projects */}

Since preview.20, the agent can also manage your Store projects. None of these tools asks for confirmation, including the two that delete, so say what you want changed and what you want kept.

| Tool | What it does |
| --- | --- |
| `list_store_projects` | Lists your projects, hidden ones included |
| `read_store_project` | Shows one project with its listing and releases |
| `update_store_project` | Changes the display name, descriptions and their `ja` and `en` translations, tags, package type, icon, screenshots and visibility |
| `update_store_release` | Changes a release's title, notes, target version and visibility |
| `delete_store_release` | Deletes a release with its file. That version cannot be published to the project again |
| `delete_store_project` | Deletes a project with all its releases. A package ID that was ever published stays reserved |

To list a project that `publish_extension` created, have the agent fill in the listing with `update_store_project` and then make the project public. Icons and screenshots are PNG, JPEG, GIF or WebP files of at most 10 MiB, passed as absolute paths. `screenshots` is the whole list to keep, in order, with an ID from `read_store_project` for each screenshot that stays and a path for each new one, so a screenshot that is left out is deleted.

## Target version and automatic updates {/* #target-version-and-automatic-updates */}

Each release specifies a **Target version** indicating which Beutl versions it supports: either a minimum version such as `2.0.0-preview.20` (meaning that version and later) or a NuGet version range such as `[2.0.0-preview.20, 2.0.0-preview.21)`. Beutl only offers or installs a release on Beutl versions matched by its target version.

Since preview.14, Beutl automatically updates store-installed extensions by default (**Settings → Extensions → Update timing** defaults to **Always update automatically**):

- **Always update automatically**: Checks at startup and every six hours while running, downloads and verifies the newest compatible release, and applies it on the next launch before opening any project.
- **With Beutl updates**: Prepares compatible extension releases when Beutl itself updates.
- **Notify only**: Leaves installation to the user.

Because published releases reach most users without manual approval, set a target version that only covers Beutl versions you have verified.

## Material and template packages

Place the materials you want to distribute in a top-level `materials/` directory in the `.nupkg`, and object templates in `templates/`. Beutl copies each into a folder named after the package ID. Since preview.18, the **Files** tab and the template menus show that folder by the package's name in the store, and the template menus group templates by folder, so you can arrange yours in folders inside `templates/`.

See [Materials and Templates](../get-started/packages.md) for the user workflow.

## Source

- [`PackagePublisher.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Api/Services/PackagePublisher.cs) and [`AgentHostExtensionTools.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl/AgentHost/AgentHostExtensionTools.cs)
- [`AgentHostStoreTools.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl/AgentHost/AgentHostStoreTools.cs) and [`StoreProjects.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Api/Services/StoreProjects.cs)
- [`PackageInstaller.Data.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageInstaller.Data.cs)
- [`PackageDisplayNames.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Api/Services/PackageDisplayNames.cs) and [`ObjectTemplateFolder.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor/Services/ObjectTemplateFolder.cs)
- [`UpdateConfig.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Configuration/UpdateConfig.cs), [`CheckForPackageUpdatesTask.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl/Services/StartupTasks/CheckForPackageUpdatesTask.cs) and [`PackageCompatibility.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Api/Services/PackageCompatibility.cs)
