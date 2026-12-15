// Builds and regenerates the assets used by the in-browser effect previews.
//
//   node scripts/effect-preview.mjs build [--beutl-source ../beutl]
//     Builds tools/effect-preview for linux-arm64 (ReadyToRun, trimmed, single file), splits the
//     renderer into <=20 MiB parts listed in public/preview/renderer.json, and writes the gzipped
//     SkiaSharp/HarfBuzzSharp/Vulkan/SwiftShader libraries next to them.
//
//   node scripts/effect-preview.mjs rootfs
//     Rebuilds public/preview/rootfs.erofs: a small Debian-based unkernel image containing only
//     dash, the dynamic loader and the shared libraries the renderer needs.
//
//   node scripts/effect-preview.mjs posters
//     Renders the default frame of every effect in lib/effect-previews.json from the real renderer
//     running inside unkernel (Node) and writes public/preview/posters/<slug>.png.
import { spawn, spawnSync } from 'node:child_process';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { gzipSync, gunzipSync } from 'node:zlib';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const previewDir = path.join(root, 'public', 'preview');
const rendererProject = path.join(root, 'tools', 'effect-preview');
const manifest = JSON.parse(fs.readFileSync(path.join(root, 'lib', 'effect-previews.json'), 'utf8'));

function readPreviewRenderer() {
  const info = JSON.parse(fs.readFileSync(path.join(previewDir, 'renderer.json'), 'utf8'));
  const parts = info.parts.map((part) => {
    const bytes = fs.readFileSync(path.join(previewDir, part.name));
    if (bytes.length !== part.size) throw new Error(`renderer part ${part.name} has the wrong size`);
    return bytes;
  });
  return Buffer.concat(parts);
}

const MAX_ASSET_SIZE = 25 * 1024 * 1024;
const ASSET_PART_SIZE = 20 * 1024 * 1024;
const POSTER_RENDER_TIMEOUT_MS = 180_000;
const COMMAND = process.argv[2] ?? 'help';
const args = process.argv.slice(3);

function option(name, fallback) {
  const index = args.indexOf(`--${name}`);
  return index >= 0 && args[index + 1] ? args[index + 1] : fallback;
}

function run(command, commandArgs, options = {}) {
  return new Promise((resolve, reject) => {
    const child = spawn(command, commandArgs, { stdio: 'inherit', ...options });
    child.on('error', reject);
    child.on('exit', (code, signal) => {
      if (code === 0) resolve();
      else reject(new Error(`${command} exited with ${code ?? signal}`));
    });
  });
}

async function buildRenderer() {
  const source = path.resolve(root, option('beutl-source', process.env.BEUTL_SOURCE ?? '../beutl'));
  const outDir = fs.mkdtempSync(path.join(os.tmpdir(), 'beutl-preview-build-'));
  try {
    await run(
      'dotnet',
      [
        'publish',
        '-c',
        'Release',
        '-r',
        'linux-arm64',
        '--self-contained',
        'true',
        '-o',
        outDir,
        `-p:BeutlSource=${source}`,
      ],
      { cwd: rendererProject },
    );

    const rendererPath = path.join(outDir, 'renderer');
    const rendererBytes = fs.readFileSync(rendererPath);
    const size = rendererBytes.length;

    fs.mkdirSync(previewDir, { recursive: true });
    // Cloudflare Workers Static Assets reject files over 25 MiB. The renderer is split into parts and
    // reassembled by lib/effect-preview-runtime.ts; remove any single-file artifact from older builds.
    fs.rmSync(path.join(previewDir, 'renderer'), { force: true });
    const parts = [];
    for (let offset = 0, index = 0; offset < rendererBytes.length; offset += ASSET_PART_SIZE, index++) {
      const name = `renderer.part${index}`;
      const part = rendererBytes.subarray(offset, Math.min(rendererBytes.length, offset + ASSET_PART_SIZE));
      if (part.length > MAX_ASSET_SIZE) throw new Error(`${name} is over Cloudflare's 25 MiB per-file limit`);
      fs.writeFileSync(path.join(previewDir, name), part);
      parts.push({ name, size: part.length });
    }
    for (const old of fs.readdirSync(previewDir)) {
      if (/^renderer\.part\d+$/.test(old) && !parts.some((part) => part.name === old)) {
        fs.rmSync(path.join(previewDir, old), { force: true });
      }
    }
    fs.writeFileSync(
      path.join(previewDir, 'renderer.json'),
      `${JSON.stringify({ size, parts }, null, 2)}\n`,
    );
    for (const [sourceName, targetName] of [
      ['libSkiaSharp.so', 'libSkiaSharp.so.gz'],
      ['libHarfBuzzSharp.so', 'libHarfBuzzSharp.so.gz'],
      ['libvulkan.so', 'libvulkan.so.gz'],
      ['libshaderc_shared.so', 'libshaderc_shared.so.gz'],
      ['libvk_swiftshader.so', 'libvk_swiftshader.so.gz'],
    ]) {
      const sourcePath = path.join(outDir, sourceName);
      if (!fs.existsSync(sourcePath)) throw new Error(`missing published native library ${sourceName}`);
      const compressed = gzipSync(fs.readFileSync(sourcePath), { level: 9 });
      if (compressed.length > 25 * 1024 * 1024) {
        throw new Error(`${targetName} is ${compressed.length} bytes, over Cloudflare's 25 MiB per-file limit.`);
      }
      fs.writeFileSync(path.join(previewDir, targetName), compressed);
    }
    fs.copyFileSync(
      path.join(outDir, 'vk_swiftshader_icd.json'),
      path.join(previewDir, 'vk_swiftshader_icd.json'),
    );
    console.log(
      `effect-preview: renderer ${(size / 1048576).toFixed(1)} MiB in ${parts.length} part(s) and GPU libraries written to public/preview/`,
    );
  } finally {
    fs.rmSync(outDir, { recursive: true, force: true });
  }
}

