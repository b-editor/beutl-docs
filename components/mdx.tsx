import type { ComponentProps } from 'react';
import defaultMdxComponents from 'fumadocs-ui/mdx';
import type { MDXComponents } from 'mdx/types';

const DefaultImage = defaultMdxComponents.img;

/** Remote images carry no size (see source.config.ts), which next/image needs. */
function Image(props: ComponentProps<typeof DefaultImage>) {
  if (typeof props.src === 'string' && props.width === undefined) {
    // eslint-disable-next-line @next/next/no-img-element, jsx-a11y/alt-text
    return <img {...(props as ComponentProps<'img'>)} loading="lazy" className="rounded-lg" />;
  }
  return <DefaultImage {...props} />;
}

export function getMDXComponents(components?: MDXComponents) {
  return {
    ...defaultMdxComponents,
    img: Image,
    ...components,
  } satisfies MDXComponents;
}

export const useMDXComponents = getMDXComponents;

declare global {
  type MDXProvidedComponents = ReturnType<typeof getMDXComponents>;
}
