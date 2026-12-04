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

## 環境ごとの値

GPU、フレームキャッシュ、ノードキャッシュなど端末に依存する設定は環境ごとに個別保存され、項目名の横に **環境ごと** アイコンが表示されます。これらの変更はこの環境にのみ適用されます。

同期がオンの間、同期対象の設定ページ右上には **変更を … に適用** セレクターが表示されます。設定ダイアログを開くたびに **すべての環境** へリセットされ、ダイアログ内で別の設定ページへ移動しても選択状態が維持されます。

- **すべての環境**: 固有の上書き値を持たないすべての環境で使われる共通値を変更します。
- **この環境**: このパソコン専用の値を設定します。

環境間で値が異なる項目には **環境によって値が異なります** マークが表示されます。メニューを開くと各環境の値を確認でき、共通設定では **この環境を既定に戻す** や **すべての環境をこの値にそろえる** も実行できます。

## 同期の管理

- **今すぐ同期**: 即座に同期を実行します。ステータス行に最終同期時刻、または失敗理由が表示されます。
- **その他の操作**: **同期をオフにする** と **クラウドの同期データを削除** を行えます。クラウドデータを削除するとこの環境の同期がオフになり、ほかの環境も設定を保持したまま同期を停止します。
- **環境**: この環境が先頭に表示されます。**名前を変更** で環境名を変更でき、他環境の **削除** を選ぶとその環境の固有値を削除して同期を解除します。

同期によって表示言語が変わった場合は、Beutl の再起動後に反映される旨が通知されます。

## ソース

- [`SettingsSyncSection.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/SettingsSyncSection.axaml) / [`SettingsSyncSectionViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/SettingsPages/SettingsSyncSectionViewModel.cs)
- [`SettingsSyncScopeSelector.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/SettingsSyncScopeSelector.axaml) / [`SettingsSyncRowIndicator.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/SettingsSyncRowIndicator.axaml) / [`SettingsSyncScopeViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/SettingsPages/SettingsSyncScopeViewModel.cs)
- [`SettingSyncScope.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Configuration/SettingSyncScope.cs) / [`SettingsSyncService.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Api/Services/SettingsSync/SettingsSyncService.cs)
- [`SettingsSyncPromptLibraryDocument.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/SettingsSync/SettingsSyncPromptLibraryDocument.cs) / [`SettingsSyncColorPalettesDocument.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/SettingsSync/SettingsSyncColorPalettesDocument.cs)
- [`SettingsStrings.ja.resx`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Language/SettingsStrings.ja.resx)
