---
title: 拡張機能用のC#プロジェクトを作成
description: Beutl拡張機能用に空のC#プロジェクトを作成する方法を説明します。
sidebar_position: 2
---

Beutl 拡張機能用の空の C# プロジェクトを、**Visual Studio Code** または **Visual Studio** で作成する手順を説明します。

Beutl 2.0 では `Beutl.Extensibility.Sdk` という MSBuild SDK が用意されており、ターゲットフレームワーク、言語の既定設定、標準パッケージ参照（`Beutl.Api`、`Beutl.Extensibility`、`Beutl.ProjectSystem`、`Beutl.NodeGraph`、`Beutl.Editor`、`Beutl.Controls`、`Beutl.Engine.SourceGenerators`）、およびサイドロード時の出力先を自動で設定します。これにより `.csproj` を最小構成で記述できます。

:::tip
ターゲットにする Beutl のリリースに合わせて SDK のバージョンを選択してください。SDK と Beutl ランタイムパッケージは同じバージョン体系で配布されます（例: `2.0.0-preview.19`）。別の組み合わせを使いたい場合は `BeutlPackagesVersion` プロパティで参照パッケージのバージョンを上書きできます。
:::

## Visual Studio Code
1. ターミナルを使用して、クラスライブラリを作成します。
```sh
dotnet new classlib -o MyBeutlExtension
```

ディレクトリ構造が以下のようになることをご確認ください。
```
MyBeutlExtension
┣━ obj
┃  ┗━ (...)
┣━ Class1.cs
┗━ MyBeutlExtension.csproj
```

2. 以下のコマンドを実行して、`nuget.config` を生成し、パッケージソースを追加します。Beutl の SDK とランタイムパッケージは `nuget.beditor.net` フィードから配布されています。
```sh
dotnet new nugetconfig
dotnet nuget add source "https://nuget.beditor.net/v3/index.json" --name nuget.beditor.net
```

3. 生成された `MyBeutlExtension.csproj` を以下のように編集します。
```xml
<Project Sdk="Beutl.Extensibility.Sdk/2.0.0-preview.19">
  <PropertyGroup>
    <PackageId>MyBeutlExtension</PackageId>
    <Title>拡張機能のサンプル</Title>
    <Description>サンプル</Description>
    <PackageTags>sample</PackageTags>
    <Version>1.0.0</Version>
    <Authors>作者名</Authors>
    <RepositoryUrl>url/to/repository</RepositoryUrl>

    <!-- Debug ビルドをサイドロード先に出力します。 -->
    <DebugApplication Condition="'$(Configuration)'=='Debug'">true</DebugApplication>
  </PropertyGroup>
</Project>
```

SDK が以下を自動で行います。

