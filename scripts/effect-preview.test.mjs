import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';
import test from 'node:test';
import { fileURLToPath } from 'node:url';
import { gunzipSync } from 'node:zlib';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const manifest = JSON.parse(fs.readFileSync(path.join(root, 'lib/effect-previews.json'), 'utf8'));
const MAX_FILE_SIZE = 25 * 1024 * 1024;

test('effect preview manifest is well formed', () => {
  const entries = Object.entries(manifest);
  assert.ok(entries.length >= 20);

  for (const [slug, spec] of entries) {
    assert.match(slug, /^[a-z0-9-]+$/, slug);
    assert.equal(typeof spec.effect, 'string', slug);
    if (spec.gpu !== undefined) assert.equal(typeof spec.gpu, 'boolean', `${slug}.gpu`);
    if (spec.scene !== undefined) {
      assert.ok(['default', 'motion', 'parts', 'text'].includes(spec.scene), `${slug}.scene`);
    }
    if (spec.time !== undefined) assert.ok(Number.isFinite(spec.time) && spec.time >= 0, `${slug}.time`);
    if (spec.frameRate !== undefined) assert.ok(Number.isFinite(spec.frameRate) && spec.frameRate > 0, `${slug}.frameRate`);
    assert.ok(Array.isArray(spec.params), slug);
    const properties = new Set();
    for (const param of spec.params) {
      assert.equal(typeof param.property, 'string', slug);
      assert.equal(typeof param.label, 'string', slug);
      assert.ok(!properties.has(param.property), `${slug}: duplicate ${param.property}`);
      properties.add(param.property);
      if (param.kind === 'number') {
        assert.ok(param.min <= param.default && param.default <= param.max, `${slug}.${param.property}`);
        assert.ok(param.step > 0, `${slug}.${param.property}`);
      } else if (param.kind === 'vec2' || param.kind === 'relativePoint') {
        assert.equal(param.default.length, 2, `${slug}.${param.property}`);
        for (const value of param.default) {
          assert.ok(Number.isFinite(value), `${slug}.${param.property}`);
        }
        assert.ok(param.step > 0, `${slug}.${param.property}`);
      } else if (param.kind === 'enum') {
        assert.ok(param.options.some((option) => option.value === param.default), `${slug}.${param.property}`);
      } else if (param.kind === 'color') {
        assert.match(param.default, /^#[0-9a-f]{6}([0-9a-f]{2})?$/i, `${slug}.${param.property}`);
      } else if (param.kind === 'bool') {
        assert.equal(typeof param.default, 'boolean', `${slug}.${param.property}`);
      } else {
        assert.fail(`${slug}.${param.property}: unknown kind ${param.kind}`);
      }
    }
  }
});

test('every preview has posters and English and Japanese documentation entries', () => {
  for (const slug of Object.keys(manifest)) {
    const poster = path.join(root, 'public/preview/posters', `${slug}.png`);
    assert.ok(fs.existsSync(poster), `missing poster ${poster}`);

    for (const lang of ['en', 'ja']) {
      const base = path.join(root, 'content/docs', lang, 'reference/library/filter-effects');
      const candidates = [path.join(base, `${slug}.mdx`), path.join(base, 'script', `${slug}.mdx`)];
      const mdx = candidates.find((candidate) => fs.existsSync(candidate));
      assert.ok(mdx, `missing page for ${lang}/${slug}`);
      const source = fs.readFileSync(mdx, 'utf8');
      assert.match(source, /^<EffectPreview \/>$/m, `${lang}/${slug}.mdx has no <EffectPreview />`);
    }
  }
});

test('every filter effect reference page has a live preview', () => {
  const walk = (dir) =>
    fs.readdirSync(dir, { withFileTypes: true }).flatMap((entry) => {
      const full = path.join(dir, entry.name);
      return entry.isDirectory() ? walk(full) : [full];
    });

  for (const lang of ['en', 'ja']) {
    const base = path.join(root, 'content/docs', lang, 'reference/library/filter-effects');
    const pages = walk(base).filter((file) => file.endsWith('.mdx') && !file.endsWith(`${path.sep}index.mdx`));
    for (const page of pages) {
      const slug = path.basename(page, '.mdx');
      assert.ok(slug in manifest, `${lang} page ${path.relative(base, page)} is missing from the manifest`);
      const source = fs.readFileSync(page, 'utf8');
      assert.match(source, /^<EffectPreview \/>$/m, `${lang} page ${path.relative(base, page)} has no <EffectPreview />`);
    }
  }
});

test('preview assets are committed and fit Cloudflare static asset limits', () => {
  const required = [
    'public/preview/renderer.json',
    'public/preview/rootfs.erofs',
    'public/preview/libSkiaSharp.so.gz',
    'public/preview/libHarfBuzzSharp.so.gz',
    'public/preview/libvulkan.so.gz',
    'public/preview/libshaderc_shared.so.gz',
    'public/preview/kwvk-naga.wasm.gz',
    'public/preview/libvk_swiftshader.so.gz',
    'public/preview/vk_swiftshader_icd.json',
    'public/preview/fonts/Roboto-Regular.ttf',
  ];
  for (const relative of required) {
    const file = path.join(root, relative);
    assert.ok(fs.existsSync(file), `missing ${relative}`);
    const size = fs.statSync(file).size;
    assert.ok(size > 0, `${relative} is empty`);
    assert.ok(size <= MAX_FILE_SIZE, `${relative} is ${size} bytes (limit ${MAX_FILE_SIZE})`);
  }

  const rendererInfo = JSON.parse(
    fs.readFileSync(path.join(root, 'public/preview/renderer.json'), 'utf8'),
  );
  assert.ok(Array.isArray(rendererInfo.parts) && rendererInfo.parts.length > 0);
  let total = 0;
  for (const part of rendererInfo.parts) {
    const file = path.join(root, 'public/preview', part.name);
    assert.ok(fs.existsSync(file), `missing renderer part ${part.name}`);
    const size = fs.statSync(file).size;
    assert.equal(size, part.size, `${part.name} size mismatch`);
    assert.ok(size <= MAX_FILE_SIZE, `${part.name} is ${size} bytes`);
    total += size;
  }
  assert.equal(total, rendererInfo.size);

  // The browser runtime comes from the unkernel package and is copied by scripts/sync-preview.mjs.
  assert.ok(
    fs.existsSync(path.join(root, 'scripts/sync-preview.mjs')),
    'scripts/sync-preview.mjs is missing',
  );
});

test('patched WebGPU shader translator is a valid wasm module', async () => {
  const wasm = gunzipSync(fs.readFileSync(path.join(root, 'public/preview/kwvk-naga.wasm.gz')));
  const module = await WebAssembly.compile(wasm);
  const exports = new Set(WebAssembly.Module.exports(module).map((entry) => entry.name));
  for (const name of ['kwvk_alloc', 'kwvk_free', 'kwvk_translate']) {
    assert.ok(exports.has(name), `kwvk-naga.wasm is missing export ${name}`);
  }
});
