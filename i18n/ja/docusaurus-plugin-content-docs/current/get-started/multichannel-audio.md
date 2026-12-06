---
title: マルチチャンネル音声
description: モノラル、ステレオ、5.1ch、7.1chでのミキシング、パンナー配置、ソースチャンネル割り当て、サラウンド書き出しを説明します。
sidebar_position: 11
---

各シーンは 1 つのスピーカー配置でミキシングされ、同じプロジェクト内でもシーンごとに異なる配置を設定できます。既定はステレオで、パンナーを既定値のまま使えばマルチチャンネル対応前とまったく同じ音になります。

## スピーカー配置を選ぶ

| 配置 | チャンネル数 | チャンネルの順序 |
|------|--------------|------------------|
| モノラル | 1 | C |
| ステレオ | 2 | L, R |
| 5.1ch サラウンド | 6 | L, R, C, LFE, Ls, Rs |
| 7.1ch サラウンド | 8 | L, R, C, LFE, Lrs, Rrs, Ls, Rs |

スピーカー配置は、[プロジェクトの作成](./create-project.md)時（最初のシーンに適用）または新規シーン作成時に **音声チャンネル** で選択します。あとから変更する場合は、[シーン設定](../reference/tool-tabs/scene-settings.md)タブで **音声チャンネル** を選び **適用** を押します。変更はそのシーンのみに反映され、ほかのシーン設定とまとめて 1 回の取り消し単位として記録され、適用時に再生が一時停止します。

## パンナーで音を配置する

各サウンドの[要素プロパティ](../reference/tool-tabs/element-property.md)タブでは、音声エフェクトの下に **パンナー** セクションがあります。展開すると、シーン配置に応じたスピーカー図と操作用のパックが表示されます。

- パックをドラッグすると、**パン** と **前後** を 1 回の取り消し単位で同時に調整できます。図をダブルクリックすると両方を `0` にリセットします。
- 厳密な数値入力・キーフレーム・式には図の下の数値エディターを使用します。**パン** または **前後** に式が設定されている間はパックをドラッグできません。キーフレームがある場合は、ドラッグすると現在時刻以降で最初のキーフレームが更新されます。

| プロパティ | 範囲 | 既定値 | 働き |
|------------|------|--------|------|
| **パン** | `-100`〜`100` | `0` | 左右バランスを調整します。`0` で左右とも最大レベル、`100` で左が無音になります。 |
| **前後** | `0`〜`100` | `0` | 音量感を保ったままフロントからサラウンドへ移動します。7.1ch では `50` がサイド、`100` がリアです。 |
| **センター** | `0`〜`100` | `0` | フロント音の一部をセンタースピーカーへ送ります（**パン** が中央から離れるほど減少）。 |
| **LFE** | `0`〜`100` | `0` | 120 Hz ローパスを通した音を LFE チャンネルへ送ります。 |

利用できるパンナー項目は、シーンの配置とサウンドのチャンネル数によって決まります。1 つの要素に複数サウンドがある場合も、サウンドごとに独立して設定します。

| シーン | サウンド | 使えるプロパティ |
|--------|----------|------------------|
| モノラル | すべて | なし（効果がないためコントロールは無効） |
| ステレオ | すべて | **パン** |
| 5.1ch / 7.1ch | 1〜2 チャンネル | 4 つすべて |
| 5.1ch / 7.1ch | 3 チャンネル以上、サウンドグループ、シーン参照 | **パン** のみ（各チャンネルは元のスピーカー位置を維持） |

[音声エフェクト](../reference/library/audio-effects/index.md)はパンナーの後に処理されるため、サラウンドシーンでは全チャンネルへ適用されます。マスター出力は全サンプルをフルスケール内に収めるため、高いゲインや 100% のディレイフィードバックでも 0 dBFS を超えません。

## ソースのチャンネルを割り当てる

組み込みデコーダーはソースの全チャンネルを読み込み、パンナーでシーン配置へ配置されるまで元のチャンネル構成を保持します。[サウンド](../reference/library/sounds/sound.md)には折りたたみ式の **チャンネルの割り当て** セクションがあり、4 チャンネルのカメラ収録素材からチャンネル 3・4 だけをステレオとして取り出すなど、任意の割り当てが可能です。

1. **形式** を **自動**（既定、ソースのチャンネルをそのまま使用）、**モノラル**、**ステレオ**、**5.1ch**、**7.1ch** から選びます。
2. 選んだ形式の既定割り当てが自動入力されます（モノラルはチャンネル 1、ステレオはチャンネル 1・2 または 1ch ソースのチャンネル 1 を左右両方、5.1ch／7.1ch は各スピーカーに対応するチャンネル）。
3. 必要に応じて各行のソースチャンネルを変更するか、無音にする場合は **なし** を選びます。ソースチャンネルは `3 (Ls)` のようにスピーカー位置付き（位置情報がない場合は番号のみ）で表示され、変更ごとに 1 回の取り消し単位になります。

