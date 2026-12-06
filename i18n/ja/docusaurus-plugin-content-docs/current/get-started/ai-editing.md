---
title: AIエージェントと編集する
description: AIコーディングエージェントをセットアップし、対話しながらプロジェクトを編集する方法を説明します
sidebar_position: 8
---

Claude Code や Codex などの **AI コーディングエージェント** を使って、Beutl のプロジェクトを直接編集できます。「タイトルをフェードインさせて」「全カットにビネットを追加して」のように自然な言葉で指示すると、開いているプロジェクトへ変更が適用されます。編集内容は **プレビューとタイムラインへ即座に反映** され、すべてアンドゥ履歴に記録されるため、いつでも元に戻せます。

## 前提条件

- AI コーディングエージェント（[Claude Code](https://code.claude.com/docs/) や Codex など）がインストールされていること。ターミナルではなく Beutl のエージェントタブで使う場合は、[プロバイダー](../advanced/ai-agents.md#providers)として追加します。
- Beutl のプロジェクトが用意されていること（未作成の場合は[プロジェクトを作成する](./create-project.md)を参照）。

## 1. 連携をインストールする

1. **設定 → AI エージェント** を開きます。
2. 使用する **エージェント** を選択します（Claude Code、Codex、Cursor、Gemini CLI など多数に対応しています）。
3. **インストール範囲** を選択します。
   - **プロジェクト**: 1 つのプロジェクトフォルダーにのみインストールします。お試し利用に適しています。
   - **グローバル（ユーザープロファイル）**: どのフォルダーからでも利用できます。
4. **コンポーネント**（スキル・サブエージェント・MCP サーバー）にチェックを入れたまま **インストール** をクリックします。

インストールすると、Beutl プロジェクト編集用のガイドと接続設定が自動で登録されます（設定ファイルの書き込みまたは登録コマンドの実行）。自動登録に対応していない場合や失敗した場合は、画面に表示される手順に従って設定してください。

preview.8 から更新した場合は連携を再インストールしてください。従来の `beutl-live` 接続とトークンは単一の `beutl-agent` サーバーに統合されています。カスタマイズ済みのスキルやサブエージェントファイルは、上書き前に自動でバックアップされます。

## 2. エージェントと編集する

1. Beutl でプロジェクトを開きます。
2. プロジェクトフォルダー内でエージェントを起動します。内蔵の[ターミナルタブ](../reference/tool-tabs/terminal.md)は最初からプロジェクトフォルダーで開くため便利です（Claude Code の場合は `claude` を実行）。
3. 編集内容を指示します。例:

```text
濃紺の背景と、最初の1秒でフェードインするタイトルを追加して。
```

エージェントは `beutl-agent` サーバーの `list_instances` と `list_scenes` を使って起動中のエディターとシーンを検出し、対象を選んで `instanceId` と `sceneId` を各編集リクエストに渡します。複数のプロジェクトやシーンを開いている場合は、対象を明示して指示してください。作業に合わせてプレビューとタイムラインがリアルタイムに更新されます。

:::tip
**設定 → AI エージェント** の **Live MCP の編集を追跡（実験的）** を有効にすると、エージェントの編集に合わせて表示シーン・再生位置・プロパティエディターが自動で追従します。エージェントが `instanceId` を省略した場合は、起動中のエディターではなくプロジェクトファイルをヘッドレスで編集します。
:::

## 3. 結果を確認する

- エージェントによる編集はすべて **アンドゥ履歴** に記録されます。意図しない変更は `Ctrl + Z`（macOS では `Cmd + Z`）で取り消せます。
- エージェントは静止画やストーリーボードを書き出して結果を確認できますが、[書き出し](./encode.md)前には必ずご自身でシーンを再生して最終確認してください。

## さらに詳しく

- [AIエージェントによる編集(詳細)](../advanced/ai-agents.md) — 接続の仕組み、自動化向けのヘッドレス編集、ツール一覧。

## 関連ドキュメント

- [内蔵のAIワークスペース](../reference/tool-tabs/ai-workspace.md)

## ソース

- [`AiAgentSettingsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/SettingsPages/AiAgentSettingsPageViewModel.cs)
- [`LiveInstanceTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.AgentToolkit/Live/LiveInstanceTools.cs)
- [`AgentHostTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentHostTools.cs)
- [`AgentEditFollower.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentEditFollower.cs)
