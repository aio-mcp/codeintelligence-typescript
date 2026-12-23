using AioMcp.Plugins.CodeIntelligence.Sdk.Frameworks;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks
{
    internal static partial class TypeScriptFrameworkCatalog
    {
        private static FrameworkInput Remix() => new()
        {
            Id = "remix",
            Name = "Remix",
            Description = "React-based full-stack framework built around Web Fetch APIs, nested routes, loaders, actions and progressive enhancement.",
            Packages = ["@remix-run/react", "@remix-run/node", "@remix-run/dev"],
            Files = ["remix.config.js", "remix.config.ts"],
            ImportMarkers = ["from \"@remix-run/", "from '@remix-run/"],
            Tags = ["react", "routes", "loaders", "actions", "ssr"],
            Examples =
            [
                "Create a Remix component folder with test and story",
                "Review Remix route modules, loaders/actions and validation",
                "Add Vitest/RTL tests and Playwright E2E flows"
            ],
            References =
            [
                new FrameworkReference("Remix documentation", "https://remix.run/docs/en/main"),
                new FrameworkReference("Remix testing", "https://remix.run/docs/en/main/guides/testing"),
                new FrameworkReference("Storybook for React", "https://storybook.js.org/docs/get-started/frameworks/react-vite")
            ],
            Standards =
            [
                "Route modules own loader/action/ErrorBoundary/meta plus presentation; extract domain logic and large UI into feature modules/components.",
                "Validate all loader/action input on the server and return typed data/errors; never trust form payloads.",
                "Use Form/useFetcher for mutations so progressive enhancement works; show pending/error states.",
                "Keep client-only browser APIs behind useEffect/ClientOnly boundaries; avoid leaking server code into client bundles.",
                "Prefer semantic HTML, accessible forms/errors and small components over god route files."
            ],
            Architecture =
            [
                "app/routes holds route modules; app/components holds reusable components; app/lib holds server/domain services and validation; app/hooks holds client hooks.",
                "Feature-specific components can live under app/components/{feature} or colocated with routes when private.",
                "Use nested routes and layout routes for shared shells instead of duplicating UI."
            ],
            Tree = """
                app/
                  root.tsx
                  routes/
                    _index.tsx
                    {feature}.{route}.tsx
                  components/
                    {ComponentName}/
                      {ComponentName}.tsx
                      {ComponentName}.module.css
                      {ComponentName}.test.tsx
                      {ComponentName}.stories.tsx
                      index.ts
                  hooks/
                  lib/
                    db.server.ts
                    validation.ts
                  styles/
                public/
                tests/
                  e2e/
                """,
            LayoutNotes =
            [
                "Route modules stay thin and compose components; shared components live in app/components.",
                "Server-only modules use .server.ts naming and stay out of client imports.",
                "Feature folders group domain components, hooks and validation helpers."
            ],
            Testing =
            [
                "Unit/component tests: Vitest + React Testing Library; test loaders/actions directly with Request objects.",
                "Mock network/external services with MSW or test doubles at module boundaries.",
                "End-to-end: Playwright for nested routing, forms, redirects and auth flows.",
                "Storybook (@storybook/react-vite) for component states and interactions."
            ],
            Tooling =
            [
                "TypeScript strict mode and Remix/Vite build commands from package.json.",
                "ESLint with typescript-eslint, react-hooks and jsx-a11y; Prettier.",
                "Playwright, Storybook and React DevTools."
            ],
            Validation =
            [
                "ESLint, Prettier and TypeScript checks pass.",
                "Vitest tests cover components and loaders/actions; Playwright smoke test passes.",
                "Production build succeeds without server/client boundary leaks."
            ]
        };
    }
}
