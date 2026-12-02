---
title: エディター
description: エディター画面に関係する設定
---
![](_images/editor-settings.png)

プレビュー、トーンマッピング、ガイドの設定は [プレビュー](./preview.md) ページに、GPU、キャッシュ、プロキシの保存先の設定は [パフォーマンス](./performance.md) ページにあります。バージョン管理の設定は専用のページにあります。[バージョン管理](../reference/tool-tabs/version-control.md)を参照してください。

## 自動でシーンの長さを調整

オンにすると、要素を追加したとき、シーンの長さを調整する必要がある場合、自動で調整します。

## 自動保存

編集内容は変更の確定後に自動で保存されます。自動保存は常に有効で、以前の **自動保存を有効化** スイッチは削除されました。

完全に復元できなかった要素ファイルの保護については、[要素の編集](../get-started/edit-element.md#破損した要素の復旧)を参照してください。

## タイムラインのクリックで再生位置を移動

オンにすると、タイムラインのクリックで再生位置が移動します。オフにすると、再生位置は目盛りの操作かバーのドラッグでのみ移動します。タイムラインの何もない場所をうっかりクリックしても再生位置は動かず、何もない場所をそのままドラッグすると、修飾キーなしで要素を範囲選択します。[タイムライン](../reference/tool-tabs/timeline.md#選択)を参照してください。

デフォルト値は __"オン"__ です。

## 時刻の表示形式 {/* #time-display-format */}

プレビュー、タイムラインとグラフエディタの目盛り、マーカーの一覧で時刻を表示する形式です。プレビューの時刻を右クリックしても切り替えられます。

- 時間 (00:00:02.50): 時、分、秒と 100 分の 1 秒
- タイムコード (00:00:02:15) __(デフォルト値)__: 時、分、秒とフレーム
- フレーム番号 (75): タイムラインの先頭から数えたフレームの番号

29.97 fps と 59.94 fps のタイムコードは、ドロップフレームでフレームを数え、フレームの前にセミコロンを置きます（`00:01:00;02` など）。これにより、実際の時間とのずれは 2 フレーム以内に収まります。23.976 fps を含むほかのフレームレートでは、すべてのフレームを数えます。移動先の時刻は、表示されている形式のまま入力できます。[再生とプレイヘッドの移動](../reference/tool-tabs/timeline.md#再生とプレイヘッドの移動)を参照してください。

## タイムラインのサムネイルを既定で表示する

タイムラインの要素にフィルムストリップと波形を表示します。オフにするとサムネイルは表示されず、要素の右クリックメニューで **サムネイルを無効化** をオフにした要素にだけ表示されるので、メディアの多いタイムラインでも拡大縮小が軽くなります。要素ごとの設定はこの設定と異なる場合にだけ保存されるので、ほかの要素は設定の変更に従います。

デフォルト値は __"オン"__ です。

## タイムラインのレイヤーの高さ {/* #timeline-layer-height */}

タイムラインの行の高さです。[インラインアニメーション](../reference/tool-tabs/timeline.md#インラインアニメーション編集)のレイヤーも同じ高さになります。行を高くすると、フィルムストリップ、波形、インラインアニメーションのグラフが見やすくなります。

- 小 __(デフォルト値)__
- 中
- 大

## プロパティエディター

![](_images/property-editor.png)

### ポインターロックを有効化

プロパティエディターの数値ボックスやそのラベル、[カラーグレーディング](../reference/tool-tabs/color-grading.md)タブのカラーホイールなどで値をドラッグしている間、カーソルを隠し、ドラッグを始めた位置に戻します。Windows と macOS で動作します。

デフォルト値は __"オン"__ です。

## アイドル状態のプロジェクトをアンロード {/* #unload-idle-projects */}

Beutl では複数のプロジェクトを同時に読み込んでおけます。**アイドル状態のプロジェクトをアンロード** をオンにすると、バックグラウンドで開いているプロジェクトで **アイドル状態のプロジェクトをアンロードするまでの時間 (分)** のあいだ何も実行されなかったとき、編集内容を保存してからメモリから解放します。そのプロジェクトをもう一度選択すると、ファイルから読み込みます。

デフォルト値は __"オン"__、時間のデフォルト値は __"10"__ 分です。最短は 1 分です。

## ソース

- [`EditorConfig.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Configuration/EditorConfig.cs)
- [`EditViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/EditViewModel.cs)
- [`AutoSaveService.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor/AutoSaveService.cs)
- [`EditorSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl/Pages/SettingsPages/EditorSettingsPage.axaml)
- [`TimeDisplayFormat.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Configuration/TimeDisplayFormat.cs) / [`TimeDisplayFormatter.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.ProjectSystem/TimeDisplayFormatter.cs)
- [`PointerLockHelper.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Controls/PointerLockHelper.cs)
- [`EditorConfig.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Configuration/EditorConfig.cs) / [`EditorSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl/Pages/SettingsPages/EditorSettingsPage.axaml) / [`SettingsStrings.ja.resx`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Language/SettingsStrings.ja.resx)（タイムラインのレイヤーの高さ）
- [`EditorSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/EditorSettingsPage.axaml) / [`EditorConfig.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Configuration/EditorConfig.cs) / [`SettingsDialog.axaml.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsDialog.axaml.cs)（設定ダイアログのページ、アイドル状態のプロジェクト）
