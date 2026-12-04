---
title: 開発環境の構築
description: Beutlの拡張機能を開発するうえで必要な開発環境を構築する方法を説明します。
sidebar_position: 1
---

Beutlの拡張機能を開発するための環境を、**Visual Studio Code** または **Visual Studio** で構築する手順を説明します。

## Visual Studio Code

### インストール
1. [.NET SDK](https://dotnet.microsoft.com/ja-jp/download) をインストールします。

:::tip
対象とする Beutl のバージョンに合わせて .NET SDK のバージョンを選んでください。詳しくは[バージョンの対応表](version-mapping.md)を参照してください。
:::

2. [Visual Studio Code](https://code.visualstudio.com/Download) をダウンロードしてインストールします。

### Visual Studio Code に拡張機能をインストール
3. **Visual Studio Code** に [C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit) をインストールします。

:::tip
UI を含む拡張機能を開発する場合は、[Avalonia for VSCode](https://marketplace.visualstudio.com/items?itemName=AvaloniaTeam.vscode-avalonia) もインストールしてください。
:::

![拡張機能をインストール](_images/1.environment/visual-studio-code/install-extensions.png)

## Visual Studio
_Windows のみ_

### インストール
1. [Visual Studio](https://visualstudio.microsoft.com/ja/vs/) をダウンロードします。

:::tip
.NET 11 には Visual Studio 2026 バージョン 18.12 以降が必要です。対象とする Beutl が使用する .NET バージョンは[バージョンの対応表](version-mapping.md)で確認してください。
:::

2. ダウンロードしたインストーラーを起動します。

3. ワークロードの選択画面が表示されたら、**個別のコンポーネント** タブを開きます。

![個別のコンポーネント](_images/1.environment/visual-studio/indivisual-components.png)

4. 以下のコンポーネントを選択します（最小構成のため、必要に応じて追加してください）。
   - `.NET 11.0 ランタイム`（preview.11 以前は `.NET 10.0 ランタイム`）
   - `.NET SDK`
   - `NuGet パッケージ マネージャー`
   - `C# および Visual Basic Roslyn コンパイラ`
   - `MSBuild`
   - `.NET プロファイル ツール`
   - `Just-In-Time デバッガー`
   - `C# および Visual Basic`
   - `IntelliCode`

5. **言語パック**と**インストールの場所**を設定し、**インストール**をクリックします。

### Visual Studio に拡張機能をインストール

_UI を使った拡張機能を開発しない場合は、この手順をスキップできます。_

6. インストール後、スタートウィンドウが開きます。

![Visual Studio スタートウィンドウ](_images/1.environment/visual-studio/start-window.png)

右下の **コード無しで続行** をクリックしてメインウィンドウを開きます。

![空のVisual Studio ウィンドウ](_images/1.environment/visual-studio/blank-window.png)

7. 上部メニューから **拡張機能 &gt; 拡張機能の管理** をクリックします。

![Visual Studio 拡張機能の管理メニュー](_images/1.environment/visual-studio/manage-extensions.png)

8. 表示されたウィンドウで **Avalonia for Visual Studio 2022** を検索してインストールします。

![Visual StudioにAvalonia拡張機能をインストールする](_images/1.environment/visual-studio/install-extension.png)

----

以上で環境構築は完了です。問題が発生した場合は、各ツールの公式ドキュメントを参照してください。
- [Visual Studio Code](https://code.visualstudio.com/docs/setup/setup-overview)
- [Visual Studio](https://learn.microsoft.com/ja-jp/visualstudio/install/install-visual-studio?view=vs-2022)
