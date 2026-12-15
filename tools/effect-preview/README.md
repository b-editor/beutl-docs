# Effect preview renderer

This tool renders the live previews embedded in the filter effect documentation. It is a small
console renderer for `Beutl.Engine`, published as a Linux arm64 executable and run inside
[unkernel](https://unkernel.dev) in the browser.

## How a preview works

1. `lib/effect-previews.json` lists the effects that have a preview, their CLR effect type and the
   controls shown in the documentation. Entries with `"gpu": true` need Beutl's Vulkan shader path
   (sharpen, bloom, bokeh, edge detection, lens chromatic aberration, light rays, pixel sort, radial
   blur, repeat, wave refraction).
2. When a reader presses **Try it live**, `lib/effect-preview-runtime.ts` downloads the renderer, its
   shared libraries and the minimal unkernel distro image, boots Linux with unkernel (WebAssembly),
   and starts `/mnt/app/renderer` over pipes. For GPU effects it also downloads and mounts
   `libvulkan.so`, `libshaderc_shared.so`, `libvk_swiftshader.so` and `vk_swiftshader_icd.json`;
   Vulkan runs on SwiftShader (CPU Vulkan) inside the guest; the host GPU or WebGPU is not needed.
3. The renderer listens on stdin for JSON lines such as
   `{"id":1,"effect":"Blur","params":{"Sigma":[8,8]},"gpu":false}` and answers on stdout with an
   `OK <id> <w> <h> <bytes>` header followed by raw RGBA pixels (or `ERR <id> <base64 message>`).
   CPU effects render with `Beutl.Engine`'s `RenderNodeRenderer` on a CPU target; GPU effects render
   with Beutl's Vulkan/Skia `Renderer`, which `VulkanSetup` points at the mounted SwiftShader ICD
   (`VK_DRIVER_FILES` is set by the runtime).
4. `components/effect-preview.tsx` shows the rendered frame on a canvas, sends updated parameters when
   controls move, and coalesces updates while a frame is being rendered.

The renderer renders a fixed 480x270 sample artwork. CPU effects update in a few hundred milliseconds.
The first GPU frame of a new guest process makes SwiftShader initialise and compile its pipelines,
which takes about 30–40 seconds under emulation; later parameter changes reuse the compiled pipelines
and typically take 0.5–3 seconds. The UI says this while the first GPU frame is pending.

## Regenerating assets

From `beutl-docs`:

```bash
# Rebuild public/preview/renderer.part* (+ renderer.json) and the gzipped SkiaSharp/HarfBuzz/Vulkan/SwiftShader libraries
pnpm preview:build --beutl-source ../beutl

# Rebuild public/preview/rootfs.erofs (needs Node 24.20+, mkfs.erofs from erofs-utils and an unkernel Debian image)
node scripts/effect-preview.mjs rootfs

# Re-render public/preview/posters/<slug>.png from the real renderer inside unkernel (Node 24.20+)
pnpm preview:posters

# Check the manifest, pages, posters and asset sizes
pnpm preview:test
```

`public/preview/unkernel/` is copied from the `unkernel` npm package by `scripts/sync-preview.mjs`
during `pnpm dev` and `pnpm build`; it is not committed.

Cloudflare Workers Static Assets reject files over 25 MiB. The renderer is about 33.4 MiB, so
`preview:build` splits it into 20 MiB chunks (`renderer.part0`, `renderer.part1`, …) listed in
`renderer.json`. `lib/effect-preview-runtime.ts` downloads the parts in parallel and joins them in
memory; the rootfs and poster scripts do the same. Any individual asset over the limit fails the
build test (`pnpm preview:test`).

## Renderer protocol

- Render request: one JSON line on stdin with `id`, `effect` (CLR type name), `params` (property name
  to value) and `gpu` (boolean, selects the Vulkan/SwiftShader renderer). Values are JSON
  numbers/booleans/strings, `[x, y]` for `Size`/`Point`/`PixelPoint`,
  `{ "x": 50, "y": 50, "unit": "percent" }` for `RelativePoint`, and `#RRGGBB` / `#AARRGGBB` strings for
  `Color`.
- Image request: `{"id":1,"image":"<base64 PNG>"}` replaces the artwork with an image (already fitted
  to 480x270 by the browser); `{"id":2,"image":null}` restores the built-in sample. Both answer
  `OK <id> 0 0 0\n`.
- Response: `READY\n` at startup; then for each render request either `OK <id> <width> <height> <bytes>\n`
  followed by `width * height * 4` unpremultiplied sRGB RGBA bytes, or `ERR <id> <base64-message>\n`.

The renderer is built as a trimmed, ReadyToRun, compressed single-file .NET application targeting
`linux-arm64` (split into parts for hosting). It needs the patched `libSkiaSharp.so` and
`libHarfBuzzSharp.so` next to it, plus the Vulkan loader (`libvulkan.so`), shaderc and SwiftShader
(`libvk_swiftshader.so` + `vk_swiftshader_icd.json`) for GPU effects. Image loading uses
`Beutl.Media.Source.ImageSource`, which keeps the SVG decoder too and accounts for most of the size
increase over the CPU-only renderer. The minimal rootfs image supplies glibc, libstdc++, fontconfig
and their dependencies.
