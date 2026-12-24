import type { MetadataRoute } from 'next';
import { siteUrl } from '@/lib/shared';
import { getLanguageAlternates, isTranslated, source } from '@/lib/source';

// A static export only renders routes that are marked static.
export const dynamic = 'force-static';

const absolute = (url: string) => new URL(url, siteUrl).href;

// Pages served in English under another language's URL are left out: their canonical is the
// English page, and a sitemap lists canonical URLs.
export default function sitemap(): MetadataRoute.Sitemap {
  return source
    .getPages()
    .filter(isTranslated)
    .map((page) => ({
      url: absolute(page.url),
      alternates: {
        languages: Object.fromEntries(
          Object.entries(getLanguageAlternates(page.slugs)).map(([language, url]) => [language, absolute(url)]),
        ),
      },
    }));
}
