---
title: 要素の編集
description: 要素へのエフェクト追加、トランスフォーム、時間調整、分割、復旧方法などを説明します
sidebar_position: 5
---

このページでは、要素へのエフェクトやトランスフォームの追加、開始時間・長さの調整、分割、名前変更、欠損・破損時の復旧方法を説明します。

## 前提知識

このページでは **描画オブジェクト** という用語を使用します。詳しくは[レンダリング処理](../advanced/rendering-process.md)を参照してください。

![長方形を選択したシーンエディタ](./_images/editor-overview.png)

## エフェクトを追加

まず、タイムライン上で対象の要素を選択します。選択した要素のプロパティが右側のプロパティエディターに表示されます。

描画オブジェクトに直接エフェクトを追加するには、**フィルタエフェクト** の `+` ボタンをクリックし、追加したいエフェクトを選択します。

<video controls muted playsInline title="" src="_images/5.edit-element/add-effect-in-property-editor.mp4" />

ライブラリから **フィルタエフェクト** へ直接ドラッグ＆ドロップして追加することもできます。

<video controls muted playsInline title="" src="_images/5.edit-element/add-effect-via-library.mp4" />

## トランスフォーム

トランスフォームを使うと、オブジェクトの移動・回転・拡大縮小・歪みなどを設定できます。

描画オブジェクトにトランスフォームを追加するには、**トランスフォーム** の `+` ボタンをクリックし、種類を選択します。

