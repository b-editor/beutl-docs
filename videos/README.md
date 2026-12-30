# Headless 操作動画

get-started ガイドの操作動画を、Beutl デスクトップの実際の Avalonia UI を Headless で操作して録画します。スクリーンショットと同じく、デスクトップのブランチ・タグ・コミットを指定して英語版と日本語版を再生成できます。手作業の画面収録は不要です。

## ローカルで更新する

Node.js 20 以上、デスクトップの `global.json` に対応する .NET SDK、FFmpeg（`ffmpeg` と `ffprobe`）、Beutl のソースチェックアウトが必要です。Linux の最小構成では `libfontconfig1` と `libfreetype6` もインストールしてください。NuGet パッケージが未取得の場合はネットワーク接続が必要です。

```bash
# ../beutl の現在のソースから英語・日本語の動画を更新
pnpm videos:update

# 別のチェックアウトや作業ツリーを指定
pnpm videos:update --beutl-source /path/to/beutl

# 特定の操作・言語だけ更新
pnpm videos:update --scenario move-element --locale ja

# 更新せず録画結果だけ確認
pnpm videos:render --output .cache/videos/preview

# 同じ条件で再生成し、保存済み動画との差分があれば終了コード 1
pnpm videos:check

# 対象一覧と更新スクリプトのテスト
pnpm videos:list
pnpm videos:test
```

`BEUTL_SOURCE` 環境変数でもソースを指定できます。FFmpeg のパスは `BEUTL_DOCS_FFMPEG` で、ffprobe のパスは `BEUTL_DOCS_FFPROBE` で変更できます（`BEUTL_DOCS_FFMPEG` が `ffmpeg` 以外の名前の場合は PATH の `ffprobe` を使います）。pnpm を使わず `node scripts/videos.mjs update` などを実行することもできます。

生成動画は既存の相対パスに保存するため、Markdown の動画参照を変更する必要はありません。全対象の録画と MP4 の検証が成功してから動画を置き換えます。録画に失敗した場合、保存済み動画は更新されません。1 つのシナリオが失敗しても同じ言語の残りの録画は続け、最後に失敗したシナリオの一覧を表示します。ビルド・プレビューは `.cache/videos/` に保存し、デスクトップのソースや通常の `bin`・`obj` を変更しません。

`videos/generated.json` に各動画のサイズ、フレーム数、再生時間、SHA-256、デスクトップのコミット、未コミットの変更の有無、OS・アーキテクチャ・.NET SDK・FFmpeg のバージョンを記録します。部分更新では、対象外の動画の生成元を保持します。

## GitHub Actions

**Desktop videos** ワークフローを手動実行し、`desktop_ref` にデスクトップのブランチ・タグ・コミットを指定します。コミットを指定すると生成元を固定できます。プルリクエストでは、`screenshots/generated.json` に記録された、保存済みスクリーンショットの生成元コミットを使います。生成された `desktop-videos` artifact には `content/docs/`、`generated.json` が入ります。

動画を確認した後、artifact 内の `content/docs/` をリポジトリにコピーし、`generated.json` を `videos/generated.json` に保存してコミットしてください。サイトは通常のデプロイワークフローで更新されます。

デスクトップ側の CI から連携する場合、docs リポジトリに `repository_dispatch` を送れます（スクリーンショットと同じ `desktop-ui-changed` イベントです）。

```json
{
  "event_type": "desktop-ui-changed",
  "client_payload": { "desktop_ref": "DESKTOP_COMMIT_SHA" }
}
```

送信側には docs リポジトリへの dispatch 権限が必要です。このリポジトリには受信側だけを追加しています。自動コミットやデプロイはこのワークフローでは行いません。

## 録画条件

- 編集画面全体を 1500×900、30 fps で録画します。`beutl.dark.border` テーマ、倍率 1。
- ポインタの移動・クリック・ドラッグはフレーム単位で補間し、アニメーション時計をフレームごとに固定して進めます。UI が変わっていなければ、同じ条件での再生成結果はバイト単位で一致するのが原則です（カーソルはポインタ位置に描画した矢印です。Headless にはネイティブカーソルがないためです）。ただしピッカー内部のアニメーション（サムネイルやスクロールバーのフェードなど、実時間で進むもの）はフレームごとの位相が再現できないため、`videos:check` で数フレーム分の ±1 レベルの差分が出ることがあります。最終フレームや操作結果が同じであれば、生成物の内容は変わっていません。
- エンコードは FFmpeg の libx264（crf 20、preset medium、単一スレッド、bitexact、作成時刻なし）です。バイト一致の確認（`videos:check`）は、同じ OS・アーキテクチャ・.NET SDK・FFmpeg・デスクトップコミットで実行してください。CI の生成環境は Ubuntu 24.04 です。
- 日本語版は日本語 UI で録画します（言語ごとに別プロセス）。
- 一時的な `BEUTL_HOME` を使用。個人の設定・履歴・拡張機能を読み込まない。
- 各シナリオは、実際の View と ViewModel を使い、結果（要素の作成位置、追加されたエフェクトなど）を検証してから終了します。UI が変わって操作できなくなれば、黙って古い動画を残すのではなく失敗します。

ファイルのドラッグ＆ドロップだけは、OS のファイルマネージャが存在しないため、実在するローカルファイルを使って Avalonia の DragDrop API でドロップを届けています。ドロップ後の処理は本番の OS ドラッグと同じ経路です。

## シナリオを追加する

1. `tools/screenshots/VideoScenarios.cs` に実際のポインタ入力で操作するシナリオを追加します。準備状態（サンプルプロジェクトや開いておくタブ）の設定は録画前に行い、録画するのはドキュメントで説明する操作だけにしてください。操作後は結果を検証してください。ライブラリから項目をドラッグするときは、ライブラリパネルの検索タブではなくライブラリの種類ごとのタブを使います（`PrepareLibraryItemAsync`）。項目がどこにあるかを動画で示すためです。
2. `videos/manifest.json` にシナリオ ID と、各言語のドキュメントルートからの動画パスを追加します。保存先は現行ドキュメントの `_images` 以下の MP4 に限定しています。
3. `videos:render --scenario ID` で両言語の内容を確認し、`videos:update --scenario ID` で保存します。

現在の 10 シナリオ（英語・日本語で 20 本）が、要素追加の 3 方法、エフェクト追加の 2 方法、トランスフォーム追加、要素移動、アニメーション有効化、キーフレーム編集、イージングのドロップを対象としています。サンプルプロジェクトはスクリーンショットと同じものを使います（空のシーンから始める要素追加系を除く）。

アプリケーションのリソース・スタイルは指定したデスクトップの `App.axaml` からビルド時に取得します。スクリーンショットと録画ツールは同じ `tools/screenshots` プロジェクトを共用しています。
