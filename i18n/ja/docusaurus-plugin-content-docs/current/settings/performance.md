---
title: パフォーマンス
description: GPU、フレームキャッシュとノードキャッシュ、プロキシの保存先の設定
---

## GPU {/* #gpu */}

レンダリングに使用する GPU を選択します。**自動** **（既定値）** または検出された各 GPU から選べます。変更は Beutl の再起動後に反映されます。

## フレームキャッシュ

![](_images/frame-cache.png)

### フレームキャッシュを有効化

フレームキャッシュの有効／無効を切り替えます。

既定値: **オフ**

### 最大バイト数

フレームキャッシュの上限サイズ（メガバイト単位）を設定します。

既定値は .NET ランタイムが利用できるメモリの半分です。コンテナーやジョブのメモリ制限がある場合は、物理メモリではなくその制限値が基準になります。

### スケール

キャッシュをメモリへ保存する際の解像度を指定し、メモリ消費を抑えます。

- オリジナル
- プレビュー画面に合わせる **（既定値）**
- 二分の一
- 四分の一

:::tip
プレビュー画面のサイズがオリジナル以上の場合、解像度は縮小されません。
:::

### 色空間

キャッシュをメモリへ保存する際の色空間を指定し、メモリ消費を抑えます。

- RGBA **（既定値）**
- YUV

:::tip
YUV は I420 形式を使用します。
:::

## ノードキャッシュ

![](_images/node-cache.png)

### ノードキャッシュを有効化

ノードキャッシュの有効／無効を切り替えます。

既定値: **オフ**

:::caution
ノードキャッシュを有効にするとプレビューの描画結果が変わる場合があり、アニメーション中はほとんど効果が得られず逆に遅くなることもあります。書き出しでは常にキャッシュを使わないため、プレビューと書き出し結果が一致しない可能性があります。
:::

### 最大ピクセル数

このピクセル数を超えるノードはキャッシュ対象外になります。

既定値: **`1000000`**

### 最少ピクセル数

このピクセル数未満のノードはキャッシュ対象外になります。

既定値: **`1`**

## プロキシメディア

[プロキシメディア](../reference/tool-tabs/proxies.md)の保存先と容量を設定します。プレビューでプロキシを使うかどうかは[プレビュー](./preview.md#preview-source)ページで設定します。

### 保存場所

プロキシファイルの保存先フォルダーを指定します。既定は Beutl ホームディレクトリ内の `proxies` フォルダーです。変更は Beutl の再起動後に反映されます。

### 最大ストアサイズ

プロキシの合計保存容量の上限（GiB 単位）を設定します。上限を超えると、最後に使用されてから最も時間が経過したプロキシから自動で削除されます。

既定値: **`50`** GiB（設定範囲: 5〜500）。変更は Beutl の再起動後に反映されます。

### 既定のプリセット

プロキシタブを開いた際に初期選択される品質プリセットを設定します。

- プロキシ 1/2
- プロキシ 1/4 **（既定値）**
- プロキシ 1/8

## ソース

- [`PerformanceSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/PerformanceSettingsPage.axaml) / [`PerformanceSettingsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/SettingsPages/PerformanceSettingsPageViewModel.cs)
- [`EditorConfig.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Configuration/EditorConfig.cs) / [`ProxyStoreConfig.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Configuration/ProxyStoreConfig.cs) / [`GraphicsConfig.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Configuration/GraphicsConfig.cs)
