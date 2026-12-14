import type { Folder, Item, Node, Root } from 'fumadocs-core/page-tree';

export type NavNode = Item | Folder;

export const isNavNode = (node: Node): node is NavNode => node.type === 'page' || node.type === 'folder';

/** Where a sidebar entry leads: its own page, or for a folder without one, its first page. */
export function nodeHref(node: NavNode): string | undefined {
  if (node.type === 'page') return node.url;
  if (node.index) return node.index.url;
  for (const child of node.children) {
    if (!isNavNode(child)) continue;
    const href = nodeHref(child);
    if (href) return href;
  }
  return undefined;
}

export function countPages(folder: Folder): number {
  let count = folder.index ? 1 : 0;
  for (const child of folder.children) {
    if (child.type === 'page') count++;
    else if (child.type === 'folder') count += countPages(child);
  }
  return count;
}

export function findFolderByIndex(nodes: Root['children'], url: string): Folder | undefined {
  for (const node of nodes) {
    if (node.type !== 'folder') continue;
    if (node.index?.url === url) return node;
    const found = findFolderByIndex(node.children, url);
    if (found) return found;
  }
  return undefined;
}
