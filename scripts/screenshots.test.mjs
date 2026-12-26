import assert from 'node:assert/strict';
import { mkdir, mkdtemp, readFile, rm, writeFile } from 'node:fs/promises';
import os from 'node:os';
import path from 'node:path';
import test from 'node:test';
import { PNG } from 'pngjs';
import { planCaptures, prepareAppXaml, publishCaptures } from './screenshots.mjs';

const manifest = {
  locales: { en: { culture: 'en-US', root: 'content/docs/en' },
    ja: { culture: 'ja-JP', root: 'content/docs/ja' } },
  scenarios: [{ id: 'view-settings', path: 'settings/_images/view-settings.png' }]
};
const png = PNG.sync.write({ width: 1, height: 1, data: Buffer.from([255, 255, 255, 255]) });

test('both locales target current documentation and filters reject typos', () => {
  const captures = planCaptures(manifest);
  assert.equal(captures.length, 2);
  assert.equal(captures[1].path, 'content/docs/ja/settings/_images/view-settings.png');
  assert.equal(planCaptures(manifest, { locale: 'ja', scenario: 'view-settings' }).length, 1);
  assert.throws(() => planCaptures(manifest, { locale: 'jp' }), /Unknown locale/);
  assert.throws(() => planCaptures(manifest, { scenario: 'view-setting' }), /Unknown scenario/);
});

test('several scenarios can be selected, and one without words is rendered for a single locale', () => {
  const shared = { ...manifest, scenarios: [...manifest.scenarios,
    { id: 'shape-rectangle', path: 'reference/_images/rectangle.png', locales: ['en'] },
    { id: 'export-tab', path: 'reference/_images/export.png' }] };
  assert.deepEqual(planCaptures(shared).filter(capture => capture.id === 'shape-rectangle').map(capture => capture.locale), ['en']);
  assert.equal(planCaptures(shared, { scenario: ['shape-rectangle', 'export-tab'] }).length, 3);
  assert.throws(() => planCaptures(shared, { locale: 'ja', scenario: ['shape-rectangle'] }), /No image of shape-rectangle/);
  assert.throws(() => planCaptures(shared, { scenario: ['export-tab', 'export'] }), /Unknown scenario: export$/);
  for (const locales of [[], ['fr']])
    assert.throws(() => planCaptures({ ...manifest, scenarios: [{ ...manifest.scenarios[0], locales }] }), /Invalid locales/);
});

test('invalid manifests cannot overwrite historical docs or unrelated files', () => {
  for (const root of ['versioned_docs/version-1', 'content/docs', 'content/docs/en/../../../docs', '../docs']) {
    assert.throws(() => planCaptures({ ...manifest, locales: { en: { culture: 'en-US', root } } }));
  }
  for (const image of ['../README.md', 'settings/_images/../../README.png', '/tmp/_images/image.png']) {
    assert.throws(() => planCaptures({ ...manifest, scenarios: [{ id: 'view-settings', path: image }] }));
  }
  assert.throws(() => planCaptures({ ...manifest, scenarios: [...manifest.scenarios, ...manifest.scenarios] }), /duplicate/);
});

test('production application resources remain in the generated application', () => {
  const source = '<Application x:Class="Beutl.App"><StyleInclude Source="/Views/Dock/DockStyles.axaml" /><StyleInclude Source="avares://NewTheme/Styles.axaml" /></Application>';
  const prepared = prepareAppXaml(source);
  assert.match(prepared, /x:Class="Beutl.Docs.Screenshots.ScreenshotApp"/);
  assert.match(prepared, /avares:\/\/Beutl\/Views\/Dock\/DockStyles.axaml/);
  assert.match(prepared, /avares:\/\/NewTheme\/Styles.axaml/);
  assert.throws(() => prepareAppXaml('<Application />'), /class has changed/);
});

async function fixture(context) {
  const root = await mkdtemp(path.join(os.tmpdir(), 'beutl-docs-screenshot-test-'));
  context.after(() => rm(root, { recursive: true, force: true }));
  return { source: path.join(root, 'rendered'), destination: path.join(root, 'docs-repo') };
}

async function save(root, relative, content) {
  await mkdir(path.dirname(path.join(root, relative)), { recursive: true });
  await writeFile(path.join(root, relative), content);
}

test('check reports stale images without writing, update is repeatable', async context => {
  const { source, destination } = await fixture(context);
  const captures = planCaptures(manifest);
  for (const capture of captures) {
    await save(source, capture.path, png);
    await save(destination, capture.path, 'old screenshot');
  }
  const checked = await publishCaptures(captures, source, destination, 'check');
  assert.equal(checked.changed.length, 2);
  assert.equal((await readFile(path.join(destination, captures[0].path))).toString(), 'old screenshot');
  const updated = await publishCaptures(captures, source, destination, 'update');
  assert.equal(updated.changed.length, 2);
  assert.deepEqual(await readFile(path.join(destination, captures[1].path)), png);
  assert.equal((await publishCaptures(captures, source, destination, 'check')).changed.length, 0);
});

test('missing or corrupt output in the second locale preserves all checked-in assets', async context => {
  const { source, destination } = await fixture(context);
  const captures = planCaptures(manifest);
  await save(source, captures[0].path, png);
  for (const capture of captures) await save(destination, capture.path, 'original');
  await assert.rejects(publishCaptures(captures, source, destination, 'update'), /ENOENT/);
  await save(source, captures[1].path, 'not a rendered image');
  await assert.rejects(publishCaptures(captures, source, destination, 'update'), /Invalid rendered PNG/);
  for (const capture of captures)
    assert.equal((await readFile(path.join(destination, capture.path))).toString(), 'original');
});

const badCrc = Buffer.from(png);
badCrc[badCrc.length - 13] ^= 0xff; // Corrupt the IDAT checksum immediately before IEND.
for (const [name, invalid] of [
  ['header without image data', png.subarray(0, 33)],
  ['missing end chunk', png.subarray(0, -12)],
  ['corrupt image checksum', badCrc]
]) {
  test(`a PNG with ${name} preserves all checked-in assets`, async context => {
    const { source, destination } = await fixture(context);
    const captures = planCaptures(manifest);
    await save(source, captures[0].path, png);
    await save(source, captures[1].path, invalid);
    for (const capture of captures) await save(destination, capture.path, 'original');
    await assert.rejects(publishCaptures(captures, source, destination, 'update'), /Invalid rendered PNG/);
    for (const capture of captures)
      assert.equal((await readFile(path.join(destination, capture.path))).toString(), 'original');
  });
}
