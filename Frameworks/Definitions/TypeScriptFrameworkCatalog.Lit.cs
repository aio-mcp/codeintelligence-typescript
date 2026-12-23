using AioMcp.Plugins.CodeIntelligence.Sdk.Frameworks;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks
{
    internal static partial class TypeScriptFrameworkCatalog
    {
        private static FrameworkInput Lit() => new()
        {
            Id = "lit",
            Name = "Lit",
            Description = "Web-components library built on LitElement, reactive properties, shadow DOM and tagged-template rendering.",
            Packages = ["lit", "lit-element", "lit-html"],
            ImportMarkers = ["from \"lit\"", "from 'lit'", "from \"lit/"],
            Tags = ["web-components", "shadow-dom", "custom-elements"],
            Examples =
            [
                "Create a Lit web component folder with test and story",
                "Review Lit reactive properties, events and shadow DOM boundaries",
                "Add @open-wc or Vitest tests and Storybook coverage"
            ],
            References =
            [
                new FrameworkReference("Lit documentation", "https://lit.dev/docs/"),
                new FrameworkReference("Open Web Components testing", "https://open-wc.org/docs/testing/testing-package/"),
                new FrameworkReference("Storybook for Web Components", "https://storybook.js.org/docs/get-started/frameworks/web-components-vite")
            ],
            Standards =
            [
                "Use LitElement + @customElement with kebab-case tag names; define properties with typed decorators/static properties.",
                "Keep styles inside static css tagged templates with :host and CSS custom properties for theming.",
                "Dispatch typed/composed/bubbling events for component outputs; do not reach outside shadow DOM.",
                "Keep components small and accessible; use ARIA roles/labels and keyboard handling where needed.",
                "Guard browser globals for SSR/tests and avoid leaking global document listeners."
            ],
            Architecture =
            [
                "One custom element per folder with its test and story colocated; shared styles/utilities live in src/styles and src/utils.",
                "Keep application-specific composition outside reusable web components; publish components via src/index.ts.",
                "Use CSS custom properties and slots for composition instead of deep DOM manipulation."
            ],
            Tree = """
                src/
                  index.ts
                  components/
                    {ComponentName}/
                      {ComponentName}.ts
                      {ComponentName}.test.ts
                      {ComponentName}.stories.ts
                      index.ts
                  styles/
                  utils/
                public/
                tests/
                  e2e/
                """,
            LayoutNotes =
            [
                "Each web component folder contains its element, tests, story and barrel export.",
                "Styles are encapsulated in shadow DOM; shared design tokens live in src/styles.",
                "Demo/docs pages belong outside src/components to keep the library surface clean."
            ],
            Testing =
            [
                "Unit/component tests: @open-wc/testing + @web/test-runner, or Vitest with jsdom + @testing-library/dom.",
                "Test properties, attributes, events, slots and shadow DOM rendering; use axe where configured.",
                "End-to-end: Playwright for integration in real pages/apps.",
                "Storybook (@storybook/web-components-vite) for states and interactions."
            ],
            Tooling =
            [
                "TypeScript (decorators enabled) and Vite/Web Dev Server build; optional custom-elements-manifest.",
                "ESLint with eslint-plugin-lit, eslint-plugin-lit-a11y and typescript-eslint; Prettier.",
                "Storybook, Open WC testing and Playwright."
            ],
            Validation =
            [
                "ESLint, Prettier and TypeScript checks pass.",
                "Web component tests cover attributes, events and shadow DOM; Storybook stories pass.",
                "Production build succeeds and generated custom elements manifest is updated if used."
            ]
        };
    }
}
