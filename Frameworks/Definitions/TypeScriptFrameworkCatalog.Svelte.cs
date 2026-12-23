using AioMcp.Plugins.CodeIntelligence.Sdk.Frameworks;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks
{
    internal static partial class TypeScriptFrameworkCatalog
    {
        private static FrameworkInput Svelte() => new()
        {
            Id = "svelte",
            Name = "Svelte",
            Description = "Compiler-based UI framework using .svelte components, runes/stores and SvelteKit for file-based routing, SSR and server routes.",
            Packages = ["svelte", "@sveltejs/kit"],
            Files = ["svelte.config.js", "svelte.config.ts", "svelte.config.mjs"],
            FileExtensions = [".svelte"],
            ImportMarkers = ["from \"svelte\"", "from 'svelte'"],
            Tags = ["components", "runes", "sveltekit", "ssr"],
            SkillFileTypes = [".ts", ".tsx", ".js", ".svelte", ".jsx"],
            Examples =
            [
                "Create a Svelte component folder with Vitest test and story",
                "Review SvelteKit routes, load functions and server boundaries",
                "Add Testing Library and Playwright coverage for SvelteKit flows"
            ],
            References =
            [
                new FrameworkReference("Svelte documentation", "https://svelte.dev/docs"),
                new FrameworkReference("SvelteKit documentation", "https://svelte.dev/docs/kit"),
                new FrameworkReference("Storybook for Svelte", "https://storybook.js.org/docs/get-started/frameworks/svelte-vite")
            ],
            Standards =
            [
                "Use Svelte 5 runes ($props, $state, $derived, $effect) for new components; keep legacy stores only where the project already uses them.",
                "Use SvelteKit file-based routes (+page.svelte, +layout.svelte, +server.ts) and load functions for data; keep +page files thin.",
                "Keep styles scoped by default; avoid :global unless integrating third-party styles deliberately.",
                "Guard browser-only APIs in onMount/browser checks; never expose server secrets to client bundles.",
                "Keep components small and accessible; avoid god +page.svelte or deeply nested component logic."
            ],
            Architecture =
            [
                "Routes own page composition; reusable components live under src/lib/components; server-only code lives under src/lib/server.",
                "Use feature folders under src/routes/{feature}/ and colocate feature components under src/lib/features/{feature} when reused.",
                "Put shared runes/stores in src/lib/stores or feature modules, not module-level mutable globals."
            ],
            Tree = """
                src/
                  routes/
                    +layout.svelte
                    +page.svelte
                    {feature}/
                      +page.svelte
                      +page.ts
                      +server.ts
                  lib/
                    components/
                      {ComponentName}/
                        {ComponentName}.svelte
                        {ComponentName}.test.ts
                        {ComponentName}.stories.ts
                        index.ts
                    features/
                    stores/
                    server/
                    utils/
                    styles/
                static/
                tests/
                  e2e/
                """,
            LayoutNotes =
            [
                "SvelteKit apps place reusable components under src/lib/components; each component has its own folder.",
                "Route files stay thin and delegate to components/load functions; server-only modules stay in src/lib/server.",
                "Tests and stories colocate with components; route E2E tests live in tests/e2e."
            ],
            Testing =
            [
                "Unit/component tests: Vitest + @testing-library/svelte with jsdom; test props, events, slots and error states.",
                "Test load functions and form actions with Vitest; use Playwright for SvelteKit routing/SSR flows.",
                "Storybook (@storybook/svelte-vite) for component states and interaction tests.",
                "Run svelte-check to catch template/script type errors."
            ],
            Tooling =
            [
                "svelte-check, Vite build (and SvelteKit's adapter/build command).",
                "ESLint with eslint-plugin-svelte + typescript-eslint; Prettier with prettier-plugin-svelte.",
                "Storybook (@storybook/svelte-vite), Svelte DevTools and Playwright."
            ],
            Validation =
            [
                "svelte-check, ESLint and Prettier checks pass.",
                "Vitest component/route tests and changed Storybook stories pass.",
                "Production build succeeds and E2E smoke test passes."
            ]
        };
    }
}
