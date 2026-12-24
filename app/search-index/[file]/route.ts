import { createSearchAPI } from 'fumadocs-core/search/server';
import { source } from '@/lib/source';
import { i18n } from '@/lib/i18n';

// One static search index per language (`/search-index/<lang>.json`), so a reader downloads only
// the index of the language they read. A language that translates only some pages gets the
// English pages it falls back to, the same pages its sidebar shows.
export const revalidate = false;
export const dynamicParams = false;

export function generateStaticParams() {
  return i18n.languages.map((lang) => ({ file: `${lang}.json` }));
}

export async function GET(_req: Request, { params }: RouteContext<'/search-index/[file]'>) {
  const { file } = await params;
  const lang = file.replace(/\.json$/, '');

  const api = createSearchAPI('advanced', {
    // The search dialog never sorts its results, and the data for sorting is over a third of the file.
    sort: { enabled: false },
    indexes: () =>
      Promise.all(
        source.getPages(lang).map(async (page) => ({
          id: page.url,
          title: page.data.title,
          description: page.data.description,
          url: page.url,
          structuredData: (await page.data.load()).structuredData,
        })),
      ),
  });
  return api.staticGET();
}
