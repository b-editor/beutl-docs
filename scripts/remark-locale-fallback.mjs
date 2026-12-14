// Remark plugin for locales that translate only some pages. In such a locale build the site mixes
// translated pages from i18n/<locale>/docusaurus-plugin-content-docs/<version>/ with English pages
// from docs/ (or versioned_docs/<version>/), and Docusaurus resolves a relative link or asset only
// against the file's own directory. This plugin:
// - points an image or video a translated page shares with the English page at the English copy,
//   so a locale can translate a page without duplicating its media;
// - points a relative Markdown link at the page that this locale's build actually renders: the
//   translated file when there is one, the English file otherwise. Without it, links between
//   translated and untranslated pages stay unresolved and ship as broken URLs.
import path from 'node:path';
import fs from 'node:fs';

const MEDIA_TAGS = new Set(['img', 'video', 'audio', 'source', 'track']);
const SKIP_PROTOCOL = /^(?:[a-z]+:|\/\/|\/|#|data:|pathname:|@)/i;
const TRANSLATED_DOC =
  /^(.*)[\\/]i18n[\\/]([^\\/]+)[\\/]docusaurus-plugin-content-docs[\\/]([^\\/]+)[\\/](.*)$/;
const ENGLISH_DOC = /^(.*?)[\\/](?:docs|versioned_docs[\\/](version-[^\\/]+))[\\/](.*)$/;
const MARKDOWN = /\.mdx?$/i;

function walk(node, visitor) {
  if (!node || typeof node !== 'object') return;
  visitor(node);
  if (Array.isArray(node.children)) {
    for (const child of node.children) walk(child, visitor);
  }
}

const trim = (dir) => dir.replace(/[\\/]+$/, '');

function englishRoot(siteDir, version) {
  return version === 'current' ? path.join(siteDir, 'docs') : path.join(siteDir, 'versioned_docs', version);
}

function translatedRoot(siteDir, locale, version) {
  return path.join(siteDir, 'i18n', locale, 'docusaurus-plugin-content-docs', version);
}

// Where a docs directory sits: its site, version, the path below the version's root, and the
// locale when it is a translation.
export function locateDocDir(dir) {
  const translated = TRANSLATED_DOC.exec(dir + path.sep);
  if (translated) {
    const [, siteDir, locale, version, rest] = translated;
    return { siteDir, locale, version, rest: trim(rest) };
  }
  const english = ENGLISH_DOC.exec(dir + path.sep);
  if (english) {
    const [, siteDir, version = 'current', rest] = english;
    return { siteDir, locale: null, version, rest: trim(rest) };
  }
  return null;
}

// The directory holding the English counterpart of a translated doc's directory, or null when
// the file is not a translated doc.
export function defaultLocaleDir(sourceDir) {
  const where = locateDocDir(sourceDir);
  if (!where || !where.locale) return null;
  return path.join(englishRoot(where.siteDir, where.version), where.rest);
}

function splitUrl(url) {
  const [pathPart, suffix = ''] = url.split(/(?=[?#])/);
  return { pathPart: decodeURIComponent(pathPart), suffix };
}

function relativeUrl(fromDir, file, suffix) {
  const relative = path.relative(fromDir, file).split(path.sep).join('/');
  return encodeURI(relative.startsWith('.') ? relative : `./${relative}`) + suffix;
}

export function resolveFallback(sourceDir, url) {
  if (!url || SKIP_PROTOCOL.test(url)) return null;
  const { pathPart, suffix } = splitUrl(url);
  if (fs.existsSync(path.resolve(sourceDir, pathPart))) return null;

  const englishDir = defaultLocaleDir(sourceDir);
  if (!englishDir) return null;
  const english = path.resolve(englishDir, pathPart);
  if (!fs.existsSync(english)) return null;
  return relativeUrl(sourceDir, english, suffix);
}

// The URL a relative Markdown link should use in `locale`'s build, or null to leave it alone.
export function resolveLink(sourceDir, url, locale) {
  if (!locale || !url || SKIP_PROTOCOL.test(url)) return null;
  const { pathPart, suffix } = splitUrl(url);
  if (!MARKDOWN.test(pathPart)) return null;
  const where = locateDocDir(sourceDir);
  if (!where) return null;

  const target = path.normalize(path.join(where.rest, pathPart));
  if (target.startsWith('..')) return null;
  const translated = path.join(translatedRoot(where.siteDir, locale, where.version), target);
  const english = path.join(englishRoot(where.siteDir, where.version), target);
  const chosen = fs.existsSync(translated) ? translated : fs.existsSync(english) ? english : null;
  if (!chosen || chosen === path.resolve(sourceDir, pathPart)) return null;
  return relativeUrl(sourceDir, chosen, suffix);
}

export default function remarkLocaleFallback() {
  return (tree, vfile) => {
    const filePath = vfile?.path ?? vfile?.history?.[vfile.history.length - 1];
    if (!filePath) return;
    const sourceDir = path.dirname(filePath);
    const current = process.env.DOCUSAURUS_CURRENT_LOCALE;
    const locale = current && current !== 'en' ? current : null;
    const translated = Boolean(defaultLocaleDir(sourceDir));
    if (!translated && !locale) return;

    walk(tree, (node) => {
      if (node.type === 'link' || (node.type === 'definition' && MARKDOWN.test(node.url.split(/[?#]/)[0]))) {
        const link = resolveLink(sourceDir, node.url, locale);
        if (link) node.url = link;
        return;
      }
      if (!translated) return;
      if (node.type === 'image' || node.type === 'definition') {
        const fallback = resolveFallback(sourceDir, node.url);
        if (fallback) node.url = fallback;
        return;
      }
      if (node.type !== 'mdxJsxFlowElement' && node.type !== 'mdxJsxTextElement') return;
      if (!MEDIA_TAGS.has(node.name) || !Array.isArray(node.attributes)) return;
      for (const attr of node.attributes) {
        if (attr?.type !== 'mdxJsxAttribute' || attr.name !== 'src') continue;
        if (typeof attr.value !== 'string') continue;
        const fallback = resolveFallback(sourceDir, attr.value);
        if (fallback) attr.value = fallback;
      }
    });
  };
}
