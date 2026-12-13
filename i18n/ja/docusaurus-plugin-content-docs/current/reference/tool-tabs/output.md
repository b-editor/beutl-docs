---
title: "書き出し"
description: "書き出しタブの役割と主な使い方を説明します。"
sidebar_position: 5
---

# 書き出し

シーンを **動画ファイルとして書き出す** ための設定とプリセットを扱うタブです。
出力プロファイルの追加・選択・編集や、書き出しの実行をここから行います。preview.18 より前のバージョンでは、このタブは **出力**、**書き出す** ボタンは **エンコード** という名前でした。

## タブの特性

- **デフォルトで開く**: はい
- **複数同時に開く**: できない

## 開き方

メニューバーの **「表示」→「ツール」→「書き出し」** から開けます。

## 画面構成

タブの上部にプロファイル選択用のヘッダー、その下に選択中のプロファイルの編集領域が縦に並びます。

- **プロファイル選択ボタン（左）**: 現在選択中のプロファイル名を表示します。クリックでプロファイルピッカーが開きます。
- **チェックしたプロファイルを書き出すボタン**: チェックしたプロファイルの数を表示し、それらを順に書き出します。チェックしたプロファイルがないときは押せません。書き出し中は **書き出しを停止** ボタンに替わり、`2/3` のように書き出し中のプロファイルの番号を表示します。[チェックしたプロファイルを書き出す](#export-checked)を参照してください。
- **追加ボタン（＋）**: 新しいプロファイルを追加します。シーンに対応する出力拡張機能が複数あるときは、拡張機能を選ぶダイアログが表示されます。1 種類しかない場合はそのまま追加されます。
- **その他メニュー（︙）**: 現在のプロファイルに対する **削除 / 名前を変更… / プリセットに変換** を行います。チェックしたプロファイルの書き出し中は **現在のプロファイルの後で停止** も表示されます。
- **編集領域**: 選択中のプロファイルの内容（保存先・エンコーダー・動画/音声設定など）が表示されます。プロファイルが未選択のときは何も表示されません。

タブを初めて開いたとき、シーンに既存のプロファイルが無く、対応する出力拡張機能が 1 種類しかなければ、自動で「Default」という名前のプロファイルが作成されます。

## プロファイルとプリセット

「書き出し」タブでは、エンコード設定を **プロファイル** と **プリセット** の 2 つの形で管理します。

- **プロファイル**: シーンごとに保存される設定セットです。シーンの隣に作られる Beutl 用フォルダに保存され、同じシーンを次回開いたときに復元されます。プロジェクトを移動したり名前を変更したりしても復元されます。
- **プリセット**: ユーザー全体で共有される設定テンプレートです。アプリのホームディレクトリに保存され、どのシーンからでも呼び出して適用できます。

シーンのプロファイルのファイル `output-profile.json` を読み込めない場合は、そのファイル名を示す警告が表示されます。ファイルを直してシーンを開き直すか、警告の **リセット** を押すまで、プロファイルの変更は保存されません。**リセット** は、読み込めなかったファイルを末尾が `.corrupt-…` の別名で残し、タブに表示しているプロファイルを保存します。

プロファイルは保存先パスやエンコーダーの状態を含むのに対して、プリセットはエンコーダーの種類・動画/音声設定など **共有しても意味のある項目だけ** を持ちます。プリセットを適用しても、保存先や音声チャンネルなど現在のプロファイル固有の値は上書きされません。解像度・フレームレート・サンプリングレートもそのままですが、組み込みのプラットフォーム向けプリセットは、その名前が示す値を適用します。

## プロファイルピッカー

プロファイル選択ボタンを押すと、プロファイル/プリセットを選択するためのダイアログが開きます。前回表示していたタブで開き、現在のプロファイルの行が選択された状態になります。

### 構成

- **検索ボタン**: 検索ボックスの表示/非表示を切り替えます。
- **プロファイルタブ**: 現在のシーンに保存されているプロファイル一覧。
- **プリセットタブ**: 共有プリセット一覧。
- **検索ボックス**: 名前のあいまい検索（半角スペース区切りでの AND 検索）。
- **項目リスト**: 各項目はカーソルを乗せると **ピン留めボタン** と **その他メニュー（︙）** が表示されます。プロファイルの行には、[チェックしたプロファイルを書き出す](#export-checked)ためのチェックボックスもあります。チェックしても選択は変わらず、ダイアログも閉じません。チェックはすぐに保存されます。
- **チェック / バツ ボタン**: 選択を確定 / 取り消してダイアログを閉じます。
- **× ボタン**: ダイアログをそのまま閉じます。プロファイル選択ボタンをもう一度押しても同じです。

### 動作

- **プロファイルタブで確定**: 選択したプロファイルがアクティブなプロファイルになります。
- **プリセットタブで確定**: 選択したプリセットの内容が **現在選択中のプロファイル** に適用されます（拡張機能の種類が一致する場合のみ）。
- 確定せずに閉じた場合は、現在のプロファイルや設定はそのまま維持されます。

### キーボード操作

| 操作 | 動作 |
|------|------|
| `Tab` / `Shift + Tab` | プロファイルタブ ↔ プリセットタブを切り替え |
| `Ctrl + F` (`Cmd + F`) | 検索ボックスを表示してフォーカス |
| `↑` / `↓` | リスト内の選択を移動 |
| `Space` | 選択中のプロファイルのチェックを切り替え |
| `Enter` | 選択を確定 |
| `Esc` | 検索ボックスを閉じる / フライアウトを閉じる |

### ピン留め

リスト項目の **ピンアイコン** で項目をピン留めできます。ピン留めした項目はリストの先頭に固定表示され、その状態は次回以降のセッションでも保持されます（プロファイルとプリセットで別々に管理されます）。

### 各項目のその他メニュー（︙）

| 種類 | メニュー項目 |
|------|------|
| プロファイル | **削除** / **名前を変更…** / **プリセットに変換** |
| プリセット | **削除** / **名前を変更…** |

## プロファイルの操作

### 追加

ヘッダーの **＋** ボタンを押します。シーンに対応する出力拡張機能が複数あるときは、追加するプロファイルの種類（拡張機能）を選ぶダイアログが表示されます。1 種類だけのときはそのまま追加されます。追加直後のプロファイルは「Default」または「Profile N」という名前になります。

### 削除

タブヘッダーの **︙** または、プロファイルピッカーの項目右側の **︙** から **削除** を選びます。

### 名前を変更

**︙** メニューから **名前を変更…** を選ぶと、その場で名前編集用のフライアウトが開きます。

### プリセットに変換

**︙** メニューから **プリセットに変換** を選ぶと、現在のプロファイルの内容を新しいプリセットとして登録します。プリセット名は元のプロファイル名に「(Preset)」が付いたものになります。

## エンコード設定

選択中のプロファイルの編集領域には、エンコードに必要な項目が並びます。

### 保存先

書き出し先のファイルパスを指定します。テキストボックスに直接入力するか、右端のボタンからファイル選択ダイアログで指定できます。ダイアログでは、利用可能なエンコーダーごとの拡張子フィルターが選べます。

### エンコーダー

利用するエンコーダーを選びます。リストには、現在の **保存先の拡張子に対応している** エンコーダーだけが表示されます。保存先を変更するとリストの内容も追従します。
同じエンコーダーで保存先だけを変えた場合、現在の動画/音声設定はできるだけそのまま引き継がれます。

### 動画 / 音声

エンコーダーごとに用意された動画・音声の設定エディタが表示されます。各プロパティはプロパティの種類に応じた専用エディタで編集します。

- 動画の **元の解像度** はシーンのフレームサイズと連動します。
- 新しく作成したエンコーダー設定は、シーンのフレームレート・サンプリングレート・音声チャンネル・フレームサイズで開始します。
- 音声のサンプリングレートは、エンコード時にその設定値に従ってミックスダウンされます。
- プリセットを適用しても、元の解像度と音声チャンネルは維持されます。組み込みのプラットフォーム向けプリセットは、その名前が示す出力サイズ・フレームレート・サンプリングレートを設定し、ほかのプリセットはこれらも維持します。

### 音声チャンネル {/* #audio-channels */}

**チャンネル数** で、書き出すスピーカー配置を **モノラル**、**ステレオ**、**5.1ch サラウンド**、**7.1ch サラウンド** から選びます。新しい書き出し設定はシーンの配置で始まり、シーンと異なる配置を選ぶと再生と同じ方法でダウンミックスされます。エンコーダーごとの制限は[マルチチャンネル音声](../../get-started/multichannel-audio.md#書き出す)を参照してください。

チャンネル数を変更すると、音声のビットレートもそれに合わせて変わります。ステレオで 128 kbps なら、5.1ch で 384 kbps、7.1ch で 512 kbps になります。自動のビットレートは自動のままです。プリセットを適用しても現在のチャンネル数は維持され、プリセットのビットレートはそのチャンネル数に換算されます。この一覧にないチャンネル数が保存されている場合は追加の項目として表示され、これまでどおり書き出されます。

### FFmpeg のコーデックピッカー

FFmpeg エンコーダーの動画と音声の **Codec** の欄を押すと、検索できるピッカーが開きます。コーデックは正式名で表示され、2 行目に短い名前（`libx264`）が表示されます。検索はどちらの名前にも一致し、大文字と小文字、全角と半角、記号を区別しないので、`h264` で `H.264` が見つかります。よく使うコーデックはピン留めすると上部に表示されます。動画と音声のコーデックは別々にピン留めされます。

コーデックが変わるのはピッカーで確定したときで、項目を強調表示している間は変わりません。欄をもう一度押すと、コーデックを変更せずにピッカーを閉じます。Media Foundation のコーデックはドロップダウンリストのままです。

### FFmpeg のエンコードオプション

FFmpeg のエンコーダーでは、選択したコーデックが対応する設定に応じて **エンコードオプション** の入力欄が表示されます。項目・選択肢・値の範囲はエンコーダーごとに異なります。**自動** で明示的な指定を解除し、エンコーダーの既定の動作に戻せます。

**詳細設定** を展開すると、オプション名と値を直接追加・編集できます。コーデックのオプション情報を取得できない場合も、この編集を利用できます。

FFmpeg の新しい動画設定と組み込みプリセットでは、ビットレートと `crf` を組み合わせています。この場合 H.264 と H.265 は `crf` の画質で書き出し、ビットレートは使いません。両方を設定している間は、オプションの下にその旨の注意が表示されます。ビットレートで書き出すには `crf` を削除してください。

### 色のタグ

指定しなかった色の設定には、どのエンコーダーでも同じタグが付きます。SDR の動画は BT.709 のリミテッドレンジ、HDR の動画は BT.2020 です。JPEG 系のコーデックは sRGB のコード値と BT.601 のマトリクスをフルレンジで使い、RGB の出力には sRGB のタグが付きます。AVI、WMV、FLV などタグを記録できない SDR の出力はタグなしのままです。指定した設定はそのまま保持されます。

BT.709 の動画は、QuickTime が表示に使うカーブで書き出すので、QuickTime では Beutl での見た目どおりに再生されます。BT.709、BT.601、BT.2020 の SDR の動画も同じカーブで読み込むので、macOS の画面収録は画面で見たとおりに表示されます。

### Windows の Media Foundation

**Media Foundation エンコーディング** は Windows のエンコーダーを使用します。MP4・WMV・AVI・WAV・MP3・FLAC など、対応する保存先を選びます。**自動** は保存先の拡張子に合うコーデックを選びます。HEVC には対応する Windows エンコーダーが必要です。音声専用の保存先では映像を出力せず、AVI は非圧縮 RGB32 の映像を使用します。

**ハードウェアアクセラレーションを使用** は既定で有効です。実際に利用できるコーデックは Windows の構成とハードウェアによって異なります。

FFmpeg でも、`.wav` や `.mp3` のような音声専用の保存先ではフレームを描画せず、動画ファイルが見つからなくても書き出しは止まりません。

## 書き出しの実行 {/* #エンコードの実行 */}

### 開始

編集領域上部の **書き出す** ボタンを押すと書き出しが開始されます。保存先とエンコーダーが両方指定されていないと押せません。
書き出しを開始すると、メモリ節約のため、レンダーキャッシュやフレームキャッシュは開始時にすべてクリアされます。

書き出し中も編集を続けられます。書き出しは開始時のシーンと設定のスナップショットを使用し、その後の編集は実行中の書き出しには反映されません。次の書き出しから反映されます。

別の書き出しが同じファイルに書き込んでいる間は、その書き出しが別のプロファイル・シーン・プロジェクトのものでも、エージェントのものでも、書き出しは始まりません。ファイル名を示す警告が表示されるので、もう一方の書き出しが終わるのを待つか、[タイトルバー](#title-bar)から停止してください。別々のファイルへの書き出しは同時に実行できます。

シーンに描画できない 3D の内容がある場合（Vulkan が使えない場合や、3D シーンが GPU の上限を超える大きさのバッファーを必要とする場合）、書き出しは 3D の内容を欠いたフレームを書き出さずに、理由を示すエラーで失敗します。

### 進捗

進捗はダイアログではなくタブに表示されるので、エディターが覆われることはありません。書き出しを開始すると **書き出す** の位置に **キャンセル** が表示され、その下に以下が表示されます。

- **状態テキスト**（「書き出し中...」「完了しました」「キャンセルされました」など）
- **進捗バー**
- **経過時間**
- **残り時間**（経過と進捗から推定）
- **フレーム**（現在 / 総フレーム）
- **サイズ**（現在の出力サイズ / 推定総サイズ）

これらの値は実行後もタブに残ります。連番画像のように複数のファイルを書き出すエンコーダーでは、**サイズ** はすべてのファイルを合計します。

### タイトルバーで書き出しを確認する {/* #title-bar */}

実行中の書き出しは、ほかのシーンやプロジェクトのもの、エージェントが始めたものも含めて、タイトルバーの [ステータス](../index.md#アプリの状態) のポップアップに 1 行ずつ表示されます。各行には書き出しの名前、進捗バー、進んだ割合と残り時間、**書き出しを停止** ボタンが表示されます。エージェントが実行している書き出しは、状態の先頭に **エージェント** と表示されます。[チェックしたプロファイルの書き出し](#export-checked)中のプロファイルをここで停止すると、書き出し全体が終了します。

書き出しタブやシーンを閉じても、書き出しは止まりません。終わるか、タイトルバーから停止するまで続きます。

### キャンセル

書き出し中に **書き出す** の位置に表示される **キャンセル** ボタンで中断できます。Beutl は一時ファイルに書き出し、書き出しの成功後に保存先へ反映します。中断・失敗した場合は保存先にある既存のファイルを維持し、一時出力を削除します。

### 完了通知

書き出しが正常に終わると通知が表示され、その通知の **フォルダーを開く** ボタンから出力先のフォルダーを開けます。

### 書き出し中に終了する {/* #exiting */}

書き出しの実行中に Beutl を終了しようとすると、実行中の書き出しを示して確認します。既定のボタンの **キャンセル** を押すと、Beutl は開いたままで書き出しも続きます。**停止して終了** を押すと、書き出しを停止してから終了します。停止した書き出しは最初からやり直しになります。確認は、**ファイル** メニューの **終了** を選んだとき、ウィンドウを閉じたとき、macOS でアプリを終了したとき、Beutl を閉じる更新や拡張機能のための再起動のときに表示されます。システムのシャットダウンやサインアウトでは、確認せずに書き出しを停止します。

書き出しの実行中は、操作がないことでコンピューターがスリープしないようにします。ディスプレイは消えることがあり、自分でスリープさせることもできます。

### チェックしたプロファイルを書き出す {/* #export-checked */}

シーンの複数のプロファイルをまとめて書き出すには、[プロファイルピッカー](#プロファイルピッカー)でチェックを付け、ヘッダーの **チェックしたプロファイルを書き出す** ボタンを押します。チェックはプロファイルと一緒に保存されるので、次回からはワンクリックで書き出せます。

- プロファイルは、ピッカーの並び順（ピン留めしたものが先、次に名前順）で 1 つずつ書き出されます。
- 失敗したプロファイルがあっても書き出しは続きます。終わると、書き出せた数と失敗した数を 1 つの通知で知らせます。
- **書き出しを停止** は、書き出し中のプロファイルをキャンセルして終了します。**︙** メニューの **現在のプロファイルの後で停止** は、書き出し中のプロファイルが終わってから停止します。各プロファイルの **キャンセル** は、そのプロファイルだけを飛ばします。
- シーンや書き出しタブを閉じると、書き出し中のプロファイルが終わったところで終了します。
- 保存先やエンコーダーが未設定のチェック済みプロファイルは、足りない項目を示すメッセージで失敗します。

## プリセット

プリセットはホームディレクトリに保存され、すべてのシーンで共通に使えます。

### 組み込みプリセット

#### 画質ベースのプリセット（H.264 / H.265）

- **High Quality** — 高ビットレート・低 CRF の高画質設定
- **Medium Quality** — 標準的な画質と書き出し速度のバランス
- **Low Quality** — 低ビットレート・高速エンコード
- **HDR10 (PQ)** — BT.2020 / SMPTE 2084 (PQ) の 10bit HDR 設定
- **HLG** — BT.2020 / ARIB STD-B67 (HLG) の 10bit HDR 設定

#### プラットフォーム向けプリセット

- **YouTube 1080p 60fps**
- **YouTube 4K 60fps**
- **Twitter (X) 1080p (最長 2:20)**
- **Instagram リール 9:16 (最長 90 秒)**
- **Instagram フィード 1:1**
- **TikTok 縦動画 9:16**
- **Discord 8MB 制限 (約 1 分)**

これらは目安となる初期値です。実際の各プラットフォームの仕様や用途に合わせて、適用後にプロファイル側でビットレートや尺などを調整してください。

## 関連ドキュメント

- [動画として書き出す](../../get-started/encode.md)

## ソース

- [`OutputTabExtension.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/OutputTab/OutputTabExtension.cs)
- [`SceneOutputExtension.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/Services/PrimitiveImpls/SceneOutputExtension.cs)
- [`OutputTabViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/OutputTab/ViewModels/OutputTabViewModel.cs)
- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`OutputPickerViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/OutputTab/ViewModels/OutputPickerViewModel.cs)
- [`OutputTabView.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/OutputTab/Views/OutputTabView.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/OutputTab/Views/OutputTabView.axaml.cs)
- [`OutputBatchRun.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/OutputTab/OutputBatchRun.cs) / [`OutputPickerOrder.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/OutputTab/OutputPickerOrder.cs)（チェックしたプロファイルの書き出し）
- [`Scene3DRenderNode.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Graphics3D/Scene3DRenderNode.cs)（描画できない 3D の内容）
- [`OutputView.axaml`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Views/Tools/OutputView.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Views/Tools/OutputView.axaml.cs)
- [`OutputPickerFlyout.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/OutputTab/Views/OutputPickerFlyout.cs)
- [`OutputPickerFlyoutPresenter.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Controls/PropertyEditors/OutputPickerFlyoutPresenter.cs)
- [`AddOutputProfileDialog.axaml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/OutputTab/Views/AddOutputProfileDialog.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/OutputTab/Views/AddOutputProfileDialog.axaml.cs)
- [`OutputService.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/OutputTab/OutputService.cs)
- [`OutputPresetService.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/Services/OutputPresetService.cs)
- [`MFEncodingExtension.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.MediaFoundation/Encoding/MFEncodingExtension.cs)
- [`EncoderOptionsEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.FFmpeg/PropertyEditors/EncoderOptionsEditor.cs)
- [`StagedOutputFile.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Core/IO/StagedOutputFile.cs)
- [`AudioChannelsEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/OutputTab/AudioChannelsEditorViewModel.cs) / [`AudioEncoderSettings.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Media/Encoding/AudioEncoderSettings.cs)
- [`CodecEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.FFmpeg/PropertyEditors/CodecEditorViewModel.cs) / [`CodecPickerViewModel.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.FFmpeg/PropertyEditors/CodecPickerViewModel.cs)
- [`VideoColorDefaults.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Media/VideoColorDefaults.cs)
- [`BitmapColorSpaceMapping.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Engine/Media/BitmapColorSpaceMapping.cs)
- [`OutputProfileItem.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/OutputTab/OutputProfileItem.cs) / [`EditorWorkspace.RunningOutputs.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/EditorWorkspace.RunningOutputs.cs)（1 つのファイルへの書き出しは 1 つまで）
- [`RunningOutputViewModel.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/OutputTab/ViewModels/RunningOutputViewModel.cs) / [`TitleBarStatusView.axaml`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Views/TitleBarStatusView.axaml)（タイトルバーの書き出し）
- [`RunningOutputsExitPrompt.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/RunningOutputsExitPrompt.cs) / [`OutputSleepBlocker.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/SleepPrevention/OutputSleepBlocker.cs)（終了とスリープ）
- [`OutputService.cs`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/src/Beutl.Editor.Components/OutputTab/OutputService.cs)（読み込めないプロファイルのファイル）
