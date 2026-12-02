---
title: "LUT (Cubeファイル)"
description: "`.cube` ファイルから読み込んだ 3D LUT を適用します。"
sidebar_position: 20
---

# LUT (Cubeファイル)

`.cube` ファイルから読み込んだ 3D LUT を適用します。`強さ` で LUT 適用の強度を制御します。

## ライブラリでの場所

「ライブラリ」 → フィルターエフェクト → 色補正 → LUT (Cubeファイル)

## プロパティ

### ソース (Source)

適用する `.cube` LUT ファイル。

- **型:** `CubeSource?`
- **既定値:** なし (`null`)
- **アニメーション:** 不可

### 強さ (Strength)

LUT の混合比（0 で原画、100 でフル LUT）。

- **型:** `float`
- **既定値:** `100`
- **アニメーション:** 可
- **範囲:** `[0, 100]`

## ライブラリから LUT を選ぶ

`ソース` の行の **LUTライブラリ** ボタンを押すと、Beutl のホームディレクトリ（既定では `~/.beutl`）にある `luts` フォルダーと、追加したフォルダーの `.cube` ファイルを選ぶ画面が開きます。エフェクトを追加する選択画面と同じく、検索、ピン留め、一覧とタイルの切り替えができます。各タイルには、再生ヘッドの位置の要素のフレームにその LUT を適用した様子が表示されます。LUT として読み込めないファイルには理由が表示され、適用できません。ファイルを選ぶと、ファイル選択ダイアログと同じく 1 回の元に戻す操作で `ソース` が設定されます。

フォルダーは選択画面の **フォルダーを追加…** で追加します。行の ⋮ メニューの **LUTフォルダー** には追加したフォルダーが表示され、それぞれ **フォルダーを削除** で外せます。Beutl には LUT は付属していません。

## 使い方

`.cube` ファイルを `ソース` に割り当てます。フルでなく 50〜80% 程度の `強さ` から始めると自然になります。

## ソース

[`src/Beutl.Engine/Graphics/FilterEffects/LutEffect.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Graphics/FilterEffects/LutEffect.cs)

- [`CubeSourceEditor.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/PropertyEditors/Views/CubeSourceEditor.axaml) / [`CubeSourceEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/PropertyEditors/ViewModels/CubeSourceEditorViewModel.cs) / [`PropertyEditorMenu.axaml.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml.cs)（LUTライブラリ）
