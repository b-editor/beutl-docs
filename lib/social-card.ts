import { createHash } from 'node:crypto';
import { readFile } from 'node:fs/promises';
import path from 'node:path';
import type { Metadata } from 'next';
import type { Node } from 'fumadocs-core/page-tree';
import { i18n } from './i18n';
import { isNavNode } from './page-tree';
import { siteUrl } from './shared';
import { isTranslated, source, type SourcePage } from './source';

/** Raise it when the look of the cards changes: social networks then fetch them again. */
const DESIGN_VERSION = 1;

export const SOCIAL_CARD_SIZE = { width: 1200, height: 630 } as const;

/** The preview of Beutl, on the card of the home page. A release renders it again (screenshots/). */
const HOME_PICTURE = 'reference/tool-tabs/_images/preview/controls.png';

export interface SocialCard {
  lang: string;
  /** The section of the page, above its title. */
  label?: string;
  title: string;
  text?: string;
  /** Absolute path of a PNG or a JPEG. */
  picture?: string;
}

// `og:locale` takes `ll_CC`, not a language tag.
const OG_LOCALES: Record<string, string> = {
  en: 'en_US',
  ja: 'ja_JP',
  'zh-CN': 'zh_CN',
  ko: 'ko_KR',
  es: 'es_ES',
  de: 'de_DE',
  fr: 'fr_FR',
  it: 'it_IT',
  pl: 'pl_PL',
  'pt-BR': 'pt_BR',
  ru: 'ru_RU',
  tr: 'tr_TR',
  vi: 'vi_VN',
};

/** The names of the folders that a page is in, from the outside in. */
function sectionsOf(nodes: Node[], url: string): string[] | undefined {
  for (const node of nodes) {
    if (!isNavNode(node)) continue;
    if (node.type === 'page') {
      if (node.url === url) return [];
      continue;
    }
    // The index page of a folder is the section itself.
    if (node.index?.url === url) return [];
    const inside = sectionsOf(node.children, url);
    if (inside) return typeof node.name === 'string' ? [node.name, ...inside] : inside;
  }
  return undefined;
}

/** The picture that shows best what a page is about: its first one, or the poster of its effect. */
async function pictureOf(page: SourcePage): Promise<string | undefined> {
  if (!page.absolutePath) return undefined;
  if (page.slugs.length === 0) {
    const own = path.resolve('content/docs', page.locale ?? i18n.defaultLanguage, HOME_PICTURE);
    return (await exists(own)) ? own : path.resolve('content/docs', i18n.defaultLanguage, HOME_PICTURE);
  }
  const text = (await readFile(page.absolutePath, 'utf8')).replace(/^(`{3,}|~{3,}).*?^\1/gms, '');
  if (/<EffectPreview\b/.test(text)) {
    return path.resolve('public/preview/posters', `${page.slugs.at(-1)}.png`);
  }
  const image = /!\[[^\]]*\]\((?!https?:)([^)\s]+\.(?:png|jpe?g))/i.exec(text)?.[1];
  return image && path.resolve(path.dirname(page.absolutePath), image);
}

const exists = (file: string) =>
  readFile(file).then(
    () => true,
    () => false,
  );

/** A page that its language has not translated is the English one, and so is its card. */
function cardPage(page: SourcePage): SourcePage {
  return isTranslated(page) ? page : (source.getPage(page.slugs, i18n.defaultLanguage) ?? page);
}

export async function getSocialCard(page: SourcePage): Promise<SocialCard> {
  const lang = page.locale ?? i18n.defaultLanguage;
  const sections = sectionsOf(source.getPageTree(lang).children, page.url) ?? [];
  const home = source.getPage([], lang)?.data.title;
  return {
    lang,
    label: page.slugs.length === 0 ? undefined : (sections.at(-1) ?? home),
    title: page.data.title,
    text: page.data.description,
    picture: await pictureOf(page),
  };
}

/** The path segments of a card under /og, for the pages that have one of their own. */
export function cardSegments(page: SourcePage): string[] {
  const slugs = page.slugs.length === 0 ? ['index'] : page.slugs;
  return [page.locale ?? i18n.defaultLanguage, ...slugs.slice(0, -1), `${slugs.at(-1)}.png`];
}

export function getCardPages(): SourcePage[] {
  return source.getPages().filter(isTranslated);
}

export function findCardPage(segments: string[]): SourcePage | undefined {
  return getCardPages().find((page) => cardSegments(page).join('/') === segments.join('/'));
}

export async function getOpenGraph(page: SourcePage): Promise<Metadata['openGraph']> {
  const shown = cardPage(page);
  const card = await getSocialCard(shown);
  // Social networks keep a picture for as long as its URL stays the same.
  const hash = createHash('sha256').update(
    JSON.stringify([DESIGN_VERSION, { ...card, picture: undefined }]),
  );
  if (card.picture) hash.update(await readFile(card.picture));
  const url = `/og/${cardSegments(shown).join('/')}?v=${hash.digest('hex').slice(0, 8)}`;
  return {
    type: page.slugs.length === 0 ? 'website' : 'article',
    siteName: source.getPage([], card.lang)?.data.title,
    locale: OG_LOCALES[card.lang],
    url: new URL(shown.url, siteUrl).href,
    title: card.title,
    description: card.text,
    images: [{ url, ...SOCIAL_CARD_SIZE, alt: card.title }],
  };
}
