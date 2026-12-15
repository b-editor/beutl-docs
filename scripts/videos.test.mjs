import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { readFileSync, rmSync } from 'node:fs';
import { mkdir, mkdtemp, readFile, rm, writeFile } from 'node:fs/promises';
import os from 'node:os';
import path from 'node:path';
import test from 'node:test';
import { planVideos, publishVideos } from './videos.mjs';

const manifest = {
  locales: { en: { culture: 'en-US', root: 'content/docs/en' },
    ja: { culture: 'ja-JP', root: 'content/docs/ja' } },
  scenarios: [{ id: 'move-element', path: 'get-started/_images/5.edit-element/move-element.mp4' }]
};

// A one-frame H.264 MP4 from FFmpeg itself, so the probe validation sees a real encode.
function sampleMp4() {
  const probe = spawnSync('ffmpeg', ['-version'], { encoding: 'utf8' });
  if (probe.status !== 0) return null;
  // The MP4 muxer needs a seekable output, so encode to a scratch file instead of a pipe.
  const file = path.join(os.tmpdir(), `beutl-docs-video-test-${process.pid}.mp4`);
  try {
    const result = spawnSync('ffmpeg', ['-hide_banner', '-loglevel', 'error', '-y', '-f', 'lavfi', '-i',
      'color=c=black:s=32x32:r=30:d=1', '-c:v', 'libx264', '-pix_fmt', 'yuv420p', file],
      { encoding: 'utf8' });
    return result.status === 0 ? readFileSync(file) : null;
  } finally {
    rmSync(file, { force: true });
  }
}
const mp4 = sampleMp4();

test('both locales target current documentation and filters reject typos', () => {
  const videos = planVideos(manifest);
  assert.equal(videos.length, 2);
  assert.equal(videos[1].path, 'content/docs/ja/get-started/_images/5.edit-element/move-element.mp4');
  assert.equal(planVideos(manifest, { locale: 'ja', scenario: 'move-element' }).length, 1);
  assert.throws(() => planVideos(manifest, { locale: 'jp' }), /Unknown locale/);
  assert.throws(() => planVideos(manifest, { scenario: 'move-elemen' }), /Unknown scenario/);
});

test('invalid manifests cannot overwrite historical docs or unrelated files', () => {
  for (const root of ['versioned_docs/version-1', 'docs', 'content/docs', 'content/docs/en/../../../docs', '../docs']) {
    assert.throws(() => planVideos({ ...manifest, locales: { en: { culture: 'en-US', root } } }));
  }
  for (const video of ['../README.md', 'get-started/_images/../../README.mp4', '/tmp/_images/clip.mp4', 'get-started/_images/clip.png']) {
    assert.throws(() => planVideos({ ...manifest, scenarios: [{ id: 'move-element', path: video }] }));
  }
  assert.throws(() => planVideos({ ...manifest, scenarios: [...manifest.scenarios, ...manifest.scenarios] }), /duplicate/);
});

async function fixture(context) {
  const root = await mkdtemp(path.join(os.tmpdir(), 'beutl-docs-video-test-'));
  context.after(() => rm(root, { recursive: true, force: true }));
  return { source: path.join(root, 'rendered'), destination: path.join(root, 'docs-repo') };
}

async function save(root, relative, content) {
  await mkdir(path.dirname(path.join(root, relative)), { recursive: true });
  await writeFile(path.join(root, relative), content);
}

test('check reports stale videos without writing, update is repeatable', async context => {
  if (!mp4) return context.skip('FFmpeg is not available');
  const { source, destination } = await fixture(context);
  const videos = planVideos(manifest);
  for (const video of videos) {
    await save(source, video.path, mp4);
    await save(destination, video.path, 'old video');
  }
  const checked = await publishVideos(videos, source, destination, 'check');
  assert.equal(checked.changed.length, 2);
  assert.match(checked.rendered[0].sha256, /^[0-9a-f]{64}$/);
  assert.equal(checked.rendered[0].frames, 30);
  assert.equal((await readFile(path.join(destination, videos[0].path))).toString(), 'old video');
  const updated = await publishVideos(videos, source, destination, 'update');
  assert.equal(updated.changed.length, 2);
  assert.deepEqual(await readFile(path.join(destination, videos[1].path)), mp4);
  assert.equal((await publishVideos(videos, source, destination, 'check')).changed.length, 0);
});

test('missing or corrupt output in the second locale preserves all checked-in assets', async context => {
  if (!mp4) return context.skip('FFmpeg is not available');
  const { source, destination } = await fixture(context);
  const videos = planVideos(manifest);
  await save(source, videos[0].path, mp4);
  for (const video of videos) await save(destination, video.path, 'original');
  await assert.rejects(publishVideos(videos, source, destination, 'update'), /ENOENT/);
  await save(source, videos[1].path, 'not a rendered video');
  await assert.rejects(publishVideos(videos, source, destination, 'update'), /Invalid rendered MP4/);
  for (const video of videos)
    assert.equal((await readFile(path.join(destination, video.path))).toString(), 'original');
});
