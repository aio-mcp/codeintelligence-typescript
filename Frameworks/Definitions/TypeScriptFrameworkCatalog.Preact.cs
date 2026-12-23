using AioMcp.Plugins.CodeIntelligence.Sdk.Frameworks;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks
{
    internal static partial class TypeScriptFrameworkCatalog
    {
        private static FrameworkInput Preact() => new()
        {
            Id = "preact",
            Name = "Preact",
            Description = "Lightweight 3kB virtual-DOM UI library with React-compatible hooks and JSX, often used for performance-sensitive or embedded UIs.",
            Packages = ["preact"],
            ImportMarkers = ["from \"preact\"", "from 'preact'"],
            Tags = ["components", "hooks", "lightweight", "jsx"],
            Examples =
            [
                "Create a typed Preact component folder with test and story",
                "Review Preact component boundaries and compat aliases",
                "Add @testing-library/preact tests and Storybook coverage"
            ],
            References =
            [
                new FrameworkReference("Preact documentation", "https://preactjs.com/guide/v10/getting-started/"),
                new FrameworkReference("Preact Testing Library", "https://testing-library.com/docs/preact-testing-library/intro/"),
                new FrameworkReference("Storybook for Preact", "https://storybook.js.org/docs/get-started/frameworks/preact-vite")
            ],
            Standards =
            [
                "Use function components and hooks from preact/hooks; keep components small and focused.",
                "Use preact/compat only deliberately when a dependency requires the React API; document the compatibility boundary.",
                "Use class for className attributes and avoid unnecessary wrapper elements.",
                "Keep props typed and state local; lift state only when shared.",
                "Prefer lazy-loaded routes/islands for performance-sensitive bundles."
            ],
            Architecture =
            [
                "Feature folders own components/hooks; shared primitives live in components/ui; API calls live in services/lib.",
                "Keep App and route files as composition shells, not god components.",
                "Configure aliases for preact/compat only in the packages/apps that need React ecosystem compatibility."
            ],
            Tree = """
                src/
                  index.tsx
                  app.tsx
                  components/
                    {ComponentName}/
                      {ComponentName}.tsx
                      {ComponentName}.module.css
                      {ComponentName}.test.tsx
                      {ComponentName}.stories.tsx
                      index.ts
                  hooks/
                  pages/                        # or routes/
                  lib/
                  assets/
                """,
            LayoutNotes =
            [
                "One component per folder with colocated styles, tests and stories.",
                "Feature folders own domain components and hooks; shared components live in components/ui.",
                "Keep compatibility aliases scoped to the app/package that requires them."
            ],
            Testing =
            [
                "Unit/component tests: Vitest + @testing-library/preact with jsdom/happy-dom.",
                "Use user-event or fireEvent for interactions; test loading/error/empty states.",
                "End-to-end: Playwright for critical flows.",
                "Storybook (@storybook/preact-vite) with interaction tests."
            ],
            Tooling =
            [
                "TypeScript strict mode and Vite with @preact/preset-vite.",
                "ESLint with typescript-eslint and React/Preact-compatible JSX rules; Prettier.",
                "Preact DevTools, Storybook and bundle size checks."
            ],
            Validation =
            [
                "ESLint, Prettier and TypeScript checks pass.",
                "Testing Library tests and Storybook stories for changed components pass.",
                "Production build succeeds and bundle size regressions are reviewed."
            ]
        };
    }
}
