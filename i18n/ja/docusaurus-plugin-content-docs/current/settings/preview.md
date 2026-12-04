---
title: プレビュー
description: プレビューソース、HDRとトーンマッピング、ガイドの設定
---

## プレビューソース {/* #preview-source */}

プレビューで[プロキシメディア](../reference/tool-tabs/proxies.md)を使用するかを設定します。書き出しには常にオリジナルファイルが使われます。

- プロキシ優先 **（既定値）**
- オリジナル強制

## トーンマッピング

プレビューフレームをディスプレイへ表示する際のマッピング方法を設定します。メインプレビュー、[別画面のプレビュー](../reference/tool-tabs/preview-settings.md#show-the-preview-in-another-window)、スマホプレビューの SDR ストリームに反映され、書き出しには影響しません。

### HDRプレビュー

プレビューで HDR レンダリングを有効にし、HDR 対応ディスプレイ上で SDR の白を超える高輝度を表示します。トランスフォームハンドル、パスエディター、[ガイド](#ガイド)、切り抜き枠、拡大・移動、クリック・ドラッグ・ホイール・右クリックメニューなど、操作は SDR プレビューと同じです。macOS ではディスプレイのネイティブピクセル密度で描画されます。

既定値: **オフ**

### トーンマッピング

ディスプレイで表現しきれない高輝度・広色域の値をどのように収めるかを選択します。

- 自動 **（既定値）**
- なし
- Reinhard
- ACES
- Hable
- ディスプレイに合わせる

**自動** は、HDR 表示可能なディスプレイ上で HDR プレビューを使っているときは **ディスプレイに合わせる** として動作し、それ以外（SDR プレビュー、スマホプレビューの SDR ストリーム、SDR ディスプレイ上の HDR プレビュー）では **なし** として動作します。macOS ではウィンドウを別ディスプレイへ移動しても自動で追従し、Windows では SDR モードのディスプレイを SDR として扱います。

**ディスプレイに合わせる** は、チャンネル単位のクリップや全体の圧縮を行う他モードと異なり、ディスプレイの表現範囲を超える部分だけを滑らかにロールオフして色相を保ちます。色域外の色は同輝度のグレー方向へ寄せ、色域内の色はそのまま維持します。素材はピーク 1000 nit、基準白 203 nit として扱われます。

| プレビュー | ハイライト | 色 |
|------------|------------|----|
| macOS の HDR プレビュー | Core Animation が現在のヘッドルームに合わせてトーンマッピングし、輝度変更にも追従します。 | ディスプレイ固有の色域に合わせます（P3 画面では P3 表示）。 |
| Windows の HDR プレビュー（HDR モード） | ディスプレイのピーク輝度、または設定した **ディスプレイのピーク輝度** へロールオフします。 | ディスプレイの原色に合わせます。 |
| Windows の HDR プレビュー（HDR モード以外） | ディスプレイの白へロールオフします。 | SDR モードでは sRGB、自動カラーマネジメント有効時はディスプレイの原色に合わせます。 |
| Linux の HDR プレビュー | ディスプレイのヘッドルームが取得できないためそのまま出力します。 | そのまま維持します。 |
| HDR プレビューなし、HDR 非対応サーフェス、スマホプレビューの SDR ストリーム | SDR の白へロールオフします。 | sRGB に合わせます。 |

:::note
**自動** が HDR ディスプレイのみで **ディスプレイに合わせる** を有効にするのは、ヘッドルームのないディスプレイではロールオフ曲線によって SDR の白も約 0.78 まで下がり、SDR プロジェクトが書き出しより暗く見えてしまうためです。旧バージョンで保存された既定値の **なし** は **自動** として読み込まれます。
:::

Windows の HDR ディスプレイでは、いずれのモードでも基準白がディスプレイの SDR 白レベルに合わせて表示されるため、エディター UI の白と揃います。

### 露出

トーンマッピングの露出を `-5`〜`5` の範囲で調整します。

既定値: **`0`**

### ディスプレイのピーク輝度（nit）

Windows の HDR ディスプレイで、**ディスプレイに合わせる** がハイライトを収める目標ピーク輝度を手動指定します（正しいピーク輝度を報告しないモニター向け）。`0` を指定すると Windows の報告値を使用します（設定範囲: `0`〜`10000`）。説明欄にモニターからの報告値、または HDR モードでない旨が表示されます。

Windows のみ表示。既定値: **`0`**

## ガイド

プレビュー上に重ねるセーフエリアと構図ガイドの設定です。[プレビュー設定](../reference/tool-tabs/preview-settings.md#ガイド)タブと連動しており、各ガイドの詳細はそちらで確認できます。

- **ガイドを表示**: すべてのガイドを一括でオン／オフします。既定値: **オフ**。
- **表示するガイド**: タイトルセーフ、アクションセーフ、三分割線、中心十字、対角線、カスタムグリッド、アスペクト比。
- **ガイドの色**、**ガイドの不透明度**、**グリッドの列数**、**グリッドの行数**、**アスペクト比の枠**。

## ソース

- [`PreviewSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/PreviewSettingsPage.axaml) / [`EditorConfig.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Configuration/EditorConfig.cs) / [`ExportRendererFactory.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor/Models/ExportRendererFactory.cs)（書き出しはオリジナルのメディアを使用）
- [`VulkanSwapchainRenderer.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Graphics/Backend/Vulkan/VulkanSwapchainRenderer.cs)
- [`WindowsDisplayLuminance.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Graphics/Backend/Vulkan/WindowsDisplayLuminance.cs)
- [`HdrBitmapView.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Controls/HdrBitmapView.cs)
- [`HdrOverlay.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Controls/HdrOverlay.cs)