async function buildRootfs() {
  const unkernel = await import('unkernel/node');
  const fsFunctions = await import('node:fs/promises');
  const mkfs = spawnSync('mkfs.erofs', ['--version']);
  if (mkfs.status !== 0) {
    throw new Error('mkfs.erofs is required to rebuild the preview rootfs (install erofs-utils).');
  }

  const work = fs.mkdtempSync(path.join(os.tmpdir(), 'beutl-preview-rootfs-'));
  const rootfs = path.join(work, 'rootfs');
  const app = path.join(work, 'app');
  fs.mkdirSync(rootfs, { recursive: true });
  fs.mkdirSync(app, { recursive: true });
  try {
    fs.writeFileSync(path.join(app, 'Proto'), readPreviewRenderer());
    fs.chmodSync(path.join(app, 'Proto'), 0o755);
    fs.writeFileSync(
      path.join(app, 'libSkiaSharp.so'),
      gunzipSync(fs.readFileSync(path.join(previewDir, 'libSkiaSharp.so.gz'))),
    );
    fs.writeFileSync(
      path.join(app, 'libHarfBuzzSharp.so'),
      gunzipSync(fs.readFileSync(path.join(previewDir, 'libHarfBuzzSharp.so.gz'))),
    );
    for (const name of ['libvulkan.so', 'libshaderc_shared.so', 'libvk_swiftshader.so']) {
      const gz = path.join(previewDir, `${name}.gz`);
      if (fs.existsSync(gz)) fs.writeFileSync(path.join(app, name), gunzipSync(fs.readFileSync(gz)));
    }
    const icd = path.join(previewDir, 'vk_swiftshader_icd.json');
    if (fs.existsSync(icd)) fs.copyFileSync(icd, path.join(app, 'vk_swiftshader_icd.json'));

    const distro = await unkernel.fetchDistro('debian');
    const vm = await unkernel.createKernel({
      distro,
      mounts: {
        '/mnt/app': unkernel.nodeFs(app, { readOnly: true }),
        '/mnt/out': unkernel.nodeFs(rootfs),
      },
    });
    try {
      const script = `
set -e
for d in bin usr/bin usr/lib lib/aarch64-linux-gnu etc/fonts tmp proc sys dev run root home/user var/tmp data sbin; do mkdir -p "/mnt/out/$d"; done
cp /usr/bin/dash /mnt/out/bin/sh
cp /usr/bin/dash /mnt/out/usr/bin/dash
chmod 755 /mnt/out/bin/sh /mnt/out/usr/bin/dash
cp /usr/lib/aarch64-linux-gnu/ld-linux-aarch64.so.1 /mnt/out/lib/ld-linux-aarch64.so.1
chmod 755 /mnt/out/lib/ld-linux-aarch64.so.1
{
  ldd /bin/sh
  ldd /mnt/app/libSkiaSharp.so
  ldd /mnt/app/libHarfBuzzSharp.so
  ldd /mnt/app/libvulkan.so
  ldd /mnt/app/libshaderc_shared.so
  ldd /mnt/app/libvk_swiftshader.so
  ldd /mnt/app/Proto
} | awk '/=> \\// {print $3} /^\\// {print $1}' | sort -u > /tmp/libs.txt
while read -r lib; do
  cp -L "$lib" "/mnt/out/lib/aarch64-linux-gnu/$(basename "$lib")"
done < /tmp/libs.txt
cp /etc/passwd /etc/group /etc/nsswitch.conf /mnt/out/etc/ 2>/dev/null || true
cp /etc/fonts/fonts.conf /mnt/out/etc/fonts/ 2>/dev/null || true
cp -r /etc/fonts/conf.d /mnt/out/etc/fonts/ 2>/dev/null || true
printf 'beutlpreview\\n' > /mnt/out/usr/lib/kw-distro
printf 'beutlpreview-20261215\\n' > /mnt/out/usr/lib/kw-image
cat > /mnt/out/sbin/init <<'INIT'
#!/bin/sh
/usr/lib/kw/rc
/usr/lib/kw/net wait 2>/dev/null
exec /usr/bin/kwbox tty serve </dev/null
INIT
chmod 755 /mnt/out/sbin/init
`;
      const result = await vm.exec('sh', ['-c', script], { timeout: 60_000 });
      if (result.exitCode !== 0) {
        throw new Error(`guest rootfs setup failed: ${result.stderr || result.stdout}`);
      }
    } finally {
      await vm.stop?.();
    }

    const imagePath = path.join(previewDir, 'rootfs.erofs');
    const mkfsResult = spawnSync(
      'mkfs.erofs',
      ['-b', '4096', '-zlz4hc', '-L', 'kwroot', '--all-root', imagePath, rootfs],
      { stdio: 'inherit' },
    );
    if (mkfsResult.status !== 0) throw new Error('mkfs.erofs failed');
    console.log(
      `effect-preview: rootfs ${((await fsFunctions.stat(imagePath)).size / 1048576).toFixed(1)} MiB written`,
    );
  } finally {
    fs.rmSync(work, { recursive: true, force: true });
  }
}

