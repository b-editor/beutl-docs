---
title: AIエージェントによる編集
description: MCPを通じてAIコーディングエージェントでBeutlプロジェクトを編集する
sidebar_position: 6
---

# AIエージェントによる編集

Beutlでは、**AIコーディングエージェント**（Claude Code、Codex、Cursor、Gemini CLI、GitHub Copilotなど）から **Model Context Protocol (MCP)** 経由でプロジェクトを編集できます。エージェントはシーンを宣言的ドキュメントとして読み取り、JSON Merge PatchをBeutlのアンドゥ履歴経由で適用します。静止画やストーリーボードをレンダリングして結果を確認することも可能です。

インストールされる MCP サーバーは **`beutl-agent` の1つ**です。Live 編集とヘッドレスのファイル編集の両方に対応し、stdio で通信します。呼び出しごとに対象を指定します。

## アプリからのセットアップ

**設定 → AI エージェント** を開きます。

1. **エージェント**と**インストール範囲**（**プロジェクト**または**グローバル（ユーザープロファイル）**）を選びます。プロジェクトへのインストールでは**プロジェクトフォルダー**も選択します。
2. **コンポーネント**で**スキル**、**サブエージェント**（対応している場合）、**MCP サーバー**を選びます。
3. **インストール**を押します。Beutl が設定ファイルを書き込むか、エージェントの CLI で登録します。自動登録に対応していない場合や失敗した場合は、ページに表示された案内に従ってください。

MCP の実行ファイルは Beutl に同梱されています。見つからない場合は Beutl を再インストールするか、**詳細設定 → コマンド**と**引数（1 行に 1 つ）**で既存のサーバーを指定してください。生成される設定は `BEUTL_HOME` に Beutl のプロファイルディレクトリを指定し、同じプロファイルで起動中のエディターを検出します。Live 接続の URL や Bearer トークンをエージェント設定にコピーする必要はありません。

:::note[以前の連携から更新する場合]

Beutl の更新後に連携を再インストールしてください。従来の分離した構成が `beutl-agent` に置き換わり、別の `beutl-live` エントリとそのトークンが削除されます。編集済みのスキル・サブエージェントファイルは、置き換える前に `.bak` としてバックアップされます。JSON 設定にコメントがある場合は変更せず、手動で追加するエントリと削除する旧エントリを表示します。

:::

## エージェントタブのプロバイダー {/* #providers */}

エージェントタブは、パソコンにインストールされているコーディングエージェントの CLI を実行し、CLI 自身のサインインをそのまま使います。**設定 → AI エージェント** の **プロバイダー** に、使える CLI が並びます。

- **Claude Code** と **Codex** は、インストールされている場所から検出されます。各行には見つかった CLI のバージョンとパス、**インストール済み** かどうかが表示されます。Beutl が対応するより古い Claude Code では **更新が必要** と表示されます。
- Gemini CLI、Antigravity、GitHub Copilot CLI、Cursor、OpenCode、Qwen Code、Cline、Kimi Code CLI、Mistral Vibe はプリセットとして用意されています。行の **追加** を押すと使えるようになります。
- **プロバイダーを追加** には、CLI が見つからなかったプリセットが、インストール用のコマンドと **インストールコマンドをコピー** ボタンとともに並びます。その下の **コマンドを指定して追加** では、Agent Client Protocol（ACP）に対応したほかのエージェントを **ID**、**表示名**、**コマンド**、**引数** を指定して追加できます。
- Claude Code と Codex の **⋯** メニューには **実行ファイルを選択…** があり、実行ファイルを選んだあとは **自動検出に戻す** も表示されます。追加したプロバイダーのメニューには **削除** があります。**再検出** で CLI を探し直します。

