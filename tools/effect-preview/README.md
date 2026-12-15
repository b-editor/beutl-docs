# Effect preview renderer

This tool renders the live previews embedded in the filter effect documentation. It is a small
console renderer for `Beutl.Engine`, published as a Linux arm64 executable and run inside
[unkernel](https://unkernel.dev) in the browser.

## How a preview works

1. `lib/effect-previews.json` lists the filter effects that have a preview, their CLR effect type and
   the controls shown in the documentation. Entries with `"gpu": true` need Beutl's Vulkan shader
   path; the renderer runs it on unkernel's WebGPU Vulkan renderer (`kwvk`) when available, and on
   SwiftShader (CPU Vulkan) otherwise. Optional fields select a sample scene (`"scene":
   "motion" | "parts" | "text"`) and sample time/frame rate for time-based and multi-part effects.
2. When a reader presses **Try it live**, `lib/effect-preview-runtime.ts` downloads the renderer, its
   shared libraries and the minimal unkernel distro image, boots Linux with unkernel (WebAssembly),
   and starts `/mnt/app/renderer` over pipes. For GPU effects it also downloads and mounts
   `libvulkan.so` and `libshaderc_shared.so`. On WebGPU it passes a `GPUDevice` to unkernel and adds
   the patched SPIR-V to WGSL translator `kwvk-naga.wasm` (see `tools/kwvk-naga/`); the guest's
   `libvulkan_kw.so` ICD sends Vulkan over vsock to the host renderer, which records WebGPU work.
   If WebGPU is unavailable, or the WebGPU backend fails to boot or render its first frame,
   the runtime falls back to mounting `libvk_swiftshader.so` and
   `vk_swiftshader_icd.json` and running Vulkan on SwiftShader inside the guest.
3. The renderer listens on stdin for JSON lines such as
   `{"id":1,"effect":"Blur","params":{"Sigma":[8,8]},"gpu":false,"scene":"default","time":0,"frameRate":24}`
   and answers on stdout with an `OK <id> <w> <h> <bytes>` header followed by raw RGBA pixels (or
   `ERR <id> <base64 message>`). CPU effects render with `Beutl.Engine`'s `RenderNodeRenderer` on a
   CPU target; GPU effects render with Beutl's Vulkan/Skia `Renderer` on the guest's Vulkan driver
   (WebGPU `kwvk`, or SwiftShader with `VK_DRIVER_FILES` set by the runtime).
4. `components/effect-preview.tsx` shows the rendered frame on a canvas, sends updated parameters when
   controls move, and coalesces updates while a frame is being rendered.

The renderer renders a fixed 480x270 sample artwork, or a multi-part/moving/text scene for effects
that need one, and can replace the artwork with an uploaded PNG. CPU effects update in a few hundred
milliseconds.
On WebGPU, the first GPU frame of a new guest process compiles pipelines and takes roughly
2–15 seconds depending on the effect and machine; later parameter changes typically take
0.1–0.3 seconds (shader changes such as GLSL scripts or pixel sort can recompile and take longer).
On the SwiftShader fallback the first GPU frame takes tens of seconds under emulation and later
changes take 0.5–3 seconds.

## Regenerating assets

From `beutl-docs`:

```bash
# Rebuild public/preview/renderer.part* (+ renderer.json) and the gzipped SkiaSharp/HarfBuzz/Vulkan/SwiftShader libraries
pnpm preview:build --beutl-source ../beutl

# Rebuild public/preview/rootfs.erofs (needs Node 24.20+, mkfs.erofs from erofs-utils and an unkernel Debian image)
node scripts/effect-preview.mjs rootfs

# Re-render public/preview/posters/<slug>.png from the real renderer inside unkernel (Node 24.20+)
pnpm preview:posters

# Rebuild the patched SPIR-V -> WGSL translator used by WebGPU previews (needs Rust + wasm32 target)
sh scripts/build-kwvk-naga.sh ../unkernel

# Check the manifest, pages, posters and asset sizes
pnpm preview:test
```

`public/preview/unkernel/` is copied from the `unkernel` npm package by `scripts/sync-preview.mjs`
during `pnpm dev` and `pnpm build`; it is not committed. `public/preview/kwvk-naga.wasm.gz` is the
patched translator from `tools/kwvk-naga/` (see its README for why it is patched).

Cloudflare Workers Static Assets reject files over 25 MiB. The renderer is about 37.8 MiB, so
`preview:build` splits it into 20 MiB chunks (`renderer.part0`, `renderer.part1`, …) listed in
`renderer.json`. `lib/effect-preview-runtime.ts` downloads the parts in parallel and joins them in
memory; the rootfs and poster scripts do the same. Any individual asset over the limit fails the
build test (`pnpm preview:test`).

## Renderer protocol

- Render request: one JSON line on stdin with `id`, `effect` (CLR type name), `params` (property name
  to value), `gpu` (boolean, selects the Vulkan renderer: WebGPU or SwiftShader depending on the
  guest's Vulkan driver), and optional `scene` (`default`,
  `motion`, `parts`, `text`), `time` (seconds) and `frameRate`. Values are JSON
  numbers/booleans/strings, `[x, y]` for `Size`/`Point`/`PixelPoint`,
  `{ "x": 50, "y": 50, "unit": "percent" }` for `RelativePoint`, `#RRGGBB` / `#AARRGGBB` strings for
  `Color`/`Brush`, and numeric amounts for the special controls (curve bends, pen, transform, mesh
  warp, puppet pins, and LUT/script previews).
- Image request: `{"id":1,"image":"<base64 PNG>"}` replaces the artwork with an image (already fitted
  to 480x270 by the browser); `{"id":2,"image":null}` restores the built-in sample. Both answer
  `OK <id> 0 0 0\n`.
- Response: `READY\n` at startup; then for each render request either `OK <id> <width> <height> <bytes>\n`
  followed by `width * height * 4` unpremultiplied sRGB RGBA bytes, or `ERR <id> <base64-message>\n`.

The C# script preview renders the blur from the documentation's example script with Beutl's built-in
`Blur` effect; Roslyn's scripting setup cannot load assembly locations in a single-file publish. The
SKSL and GLSL script previews run small built-in demo shaders through Skia on the active GPU backend.

The renderer is built as a trimmed, ReadyToRun, compressed single-file .NET application targeting
`linux-arm64` (split into parts for hosting). It needs the patched `libSkiaSharp.so` and
`libHarfBuzzSharp.so` next to it, plus the Vulkan loader (`libvulkan.so`) and shaderc for GPU effects.
On WebGPU the guest's `libvulkan_kw.so` driver (from unkernel's base layer) talks to the host renderer;
the SwiftShader fallback additionally uses `libvk_swiftshader.so` + `vk_swiftshader_icd.json`. Image loading uses
`Beutl.Media.Source.ImageSource`, which keeps the SVG decoder too and accounts for most of the size
increase over the CPU-only renderer. Text previews also download a small Roboto font to
`/mnt/app/Roboto-Regular.ttf`. The minimal rootfs image supplies glibc, libstdc++, fontconfig and
their dependencies.