新しく作成したオブジェクトには最初から **移動**・**回転**・**スケール** が備わっているため、位置・回転・スケールをすぐに調整できます。`+` ボタンは既存のトランスフォームを置き換えず、常に追加します。詳しくは[トランスフォームとエフェクト](../reference/tool-tabs/element-property.md#トランスフォームとエフェクト)を参照してください。

### プレビュー上でトランスフォームを編集

プレビューの **移動** ツールが有効で再生が停止している間、選択中のオブジェクトの周囲にトランスフォームハンドルが表示され、画面上で直接操作できます。

- **中央** をドラッグして位置を変更します（`移動` トランスフォームを追加・更新）。
- **コーナーまたは辺** のハンドルをドラッグしてサイズを変更します（`スケール` トランスフォームを追加・更新）。
- コーナーの少し外側にある **回転** ハンドルをドラッグして回転します（`回転` トランスフォームを追加・更新）。

対応するトランスフォームがまだない場合は、ハンドルをドラッグすると自動で追加されます。フィルターエフェクト内に追加したトランスフォームはプレビューから編集できません。ハンドルは[HDRプレビュー](../settings/preview.md#hdrプレビュー)上にも表示されます。macOS のトラックパッドでは、`Shift` を押しながら回転スナップすると[触覚フィードバック](../reference/tool-tabs/timeline.md#トラックパッドの触覚フィードバック)が返ります。

<video controls muted playsInline title="" src="_images/5.edit-element/add-transform.mp4" />

## 参照先を選ぶ {/* #reference-targets */}

既存のシーン・描画オブジェクト・エフェクト・トランスフォーム・ブラシを参照するプロパティには、参照先の選択欄が表示されます。欄をクリックして一覧から対応する対象を選びます（もう一度クリックすると変更せずに閉じます）。シーン参照では編集中のシーンも含めてプロジェクト内のすべてのシーンが候補に表示されます。自分自身を表示するシーンは[自分のコピーを 1 つだけ描画します](../reference/library/references/scene-reference-video.md#参照するシーン-referencedscene)。オブジェクト参照では現在のシーン内の対象が候補に表示され、循環参照になる対象は自動で除外されます。

欄には参照先の名前が表示されます。参照を外すには三点メニューから **参照を解除** を選びます。参照先を選んでもコピーは作られず、既存のオブジェクトへリンクされます。

## プロパティの単位と時間の入力

単位を持つプロパティでは、ラベルに割合の **(%)**、角度の **(°)**、倍率の **(×)** が表示されます。ノードのポートエディターにも同じ単位が表示されます（例: 2D スケールはパーセント、3D スケールは倍率）。

時間プロパティは引き続き `00:00:01.500` のような時刻形式で表示・入力します。preview.9 以降は内部的に flick 数の整数で保存されますが、入力欄に flick 数を直接入力する必要はありません。

## 要素の時間を編集

タイムライン上で要素やその端をドラッグすると、開始時間や持続時間を調整できます。

ドラッグ中は編集しやすいように、他要素の端・プレイヘッド・マーカー・シーンの開始と終了にスナップし、近くにそれらがなければ BPM グリッド線へスナップします。スナップのオン／オフは、レイヤーヘッダー上部の **スナップ** ボタン、またはタイムライン余白の右クリックメニューにある **スナップ** から切り替えられます。ドラッグ中に `Alt` を押すと一時的にスナップを無効にでき、要素本体を `Alt` を押しながらドラッグすると複製も同時に行えます。詳しくは[配置・移動・リサイズ](../reference/tool-tabs/timeline.md#配置移動リサイズ)を参照してください。

<video controls muted playsInline title="" src="_images/5.edit-element/move-element.mp4" />

## 要素を分割

タイムライン上で分割したい要素を右クリックし、メニューから分割を選びます。`Ctrl + K`（macOS では `Cmd + K`）を押すと、選択中の要素を現在のフレーム位置で分割できます。

![要素を分割](_images/5.edit-element/split-element.webp)

音声要素を無音箇所で自動分割するには、右クリックメニューから **無音区間で自動分割…** を選びます。詳しくは[無音区間で自動分割](../reference/tool-tabs/silence-split.md)を参照してください。

## 要素の名前を変更

要素の名前や色は、右クリックメニューから変更できます。

名前は `F2`（macOS では `Enter`）を押すか、要素本体をダブルクリックしても変更できます。なお、トランジションや隣接要素の境界をダブルクリックした場合は、[トランジションの操作](../reference/tool-tabs/transition.md)になります。

## 欠損メディアを再リンクする

元のファイルが移動したり見つからなくなったりした場合は、欠損メディアの通知から **修復ツールを開く** を選択します。[欠損メディアを再リンク](../reference/tool-tabs/missing-media.md)タブで差し替えファイルを指定し、ほかの欠損ファイルの候補を確認したうえで一括修復できます。

## 破損した要素の復旧

要素データが破損している場合や、必要な拡張機能が不足している場合、読み込めない部分は代替の要素・オブジェクトとして表示されます。認識できないデータを安全に保持できる場合はそのまま編集でき、保存時にもそのデータと代替オブジェクトの対応する共通プロパティが維持されます。

保存すると読み込んだデータの一部が失われる恐れがある場合は、元のファイルを保護するため、読み込めなかった内容の削除・置き換えを除き読み取り専用になります。必要な拡張機能や破損ファイルを復元してプロジェクトを開き直すか、該当箇所を修復してください。シーン内のほかの要素は引き続き編集できます。

## ソース

- [`SceneRecovery.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/SceneRecovery.cs)
- [`ReferencePropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/PropertyEditors/ViewModels/ReferencePropertyEditorViewModel.cs)
- [`ReferencePropertyEditor.axaml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/PropertyEditors/Views/ReferencePropertyEditor.axaml)
- [`PropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel.cs)
- [`MediaTimeEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Controls/PropertyEditors/MediaTimeEditor.cs)
- [`TimelineTabExtension.Commands.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/TimelineTab/TimelineTabExtension.Commands.cs)
- [`SceneRecovery.ElementRestore.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/SceneRecovery.ElementRestore.cs)
- [`Element.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/Element.cs)
- [`MediaTimeJsonConverter.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Core/JsonConverters/MediaTimeJsonConverter.cs)
- [`SnapHelper.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/Helpers/SnapHelper.cs)（スナップ先）