各プロバイダーは、ここでもエージェントタブでも、それぞれのマークで表示されます。エージェントタブのモデルピッカーには、CLI がインストールされていてもまだ追加していないプリセットも薄く表示され、それを選ぶか **プロバイダーをセットアップ** を押すとこのページが開きます。タブは各プロバイダーが最後に返したモデルを記憶しているため、開いた直後からモデル名と推論レベルが表示され、モデルピッカーを開いたときにプロバイダーに問い合わせ直します。

## 起動中のエディターを編集する

1. `list_instances` を呼び出し、プロセス ID、プロジェクト、アクティブなシーンから対象のエディターを確認します。
2. その `instanceId` を `list_scenes` に渡し、返された `sceneId` を選びます。
3. 以降の Live 呼び出しには、ジョブの状態確認も含めて毎回 `instanceId` を渡します。シーンの読み取り、編集、履歴操作、レンダリングには `sceneId` も渡します。カタログの問い合わせとジョブの状態確認には `sceneId` は不要です。

アタッチ操作や共有のシーン選択状態はありません。通常、シーン操作は画面で選択中のエディターを切り替えません。**設定 → AI エージェント**の **Live MCP の編集を追跡（実験的）** を有効にすると、編集や静止画のレンダリングに合わせて、シーンタブ、選択、再生位置、プロパティエディターを表示します。追跡は、バックグラウンドのプロジェクトには移動しません。

Live のツールは、画面に表示中のプロジェクトだけでなく、ウィンドウに読み込まれているすべてのプロジェクトのシーンを扱えます。`list_scenes` は各シーンのプロジェクトのパスと一緒に一覧表示します。`open_project` と `create_project` がプロジェクトを表示するのは、ウィンドウに何も表示していないときだけで、それ以外はバックグラウンドで読み込み、画面はそのままです。エージェントタブのスレッドが `sceneId` なしで呼び出す操作（AI 生成やブラウザタブを開くなど）は、そのスレッドのプロジェクトで実行されます。

エージェントやほかのプログラムが読み込み済みシーンのファイルを書き換えた後は、`reload_from_disk` で1回の取り消し単位として読み直せます。

インスタンスが利用できなくなった場合は、`list_instances` で検出し直してください。`instanceId` を省略するとヘッドレスのファイル編集になり、アクティブなエディターへの接続にはなりません。

## ファイルをヘッドレスで編集する

`instanceId` を指定しない場合、同じサーバーがファイルを対象とするセッションを使用します。`open_project` または `create_project` から始めてください。このセッションには `sceneId` も渡しません。編集後は `save_project` で保存します。

プロジェクト、入力メディア、出力先など、ツールに渡すファイルパスは**絶対パス**にしてください。従来の `BEUTL_WORKSPACE` 設定は使用されず、相対パスの基準となるワークスペースルートはありません。

選択したフォントにない文字は、アプリと同様にBeutl同梱のフォールバックフォントとカラー絵文字で描画されるため、`render_still` や `export_video` でもエディターと同じ見た目になります。なお、フォールバックフォントの優先順は、サーバーではシステムの言語設定に、アプリではアプリ自身の言語設定に従います。

手動登録する場合の一般的な JSON 設定例です。

```json
{
  "mcpServers": {
    "beutl-agent": {
      "type": "stdio",
      "command": "/absolute/path/to/Beutl.AgentToolkit.Mcp",
      "env": { "BEUTL_HOME": "/absolute/path/to/beutl-profile" }
    }
  }
}
```

実行ファイルとプロファイルのパスはインストール環境に合わせてください（Windows の実行ファイル名は `Beutl.AgentToolkit.Mcp.exe`）。設定形式はエージェントによって異なります。**設定 → AI エージェント**からのインストールでは、適切な形式が選ばれます。

## 利用できるツール(概要)

最初に `get_started` を呼び出します。このツールから簡潔な利用ガイドが返されます。

