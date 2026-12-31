import { loader } from 'fumadocs-core/source';
import { defineDocs } from 'fumadocs-mdx/macro';
import { metaSchema, pageSchema } from 'fumadocs-core/source/schema';
import { i18n } from './i18n';

const docs = defineDocs({
  dir: 'content/docs',
  docs: {
    schema: pageSchema,
  },
  meta: {
    schema: metaSchema,
  },
});

// See https://fumadocs.dev/docs/headless/source-api for more info
export const source = loader({
  baseUrl: '/',
  source: docs.toFumadocsSource(),
  i18n,
});

export type SourcePage = NonNullable<ReturnType<typeof source.getPage>>;

/**
 * Whether a page is written in the language of its URL. A language that has not translated a page
 * serves the English file under its own URL, and search engines should not take that for a
 * translation.
 */
export function isTranslated(page: SourcePage): boolean {
  if (page.locale === i18n.defaultLanguage) return true;
  return page.absolutePath !== source.getPage(page.slugs, i18n.defaultLanguage)?.absolutePath;
}

/** `hreflang` values of a page: its URL in every language that has translated it. */
export function getLanguageAlternates(slugs: string[]): Record<string, string> {
  const urls: Record<string, string> = {};
  for (const language of i18n.languages) {
    const page = source.getPage(slugs, language);
    if (page && isTranslated(page)) urls[language] = page.url;
  }
  // The version for readers of any other language.
  if (urls[i18n.defaultLanguage]) urls['x-default'] = urls[i18n.defaultLanguage];
  return urls;
}
