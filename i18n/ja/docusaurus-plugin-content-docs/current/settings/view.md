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

## アプリのアイコン

Beutl 自身が表示するアイコンを選びます。

- **ダーク** **（既定）**
- **ライト**
- **テーマに合わせる**: アプリケーションのテーマがライトのときはライトのアイコン、それ以外のときはダークのアイコンを使います。**システムに従う** の場合は、システムの外観で決まります。macOS では、Beutl を終了している間にシステムの外観が変わっても、Dock のアイコンは Beutl を起動し直すまで変わりません。

アイコンはすべての Beutl のウィンドウ、タイトルバー、**情報** ページに表示されます。OS がアイコンを表示する場所にも反映されます。Windows では、スタートメニュー・デスクトップ・タスクバーにある実行中の `Beutl.exe` へのショートカット（自分で選んだアイコンのショートカットと、全ユーザー向けのインストールが共有フォルダーに作ったショートカットを除く。後者は元のアイコンのままです）、macOS では Dock のアイコン（Beutl が起動していないときも。preview.19 より前にピン留めしたタイルはピン留めし直してください）、Linux では Flatpak または `.deb` でインストールした Beutl のランチャーです。GNOME では、ランチャーの新しいアイコンはシェルがアイコンを描き直す次回のサインイン後に表示されることがあります。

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

## モーションを減らす

**モーションを減らす** をオンにすると、画面の要素が時間をかけてスライドしたり、大きくなったり、まわりを押しのけたりしなくなります。表示されたり消えたりするパネル・カード・行はその場でフェードし、それ以外はすぐに新しい位置と大きさになります。対象は、エキスパンダー、プロジェクト一覧、バージョン管理タブのページ、エージェントタブ、ポインターを合わせると大きさが変わる要素、タイムラインのクリップ・インラインレーン・クリップへのスクロール・全体表示へのズームです。設定は再起動しなくてもすぐに反映されます。

すべてのアニメーションが対象ではありません。スイッチのつまみ、選択を示すインジケーター、タイトルバーのステータスのアイコンのように処理中を示す表示は、これまでどおり動きます。OS のアニメーションを減らす設定には従いません。

既定値: **オフ**

## ソース

- [`LocalizeService.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Language/LocalizeService.cs)
- [`ViewSettingsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/ViewModels/SettingsPages/ViewSettingsPageViewModel.cs)
- [`ViewConfig.cs`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl.Configuration/ViewConfig.cs) / [`ViewSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl/Pages/SettingsPages/ViewSettingsPage.axaml) / [`SettingsStrings.resx`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl.Language/SettingsStrings.resx)（**アプリのアイコン**）
- [`NativeContextMenus.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Controls/NativeContextMenu/NativeContextMenus.cs)
- [`ViewSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Pages/SettingsPages/ViewSettingsPage.axaml) / [`ViewConfig.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Configuration/ViewConfig.cs) / [`UiMotion.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Controls/UiMotion.cs)（モーションを減らす）
