#!/usr/bin/env node
// Converts the Docusaurus content of this repository into the Fumadocs layout.
//
//   docs/**                                              -> content/docs/en/**
//   i18n/<locale>/docusaurus-plugin-content-docs/current -> content/docs/<locale>/**
//
// Run it again on a branch that still edits the Docusaurus folders to carry those edits over:
//
//   node scripts/migrate-from-docusaurus.mjs                 # docs/ and i18n/ in this checkout
//   node scripts/migrate-from-docusaurus.mjs --src ../other  # docs/ and i18n/ of another checkout
//
// It replaces content/docs/ entirely.
//
// What it changes:
// - `.md` becomes `.mdx`, and relative Markdown links follow the new extension.
// - `sidebar_position` and `_category_.json` become `meta.json` files (title and page order).
// - A category with a generated index gets an `index.mdx` that renders <CategoryIndex />.
// - The first `# Heading` of a page is dropped, since Fumadocs renders the frontmatter title.
// - `:::note` admonitions become <Callout>, `{/* #id */}` heading ids become `[#id]`,
//   and `<!-- -->` comments become `{/* */}`.
// - A translated page that uses an image or video it does not have points at the English copy.
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import matter from 'gray-matter';

const repoRoot = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
// `--src <dir>` reads docs/ and i18n/ from another checkout.
const srcFlag = process.argv.indexOf('--src');
const root = srcFlag > 0 ? path.resolve(process.argv[srcFlag + 1]) : repoRoot;
const outRoot = path.join(repoRoot, 'content/docs');
const DEFAULT_LOCALE = 'en';
const MARKDOWN = /\.mdx?$/i;

const CALLOUT_TYPES = {
  note: 'info',
  info: 'info',
  tip: 'idea',
  caution: 'warning',
  warning: 'warning',
  danger: 'error',
};
// Shiki has no SkSL grammar; GLSL is the closest one.
const LANGUAGE_ALIASES = { sksl: 'glsl' };

const warnings = [];
const warn = (message) => warnings.push(message);

function sourceDirs() {
  const dirs = { [DEFAULT_LOCALE]: path.join(root, 'docs') };
  const i18nDir = path.join(root, 'i18n');
  if (fs.existsSync(i18nDir)) {
    for (const locale of fs.readdirSync(i18nDir).sort()) {
      const dir = path.join(i18nDir, locale, 'docusaurus-plugin-content-docs/current');
      if (fs.existsSync(dir)) dirs[locale] = dir;
    }
  }
  return dirs;
}

function readJson(file) {
  return fs.existsSync(file) ? JSON.parse(fs.readFileSync(file, 'utf8')) : undefined;
}

/** Docusaurus sidebar translations: category label -> translated label / index description. */
function categoryTranslations(locale) {
  const file = path.join(root, 'i18n', locale, 'docusaurus-plugin-content-docs/current.json');
  const json = readJson(file) ?? {};
  const labels = new Map();
  const descriptions = new Map();
  const prefix = 'sidebar.docsSidebar.category.';
  for (const [key, value] of Object.entries(json)) {
    if (!key.startsWith(prefix)) continue;
    const rest = key.slice(prefix.length);
    const descriptionSuffix = '.link.generated-index.description';
    if (rest.endsWith(descriptionSuffix)) {
      descriptions.set(rest.slice(0, -descriptionSuffix.length), value.message);
    } else {
      labels.set(rest, value.message);
    }
  }
  return { labels, descriptions };
}

function walkFiles(dir, base = dir) {
  const result = [];
  for (const entry of fs.readdirSync(dir, { withFileTypes: true })) {
    if (entry.name === '.DS_Store') continue;
    const full = path.join(dir, entry.name);
    if (entry.isDirectory()) result.push(...walkFiles(full, base));
    else result.push(path.relative(base, full).split(path.sep).join('/'));
  }
  return result.sort();
}

const toMdx = (rel) => rel.replace(MARKDOWN, '.mdx');

