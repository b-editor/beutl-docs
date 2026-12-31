#!/usr/bin/env bash
# Checks the export in out/ after a build: on pull requests, and before a deploy publishes it.
# The trace (-x) names the check that failed.
set -ex

test -f out/index.html
test -f out/404.html
test -f out/ja.html
test -f out/search-index/en.json
test -f out/sitemap.xml
test -f out/robots.txt
test -f out/preview/renderer.json
test -f out/preview/renderer.part0
test -f out/preview/rootfs.erofs
test -f out/preview/unkernel/unkernel.wasm
# scripts/postbuild.mjs moves English to the root: client-side navigation
# reads these RSC payloads, so check they moved with the HTML.
test -f out/index.txt
test -f out/get-started/install.html
test -f out/get-started/install.txt
test ! -e out/en
# Every page names a social card (og:image), and the build drew each of them.
test -f out/og/en/index.png
test -f out/og/ja/get-started/install.png
untagged=$(grep -rL --include='*.html' 'property="og:image"' out | grep -vxE 'out/(404|_not-found)\.html' || true)
if [ -n "$untagged" ]; then
  echo "::error::pages without og:image: $untagged"
  exit 1
fi
grep -rhoE 'property="og:image" content="[^"?]+' out --include='*.html' \
  | sed 's|.*https://docs.beutl.beditor.net|out|' | sort -u > /tmp/og-images.txt
xargs ls < /tmp/og-images.txt > /dev/null
count=$(find out -type f | wc -l)
echo "build file count: $count"
if [ "$count" -lt 1000 ]; then
  echo "::error::out/ has fewer files than expected ($count)"
  exit 1
fi
# Cloudflare Workers Static Assets rejects files over 25 MiB.
large=$(find out -type f -size +25M)
if [ -n "$large" ]; then
  echo "::error::files over 25 MiB: $large"
  exit 1
fi
