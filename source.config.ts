import { defineConfig } from 'fumadocs-mdx/config';
import { remarkMedia } from './lib/remark-media';
import { remarkSourceSection } from './lib/remark-source-section';

export default defineConfig({
  mdxOptions: {
    remarkPlugins: [remarkMedia, remarkSourceSection],
    remarkImageOptions: {
      // Do not download remote images during the build; components/mdx.tsx renders them as <img>.
      external: false,
    },
  },
});
