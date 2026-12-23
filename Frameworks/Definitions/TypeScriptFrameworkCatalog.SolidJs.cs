using AioMcp.Plugins.CodeIntelligence.Sdk.Frameworks;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks
{
    internal static partial class TypeScriptFrameworkCatalog
    {
        private static FrameworkInput SolidJs() => new()
        {
            Id = "solidjs",
            Name = "SolidJS",
            Description = "Fine-grained reactive JavaScript/TypeScript UI library using signals, memos, resources, control-flow components and JSX.",
            Packages = ["solid-js", "@solidjs/start"],
            Files = ["solid.config.ts", "solid.config.js"],
            ImportMarkers = ["from \"solid-js\"", "from 'solid-js'"],
            Tags = ["signals", "fine-grained-reactivity", "components", "jsx"],
            Examples =
            [
                "Create a typed SolidJS component folder with styles, test and story",
                "Review SolidJS signals, props reactivity and control-flow usage",
                "Add @solidjs/testing-library tests and Storybook coverage"
            ],
            References =
            [
                new FrameworkReference("SolidJS documentation", "https://docs.solidjs.com/"),
                new FrameworkReference("Solid Testing Library", "https://github.com/solidjs/solid-testing-library"),
                new FrameworkReference("Storybook SolidJS", "https://storybook.js.org/community/storybook-solidjs-vite/")
            ],
            Standards =
            [
                "Components run once: use signals, memos, effects and createResource for reactive values; do not expect React-style re-renders.",
                "Do not destructure props in component signatures—access props.x or use splitProps/mergeProps to preserve reactivity.",
                "Use <Show>, <For>/<Index>, <Switch>/<Match> for control flow and Suspense/ErrorBoundary for async and errors.",
                "Keep components small; extract reactive logic into primitives/custom hooks under src/hooks or src/primitives.",
                "Use createStore for nested state and Context for dependency injection; ensure accessible markup."
            ],
            Architecture =
            [
                "Separate route/page components from reusable components; keep reactive primitives and stores in dedicated folders.",
                "Keep API/data fetching in resources or service modules; components should not become god files.",
                "Use feature folders for complex domains with colocated components, primitives and tests."
            ],
            Tree = """
                src/
                  index.tsx
                  App.tsx
                  components/
                    {ComponentName}/
                      {ComponentName}.tsx
                      {ComponentName}.module.css
                      {ComponentName}.test.tsx
                      {ComponentName}.stories.tsx
                      index.ts
                  pages/                        # or routes/
                    {Page}/
                      {Page}.tsx
                      {Page}.test.tsx
                  hooks/                        # or primitives/
                    use{Domain}.ts
                  stores/
                  lib/
                  assets/
                """,
            LayoutNotes =
            [
                "One component per folder with colocated styles, tests and stories; index.ts exposes only the component API.",
                "Feature/domain folders own their reactive primitives and API calls; shared UI lives in components/ui.",
                "Route/page files compose components and handle Suspense/ErrorBoundary boundaries."
            ],
            Testing =
            [
                "Unit/component tests: Vitest + @solidjs/testing-library with jsdom/happy-dom.",
                "Test reactive primitives and stores with createRoot/effect tests; cover async resources with Suspense and error states.",
                "End-to-end: Playwright for critical user journeys.",
                "Storybook with storybook-solidjs-vite for component states and interactions."
            ],
            Tooling =
            [
                "TypeScript strict mode and Vite/SolidStart build.",
                "ESLint with typescript-eslint and eslint-plugin-solid where configured; Prettier.",
                "solid-devtools for reactivity debugging and Storybook for visual review."
            ],
            Validation =
            [
                "ESLint, Prettier and TypeScript checks pass.",
                "Vitest tests cover reactivity, conditional rendering and async states.",
                "Vite build succeeds and Solid DevTools shows no unintended effects."
            ]
        };
    }
}
