import Link from 'next/link';
import { source } from '@/lib/source';

type Props = {
  lang: string;
  /** URL of the index page that shows the gallery. The effects are pages below it. */
  url: string;
  /** Slugs of the effects, separated by spaces. */
  effects: string;
};

/** Filter effects as the stills their previews start from, each linked to the page of the effect. */
export function EffectGallery({ lang, url, effects }: Props) {
  const pages = source.getPages(lang).filter((page) => page.url.startsWith(`${url}/`));

  return (
    <ul className="not-prose my-4 grid list-none grid-cols-2 gap-3 p-0 sm:grid-cols-3 xl:grid-cols-4">
      {effects.split(' ').map((slug) => {
        const page = pages.find((candidate) => candidate.slugs.at(-1) === slug);
        if (!page) throw new Error(`${url} has no page of the effect ${slug}.`);
        return (
          <li key={slug}>
            <Link
              href={page.url}
              prefetch={false}
              className="block overflow-hidden rounded-lg border bg-fd-card text-sm font-medium transition-colors hover:bg-fd-accent hover:text-fd-accent-foreground"
            >
              {/* The title names the link, so the picture has no text of its own. */}
              {/* eslint-disable-next-line @next/next/no-img-element */}
              <img src={`/preview/posters/${slug}.png`} alt="" width={480} height={270} loading="lazy" className="w-full" />
              <span className="block px-3 py-2">{page.data.title}</span>
            </Link>
          </li>
        );
      })}
    </ul>
  );
}
