'use client';
import SearchDialog from '@/components/search';
import { FrameworkProvider } from 'fumadocs-core/framework';
import { RootProvider } from 'fumadocs-ui/provider/base';
import Image from 'next/image';
import Link from 'next/link';
import { useParams, usePathname as useNextPathname, useRouter } from 'next/navigation';
import type { ComponentProps, ReactNode } from 'react';

type I18nProps = ComponentProps<typeof RootProvider>['i18n'];
type FrameworkProps = ComponentProps<typeof FrameworkProvider>;

// The same components fumadocs-core/framework/next passes; their Next.js types are wider than
// the framework's.
const NextLink = Link as unknown as FrameworkProps['Link'];
const NextImage = Image as unknown as FrameworkProps['Image'];

const DEFAULT_LANG_PREFIX = '/en';

/**
 * The pathname as the reader sees it. English pages are rendered at `/en/...` during the static
 * export and served at `/...` (scripts/postbuild.mjs), so without this the sidebar would mark a
 * different item active on the server than in the browser and fail hydration.
 */
function usePathname(): string {
  const pathname = useNextPathname();
  if (pathname === DEFAULT_LANG_PREFIX) return '/';
  if (pathname.startsWith(`${DEFAULT_LANG_PREFIX}/`)) return pathname.slice(DEFAULT_LANG_PREFIX.length);
  return pathname;
}

export function Provider({ i18n, children }: { i18n: I18nProps; children: ReactNode }) {
  return (
    <FrameworkProvider usePathname={usePathname} useRouter={useRouter} useParams={useParams} Link={NextLink} Image={NextImage}>
      <RootProvider
        i18n={i18n}
        search={{ SearchDialog }}
        // The site has always opened in the dark theme, like the Beutl editor.
        theme={{ defaultTheme: 'dark', enableSystem: false }}
      >
        {children}
      </RootProvider>
    </FrameworkProvider>
  );
}
