using AioMcp.Plugins.CodeIntelligence.Sdk.Frameworks;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks
{
    internal static partial class TypeScriptFrameworkCatalog
    {
        private static FrameworkInput Qwik() => new()
        {
            Id = "qwik",
            Name = "Qwik",
            Description = "Resumable framework using component$ boundaries, lazy $ symbols and Qwik City file-based routing with loaders and actions.",
            Packages = ["@builder.io/qwik", "@builder.io/qwik-city"],
            ImportMarkers = ["from \"@builder.io/qwik\"", "from '@builder.io/qwik'"],
            Tags = ["resumability", "signals", "components", "qwik-city"],
            Examples =
            [
                "Create a Qwik component folder with styles, test and story setup notes",
                "Review Qwik component$ boundaries and serializable props",
                "Add Qwik City route tests and Playwright coverage"
            ],
            References =
            [
                new FrameworkReference("Qwik documentation", "https://qwik.dev/docs/"),
                new FrameworkReference("Qwik City routing", "https://qwik.dev/docs/routing/"),
                new FrameworkReference("Qwik testing", "https://qwik.dev/docs/guides/testing/")
            ],
            Standards =
            [
                "Use component$ boundaries and serializable props/captures; avoid non-serializable closures across $ boundaries.",
                "Use useSignal/useStore/useTask$ for local reactive state and routeLoader$/routeAction$ for data in Qwik City.",
                "Keep components small and lazy-load heavy widgets; do not copy React hooks/rules into Qwik.",
                "Keep route files thin and validate loader/action inputs on the server.",
                "Ensure accessible markup and avoid blocking work during render."
            ],
            Architecture =
            [
                "Routes under src/routes own layout/route composition; reusable components live in src/components.",
                "Keep server/data access in src/lib and routeLoader$/routeAction$; shared components must remain resumable and serializable.",
                "Group feature components under src/components/{feature}."
            ],
            Tree = """
                src/
                  routes/
                    layout.tsx
                    index.tsx
                    {feature}/
                      index.tsx
                  components/
                    {ComponentName}/
                      {ComponentName}.tsx
                      {ComponentName}.module.css
                      {ComponentName}.test.tsx
                      index.ts
                  lib/
                  styles/
                public/
                tests/
                """,
            LayoutNotes =
            [
                "Each component lives in its own folder with styles and tests colocated; index.ts exports the public component.",
                "Route files compose components and define loaders/actions; keep them free of large UI trees.",
                "Feature directories under src/routes and src/components align with product domains."
            ],
            Testing =
            [
                "Unit/component tests: Vitest with @builder.io/qwik/testing (createDOM/render).",
                "Test route loaders/actions with Qwik City helpers or integration tests; use Playwright for resumability/navigation flows.",
                "Storybook for Qwik is community/HTML oriented—verify setup; prefer Vitest + Playwright for reliable coverage."
            ],
            Tooling =
            [
                "Qwik CLI/Vite build and tsc --noEmit; TypeScript strict mode.",
                "ESLint with eslint-plugin-qwik and Prettier.",
                "Qwik DevTools and bundle inspection for lazy-loaded chunks."
            ],
            Validation =
            [
                "ESLint, Prettier and TypeScript checks pass.",
                "Vitest component tests and Playwright route smoke tests pass.",
                "qwik build succeeds with serializable boundaries."
            ]
        };
    }
}
