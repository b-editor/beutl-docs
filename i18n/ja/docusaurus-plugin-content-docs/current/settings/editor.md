---
title: エディター
description: エディター画面に関係する設定
---
![](_images/editor-settings.png)

プレビュー、トーンマッピング、ガイドの設定は [プレビュー](./preview.md) ページに、GPU、キャッシュ、プロキシの保存先の設定は [パフォーマンス](./performance.md) ページにあります。バージョン管理の設定は専用のページにあります。[バージョン管理](../reference/tool-tabs/version-control.md)を参照してください。

## 自動でシーンの長さを調整

オンにすると、要素を追加した際に必要に応じてシーンの長さを自動で拡張します。

## 自動保存

変更が確定されると自動で保存されます。自動保存は常時有効であり、以前の **自動保存を有効化** スイッチは廃止されました。

完全に復元できなかった要素ファイルの保護については、[要素の編集](../get-started/edit-element.md#破損した要素の復旧)を参照してください。

## タイムラインのクリックで再生位置を移動

オンにすると、タイムライン上のクリックで再生位置が移動します。オフにすると目盛り操作または再生バーのドラッグでのみ移動するようになり、余白の誤クリックで再生位置が動かず、修飾キーなしでそのまま範囲選択できます。詳しくは[タイムライン](../reference/tool-tabs/timeline.md#選択)を参照してください。

既定値: **オン**

## 時刻の表示形式 {/* #time-display-format */}

プレビュー、タイムライン・グラフエディターの目盛り、マーカー一覧における時刻の表示形式を設定します。プレビュー上の時刻を右クリックしても切り替えられます。

- **時間 (`00:00:02.50`)**: 時・分・秒・100 分の 1 秒
- **タイムコード (`00:00:02:15`)** **（既定値）**: 時・分・秒・フレーム
- **フレーム番号 (`75`)**: タイムライン先頭からのフレーム数

29.97 fps および 59.94 fps のタイムコードではドロップフレーム方式が採用され、フレームの前にセミコロン（`00:01:00;02` など）が付くことで実時間とのずれを 2 フレーム以内に保ちます。23.976 fps を含むその他のフレームレートは全フレームを数えます。移動先を入力するときも表示中の形式で指定できます（[再生とプレイヘッドの移動](../reference/tool-tabs/timeline.md#再生とプレイヘッドの移動)を参照）。

## タイムラインのサムネイルを既定で表示する

タイムライン上の要素にフィルムストリップや波形を表示します。オフにすると、右クリックメニューで **サムネイルを無効化** を解除した要素のみ表示されるようになり、メディアが多いタイムラインでも拡大縮小が軽快になります。要素個別の設定はこの設定と異なる場合のみ保存されるため、未変更の要素はこの設定に自動で追従します。

既定値: **オン**

## タイムラインのレイヤーの高さ {/* #timeline-layer-height */}

タイムラインおよび[インラインアニメーション](../reference/tool-tabs/timeline.md#インラインアニメーション編集)の行の高さを設定します。高くするとフィルムストリップ・波形・アニメーション曲線が見やすくなります。

- 小 **（既定値）**
- 中
- 大

## プロパティエディター

![](_images/property-editor.png)

### ポインターロックを有効化

プロパティエディターの数値ボックスやラベル、[カラーグレーディング](../reference/tool-tabs/color-grading.md)のカラーホイールをドラッグしている間カーソルを非表示にし、離したときに元の位置へ戻します。Windows と macOS に対応しています。

既定値: **オン**

## アイドル状態のプロジェクトをアンロード {/* #unload-idle-projects */}

Beutl では複数プロジェクトを同時に読み込めます。**アイドル状態のプロジェクトをアンロード** をオンにすると、バックグラウンドのプロジェクトで **アイドル状態のプロジェクトをアンロードするまでの時間 (分)** の間操作がなかった際に、変更を保存してメモリから解放します。再度選択するとファイルから読み込み直します。

既定値: **オン**、**10** 分（最短 1 分）。

## ソース

- [`EditorConfig.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Configuration/EditorConfig.cs)
- [`EditViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/EditViewModel.cs)
- [`AutoSaveService.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor/AutoSaveService.cs)
- [`EditorSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl/Pages/SettingsPages/EditorSettingsPage.axaml)
- [`TimeDisplayFormat.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Configuration/TimeDisplayFormat.cs) / [`TimeDisplayFormatter.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.ProjectSystem/TimeDisplayFormatter.cs)
- [`PointerLockHelper.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Controls/PointerLockHelper.cs)
- [`EditorConfig.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Configuration/EditorConfig.cs) / [`EditorSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl/Pages/SettingsPages/EditorSettingsPage.axaml) / [`SettingsStrings.ja.resx`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Language/SettingsStrings.ja.resx)（タイムラインのレイヤーの高さ）
- [`EditorSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/EditorSettingsPage.axaml) / [`EditorConfig.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Configuration/EditorConfig.cs) / [`SettingsDialog.axaml.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsDialog.axaml.cs)（設定ダイアログのページ、アイドル状態のプロジェクト）
