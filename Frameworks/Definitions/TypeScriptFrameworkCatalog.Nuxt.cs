using AioMcp.Plugins.CodeIntelligence.Sdk.Frameworks;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks
{
    internal static partial class TypeScriptFrameworkCatalog
    {
        private static FrameworkInput Nuxt() => new()
        {
            Id = "nuxt",
            Name = "Nuxt",
            Description = "Vue meta-framework with file-based routing, auto-imports, Nitro server routes, layouts and SSR/SSG support.",
            Packages = ["nuxt", "nuxt3"],
            Files = ["nuxt.config.ts", "nuxt.config.js", "nuxt.config.mjs"],
            FileExtensions = [".vue"],
            ImportMarkers = ["from \"#app\"", "from 'nuxt/app'"],
            Tags = ["vue", "ssr", "nitro", "auto-imports"],
            SkillFileTypes = [".ts", ".tsx", ".vue", ".js", ".jsx"],
            Examples =
            [
                "Create a Nuxt component folder with tests and story",
                "Review Nuxt pages, composables and server API boundaries",
                "Add Nitro route tests and Playwright E2E coverage"
            ],
            References =
            [
                new FrameworkReference("Nuxt documentation", "https://nuxt.com/docs/getting-started/introduction"),
                new FrameworkReference("Nuxt testing", "https://nuxt.com/docs/getting-started/testing"),
                new FrameworkReference("Storybook for Vue", "https://storybook.js.org/docs/get-started/frameworks/vue3-vite")
            ],
            Standards =
            [
                "Follow Nuxt conventions: pages/ for file-based routes, layouts/ for shells and components/ for auto-imported components.",
                "Use composables/ for auto-imported reusable state; use useState or Pinia for shared state and avoid module-level mutable state across SSR requests.",
                "Use useFetch/useAsyncData with explicit keys and error handling; never expose secrets—use runtimeConfig public keys only for client values.",
                "Validate server API inputs (server/api) and keep Nitro handlers small, delegating to server/utils services.",
                "Keep pages and layouts thin; avoid god pages or duplicated data-fetching logic across components."
            ],
            Architecture =
            [
                "Scope domain logic into composables and server/utils; pages compose components and handle route metadata only.",
                "Use middleware/ for cross-cutting route concerns and plugins/ only for genuinely app-wide setup.",
                "Group components by domain folder (components/{domain}/{Name}/...) so auto-import names remain clear."
            ],
            Tree = """
                app.vue
                nuxt.config.ts
                pages/
                  index.vue
                  {feature}/
                    index.vue
                layouts/
                  default.vue
                components/
                  {ComponentName}/
                    {ComponentName}.vue
                    {ComponentName}.test.ts
                    {ComponentName}.stories.ts
                    index.ts
                composables/
                  use{Domain}.ts
                stores/
                server/
                  api/
                    {resource}.ts
                  utils/
                middleware/
                plugins/
                assets/
                public/
                tests/
                """,
            LayoutNotes =
            [
                "Nuxt auto-imports components from components/; each component still lives in its own folder with test and story colocated.",
                "Server code stays under server/ and is never imported into client code.",
                "Feature directories under pages/ and components/ map to product domains, not technical layers."
            ],
            Testing =
            [
                "Unit/component tests: Vitest + @nuxt/test-utils + @vue/test-utils or Vue Testing Library.",
                "Server route/composable tests with @nuxt/test-utils; use Playwright for SSR/hydration E2E flows.",
                "Storybook (@storybook/vue3-vite) for component states and interactions."
            ],
            Tooling =
            [
                "nuxt typecheck (or nuxi typecheck) and nuxi build.",
                "ESLint with @nuxt/eslint (or eslint-plugin-vue + typescript-eslint) and Prettier.",
                "Nuxt DevTools, Storybook and Vitest."
            ],
            Validation =
            [
                "Nuxt typecheck, ESLint and Prettier checks pass.",
                "Vitest tests cover composables and components; Playwright smoke test covers SSR/hydration.",
                "nuxi build succeeds."
            ]
        };
    }
}
