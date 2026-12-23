using AioMcp.Plugins.CodeIntelligence.Sdk.Frameworks;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks
{
    internal static partial class TypeScriptFrameworkCatalog
    {
        private static FrameworkInput Astro() => new()
        {
            Id = "astro",
            Name = "Astro",
            Description = "Content-focused web framework with static-first .astro components, islands architecture and optional server rendering.",
            Packages = ["astro"],
            Files = ["astro.config.mjs", "astro.config.ts", "astro.config.js"],
            FileExtensions = [".astro"],
            ImportMarkers = ["from \"astro:", "from 'astro:"],
            Tags = ["islands", "content", "ssr", "static"],
            SkillFileTypes = [".ts", ".tsx", ".js", ".jsx", ".astro"],
            Examples =
            [
                "Create an Astro component folder with scoped styles and test",
                "Review Astro islands and client hydration boundaries",
                "Add Astro Container API tests and Playwright page tests"
            ],
            References =
            [
                new FrameworkReference("Astro documentation", "https://docs.astro.build/en/getting-started/"),
                new FrameworkReference("Astro testing", "https://docs.astro.build/en/guides/testing/"),
                new FrameworkReference("Astro ESLint", "https://github.com/ota-meshi/eslint-plugin-astro")
            ],
            Standards =
            [
                "Default to static HTML; add a client:* directive only on interactive island components that truly need JavaScript.",
                "Keep frontmatter minimal and typed; move reusable data access into src/lib or content collections.",
                "Use content collections with schemas for structured content instead of ad-hoc markdown parsing.",
                "Scope styles in components; ensure accessible semantic markup and keyboard behaviour.",
                "Avoid god .astro components: split layouts, sections and islands into focused components."
            ],
            Architecture =
            [
                "Pages in src/pages compose layouts and components; layouts in src/layouts; interactive islands live under src/components.",
                "Server endpoints for SSR live under src/pages/api or src/pages/{route}.ts and stay thin, delegating to src/lib services.",
                "Client-exposed environment values must use PUBLIC_ prefix; secrets stay server-only."
            ],
            Tree = """
                astro.config.mjs
                src/
                  pages/
                    index.astro
                    {feature}/
                      index.astro
                  layouts/
                    BaseLayout.astro
                  components/
                    {ComponentName}/
                      {ComponentName}.astro
                      {ComponentName}.test.ts
                      index.ts
                  content/
                    config.ts
                    {collection}/
                  lib/
                  styles/
                public/
                tests/
                  e2e/
                """,
            LayoutNotes =
            [
                "Pages compose layouts and components; interactive islands are isolated components with explicit client directives.",
                "Content collections live in src/content with schema validation in config.ts; shared UI lives in src/components.",
                "Avoid placing business logic in .astro frontmatter—move it to src/lib."
            ],
            Testing =
            [
                "Component tests: Vitest with Astro's Container API (experimental_AstroContainer) to render and assert HTML.",
                "Content collection schema tests with Vitest.",
                "End-to-end: Playwright for pages, routing, islands and forms; visual/a11y checks where configured.",
                "Storybook support for Astro is community/limited; prefer documenting islands in Storybook via their framework and use Playwright for page-level coverage."
            ],
            Tooling =
            [
                "astro check and astro build; Vite-based dev/build pipeline.",
                "ESLint with eslint-plugin-astro + astro-eslint-parser + typescript-eslint; Prettier with prettier-plugin-astro.",
                "Astro DevTools extension and bundle analysis of client islands."
            ],
            Validation =
            [
                "astro check, ESLint and Prettier checks pass.",
                "Vitest Container API tests and Playwright smoke tests pass.",
                "astro build succeeds with intentional island hydration."
            ]
        };
    }
}
