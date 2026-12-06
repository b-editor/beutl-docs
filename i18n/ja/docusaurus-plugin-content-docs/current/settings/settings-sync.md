---
title: 設定の同期
description: サインインしているすべてのパソコンで、同じ設定を使います。
---

設定の同期を使うと、Beutl アカウントでサインインしたすべてのパソコンで設定を共有できます。同期対象の各パソコンを「環境」と呼びます。

## 同期をオンにする

**設定 → アカウント** を開いてサインインします。サインアウトしている間は同期が一時停止し、その間に行った変更は同じアカウントで再度サインインしたときにアップロードされます。

**設定の同期** セクションで **同期をオンにする** をクリックします。クラウド上にすでに同期データがある場合は、初期状態の反映方法を選びます。

- **クラウドの設定を使う**
- **この環境の設定でクラウドを置き換える**

どちらを選んでも、ほかの環境が持つ固有の値は変更されません。

## 同期する項目

**同期する項目** で同期するカテゴリを選択できます。

- **設定**: 設定ダイアログ内の各種設定（**フォント** と **プライバシー** の設定はローカルにのみ保存され、同期されません）。
- **キーマップ**: キーボードショートカット。
- **プロンプトライブラリ**: AI プロンプトライブラリのテンプレートとピン留め済みプロンプト（ピン留めしていないプロンプトは対象外）。
- **カラーパレット**: 共通カラーパレット（最近使った色とプロジェクトに保存したパレットは対象外）。
- **ピン留めした項目**: ピッカーでピン留めした項目。フォント、ライブラリ項目のピッカーの項目、FFmpeg の動画・音声コーデック、書き出しタブのプロファイルピッカーのプロファイルとプリセットが対象です。2 つの環境で同じ一覧を変更した場合は、後から同期した一覧が使われます。インストールされていないフォントなど、このパソコンにない項目の名前も残ります。
- **ブラウザ**: [ブラウザ](../reference/tool-tabs/web-browser.md)タブのブックマークと[検索・プライバシーの設定](../reference/tool-tabs/web-browser.md#検索プライバシー)（検索エンジン、検索候補、ダウンロード履歴の記録、広告ブロック、フィルターリスト）。ダウンロード履歴そのものと **エージェントのブラウザ操作を許可** は、ローカルにのみ保存されます。
- **ドックレイアウト**: [保存したドックレイアウト](../reference/tool-tabs/dock-layout.md)。ある環境でレイアウトを保存・名前変更・削除すると、ほかの環境でも同じように反映されます。
- **書き出しプリセット**: [書き出し](../reference/tool-tabs/output.md)タブで作成したプリセット（保存先のファイルは含みません）。組み込みのプラットフォーム向けプリセットは同期されません。
- **テンプレート**: Beutl のホームフォルダーにある `templates` フォルダーの直下のオブジェクトテンプレートと、ノードテンプレート。パッケージでインストールしたテンプレートは同期されません。大きすぎて同期できないテンプレートはプレビュー画像なしで同期され、それでも大きすぎる場合はこのパソコンにのみ残り、ステータス行に表示されます。
- **拡張機能の設定**: インストール済みの拡張機能のうち、作者が同期の対象と宣言した設定。

同期をオンにしたとき、またはカテゴリを再びオンにしたときは、ピン留めした項目、ブックマーク、ドックレイアウト、書き出しプリセットについて両方の項目が残ります。同じ名前のレイアウトやプリセットが両方にある場合は、選んだ方法に従います。

## 環境ごとの値

GPU、フレームキャッシュ、ノードキャッシュなど端末に依存する設定は環境ごとに個別保存され、項目名の横に **環境ごと** アイコンが表示されます。これらの変更はこの環境にのみ適用されます。

同期がオンの間、同期対象の設定ページ右上には **変更を … に適用** セレクターが表示されます。設定ダイアログを開くたびに **すべての環境** へリセットされ、ダイアログ内で別の設定ページへ移動しても選択状態が維持されます。

- **すべての環境**: 固有の上書き値を持たないすべての環境で使われる共通値を変更します。
- **この環境**: このパソコン専用の値を設定します。
- **ほかの環境（環境名）**: その環境の値が表示され、変更はその環境にだけ適用されます。このパソコンの設定は変わりません。GPU や、エージェントタブの **既定のプロバイダー**・**既定のモデル**・**既定の権限モード** のように、その環境のパソコンでしか変更できない設定は読み取り専用で表示され、同期しない設定は表示されません。

環境間で値が異なる項目には **環境によって値が異なります** マークが表示されます。メニューを開くと各環境の値を確認でき、共通設定では **この環境を既定に戻す** や **すべての環境をこの値にそろえる** も実行できます。ほかの環境を選んでいるときは、前者はその環境に対して実行されます。

## 同期の管理

- **今すぐ同期**: 即座に同期を実行します。ステータス行に最終同期時刻、または失敗理由が表示されます。
- **その他の操作**: **同期をオフにする** と **クラウドの同期データを削除** を行えます。クラウドデータを削除するとこの環境の同期がオフになり、ほかの環境も設定を保持したまま同期を停止します。同期がオフのときにも表示される **ファイルにエクスポート…** と **ファイルからインポート…** もここにあります。[設定をファイルにエクスポートする](#exporting-to-a-file)を参照してください。
- **環境**: この環境が先頭に表示されます。**名前を変更** で環境名を変更でき、他環境の **削除** を選ぶとその環境の固有値を削除して同期を解除します。

起動時と **今すぐ同期** のほか、設定を変更してから約 2 秒後、前回の同期から 30 秒以上たってメインウィンドウがアクティブになったとき、前回の同期から 10 分後にも同期します。そのため、ほかの環境での変更は再起動しなくても反映されます。

同期によって表示言語が変わった場合は、Beutl の再起動後に反映される旨が通知されます。

同期がオンの間、アカウントのほかの環境で使われている拡張機能のうち、この環境になく、アカウントのライブラリにあるものがあると、通知でお知らせします。各拡張機能のお知らせは 1 回だけです。**開く** を押すと拡張機能ウィンドウの **ライブラリ** が開き、そこからインストールできます。自動でインストールされることはありません。

## 設定をファイルにエクスポートする {/* #exporting-to-a-file */}

**ファイルにエクスポート…** は、このパソコンの設定を 1 つの JSON ファイル（既定の名前は `beutl-settings-<日付>.json`）に保存します。バックアップや、クラウドを使わずにほかのパソコンへ設定を移すときに使えます。ファイルには **テンプレート** 以外の上記のカテゴリがすべて含まれ、同期でアップロードされる内容だけが入ります。ファイルのパス、秘密情報、ウィンドウの位置、最近使ったファイルは含まれません。

**ファイルからインポート…** は先にファイルを読み取り、大きすぎるファイル、Beutl の設定ファイルではないファイル、新しいバージョンの Beutl で書き出されたファイル、破損したファイルは、何も変更せずに読み込みを中止します。それ以外の場合は確認のあとで次のように取り込みます。

- 現在の設定をファイルの設定で上書きします。GPU やキャッシュサイズなど環境ごとの設定は、この環境で書き出したファイルからのみ取り込みます。
- キーボードショートカットは、同じ OS で書き出したファイルからのみ取り込みます。
- プリセット、レイアウト、ブックマークなどの一覧には、ファイルの項目を追加します。両方にある項目はファイルの内容になり、既存の項目は削除されません。

同期がオンのときは、取り込んだ変更も手動の変更と同じようにほかの環境へ反映されます。

## ソース

- [`SettingsSyncSection.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/SettingsSyncSection.axaml) / [`SettingsSyncSectionViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/SettingsPages/SettingsSyncSectionViewModel.cs)
- [`SettingsSyncScopeSelector.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/SettingsSyncScopeSelector.axaml) / [`SettingsSyncRowIndicator.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/SettingsSyncRowIndicator.axaml) / [`SettingsSyncScopeViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/SettingsPages/SettingsSyncScopeViewModel.cs)
- [`SettingSyncScope.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Configuration/SettingSyncScope.cs) / [`SettingsSyncService.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Api/Services/SettingsSync/SettingsSyncService.cs)
- [`SettingsSyncPromptLibraryDocument.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/SettingsSync/SettingsSyncPromptLibraryDocument.cs) / [`SettingsSyncColorPalettesDocument.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/SettingsSync/SettingsSyncColorPalettesDocument.cs)
- [`SettingsStrings.ja.resx`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Language/SettingsStrings.ja.resx)
- [`SettingsSyncSectionViewModel.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/SettingsPages/SettingsSyncSectionViewModel.cs) / [`AppRuntime.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/AppRuntime.cs)（カテゴリ）
- [`SettingsSyncPickerPinsDocument.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Api/Services/SettingsSync/SettingsSyncPickerPinsDocument.cs) / [`SettingsSyncBrowserDocument.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/SettingsSync/SettingsSyncBrowserDocument.cs) / [`SettingsSyncDockLayoutsDocument.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/SettingsSync/SettingsSyncDockLayoutsDocument.cs) / [`SettingsSyncOutputPresetsDocument.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/SettingsSyncOutputPresetsDocument.cs) / [`SettingsSyncTemplatesDocument.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/SettingsSync/SettingsSyncTemplatesDocument.cs) / [`SettingsSyncExtensionSettingsDocument.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Api/Services/SettingsSync/SettingsSyncExtensionSettingsDocument.cs)
- [`SettingsSyncScopeViewModel.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/SettingsPages/SettingsSyncScopeViewModel.cs) / [`SettingsSyncScopes.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Api/Services/SettingsSync/SettingsSyncScopes.cs)（ほかの環境）
- [`SettingsSyncService.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Api/Services/SettingsSync/SettingsSyncService.cs)（同期のタイミング） / [`SettingsSyncExtensionsNotifier.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/SettingsSyncExtensionsNotifier.cs)
- [`SettingsSyncExportFile.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Api/Services/SettingsSync/SettingsSyncExportFile.cs)（エクスポートとインポート）
