using AioMcp.Plugins.CodeIntelligence.Sdk.Frameworks;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks
{
    internal static partial class TypeScriptFrameworkCatalog
    {
        private static FrameworkInput NextJs() => new()
        {
            Id = "nextjs",
            Name = "Next.js",
            Description = "React framework for server-rendered and static applications with the App Router, server components, route handlers and file-system routing.",
            Packages = ["next"],
            Files = ["next.config.js", "next.config.mjs", "next.config.ts", "next.config.cjs"],
            ImportMarkers = ["from \"next/", "from 'next/"],
            Tags = ["react", "ssr", "ssg", "rsc", "app-router"],
            Examples =
            [
                "Create a Next.js component with Storybook story and tests",
                "Review App Router server/client component boundaries and route structure",
                "Plan Playwright E2E tests for Next.js routes"
            ],
            References =
            [
                new FrameworkReference("Next.js documentation", "https://nextjs.org/docs"),
                new FrameworkReference("Next.js testing", "https://nextjs.org/docs/app/guides/testing"),
                new FrameworkReference("Storybook for Next.js", "https://storybook.js.org/docs/get-started/frameworks/nextjs")
            ],
            Standards =
            [
                "Default to Server Components in the App Router; add \"use client\" only at the smallest interactive leaf boundary.",
                "Do not import server-only code or secrets into client components; keep server utilities in server-only modules.",
                "Fetch data in server components, route handlers or server actions with explicit caching/revalidation choices.",
                "Provide loading.tsx, error.tsx and not-found.tsx boundaries where routes can fail or suspend.",
                "Keep client bundles small: dynamic import heavy widgets and avoid god pages or monolithic client components."
            ],
            Architecture =
            [
                "Scope routes and private folders under app/(group)/{feature}/ with _components/_lib private folders; share UI through src/components.",
                "Keep route files thin: delegate data access to src/lib or feature/server modules and UI to components.",
                "Use route handlers (app/api/.../route.ts) for webhooks/HTTP APIs and server actions for form mutations.",
                "Use metadata APIs for SEO and validate environment variables at startup."
            ],
            Tree = """
                src/
                  app/
                    layout.tsx
                    page.tsx
                    error.tsx
                    loading.tsx
                    (dashboard)/
                      dashboard/
                        page.tsx
                        _components/
                    api/
                      {resource}/
                        route.ts
                  components/
                    {ComponentName}/
                      {ComponentName}.tsx
                      {ComponentName}.module.css
                      {ComponentName}.test.tsx
                      {ComponentName}.stories.tsx
                      index.ts
                  hooks/
                  lib/                          # server data access, validation, utilities
                  styles/
                public/
                """,
            LayoutNotes =
            [
                "Next.js supports app/ at the project root or under src/app; keep the chosen layout consistent per package.",
                "Route groups scope layouts and features without changing URLs; private _folders keep route internals out of routing.",
                "Colocate route-specific components under the route segment's _components folder, shared components under src/components."
            ],
            Testing =
            [
                "Unit/component tests: Vitest (or Jest with next/jest) + React Testing Library; mock next/navigation and next/router at module boundaries.",
                "Use MSW for fetch/server boundaries and test Server Components through rendered output or route integration tests.",
                "End-to-end: Playwright for routing, server rendering, forms, redirects and auth flows.",
                "Storybook (@storybook/nextjs-vite or @storybook/nextjs) for component states, with play functions for interactions.",
                "Run next build (or the package's build command) in CI to catch RSC/client boundary errors."
            ],
            Tooling =
            [
                "TypeScript strict mode and Next.js's existing build tooling.",
                "ESLint with eslint-config-next (core-web-vitals) plus typescript-eslint; Prettier.",
                "Storybook configured with the Next.js framework preset; note which stories require client components.",
                "@next/bundle-analyzer or built-in bundle inspection for client bundle regressions."
            ],
            Validation =
            [
                "Lint, type check and next build succeed with no server/client boundary violations.",
                "Route tests cover loading, error and not-found boundaries; E2E smoke test passes.",
                "Client bundle impact reviewed for new client components."
            ]
        };
    }
}
