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
/** Where each kind of reader starts. */
const ENTRY_PAGES = {
  beginner: ['get-started', 'first-video'],
  reference: ['reference'],
  extensions: ['extensions'],
};

/** What Beutl is, and the text of the entries. */
type Welcome = { intro: string } & Record<keyof typeof ENTRY_PAGES, { title: string; description: string }>;

type Copy = {
  title: string;
  version: (label: string) => string;
  /** Heading for pages that sit at the sidebar's root rather than in a folder. */
  otherPages: string;
  pageCount: (count: number) => string;
  welcome: Welcome;
};

type Templates = {
  title: string;
  /** "{label}" stands for the version label. */
  version: string;
  otherPages: string;
  /** One "{count}" template per plural category the language uses. */
  pageCount: Partial<Record<Intl.LDMLPluralRule, string>> & { other: string };
  welcome: Welcome;
};

function fromTemplates(locale: string, templates: Templates): Copy {
  const plural = new Intl.PluralRules(locale);
  return {
    title: templates.title,
    version: (label) => templates.version.replace('{label}', label),
    otherPages: templates.otherPages,
    pageCount: (count) =>
      (templates.pageCount[plural.select(count)] ?? templates.pageCount.other).replace('{count}', String(count)),
    welcome: templates.welcome,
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
      beginner: {
        title: 'New to Beutl',
        description: 'Make a five-second video, from a new project to an exported file.',
      },
      reference: {
        title: 'Look something up',
        description: 'Find out what each effect, object, and tab does and how to use it.',
      },
      extensions: {
        title: 'Build an extension',
        description: 'Add your own effects and tools with C#.',
      },
    },
  },
  ja: {
    title: 'Beutl ドキュメント',
    version: (label) => `バージョン ${label}`,
    otherPages: 'その他のページ',
    pageCount: (count) => `${count} ページ`,
    welcome: {
      intro: 'Beutl は、Windows・macOS・Linux で使える、無料でオープンソースの動画編集ソフトです。',
      beginner: {
        title: '初めて使う',
        description: 'プロジェクトの作成から書き出しまで進め、5 秒の動画を完成させます。',
      },
      reference: {
        title: '機能を調べる',
        description: 'エフェクト、オブジェクト、タブの役割と使い方を調べます。',
      },
      extensions: {
        title: '拡張機能を作る',
        description: 'C# で独自のエフェクトやツールを追加します。',
      },
    },
  },
  'zh-CN': fromTemplates('zh-CN', {
    title: 'Beutl 文档',
    version: '版本 {label}',
    otherPages: '其他页面',
    pageCount: { other: '{count} 个页面' },
    welcome: {
      intro: 'Beutl 是一款适用于 Windows、macOS 和 Linux 的免费开源视频编辑器。',
      beginner: {
        title: '初次使用 Beutl',
        description: '从新建项目到导出文件，制作一个 5 秒的视频。',
      },
      reference: {
        title: '查找功能说明',
        description: '了解每个效果、对象和选项卡的作用及使用方法。',
      },
      extensions: {
        title: '开发扩展',
        description: '用 C# 添加您自己的效果和工具。',
      },
    },
  }),
  ko: fromTemplates('ko', {
    title: 'Beutl 문서',
    version: '버전 {label}',
    otherPages: '그 밖의 페이지',
    pageCount: { other: '{count}개 페이지' },
    welcome: {
      intro: 'Beutl은 Windows, macOS, Linux에서 사용할 수 있는 무료 오픈 소스 동영상 편집기입니다.',
      beginner: {
        title: 'Beutl이 처음이라면',
        description: '새 프로젝트를 만드는 것부터 파일로 내보내는 것까지, 5초짜리 동영상을 만들어 보세요.',
      },
      reference: {
        title: '기능 찾아보기',
        description: '각 효과, 오브젝트, 탭의 기능과 사용법을 확인하세요.',
      },
      extensions: {
        title: '확장 기능 만들기',
        description: 'C#으로 나만의 효과와 도구를 추가하세요.',
      },
    },
  }),
  es: fromTemplates('es', {
    title: 'Documentación de Beutl',
    version: 'Versión {label}',
    otherPages: 'Otras páginas',
    pageCount: { one: '{count} página', many: '{count} de páginas', other: '{count} páginas' },
    welcome: {
      intro: 'Beutl es un editor de video gratuito y de código abierto para Windows, macOS y Linux.',
      beginner: {
        title: 'Empezar con Beutl',
        description: 'Haz un video de cinco segundos, desde un proyecto nuevo hasta un archivo exportado.',
      },
      reference: {
        title: 'Consultar la referencia',
        description: 'Descubre qué hace cada efecto, objeto y pestaña y cómo se usa.',
      },
      extensions: {
        title: 'Crear una extensión',
        description: 'Agrega tus propios efectos y herramientas con C#.',
      },
    },
  }),
  de: fromTemplates('de', {
    title: 'Beutl-Dokumentation',
    version: 'Version {label}',
    otherPages: 'Weitere Seiten',
    pageCount: { one: '{count} Seite', other: '{count} Seiten' },
    welcome: {
      intro: 'Beutl ist ein kostenloser Open-Source-Videoeditor für Windows, macOS und Linux.',
      beginner: {
        title: 'Neu bei Beutl',
        description: 'Erstellen Sie ein fünf Sekunden langes Video, vom neuen Projekt bis zur exportierten Datei.',
      },
      reference: {
        title: 'Etwas nachschlagen',
        description: 'Finden Sie heraus, was jeder Effekt, jedes Objekt und jeder Tab macht und wie Sie damit arbeiten.',
      },
      extensions: {
        title: 'Eine Erweiterung entwickeln',
        description: 'Fügen Sie mit C# eigene Effekte und Werkzeuge hinzu.',
      },
    },
  }),
  fr: fromTemplates('fr', {
    title: 'Documentation de Beutl',
    version: 'Version {label}',
    otherPages: 'Autres pages',
    pageCount: { one: '{count} page', many: '{count} de pages', other: '{count} pages' },
    welcome: {
      intro: 'Beutl est un éditeur vidéo gratuit et open source pour Windows, macOS et Linux.',
      beginner: {
        title: 'Débuter avec Beutl',
        description: 'Réalisez une vidéo de cinq secondes, du nouveau projet au fichier exporté.',
      },
      reference: {
        title: 'Chercher une information',
        description: 'Découvrez à quoi sert chaque effet, objet et onglet, et comment l\'utiliser.',
      },
      extensions: {
        title: 'Créer une extension',
        description: 'Ajoutez vos propres effets et outils en C#.',
      },
    },
  }),
  it: fromTemplates('it', {
    title: 'Documentazione di Beutl',
    version: 'Versione {label}',
    otherPages: 'Altre pagine',
    pageCount: { one: '{count} pagina', many: '{count} di pagine', other: '{count} pagine' },
    welcome: {
      intro: 'Beutl è un editor video gratuito e open source per Windows, macOS e Linux.',
      beginner: {
        title: 'Iniziare con Beutl',
        description: 'Crea un video di cinque secondi, da un nuovo progetto a un file esportato.',
      },
      reference: {
        title: 'Consultare il riferimento',
        description: 'Scopri che cosa fa ogni effetto, oggetto e scheda e come si usa.',
      },
      extensions: {
        title: 'Creare un\'estensione',
        description: 'Aggiungi i tuoi effetti e strumenti con C#.',
      },
    },
  }),
  pl: fromTemplates('pl', {
    title: 'Dokumentacja Beutl',
    version: 'Wersja {label}',
    otherPages: 'Inne strony',
    pageCount: { one: '{count} strona', few: '{count} strony', many: '{count} stron', other: '{count} strony' },
    welcome: {
      intro: 'Beutl to darmowy edytor wideo o otwartym kodzie źródłowym dla systemów Windows, macOS i Linux.',
      beginner: {
        title: 'Zaczynasz pracę z Beutl',
        description: 'Utwórz pięciosekundowy film: od nowego projektu do wyeksportowanego pliku.',
      },
      reference: {
        title: 'Znajdź potrzebną informację',
        description: 'Sprawdź, do czego służy każdy efekt, obiekt i karta oraz jak ich używać.',
      },
      extensions: {
        title: 'Utwórz rozszerzenie',
        description: 'Dodaj własne efekty i narzędzia w języku C#.',
      },
    },
  }),
  'pt-BR': fromTemplates('pt-BR', {
    title: 'Documentação do Beutl',
    version: 'Versão {label}',
    otherPages: 'Outras páginas',
    pageCount: { one: '{count} página', many: '{count} páginas', other: '{count} páginas' },
    welcome: {
      intro: 'O Beutl é um editor de vídeo gratuito e de código aberto para Windows, macOS e Linux.',
      beginner: {
        title: 'Começar com o Beutl',
        description: 'Faça um vídeo de cinco segundos, do projeto novo ao arquivo exportado.',
      },
      reference: {
        title: 'Consultar a referência',
        description: 'Descubra o que cada efeito, objeto e aba faz e como usá-los.',
      },
      extensions: {
        title: 'Criar uma extensão',
        description: 'Adicione os seus próprios efeitos e ferramentas com C#.',
      },
    },
  }),
  ru: fromTemplates('ru', {
    title: 'Документация Beutl',
    version: 'Версия {label}',
    otherPages: 'Другие страницы',
    pageCount: { one: '{count} страница', few: '{count} страницы', many: '{count} страниц', other: '{count} страницы' },
    welcome: {
      intro: 'Beutl — бесплатный видеоредактор с открытым исходным кодом для Windows, macOS и Linux.',
      beginner: {
        title: 'Впервые в Beutl',
        description: 'Сделайте пятисекундное видео: от нового проекта до экспортированного файла.',
      },
      reference: {
        title: 'Найти нужное',
        description: 'Узнайте, что делает каждый эффект, объект и вкладка и как ими пользоваться.',
      },
      extensions: {
        title: 'Создать расширение',
        description: 'Добавьте собственные эффекты и инструменты на C#.',
      },
    },
  }),
  tr: fromTemplates('tr', {
    title: 'Beutl Dokümantasyonu',
    version: 'Sürüm {label}',
    otherPages: 'Diğer sayfalar',
    pageCount: { one: '{count} sayfa', other: '{count} sayfa' },
    welcome: {
      intro: 'Beutl; Windows, macOS ve Linux için ücretsiz ve açık kaynaklı bir video düzenleyicisidir.',
      beginner: {
        title: 'Beutl\'da yeniyseniz',
        description: 'Yeni bir projeden dışa aktarılmış dosyaya kadar ilerleyerek beş saniyelik bir video yapın.',
      },
      reference: {
        title: 'Aradığınızı bulun',
        description: 'Her efektin, nesnenin ve sekmenin ne yaptığını ve nasıl kullanıldığını öğrenin.',
      },
      extensions: {
        title: 'Eklenti geliştirin',
        description: 'C# ile kendi efektlerinizi ve araçlarınızı ekleyin.',
      },
    },
  }),
  vi: fromTemplates('vi', {
    title: 'Tài liệu Beutl',
    version: 'Phiên bản {label}',
    otherPages: 'Các trang khác',
    pageCount: { other: '{count} trang' },
    welcome: {
      intro: 'Beutl là trình chỉnh sửa video miễn phí, mã nguồn mở dành cho Windows, macOS và Linux.',
      beginner: {
        title: 'Mới dùng Beutl',
        description: 'Tạo một video dài năm giây, từ dự án mới đến tệp đã xuất.',
      },
      reference: {
        title: 'Tra cứu',
        description: 'Xem mỗi hiệu ứng, đối tượng và tab làm gì và cách sử dụng.',
      },
      extensions: {
        title: 'Tạo tiện ích mở rộng',
        description: 'Thêm hiệu ứng và công cụ của riêng bạn bằng C#.',
      },
    },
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

function Entries({ welcome, lang }: { welcome: Welcome; lang: string }) {
  const entries = Object.keys(ENTRY_PAGES) as (keyof typeof ENTRY_PAGES)[];
  return (
    <ul className="m-0 grid list-none gap-4 p-0 pb-12 @min-[760px]:grid-cols-3">
      {entries.map((entry) => {
        const page = source.getPage(ENTRY_PAGES[entry], lang);
        if (!page) return null;
        return (
          <li key={page.url}>
            <Link
              href={page.url}
              className="flex h-full flex-col gap-1.5 rounded-lg border bg-fd-card p-5 transition-colors hover:bg-fd-accent"
            >
              <span className="font-semibold">{welcome[entry].title}</span>
              <span className="text-sm text-fd-muted-foreground">{welcome[entry].description}</span>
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
        <p className="mt-4 text-fd-muted-foreground">{t.welcome.intro}</p>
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

      <Entries welcome={t.welcome} lang={lang} />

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
