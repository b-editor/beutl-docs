---
title: プレビュー
description: プレビューソース、HDRとトーンマッピング、ガイドの設定
---

## プレビューソース {/* #preview-source */}

プレビューで[プロキシメディア](../reference/tool-tabs/proxies.md)を使用するかどうかを設定します。書き出しには常にオリジナルのファイルを使います。

- プロキシ優先 __(デフォルト値)__
- オリジナル強制

## トーンマッピング

プレビューでフレームをディスプレイに合わせる方法を設定します。プレビュー、[別画面のプレビュー](../reference/tool-tabs/preview-settings.md#show-the-preview-in-another-window)、スマホプレビューの SDR ストリームに影響し、書き出しには影響しません。

### HDRプレビュー

プレビューに HDR レンダリングを使い、余裕のあるディスプレイでは SDR の白を超える値を表示します。HDR プレビューは SDR のプレビューと同じように使えます。トランスフォームハンドル、パスエディタ、[ガイド](#ガイド)、切り抜きの枠がフレームに重なって表示され、フレームの拡大・移動ができ、クリック、ドラッグ、ホイール、右クリックメニューも使えます。macOS ではディスプレイのデバイスピクセルで描画します。

デフォルト値は __"オフ"__ です。

### トーンマッピング

ディスプレイで表示できない値をプレビューでどう合わせるかを選びます。

- 自動 __(デフォルト値)__
- なし
- Reinhard
- ACES
- Hable
- ディスプレイに合わせる

__自動__ は、HDR プレビューを HDR を表示できるディスプレイに表示しているときは __ディスプレイに合わせる__、それ以外（SDR のプレビュー、スマホプレビューの SDR ストリーム、SDR ディスプレイ上の HDR プレビュー）では __なし__ として動作します。macOS ではプレビューがある画面に従い、ウィンドウを別の画面へ移したときも追従します。Windows では SDR モードのディスプレイを SDR として扱います。

__ディスプレイに合わせる__ は、ディスプレイで表示できない部分だけを丸めて色相を保ちます。ほかのモードはチャンネルごとにクリップするか、全体の範囲を圧縮します。ディスプレイの色域の外にある色は、その色の輝度のグレーに向かって移動し、表示できる色は変わりません。素材のピークは 1000 nit、基準の白は 203 nit として扱います。

| プレビュー | ハイライト | 色 |
|------------|------------|----|
| macOS の HDR プレビュー | Core Animation が画面の現在の余裕に合わせてトーンマッピングし、明るさの変更に追従します。 | 画面自身の色域に合わせるので、P3 の画面には P3 の色が表示されます。 |
| Windows の HDR プレビュー（ディスプレイが HDR モード） | ディスプレイのピーク、または設定した __ディスプレイのピーク輝度__ に丸めます。 | ディスプレイの原色に合わせます。 |
| Windows の HDR プレビュー（ディスプレイが HDR モード以外） | ディスプレイの白に丸めます。 | SDR モードでは sRGB に、自動カラーマネジメントではディスプレイの原色に合わせます。 |
| Linux の HDR プレビュー | ディスプレイの余裕が分からないため、そのまま渡します。 | そのままです。 |
| HDR プレビューなし、HDR に対応しないサーフェス、スマホプレビューの SDR ストリーム | SDR の白に丸めます。 | sRGB に合わせます。 |

:::note
__自動__ が HDR を表示できるディスプレイでだけ __ディスプレイに合わせる__ を使うのは、余裕のないディスプレイではこのカーブが SDR の白も約 0.78 に下げ、SDR のプロジェクトが書き出しよりもプレビューで暗く見えてしまうためです。以前のバージョンで保存した __なし__（以前の既定値）は __自動__ として読み込まれます。
:::

Windows の HDR ディスプレイでは、HDR プレビューはどのモードでも基準の白をディスプレイの SDR 白レベルで表示するので、エディターの UI の白と揃います。

### 露出

トーンマッピングの露出レベルを `-5` から `5` の範囲で調整します。

デフォルト値は __"0"__ です。

### ディスプレイのピーク輝度（nit）

Windows の HDR ディスプレイで、__ディスプレイに合わせる__ がハイライトを丸める先の明るさです。誤ったピークを報告するモニターや、報告しないモニターのために使います。`0` なら Windows が報告する値を使います。値の範囲は `0` から `10000` です。説明欄には、ディスプレイの報告値、または HDR モードではないことが表示されます。

この設定は Windows でのみ表示されます。デフォルト値は __"0"__ です。

## ガイド

プレビューに重ねるセーフエリアと構図のガイドです。[プレビュー設定](../reference/tool-tabs/preview-settings.md#ガイド)タブと同じ設定で、各ガイドの説明はそちらにあります。

- __ガイドを表示__: すべてのガイドのオン・オフを切り替えます。デフォルト値は __"オフ"__ です。
- __表示するガイド__: タイトルセーフ、アクションセーフ、三分割線、中心十字、対角線、カスタムグリッド、アスペクト比。
- __ガイドの色__、__ガイドの不透明度__、__グリッドの列数__、__グリッドの行数__、__アスペクト比の枠__。

## ソース

- [`PreviewSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/PreviewSettingsPage.axaml) / [`EditorConfig.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Configuration/EditorConfig.cs) / [`ExportRendererFactory.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor/Models/ExportRendererFactory.cs)（書き出しはオリジナルのメディアを使用）
- [`VulkanSwapchainRenderer.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Graphics/Backend/Vulkan/VulkanSwapchainRenderer.cs)
- [`WindowsDisplayLuminance.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Graphics/Backend/Vulkan/WindowsDisplayLuminance.cs)
- [`HdrBitmapView.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Controls/HdrBitmapView.cs)
- [`HdrOverlay.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Controls/HdrOverlay.cs)
