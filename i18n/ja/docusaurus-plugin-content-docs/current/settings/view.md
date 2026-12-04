---
title: 表示
description: Beutlの言語、テーマなどの設定を説明します。
---
![表示設定のスクリーンショット](_images/view-settings.png)
## テーマ

- **ダーク** **（既定値）**: Beutl 独自のニアブラックテーマ。
- **ダーク (クラシック)**: **ダーク** のデザイン上書きを適用しない、シンプルなダークテーマ。
- **ライト**
- **ハイコントラスト**
- **システムに従う**

テーマが独自のアクセントカラーを持つ場合、[アクセントカラー](#アクセントカラー)を手動指定していなければそちらが適用されます。**ダーク** は青系（`#2563EB`）を使用し、ほかの組み込みテーマは OS の設定に従います。

拡張機能が登録したカスタムテーマも、組み込みテーマと並んでこの一覧に表示されます。詳しくは[開発可能な拡張機能](../extensions/available-extensions.md)を参照してください。

:::note
Beutl 1.x からの設定は自動で移行されます。**ライト**・**ハイコントラスト**・**システムに従う** を選択していた場合はそのまま引き継がれ、旧既定値だった場合は新しい **ダーク** テーマに切り替わります。
:::

## 言語

- 日本語
- 英語
- 中国語（簡体字）
- 韓国語
- スペイン語

## アクセントカラー

UI に適用する任意のアクセントカラーを設定できます。

![アクセントカラーの設定画面のスクリーンショット](_images/accent-color.png)

## ネイティブのコンテキストメニューを使用

右クリックメニュー（テキストボックスのメニューを含む）を macOS 標準のネイティブメニューで表示し、システムの見た目・キーボード操作・アクセシビリティを適用します。再起動不要で、次に開くメニューから反映されます。

ネイティブメニューは Beutl のテーマではなく macOS のライト／ダーク外観に従い、項目アイコンは表示されません。非テキストの見出しなどネイティブメニュー非対応の要素を含むメニューのみ Beutl 独自のスタイルで表示されます。すべて Beutl のメニューに戻したい場合はオフにしてください。

macOS のみ表示。既定値: **オン**

## ソース

- [`LocalizeService.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Language/LocalizeService.cs)
- [`ViewSettingsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/ViewModels/SettingsPages/ViewSettingsPageViewModel.cs)
- [`NativeContextMenus.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Controls/NativeContextMenu/NativeContextMenus.cs)
