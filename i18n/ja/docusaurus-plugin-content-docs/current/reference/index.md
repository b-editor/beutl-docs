---
title: "リファレンス"
description: "Beutl 2.x の API およびライブラリのリファレンス。"
sidebar_position: 4
---

# リファレンス

Beutl のリファレンスドキュメントです。

- [ライブラリ](./library/index.md) — エディタの「ライブラリ」パネルに登録されている全オブジェクト
- [ツールタブ](./tool-tabs/index.md) — エディタで利用できるツールタブ一覧

## アプリの状態

タイトルバーの **フィードバック** の隣にある **ステータス** を開くと、描画環境、メモリやフレームキャッシュの使用量、バックグラウンド処理、Live MCP の状態と接続先、Beutl アカウントを確認できます。**AIジョブを開く** からジョブの一覧を開けます。バックグラウンドで何も実行していないときは、ボタンにパルスのアイコンが表示されます。処理の実行中は、処理の種類ごとのアニメーションが表示されます。

- **起動処理**: パルスのアイコンに沿って光が流れます。
- **書き出し**: 書き出した割合に応じて、格子状に並んだ点が点灯します。40% のときは 16 個のうち 6 個が点灯し、次の 1 個が脈打ちます。複数の書き出しがあるときは、その平均を示します。拡張機能の書き出しのように、実行中のどの書き出しも進み具合が分からないときは、点が 1 つずつ埋まり、消えてからまた繰り返します。
- **AIジョブ**: 同じ格子状の点を、光の帯が角から角へ横切ります。
- **[アプリの更新](../get-started/install.md#beutl-を更新する)**: ダウンロードの進み具合に合わせて下向き矢印の周りのリングが埋まり、サイズが分からない間はリングが回ります。更新のインストール中は、矢印が回転する歯車に変わります。

複数の処理を同時に実行しているときは、2.4 秒ずつ交代で表示されます。更新のリングは、ほかの処理の実行中も自分の番に進み具合を示し、ポップアップとツールチップには割合とサイズが表示されます。

ポップアップの **バックグラウンド処理** には、実行中の書き出しが 1 つずつ、進み具合と残り時間、**書き出しを停止** ボタンとともに表示されます。[書き出し](./tool-tabs/output.md#title-bar)を参照してください。

## ソース

- [`TitleBarStatusView.axaml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/Views/TitleBarStatusView.axaml)
- [`TitleBarStatusViewModel.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/ViewModels/TitleBarStatusViewModel.cs)
- [`StatusStrings.ja.resx`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Language/StatusStrings.ja.resx)
- [`TitleBarActivityIndicator.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl/Views/TitleBarActivityIndicator.cs) / [`TitleBarStatusViewModel.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl/ViewModels/TitleBarStatusViewModel.cs)
- [`TitleBarActivityIndicator.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Views/TitleBarActivityIndicator.cs) / [`TitleBarStatusView.axaml`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Views/TitleBarStatusView.axaml)（実行中の書き出し）
