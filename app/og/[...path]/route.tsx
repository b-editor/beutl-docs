import { readFile } from 'node:fs/promises';
import { ImageResponse } from 'next/og';
import { notFound } from 'next/navigation';
import { cardSegments, findCardPage, getCardPages, getSocialCard, SOCIAL_CARD_SIZE } from '@/lib/social-card';
import { getCardFonts } from '@/lib/social-card-fonts';
import { LOGO_HEIGHT, LOGO_SVG, LOGO_WIDTH } from '@/lib/social-card-logo';

// The Open Graph pictures (`/og/<lang>/<page>.png`), drawn by the build. They look like the cards of
// the packages on beutl.beditor.net.
export const dynamic = 'force-static';
export const dynamicParams = false;

export function generateStaticParams() {
  return getCardPages().map((page) => ({ path: cardSegments(page) }));
}

const BACKGROUND = '#0e0e0f';
const MUTED = '#b9bac0';
const ACCENT = '#7ea6ff';
const MARGIN = 64;
const PICTURE = { left: 560, top: 48, width: 592, height: 534 };
const LOGO = 46;

/** Reads the size from the header: the IHDR of a PNG, or the first SOF of a JPEG. */
function sizeOf(bytes: Buffer): { type: string; width: number; height: number } {
  if (bytes.readUInt32BE(0) === 0x89504e47) {
    return { type: 'image/png', width: bytes.readUInt32BE(16), height: bytes.readUInt32BE(20) };
  }
  for (let at = 2; bytes[at] === 0xff; at += 2 + bytes.readUInt16BE(at + 2)) {
    if (bytes[at + 1] >= 0xc0 && bytes[at + 1] <= 0xc3) {
      return { type: 'image/jpeg', width: bytes.readUInt16BE(at + 7), height: bytes.readUInt16BE(at + 5) };
    }
  }
  throw new Error('A card can only show a PNG or a JPEG');
}

async function loadPicture(file: string) {
  const bytes = await readFile(file);
  const { type, width, height } = sizeOf(bytes);
  // Small panels may grow a little, but not so much that they blur.
  const scale = Math.min(PICTURE.width / width, PICTURE.height / height, 1.25);
  return {
    src: `data:${type};base64,${bytes.toString('base64')}`,
    width: Math.round(width * scale),
    height: Math.round(height * scale),
  };
}

/** Latin letters take about 0.6 of the width of a Chinese or Japanese one. */
const widthInEms = (text: string) =>
  [...text].reduce((width, char) => width + (char.codePointAt(0)! < 0x1100 ? 0.6 : 1), 0);

export async function GET(_request: Request, { params }: RouteContext<'/og/[...path]'>) {
  const page = findCardPage((await params).path);
  if (!page) notFound();

  const card = await getSocialCard(page);
  const [fonts, picture] = await Promise.all([
    getCardFonts(card.lang),
    card.picture ? loadPicture(card.picture) : null,
  ]);
  const width = picture ? 460 : SOCIAL_CARD_SIZE.width - MARGIN * 2;
  const [largest, smallest] = picture ? [56, 40] : [84, 56];
  const ems = widthInEms(card.title);
  // On one line where it fits, down to the smallest size.
  const size = Math.max(smallest, Math.min(largest, Math.floor(width / ems)));
  const titleLines = Math.min(3, Math.ceil((ems * size) / width));

  return new ImageResponse(
    <div
      style={{
        position: 'relative',
        display: 'flex',
        width: '100%',
        height: '100%',
        color: '#ffffff',
        backgroundColor: BACKGROUND,
        fontFamily: [...new Set(fonts.map((font) => `"${font.name}"`))].join(', '),
      }}
    >
      <div
        style={{
          position: 'absolute',
          left: MARGIN,
          top: MARGIN,
          width,
          display: 'flex',
          flexDirection: 'column',
        }}
      >
        {card.label ? (
          <div style={{ display: 'block', lineClamp: 1, marginBottom: 18, fontSize: 26, color: ACCENT }}>
            {card.label}
          </div>
        ) : null}
        <div
          style={{
            display: 'block',
            lineClamp: 3,
            wordBreak: 'break-word',
            fontSize: size,
            fontWeight: 700,
            lineHeight: 1.25,
          }}
        >
          {card.title}
        </div>
        {card.text ? (
          <div
            style={{
              display: 'block',
              lineClamp: picture ? Math.max(3, 7 - titleLines) : 4,
              marginTop: 20,
              fontSize: picture ? 25 : 30,
              lineHeight: 1.6,
              // Leaves no single letter on the last line.
              textWrap: 'pretty',
              color: MUTED,
            }}
          >
            {card.text}
          </div>
        ) : null}
      </div>
      {picture ? (
        <div
          style={{
            position: 'absolute',
            left: PICTURE.left,
            top: PICTURE.top,
            width: PICTURE.width,
            height: PICTURE.height,
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
          }}
        >
          {/* eslint-disable-next-line @next/next/no-img-element */}
          <img
            alt=""
            src={picture.src}
            width={picture.width}
            height={picture.height}
            style={{ borderRadius: 12, border: '1px solid rgba(255,255,255,0.14)' }}
          />
        </div>
      ) : null}
      {/* eslint-disable-next-line @next/next/no-img-element */}
      <img
        alt=""
        src={`data:image/svg+xml;base64,${btoa(LOGO_SVG)}`}
        width={Math.round((LOGO * LOGO_WIDTH) / LOGO_HEIGHT)}
        height={LOGO}
        style={{ position: 'absolute', left: MARGIN, bottom: 60 }}
      />
    </div>,
    { ...SOCIAL_CARD_SIZE, fonts },
  );
}
