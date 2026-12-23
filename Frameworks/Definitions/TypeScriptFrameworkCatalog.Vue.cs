using AioMcp.Plugins.CodeIntelligence.Sdk.Frameworks;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks
{
    internal static partial class TypeScriptFrameworkCatalog
    {
        private static FrameworkInput Vue() => new()
        {
            Id = "vue",
            Name = "Vue",
            Description = "Progressive JavaScript/TypeScript framework using single-file components, the Composition API, composables and scoped styles.",
            Packages = ["vue"],
            FileExtensions = [".vue"],
            ImportMarkers = ["from \"vue\"", "from 'vue'"],
            Tags = ["sfc", "composition-api", "components", "vite"],
            SkillFileTypes = [".ts", ".tsx", ".vue", ".js", ".jsx"],
            Examples =
            [
                "Create a typed Vue single-file component folder with test and story",
                "Review Vue composables, props/emits and Pinia state boundaries",
                "Add Vitest and Storybook coverage for Vue components"
            ],
            References =
            [
                new FrameworkReference("Vue documentation", "https://vuejs.org/guide/introduction.html"),
                new FrameworkReference("Vue Testing Library", "https://test-utils.vuejs.org/"),
                new FrameworkReference("Storybook for Vue", "https://storybook.js.org/docs/get-started/frameworks/vue3-vite")
            ],
            Standards =
            [
                "Use single-file components with <script setup lang=\"ts\"> and the Composition API for new code.",
                "Declare props and emits with types (defineProps/defineEmits); never mutate props directly.",
                "Extract reusable stateful logic into composables (useX) instead of duplicating lifecycle watchers in components.",
                "Keep components small and focused; use slots and composition instead of deep prop drilling.",
                "Use scoped styles or CSS modules; ensure accessible markup and keyboard behaviour."
            ],
            Architecture =
            [
                "Separate route views (views/ or pages/) from reusable components (components/), and keep shared state in stores/ (Pinia).",
                "Keep API calls in services/ or feature composables; views should compose components and handle routing only.",
                "Group complex features under src/features/{feature} with components/composables/stores colocated."
            ],
            Tree = """
                src/
                  main.ts
                  App.vue
                  components/
                    {ComponentName}/
                      {ComponentName}.vue
                      {ComponentName}.test.ts
                      {ComponentName}.stories.ts
                      index.ts
                  composables/
                    use{Domain}.ts
                  views/                        # or pages/
                    {Page}View.vue
                  router/
                    index.ts
                  stores/
                    {domain}.ts
                  services/
                  assets/
                  styles/
                tests/
                  unit/
                """,
            LayoutNotes =
            [
                "One SFC per component folder with its test and story colocated; index.ts exposes the component.",
                "Views own route-level composition; feature folders own their own components and composables.",
                "Pinia stores are per domain, not one global god store."
            ],
            Testing =
            [
                "Unit/component tests: Vitest + @vue/test-utils or Vue Testing Library with jsdom/happy-dom.",
                "Test composables with Vitest and Pinia with @pinia/testing or createPinia per test.",
                "End-to-end: Playwright or Cypress for routing, forms and critical user journeys.",
                "Storybook (@storybook/vue3-vite) for component states and interaction tests."
            ],
            Tooling =
            [
                "vue-tsc --noEmit for template and script type checking; Vite build.",
                "ESLint with eslint-plugin-vue, typescript-eslint and Prettier.",
                "Storybook (@storybook/vue3-vite), Vue DevTools and Vitest."
            ],
            Validation =
            [
                "vue-tsc, ESLint and Prettier checks pass.",
                "Vitest component/composable tests and changed Storybook stories pass.",
                "Vite production build succeeds."
            ]
        };
    }
}
