---
title: キーフレーム
description: Beutlでキーフレームアニメーションを使う方法を説明します
sidebar_position: 6
---

Beutlではキーフレームを用いて、
さまざまオブジェクトにアニメーション効果をつけることができます。

ここではキーフレームが何なのかについては説明しません。
すでに知っているものとして進めます。

## 準備
アニメーションを有効にする方法です。
1. アニメーション効果をつけたいプロパティの ︙ (三点リーダ縦) をクリックします。

2. __インライン表示でアニメーションを編集__ または __アニメーションを編集__ をクリックします。

3. アニメーションが有効になり、︙ (三点リーダ縦) が ◇ (ダイアモンド型) のアイコンになります。
   この状態では、右クリックすることでメニューを開けます。

<video controls muted playsInline title="" src="_images/6.keyframe/enable-animation.mp4" />

## キーフレームを追加/削除

キーフレームを追加したいフレームで、◇ をクリックします。
◆ のようになればキーフレームが追加されています。

イージング一覧から追加したいイージングをドラッグアンドドロップで追加することもできます。

◆ をもう一度クリックすると削除できます。

<video controls muted playsInline title="" src="_images/6.keyframe/edit-keyframe.mp4" />

## キーフレームのあるフレームに移動する
アニメーションが有効になっているプロパティは以下のようになっているはずです。
![アニメーションが有効になっているプロパティエディタ](_images/6.keyframe/property.png)

この `<` または `>` をクリックすることで、前後のキーフレームに移動することができます。

## イージング

![ライブラリで選択できるイージングのプリセット](../reference/tool-tabs/_images/easings.png)

![グラフエディタ上のキーフレームとスプライン曲線](../reference/tool-tabs/_images/graph-editor.png)
メニューの __アニメーションを編集__ からアニメーションエディタを開くと、イージングを編集できます。

すでにあるキーフレームに対して、イージング一覧のイージングをドロップすると、イージングを変更できます。

また、デフォルトで設定されているイージングはスプラインイージングといい、
このイージングでは ○ 緑丸のコントロールポイントを使って、加減速を調整できます。

イージング一覧には **ホールド**（Hold）イージングもあり、次のキーフレームまで値を一定に保ちます（ステップ補間）。中間のアニメーションなしで状態を切り替えたいときに使います。

<video controls muted playsInline title="" src="_images/6.keyframe/easing.mp4" />

:::tip
コントロールポイントとキーフレームの表示が重なり、コントロールポイントが移動できなくなることがあります。  
その時は `Alt` キーを押しながらドラッグ操作をすると、コントロールポイントを移動できます。
:::

## 成分ごとにアニメーションする {/* #separate-components */}

位置の X と Y や色の各チャンネルのように複数の値を持つプロパティは、既定ではキーフレームの時刻とイージングを共有します。値ごとに別々のアニメーションを設定するには、次の手順を実行します。

1. プロパティの ︙ をクリックします。すでにアニメーションしている場合は ◇ を右クリックします。
2. __成分を分離__ をクリックします。

各成分が個別の行になり、それぞれのメニューからキーフレーム、イージング、式を設定できます。既存のキーフレームとイージングは保持されます。相対値を持つ位置や矩形では、単位の選択欄（**相対 (1 = 100%)** または **絶対 (px)**）を共有します。

__成分の分離を解除__ を選ぶと、現在時刻の値を保持し、成分のキーフレームと式を削除します。元に戻すと復元されます。