ソースが見つからないか読み込めない場合は **自動** のみ選択できます。割り当てには作成時のソース配置が記録されるため、チャンネル構成の異なるファイルに差し替えると再割り当てするまで **自動** に戻り、意図せず別のトラックを読んでしまう事態を防ぎます。

## 再生する

モノラルとステレオのシーンは常にステレオとして出力されます（Windows・Linux のサラウンド出力でもフロント 2 チャンネルのみで再生）。

5.1ch／7.1ch シーンの再生方式は OS によって異なります。

- **Windows**（XAudio2）および **Linux**（同梱 OpenAL Soft）: 出力デバイスがシーンの全スピーカーを備えている場合はそのまま直接出力し、それ以外はデバイス配置へダウンミックスします。ステレオデバイスではステレオ書き出しと同じ ITU-R BS.775 ダウンミックス（センター・サラウンドを 0.7071 倍、LFE は破棄）で再生されます。
- **macOS**: `AVSampleBufferAudioRenderer` でサラウンド配置をそのまま macOS に渡すため、AirPods で空間オーディオを利用できます。2 秒以内にレンダラーを開始できない場合は OpenAL Soft にフォールバックします。

サラウンドシーンでは、[オーディオビジュアライザー](../reference/tool-tabs/audio-visualizer.md#メーター)タブのメーター表示にチャンネルごとのバーと BS.1770 マルチチャンネルラウドネスが表示されます。タイムライン波形、[オーディオビジュアライザーの描画オブジェクト](../reference/library/drawables/audio-visualizers/index.md)、[スマホプレビュー](../reference/tool-tabs/mobile-preview.md)はステレオへダウンミックスした音声を使用します。

## 書き出す

[書き出し](../reference/tool-tabs/output.md#audio-channels)タブの **チャンネル数** で書き出し配置（モノラル、ステレオ、5.1ch サラウンド、7.1ch サラウンド）を指定します。新規設定はシーンの配置を引き継ぎ、別の配置を選ぶと再生時と同じ方法でダウンミックスされます（5.1ch シーンをステレオで書き出すことも可能です）。

一部のエンコーダーやコンテナではチャンネル数に制限があります。

| エンコーダー | 制限 |
|--------------|------|
| FFmpeg | 7.1ch AAC は `.aac`（ADTS）および MPEG-TS に書き出せません。MP4・MOV・MKV を使用するか、PCM など別のコーデックを選んでください。 |
| AVFoundation | AAC は 1・2・6 チャンネルに対応します。Apple Lossless は Beutl とスピーカー配置が異なるため 4ch・8ch（7.1ch）に非対応です。非対応のチャンネル数には Linear PCM または FFmpeg エンコーダーを使用してください。 |
| Media Foundation | AAC は 1・2・6 チャンネルに対応します（6ch は Windows 10 以降）。PCM と float は任意のチャンネル数に対応します。 |

制限を超える設定で書き出そうとした場合、チャンネル配置が崩れたファイルを出力せず、エラーメッセージを表示して停止します。

## 関連ドキュメント

- [プロジェクトを作成する](./create-project.md)
- [シーン設定](../reference/tool-tabs/scene-settings.md)
- [書き出し](../reference/tool-tabs/output.md)
- [オーディオビジュアライザー](../reference/tool-tabs/audio-visualizer.md)
- [共通プロパティ](../reference/library/common-properties.md#サウンド-sound)

## ソース

- [`SpeakerLayout.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Core/SpeakerLayout.cs)
- [`AudioChannelLayout.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioChannelLayout.cs)
- [`AudioChannelMap.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioChannelMap.cs)
- [`PannerNode.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/Graph/Nodes/PannerNode.cs)
- [`AudioPlaybackOutput.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioPlaybackOutput.cs)
- [`SoundPannerViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/SoundPannerProperties/ViewModels/SoundPannerViewModel.cs)
- [`ChannelMapEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/ChannelMapProperties/ViewModels/ChannelMapEditorViewModel.cs)
- [`SceneSettingsService.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor/Services/SceneSettingsService.cs) / [`SceneRateExtensions.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.ProjectSystem/SceneRateExtensions.cs) / [`CreateNewSceneViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/CreateNewSceneViewModel.cs)
- [`AVFEncodingController.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Extensions.AVFoundation/Encoding/AVFEncodingController.cs)
- [`MFEncodingController.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.MediaFoundation/Encoding/MFEncodingController.cs)
- [`FFmpegEncodingController.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.FFmpegWorker/Encoding/FFmpegEncodingController.cs)