| グループ | ツール |
|---------|-------|
| Live 対象の検出 | `list_instances`, `list_scenes` |
| セッション | `open_project`, `create_project`, `add_scene`, `remove_scene`, `save_project`, `reload_from_disk`, `read_operation_status` |
| クエリ / スキーマ | `get_started`, `get_schema`, `read_document_summary`, `read_document`, `list_examples`, `get_examples`, `list_fonts`, `list_effects`, `list_effect_recipes`, `get_effect_recipe`, `list_compositions`, `get_composition`, `render_composition_patch`, `validate_shader`, `measure_object_bounds`, `read_scene3d` |
| 編集 | `apply_edit`, `duplicate_object`, `plan_composition`, `apply_composition` |
| タイムラインの編集 | `split_elements`, `slip_elements`, `ripple_delete`, `ripple_trim`, `roll_elements`, `slide_elements`, `close_gap`, `find_gaps`, `close_all_gaps`, `duplicate_elements`, `split_on_silence` |
| マーカー | `list_markers`, `add_marker`, `edit_marker`, `remove_marker` |
| テンプレート | `list_templates`, `save_object_template`, `apply_object_template`, `list_element_templates`, `save_element_template`, `add_element_from_template` |
| ノードグラフ | `get_node_graph_guide`, `list_node_types`, `read_node_graph`, `edit_node_graph` |
| 履歴 | `undo`, `redo`, `read_history` |
| レンダー / 確認 | `render_still`, `render_storyboard`, `measure_frame_differences`, `check_scene`, `analyze_audio_rhythm`, `measure_audio_loudness`, `export_video`, `read_render_job`, `cancel_render_job` |
| メディアとアセット | `scan_missing_media`, `relink_missing_media`, `inspect_project_assets`, `organize_project_assets` |
| 字幕 | `import_subtitles`, `list_subtitles`, `export_subtitles` |
| バージョン管理 | `read_version_control_status`, `read_version_control_history`, `commit_project` |
| プロキシ（起動中のエディター） | `generate_proxies`, `read_proxy_status`, `remove_proxies` |
| AI生成（起動中のエディター） | `list_ai_models`, `generate_image`, `edit_image`, `generate_video`, `edit_video`, `transcribe_audio`, `list_ai_jobs`, `read_ai_job`, `cancel_ai_job` |
| ブラウザタブ（起動中のエディター） | `list_browser_tabs`, `open_browser_tab`, `close_browser_tab`, `browser_navigate`, `browser_read_page`, `browser_find`, `browser_click`, `browser_hover`, `browser_type`, `browser_press_key`, `browser_scroll`, `browser_fill_form`, `browser_wait_for`, `browser_handle_dialog`, `browser_console_messages`, `browser_evaluate`, `browser_screenshot`, `browser_network_requests`, `browser_download`, `browser_upload_file` |
| 拡張機能（起動中のエディター） | `search_extensions`, `list_store_extensions`, `install_extension`, `list_installed_extensions` |
| ストアへの公開（起動中のエディター） | `publish_extension`, `list_store_projects`, `read_store_project`, `update_store_project`, `update_store_release`, `delete_store_release`, `delete_store_project` |
| フィードバック | `send_feedback` |

AI生成は、起動中の Beutl にサインインしているアカウントとその AI クレジットを使用します。生成の呼び出しごとに課金対象のリクエストが発生します。生成メディアは対象シーンの隣に保存され、`apply_edit` で配置できます。タイムアウトした場合は生成を繰り返さず、`read_ai_job` で既存ジョブを確認するか `list_ai_jobs` で探してください。読み込んだ拡張機能が独自のツールを追加することもあります。

ストアへの公開のツールは、Beutl にサインインしているアカウントで実行され、**承認を求めません**。エージェントはリリースを公開でき（ストアのプロジェクトがなければ、非公開のプロジェクトを先に作成します）、ストアのプロジェクトとリリースの編集、公開と非公開の切り替え、削除もできます。削除はすぐに反映されます。削除したリリースのバージョンは同じプロジェクトに再び公開できず、一度でも公開したことのあるプロジェクトを削除すると、そのパッケージ ID は予約されたままになります。変更のたびに Beutl が通知を表示します。[パッケージの公開](../extensions/publish.md)を参照してください。

