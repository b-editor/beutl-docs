// Copies the videos and audio kept next to the pages in content/docs to public/media, where
// lib/remark-media.ts points them. public/media is generated, so it is not committed.
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const contentDir = path.join(root, 'content/docs');
const mediaDir = path.join(root, 'public/media');
const MEDIA = /\.(mp4|webm|mov|mp3|ogg|wav|vtt)$/i;

fs.rmSync(mediaDir, { recursive: true, force: true });
let count = 0;
for (const entry of fs.readdirSync(contentDir, { recursive: true, withFileTypes: true })) {
  if (!entry.isFile() || !MEDIA.test(entry.name)) continue;
  const source = path.join(entry.parentPath, entry.name);
  const target = path.join(mediaDir, path.relative(contentDir, source));
  fs.mkdirSync(path.dirname(target), { recursive: true });
  fs.copyFileSync(source, target);
  count++;
}
console.log(`sync-media: copied ${count} files to public/media`);
