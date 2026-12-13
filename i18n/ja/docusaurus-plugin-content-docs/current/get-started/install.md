---
title: インストール
description: Beutlをインストール・更新する方法を説明します
sidebar_position: 1
---

このページでは、Beutl のインストール方法と更新手順を説明します。

以下の手順では、インストールする Beutl のバージョンを `{version}` と表記します。

## 動作環境 {/* #system-requirements */}

Beutl は x64 と ARM64 のコンピューターで動作します。x64 環境では、プロセッサーが x86-64-v2（CX16、POPCNT、SSE3、SSSE3、SSE4.1、SSE4.2）の命令セットに対応している必要があります。現在 Intel・AMD がサポートしているプロセッサーはすべて対応しており、非対応のプロセッサーは 2013 年ごろにサポートを終了しています。同梱の .NET 11 ランタイムがこれらの命令を[必要とする](https://learn.microsoft.com/dotnet/core/compatibility/jit/11/minimum-hardware-requirements)ため、2.0.0-preview.12 以降は非対応の x64 プロセッサーでは起動しません。ARM64 の要件に変更はありません。

## Windowsの場合

Windows 版は x64 と ARM64 の両方に対応しています。ARM64 デバイスでは、ファイル名に `arm64` が含まれるインストーラーを使用してください。

### スタンドアロンインストーラーを使う (おすすめ)

1. `beutl-standalone-setup.exe`（ARM64 の場合は `beutl-standalone-arm64-setup.exe`）をダウンロードして実行します。
2. 画面の案内に従ってインストールします。
3. `Beutl.exe` を起動します。

初回インストール時には、対象ユーザーの選択画面が表示されます。

- **現在のユーザー用にインストール**（推奨）: 管理者権限は不要で、`%LOCALAPPDATA%\Programs\Beutl` にインストールされます。
- **すべてのユーザー用にインストール**: 管理者権限が必要で、`Program Files` にインストールされます。

すでに Beutl がインストールされている場合は、既存のインストール先を引き継ぎ、選択画面は表示されません。

現在の配布パッケージには .NET ランタイムが同梱されています。軽量インストーラーおよびランタイム非同梱アーカイブの配布は終了しているため、以前の軽量版やポータブル版から更新する場合はスタンドアロンインストーラーをご利用ください。

## Debian・Ubuntuの場合

Debian パッケージは、Ubuntu 22.04・24.04・26.04 および Debian 12・13 に対応しています。

### Debianパッケージからインストール

1. x64 環境では `beutl_{version}_amd64.deb`、ARM64 環境では `beutl_{version}_arm64.deb` をダウンロードします。以下のコマンドのファイル名はダウンロードしたものに合わせてください。
2. 以下のコマンドを実行します。
```sh
sudo apt update
sudo apt install ./beutl_{version}_amd64.deb
```
3. これでインストールは完了です。

### 手動でインストール

1. アーキテクチャに合わせて `Beutl-linux-x64-standalone-{version}.zip` または `Beutl-linux-arm64-standalone-{version}.zip` をダウンロードして展開します。
2. `chmod` コマンドで `Beutl`、`Beutl.ExceptionHandler`、`Beutl.PackageTools.UI`、`Beutl.FFmpegWorker`、`Beutl.AgentToolkit.Mcp` に実行権限を付与します。
3. `Beutl` を起動します。

## Linux (Flatpak) の場合

Flatpak を利用すると、ディストリビューション固有のパッケージを用意せずに、幅広い Linux 環境へ Beutl をインストールできます。

:::note
Flathub リモートが設定された `flatpak` が必要です。初回インストール時に、Flathub から `org.gnome.Platform` 51 ランタイムが自動的に取得されます。
:::

1. リリースページから、x64 環境では `Beutl-{version}.flatpak`、ARM64 環境では `Beutl-arm64-{version}.flatpak` をダウンロードします。以下のコマンドのファイル名はダウンロードしたものに合わせてください。
2. 現在のユーザー向けにバンドルをインストールします。
```sh
flatpak install --user Beutl-{version}.flatpak
```
3. Beutl を起動します。
```sh
flatpak run net.beditor.Beutl
```

インストールが完了すると、デスクトップ環境のアプリケーションメニューにも Beutl が追加されます。

### Flatpak の更新

Beutl 内蔵の更新機能は、新しい Flatpak バンドルをダウンロードし、実行中のアーキテクチャおよび既存のインストール先（ユーザーまたはシステム）へ適用します。ほかの形式と同じくバックグラウンドでダウンロードされ（[Beutl を更新する](#beutl-を更新する)を参照）、準備完了の通知または更新ダイアログで **インストール** を選ぶと適用が始まります。ダイアログで **後で** を選んだ場合、ダウンロード済みのバンドルは Beutl を終了するまで保持され、[ステータス](../reference/index.md#アプリの状態)のポップアップから開く更新ダイアログで後からインストールできます。完了後、Beutl を再起動すると新しいバージョンが有効になります。preview.20 への更新では、GNOME 51 ランタイムも一度だけダウンロードします（インストール済みの場合を除き、約 166 MB）。

`flatpak install` や GNOME Software の既定である「すべてのユーザー向け」のインストールを更新する場合は、管理者認証が必要です。**インストール** を選ぶとパスワード入力画面が一度だけ表示されます。キャンセルまたは認証失敗となった場合は、**再試行** を選ぶか、**リリースノート** からバンドルをダウンロードして手動でインストールしてください。

## macOSの場合

1. `Beutl.osx_arm64.app.zip`（Apple シリコン）または `Beutl.osx_x64.app.zip`（Intel）をダウンロードします。
2. ダウンロードしたファイルをダブルクリックして展開します。
3. `Beutl.app` をダブルクリックして起動します。

## Beutl を更新する

起動時に新しいバージョンが見つかると、Beutl は編集作業を妨げずにバックグラウンドで更新をダウンロードします。このとき **リリースノート** 付きの通知 **アップデートをダウンロード中** が表示され、タイトルバーの[ステータス](../reference/index.md#アプリの状態)ボタンに進捗が表示されます。継続利用に必須のアップデートも同様にダウンロードされ、通知に **引き続き使用するにはアップグレードする必要があります** と表示されます。

ダウンロード前に確認したい場合は、設定の **情報** ページで **アップデートを自動でダウンロード** をオフにしてください。以後は **ダウンロード** と **リリースノート** のボタン付き通知が表示され、手動で開始できます。Beutl を複数起動している場合、自動ダウンロードを行うのは 1 つだけで、ほかのウィンドウには **ダウンロード** が表示されます。ステータスのポップアップから更新ダイアログを開け、**バックグラウンドへ** で閉じる、`Esc` でキャンセルする操作ができます。

更新の準備が完了すると、バージョン名とともに以下の選択肢が通知に表示されます。

- **再起動して更新**: Beutl を閉じて更新をインストールし、自動で再起動します。Windows ではウィザードを表示せず、進捗とエラーのみを表示して更新します。Debian パッケージでは代わりに **インストーラーを起動** が表示され、Beutl を閉じたあとターミナル上の `apt` で更新します（パスワード入力が必要です）。完了後に Beutl を起動し直してください。
- **終了時に更新**: 作業内容を保存して Beutl を終了したタイミングで更新をインストールします（再起動は行いません）。
- **リリースノート**: 通知を表示したまま、リリースページを開きます。

Flatpak 版では代わりに **インストール** と **リリースノート** が表示されます。詳しくは[Flatpak の更新](#flatpak-の更新)を参照してください。

拡張機能も同時に更新される場合は、**拡張機能2件も一緒に更新します。** のように件数が通知に表示されます。詳しくは[更新のタイミング](../settings/extension.md#update-timing)を参照してください。

インストールを見送った更新ファイルはキャッシュされるため、再起動後に同じ更新を準備しても再ダウンロードは行われません（Flatpak バンドルは再ダウンロードされます）。ダウンロードや準備に失敗した場合は、失敗した手順とともに **再試行** が通知とダイアログに表示されます。

新しく公開されたバージョンを初めて起動した際にも、リリースページを開ける **リリースノート** 付き通知が表示されます。

## 更新する前に

**2.0.0-preview.16 で保存したプロジェクトを開くには、2.0.0-preview.15 以降が必要です。** preview.14 以前へ戻す可能性がある場合は、preview.16 で保存する前にプロジェクトフォルダー全体をバックアップしてください。詳しくは[プロジェクトの構造](./project-structure.md#version-compatibility)を参照してください。

**x64 環境では、preview.12 以降 x86-64-v2 対応プロセッサーが必要です。** 詳しくは[動作環境](#system-requirements)を参照してください。

preview.16 へ更新した際は、以下の機能を使っている箇所を確認してください。

- **動画**: 速度にキーフレームを設定した動画は、速度カーブを正確に積分するようになったため、表示されるフレームがわずかに変わることがあります。詳しくは[動画](../reference/library/drawables/sources/video.md)を参照してください。
- **極座標**: 既定で出力範囲を調整するようになりました。また、上端から巻き始め、元画像の上端が円の外周に配置されます。詳しくは[極座標](../reference/library/filter-effects/polar-coordinates.md)を参照してください。
- **遅延アニメーション**: 「中央から」では各パーツの開始時刻が、「ランダム」では順序が変わる場合があります。詳しくは[遅延アニメーション](../reference/library/filter-effects/delay-animation.md)を参照してください。
- **プロキシ**: preview.15 から更新した場合は、プロキシを再生成してください。詳しくは[プロキシ](../reference/tool-tabs/proxies.md)を参照してください。

preview.15 への更新でも、既存プロジェクトの見た目が一部変わる場合があります。

- **[バックドロップ](../reference/library/drawables/sources/backdrop.md)を描画する要素同士（2 つの調整レイヤーなど）のトランジション**で、下にあるショット同士が滑らかにブレンドされるようになりました。各要素が自身の時刻における下層レイヤーを描画するため、境界で下のレイヤーが切り替わってもトランジションが途切れません。調整レイヤー間のフェードでは中間点が透明になり、**バッファをクリア** がオフのときにプッシュなどの移動系トランジションを使うと、下層レイヤーも一緒に移動します。詳しくは[トランジション](../reference/library/transitions/index.md#使い方)を参照してください。
- **[ポータル](../reference/library/portal/portal-object.md)で下層レイヤーを取り込むグループ同士のトランジション**も、同様にブレンドされます。
- **画像ブラシや 3D テクスチャに使用した SVG** は表示密度に合わせて描画されるようになり、以前より鮮明に表示されることがあります。詳しくは[SVG ファイル](../reference/library/drawables/sources/image.md#svg-ファイル)を参照してください。

キーフレームと式を併用できるようになりました。式を設定済みのプロパティにキーフレームを追加しても式は消えず、キーフレームがあるプロパティに式を設定してもキーフレームは保持されます。詳しくは[式](./keyframe.md#expressions)を参照してください。

Windows の **再起動して更新** は、ウィザードを表示せずに更新して自動再起動するようになりました（preview.15 への更新時のみ、旧バージョンがインストーラーを起動するためウィザードが表示されます）。新規インストールは既定で「現在のユーザー用」となり、既存の「すべてのユーザー用」環境はそのまま維持されます。詳しくは[Windowsの場合](#windowsの場合)を参照してください。

Windows 11 では、プレシジョンタッチパッドのピンチ操作で、macOS のトラックパッドと同様にタイムライン、グラフエディター、ノードグラフ、プレビュー、パスエディター、**無音区間で自動分割** の波形をズームできるようになりました。それ以外の領域ではピンチが `Ctrl` + ホイールとして扱われなくなり、意図せず数値が変わったりリストがスクロールしたりする動作を防ぎます（Windows 10 では引き続き `Ctrl` + ホイールとして動作します）。

AI コーディングエージェントを利用している場合は、更新後に [Beutl との連携を再インストール](../advanced/ai-agents.md)してください。

## ソース

- [`FlatpakUpdater.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/FlatpakUpdater.cs)
- [`AppUpdateController.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/AppUpdateController.cs) / [`StartupNotificationService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/StartupNotificationService.cs)
- [`UpdateDialogViewModel.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/ViewModels/Dialogs/UpdateDialogViewModel.cs)
- [`release.yml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/.github/workflows/release.yml)
- [`build-debian-package.yml`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/.github/workflows/build-debian-package.yml)
- [`build-flatpak-package.yml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/.github/workflows/build-flatpak-package.yml)
- [`Build.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/nukebuild/Build.cs)
- [`global.json`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/global.json)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Core/Serialization/FileFormat.cs)
- [`AppUpdateController.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Services/AppUpdateController.cs) / [`UpdateConfig.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Configuration/UpdateConfig.cs) / [`InformationPage.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Pages/SettingsPages/InformationPage.axaml)
- [`BitmapColorSpaceMapping.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Engine/Media/BitmapColorSpaceMapping.cs)
- [`CheckForUpdatesTask.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/StartupTasks/CheckForUpdatesTask.cs) / [`AppUpdateController.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/AppUpdateController.cs) / [`UpdateDialogViewModel.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/ViewModels/Dialogs/UpdateDialogViewModel.cs) / [`UpdateDownloadCache.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/UpdateDownloadCache.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Core/Serialization/FileFormat.cs) / [`ProxyStoreIndex.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Engine/Media/Proxy/ProxyStoreIndex.cs) / [`UpdateConfig.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Configuration/UpdateConfig.cs)
- [`LayerEffect.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Engine/Graphics/FilterEffects/LayerEffect.cs) / [`Clipping.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Engine/Graphics/FilterEffects/Clipping.cs)
- [`beutl-setup.iss`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/nukebuild/beutl-setup.iss) / [`UpdateDialogViewModel.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl/ViewModels/Dialogs/UpdateDialogViewModel.cs) / [`DebianPackageInstaller.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl/Services/DebianPackageInstaller.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Core/Serialization/FileFormat.cs) / [`ElementTransitions.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.ProjectSystem/ProjectSystem/ElementTransitions.cs) / [`NativeScrollInput.Windows.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/Helpers/NativeScrollInput.Windows.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Core/Serialization/FileFormat.cs)
- [`net.beditor.Beutl.yml`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/packages/flatpak/net.beditor.Beutl.yml)
