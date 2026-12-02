---
title: パフォーマンス
description: GPU、フレームキャッシュとノードキャッシュ、プロキシの保存先の設定
---

## GPU {/* #gpu */}

レンダリングに使用するGPUを選択します。一覧には **自動** __(デフォルト値)__ と、Beutlが見つけた各GPUが表示されます。変更はBeutlの再起動後に反映されます。

## フレームキャッシュ

![](_images/frame-cache.png)

### フレームキャッシュを有効化

オンにすると、フレームキャッシュが有効になります。

デフォルト値は __"オフ"__ です。

### 最大バイト数

このバイト数 (メガバイト数) を超えないようにキャッシュ数を調整します。

デフォルト値は .NET ランタイムが利用できるメモリの半分です。コンテナーやジョブのメモリ制限が設定されている場合は、デバイスの物理メモリではなく、その制限を反映します。

### スケール

キャッシュをメモリに保存するとき、メモリ容量を節約するため、この設定を使用して解像度を下げます。

- オリジナル
- プレビュー画面に合わせる __(デフォルト値)__
- 二分の一
- 四分の一

:::tip
プレビュー画面のサイズがオリジナルサイズ以上の場合、解像度はそのままになります。
:::

### 色空間

キャッシュをメモリに保存するとき、メモリ容量を節約するため、この設定を使用して色空間を変更します。

- RGBA __(デフォルト値)__
- YUV

:::tip
YUVはI420を使用します。
:::


## ノードキャッシュ

![](_images/node-cache.png)

### ノードキャッシュを有効化

オンにすると、ノードキャッシュが有効になります。

デフォルト値は __"オフ"__ です。

:::caution
ノードキャッシュを有効にすると、プレビューの描画結果が変わることがあります。アニメーション中はほとんど効果がなく、かえって遅くなる場合があります。書き出しは常にキャッシュを使わないため、プレビューと書き出しの結果が一致しないことがあります。
:::

### 最大ピクセル数

このピクセル数を超えるノードはキャッシュされません。

デフォルト値は __"1000000"__ です。

### 最少ピクセル数

このピクセル数未満のノードはキャッシュされません。

デフォルト値は __"1"__ です。

## プロキシメディア

ここでは、[プロキシメディア](../reference/tool-tabs/proxies.md)の保存先に関する設定を変更できます。プレビューでプロキシを使うかどうかは、[プレビュー](./preview.md#preview-source)ページで設定します。

### 保存場所

プロキシファイルは、このフォルダーに保存されます。

既定の保存先は、Beutlのホームディレクトリ内にある `proxies` フォルダーです。変更はBeutlの再起動後に反映されます。

### 最大ストアサイズ

ストアがこのサイズ (GiB) を超えると、Beutlが最も使われていないプロキシから削除します。

デフォルト値は __"50"__ GiB です (設定可能範囲: 5〜500)。変更はBeutlの再起動後に反映されます。

### 既定のプリセット

プロキシツールタブで最初に選択される品質プリセットを設定します。

- プロキシ 1/2
- プロキシ 1/4 __(デフォルト値)__
- プロキシ 1/8

## ソース

- [`PerformanceSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/PerformanceSettingsPage.axaml) / [`PerformanceSettingsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/SettingsPages/PerformanceSettingsPageViewModel.cs)
- [`EditorConfig.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Configuration/EditorConfig.cs) / [`ProxyStoreConfig.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Configuration/ProxyStoreConfig.cs) / [`GraphicsConfig.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Configuration/GraphicsConfig.cs)
