---
title: 拡張機能を公開する
description: Beutlの拡張機能をストアに公開する方法を説明します。
sidebar_position: 4
---

Beutlの拡張機能をストアに公開する方法を説明します。

_ここでは、C#プロジェクトの名前を`YOUR_PROJECT`としています。_

## NuGetパッケージを作成
`YOUR_PROJECT.csproj`があるディレクトリで以下のコマンドを実行します。
```sh
dotnet pack -c Release
```

実行すると以下のように`YOUR_PROJECT.1.0.0.nupkg`ファイルが生成されます。
```
YOUR_PROJECT
┣━ YOUR_PROJECT.csproj
┗━ bin
    ┗━ Release
        ┗━ YOUR_PROJECT.1.0.0.nupkg
```

## パッケージを新規作成
1. [デベロッパー](https://beutl.beditor.net/ja/developer)ページにアクセスします。
2. サインインしていない場合はサインインします。
3. **[新しい拡張機能を作成]** をクリックします。
   ![新しい拡張機能を作成](_images/4.publish/create-project-button.png)
4. パッケージ ID（ここでは `YOUR_PROJECT`）を入力します。
5. **[作成]** をクリックします。
   ![パッケージ作成](_images/4.publish/create-project-page.png)

## リリースを作成

1. **[リリースを作成]** をクリックします。
   ![リリース作成](_images/4.publish/package-dev-page-1.png)
2. バージョンを入力します。
   ![リリース作成](_images/4.publish/create-release-dialog.png)
3. **[作成]** をクリックします。
4. リリースが作成されます。
   ![リリース作成](_images/4.publish/package-dev-page-2.png)
5. 編集ボタンをクリックします。
6. **[ファイルを選択]** をクリックします。
   ![リリース編集](_images/4.publish/release-view.png)
7. `YOUR_PROJECT.1.0.0.nupkg` を選択します。
8. **[公開する]** をクリックします（ユーザーがダウンロードできるようにするには、パッケージ側の公開設定も変更する必要があります）。
9. **[保存]** をクリックします。

## パッケージを公開

![パッケージ公開](_images/4.publish/package-publish-button.png)
**[公開する]** をクリックします。

## エージェントから公開する {/* #publishing-from-the-agent */}

preview.19 以降、Beutl に接続した AI エージェント（エージェントタブのものなど）が、`publish_extension` ツールでリリースを公開できます。先に `dotnet pack -c Release` で拡張機能をパックし、`.nupkg` ファイルの絶対パスを渡してください。Beutl は、パッケージ ID、バージョン、リリースのタイトル、対象の Beutl バージョン、リリースノート、公開するアカウントをダイアログに表示します。ダイアログを開く前に Beutl がストアへ送るのは、プロジェクトとバージョンを確認するための、パッケージ ID とバージョンの問い合わせだけです。アーカイブは承認するまでアップロードされず、既定のボタンは「キャンセル」です。拒否すると、ツールは `publish_declined` を返します。Beutl は確認を求める前にアーカイブを読み込むため、ダイアログを開いている間にファイルが変わってもリリースは変わりません。その間に別のアカウントでサインインすると、ツールは `account_changed` を返します。

- リリースは、Beutl にサインインしているアカウントで、同じパッケージ ID で[デベロッパー](https://beutl.beditor.net/ja/developer)ページにすでに作成してあるプロジェクトにだけ追加されます。先に[パッケージを新規作成](#パッケージを新規作成)の手順でプロジェクトを作成してください。作成していないと、ツールは `extension_not_in_store` を返します。
- リリースのタイトルはプロジェクトファイルの `Title`、リリースノートは `PackageReleaseNotes`、バージョンは `Version` から取られます。すでにあるバージョンだと `version_exists` が返るため、`Version` を上げてもう一度パックしてください。90 MB を超えるアーカイブは受け付けられません。
- ツールが追加するのはリリースだけです。プロジェクトは作成されません。

## ターゲットバージョンと自動更新 {/* #target-version-and-automatic-updates */}

各リリースには、対応する Beutl のバージョンを示す **「ターゲットバージョン」** を設定します。`2.0.0-preview.19` のような最小バージョン（そのバージョン以降）または `[2.0.0-preview.19, 2.0.0-preview.20)` のような NuGet のバージョン範囲で指定でき、Beutl はこの範囲に含まれるバージョンに対してのみリリースを提示・インストールします。

preview.14 以降、**「設定」→「拡張機能」→「更新のタイミング」** の既定値が **「常に自動更新」** となり、ストアからインストールした拡張機能は自動で更新されます。

- **常に自動更新**: 起動時と実行中の 6 時間ごとに更新を確認し、適合する最新リリースをダウンロード・検証して、次回起動時にプロジェクトを開く前に適用します。
- **Beutl本体と一緒に更新**: Beutl 本体の更新時に、新しいバージョンに適合するリリースを準備します。
- **通知のみ**: インストールをユーザーの操作に委ねます。

公開したリリースは多くのユーザーに自動適用されるため、ターゲットバージョンには動作確認済みの Beutl バージョンのみを含めてください。

## 素材とテンプレートのパッケージ

配布する素材を `.nupkg` の最上位の `materials/` に、オブジェクトテンプレートを `templates/` に配置してください。Beutl はそれぞれを、パッケージ ID を名前にしたフォルダーにコピーします。preview.18 以降、**「ファイル」** タブとテンプレートのメニューはこのフォルダーをストアでのパッケージ名で表示し、テンプレートのメニューはテンプレートをフォルダーごとにまとめます。そのため、`templates/` の中でテンプレートをフォルダーに分けて整理できます。

利用者向けの手順は[素材とテンプレート](../get-started/packages.md)を参照してください。

## ソース

- [`PackagePublisher.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Api/Services/PackagePublisher.cs) and [`AgentHostExtensionTools.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl/AgentHost/AgentHostExtensionTools.cs)
- [`PackageInstaller.Data.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageInstaller.Data.cs)
- [`PackageDisplayNames.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Api/Services/PackageDisplayNames.cs) and [`ObjectTemplateFolder.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor/Services/ObjectTemplateFolder.cs)
- [`UpdateConfig.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Configuration/UpdateConfig.cs), [`CheckForPackageUpdatesTask.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl/Services/StartupTasks/CheckForPackageUpdatesTask.cs) and [`PackageCompatibility.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Api/Services/PackageCompatibility.cs)