[グラフエディタ](../reference/tool-tabs/graph-editor.md#複数の成分を持つプロパティ)では、プロパティのタイマーボタンの左にあるトグルで同じ操作ができます。

## 1 行にまとめて表示される値 {/* #joined-rows */}

移動の X と Y や図形の幅と高さのように、組になる値でも別々のプロパティとして保存されているものがあります。プロパティパネルではこれらを値ごとのボックスを持つ 1 つの行にまとめ、インライン表示と[グラフエディタ](../reference/tool-tabs/graph-editor.md)では値ごとのチャンネルを持つ 1 つのレーンや行として表示します。各プロパティは、それぞれの値、キーフレーム、式を保ったままです。

- 入力した値はそれぞれのプロパティに入り、そのプロパティの範囲に従います。
- リセットと、行のキーフレーム操作（◇ ボタン、`<` と `>` ボタン、アニメーションの編集と削除）は、すべての値に対する 1 回の取り消し単位として働きます。
- 行には、値をまとめて返す式を 1 つ設定します。位置なら `new Point(Sin(Time) * 100, 0)`、サイズなら `new Size(Sin(Time) * 100, 100)` のように書きます。回転3D の 3 つの値には、`new System.Numerics.Vector3((float)Sin(Time) * 100, 100, 100)` のように `System.Numerics.Vector3` を返します。
- 行のメニューでは、**プロパティパスをコピー** と **GetPropertyコードをコピー** が、各プロパティを並べたサブメニューになります。

キーフレームの時刻、イージング、時計が値によって違うときや、式を共有していないときは、値は分かれて表示されます。プロパティパネルでは **幅** と **高さ** のような通常の行として並び、インライン表示とグラフエディタではそれぞれのレーンや行になります。揃うと再び 1 行にまとまります。行のメニューの __成分を分離__ で、分けて表示することもできます。これは表示を変えるだけで、取り消し履歴には残りません。再びまとめるには、どちらかの行のメニューから __成分の分離を解除__ を選びます。すべての値でキーフレーム時刻とイージングが同じで、式が共通か式がないときに使え、値とキーフレームはすべてそのまま残ります。ノードグラフでは、各プロパティがそれぞれの行とポートを持ちます。

| 行 | プロパティ | オブジェクト |
|----|------------|--------------|
| 位置 | X、Y | 移動、ディスプレイスメントマップの移動 |
| XY拡大率 | X拡大率、Y拡大率 | スケール、ディスプレイスメントマップの拡大 |
| 歪み | X傾き、Y傾き | 歪み |
| 回転 | X回転、Y回転、Z回転 | 回転3D |
| 中心 | 中心X、中心Y（と中心Z） | 回転3D、ディスプレイスメントマップの拡大と回転 |
| サイズ | 幅、高さ | 矩形、楕円、角丸四角形、それらのジオメトリー、オーディオビジュアライザー、平面 |
| エミッタサイズ | エミッタ幅、エミッタ高さ | パーティクルエミッタ |
| レンダリングサイズ | レンダリング幅、レンダリング高さ | 3Dシーン |
| テクスチャサイズ | テクスチャ幅、テクスチャ高さ | 描画テクスチャ |
| 半径 | 半径X、半径Y | 膨張、収縮 |
| 強さ | 強さX、強さY | 振動 |
| 基本周波数 | 基本周波数X、基本周波数Y | パーリンノイズのブラシ |

1 行にまとめた式は新しい種類の式として保存されるため、2.0.0-preview.11 で保存したプロジェクトはそれより前のバージョンでは開けません。[バージョン間の互換性](./project-structure.md#version-compatibility)を参照してください。

## アニメーションを削除
すべてのキーフレームを削除して、アニメーションを無効化するには、
◇ を右クリックしてメニューの __アニメーションを削除__ をクリックします。

複雑なシーンの場合、使っていないアニメーションを削除することで、より高速に描画できます。

## 式 {/* #expressions */}

式は、`Sin(Time) * 100` のような 1 行の C# でプロパティの値を計算します。式を設定するには、次の手順を実行します。

1. プロパティの ︙ をクリックします。アニメーションしている場合は ◇ を右クリックします。
2. __式を編集…__ をクリックし、式を入力して、✓ または `Ctrl + Enter`（macOS では `Cmd + Enter`）で確定します。

キーフレームのないプロパティでは、︙ が fx のアイコンに変わり、クリックすると式をもう一度編集できます。空の式で確定すると、メニューの __式を削除__ と同じく式が削除されます。

式で使えるものは、エディターの **ヘルプ** タブに一覧があります。主なものは次のとおりです。

| 名前 | 意味 |
|------|------|
| `Value` | 式を適用する前のプロパティの値。現在時刻のキーフレームの値、キーフレームがなければ設定値 |
| `ValueAtTime(time)` | 別の時刻での同じ値 |
| `Time`、`Start`、`Duration` | 要素の開始からの時間、要素の開始時間、要素の長さ（秒） |
| `Progress` | 現在時刻が要素のどこにあるか（`0` から `1`） |
| `GetProperty<T>(path)`、`GetProperty<T>(path, time)` | 別のプロパティの、現在または別の時刻での値。プロパティのメニューの __GetPropertyコードをコピー__ で、そのプロパティを読む呼び出しをコピーできます。 |
| `Wiggle(frequency, amplitude, octaves = 1, seed = null)` | なめらかなランダムのずれ |
| `WiggleValue(frequency, amplitude, octaves = 1, seed = null)` | 成分ごとになめらかなランダムのずれを加えた `Value` |
| `LoopOut(mode = LoopMode.Cycle, keyframes = 0)`、`LoopIn(mode = LoopMode.Cycle, keyframes = 0)` | 最後のキーフレームの後、または最初のキーフレームの前で繰り返すキーフレーム。[キーフレームを繰り返す](#looping-keyframes)を参照してください。 |

時刻は `Time` と同じく、要素の開始からの秒数で指定します。`Value + 10` はアニメーションを 10 だけ上げ、`ValueAtTime(Time - 0.5)` はプロパティ自身のアニメーションを 0.5 秒遅れてたどります。

呼び出しを入力せずに別のプロパティにリンクするには、メニューの __別のプロパティにリンク__ を選び、リンク先のプロパティをクリックします。別の要素のプロパティも選べます。選べるのは値の型が同じプロパティだけで、`Esc` でキャンセルします。Beutl は対応する `GetProperty` の呼び出しを式に設定します。リンクを外すには __式を削除__ を使います。この項目は、1 つの要素だけを編集しているときに表示されます。

`Wiggle` は 1 秒におよそ `frequency` 回変化し、正負とも `amplitude` の範囲に収まります。`Value + Wiggle(2, 10)` では、値がアニメーションを中心に最大 10 だけ揺れます。`octaves` を増やすと（最大 16）細かい揺れが加わります。揺れ方はプロパティごとに異なり、プレビューと書き出しで同じになります。複数のプロパティを同じように揺らすには、同じ `seed` を指定します。

`Wiggle` が返すのは 1 つの数値で、同じ引数で呼ぶと同じ値になるため、X と Y の両方に足しても位置は斜めにしか動きません。`WiggleValue(frequency, amplitude, octaves = 1, seed = null)` は、`Value` の成分ごとに別々のずれを加えた値を返します。位置に `WiggleValue(2, 40)` を設定すると、X と Y がそれぞれ最大 40 ずつ別々に揺れます。数値と、位置・サイズ・矩形・色のように数値でできた値で使え、ほかの種類の値では式がエラーで止まります。色では赤・緑・青が 0〜255 の目盛りで最大 `amplitude` だけ揺れ、不透明度は変わりません。1 つの数値では、`WiggleValue(2, 10)` は `Value + Wiggle(2, 10)` と同じ結果になります。

複数の値を 1 行にまとめた行では、`Value` もそれらをまとめた値になります。位置なら `Point` なので、`Value + new Point(10, 0)` でアニメーションする位置を 10 ピクセル右へずらせます。

### キーフレームと式を併用する {/* #keyframes-and-expressions */}

プロパティにはキーフレームと式を同時に設定できます。式のあるプロパティにキーフレームを追加しても式は残り、最初のキーフレームは式の下の値を取るので、画面は変わりません。式を設定してもキーフレームは残ります。値を決めるのは式です。キーフレームの動きを生かすには、式に `Value` を書きます。

このときプロパティのボタンには、小さな fx のバッジが付いた ◇ が表示され、ツールチップに両方が設定されていることが示されます。クリックすると、通常どおり再生位置のキーフレームを追加または削除し、右クリックでメニューが開きます。[グラフエディタ](../reference/tool-tabs/graph-editor.md)のプロパティツリーでも、式のあるプロパティに fx の印が付きます。

### キーフレームを繰り返す {/* #looping-keyframes */}

`LoopOut` は最後のキーフレームの後で、`LoopIn` は最初のキーフレームの前で、プロパティのキーフレームを繰り返します。少ないキーフレームで、要素全体にわたって動きを続けられます。キーフレームのあるプロパティに、次のどちらかを式として設定します。

- `LoopOut(mode = LoopMode.Cycle, keyframes = 0)`
- `LoopIn(mode = LoopMode.Cycle, keyframes = 0)`

`LoopOut` は最後のキーフレームまで、`LoopIn` は最初のキーフレームから先で `Value` を返すので、その間はキーフレームのとおりに再生されます。その外側での動き方は `mode` で選びます。

- `LoopMode.Cycle`: キーフレームを何度も繰り返し再生します。
- `LoopMode.PingPong`: 逆再生と再生を交互に繰り返します。
- `LoopMode.Offset`: 毎回、前の回が終わった値から再生し直すので、変化が積み重なります。
- `LoopMode.Continue`: 最後のキーフレーム（`LoopIn` では最初のキーフレーム）での速さと向きのまま動き続けます。そこでイージングによって止まっていれば、値はそのままです。

`keyframes` を指定すると、`LoopOut` では最後から、`LoopIn` では最初から数えたその数のキーフレームの時刻だけを繰り返します。`0` ではすべてを使います。成分を個別にアニメーションしている場合や、複数の値を 1 行にまとめた行では、すべての値のキーフレームの時刻を合わせて数えます。キーフレームの時刻が 2 つ未満のときは、どちらも `Value` を返します。

例:

- `LoopOut()` は、アニメーション全体を要素の終わりまで繰り返します。
- `LoopOut(LoopMode.PingPong)` は、最初と最後のキーフレームの間を往復します。
- `0` から `90` へのキーフレームを打った回転に `LoopOut(LoopMode.Offset)` を設定すると、1 回ごとに 90 度ずつ回り続けます。
- `LoopOut(LoopMode.Cycle, 2)` は、前のキーフレームを 1 回再生したあと、最後の 2 つだけを繰り返します。
- `LoopIn(LoopMode.Continue)` は、最初のキーフレームより前でも、動き始めの速さのまま動きを続けます。

`Offset` と `Continue` は値を足し合わせるので、数値と、位置・サイズ・色のように数値でできた値で使えます。スイッチのようなほかの種類の値では式がエラーで止まり、プロパティには式を適用する前の値が使われます。`Cycle` と `PingPong` はどの種類の値でも使えます。

### 式の下の値を編集する {/* #editing-under-an-expression */}

式のあるプロパティの入力欄には式の結果が表示されますが、式の下にある値は編集できます。

- 入力したり選んだりした値は、式の下の値を置き換えます。対象は再生位置のキーフレーム、キーフレームの間では次のキーフレーム、キーフレームがなければ設定値です。キーフレームの間では、入力欄には編集するキーフレームの時刻での結果が表示されます。
- 点・サイズ・矩形のボックスの 1 つや、カラーホイールの R・G・B のボックスの 1 つに入力すると、式の下の値のうちその成分だけが変わります。ほかの成分はそれぞれの値のままです。
- ボックスをドラッグすると、式の下の値がドラッグした分だけ動きます。値 `100` に式 `Value + 50` が設定されていると入力欄には `150` と表示され、`160` までドラッグすると値は `110` になります。
- 入力するためにボックスをクリックすると、式の下の値が表示され、ボックスを離れると再び結果が表示されます。

これは、数値、点・サイズ・矩形のボックス、色と[カラーグレーディング](../reference/tool-tabs/color-grading.md)タブのカラーホイール、スイッチ、選択肢、時間、フォント、イージングで使えます。ブラシ、ペン、トランスフォーム、リストのようにオブジェクトを変えるエディターと、テキストの入力欄は、式が設定されている間は無効になります。

## ソース

- [`ComponentAnimations.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Animation/ComponentAnimations.cs)
- [`PropertyEditorMenu.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml)
- [`CombinedEditorAttribute.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Core/CombinedEditorAttribute.cs) / [`PropertyPair.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Editor.Components/PropertyEditors/ViewModels/PropertyPair.cs)
- [`ComponentExpression.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Engine/Engine/Expressions/ComponentExpression.cs)
- [`ExpressionGlobals.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals.cs) / [`ExpressionGlobals{T}.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals%7BT%7D.cs) / [`WiggleNoise.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/WiggleNoise.cs)
- [`ExpressionGlobals{T}.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals%7BT%7D.cs) / [`LoopMode.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Engine/LoopMode.cs) / [`KeyFrameContinuation.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Animation/KeyFrameContinuation.cs) / [`ComponentAnimations.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Animation/ComponentAnimations.cs)（`LoopOut`、`LoopIn`、`WiggleValue`）
- [`VectorValues.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/PropertyEditors/VectorValues.cs) / [`GradingColorComponentsEditor.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/PropertyEditors/GradingColorComponentsEditor.cs)（式の下で 1 つの成分を編集する処理）
- [`PropertyEditorMenu.axaml.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml.cs) / [`ExpressionEditorFlyout.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/PropertyEditors/Views/ExpressionEditorFlyout.cs) / [`PropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel.cs)
- [`Strings.ja.resx`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Language/Strings.ja.resx)
