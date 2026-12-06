---
title: "ドックレイアウト"
description: "現在のタブ配置に名前を付けて保存し、任意のシーンに適用します。"
sidebar_position: 18
---

# ドックレイアウト

**現在のツールタブの配置** に名前を付けて保存し、あとから呼び出せるタブです。保存したレイアウトはシーンごとではなくユーザーごとに保存されるため、あるシーンで保存したレイアウトを、別のプロジェクトの別のシーンにも適用できます。

## タブの特徴

- **初期状態で開く**: いいえ
- **複数インスタンスを許可**: いいえ

## 開き方

メニューバーの **「表示」→「ドックレイアウトを管理」**、または **「表示」→「ツール」→「ドックレイアウト」** から開きます。

## レイアウト

- **現在のレイアウトを保存（上部の `+` ボタン）**: 名前の入力欄が開き（候補があらかじめ入力されています）、その名前で現在の配置を保存します。既存のレイアウトと同じ名前で保存すると上書きされます。
- **ドックレイアウトをリセット（上部）**: 現在のシーンのタブ配置を初期状態に戻します。**「表示」→「ドックレイアウトをリセット」** と同じです。
- **組み込み**: Beutl に付属する **横長**・**縦長**・**エージェント** のレイアウトで、[新規プロジェクト](../../get-started/create-project.md#dock-layouts)で選べるものと同じです。各行に **「ドックレイアウトを適用」** ボタンがあります。組み込みのレイアウトは名前の変更や削除ができません。
- **保存済みレイアウト**: 保存済みレイアウトが 1 行ずつ並びます。行にマウスを乗せる（または選択する）と、**「ドックレイアウトを適用」「名前を変更」「削除」** のボタンが現れます。

## レイアウトを適用する

行の **「ドックレイアウトを適用」** ボタンをクリックするか、行をダブルクリックします。**「表示」→「ドックレイアウトを適用」** には組み込みのレイアウトが並び、区切り線の下に保存済みレイアウトが続くので、このタブを開かずに切り替えられます。コマンドパレットの **ドックレイアウトを適用** にも両方が並び、組み込みのレイアウトには **組み込み** と表示されます。

レイアウトを適用すると、現在のエディターのタブが置き換わります。開いていたタブは閉じられ、レイアウトが指定するタブが新しく開かれます。

レイアウトによって、[プロジェクト一覧](../../get-started/create-project.md#project-list)を開くかどうかも決まります。**横長** と **縦長** は閉じ、**エージェント** は開きます。保存済みレイアウトは保存したときにプロジェクト一覧が開いていたかを記録し、適用するとその状態に戻します。preview.18 より前に保存したレイアウトでは、プロジェクト一覧はそのままです。

:::note
保存されるのは配置だけです。どのタブが開いていて、どこにドッキングし、ペインがどう分割されているか、が対象になります。選択中の要素や検索ボックスの内容といったタブごとの状態は、取得元のシーンに属する情報なので、レイアウトには保存されません。
:::

## 保存場所

保存したレイアウトは、Beutl のホームディレクトリ（既定では `~/.beutl`）の `dock-layout-presets.json` に書き込まれ、同じマシンのすべてのプロジェクトで共有されます。[設定の同期](../../settings/settings-sync.md)がオンのときは、**ドックレイアウト** のカテゴリでほかのパソコンにも同期されます。

## 既定のレイアウト

新しいシーンは 2 種類の既定配置のいずれかから始まります。どちらになるかはシーンのフレームサイズで決まり、横長なら横向き用のレイアウト、幅より高さが大きい場合は縦長専用のレイアウトが使われます。

## ソース

- [`DockLayoutTabExtension.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor.Components/DockLayoutTab/DockLayoutTabExtension.cs)
- [`DockLayoutViewModel.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor.Components/DockLayoutTab/ViewModels/DockLayoutViewModel.cs)
- [`DockLayoutPresetService.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor.Components/DockLayoutTab/DockLayoutPresetService.cs)
- [`DockLayoutView.axaml`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor.Components/DockLayoutTab/Views/DockLayoutView.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor.Components/DockLayoutTab/Views/DockLayoutView.axaml.cs)
- [`WindowCommands.Menu.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/WindowCommands.Menu.cs)（**「表示」→「ドックレイアウトを適用」**） / [`DockLayoutTabExtension.Commands.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/DockLayoutTab/DockLayoutTabExtension.Commands.cs)（コマンドパレット）
- [`BuiltInDockLayout.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/DockLayoutTab/BuiltInDockLayout.cs) / [`DockLayoutProjectList.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/DockLayoutTab/DockLayoutProjectList.cs)（プロジェクト一覧）
