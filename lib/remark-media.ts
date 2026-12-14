// Pages keep their videos next to them (`<video src="_images/clip.mp4" />`), but the bundler
// does not load video files. scripts/sync-media.mjs copies them from content/docs to
// public/media, and this plugin points `src` at that copy.
import path from 'node:path';
import type { Root } from 'mdast';
import { visit } from 'unist-util-visit';

const MEDIA_TAGS = new Set(['video', 'audio', 'source', 'track']);
const SKIP = /^(?:[a-z]+:|\/\/|\/|#|data:)/i;
const contentDir = path.resolve('content/docs');

export function remarkMedia() {
  return (tree: Root, file: { path?: string }) => {
    if (!file.path) return;
    const dir = path.dirname(path.resolve(file.path));

    visit(tree, ['mdxJsxFlowElement', 'mdxJsxTextElement'], (node) => {
      const element = node as unknown as {
        name: string | null;
        attributes: { type: string; name?: string; value?: unknown }[];
      };
      if (!element.name || !MEDIA_TAGS.has(element.name)) return;

      for (const attr of element.attributes) {
        if (attr.type !== 'mdxJsxAttribute' || attr.name !== 'src') continue;
        if (typeof attr.value !== 'string' || SKIP.test(attr.value)) continue;

        const [pathPart, suffix = ''] = attr.value.split(/(?=[?#])/);
        const absolute = path.resolve(dir, decodeURIComponent(pathPart));
        const relative = path.relative(contentDir, absolute);
        if (relative.startsWith('..')) {
          throw new Error(`${file.path}: ${attr.value} is outside content/docs`);
        }
        attr.value = `/media/${encodeURI(relative.split(path.sep).join('/'))}${suffix}`;
      }
    });
  };
}
