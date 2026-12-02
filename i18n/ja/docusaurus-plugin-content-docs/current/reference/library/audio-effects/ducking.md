---
title: "ダッキング"
description: "選んだレイヤーの音声がしきい値を超えている間、このサウンドの音量を下げます。"
sidebar_position: 12
---

# ダッキング

ほかのレイヤーで音声が鳴っている間、このエフェクトを付けたサウンドの音量を下げます。たとえば、ナレーションの間だけ BGM を下げるときに使います。音量を下げるきっかけにするレイヤーを `ソースレイヤー` で選びます。そのうち最も大きい音が `しきい値` を超えている間、サウンドは `減衰量` だけ下がります。`アタック` と `リリース` で、下がる速さと戻る速さを調整します。

## ライブラリでの場所

「ライブラリ」 → 音声エフェクト → ダイナミクス → ダッキング

## プロパティ

### ソースレイヤー (SourceLayers)

この音声の音量を下げるきっかけとなるレイヤーです。エディターには、シーンのほかのレイヤーがチェックボックス付きで一覧表示されます。名前のないレイヤーは **レイヤー** と番号で表示されます。エフェクト自身のレイヤーは表示されません。いくつでもチェックできます。エフェクトはレイヤーそのものを覚えているので、レイヤーを別の行に移動しても選択は保たれます。どのレイヤーもチェックしていないときは、何もしません。

- **型:** `IList<Reference<TimelineLayer>>`
- **既定値:** チェックなし
- **アニメーション:** 不可

### しきい値 (dBFS) (Threshold)

ソースレイヤーのうち最も大きい音がこの値を超えると、ダッキングが始まります。

- **型:** `float`
- **既定値:** `-24`
- **アニメーション:** 可
- **範囲:** `[-80, 0]`

### 減衰量 (dB) (Reduction)

ダッキング中に、このサウンドの音量をどれだけ下げるかを指定します。

- **型:** `float`
- **既定値:** `12`
- **アニメーション:** 可
- **範囲:** `[0, 60]`

### アタック (ms) (Attack)

ソースの音量がしきい値を超えてから、指定の減衰量に達するまでの時間です。

- **型:** `float`
- **既定値:** `30`
- **アニメーション:** 可
- **範囲:** `[0, 1000]`

### リリース (ms) (Release)

ソースの音が小さくなってから、元の音量に戻るまでの時間です。

- **型:** `float`
- **既定値:** `250`
- **アニメーション:** 可
- **範囲:** `[0, 5000]`

## 補足

- 各時点で、ソースレイヤーのうち最も大きい音で判定します。ソースレイヤーの音量を足し合わせることはしません。
- 音声をミュートしたレイヤーや、ソロで除外されたレイヤーのように聞こえないレイヤーでは、音量は下がりません。
- 2 つのダッキングがソースレイヤーを通じて互いの音量を下げ合う場合、その循環は無視され、ほかのソースはそのまま働きます。
- プレビューと書き出しで同じ結果になります。

## 使い方

BGM にダッキングを追加し、`ソースレイヤー` でナレーションのレイヤーをチェックします。小さな声で BGM が下がらないときは `しきい値` を下げ、フレーズの合間で BGM が戻るのが早すぎるときは `リリース` を長くします。

## ソース

- [`DuckingEffect.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.ProjectSystem/ProjectSystem/DuckingEffect.cs) / [`DuckingNode.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Audio/Graph/Nodes/DuckingNode.cs) / [`Composer.Ducking.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Audio/Composing/Composer.Ducking.cs)
- [`DuckingSourceLayersEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/PropertyEditors/ViewModels/DuckingSourceLayersEditorViewModel.cs)
