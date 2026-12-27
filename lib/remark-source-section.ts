// Most pages end with a list of the files in the Beutl repository that they describe. Maintainers
// check the pages against these files, but readers rarely need them. This plugin folds the list
// and keeps it out of the table of contents and the search index.
import type { Blockquote, Heading, Paragraph, Root } from 'mdast';

/** The heading in English and Japanese. The other languages mark theirs with `[#source]`. */
const TITLES = new Set(['Source', 'ソース']);

export function remarkSourceSection() {
  return (tree: Root) => {
    const start = tree.children.findLastIndex((node) => node.type === 'heading' && node.depth <= 2);
    if (start === -1) return;

    const [heading, ...content] = tree.children.slice(start) as [Heading, ...Blockquote['children']];
    const id = heading.data?.hProperties?.id;
    const [title] = heading.children;
    if (heading.depth !== 2 || !(id === 'source' || (title?.type === 'text' && TITLES.has(title.value)))) return;

    const summary: Paragraph = { type: 'paragraph', data: { hName: 'summary' }, children: heading.children };
    const section: Blockquote = {
      type: 'blockquote',
      data: {
        hName: 'details',
        hProperties: { id, className: ['source-section'] },
        // remarkStructure takes these entries in place of the text inside.
        structuredData: { headings: [], contents: [] },
      } as Blockquote['data'],
      position: heading.position && { ...heading.position, end: tree.children.at(-1)!.position!.end },
      children: [summary, ...content],
    };
    tree.children.splice(start, tree.children.length, section);
  };
}
