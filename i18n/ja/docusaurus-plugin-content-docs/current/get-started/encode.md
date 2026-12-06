---
title: 動画の書き出し
description: Beutlで作成したプロジェクトを動画ファイルに書き出す方法を説明します
sidebar_position: 7
---

:::note
作業中
:::

このページでは、Beutl で作成したプロジェクトを動画ファイルに書き出す手順を説明します。

1. **表示 > ツール > 書き出し** をクリックし、書き出しタブを開きます。
2. 保存先のファイルを選択します。
3. エンコーダーを選び、必要に応じて詳細設定を調整します。
4. **書き出す** ボタンをクリックして書き出しを開始します。

書き出し中も編集作業を続けられます。書き出しタブには進捗、経過時間・残り時間、フレーム数、ファイルサイズが表示され、完了まで **書き出す** ボタンが **キャンセル** に切り替わります。詳しくは[書き出し](../reference/tool-tabs/output.md#進捗)を参照してください。

実行中の書き出しはタイトルバーの **ステータス** にも表示され、そこから停止できます。タブやシーンを閉じても書き出しは続きます。書き出しの実行中に Beutl を終了しようとすると確認が表示されます。[タイトルバーで書き出しを確認する](../reference/tool-tabs/output.md#title-bar)を参照してください。

シーン内に描画できない 3D コンテンツがある場合（Vulkan が利用できない、または 3D シーンが GPU の上限を超えるバッファーを必要とする場合）、3D 要素が欠けた映像を出力せず、原因を示すエラーで書き出しを停止します。

新しいエンコーダー設定にはシーンのフレームレート・サンプリングレート・音声チャンネルが引き継がれるため、5.1ch／7.1ch のシーンは既定で[サラウンドチャンネルのまま書き出されます](./multichannel-audio.md#書き出す)。FFmpeg では検索可能なコーデックピッカーとコーデック別の詳細オプションを利用でき、Windows では Media Foundation によるエンコードにも対応しています。設定やプリセットの詳細は[書き出し](../reference/tool-tabs/output.md)を参照してください。

## ソース

- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`Scene3DRenderNode.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Graphics3D/Scene3DRenderNode.cs)（描画できない 3D の内容）
- [`MFEncodingExtension.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.MediaFoundation/Encoding/MFEncodingExtension.cs)
- [`EncoderOptionsEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.FFmpeg/PropertyEditors/EncoderOptionsEditor.cs)
- [`CodecPickerViewModel.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.FFmpeg/PropertyEditors/CodecPickerViewModel.cs)
- [`AudioEncoderSettings.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Media/Encoding/AudioEncoderSettings.cs)
