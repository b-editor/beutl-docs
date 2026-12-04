---
title: キャッシュ
description: 描画キャッシュの効果とプレビューを軽くするための設定を説明します
sidebar_position: 4
---

## キャッシュ

描画内容が変わっていない部分の描画結果を再利用することで、負荷の高いエフェクトを毎フレーム再計算するコストを抑えられます。

たとえば、静的な縁取りを持つ図形に影のアニメーションを付けた場合、図形と縁取りの結果を再利用しながら影だけを更新できます。フレーム間で変化する部分が少ないシーンほど、キャッシュの効果が高くなります。

## 設定

**設定 → パフォーマンス → ノードキャッシュ** で有効にできます。最大ピクセル数を大きくするとより大きな描画内容もキャッシュできますが、その分メモリ消費量が増えます。詳しくは[パフォーマンスの設定](../settings/performance.md#ノードキャッシュ)を参照してください。

## キャッシュ可能かの判断

キャッシュの更新は自動で管理されます。描画内容やエフェクトを編集したり、アニメーションで値が変化したりすると、影響を受ける部分だけが再描画されます。設定されたピクセル数の範囲外にある描画はキャッシュされないため、すべてのシーンで高速化されるわけではありません。

## ソース

- [`RenderNodeCache.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Engine/Graphics/Rendering/Cache/RenderNodeCache.cs)
- [`RenderNodeCacheLifecycle.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Engine/Graphics/Rendering/Cache/RenderNodeCacheLifecycle.cs)
