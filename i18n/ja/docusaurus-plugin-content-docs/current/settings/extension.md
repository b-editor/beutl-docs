---
title: 拡張機能
description: 拡張機能の設定
---
![](_images/extension-settings.png)

## 更新のタイミング {/* #update-timing */}

ストアからインストールした拡張機能の更新タイミングを設定します。自動更新は次回起動時にプロジェクトを開く前に適用されます。

- **通知のみ**: 起動時に更新を確認し、**パッケージの更新が利用可能です。** と通知します。**開く** を押すと **拡張機能** ウィンドウの **ライブラリ** が開き、手動で更新できます。
- **Beutl本体と一緒に更新**: [本体の更新](../get-started/install.md#beutl-を更新する)を準備する際に対応する拡張機能もダウンロードし、新バージョンの起動時に適用します（準備完了通知に件数が表示されます）。手動で本体を更新した場合は初回起動時に確認し、本体更新がない間は **通知のみ** と同様に動作します。
- **常に自動更新** **（既定値）**: 起動時、この項目を選択したとき、および実行中の 6 時間ごとに更新を自動ダウンロードします。

拡張機能は起動する Beutl バージョンに対応するリリースのみへ更新され、ダウンロード後にストア公開のダイジェストで検証されます。ライセンス同意が必要な拡張機能、および素材・テンプレートは手動更新となります。起動時に自動更新が完了すると **拡張機能を自動更新しました** と通知されます。

![](_images/decoder-priority-settings.png)

デコーダーの優先順位を変更します。リストの上にあるデコーダーほど優先されます。

## 開発ビルド {/* #development-builds */}

エージェントや開発者が、拡張機能の開発中にビルドフォルダーから読み込んだものは **開発ビルド** に一覧表示されます。このセクションは該当するビルドがあるときだけ、このコンピューターの設定でのみ表示されます。各行に拡張機能の名前とビルドしたフォルダーが表示され、**削除** するまで Beutl の起動のたびに読み込まれます。削除すると、読み込まれているビルドはアンロードされ、開いているシーン内のオブジェクトはプレースホルダーとして残り、それを使っていたシーンの元に戻す履歴は消去され、Beutl が作ったコピーは削除されます。次に `reload_extension` を呼び出すと拡張機能は戻るため、確認は表示されません。ビルドし直しただけでは読み込まれません。

## 拡張機能の設定

各拡張機能の個別設定を変更します。

### FFmpeg Decoder

![](_images/ffmpeg-decoder-settings.png)

#### ThreadCount

デコードに使用するスレッド数を指定します。

- `0` 未満: デバイスのスレッド数（最大 16）を使用します。
- `0`: FFmpeg がスレッド数を自動検出します。

既定値: **`-1`**

#### Acceleration

デコードに使用するハードウェアアクセラレーションを選択します。

- Software **（既定値）**
- Auto
- VDPAU
- CUDA
- VAAPI
- DXVA2
- QSV
- VideoToolbox
- D3D11VA
- DRM
- OpenCL
- MediaCodec
- Vulkan

### Media Foundation デコーディング

![](_images/media-foundation-decoder-settings.png)

#### DXVA2を使う

DirectX Video Acceleration 2.0 を使用して動画を高速にデコードします。

既定値: **オン**

#### 動画ストリームのシーク閾値

このフレーム数を超えて離れたフレームを読み込む際にシークします。

既定値: **`30`**

#### 音声ストリームのシーク閾値

このサンプル数を超えて離れたサンプルを読み込む際にシークします。

既定値: **`30000`**

#### キャッシュするフレーム数

既定値: **`4`**

#### キャッシュするサンプル数

既定値: **`20`**

## ソース

- [`ExtensionsSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl/Pages/SettingsPages/ExtensionsSettingsPage.axaml) / [`ExtensionsStrings.resx`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl.Language/ExtensionsStrings.resx)（**開発ビルド**）
- [`FFmpegDecodingSettings.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.FFmpeg.Core/Decoding/FFmpegDecodingSettings.cs)
- [`UpdateConfig.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Configuration/UpdateConfig.cs) / [`ExtensionsSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Pages/SettingsPages/ExtensionsSettingsPage.axaml)
- [`CheckForPackageUpdatesTask.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/StartupTasks/CheckForPackageUpdatesTask.cs) / [`LoadInstalledExtensionTask.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/StartupTasks/LoadInstalledExtensionTask.cs)
- [`PackageManager.ExtensionUpdates.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Api/Services/PackageManager.ExtensionUpdates.cs) / [`PackageInstaller.ExtensionUpdates.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Api/Services/PackageInstaller.ExtensionUpdates.cs)
