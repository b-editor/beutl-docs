import type { Metadata } from 'next';
import './global.css';

export const metadata: Metadata = {
  title: 'Page Not Found | Beutl Documentation',
};

// Served as out/404.html for every language: the root layout lives under app/[lang].
export default function GlobalNotFound() {
  return (
    <html lang="en" className="dark" style={{ colorScheme: 'dark' }}>
      <body className="flex min-h-screen flex-col items-center justify-center gap-4 bg-fd-background p-6 text-center text-fd-foreground">
        <h1 className="text-3xl font-semibold">Page Not Found</h1>
        <p className="max-w-md text-fd-muted-foreground">
          The page you are looking for might have been removed, had its name changed, or is temporarily unavailable.
        </p>
        <a
          href="/"
          className="rounded-md bg-fd-primary px-4 py-2.5 text-sm font-medium text-fd-primary-foreground hover:bg-fd-primary/90"
        >
          Beutl Documentation
        </a>
      </body>
    </html>
  );
}
