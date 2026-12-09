---
title: Creating a C# Project for Extensions
description: Explanation of how to create an empty C# project for Beutl extensions.
sidebar_position: 2
---

This guide explains how to create an empty C# project for Beutl extensions using **Visual Studio Code** or **Visual Studio**.

Beutl 2.0 ships an MSBuild SDK called `Beutl.Extensibility.Sdk` that configures the target framework, language defaults, standard package references (`Beutl.Api`, `Beutl.Extensibility`, `Beutl.ProjectSystem`, `Beutl.NodeGraph`, `Beutl.Editor`, `Beutl.Controls`, `Beutl.Engine.SourceGenerators`), and sideload output path automatically, keeping your `.csproj` minimal.

:::tip
Pick the SDK version that matches the Beutl release you target. The SDK and the Beutl runtime packages are versioned together (for example, `2.0.0-preview.19`). You can override the resolved package versions with the `BeutlPackagesVersion` property if you need a different combination.
:::

## Visual Studio Code
1. Use the terminal to create a class library.
```sh
dotnet new classlib -o MyBeutlExtension
```

Ensure the directory structure is as follows:
```
MyBeutlExtension
┣━ obj
┃  ┗━ (...)
┣━ Class1.cs
┗━ MyBeutlExtension.csproj
```

2. Run the following commands to generate `nuget.config` and add the package source. The Beutl SDK and runtime packages are distributed via the `nuget.beditor.net` feed.
```sh
dotnet new nugetconfig
dotnet nuget add source "https://nuget.beditor.net/v3/index.json" --name nuget.beditor.net
```

3. Edit the generated `MyBeutlExtension.csproj` as follows:
```xml
<Project Sdk="Beutl.Extensibility.Sdk/2.0.0-preview.19">
  <PropertyGroup>
    <PackageId>MyBeutlExtension</PackageId>
    <Title>Sample Extension</Title>
    <Description>Sample</Description>
    <PackageTags>sample</PackageTags>
    <Version>1.0.0</Version>
    <Authors>Author Name</Authors>
    <RepositoryUrl>url/to/repository</RepositoryUrl>

    <!-- Copy Debug builds to the sideload directory. -->
    <DebugApplication Condition="'$(Configuration)'=='Debug'">true</DebugApplication>
  </PropertyGroup>
</Project>
```

The SDK takes care of:

