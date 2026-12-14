import { defineConfig } from 'fumadocs-mdx/config';
import { remarkMedia } from './lib/remark-media';

export default defineConfig({
  mdxOptions: {
    remarkPlugins: [remarkMedia],
    remarkImageOptions: {
      // Do not download remote images during the build; components/mdx.tsx renders them as <img>.
      external: false,
    },
  },
});
