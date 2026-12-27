import { Card, Cards } from 'fumadocs-ui/components/card';
import { source } from '@/lib/source';
import { findFolderByIndex, groupNavNodes, nodeHref } from '@/lib/page-tree';

/**
 * Lists the pages of the folder whose index page renders it, the way Docusaurus'
 * generated category index did.
 */
export function CategoryIndex({ lang, url }: { lang: string; url: string }) {
  const folder = findFolderByIndex(source.getPageTree(lang).children, url);
  if (!folder) return null;

  return groupNavNodes(folder.children).map((group, index) => (
    <section key={index}>
      {group.title ? <h2>{group.title}</h2> : null}
      <Cards>
        {group.items.map((node) => {
          const href = nodeHref(node);
          if (!href) return null;
          const description =
            node.type === 'page'
              ? source.getPages(lang).find((page) => page.url === node.url)?.data.description
              : undefined;
          return (
            <Card key={node.$id ?? href} title={node.name} href={href}>
              {description}
            </Card>
          );
        })}
      </Cards>
    </section>
  ));
}
