---
title: プライバシー
description: デスクトップの使用状況と診断情報の収集を設定します。
---

**設定 → プライバシー** の **テレメトリ** セクションで、Beutl が収集する使用状況・診断情報を管理できます。

![情報収集をオフにしたテレメトリ設定](_images/telemetry-settings.png)

## アプリケーション

デスクトップの詳細な使用状況の収集をオン／オフします。収集対象はセッション開始・稼働時間、プロジェクト操作・書き出しの結果、使用したツールタブと機能、確定した編集、編集したプロパティ名、有効なエフェクトの種類です。

プロジェクト名・ファイル名・パス・URL・プロンプト・検索語・コマンド引数・プロパティ値・メディア素材の内容は収集されません。**アプリケーション** をオフにすれば、いつでも収集を停止できます。

## ログ

**ログ** を有効にすると、アプリケーション・パッケージ管理・API クライアントの各テレメトリスイッチも連動してオンになります。個別にオフにしたい場合は、先に **ログ** をオフにしてください。

## ソース

- [`PrivacySettingsPage.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/PrivacySettingsPage.axaml)
- [`PrivacySettingsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/SettingsPages/PrivacySettingsPageViewModel.cs)
- [`UsageTelemetry.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Editor/Services/UsageTelemetry.cs)
- [`SettingsStrings.ja.resx`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Language/SettingsStrings.ja.resx)