function defaultParams(spec) {
  const params = {};
  for (const param of spec.params) {
    if (param.kind === 'relativePoint') {
      params[param.property] = { x: param.default[0], y: param.default[1], unit: 'percent' };
    } else if (Array.isArray(param.default)) {
      params[param.property] = [...param.default];
    } else {
      params[param.property] = param.default;
    }
  }
  return params;
}

async function generatePosters() {
  const unkernel = await import('unkernel/node');
  const { PNG } = await import('pngjs');
  const work = fs.mkdtempSync(path.join(os.tmpdir(), 'beutl-preview-posters-'));
  const stage = path.join(work, 'app');
  fs.mkdirSync(stage, { recursive: true });
  fs.mkdirSync(path.join(previewDir, 'posters'), { recursive: true });
  try {
    fs.writeFileSync(path.join(stage, 'renderer'), readPreviewRenderer());
    fs.chmodSync(path.join(stage, 'renderer'), 0o755);
    fs.writeFileSync(
      path.join(stage, 'libSkiaSharp.so'),
      gunzipSync(fs.readFileSync(path.join(previewDir, 'libSkiaSharp.so.gz'))),
    );
    fs.writeFileSync(
      path.join(stage, 'libHarfBuzzSharp.so'),
      gunzipSync(fs.readFileSync(path.join(previewDir, 'libHarfBuzzSharp.so.gz'))),
    );
    for (const name of ['libvulkan.so', 'libshaderc_shared.so', 'libvk_swiftshader.so']) {
      const gz = path.join(previewDir, `${name}.gz`);
      if (fs.existsSync(gz)) fs.writeFileSync(path.join(stage, name), gunzipSync(fs.readFileSync(gz)));
    }
    const icd = path.join(previewDir, 'vk_swiftshader_icd.json');
    if (fs.existsSync(icd)) fs.copyFileSync(icd, path.join(stage, 'vk_swiftshader_icd.json'));
    fs.copyFileSync(
      path.join(previewDir, 'fonts', 'Roboto-Regular.ttf'),
      path.join(stage, 'Roboto-Regular.ttf'),
    );

    const vm = await unkernel.createKernel({
      distro: path.join(previewDir, 'rootfs.erofs'),
      mounts: { '/mnt/app': unkernel.nodeFs(stage, { readOnly: true }) },
    });
    let proc = null;
    try {
      proc = await vm.spawn('/mnt/app/renderer', [], {
        pty: false,
        user: 'root',
        env: { VK_DRIVER_FILES: '/mnt/app/vk_swiftshader_icd.json' },
      });
      const decoder = new TextDecoder();
      const reader = proc.stdout.getReader();
      let buffer = new Uint8Array(0);
      let awaiting = null;
      const pending = new Map();
      let nextId = 0;
      let closedError = null;

      const failAll = (error) => {
        const failure = error instanceof Error ? error : new Error(String(error));
        closedError ??= failure;
        for (const entry of pending.values()) entry.reject(failure);
        pending.clear();
        awaiting = null;
      };

      const append = (chunk) => {
        const merged = new Uint8Array(buffer.length + chunk.length);
        merged.set(buffer);
        merged.set(chunk, buffer.length);
        buffer = merged;
      };
      const pump = (async () => {
        try {
          for (;;) {
            const { done, value } = await reader.read();
            if (done) break;
            append(value);
            for (;;) {
              if (awaiting) {
                if (buffer.length < awaiting.bytes) break;
                const pixels = buffer.slice(0, awaiting.bytes);
                buffer = buffer.subarray(awaiting.bytes);
                const entry = pending.get(awaiting.id);
                pending.delete(awaiting.id);
                awaiting = null;
                entry?.resolve(pixels);
                continue;
              }
              const newline = buffer.indexOf(10);
              if (newline < 0) break;
              const line = decoder.decode(buffer.subarray(0, newline));
              buffer = buffer.subarray(newline + 1);
              if (line === 'READY') continue;
              if (line.startsWith('OK ')) {
                const parts = line.split(' ');
                awaiting = { id: Number(parts[1]), width: Number(parts[2]), height: Number(parts[3]), bytes: Number(parts[4]) };
              } else if (line.startsWith('ERR ')) {
                const parts = line.split(' ');
                const entry = pending.get(Number(parts[1]));
                pending.delete(Number(parts[1]));
                entry?.reject(new Error(Buffer.from(parts[2] ?? '', 'base64').toString()));
              }
            }
          }
          failAll(new Error('The guest renderer closed stdout before returning a frame.'));
        } catch (error) {
          failAll(error);
        }
      })();
      void proc.stderr.pipeTo(new WritableStream({ write() {} })).catch(() => {});

      const writer = proc.stdin.getWriter();
      const render = (effect, params, gpu, scene, time, frameRate) =>
        new Promise((resolve, reject) => {
          if (closedError) {
            reject(closedError);
            return;
          }
          const id = ++nextId;
          const timeout = setTimeout(() => {
            pending.delete(id);
            reject(new Error(`Timed out after ${POSTER_RENDER_TIMEOUT_MS / 1000} s waiting for the renderer to render ${effect}.`));
          }, POSTER_RENDER_TIMEOUT_MS);
          pending.set(id, {
            resolve: (pixels) => {
              clearTimeout(timeout);
              resolve(pixels);
            },
            reject: (error) => {
              clearTimeout(timeout);
              reject(error);
            },
          });
          (async () => {
            try {
              await writer.write(`${JSON.stringify({ id, effect, params, gpu, scene, time, frameRate })}\n`);
            } catch (error) {
              const entry = pending.get(id);
              pending.delete(id);
              const message = error instanceof Error ? error.message : String(error);
              entry?.reject(new Error(`Failed to write render request for ${effect}: ${message}`));
            }
          })();
        });
      const only = option('only');
      const onlySlugs = only ? new Set(only.split(',')) : null;
      for (const [slug, spec] of Object.entries(manifest)) {
        if (onlySlugs && !onlySlugs.has(slug)) continue;
        const startedAt = Date.now();
        const pixels = await render(
          spec.effect,
          defaultParams(spec),
          spec.gpu === true,
          spec.scene ?? 'default',
          spec.time ?? 0,
          spec.frameRate ?? 24,
        );
        const png = new PNG({ width: 480, height: 270 });
        png.data.set(pixels);
        const pngBytes = PNG.sync.write(png, { colorType: 6, inputColorType: 6 });
        fs.writeFileSync(path.join(previewDir, 'posters', `${slug}.png`), pngBytes);
        console.log(
          `poster ${slug} (${pngBytes.length} bytes, ${((Date.now() - startedAt) / 1000).toFixed(1)} s${spec.gpu ? ', GPU' : ''})`,
        );
      }
      await proc.close();
      await pump;
      proc = null;
    } finally {
      try {
        proc?.kill?.();
      } catch {
        // The process may already have exited.
      }
      try {
        await vm.stop?.();
      } catch {
        // Best-effort cleanup.
      }
    }
  } finally {
    fs.rmSync(work, { recursive: true, force: true });
  }
}

if (COMMAND === 'build') {
  await buildRenderer();
} else if (COMMAND === 'rootfs') {
  await buildRootfs();
} else if (COMMAND === 'posters') {
  await generatePosters();
} else {
  console.log('Usage: node scripts/effect-preview.mjs <build|rootfs|posters>');
}
