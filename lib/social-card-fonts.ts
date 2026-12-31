import { setTimeout as sleep } from 'node:timers/promises';
import { getCardPages, getSocialCard } from './social-card';

export interface CardFont {
  name: string;
  data: ArrayBuffer;
  weight: 400 | 700;
  style: 'normal';
}

/**
 * The languages whose letters Noto Sans JP does not have. The renderer would fill the gaps with a
 * regular weight, also in a bold title. Source Sans is what the Latin letters of Noto Sans JP come from.
 */
const FAMILIES: Record<string, string> = {
  ko: 'Noto Sans KR',
  pl: 'Source Sans 3',
  tr: 'Source Sans 3',
  'zh-CN': 'Noto Sans SC',
};

/** Google Fonts takes the letters in the URL, so many of them need several requests. */
const LETTERS_PER_FONT = 400;
const ATTEMPTS = 4;

async function get(url: string): Promise<ArrayBuffer> {
  for (let attempt = 1; ; attempt++) {
    try {
      const response = await fetch(url, { signal: AbortSignal.timeout(20_000) });
      // Read here, so that a connection lost in the middle is tried again too.
      if (response.ok) return await response.arrayBuffer();
      throw new Error(`${response.status} ${response.statusText}`);
    } catch (error) {
      if (attempt === ATTEMPTS) throw new Error(`Could not load ${url.slice(0, 120)}`, { cause: error });
      await sleep(1000 * 2 ** (attempt - 1));
    }
  }
}

async function loadFont(family: string, weight: CardFont['weight'], letters: string, name: string): Promise<CardFont> {
  const url = new URL('https://fonts.googleapis.com/css2');
  url.searchParams.set('family', `${family}:wght@${weight}`);
  url.searchParams.set('text', letters);
  // Without a known browser as the user agent, the answer is TrueType, which the renderer can read.
  const css = new TextDecoder().decode(await get(url.href));
  const source = /src: url\((https:[^)]+)\) format\('(?:truetype|opentype)'\)/.exec(css);
  if (!source) throw new Error(`Google Fonts returned no TrueType font for ${family}`);
  return { name, data: await get(source[1]), weight, style: 'normal' };
}

async function loadFonts(lang: string): Promise<CardFont[]> {
  const cards = await Promise.all(getCardPages().filter((page) => page.locale === lang).map(getSocialCard));
  const family = FAMILIES[lang] ?? 'Noto Sans JP';
  const lettersOf = (texts: (string | undefined)[]) => [...new Set(`${texts.join('')}…`)].sort();
  const load = (weight: CardFont['weight'], letters: string[]) =>
    Array.from({ length: Math.ceil(letters.length / LETTERS_PER_FONT) }, (_, i) =>
      loadFont(
        family,
        weight,
        letters.slice(i * LETTERS_PER_FONT, (i + 1) * LETTERS_PER_FONT).join(''),
        `Card ${i}`,
      ),
    );
  return Promise.all([
    ...load(700, lettersOf(cards.map((card) => card.title))),
    ...load(400, lettersOf(cards.flatMap((card) => [card.label, card.text]))),
  ]);
}

const loading = new Map<string, Promise<CardFont[]>>();

/** The letters of every card of a language, loaded once for all of them. */
export function getCardFonts(lang: string): Promise<CardFont[]> {
  let fonts = loading.get(lang);
  if (!fonts) {
    loading.set(lang, (fonts = loadFonts(lang)));
    // The development server can try again once the network is back.
    fonts.catch(() => loading.delete(lang));
  }
  return fonts;
}
