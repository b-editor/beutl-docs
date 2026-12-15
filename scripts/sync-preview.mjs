// Copies the browser runtime files of the `unkernel` package into public/preview/unkernel,
// where the live effect previews load them from. The files are generated from node_modules and
// are not committed (see .gitignore).
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const source = path.join(root, 'node_modules', 'unkernel', 'dist');
const target = path.join(root, 'public', 'preview', 'unkernel');

if (!fs.existsSync(source)) {
  throw new Error('scripts/sync-preview.mjs: node_modules/unkernel is missing; run vp install first.');
}

fs.rmSync(target, { recursive: true, force: true });
fs.mkdirSync(target, { recursive: true });

let files = 0;
for (const name of fs.readdirSync(source)) {
  if (!/\.(mjs|wasm)$/.test(name)) continue;
  // The Node entry points and the optional GL renderer are not used by the effect previews.
  // The Vulkan host renderer is used for GPU effects on WebGPU; its shader translator is the
  // patched public/preview/kwvk-naga.wasm.gz asset instead of the package's kwvk-naga.wasm.
  if (name === 'node.mjs' || name === 'cli.mjs' || name === 'virgl.mjs' || name === 'virgl.wasm' || name === 'kwvk-naga.wasm') {
    continue;
  }
  fs.copyFileSync(path.join(source, name), path.join(target, name));
  files++;
}

const chunks = path.join(source, '_chunks');
if (fs.existsSync(chunks)) {
  const targetChunks = path.join(target, '_chunks');
  fs.mkdirSync(targetChunks, { recursive: true });
  for (const name of fs.readdirSync(chunks)) {
    if (!name.endsWith('.mjs')) continue;
    if (name.includes('node')) continue;
    fs.copyFileSync(path.join(chunks, name), path.join(targetChunks, name));
    files++;
  }
}

// Copy the package notice files next to the runtime. They are served from the same folder.
const packageRoot = path.join(root, 'node_modules', 'unkernel');
for (const name of ['LICENSE', 'LICENSE-MIT', 'THIRD-PARTY.md']) {
  const file = path.join(packageRoot, name);
  if (fs.existsSync(file)) {
    fs.copyFileSync(file, path.join(target, name));
    files++;
  }
}

console.log(`sync-preview: copied ${files} unkernel files to public/preview/unkernel`);
