import { PHASE_DEVELOPMENT_SERVER } from 'next/constants.js';
import { createMDX } from 'fumadocs-mdx/next';

const withMDX = createMDX();

// Languages served with a prefix; keep in sync with lib/i18n.ts.
const PREFIXED_LANGUAGES = ['ja', 'zh-CN', 'ko', 'es', 'de', 'fr', 'it', 'pl', 'pt-BR', 'ru', 'tr', 'vi'];
const NOT_ENGLISH = [...PREFIXED_LANGUAGES, 'en', '_next', 'img', 'media', 'og', 'search-index']
  .map((segment) => segment.replace('-', '\\-'))
  .join('|');

/** @type {(phase: string) => import('next').NextConfig} */
export default function config(phase) {
  const dev = phase === PHASE_DEVELOPMENT_SERVER;

  return withMDX({
    // Served as static files by Cloudflare Workers (see wrangler.toml and scripts/postbuild.mjs).
    output: dev ? undefined : 'export',
    reactStrictMode: true,
    turbopack: {
      root: import.meta.dirname,
    },
    images: {
      unoptimized: true,
    },
    experimental: {
      // The root layout sits under app/[lang], so the 404 page needs its own document.
      globalNotFound: true,
    },
    // English is exported under /en and moved to / by scripts/postbuild.mjs. The dev server
    // serves the same URLs by rewriting them, since a static export cannot use rewrites.
    ...(dev && {
      async rewrites() {
        return [
          { source: '/', destination: '/en' },
          { source: `/:path((?!(?:${NOT_ENGLISH})(?:/|$)).*)`, destination: '/en/:path' },
        ];
      },
    }),
  });
}
