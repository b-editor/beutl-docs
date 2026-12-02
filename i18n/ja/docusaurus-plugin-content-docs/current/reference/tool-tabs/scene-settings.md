---
title: "シーン設定"
description: "シーン設定タブの役割と主な使い方を説明します。"
sidebar_position: 6
---

# シーン設定

開いているシーンの **解像度・開始時間・長さ・レイヤー数・フレームレート・サンプルレート・音声チャンネル・マスター音量** など、シーン全体に関わる設定を行うタブです。プロジェクト内のシーンはそれぞれ独自の値を持ちます。
入力した値はそのままシーンに反映されるのではなく、**「適用」ボタンを押したタイミング** でまとめて反映されます。

## タブの特性

- **デフォルトで開く**: いいえ
- **複数同時に開く**: できない

## 開き方

シーン設定タブは「表示」→「ツール」のメニューには現れません。次のいずれかの方法で開きます。

- メニューバーの **「シーン」→「シーン設定」**
- タイムラインの何もない場所を右クリックして表示されるメニューの **「シーン設定」**

すでに開いている場合は、そのタブが選択された状態になります。

![シーンのサイズ・長さ・レイヤー数と適用ボタン](_images/scene-settings.png)

## 画面構成

設定項目が縦に並び、最下部に **「適用」** と **「変更を破棄」** のボタンが配置されています。

- **サイズ**: シーンの幅と高さ（ピクセル単位）。
- **開始時間**: シーンの開始時刻。`hh:mm:ss` 形式の文字列で指定します。
- **継続時間**: シーンの尺。`hh:mm:ss` 形式の文字列で指定します。
- **レイヤーの数**: タイムラインで使用できるレイヤーの最大数。
- **フレームレート**: シーンのフレームレート（fps）。候補（`23.976`、`24`、`25`、`29.97`、`30`、`50`、`59.94`、`60`）から選ぶか、整数、`30000/1001` のような分数、小数を入力します。`29.97` のように NTSC のレートに近い小数は、そのレート（`30000/1001`）として扱われます。
- **サンプルレート**: シーンの音声をミックスするレート（Hz）。プレビューの音声と、新しい出力設定の既定値に使われます。
- **音声チャンネル**: シーンをミックスするスピーカー配置。**モノラル**、**ステレオ**、**5.1ch サラウンド**、**7.1ch サラウンド** から選びます。[マルチチャンネル音声](../../get-started/multichannel-audio.md)を参照してください。
- **マスター音量 (%)**: シーンのミックス全体の音量をパーセントで指定します（既定は `100`）。マスターリミッターの前にかかり、プレビュー、書き出し、ほかのシーンに埋め込んだときのすべてに適用されます。再生中のプレビューは、再生を止めずに変更を反映します。
- **適用**: 入力中の値をシーンに反映します。すべての項目が有効な値になっているときだけ押せます。
- **変更を破棄**: 入力中の値を、現在シーンに保存されている値に戻します。

## 入力値の制約

各項目には次の制約があります。条件を満たさないとエラー表示になり、「適用」ボタンが押せません。

- **幅 / 高さ / レイヤーの数 / サンプルレート**: 1 以上の整数
- **開始時間**: `hh:mm:ss` 形式で解釈できる時間。0 以上であること。
- **継続時間**: `hh:mm:ss` 形式で解釈できる時間。0 より大きいこと。
- **フレームレート**: 0 より大きい数または分数
- **マスター音量**: 0 以上

## 適用と履歴

「適用」を押したときに、サイズ・開始時間・長さ・フレームレート・サンプルレート・音声チャンネル・マスター音量のいずれかが変更されていれば、その変更は 1 回の操作として **取り消し（Undo）/ やり直し（Redo）** の履歴に記録されます。マスター音量以外の変更では、先に再生を一時停止します。レイヤー数の変更は履歴には残らず、即座に反映されます。これらの設定はシーンごとのものなので、プロジェクト内のほかのシーンはそれぞれの値を保ちます。

## 関連ドキュメント

- [プロジェクトを作成する](../../get-started/create-project.md)
- [プロジェクトの構造](../../get-started/project-structure.md)
- [タイムライン](./timeline.md)

## ソース

- [`SceneSettingsTabExtension.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor.Components/SceneSettingsTab/SceneSettingsTabExtension.cs)
- [`SceneSettingsTabViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/SceneSettingsTab/ViewModels/SceneSettingsTabViewModel.cs) / [`FrameRateText.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/Helpers/FrameRateText.cs)
- [`SceneSettingsTabView.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/SceneSettingsTab/Views/SceneSettingsTabView.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor.Components/SceneSettingsTab/Views/SceneSettingsTabView.axaml.cs)
- [`SceneSettingsService.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor/Services/SceneSettingsService.cs) / [`Scene.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.ProjectSystem/ProjectSystem/Scene.cs)
- [`MenuBarViewModel.Scene.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl/ViewModels/MenuBarViewModel.Scene.cs)（メニューからの起動）
