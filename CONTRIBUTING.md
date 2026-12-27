# beutl-docs への貢献についてのガイドライン

## デスクトップのスクリーンショット

現行 UI の画像は [Headless スクリーンショット](screenshots/README.md) の手順で再生成できます。`vp run screenshots:update --beutl-source ../beutl` を実行し、英語・日本語の画像を確認してからコミットしてください。

## デスクトップの操作動画

get-started の操作動画は [Headless 操作動画](videos/README.md) の手順で再生成できます。`vp run videos:update --beutl-source ../beutl` を実行し、英語・日本語の動画を確認してからコミットしてください。

## エフェクトのインタラクティブプレビュー

フィルターエフェクトのページには、ブラウザ内の unkernel で `Beutl.Engine` のレンダラーを動かすプレビューを置けます。

- ページの本文（最初の見出しの前）に `<EffectPreview />` を書きます。ページの slug が `lib/effect-previews.json` のキーと一致する必要があります。読者は表示されたサンプル画像の代わりに、任意の画像を選んだりドラッグ＆ドロップしたりできます。
- 表示するエフェクトとスライダーなどのコントロールは `lib/effect-previews.json` に定義します。エフェクトの CLR 型名と、レンダラーが扱えるプロパティだけを指定してください。
- レンダラー・rootfs・GPU 用の SwiftShader ライブラリ・ポスター画像は `public/preview/` にコミットされています。Beutl 側の API やサンプルを変えたら、[effect preview renderer](tools/effect-preview/README.md) の手順で再生成します。
  - `pnpm preview:build --beutl-source ../beutl`
  - `node scripts/effect-preview.mjs rootfs`（`erofs-utils` が必要）
  - `pnpm preview:posters`
  - `pnpm preview:test`
- Shader Graph を使うエフェクトは `lib/effect-previews.json` のエントリに `"gpu": true` を付けると、ゲスト内の SwiftShader（CPU Vulkan）で描画されます。初回フレームは SwiftShader の初期化とシャダーのコンパイルで 30〜40 秒ほどかかり、2 回目以降は 0.5〜3 秒ほどです。
- レンダラーは約 38 MiB あるため、`preview:build` が 20 MiB ごとの `renderer.part*` に分割し、`renderer.json` に一覧を書きます。個別ファイルが Cloudflare の 25 MiB 制限を超えないか `pnpm preview:test` で確認できます。

## ページの書き方

このサイトは [Fumadocs](https://fumadocs.dev) で構築しています。ページは MDX で書きます。

### ファイルの置き場所と URL

- `content/docs/<言語>/**/*.mdx` がページになります。英語が `en`、日本語が `ja` です。
- 英語は接頭辞なし、それ以外の言語は言語コード付きの URL で公開されます。

```
content/docs/en/get-started/install.mdx  → /get-started/install
content/docs/ja/get-started/install.mdx  → /ja/get-started/install
content/docs/en/get-started/index.mdx    → /get-started
```

- 翻訳がないページは英語版が表示されます。一部のページだけを翻訳してもかまいません。
- 画像と動画はページの近くの `_images/` に置き、相対パスで参照します。翻訳版で画像を差し替えない場合は、英語版の画像を `../../en/...` のように参照します。

### Frontmatter

```md
---
title: "Installation"
description: "How to install and update Beutl"
---
```

- `title` はページの見出しとサイドバーの表示名になります。本文に `# 見出し` は書きません。
- `description` はタイトルの下と検索結果、カテゴリ一覧に表示されます。

### サイドバーの順序とフォルダー名

各フォルダーの `meta.json` で決めます。ページを追加したら `pages` に追記してください。`pages` に載っていないページはサイドバーに表示されません。

```json
{
  "title": "Start",
  "pages": ["install", "create-project", "project-structure"]
}
```

- `pages` に `"---見出し---"` を書くと、以降のページをその見出しでまとめます。サイドバー、`<CategoryIndex />`、トップページに反映されます。「はじめに」では、最初の見出しより前が順に読む基本のページで、トップページで番号が付きます。応用や詳細のページは見出しより後に置いてください。
- `title` はフォルダーの表示名です。言語ごとの `meta.json` に訳を書きます。
- フォルダーの `index.mdx` がフォルダーのページになります。本文を `<CategoryIndex />` にすると、フォルダー内のページをカード形式で一覧にします。

### リンク

他のページへは `.mdx` ファイルへの相対パスでリンクします。`./` か `../` で始めてください。

```md
[インストール](../get-started/install.mdx)
[動作環境](./install.mdx#system-requirements)
```

### 見出しの ID

見出しの末尾に `[#id]` を書くと ID を固定できます。翻訳版でも英語版と同じ ID にしておくと、言語をまたいだリンクが切れません。

```md
## 動作環境 [#system-requirements]
```

### ソースの欄

ページの最後に `## ソース`（英語版は `## Source`）を置き、説明の根拠になった Beutl のファイルへのリンクを並べます。サイトでは `lib/remark-source-section.ts` がこの欄を折りたたみ、目次と検索から外します。ほかの言語では、見出しに `[#source]` を付けてください。

### 注意書き

```mdx
<Callout type="info">
補足情報
</Callout>

<Callout type="idea" title="ヒント">
役に立つ情報
</Callout>

<Callout type="warning">
注意が必要な情報
</Callout>
```

`type` には `info`、`idea`、`warning`、`error`、`success` を指定できます。

### 動画

```mdx
<video controls muted playsInline src="_images/clip.mp4" />
```

ビルド時に `scripts/sync-media.mjs` が `public/media` へコピーし、`src` もそのパスに書き換わります。

### MDX の注意点

- コメントは `<!-- -->` ではなく `{/* */}` で書きます。
- コードブロックの外で `<` や `{` をそのまま書くと JSX として解釈されます。`` `List<T>` `` のようにインラインコードで囲んでください。
