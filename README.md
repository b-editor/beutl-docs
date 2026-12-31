# Beutl Documentation

Documentation site for [Beutl](https://beutl.beditor.net), built with [Fumadocs](https://fumadocs.dev) on Next.js and deployed to Cloudflare Workers (Static Assets) as a static export.

- Default language: English (`/`)
- Other languages: `/ja`, `/zh-CN`, `/ko`, `/es`, `/de`, `/fr`, `/it`, `/pl`, `/pt-BR`, `/ru`, `/tr`, `/vi`. A page a language has not translated is served in English.

## Layout

```
content/docs/<lang>/                 # Pages (.mdx), meta.json (sidebar titles and order), _images/
app/[lang]/                          # Root layout and the page route
app/search-index/[file]/route.ts     # Static search index per language (/search-index/<lang>.json)
app/sitemap.ts                       # /sitemap.xml: every page, in the languages that have translated it
app/og/[...path]/route.tsx           # Social cards (/og/<lang>/<page>.png), drawn by the build
components/                          # Home page, category index, MDX components, search dialog
lib/                                 # i18n, content source, UI translations, remark plugin for videos
lib/effect-previews.json             # Live filter-effect preview definitions (controls, defaults)
lib/effect-preview-runtime.ts        # Browser runtime: boots unkernel and talks to the guest renderer
public/_headers                      # Cloudflare response headers (browser cache of /_next/static)
public/_redirects                    # Cloudflare redirects (old URLs, retired 1.x docs)
public/preview/                      # Effect preview assets: guest renderer, rootfs, posters, licences
scripts/sync-media.mjs               # Copies videos from content/docs to public/media before a build
scripts/sync-preview.mjs             # Copies the unkernel browser runtime to public/preview/unkernel
scripts/effect-preview.mjs           # Builds the effect renderer, rootfs and posters
scripts/postbuild.mjs                # Moves out/en to out/ so English is served without a prefix
scripts/verify-build.sh              # Checks out/ on pull requests and before a deploy
tools/effect-preview/                # Beutl.Engine console renderer run inside unkernel for live previews
wrangler.toml                        # Cloudflare Workers Static Assets
.github/workflows/build.yml          # Test + build on pull requests
.github/workflows/deploy.yml         # Build + deploy on push to main
```

## Social cards

The build draws an Open Graph picture for every translated page, in the look of the cards on
[beutl.beditor.net](https://beutl.beditor.net): the section, the title and the `description` of the page, and
the first PNG or JPEG on it. Pages with a live effect preview show its poster, and pages without a picture only
text. The build loads the letters for it from Google Fonts.

## Development

```bash
vp install
vp run dev     # http://localhost:3000 (English) and http://localhost:3000/ja etc.
```

The dev server serves the same URLs as the site; English pages are rendered under `/en` and reached through rewrites in `next.config.mjs`.

Desktop UI screenshots can be regenerated without a display:

```bash
vp run screenshots:update --beutl-source ../beutl
```

See [Headless screenshots](screenshots/README.md) for previewing changes, selecting scenarios/locales, and generating artifacts through GitHub Actions.

The filter-effect documentation has in-browser interactive previews rendered by `Beutl.Engine` inside
[unkernel](https://unkernel.dev). The committed assets under `public/preview/` can be regenerated with
`pnpm preview:build`, `node scripts/effect-preview.mjs rootfs` and `pnpm preview:posters`; see
[tools/effect-preview/README.md](tools/effect-preview/README.md). `pnpm preview:test` checks that pages,
posters and deploy limits stay in sync.

## Build & local Workers preview

```bash
vp run build             # Static export to out/
vp exec wrangler dev     # http://localhost:8787
```

On macOS, `wrangler dev` stops with `spawn EBADF`, because the export has more than 10,000 files ([cloudflare/workers-sdk#16264](https://github.com/cloudflare/workers-sdk/issues/16264)). `CHOKIDAR_USEPOLLING=1 vp exec wrangler dev` works there, but keeps using the CPU while it runs.

## Deployment

GitHub Actions runs `pnpm install`, `pnpm run build`, then `wrangler deploy` on every push to `main`. Required repository secrets:

- `CLOUDFLARE_API_TOKEN` — minimum scope: `Account.Workers Scripts: Edit`
- `CLOUDFLARE_ACCOUNT_ID`
