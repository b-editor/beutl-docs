---
title: 開発可能な拡張機能
description: Beutlに追加できる拡張機能の種類を挙げます。
sidebar_position: 3
---

Beutlでは、以下の拡張ポイントを使って機能を追加できます。

<div style={{ overflowX: 'auto' }}>

| 型名 | 説明 |
| --- | --- |
| [DecodingExtension](media-providers.md#decoders) | 動画・音声のデコードや入力ファイル対応を追加します |
| [ControllableEncodingExtension](media-providers.md) | 動画・音声のエンコードや出力ファイル対応を追加します |
| EditorExtension | ファイルの編集 UI を追加します |
| OutputExtension | **「書き出し」** タブにプロファイルの種類を追加します |
| [Extension](sample-extensions.md#sugarshaker) | 拡張機能の基底クラスです（`Load(IExtensionContext)` をオーバーライドして機能を登録します） |
| [ToolWindowExtension](editor-integration.md#commands) | 「表示」メニューに並ぶツールウィンドウを追加します（preview.17 以降は独自のキーボードコマンドも登録できます） |
| [PropertyEditorExtension](editor-integration.md#property-editors) | 特定のプロパティ型向けの編集 UI を追加します |
| [ToolTabExtension](sample-extensions.md#tooltabextension) | シーン編集画面にタブを追加します |
| [ThemeExtension](implement-theme.md) | **設定 → 表示** のテーマ選択にテーマを追加します |
| [ViewExtension](editor-integration.md#commands) | ID とハンドラーを持つコマンドを登録します |
| [McpToolExtension](editor-integration.md#mcp-tools) | ライブ MCP エンドポイントにツールを追加します |
| [ElementSourceHandlerExtension](editor-integration.md#element-sources) | 独自のソースからタイムライン要素を作成します |
| [BrowserDownloadExtension](editor-integration.md#browser-downloads) | ブラウザータブのページが提供するダウンロードファイルと、タブの **「ファイルをダウンロード…」** を処理します |
| ProxyExtension | メディアのプロキシ生成ファクトリーを登録します |
| TutorialExtension | チュートリアルを登録します |

</div>

`ProjectItemExtension` は削除されました。拡張機能のクラスには `[Export]` を付け、`public` かつ引数なしのコンストラクターを持つようにしてください。`Extension.Unload(IExtensionContext)` は、途中で失敗した `Load` のロールバック時にも呼ばれるため、部分的な初期化後や複数回呼び出されても安全に後始末できるよう実装してください。preview.14 以降、`Load` と `Unload` はどちらもホストのサービスを `Services` で提供する `IExtensionContext` を受け取ります。詳しくは[ホストのサービス](pitfalls.md#services-from-the-host)を参照してください。

## ソース

- [`Extension.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/Extension.cs) and [`IExtensionContext.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/IExtensionContext.cs)
- [`BrowserDownloadExtension.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/BrowserDownloadExtension.cs)
- [`ProxyExtension.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/ProxyExtension.cs)
- [`TutorialExtension.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/TutorialExtension.cs)
- [`ViewExtension.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/ViewExtension.cs) and [`ToolWindowExtension.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/ToolWindowExtension.cs)
