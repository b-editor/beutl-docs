#!/bin/sh
# Builds public/preview/kwvk-naga.wasm.gz from unkernel's vk/naga translator
# with tools/kwvk-naga/dual-source-index.patch applied.
#
#   scripts/build-kwvk-naga.sh <unkernel-source>
set -eu
src=${1:-../unkernel}
root=$(CDPATH= cd -- "$(dirname "$0")/.." && pwd)
if [ ! -f "$src/vk/naga/Cargo.toml" ]; then
  echo "usage: $0 <unkernel-source>" >&2
  exit 1
fi
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
cp -R "$src/vk/naga" "$work/naga"
patch -p1 -d "$work/naga" < "$root/tools/kwvk-naga/dual-source-index.patch"
CARGO_TARGET_DIR="$work/target" cargo build --release --locked \
  --manifest-path "$work/naga/Cargo.toml" --target wasm32-unknown-unknown
wasm="$work/target/wasm32-unknown-unknown/release/kwvk_naga.wasm"
if command -v wasm-opt >/dev/null 2>&1; then
  wasm-opt -Os --enable-bulk-memory --enable-sign-ext --enable-nontrapping-float-to-int \
    --enable-mutable-globals --enable-multivalue --enable-reference-types \
    "$wasm" -o "$wasm.opt"
  wasm="$wasm.opt"
fi
gzip -9 -n -c "$wasm" > "$root/public/preview/kwvk-naga.wasm.gz"
ls -l "$root/public/preview/kwvk-naga.wasm.gz"