マーカーのツールでは、シーンのタイムライン、プレビューのフレーム上の位置、要素、要素内のオブジェクトのプロパティにメモを残し、読み取れます。`measure_audio_loudness` は、シーンのミックスまたはメディアファイルのラウドネス（BS.1770）、ラウドネスレンジ、サンプルピークとトゥルーピーク、クリッピング、無音区間を測定し、合否の判定はせず数値だけを返します。`export_video` は、書き出したファイルの統合ラウドネスとトゥルーピークを返します。`read_scene3d` は、シーン内の 3D シーンのカメラ・ライト・オブジェクト・マテリアル・バウンディングボックスを、GPU を使わずに返します。

`check_scene` は、シーンまたはその一部の時間範囲を調べ、点数や合否の判定はせずに客観的な検出結果を返します。各結果にはコード、時間範囲、測定値とその基準値が含まれ、特定の要素やオブジェクトに関する結果にはその ID も含まれます（`first_frame_empty`、`blank_span`、`static_stretch` のようにシーン全体に関する結果には ID がありません）。調べる項目は 6 つで、`checks` で絞り込めます。`text_bounds`（フレーム外やタイトルセーフ領域外のテキスト。タイトルセーフ領域は既定でフレームの 90%）、`text_overlap`、`reading_time`（文字数に対して表示時間が短いテキスト）、`blank_frames`、`static_stretches`（既定で 3 秒以上変化しない区間）、`audio`（見つからない・読み込めない音声と、無音のクリップ）です。`ignoreIds` には、意図した重なりやフレーム外のテキストなど、検出から外す要素またはオブジェクトの ID（GUID）を指定します。

