---
title: "要素プロパティ"
description: "要素プロパティタブの役割と主な使い方を説明します。"
sidebar_position: 4
---

# 要素プロパティ

タイムラインで選択している要素（`*.belm` ファイルに対応する単位）に含まれる **描画オブジェクト、サウンドなど** を縦に並べて編集するタブです。
要素そのものの名前や色、開始時刻といったタイムライン上での扱いはタイムライン側で操作し、ここでは要素の中身を組み立てます。

## タブの特性

- **デフォルトで開く**: はい
- **複数同時に開く**: できる

## 開き方

タイムラインで要素を選択すると、このタブが開いて要素の中身を表示します。**「表示」→「ツール」** や空のタブのツール一覧には表示されません。

タブのヘッダーを右クリックして **タブを固定** を有効にすると、その要素を表示し続けます。その後、別の要素を選ぶと、固定していない別のタブを使うか、必要に応じて新しいタブを開きます。[タブの対象を固定する](./index.md#タブの対象を固定する)も参照してください。

![幅のアニメーションを有効にした長方形のプロパティ](_images/element-properties.png)

## 画面構成

選択中の要素に含まれるオブジェクトが、**展開可能なパネル** として縦に並びます。
各パネルは以下の要素で構成されます。

- **並び替えハンドル**（左端のドット）: 縦方向にドラッグしてオブジェクトの順序を変更
- **表示/非表示トグル**: そのオブジェクトの有効 / 無効を切り替え
- **名前のラベル**: オブジェクトの種類名（カーソルを乗せると説明がツールチップで表示）
- **展開/折りたたみボタン**: クリックでプロパティの表示を開閉
- **プロパティ領域**: 展開時に各プロパティの専用エディタが表示される

オブジェクトの数が多い場合は、タブ全体を縦スクロールして一覧します。

トランスフォーム、フィルターエフェクト、音声エフェクト、パスの図形など、パネル内のリストも同じように項目を表示します。展開した項目の行は名前の下から始まり、並び替えハンドルの下から引かれた線が行の横に伸びます。入れ子のグループの項目はグループ名の下から始まり、階層ごとに線が引かれます。

## オブジェクトの操作

### 並び替え

各パネルの左端にあるドラッグハンドルを上下にドラッグすると、同じ要素内でオブジェクトの順序を入れ替えられます。順序は描画やエフェクトの適用順に直結します。

### 有効 / 無効の切り替え

ヘッダーの目アイコン（表示/非表示トグル）で、そのオブジェクトの有効 / 無効を切り替えます。無効化したオブジェクトは描画や処理から除外されます。

### 展開 / 折りたたみ

ヘッダー右端のボタンをクリックすると、プロパティ領域を開閉できます。開閉状態は要素ごとに保存され、次回以降同じ要素を開いたときに復元されます。

### 右クリックメニュー（パネルのヘッダー上）

| 項目 | 動作 |
|------|------|
| **削除** | このオブジェクトを要素から取り除く |
| **テンプレートとして保存…** | 名前を付けて、このオブジェクトをテンプレートとしてライブラリに登録 |

## オブジェクトの追加

### ライブラリからのドラッグ&ドロップ

[ライブラリ](./library.md) の項目（描画オブジェクト、サウンドなど）をこのタブにドロップして、選択中の要素にオブジェクトを追加できます。ドロップ位置によって挿入場所が変わります。

## トランスフォームとエフェクト

### 最初から付くトランスフォーム

新しいオブジェクトには、最初から **移動**、**回転**、**スケール** のトランスフォームが付きます。タイムライン、プレビュー、ライブラリから追加したとき、このタブにドロップしたとき、画像を貼り付けたときのいずれも同じです。ドロップした位置は移動のトランスフォームに入ります。**トランスフォーム** のセクションを展開すると、これらのトランスフォームはそれぞれ開いた状態で表示されます。

### `+` での追加

`+` ボタンとドロップは常に追加します。**トランスフォーム**、**フィルターエフェクト**、**音声エフェクト** のセクションでは、トランスフォームやエフェクトが 1 つだけのとき、それが新しいものと一緒に新しいグループへ移ります。1 回の取り消し単位で行われ、何も置き換えられません。新しいトランスフォームは、プレビューのハンドルが置くのと同じ位置に入ります。最初の移動は先頭、最初の回転はそのすぐ下、それ以外は末尾なので、追加する順番が違っても結果は同じです。式で値が決まっている間は、パネルから追加しても何も起こりません。セクションの右クリックメニューの **エフェクトを置き換え…**（トランスフォームのセクションでは **変換の種類を変更**）と **値をクリア** は、読み込めなかった値を修復するときだけ表示されます。

### タイルから選ぶ {/* #picking-from-tiles */}

**フィルターエフェクト** のセクションの `+` ボタンで開く選択画面では、エフェクトがタイルで表示されます。各タイルには、追加先のオブジェクトを再生位置での見た目で単独で描画し、そこにエフェクトを掛けた動くサムネイルが表示されます。タイルはポインターを乗せている間か選択している間に再生され、矢印キーでタイルごと、行ごとに移動できます。選択画面の上部にあるグリッドのボタンでタイルと一覧を切り替えられ、その選択はすべての選択画面で記憶されます。描画するものがないときは、Beutl に付属するサンプル画像を使います。

[トランジション](./transition.md)タブの種類の選択画面も、設定する端の要素を使って、同じようにトランジションをタイルで表示します。トランスフォームや音声エフェクトなど、ほかの種類の項目の選択画面は一覧で表示されます。

### リスト内のトランスフォーム

開いたトランスフォームは、名前の行の代わりに種類のアイコンの横に最初のプロパティを表示し、ほかのプロパティはその下に線と並べて表示します。アイコンをクリックするとトランスフォームを開閉でき、アイコンをドラッグすると並び替えられます。トランスフォームのどこを右クリックしても、コピー、貼り付け、テンプレートに加えて **表示** と **削除** を選べます。非表示にしたトランスフォームは薄く表示されます。

閉じたトランスフォーム、グループ、型を読み込めなかったトランスフォームは、名前、目のアイコン、ゴミ箱のボタンがある行を残します。ノード内のトランスフォームもこの行を残します。

### エフェクトのハンドルをプレビューで編集する {/* #effect-handles */}

[メッシュワープ](../library/filter-effects/mesh-warp.md)の制御点、[コーナーピン](../library/filter-effects/corner-pin.md)の四隅、[パペット](../library/filter-effects/puppet.md)のピン、一部の拡張機能のエフェクトのハンドルのように、プレビューに独自のハンドルを持つエフェクトがあります。そうしたエフェクトには、一覧の中でも、セクションの唯一のエフェクトとしても、目のアイコンの左に十字のボタン **フレームで編集** が表示されます。クリックするとエフェクトが選択されます。プレビューにはエフェクトのハンドルが表示され、オブジェクトのトランスフォームハンドルと基準点は隠れるので、ドラッグではエフェクトだけを編集できます。プレビューでオブジェクトをクリックすると、その要素が選択し直され、トランスフォームハンドルが戻ります。複数の要素をまとめて編集している間は、このボタンは表示されません。

メッシュワープ、コーナーピン、パペットの後ろにほかのエフェクトがあるときは、そのエフェクトを選択していて、**移動** ツールが有効で、再生が停止している間、プレビューは後ろのエフェクトを非表示にします。そのため、後続のエフェクトが絵を動かしたり変形したりする場合でも、エフェクトのハンドルはそのエフェクトが作る絵の上に重なります。プレビューの下部には、後続のエフェクトを非表示にしていることを示すメモが表示されます。書き出しには常にすべてのエフェクトが含まれます。

## プロパティの編集

各オブジェクトを展開すると、プロパティごとのエディタが表示されます。

アニメーションされているプロパティは、プロパティ右側の **︙（三点リーダ縦）メニュー** から [グラフエディタ](./graph-editor.md) を開いたり、タイムライン上にインライン展開したりできます。

同じメニューの **式を編集…** で式を設定できます。式が設定されている間、入力欄には式の結果が表示されますが、ほとんどの種類のプロパティでは、それでも値を入力したり、ドラッグしたり、選んだりできます。その編集は式の下にある値を変え、式はその値を `Value` として読み取ります。[式](../../get-started/keyframe.md#expressions)を参照してください。

参照のプロパティには既存の対象を選ぶ欄があり、単位が定義されたプロパティには `%`・`°`・`×` がラベルに表示されます。詳しくは [参照先を選ぶ](../../get-started/edit-element.md#reference-targets) と、その次の節を参照してください。

ファイルの入力欄には、対応する種類のローカルファイルをドラッグ&ドロップして指定することもできます。イージングのプロパティには種類の選択とカーブのプレビューがあり、スプラインイージングではカーブの制御点をドラッグして直接調整できます。種類の選択では、組み込みのイージングが **円弧 · イーズインアウト** のように系統と種類で表示されます。カーブはキーボードでも操作できます。`Tab` で 2 つの制御点の間を移動してから次の項目へ進み、矢印キーで選択中の制御点を `0.01` ずつ、`Shift` を押しながらで `0.1` ずつ動かします。キーを 1 回押すごとに 1 回の取り消し単位になります。値の列が狭いときは、カーブが行の幅いっぱいに表示されます。

[テキスト](../library/drawables/shapes/text.md)の **テキスト** のように複数行を入力する欄では、長い行が欄の幅で折り返されます。コードの欄は折り返さず、書いたとおりの行を保ち、横にスクロールします。対象は [GLSLスクリプト](../library/filter-effects/script/glsl-script.md)、[SKSLスクリプト](../library/filter-effects/script/sksl-script.md)、[C#スクリプト](../library/filter-effects/script/csharp-script.md) エフェクトのスクリプト、シェーダーのパスノードの **コード**、**C# 式** ノードのスクリプトです。コードの欄は等幅フォントで表示され、このタブでもノード上でも、`Tab` で次の欄へ移る代わりにタブ文字を入力します。`Shift + Tab` では、これまでどおり前の欄へ戻ります。**C# 式** ノードのスクリプトは複数行になり、`Enter` で改行します。

複数の値を持つプロパティ（点や色など）では、同じメニューの **成分を分離** で値ごとに別々にアニメーションできます。[成分ごとにアニメーションする](../../get-started/keyframe.md#separate-components)を参照してください。移動の X と Y のように別々のプロパティとして保存されている値は、1 つの行にまとめて表示されます。[1 行にまとめて表示される値](../../get-started/keyframe.md#joined-rows)を参照してください。

サウンドには折りたたみ可能な **パンナー** と **チャンネルの割り当て** のセクションもあります。[マルチチャンネル音声](../../get-started/multichannel-audio.md)を参照してください。

### 数値のスクラブ

数値のボックスかそのラベルを左右にドラッグすると、値を増減できます。**`Shift`** を押しながらで粗く（10 倍）、**`Alt`**（macOS では `Command`）を押しながらで細かく（0.1 倍）調整できます。[ポインターロックを有効化](../../settings/editor.md#ポインターロックを有効化)がオンのときは、Windows と macOS ではドラッグ中にカーソルが隠れ、ドラッグを始めた位置に戻ります。macOS のトラックパッドでは、ゼロとプロパティの既定値で[触覚フィードバック](./timeline.md#トラックパッドの触覚フィードバック)が返ります。

ドラッグ中に `Esc` を押すか元に戻す操作をすると、値はドラッグを始めたときの値に戻ります。再生を始めると、ドラッグはその時点の値のまま終わります。

ボックスを押してから横に 3 ピクセル動くまではドラッグにならないので、クリックすればこれまでどおりテキストを編集でき、テキストは全体が選択された状態になります。`Enter` で新しい値を確定します。ボックスに解釈できないテキストが表示されている間は、ドラッグしても値は変わらず、ボタンを離すとテキストの編集になるので、そのまま修正できます。

範囲を持つ数値（不透明度など）は、ポインターを乗せている間、値が範囲のどこにあるかを示します。範囲がゼロをまたぐときはゼロから、そうでないときは最小値から値までボックスが塗られ、値の位置に細いつまみが立ちます。ポインターを乗せていないときは、ほかのボックスと同じ見た目です。

点、サイズ、ベクトル、太さ、角の半径、色の成分のボックスもドラッグで変更できます。各ボックスはそれぞれの成分を動かし、すべての成分が同じ値のときに表示される 1 つのボックスはすべての成分を動かします。相対的な点と矩形は、相対値なら 1 ピクセルあたり 1%、絶対値なら 1 ピクセルあたり 1 動きます。リストの項目、ノード、設定ページの数値ボックスは、通常のテキストボックスのままです。

### 計算式の入力 {/* #typing-calculations */}

数値のボックスには計算式も入力できます。`1920 / 2` と入力すると、値は `960` になります。`Enter` を押すかボックスを離れると、ボックスには計算結果が表示されます。使えるのは `+`、`-`、`*`、`/`、剰余を求める `%`、累乗の `^` と括弧です。`*`、`/`、`%` は `+` と `-` より先に、`^` はそれらすべてより先に計算されます。整数のボックスでは結果が最も近い整数に丸められ、`7 / 2` は `4` になります。

計算式は、数値のボックス、点、サイズ、ベクトル、太さ、角の半径、色の成分のボックス、カラーピッカーの不透明度のボックスで使えます。**トランスフォームの起点** のような相対的な点と矩形のボックスでは、数値の直後の `%` は割合を表し、結果全体が割合になります。`50% + 25%` は `75%` です。

`1 / 0` のように計算できないテキストの間は、ボックスが無効な入力として示され、値は変わりません。

### 色の選択とパレット

色の入力欄を押すと、Beutl のカラーピッカーが開きます。要素、レイヤー、マーカーの色、グラデーションの分岐点、プレビューのガイドの色、アクセントカラーでも同じピッカーが開きます。パレットのタブには、**新しいパレット** ボタンの下に次のものが並びます。

- **最近使った色**: ピッカーで最後に適用した 20 色。新しいものが先頭です。
- 開いているプロジェクトのパレット。**このプロジェクトに保存されています** の印が付きます。
- 自分のパレット。どのプロジェクトでも表示されます。
- **デフォルトのパレット**: CSS の名前付きの色と透明。無彩色、赤、オレンジ、黄、緑、シアン、青、紫、ピンクの順に、それぞれ明るい色から暗い色へ並びます。

色をクリックすると選択できます。現在の色と同じ色には輪が付き、ツールチップに色の名前と 16 進数の値が表示され、半透明の色には市松模様が表示されます。ブラシエディターでブラシが未設定のときに色を選ぶと、その色の単色ブラシになります。

- **新しいパレット** で、**パレット 1**、**パレット 2** のような名前の自分のパレットを追加します。
- パレットの **＋** で、現在の色を追加します。
- パレットの **…** ボタンまたは右クリックメニューでは、**名前を変更…**、**上へ移動**、**下へ移動**、**このプロジェクトに保存** または **すべてのプロジェクトで使う**、**削除** を選べます。
- パレットの色を右クリックすると、**名前を変更…**、**今の色に置き換え**、ほかのパレットへの **移動**、**削除** を選べます。
- 最近使った色やデフォルトのパレットの色を右クリックすると、**パレットに追加**（または **新しいパレットに追加…**）を選べます。最近使った色では **最近使った色から削除** も選べ、**最近使った色** のメニューには **最近使った色を消去** があります。

自分のパレットと最近使った色は Beutl の設定に保存されます。プロジェクトのパレットは変更するとすぐに[プロジェクトファイルの隣にある専用のファイル](../../get-started/project-structure.md#palettes-file)へ書き込まれ、その変更は元に戻せません。

キーボードでは、`Tab` は各パレットで 1 回だけ、最後にフォーカスした色で止まります。矢印キーで色の間を移動し、`Left` と `Right` は順番に、`Up` と `Down` は 1 行ずつ移動します。`Enter` または `Space` でフォーカスのある色を選び、メニューキーでその色のメニューを開きます。

## 複数の要素をまとめて編集する {/* #editing-several-elements */}

タイムラインで複数の要素を選択すると、固定していないタブはそれらをまとめて編集します。1 つの要素のときと同じパネルとエディターで要素の 1 つを表示し、各編集は選択中のすべての要素に 1 回の取り消し単位で反映されます。固定したタブは、固定した要素を表示し続けます。

- **すべての要素が持つものだけが表示されます。** プロパティは名前と型で対応付けられます。エフェクトやトランスフォームなどのリストの項目は、各要素での並び順に型で対応付けられるので、ある要素の最初のぼかしは別の要素の最初のぼかしに対応します。テキストと矩形を選択すると、両者に共通する描画オブジェクトのプロパティが **テキスト / 矩形** のような見出しの下に表示されます。
- **各要素は、その要素のエディターで編集したときと同じように変更を受け取ります。** 時刻は要素とともに移ります。値は、再生ヘッドが表示中の要素の先頭から進んでいるのと同じだけ各要素の先頭から進んだ位置のキーフレームに入り、**グローバル時計を使う** アニメーションでは再生ヘッドと同じ時刻のキーフレームに入ります。その時刻にキーフレームがないときは、単独の要素を編集するときと同じく、次のキーフレームに入ります。式で値が決まっている要素は式を保ち、その種類のエディターが[式の下の値を編集](../../get-started/keyframe.md#editing-under-an-expression)できる場合は、変更が式の下の値に入ります。そうでない場合、その要素は値を保ちます。キーフレームの追加や式の設定は、各要素の値に対して行われます。
- **値の違いには印が付きます。** 要素ごとに値が異なると、その行の ︙ ボタンに点が表示されます。ツールチップに各要素の値が表示され、メニューに **すべての要素をこの値にする** が表示されます。ブラシ、ペン、テクスチャーの行では、代わりに切り替え先の種類が表示されます。
- **ロックされている要素は変更されません。** プロパティの上の注意書きに、変更されない要素の数、または選択中の要素に共通するプロパティがないことが表示されます。
- **表示中の要素だけに反映される編集もあります。** ︙ メニューにはインラインのアニメーション表示がありません。ノードグラフの中の編集は、表示中の要素だけに反映されます。

## 不明な型のオブジェクト

拡張機能の未インストールなどでオブジェクトの型を解決できないときは、フォールバック表示に切り替わります。元の型名と、JSON を直接編集して保存するためのコマンドバーが表示されるため、最低限の確認や修正をその場で行えます。

保持できる未知のデータは保存時にも維持されます。代替オブジェクトが変更を保存できる共通プロパティは編集できます。データの一部を保持できず要素が保護されている場合は、該当する内容の修復・置き換え・削除に編集が制限されます。[破損した要素の復旧](../../get-started/edit-element.md#破損した要素の復旧)を参照してください。

## 関連ドキュメント

- [要素を編集する](../../get-started/edit-element.md)
- [プロジェクトの構造](../../get-started/project-structure.md)
- [ライブラリ](./library.md)
- [グラフエディタ](./graph-editor.md)

## ソース

- [`ElementPropertyTabExtension.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/ElementPropertyTab/ElementPropertyTabExtension.cs)
- [`ElementPropertyTabViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/ElementPropertyTab/ViewModels/ElementPropertyTabViewModel.cs)
- [`EngineObjectPropertyViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/ElementPropertyTab/ViewModels/EngineObjectPropertyViewModel.cs)
- [`ElementPropertyTabView.axaml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/ElementPropertyTab/Views/ElementPropertyTabView.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/ElementPropertyTab/Views/ElementPropertyTabView.axaml.cs)
- [`EngineObjectPropertyView.axaml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/ElementPropertyTab/Views/EngineObjectPropertyView.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/ElementPropertyTab/Views/EngineObjectPropertyView.axaml.cs)
- [`FallbackObjectView.axaml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/Views/FallbackObjectView.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/Views/FallbackObjectView.axaml.cs)
- [`StorageFileEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Controls/PropertyEditors/StorageFileEditor.cs)
- [`EasingEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Controls/PropertyEditors/EasingEditor.cs)
- [`EasingCurveEditor.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Controls/PropertyEditors/EasingCurveEditor.cs)
- [`GraphicsStrings.ja.resx`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Language/GraphicsStrings.ja.resx)（イージングの名前）
- [`ComponentEditors.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/PropertyEditors/Views/ComponentEditors.cs)
- [`SoundPannerEditor.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/SoundPannerProperties/Views/SoundPannerEditor.axaml)
- [`ChannelMapEditor.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/ChannelMapProperties/Views/ChannelMapEditor.axaml)
- [`TransformListItemEditor.axaml`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Editor.Components/PropertyEditors/Views/TransformListItemEditor.axaml) / [`ListItemRowsPanel.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Editor.Components/PropertyEditors/Views/ListItemRowsPanel.cs)
- [`AddToGroupHelper.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Editor.Components/Helpers/AddToGroupHelper.cs) / [`CanonicalTransformLayout.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Engine/Graphics/Transformation/CanonicalTransformLayout.cs)
- [`ColorPaletteView.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Controls/PropertyEditors/ColorPaletteView.cs) / [`ColorPaletteService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Controls/PropertyEditors/ColorPaletteService.cs) / [`DefaultColorPalette.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Controls/PropertyEditors/DefaultColorPalette.cs)
- [`LibraryItemPickerFlyoutPresenter.axaml`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Controls/Styling/PropertyEditors/LibraryItemPickerFlyoutPresenter.axaml) / [`SelectLibraryItemDialogViewModel.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Editor.Components/PropertyEditors/ViewModels/SelectLibraryItemDialogViewModel.cs) / [`LibraryThumbnailCapture.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Editor.Components/LibraryThumbnails/LibraryThumbnailCapture.cs)
- [`NumberSliderEditor.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Controls/PropertyEditors/NumberSliderEditor.cs) / [`ValueSliderField.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Controls/PropertyEditors/ValueSliderField.cs) / [`NumberBoxDrag.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Controls/PropertyEditors/NumberBoxDrag.cs) / [`NumberEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Editor.Components/PropertyEditors/ViewModels/NumberEditorViewModel.cs)
- [`MultiElementEditSession.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Editor.Components/ElementPropertyTab/ViewModels/MultiElementEditSession.cs) / [`PropertyEditorMenu.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml)
- [`StringEditor.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Controls/Styling/PropertyEditors/StringEditor.axaml) / [`CustomDataTypes.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Core/CustomDataTypes.cs)
- [`VectorEditorBase.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Controls/PropertyEditors/VectorEditorBase.cs) / [`HeaderScrubGesture.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Controls/PropertyEditors/HeaderScrubGesture.cs)
- [`FilterEffectEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Editor.Components/PropertyEditors/ViewModels/FilterEffectEditorViewModel.cs) / [`FilterEffectListItemEditor.axaml`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Editor.Components/PropertyEditors/Views/FilterEffectListItemEditor.axaml) / [`TransformHandlesOverlay.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Views/TransformHandlesOverlay.cs)
- [`PropertyEditorMenu.axaml.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml.cs) / [`PropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel.cs) / [`MeshWarp.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Graphics/FilterEffects/MeshWarp.cs)
- [`IEditingStageProvider.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Engine/IEditingStageProvider.cs) / [`PlayerViewModel.EditingStage.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl/ViewModels/PlayerViewModel.EditingStage.cs)
- [`NumberEditorHelper.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/Helpers/NumberEditorHelper.cs) / [`NumericExpressionEvaluator.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/Helpers/NumericExpressionEvaluator.cs) / [`RelativeUnitParser.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/PropertyEditors/RelativeUnitParser.cs) / [`DragSession.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/Helpers/DragSession.cs)
