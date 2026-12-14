import Link from 'next/link';
import type { ReactNode } from 'react';
import type { Folder } from 'fumadocs-core/page-tree';
import { source } from '@/lib/source';
import { links } from '@/lib/shared';
import { countPages, isNavNode, nodeHref, type NavNode } from '@/lib/page-tree';

/** The release line these docs describe. */
const VERSION_LABEL = '2.0.0-preview';
const INSTALL_PAGE = ['get-started', 'install'];
/** These sections are read in order, so their pages are numbered. */
const ORDERED_SECTIONS = new Set(['get-started']);

type Copy = {
  title: string;
  version: (label: string) => string;
  /** Heading for pages that sit at the sidebar's root rather than in a folder. */
  otherPages: string;
  pageCount: (count: number) => string;
};

type Templates = {
  title: string;
  /** "{label}" stands for the version label. */
  version: string;
  otherPages: string;
  /** One "{count}" template per plural category the language uses. */
  pageCount: Partial<Record<Intl.LDMLPluralRule, string>> & { other: string };
};

function fromTemplates(locale: string, templates: Templates): Copy {
  const plural = new Intl.PluralRules(locale);
  return {
    title: templates.title,
    version: (label) => templates.version.replace('{label}', label),
    otherPages: templates.otherPages,
    pageCount: (count) =>
      (templates.pageCount[plural.select(count)] ?? templates.pageCount.other).replace('{count}', String(count)),
  };
}

const COPY: Record<string, Copy> = {
  en: {
    title: 'Beutl Documentation',
    version: (label) => `Version ${label}`,
    otherPages: 'Other pages',
    pageCount: (count) => (count === 1 ? '1 page' : `${count} pages`),
  },
  ja: {
    title: 'Beutl ドキュメント',
    version: (label) => `バージョン ${label}`,
    otherPages: 'その他のページ',
    pageCount: (count) => `${count} ページ`,
  },
  'zh-CN': fromTemplates('zh-CN', {
    title: 'Beutl 文档',
    version: '版本 {label}',
    otherPages: '其他页面',
    pageCount: { other: '{count} 个页面' },
  }),
  ko: fromTemplates('ko', {
    title: 'Beutl 문서',
    version: '버전 {label}',
    otherPages: '그 밖의 페이지',
    pageCount: { other: '{count}개 페이지' },
  }),
  es: fromTemplates('es', {
    title: 'Documentación de Beutl',
    version: 'Versión {label}',
    otherPages: 'Otras páginas',
    pageCount: { one: '{count} página', many: '{count} de páginas', other: '{count} páginas' },
  }),
  de: fromTemplates('de', {
    title: 'Beutl-Dokumentation',
    version: 'Version {label}',
    otherPages: 'Weitere Seiten',
    pageCount: { one: '{count} Seite', other: '{count} Seiten' },
  }),
  fr: fromTemplates('fr', {
    title: 'Documentation de Beutl',
    version: 'Version {label}',
    otherPages: 'Autres pages',
    pageCount: { one: '{count} page', many: '{count} de pages', other: '{count} pages' },
  }),
  it: fromTemplates('it', {
    title: 'Documentazione di Beutl',
    version: 'Versione {label}',
    otherPages: 'Altre pagine',
    pageCount: { one: '{count} pagina', many: '{count} di pagine', other: '{count} pagine' },
  }),
  pl: fromTemplates('pl', {
    title: 'Dokumentacja Beutl',
    version: 'Wersja {label}',
    otherPages: 'Inne strony',
    pageCount: { one: '{count} strona', few: '{count} strony', many: '{count} stron', other: '{count} strony' },
  }),
  'pt-BR': fromTemplates('pt-BR', {
    title: 'Documentação do Beutl',
    version: 'Versão {label}',
    otherPages: 'Outras páginas',
    pageCount: { one: '{count} página', many: '{count} páginas', other: '{count} páginas' },
  }),
  ru: fromTemplates('ru', {
    title: 'Документация Beutl',
    version: 'Версия {label}',
    otherPages: 'Другие страницы',
    pageCount: { one: '{count} страница', few: '{count} страницы', many: '{count} страниц', other: '{count} страницы' },
  }),
  tr: fromTemplates('tr', {
    title: 'Beutl Dokümantasyonu',
    version: 'Sürüm {label}',
    otherPages: 'Diğer sayfalar',
    pageCount: { one: '{count} sayfa', other: '{count} sayfa' },
  }),
  vi: fromTemplates('vi', {
    title: 'Tài liệu Beutl',
    version: 'Phiên bản {label}',
    otherPages: 'Các trang khác',
    pageCount: { other: '{count} trang' },
  }),
};

