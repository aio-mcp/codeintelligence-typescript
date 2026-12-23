using AioMcp.Plugins.CodeIntelligence.Sdk.Frameworks;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks
{
    internal static partial class TypeScriptFrameworkCatalog
    {
        private static FrameworkInput React() => new()
        {
            Id = "react",
            Name = "React",
            Description = "Component-based JavaScript/TypeScript UI library using JSX, function components, hooks and colocated component folders.",
            Packages = ["react", "react-dom"],
            ImportMarkers = ["from \"react\"", "from 'react'"],
            Tags = ["ui", "components", "hooks", "jsx", "tsx"],
            Examples =
            [
                "Create a typed React component folder with styles, tests and Storybook story",
                "Review React hooks, state boundaries and component decomposition",
                "Add React Testing Library tests and Storybook coverage"
            ],
            References =
            [
                new FrameworkReference("React documentation", "https://react.dev/learn"),
                new FrameworkReference("React Testing Library", "https://testing-library.com/docs/react-testing-library/intro/"),
                new FrameworkReference("Storybook for React", "https://storybook.js.org/docs/get-started/frameworks/react")
            ],
            Standards =
            [
                "Use function components and hooks; do not add class components for new code.",
                "Type props and state explicitly; avoid any, non-null assertions and hidden mutable module state.",
                "Keep components pure and focused: derive state during render, lift only shared state, and use effects only to synchronise with external systems (with cleanup).",
                "Provide semantic HTML, labels, keyboard behaviour and visible focus; split large screens into feature components instead of god components.",
                "Isolate data fetching and side effects in hooks/services with cancellation/abort handling and explicit loading, empty and error states."
            ],
            Architecture =
            [
                "Organise by feature/domain first, with reusable primitives in src/components and shared hooks in src/hooks.",
                "Keep App.tsx and route files as thin composition shells; never turn them into god files containing business logic.",
                "Use React Context for stable cross-cutting concerns and a dedicated store (for example Zustand or Redux Toolkit) only when global state truly requires it.",
                "Define a clear API boundary (src/lib/api or feature services) so components do not call fetch/axios directly.",
                "Use path aliases configured in tsconfig/vite instead of long relative imports."
            ],
            Tree = """
                src/
                  index.tsx
                  App.tsx
                  components/
                    {ComponentName}/
                      {ComponentName}.tsx
                      {ComponentName}.module.css # or .css/.scss/.less
                      {ComponentName}.test.tsx
                      {ComponentName}.stories.tsx
                      index.ts
                  hooks/
                    use{Domain}.ts
                  features/
                    {feature}/
                      components/
                      hooks/
                      api.ts
                  pages/                        # or routes/ when using a router
                    {Page}/
                      {Page}.tsx
                      {Page}.test.tsx
                  lib/
                  styles/
                """,
            LayoutNotes =
            [
                "One component per folder with its test, story and style colocated; index.ts exposes only the public component API.",
                "Route/page components compose feature components; feature folders own their hooks and API calls.",
                "Keep global styles and theme tokens in src/styles and avoid dumping unrelated helpers into src/components."
            ],
            Testing =
            [
                "Unit/component tests: Vitest or Jest with React Testing Library and @testing-library/user-event (jsdom/happy-dom).",
                "Mock network boundaries with MSW instead of mocking React internals; test loading, empty, error and success states.",
                "Test hooks through components or renderHook; use Storybook play functions for interaction and accessibility checks.",
                "End-to-end: Playwright or Cypress for critical user journeys, routing and authentication flows.",
                "Run focused tests with coverage where configured; do not rely on snapshots for behaviour."
            ],
            Tooling =
            [
                "TypeScript strict mode + Vite (or the repository's existing build tool).",
                "ESLint with typescript-eslint, eslint-plugin-react, eslint-plugin-react-hooks and eslint-plugin-jsx-a11y; Prettier for formatting.",
                "Storybook (@storybook/react-vite) with essential addons (a11y, interactions) and stories colocated with components.",
                "React DevTools/Profiler and bundle analyzer for performance investigations; avoid premature memoisation."
            ],
            Validation =
            [
                "ESLint, Prettier check and TypeScript type check pass for changed files.",
                "React Testing Library tests cover success, error, loading and accessibility states; E2E smoke test passes where applicable.",
                "Storybook builds and changed stories render without console errors.",
                "Production build succeeds with no god components introduced."
            ]
        };
    }
}