- Setting `TargetFramework` to `net11.0` (`net10.0` up to preview.11), plus `ImplicitUsings` and `Nullable` to `enable`.
- Adding `PackageReference`s to `Beutl.Api`, `Beutl.Extensibility`, `Beutl.ProjectSystem`, `Beutl.NodeGraph`, `Beutl.Editor`, `Beutl.Controls`, and the `Beutl.Engine.SourceGenerators` analyzer.
- Redirecting the output path to `~/.beutl/sideloads/<AssemblyName>` when `DebugApplication` is `true`.
- Turning each `BeutlHostPackageReference` into a compile-only reference at the version Beutl ships (since preview.11).
- Compiling `async` methods with .NET 11 [runtime async](#runtime-async), as Beutl does (since preview.14).

:::info
Since preview.9, the SDK references `Beutl.Engine.SourceGenerators` as a build-only analyzer with `PrivateAssets="all"`. The manual workaround needed by preview.8 and earlier to keep the generator out of package dependencies is no longer necessary.
:::

This completes the creation of an empty C# project for extensions.

### Customizing references

Set any of these properties to `false` if you want to opt out of a specific auto-reference:

- `BeutlAutoReferenceAll`
- `BeutlAutoReferenceApi`
- `BeutlAutoReferenceExtensibility`
- `BeutlAutoReferenceProjectSystem`
- `BeutlAutoReferenceNodeGraph`
- `BeutlAutoReferenceEditor`
- `BeutlAutoReferenceControls`
- `BeutlAutoReferenceSourceGenerators`

Override `BeutlSideloadPath` to choose the sideload directory. Otherwise, the SDK uses `sideloads/<AssemblyName>` under `BEUTL_HOME`, or under `~/.beutl` when that environment variable is unset.

Since preview.19, a running Beutl can also load a build from its output folder, and load it again after each rebuild, without closing the project. That does not go through `DebugApplication`: leave it off while you use it, because a sideload with the same name stops the reload. See [reloading a development build](pitfalls.md#reloading-a-development-build).

### Libraries Beutl ships {/* #libraries-beutl-ships */}

To use a library that Beutl also ships, such as FluentIcons, add a `BeutlHostPackageReference` with its package ID and no version. The SDK references it at the version Beutl ships and keeps it out of your output and package. A name Beutl does not ship stops the restore; see [libraries that Beutl already ships](pitfalls.md#libraries-that-beutl-already-ships).

```xml
<ItemGroup>
  <BeutlHostPackageReference Include="FluentIcons.Avalonia.Fluent" />
</ItemGroup>
```

### Runtime async {/* #runtime-async */}

Since preview.14, the SDK adds `runtime-async=on` to `Features`. An `async` method that returns `Task` or `ValueTask` then has no compiler-generated state machine: the .NET 11 runtime suspends and resumes it, and stack traces show the method itself instead of `MoveNext`. `async void` methods and async iterators keep their state machines. To keep them for every method, append `runtime-async=off`, since the last value wins:

```xml
<PropertyGroup>
  <Features>$(Features);runtime-async=off</Features>
</PropertyGroup>
```

## Visual Studio
1. Open Visual Studio and select **File > New > Project**.
![Create Visual Studio Project](_images/2.create-csproj/visual-studio/create-new-project.png)

2. Select **Class Library** and click **Next**.
![Select Class Library](_images/2.create-csproj/visual-studio/select-classlib.png)

3. Enter the project name and location, then click **Next**.
![Confirm Name and Location](_images/2.create-csproj/visual-studio/confirm-name-and-location.png)

4. Select `.NET 11.0` as the framework (`.NET 10.0` for preview.11 and earlier). (The `Beutl.Extensibility.Sdk` will override this anyway, but pick a framework that matches the Beutl release you target so IntelliSense is correct from the start.)

5. Click Create.

Ensure the directory structure is as follows:
```
MyBeutlExtension
┣━ MyBeutlExtension
┃  ┣━ obj
┃  ┃  ┗━ (...)
┃  ┣━ Class1.cs
┃  ┗━ MyBeutlExtension.csproj
┗━ MyBeutlExtension.sln
```

6. Run the following commands to generate `nuget.config` and add the package source.
```sh
dotnet new nugetconfig
dotnet nuget add source "https://nuget.beditor.net/v3/index.json" --name nuget.beditor.net
```

7. Edit the generated `MyBeutlExtension.csproj` as follows:
```xml
<Project Sdk="Beutl.Extensibility.Sdk/2.0.0-preview.19">
  <PropertyGroup>
    <PackageId>MyBeutlExtension</PackageId>
    <Title>Sample Extension</Title>
    <Description>Sample</Description>
    <PackageTags>sample</PackageTags>
    <Version>1.0.0</Version>
    <Authors>Author Name</Authors>
    <RepositoryUrl>url/to/repository</RepositoryUrl>

    <DebugApplication Condition="'$(Configuration)'=='Debug'">true</DebugApplication>
  </PropertyGroup>
</Project>
```

8. Click **Restore NuGet Packages** to verify that NuGet dependencies restore cleanly.
![Restore NuGet Packages](_images/2.create-csproj/visual-studio/restore-nuget-packages.png)

Your empty C# extension project is now ready.

## Source

- [`Sdk.props`](https://github.com/b-editor/beutl/blob/main/sdk/Beutl.Extensibility.Sdk/Sdk/Sdk.props) / [`Sdk.targets`](https://github.com/b-editor/beutl/blob/main/sdk/Beutl.Extensibility.Sdk/Sdk/Sdk.targets)
- [`Beutl.Extensibility.Sdk.csproj`](https://github.com/b-editor/beutl/blob/main/sdk/Beutl.Extensibility.Sdk/Beutl.Extensibility.Sdk.csproj)
- [`host-libraries.md`](https://github.com/b-editor/beutl/blob/main/docs/extension-authoring/host-libraries.md)
- [`Beutl.Controls.csproj`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Controls/Beutl.Controls.csproj)
