import { test } from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import remarkLocaleFallback, { defaultLocaleDir } from './remark-locale-fallback.mjs';

function site() {
  const root = fs.mkdtempSync(path.join(os.tmpdir(), 'locale-assets-'));
  const write = (rel) => {
    const file = path.join(root, rel);
    fs.mkdirSync(path.dirname(file), { recursive: true });
    fs.writeFileSync(file, '');
    return file;
  };
  return { root, write };
}

function run(file, tree, locale) {
  const previous = process.env.DOCUSAURUS_CURRENT_LOCALE;
  if (locale) process.env.DOCUSAURUS_CURRENT_LOCALE = locale;
  else delete process.env.DOCUSAURUS_CURRENT_LOCALE;
  try {
    remarkLocaleFallback()(tree, { path: file });
  } finally {
    if (previous === undefined) delete process.env.DOCUSAURUS_CURRENT_LOCALE;
    else process.env.DOCUSAURUS_CURRENT_LOCALE = previous;
  }
  return tree;
}

const link = (url) => ({ type: 'root', children: [{ type: 'link', url, children: [] }] });

const image = (url) => ({ type: 'root', children: [{ type: 'image', url }] });
const video = (src) => ({
  type: 'root',
  children: [
    {
      type: 'mdxJsxFlowElement',
      name: 'video',
      attributes: [{ type: 'mdxJsxAttribute', name: 'src', value: src }],
      children: [],
    },
  ],
});

test('maps a translated doc directory onto the English one', () => {
  const dir = path.join('/site', 'i18n', 'de', 'docusaurus-plugin-content-docs', 'current', 'get-started');
  assert.equal(defaultLocaleDir(dir), path.join('/site', 'docs', 'get-started'));
  const versioned = path.join('/site', 'i18n', 'de', 'docusaurus-plugin-content-docs', 'version-1', 'a');
  assert.equal(defaultLocaleDir(versioned), path.join('/site', 'versioned_docs', 'version-1', 'a'));
  assert.equal(defaultLocaleDir(path.join('/site', 'docs', 'get-started')), null);
});

test('points a missing image at the English copy', () => {
  const { root, write } = site();
  write('docs/get-started/_images/start.png');
  write('docs/reference/_images/library.png');
  const page = path.join(root, 'i18n/de/docusaurus-plugin-content-docs/current/get-started/x.md');
  const tree = run(page, {
    type: 'root',
    children: [
      { type: 'image', url: '_images/start.png' },
      { type: 'image', url: '../reference/_images/library.png' },
    ],
  });
  assert.equal(tree.children[0].url, '../../../../../docs/get-started/_images/start.png');
  assert.equal(tree.children[1].url, '../../../../../docs/reference/_images/library.png');
});

test('keeps a locale its own copy', () => {
  const { root, write } = site();
  write('docs/get-started/_images/start.png');
  write('i18n/ja/docusaurus-plugin-content-docs/current/get-started/_images/start.png');
  const page = path.join(root, 'i18n/ja/docusaurus-plugin-content-docs/current/get-started/x.md');
  assert.equal(run(page, image('_images/start.png')).children[0].url, '_images/start.png');
});

test('rewrites video sources and leaves absolute and missing ones alone', () => {
  const { root, write } = site();
  write('docs/get-started/_images/clip.mp4');
  const page = path.join(root, 'i18n/fr/docusaurus-plugin-content-docs/current/get-started/x.md');
  assert.equal(
    run(page, video('_images/clip.mp4')).children[0].attributes[0].value,
    '../../../../../docs/get-started/_images/clip.mp4',
  );
  assert.equal(run(page, video('/img/a.mp4')).children[0].attributes[0].value, '/img/a.mp4');
  assert.equal(run(page, image('_images/none.png')).children[0].url, '_images/none.png');
});

test('ignores English pages', () => {
  const { root, write } = site();
  write('docs/get-started/_images/start.png');
  const page = path.join(root, 'docs/get-started/x.md');
  assert.equal(run(page, image('_images/missing.png')).children[0].url, '_images/missing.png');
});

test('sends an untranslated English page to the translated page in a locale build', () => {
  const { root, write } = site();
  write('docs/get-started/keyframe.md');
  write('i18n/de/docusaurus-plugin-content-docs/current/get-started/keyframe.md');
  const page = path.join(root, 'docs/reference/library/rect.md');
  assert.equal(
    run(page, link('../../get-started/keyframe.md#joined-rows'), 'de').children[0].url,
    '../../../i18n/de/docusaurus-plugin-content-docs/current/get-started/keyframe.md#joined-rows',
  );
  // The English build and locales without the translation keep the link.
  assert.equal(run(page, link('../../get-started/keyframe.md'), undefined).children[0].url, '../../get-started/keyframe.md');
  assert.equal(run(page, link('../../get-started/keyframe.md'), 'en').children[0].url, '../../get-started/keyframe.md');
  assert.equal(run(page, link('../../get-started/keyframe.md'), 'fr').children[0].url, '../../get-started/keyframe.md');
});

test('sends a translated page to the English page it has no translation of', () => {
  const { root, write } = site();
  write('docs/reference/tool-tabs/timeline.md');
  const page = path.join(root, 'i18n/de/docusaurus-plugin-content-docs/current/get-started/packages.md');
  assert.equal(
    run(page, link('../reference/tool-tabs/timeline.md#saving'), 'de').children[0].url,
    '../../../../../docs/reference/tool-tabs/timeline.md#saving',
  );
});

test('keeps links between translated pages and links that leave the docs', () => {
  const { root, write } = site();
  write('docs/get-started/install.md');
  write('i18n/de/docusaurus-plugin-content-docs/current/get-started/install.md');
  const page = path.join(root, 'i18n/de/docusaurus-plugin-content-docs/current/get-started/notes.md');
  assert.equal(run(page, link('./install.md#for-windows'), 'de').children[0].url, './install.md#for-windows');
  assert.equal(run(page, link('https://example.com/a.md'), 'de').children[0].url, 'https://example.com/a.md');
  assert.equal(run(page, link('#anchor'), 'de').children[0].url, '#anchor');
});
