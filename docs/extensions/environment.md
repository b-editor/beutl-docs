---
title: Setting Up the Development Environment
description: >-
  Explanation of how to set up the development environment necessary for
  developing Beutl extensions.
sidebar_position: 1
---

This guide explains how to set up a development environment for Beutl extensions using **Visual Studio Code** or **Visual Studio**.

## Visual Studio Code

### Installation
1. Install the [.NET SDK](https://dotnet.microsoft.com/en-us/download).

:::tip
Choose the .NET SDK version that matches your target Beutl version. See the [Version Compatibility Table](version-mapping.md).
:::

2. Download and install [Visual Studio Code](https://code.visualstudio.com/Download).

### Install Extensions in Visual Studio Code
3. Install [C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit) in **Visual Studio Code**.

:::tip
If you are developing UI extensions, also install [Avalonia for VSCode](https://marketplace.visualstudio.com/items?itemName=AvaloniaTeam.vscode-avalonia).
:::

![Install Extensions](_images/1.environment/visual-studio-code/install-extensions.png)

## Visual Studio
_Windows only_

### Installation
1. Download [Visual Studio](https://visualstudio.microsoft.com/en/vs/).

:::tip
.NET 11 requires Visual Studio 2026 version 18.12 or later. Check which .NET version your target Beutl release uses in the [Version Compatibility Table](version-mapping.md).
:::

2. Run the downloaded installer.

3. On the workload selection screen, switch to the **Individual components** tab.

![Individual Components](_images/1.environment/visual-studio/indivisual-components.png)

4. Select the following components (this is the minimum setup; add others as needed):
   - `.NET 11.0 Runtime` (`.NET 10.0 Runtime` for preview.11 and earlier)
   - `.NET SDK`
   - `NuGet Package Manager`
   - `C# and Visual Basic Roslyn Compilers`
   - `MSBuild`
   - `.NET Profiling Tools`
   - `Just-In-Time Debugger`
   - `C# and Visual Basic`
   - `IntelliCode`

5. Configure the **Language Pack** and **Installation Location**, then click **Install**.

### Install Extensions in Visual Studio

_You can skip this section if you are not developing UI extensions._

6. After installation, the start window opens.

![Visual Studio Start Window](_images/1.environment/visual-studio/start-window.png)

Click **Continue without code** in the lower right to open the main window.

![Blank Visual Studio Window](_images/1.environment/visual-studio/blank-window.png)

7. From the top menu, select **Extensions > Manage Extensions**.

![Visual Studio Manage Extensions Menu](_images/1.environment/visual-studio/manage-extensions.png)

8. Search for and install **Avalonia for Visual Studio 2022**.

![Install Avalonia Extension in Visual Studio](_images/1.environment/visual-studio/install-extension.png)

----

Your development environment is now ready. If you run into issues, see the official setup guides:
- [Visual Studio Code](https://code.visualstudio.com/docs/setup/setup-overview)
- [Visual Studio](https://learn.microsoft.com/en-us/visualstudio/install/install-visual-studio?view=vs-2022)
