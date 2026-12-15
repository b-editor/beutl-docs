# Patched kwvk-naga

GPU effect previews use unkernel's Vulkan-on-WebGPU renderer (`kwvk`). Its SPIR-V to WGSL
translator, `kwvk-naga.wasm`, rejects some SPIR-V emitted by Skia: Skia decorates a single
fragment output with `OpDecorate ... Index 0`, and unkernel's `dual_source_index()` assumes any
`Index` decoration means dual-source blending. Naga's validator then rejects `@blend_src` on a
non-struct entry point I/O.

`dual-source-index.patch` makes `dual_source_index()` only treat an output as dual-source when
an `Index 1` decoration exists, and otherwise removes the redundant `Index` decorations. It
applies to unkernel's `vk/naga/src/spirv.rs` (naga 30.0.2, unkernel 0.3.0-261211). The translator
is part of [pithings/unkernel](https://github.com/pithings/unkernel) and is distributed under
GPL-2.0-or-later; naga itself is MIT OR Apache-2.0 (see `public/preview/licenses/unkernel.*`).

Rebuild the committed `public/preview/kwvk-naga.wasm.gz` with an unkernel checkout:

```bash
rustup target add wasm32-unknown-unknown
sh scripts/build-kwvk-naga.sh ../unkernel
```

The script also runs `wasm-opt -Os` when it is installed.