function GithubIcon(): ReactNode {
  return (
    <svg
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      strokeWidth="2"
      strokeLinecap="round"
      strokeLinejoin="round"
      aria-hidden="true"
    >
      <path d="M15 22v-4a4.8 4.8 0 0 0-1-3.5c3 0 6-2 6-5.5.08-1.25-.27-2.48-1-3.5.28-1.15.28-2.35 0-3.5 0 0-1 0-3 1.5-2.64-.5-5.36-.5-8 0C6 2 5 2 5 2c-.3 1.15-.3 2.35 0 3.5A5.403 5.403 0 0 0 4 9c0 3.5 3 5.5 6 5.5-.39.49-.68 1.05-.85 1.65-.17.6-.22 1.23-.15 1.85v4" />
      <path d="M9 18c-4.51 2-5-2-5-2" />
    </svg>
  );
}

function Section({ title, items, ordered, t }: { title: ReactNode; items: NavNode[]; ordered: boolean; t: Copy }) {
  const List = ordered ? 'ol' : 'ul';

  return (
    <section className="break-inside-avoid border-t pt-5 pb-10">
      <h2 className="mb-3 text-lg font-semibold tracking-tight">{title}</h2>
      <List className="m-0 list-none rounded-lg border bg-fd-card p-2">
        {items.map((item, index) => {
          const href = nodeHref(item);
          if (!href) return null;
          return (
            <li key={item.$id ?? href}>
              <Link
                href={href}
                className="flex items-baseline gap-3 rounded-md px-3 py-2 text-sm transition-colors hover:bg-fd-accent hover:text-fd-accent-foreground"
              >
                {ordered ? (
                  <span className="shrink-0 text-xs text-fd-muted-foreground tabular-nums" aria-hidden="true">
                    {String(index + 1).padStart(2, '0')}
                  </span>
                ) : null}
                <span className="min-w-0 break-words">{item.name}</span>
                {item.type === 'folder' ? (
                  <span className="ms-auto shrink-0 text-xs text-fd-muted-foreground">
                    {t.pageCount(countPages(item))}
                  </span>
                ) : null}
              </Link>
            </li>
          );
        })}
      </List>
    </section>
  );
}

/** The docs home: a hero, then every section of the sidebar with its pages. */
export function HomePage({ lang }: { lang: string }) {
  const t = COPY[lang] ?? COPY.en;
  const tree = source.getPageTree(lang);
  const folders = tree.children.filter((node): node is Folder => node.type === 'folder');
  const rootPages = tree.children.filter((node): node is NavNode => node.type === 'page');
  const install = source.getPage(INSTALL_PAGE, lang);

  return (
    <div className="@container mx-auto w-full max-w-[1120px]">
      <header className="pt-[clamp(32px,6cqi,72px)] pb-[clamp(32px,5cqi,48px)]">
        <span className="text-xs font-medium text-fd-muted-foreground">{t.version(VERSION_LABEL)}</span>
        <h1 className="mt-4 text-[clamp(28px,4.6cqi,48px)] leading-tight font-semibold tracking-tight break-keep">
          {t.title}
        </h1>
        <div className="mt-6 flex flex-wrap gap-3">
          {install ? (
            <Link
              href={install.url}
              className="inline-flex items-center rounded-md bg-fd-primary px-4 py-2.5 text-sm font-medium text-fd-primary-foreground transition-colors hover:bg-fd-primary/90"
            >
              {install.data.title}
            </Link>
          ) : null}
          <a
            href={links.beutlGitHub}
            className="inline-flex items-center gap-2 rounded-md border px-4 py-2.5 text-sm font-medium transition-colors hover:bg-fd-accent [&_svg]:size-4"
          >
            <GithubIcon />
            GitHub
          </a>
        </div>
      </header>

      <div className="pb-12 @min-[760px]:columns-2 @min-[760px]:gap-12">
        {folders.map((folder) => {
          const key = folder.index?.url.split('/').pop();
          return (
            <Section
              key={folder.$id}
              title={folder.name}
              items={folder.children.filter(isNavNode)}
              ordered={key !== undefined && ORDERED_SECTIONS.has(key)}
              t={t}
            />
          );
        })}
        {rootPages.length > 0 ? <Section title={t.otherPages} items={rootPages} ordered={false} t={t} /> : null}
      </div>
    </div>
  );
}
