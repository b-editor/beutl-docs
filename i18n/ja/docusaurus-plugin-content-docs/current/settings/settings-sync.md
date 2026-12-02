---
title: 設定の同期
description: サインインしているすべてのパソコンで、同じ設定を使います。
---

設定の同期を使うと、Beutlアカウントでサインインしているすべての環境で同じ設定を使えます。同期するパソコンの1台1台が、それぞれ1つの環境です。

## 同期をオンにする

**設定 → アカウント** を開いてサインインします。同期にはサインインが必要です。サインアウトしている間は同期が一時停止し、その間の変更はもう一度サインインしたときにアップロードされます。

**設定の同期** セクションで **同期をオンにする** をクリックします。クラウドにすでに同期データがある場合は、始め方を選びます。

- **クラウドの設定を使う**
- **この環境の設定でクラウドを置き換える**

どちらを選んでも、ほかの環境の固有の値は変わりません。

## 同期する項目

**同期する項目** で、同期するカテゴリを選びます。

- **設定**: 設定ダイアログの値です。**フォント** と **プライバシー** の設定は、パソコンの外に出ません。
- **キーマップ**: キーボードショートカットです。
- **プロンプトライブラリ**: AI のプロンプトライブラリのテンプレートとピン留めしたプロンプトです。ピン留めしていないプロンプトは同期しません。
- **カラーパレット**: カラーパレットです。最近使った色と、プロジェクトに保存したパレットは同期しません。

## 環境ごとの値

GPU、フレームキャッシュ、ノードキャッシュなど、パソコンによって変わる設定は、環境ごとに値を持ちます。その行には、名前のあとに **環境ごと** のアイコンが表示されます。ここでの変更は、この環境にだけ反映されます。

同期がオンの間、同期する設定があるページでは、ページのタイトルの右に **変更を … に適用** が表示されます。**すべての環境** を選ぶと共通の値を変更します。固有の値を持つ環境以外は、この値を使います。**この環境** を選ぶと、このパソコンだけの値になります。設定ダイアログを開いたときは **すべての環境** が選ばれています。

環境によって値が異なる行には、マーク（**環境によって値が異なります**）が表示されます。そのメニューには、値ごとに、その値を使う環境が表示されます。共通の設定では、**この環境を既定に戻す** と **すべての環境をこの値にそろえる** も選べます。

## 同期の管理

- **今すぐ同期** で、すぐに同期します。状態の行には、最後に同期した時刻か、最後の同期が失敗した理由が表示されます。
- **その他の操作** ボタンに、**同期をオフにする** と **クラウドの同期データを削除** があります。データを削除すると、この環境の同期はオフになります。ほかの環境は同期を停止し、設定はそのまま残ります。
- **環境** の一覧では、この環境が最初に表示されます。**名前を変更** で名前を変更できます。ほかの環境の **削除** を選ぶと、その環境の固有の値が削除されます。そのパソコンは同期を停止し、もう一度オンにするよう求めます。

同期によって言語が変更されたときは、Beutlを再起動すると反映されることが通知されます。

## ソース

- [`SettingsSyncSection.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/SettingsSyncSection.axaml) / [`SettingsSyncSectionViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/SettingsPages/SettingsSyncSectionViewModel.cs)
- [`SettingsSyncScopeSelector.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/SettingsSyncScopeSelector.axaml) / [`SettingsSyncRowIndicator.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/SettingsSyncRowIndicator.axaml) / [`SettingsSyncScopeViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/SettingsPages/SettingsSyncScopeViewModel.cs)
- [`SettingSyncScope.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Configuration/SettingSyncScope.cs) / [`SettingsSyncService.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Api/Services/SettingsSync/SettingsSyncService.cs)
- [`SettingsSyncPromptLibraryDocument.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/SettingsSync/SettingsSyncPromptLibraryDocument.cs) / [`SettingsSyncColorPalettesDocument.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/SettingsSync/SettingsSyncColorPalettesDocument.cs)
- [`SettingsStrings.ja.resx`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Language/SettingsStrings.ja.resx)