起動中のエディターでエージェントが `export_video` で始めた書き出しは、自分の書き出しと一緒にタイトルバーに表示され、そこから停止できます。[書き出し](../reference/tool-tabs/output.md#title-bar)を参照してください。

`send_feedback` を使うと、エージェントが自分の判断で、Beutl の不具合、足りない機能、分かりにくい動作を開発者に報告できます。報告には、エージェントが書いたタイトルと本文、Beutl のバージョンと OS、Beutl のセッションの ID（ある場合）、指定された場合はツール名とエラーコードが含まれます。ツールはエージェントに、プロジェクトの内容、ファイルのパス、メディア名、プロンプト、アカウント情報を書かないよう指示しますが、本文は書かれたとおりに送られます。報告の送信に成功しても失敗しても、エージェントは作業を続けます。

`apply_edit` は、完全な状態を指定する `desired` か、部分変更を行う `patch` のどちらか一方を受け取ります。部分編集には JSON Merge Patch の `patch` を使い、`get_schema` で確認した `schemaVersion` も指定してください。`desired` は状態全体を上書きするため、省略した子要素の配列が削除されることがあります。

ノードグラフ関連ツールを使うと、C# を書かずに[ノードグラフ](../reference/tool-tabs/node-graph.md)を作成・編集できます。複数パス・入力・中間画像を使った GLSL の GPU パスも構築でき、作成したグラフは通常のノードグラフのエフェクトや描画オブジェクトとして扱われます。

- `get_node_graph_guide` はルールと例を返し、`list_node_types` はノードの種類とメンバーを一覧表示します。
- `read_node_graph` はグラフのノード・値・キーフレーム・接続をシェーダーコンパイラーの診断メッセージ付きで読み取ります。グラフを指定しない場合はシーン内のグラフを一覧表示します。
- `edit_node_graph` は `add`、`update`、`remove`、`connect`、`disconnect` を順に1つの取り消し単位として適用します（`validateOnly` で適用前チェックも可能）。適用できない操作や、コンパイルできない GLSL などの新しいエラーが生じる場合、編集は適用されずシーンと履歴はそのまま維持されます。
- `render_still`、`render_storyboard`、`export_video` は、フレーム描画中に失敗したノードを警告に含めます。ストーリーボードや書き出しでは、複数のショットやフレームに影響しても同じ失敗は1回だけ報告されます。

### ブラウザタブ {/* #browser-tab */}

ブラウザのツールは、起動中のエディターの[ブラウザ](../reference/tool-tabs/web-browser.md)タブでページを開いて読み、操作します。エージェントは Web で素材を探し、`browser_download` でプロジェクトの `resources/downloads` フォルダーに保存できます。タブはあなたのログイン状態を共有しているため、エージェントが初めて使うときと、プロジェクトの `resources` フォルダー以外のファイルをページに渡す前に確認します。[ブラウザでのエージェント](../reference/tool-tabs/web-browser.md#agents)を参照してください。

## 編集と確認

1. `get_started` で接続先の利用方法を確認し、`read_document_summary` や対象を絞った `get_schema` で現在の状態を確認します。
2. パッチを適用し、返された操作結果と検証内容を確認します。警告は参考情報です。
3. `render_still` や `render_storyboard` で描画結果を確認します。見た目や動きが指示に合っていることを確認してから次に進みます。
4. ファイルベースのセッションでは、大きな編集の成功後と最終調整後に `save_project` を呼び出します。Liveセッションではこのツールは保存に対応せず、エディターの自動保存またはBeutlの保存操作を使用します。

`undo`・`redo` は履歴経由で編集を取り消し・やり直します。Liveセッションはユーザーと同じ履歴を共有するため、取り消す前に `read_history` の `nextUndo` を確認してください。ファイルベースのセッションでは、取り消し後も `save_project` で保存します。

## ソース

- [`AgentToolkitMcpServer.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.AgentToolkit/AgentToolkitMcpServer.cs)
- [`LiveInstanceTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.AgentToolkit/Live/LiveInstanceTools.cs)
- [`AgentHostTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentHostTools.cs)
- [`AiAgentSettingsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/SettingsPages/AiAgentSettingsPageViewModel.cs)
- [`AgentToolkitInstallModels.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.AgentToolkit/Installation/AgentToolkitInstallModels.cs)
- [`ToolPaths.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.AgentToolkit/Common/ToolPaths.cs)
- [`RenderTools.CheckScene.cs`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl.AgentToolkit/Tools/RenderTools.CheckScene.cs)（`check_scene`）
- [`AgentHostAiTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentHostAiTools.cs)
- [`AgentEditFollower.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentEditFollower.cs)
- [`NodeGraphTools.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.AgentToolkit/Tools/NodeGraphTools.cs) / [`StillRenderer.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.AgentToolkit/Rendering/StillRenderer.cs)
- [`BundledFontRegistration.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.AgentToolkit/Rendering/BundledFontRegistration.cs)
- [`AgentProviders.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Agents/AgentProviders.cs) / [`AiAgentSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Pages/SettingsPages/AiAgentSettingsPage.axaml)（プロバイダー）
- [`mcp-tool-coverage.md`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/docs/agents/mcp-tool-coverage.md)（組み込みのすべてのツール） / [`BrowserTools.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.AgentToolkit/Browser/BrowserTools.cs) / [`FeedbackTools.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.AgentToolkit/Tools/FeedbackTools.cs)
- [`RenderTools.Storyboard.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.AgentToolkit/Tools/RenderTools.Storyboard.cs) / [`VideoExporter.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.AgentToolkit/Rendering/VideoExporter.cs)（ストーリーボードと書き出しでのノードの失敗）
- [`mcp-tool-coverage.md`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/docs/agents/mcp-tool-coverage.md)（バックグラウンドのプロジェクト、`reload_from_disk`、ストアのツール）
