---
title: 素材とテンプレート
description: パッケージストアから素材・オブジェクトテンプレート・拡張機能をインストールおよび管理する方法を説明します。
sidebar_position: 10
---

パッケージストアでは **拡張機能**、**素材**、**テンプレート** を入手できます。素材とテンプレートの両方を含むパッケージもあります。

## パッケージをインストールする

1. メニューバーの **表示 → 拡張機能** から **拡張機能** ウィンドウを開きます（従来の **ツール** メニューは廃止されました）。
2. **ホーム** 上部のタブから **拡張機能**、**素材**、または **テンプレート** を選択します。
3. パッケージのカードをクリックして詳細ページを開きます。
4. ヘッダーボタンの下にあるバージョン選択欄からリリースを選び、**インストール** をクリックします。

詳細ページは 1 列構成になっており、操作ボタンとバージョン選択欄を備えたヘッダーの下に、スクリーンショット（ある場合）、説明、選択リリースのノート、名前・バージョン・ウェブサイト・タグをまとめた **情報** が続きます。インストール済みパッケージでは更新やアンインストールも行えます。

**ライブラリ** ではインストール済みパッケージが **パッケージ** と **ローカルパッケージ** のタブに分かれて表示され、タブ行に **アップデートを確認** ボタンがあります。

名前で検索する場合はウィンドウ右上の検索ボックスを使います。**`Ctrl + F`**（macOS では **`Cmd + F`**）を押すと検索ボックスにフォーカスしてテキストを選択でき、検索を実行するまで現在のページはそのまま保たれます。

## インストールしたファイルを使う

[ファイル](../reference/tool-tabs/file-browser.md)タブを開き、ピン留めされている **素材** または **テンプレート** フォルダーを選択します。インストール済みの素材・オブジェクトテンプレートはパッケージごとに整理されています。各パッケージは専用のフォルダーを持ち、ファイルタブではストアでのパッケージ名がアプリの言語で表示されます。ディスク上のフォルダー名はパッケージ ID のままで、Beutl がストアからパッケージ名を取得するまではタブにもパッケージ ID が表示されます。タイムラインの[テンプレートから追加](../reference/tool-tabs/timeline.md#クリップをテンプレートとして保存する)などのテンプレートのメニューも、これらのフォルダーごとにテンプレートをまとめます。

対応するメディアやオブジェクトテンプレートをそのままタイムラインへドラッグして使えます。オブジェクトテンプレートはファイルブラウザー上にサムネイルを表示できます。

## 予約された変更

Beutl 実行中に完了できないインストール・更新・アンインストール処理は、終了時に適用するよう予約されます。変更が予約されている間、**ライブラリ** の該当行には **再起動** が表示され、パッケージ詳細画面では **キャンセル** の上に **再起動** が表示されます。

- **再起動** を選ぶと作業内容を保存して Beutl を終了し、パッケージツールが予約済みの全変更と不要パッケージの削除を自動で進めます（ライセンス同意が必要な場合のみ一時停止）。完了画面では **閉じる** と並んで **Beutlを起動** が表示されます。
- 通常の **終了** で閉じた場合はパッケージツールが開き、**スタート** を押すまで待機します。

予約された変更は保存され、次回起動時にも引き継がれます。取り消したい場合は行の **…** メニューまたは詳細画面から **キャンセル** を選んでください。

## 拡張機能の更新 {/* #updating-extensions */}

ストアからインストールした拡張機能は既定で自動更新されます。更新ファイルはバックグラウンドでダウンロードされ、次回起動時にプロジェクトを開く前に適用されます。通知のみにする場合や Beutl 本体の更新時のみ更新したい場合は、**設定 → 拡張機能** の[更新のタイミング](../settings/extension.md#update-timing)を変更してください。

更新通知は使用中の Beutl バージョンに対応する最新リリースを対象とし、詳細ページでも最初は同じリリースが選択されます（詳細ページの更新ボタンは、ユーザーが選択した対応リリースへ更新します）。新しいリリースが他バージョンの Beutl 専用である場合は更新通知は表示されません。

## 拡張機能の互換性

使用中の Beutl に存在しない API を必要とする拡張機能は、読み込み・インストール・更新が拒否されます。エラー通知の **詳細** から対象パッケージと互換性レポートを確認し、対応リリースを選択するか Beutl を更新してください。更新が拒否されても、既存のインストール済みバージョンはそのまま残ります。

互換性のないストアパッケージに新しい対応リリースが存在する場合、更新確認の完了後に個別エラーの代わりに **パッケージの更新が必要です。** という短い警告が 1 つ表示されます。**開く** を押すとライブラリを開いて更新確認を実行するため、すぐに更新できます。更新がないパッケージおよびサイドロードされたパッケージでは、従来どおり詳細なエラーが表示されます。

## 関連ドキュメント

- [ファイル](../reference/tool-tabs/file-browser.md)
- [パッケージの公開](../extensions/publish.md)

## ソース

- [`PackageKind.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageKind.cs)
- [`PackageInstaller.Data.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageInstaller.Data.cs)
- [`PackageDisplayNames.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Api/Services/PackageDisplayNames.cs)（パッケージ名）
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
