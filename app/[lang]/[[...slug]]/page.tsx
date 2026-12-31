import path from 'node:path';
import type { Metadata } from 'next';
import { notFound } from 'next/navigation';
import { DocsBody, DocsDescription, DocsPage, DocsTitle, EditOnGitHub } from 'fumadocs-ui/layouts/docs/page';
import { createRelativeLink } from 'fumadocs-ui/mdx';
import { getMDXComponents } from '@/components/mdx';
import { CategoryIndex } from '@/components/category-index';
import { EffectGallery } from '@/components/effect-gallery';
import { EffectPreview } from '@/components/effect-preview';
import { HomePage } from '@/components/home-page';
import { getLanguageAlternates, isTranslated, source } from '@/lib/source';
import { i18n } from '@/lib/i18n';
import { gitConfig } from '@/lib/shared';
import { getOpenGraph } from '@/lib/social-card';

type Props = PageProps<'/[lang]/[[...slug]]'>;

function editUrl(absolutePath: string | undefined): string | undefined {
  if (!absolutePath) return undefined;
  const file = path.relative(process.cwd(), absolutePath).split(path.sep).join('/');
  return `https://github.com/${gitConfig.user}/${gitConfig.repo}/edit/${gitConfig.branch}/${file}`;
}

export default async function Page(props: Props) {
  const { lang, slug } = await props.params;
  const page = source.getPage(slug, lang);
  if (!page) notFound();

  const { body: MDX, toc } = await page.data.load();
  const components = getMDXComponents({
    // Resolves links written as relative file paths (`../get-started/install.mdx`).
    a: createRelativeLink(source, page),
    HomePage: () => <HomePage lang={lang} />,
    CategoryIndex: () => <CategoryIndex lang={lang} url={page.url} />,
    EffectGallery: ({ effects }: { effects: string }) => <EffectGallery lang={lang} url={page.url} effects={effects} />,
    EffectPreview: () => <EffectPreview lang={lang} slug={page.slugs.at(-1) ?? ''} />,
  });

  if (page.slugs.length === 0) {
    return (
      <DocsPage full tableOfContent={{ enabled: false }} tableOfContentPopover={{ enabled: false }} breadcrumb={{ enabled: false }} footer={{ enabled: false }}>
        <MDX components={components} />
      </DocsPage>
    );
  }

  const githubUrl = editUrl(page.absolutePath);
  return (
    <DocsPage toc={toc} full={page.data.full}>
      <DocsTitle>{page.data.title}</DocsTitle>
      <DocsDescription>{page.data.description}</DocsDescription>
      <DocsBody>
        <MDX components={components} />
      </DocsBody>
      {githubUrl ? <EditOnGitHub href={githubUrl} /> : null}
    </DocsPage>
  );
}

export function generateStaticParams() {
  return source.generateParams();
}

export async function generateMetadata(props: Props): Promise<Metadata> {
  const { lang, slug } = await props.params;
  const page = source.getPage(slug, lang);
  if (!page) notFound();

  const languages = getLanguageAlternates(page.slugs);

  return {
    title: page.slugs.length === 0 ? { absolute: page.data.title } : page.data.title,
    description: page.data.description,
    alternates: {
      canonical: isTranslated(page) ? page.url : languages[i18n.defaultLanguage],
      languages,
    },
    openGraph: await getOpenGraph(page),
  };
}
