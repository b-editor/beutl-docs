import Link from 'next/link';
import type { ReactNode } from 'react';
import type { Folder } from 'fumadocs-core/page-tree';
import { source } from '@/lib/source';
import { links } from '@/lib/shared';
import { countPages, groupNavNodes, nodeHref, type NavGroup, type NavNode } from '@/lib/page-tree';

/** The release line these docs describe. */
const VERSION_LABEL = '2.0.0-preview';
const INSTALL_PAGE = ['get-started', 'install'];
/** These sections are read in order, so the pages before their first separator are numbered. */
const ORDERED_SECTIONS = new Set(['get-started']);

type Copy = {
  title: string;
  version: (label: string) => string;
  /** Heading for pages that sit at the sidebar's root rather than in a folder. */
  otherPages: string;
  pageCount: (count: number) => string;
  /** What Beutl is, and where each kind of reader starts. Languages without it show only the page list. */
  welcome?: { intro: string; entries: Entry[] };
};

type Entry = { slugs: string[]; title: string; description: string };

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
    welcome: {
      intro: 'Beutl is a free and open source video editor for Windows, macOS, and Linux.',
      entries: [
        {
          slugs: ['get-started', 'first-video'],
          title: 'New to Beutl',
          description: 'Make a five-second video, from a new project to an exported file.',
        },
        {
          slugs: ['reference'],
          title: 'Look something up',
          description: 'Find out what each effect, object, and tab does and how to use it.',
        },
        {
          slugs: ['extensions'],
          title: 'Build an extension',
          description: 'Add your own effects and tools with C#.',
        },
      ],
    },
  },
  ja: {
    title: 'Beutl ドキュメント',
    version: (label) => `バージョン ${label}`,
    otherPages: 'その他のページ',
    pageCount: (count) => `${count} ページ`,
    welcome: {
      intro: 'Beutl は、Windows・macOS・Linux で使える、無料でオープンソースの動画編集ソフトです。',
      entries: [
        {
          slugs: ['get-started', 'first-video'],
          title: '初めて使う',
          description: 'プロジェクトの作成から書き出しまで進め、5 秒の動画を完成させます。',
        },
        {
          slugs: ['reference'],
          title: '機能を調べる',
          description: 'エフェクト、オブジェクト、タブの役割と使い方を調べます。',
        },
        {
          slugs: ['extensions'],
          title: '拡張機能を作る',
          description: 'C# で独自のエフェクトやツールを追加します。',
        },
      ],
    },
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

function Entries({ entries, lang }: { entries: Entry[]; lang: string }) {
  return (
    <ul className="m-0 grid list-none gap-4 p-0 pb-12 @min-[760px]:grid-cols-3">
      {entries.map((entry) => {
        const page = source.getPage(entry.slugs, lang);
        if (!page) return null;
        return (
          <li key={page.url}>
            <Link
              href={page.url}
              className="flex h-full flex-col gap-1.5 rounded-lg border bg-fd-card p-5 transition-colors hover:bg-fd-accent"
            >
              <span className="font-semibold">{entry.title}</span>
              <span className="text-sm text-fd-muted-foreground">{entry.description}</span>
            </Link>
          </li>
        );
      })}
    </ul>
  );
}

function PageList({ items, ordered, t }: { items: NavNode[]; ordered: boolean; t: Copy }) {
  const List = ordered ? 'ol' : 'ul';

  return (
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
  );
}

function Section({ title, groups, ordered, t }: { title: ReactNode; groups: NavGroup[]; ordered: boolean; t: Copy }) {
  return (
    <section className="break-inside-avoid border-t pt-5 pb-10">
      <h2 className="mb-3 text-lg font-semibold tracking-tight">{title}</h2>
      {groups.map((group, index) => (
        <div key={index}>
          {group.title ? (
            <h3 className="mt-5 mb-2 text-sm font-medium text-fd-muted-foreground">{group.title}</h3>
          ) : null}
          <PageList items={group.items} ordered={ordered && !group.title} t={t} />
        </div>
      ))}
    </section>
  );
}

/** The docs home: a hero, where to start, then every section of the sidebar with its pages. */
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
        {t.welcome ? <p className="mt-4 text-fd-muted-foreground">{t.welcome.intro}</p> : null}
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

      {t.welcome ? <Entries entries={t.welcome.entries} lang={lang} /> : null}

      <div className="pb-12 @min-[760px]:columns-2 @min-[760px]:gap-12">
        {folders.map((folder) => {
          const key = folder.index?.url.split('/').pop();
          return (
            <Section
              key={folder.$id}
              title={folder.name}
              groups={groupNavNodes(folder.children)}
              ordered={key !== undefined && ORDERED_SECTIONS.has(key)}
              t={t}
            />
          );
        })}
        {rootPages.length > 0 ? <Section title={t.otherPages} groups={[{ items: rootPages }]} ordered={false} t={t} /> : null}
      </div>
    </div>
  );
}
