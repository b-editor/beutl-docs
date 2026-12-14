import { defineI18n } from 'fumadocs-core/i18n';

// The same languages as Beutl's UI. Pages a language has not translated are served in English.
export const i18n = defineI18n({
  defaultLanguage: 'en',
  languages: ['en', 'ja', 'zh-CN', 'ko', 'es', 'de', 'fr', 'it', 'pl', 'pt-BR', 'ru', 'tr', 'vi'],
  // English lives at `/`, the other languages at `/<lang>`.
  // scripts/postbuild.mjs moves the exported `out/en` to the root to match.
  hideLocale: 'default-locale',
  // content/docs/<lang>/...
  parser: 'dir',
});

export type Lang = (typeof i18n.languages)[number];
