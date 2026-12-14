import { themes as prismThemes } from 'prism-react-renderer';
import { createRequire } from 'node:module';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import type { Config } from '@docusaurus/types';
import type * as Preset from '@docusaurus/preset-classic';
import remarkVideoAssets from './scripts/remark-video-assets.mjs';
import remarkLocaleFallback from './scripts/remark-locale-fallback.mjs';

const require = createRequire(import.meta.url);

const generatedRedirects: { from: string; to: string }[] = (() => {
  try {
    return JSON.parse(
      readFileSync(path.resolve('./redirects.generated.json'), 'utf8'),
    );
  } catch {
    return [];
  }
})();

const config: Config = {
  title: 'Beutl Documentation',
  tagline: 'Documentation for the Beutl video editor',
  favicon: 'img/favicon.ico',

  future: {
    v4: true,
  },

  url: 'https://docs.beutl.beditor.net',
  baseUrl: '/',

  organizationName: 'b-editor',
  projectName: 'beutl-docs',

  onBrokenLinks: 'throw',
  markdown: {
    hooks: {
      onBrokenMarkdownLinks: 'warn',
    },
  },

  i18n: {
    defaultLocale: 'en',
    // The same languages as Beutl's UI. Pages a locale has not translated are served in English.
    locales: ['en', 'ja', 'zh-CN', 'ko', 'es', 'de', 'fr', 'it', 'pl', 'pt-BR', 'ru', 'tr', 'vi'],
    localeConfigs: {
      'zh-CN': { label: '简体中文', htmlLang: 'zh-CN' },
      ko: { label: '한국어', htmlLang: 'ko' },
      'pt-BR': { label: 'Português (Brasil)', htmlLang: 'pt-BR' },
    },
  },

  presets: [
    [
      'classic',
      {
        docs: {
          routeBasePath: '/',
          sidebarPath: './sidebars.ts',
          editUrl: 'https://github.com/b-editor/beutl-docs/edit/main/',
          editLocalizedFiles: true,
          lastVersion: 'current',
          // The fallback runs first, so the video plugin sees the paths it rewrites.
          beforeDefaultRemarkPlugins: [remarkLocaleFallback, remarkVideoAssets],
          versions: {
            current: {
              label: '2.0.0-preview',
            },
            '1': {
              label: '1.x',
              path: '1',
            },
          },
        },
        blog: false,
        theme: {
          customCss: './src/css/custom.css',
        },
      } satisfies Preset.Options,
    ],
  ],

  plugins: [
    [
      require.resolve('@easyops-cn/docusaurus-search-local'),
      {
        hashed: true,
        // lunr has no Polish stemmer; Polish pages are indexed with the English one.
        language: ['en', 'ja', 'zh', 'ko', 'es', 'de', 'fr', 'it', 'pt', 'ru', 'tr', 'vi'],
        indexBlog: false,
        docsRouteBasePath: '/',
        highlightSearchTermsOnTargetPage: true,
      },
    ],
    [
      '@docusaurus/plugin-client-redirects',
      {
        redirects: generatedRedirects,
      },
    ],
  ],

  themeConfig: {
    colorMode: {
      defaultMode: 'dark',
      respectPrefersColorScheme: false,
    },
    navbar: {
      title: 'Beutl',
      logo: {
        alt: 'Beutl',
        src: 'img/logo.png',
        srcDark: 'img/logo-dark.png',
      },
      items: [
        {
          type: 'docsVersionDropdown',
          position: 'right',
        },
        {
          type: 'localeDropdown',
          position: 'right',
        },
        {
          href: 'https://github.com/b-editor/beutl',
          label: 'GitHub',
          position: 'right',
        },
      ],
    },
    footer: {
      style: 'dark',
      links: [
        {
          title: 'Project',
          items: [
            { label: 'Beutl', href: 'https://beutl.beditor.net' },
            { label: 'GitHub', href: 'https://github.com/b-editor/beutl' },
          ],
        },
        {
          title: 'Community',
          items: [
            { label: 'Discord', href: 'https://discord.gg/Bm3pnVc928' },
            { label: 'X', href: 'https://x.com/yuto_daisensei' },
          ],
        },
        {
          title: 'Docs',
          items: [
            { label: 'Edit on GitHub', href: 'https://github.com/b-editor/beutl-docs' },
          ],
        },
      ],
      copyright: `Copyright © ${new Date().getFullYear()} b-editor.`,
    },
    prism: {
      theme: prismThemes.github,
      darkTheme: prismThemes.dracula,
      additionalLanguages: ['csharp', 'bash', 'json', 'yaml', 'powershell'],
    },
  } satisfies Preset.ThemeConfig,
};

export default config;