/** Rewrites one Markdown body. `rel` is the file's path below the locale root. */
function convertBody(body, { locale, rel, title, localeDir, englishDir }) {
  const lines = body.split('\n');
  const out = [];
  let fence = null;
  let droppedTitle = false;
  const calloutStack = [];

  const fileDir = path.posix.dirname(rel);

  const fixAsset = (url) => {
    if (locale === DEFAULT_LOCALE) return url;
    if (!url || /^(?:[a-z]+:|\/\/|\/|#|data:)/i.test(url)) return url;
    const [pathPart, suffix = ''] = url.split(/(?=[?#])/);
    const decoded = decodeURIComponent(pathPart);
    const target = path.posix.normalize(path.posix.join(fileDir, decoded));
    if (fs.existsSync(path.join(localeDir, target))) return url;
    if (!fs.existsSync(path.join(englishDir, target))) {
      warn(`${locale}/${rel}: missing asset ${url}`);
      return url;
    }
    // content/docs/<locale>/<fileDir> -> content/docs/en/<target>
    const fromDir = path.posix.join(locale, fileDir);
    const toFile = path.posix.join(DEFAULT_LOCALE, target);
    return encodeURI(path.posix.relative(fromDir, toFile)) + suffix;
  };

  const fixLink = (url) => {
    if (!url || /^(?:[a-z]+:|\/\/|\/|#)/i.test(url)) return url;
    const [pathPart, suffix = ''] = url.split(/(?=[?#])/);
    if (MARKDOWN.test(pathPart)) {
      // Fumadocs resolves a link to a file only when it starts with ./ or ../
      const relative = /^\.\.?\//.test(pathPart) ? pathPart : `./${pathPart}`;
      return relative.replace(MARKDOWN, '.mdx') + suffix;
    }
    if (/\.(png|jpe?g|webp|gif|svg|mp4|webm)$/i.test(pathPart)) return fixAsset(url);
    return url;
  };

  for (let i = 0; i < lines.length; i++) {
    let line = lines[i];

    const fenceMatch = /^(\s*)(`{3,}|~{3,})(.*)$/.exec(line);
    if (fenceMatch) {
      const [, indent, marker, info] = fenceMatch;
      if (!fence) {
        fence = marker;
        const lang = info.trim().split(/\s+/)[0];
        if (LANGUAGE_ALIASES[lang]) {
          line = `${indent}${marker}${info.replace(lang, LANGUAGE_ALIASES[lang])}`;
        }
      } else if (marker.startsWith(fence[0]) && marker.length >= fence.length && !info.trim()) {
        fence = null;
      }
      out.push(line);
      continue;
    }
    if (fence) {
      out.push(line);
      continue;
    }

    // The page title: Fumadocs renders the frontmatter title instead.
    if (!droppedTitle && /^# /.test(line)) {
      const heading = line.slice(2).trim();
      droppedTitle = true;
      if (heading !== title) warn(`${locale}/${rel}: H1 "${heading}" differs from title "${title}"`);
      if (lines[i + 1] === '') i++;
      continue;
    }

    // Admonitions.
    const open = /^(\s*):::([a-z]+)(?:\[(.*)\]|\s+(.+))?\s*$/.exec(line);
    if (open && CALLOUT_TYPES[open[2]]) {
      const [, indent, kind, bracketTitle, spaceTitle] = open;
      const calloutTitle = bracketTitle ?? spaceTitle;
      const attrs = [`type="${CALLOUT_TYPES[kind]}"`];
      if (calloutTitle) attrs.push(`title=${JSON.stringify(calloutTitle)}`);
      out.push(`${indent}<Callout ${attrs.join(' ')}>`);
      if (lines[i + 1]?.trim()) out.push('');
      calloutStack.push(indent);
      continue;
    }
    if (/^\s*:::\s*$/.test(line) && calloutStack.length) {
      const indent = calloutStack.pop();
      if (out[out.length - 1] !== '') out.push('');
      out.push(`${indent}</Callout>`);
      continue;
    }

    // Heading ids: `## Title {/* #id */}` -> `## Title [#id]`.
    line = line.replace(/^(#{1,6} .*?)\s*\{\/\*\s*#([\w-]+)\s*\*\/\}\s*$/, '$1 [#$2]');
    // HTML comments are not valid MDX.
    line = line.replace(/<!--([\s\S]*?)-->/g, (_, text) => `{/*${text}*/}`);

    // Markdown links and images (outside inline code).
    line = line
      .split(/(`[^`]*`)/)
      .map((part, index) => {
        if (index % 2 === 1) return part;
        return part
          .replace(/(!?\[[^\]]*\]\()([^)\s]+)((?:\s+"[^"]*")?\))/g, (_, a, url, b) => `${a}${fixLink(url)}${b}`)
          .replace(/(<(?:video|source|img|audio)\b[^>]*?\bsrc=")([^"]+)(")/g, (_, a, url, b) => `${a}${fixAsset(url)}${b}`);
      })
      .join('');

    out.push(line);
  }

  if (calloutStack.length) warn(`${locale}/${rel}: unclosed admonition`);
  return out.join('\n').replace(/^\n+/, '');
}

function writeFile(file, content) {
  fs.mkdirSync(path.dirname(file), { recursive: true });
  fs.writeFileSync(file, content);
}

function stringifyFrontmatter(data) {
  const lines = ['---'];
  for (const [key, value] of Object.entries(data)) {
    if (value === undefined) continue;
    lines.push(`${key}: ${JSON.stringify(value)}`);
  }
  lines.push('---', '');
  return lines.join('\n');
}

/** Reads every folder's category and every page's position from the English tree. */
function readStructure(englishDir) {
  const folders = new Map(); // folder rel path ('' for root) -> { category, children }
  const ensure = (dir) => {
    if (!folders.has(dir)) folders.set(dir, { category: undefined, items: new Map() });
    return folders.get(dir);
  };
  ensure('');

  for (const rel of walkFiles(englishDir)) {
    const dir = path.posix.dirname(rel) === '.' ? '' : path.posix.dirname(rel);
    const name = path.posix.basename(rel);
    if (name === '_category_.json') {
      ensure(dir).category = readJson(path.join(englishDir, rel));
      continue;
    }
    if (!MARKDOWN.test(name)) continue;
    // Register the parent folders, so the tree knows about folders that only hold folders.
    let current = dir;
    while (current) {
      const parent = path.posix.dirname(current) === '.' ? '' : path.posix.dirname(current);
      ensure(parent).items.set(path.posix.basename(current), { kind: 'folder' });
      ensure(current);
      current = parent;
    }
    const slug = name.replace(MARKDOWN, '');
    if (slug === 'index') continue;
    const { data } = matter(fs.readFileSync(path.join(englishDir, rel), 'utf8'));
    ensure(dir).items.set(slug, { kind: 'page', position: data.sidebar_position });
  }

  for (const [dir, folder] of folders) {
    for (const [name, item] of folder.items) {
      if (item.kind === 'folder') {
        item.position = folders.get(path.posix.join(dir, name))?.category?.position;
      }
    }
  }
  return folders;
}

function orderedPages(folder) {
  return [...folder.items.entries()]
    .sort(([aName, a], [bName, b]) => {
      const ap = a.position ?? Number.POSITIVE_INFINITY;
      const bp = b.position ?? Number.POSITIVE_INFINITY;
      if (ap !== bp) return ap - bp;
      return aName.localeCompare(bName);
    })
    .map(([name]) => name);
}

function migrate() {
  const dirs = sourceDirs();
  const englishDir = dirs[DEFAULT_LOCALE];
  if (!fs.existsSync(englishDir)) throw new Error(`Missing ${englishDir}`);
  const structure = readStructure(englishDir);

  fs.rmSync(outRoot, { recursive: true, force: true });
  const stats = {};

  for (const [locale, localeDir] of Object.entries(dirs)) {
    const localeOut = path.join(outRoot, locale);
    const { labels, descriptions } = categoryTranslations(locale);
    let pages = 0;

    for (const rel of walkFiles(localeDir)) {
      const name = path.posix.basename(rel);
      if (name === '_category_.json') continue;
      const source = path.join(localeDir, rel);

      if (!MARKDOWN.test(name)) {
        writeFile(path.join(localeOut, rel), fs.readFileSync(source));
        continue;
      }

      const { data, content } = matter(fs.readFileSync(source, 'utf8'));
      const isHome = rel === 'index.mdx' || rel === 'index.md';
      if (isHome) {
        // The home page is rendered by app/[lang]/[[...slug]]/page.tsx from the page tree.
        writeFile(
          path.join(localeOut, 'index.mdx'),
          stringifyFrontmatter({ title: data.title, description: data.description }) + '<HomePage />\n',
        );
        pages++;
        continue;
      }

      const firstHeading = /^# (.+)$/m.exec(content)?.[1]?.trim();
      const title = data.title ?? firstHeading;
      if (!title) warn(`${locale}/${rel}: no title`);
      const body = convertBody(content, { locale, rel, title, localeDir, englishDir });
      writeFile(
        path.join(localeOut, toMdx(rel)),
        stringifyFrontmatter({ title, description: data.description }) + '\n' + body.trimEnd() + '\n',
      );
      pages++;
    }

    // meta.json and generated category indexes.
    for (const [dir, folder] of structure) {
      const category = folder.category;
      const label = category ? (labels.get(category.label) ?? category.label) : undefined;
      const meta = {};
      if (label) meta.title = label;
      // The home page (root index) is reached from the navbar title, so the sidebar leaves it out.
      meta.pages = orderedPages(folder);
      const isDefault = locale === DEFAULT_LOCALE;
      // Untranslated folders of a partial locale only need a meta.json when the label is translated.
      if (isDefault || dir === '' || (category && labels.has(category.label)) || fs.existsSync(path.join(localeDir, dir))) {
        writeFile(path.join(localeOut, dir, 'meta.json'), JSON.stringify(meta, null, 2) + '\n');
      }

      if (category?.link?.type === 'generated-index') {
        const expectedSlug = `/${dir}`;
        if (category.link.slug && category.link.slug !== expectedSlug) {
          warn(`${dir}: generated index slug ${category.link.slug} differs from ${expectedSlug}`);
        }
        const description = descriptions.get(category.label) ?? (isDefault ? category.link.description : undefined);
        if (isDefault || labels.has(category.label)) {
          writeFile(
            path.join(localeOut, dir, 'index.mdx'),
            stringifyFrontmatter({ title: label, description }) + '<CategoryIndex />\n',
          );
        }
      }
    }
    stats[locale] = pages;
  }

  console.log('Converted pages:', stats);
  if (warnings.length) {
    console.log(`\n${warnings.length} warnings:`);
    for (const w of warnings) console.log(`- ${w}`);
  }
}

migrate();
