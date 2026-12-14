// Next.js exports every language under out/<lang>, but English is served without a prefix
// (`hideLocale: 'default-locale'` in lib/i18n.ts). The i18n proxy that would rewrite `/x` to
// `/en/x` does not run in a static export, so this moves out/en to the root of out instead.
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const out = path.join(root, 'out');
const DEFAULT_LANG = 'en';
const langDir = path.join(out, DEFAULT_LANG);

if (!fs.existsSync(langDir)) throw new Error(`postbuild: ${langDir} does not exist; run next build first`);

function move(from, to) {
  if (fs.existsSync(to)) {
    if (fs.statSync(from).isDirectory() && fs.statSync(to).isDirectory()) {
      for (const name of fs.readdirSync(from)) move(path.join(from, name), path.join(to, name));
      fs.rmdirSync(from);
      return;
    }
    throw new Error(`postbuild: ${path.relative(out, to)} already exists`);
  }
  fs.renameSync(from, to);
}

// out/en.html and out/en.txt are the home page and its RSC payload.
for (const ext of ['html', 'txt']) {
  const file = path.join(out, `${DEFAULT_LANG}.${ext}`);
  if (fs.existsSync(file)) move(file, path.join(out, `index.${ext}`));
}
move(langDir, out);

let count = 0;
for (const entry of fs.readdirSync(out, { recursive: true, withFileTypes: true })) if (entry.isFile()) count++;
console.log(`postbuild: moved out/${DEFAULT_LANG} to out/ (${count} files in out/)`);