- `TargetFramework` を `net11.0`（preview.11 までは `net10.0`）に、`ImplicitUsings` と `Nullable` を `enable` に設定。
- `Beutl.Api`、`Beutl.Extensibility`、`Beutl.ProjectSystem`、`Beutl.NodeGraph`、`Beutl.Editor`、`Beutl.Controls` への `PackageReference` と `Beutl.Engine.SourceGenerators` アナライザーを追加。
- `DebugApplication` が `true` のとき、出力先を `~/.beutl/sideloads/<AssemblyName>` にリダイレクト。
- `BeutlHostPackageReference` を、Beutl が同梱しているバージョンのコンパイル専用の参照に変換（preview.11 以降）。
- Beutl と同じように、`async` メソッドを .NET 11 の[ランタイム非同期](#runtime-async)でコンパイル（preview.14 以降）。

:::info
preview.9 以降の SDK は `Beutl.Engine.SourceGenerators` を `PrivateAssets="all"` のビルド専用アナライザーとして参照します。preview.8 以前で必要だった、ジェネレーターをパッケージ依存関係から除外するための手動設定は不要です。
:::

以上で拡張機能用の空の C# プロジェクトの作成は完了です。

### 自動参照のカスタマイズ

特定の自動参照を無効化したい場合は、以下のプロパティを `false` に設定します。

- `BeutlAutoReferenceAll`
- `BeutlAutoReferenceApi`
- `BeutlAutoReferenceExtensibility`
- `BeutlAutoReferenceProjectSystem`
- `BeutlAutoReferenceNodeGraph`
- `BeutlAutoReferenceEditor`
- `BeutlAutoReferenceControls`
- `BeutlAutoReferenceSourceGenerators`

`BeutlSideloadPath` でサイドロード先を上書きできます。指定しない場合は、`BEUTL_HOME`（未設定なら `~/.beutl`）の `sideloads/<AssemblyName>` が使われます。

preview.19 以降、起動中の Beutl は、ビルドの出力フォルダーから拡張機能を読み込み、再ビルドのたびに、プロジェクトを閉じずに読み込み直せます。この方法は `DebugApplication` を使いません。同じ名前のサイドロードがあると再読み込みが止まるため、使っている間はオフにしておいてください。[開発ビルドの再読み込み](pitfalls.md#reloading-a-development-build)を参照してください。

### Beutl が同梱しているライブラリ {/* #libraries-beutl-ships */}

FluentIcons のように Beutl も同梱しているライブラリを使う場合は、パッケージ ID を指定し、バージョンを指定せずに `BeutlHostPackageReference` を追加します。SDK は Beutl が同梱しているバージョンで参照し、そのライブラリを出力先やパッケージに含めません。Beutl が同梱していない名前を指定すると、復元が止まります。[Beutl が同梱しているライブラリ](pitfalls.md#libraries-that-beutl-already-ships)を参照してください。

```xml
<ItemGroup>
  <BeutlHostPackageReference Include="FluentIcons.Avalonia.Fluent" />
</ItemGroup>
```

### ランタイム非同期 {/* #runtime-async */}

preview.14 以降、SDK は `Features` に `runtime-async=on` を追加します。そのため、`Task` か `ValueTask` を返す `async` メソッドには、コンパイラーが生成するステートマシンがありません。.NET 11 のランタイムがメソッドを中断・再開し、スタックトレースには `MoveNext` ではなくメソッドそのものが表示されます。`async void` のメソッドと非同期イテレーターは、引き続きステートマシンを持ちます。すべてのメソッドでステートマシンを残すには、`runtime-async=off` を追加してください。最後に指定した値が使われます。

```xml
<PropertyGroup>
  <Features>$(Features);runtime-async=off</Features>
</PropertyGroup>
```

## Visual Studio
1. Visual Studio を開き、**ファイル &gt; 新規作成 &gt; プロジェクト** をクリックします。
![Visual Studioプロジェクトを作成](_images/2.create-csproj/visual-studio/create-new-project.png)

2. **クラス ライブラリ** を選択して **次へ** をクリックします。
![クラスライブラリを選択](_images/2.create-csproj/visual-studio/select-classlib.png)

3. プロジェクト名と場所を入力し、**次へ** をクリックします。
![プロジェクト名、場所を入力](_images/2.create-csproj/visual-studio/confirm-name-and-location.png)

4. フレームワークは `.NET 11.0`（preview.11 以前は `.NET 10.0`）を選択します（`Beutl.Extensibility.Sdk` 側で上書きされますが、ターゲットの Beutl リリースに合わせておくと最初から IntelliSense が正しく機能します）。

5. 作成をクリックします。

ディレクトリ構造が以下のようになることをご確認ください。
```
MyBeutlExtension
┣━ MyBeutlExtension
┃  ┣━ obj
┃  ┃  ┗━ (...)
┃  ┣━ Class1.cs
┃  ┗━ MyBeutlExtension.csproj
┗━ MyBeutlExtension.sln
```

6. 以下のコマンドを実行して、`nuget.config` を生成し、パッケージソースを追加します。
```sh
dotnet new nugetconfig
dotnet nuget add source "https://nuget.beditor.net/v3/index.json" --name nuget.beditor.net
```

7. 生成された `MyBeutlExtension.csproj` を以下のように編集します。
```xml
<Project Sdk="Beutl.Extensibility.Sdk/2.0.0-preview.19">
  <PropertyGroup>
    <PackageId>MyBeutlExtension</PackageId>
    <Title>拡張機能のサンプル</Title>
    <Description>サンプル</Description>
    <PackageTags>sample</PackageTags>
    <Version>1.0.0</Version>
    <Authors>作者名</Authors>
    <RepositoryUrl>url/to/repository</RepositoryUrl>

    <DebugApplication Condition="'$(Configuration)'=='Debug'">true</DebugApplication>
  </PropertyGroup>
</Project>
```

8. **NuGet パッケージの復元** をクリックし、NuGet の依存関係が正常に復元されることを確認します。
![NuGetパッケージを復元](_images/2.create-csproj/visual-studio/restore-nuget-packages.png)

以上で拡張機能用の空の C# プロジェクトの作成は完了です。

## ソース

- [`Sdk.props`](https://github.com/b-editor/beutl/blob/main/sdk/Beutl.Extensibility.Sdk/Sdk/Sdk.props) / [`Sdk.targets`](https://github.com/b-editor/beutl/blob/main/sdk/Beutl.Extensibility.Sdk/Sdk/Sdk.targets)
- [`Beutl.Extensibility.Sdk.csproj`](https://github.com/b-editor/beutl/blob/main/sdk/Beutl.Extensibility.Sdk/Beutl.Extensibility.Sdk.csproj)
- [`host-libraries.md`](https://github.com/b-editor/beutl/blob/main/docs/extension-authoring/host-libraries.md)
- [`Beutl.Controls.csproj`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Controls/Beutl.Controls.csproj)
