using AioMcp.Plugins.CodeIntelligence.Sdk.Frameworks;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks
{
    internal static partial class TypeScriptFrameworkCatalog
    {
        private static FrameworkInput Ember() => new()
        {
            Id = "ember",
            Name = "Ember",
            Description = "Batteries-included framework using Octane Glimmer components, routes/models/controllers, services and Ember CLI tooling.",
            Packages = ["ember-source", "ember-cli"],
            Files = ["ember-cli-build.js", ".ember-cli"],
            FileExtensions = [".hbs"],
            ImportMarkers = ["from \"@glimmer/component\"", "from \"@ember/component\"", "from '@ember/"],
            Tags = ["octane", "glimmer", "components", "routes", "services"],
            SkillFileTypes = [".ts", ".js", ".hbs", ".tsx", ".jsx"],
            Examples =
            [
                "Create an Ember Glimmer component folder with template, test and story",
                "Review Ember routes, services and component boundaries",
                "Add ember-qunit tests and template linting"
            ],
            References =
            [
                new FrameworkReference("Ember documentation", "https://guides.emberjs.com/release/"),
                new FrameworkReference("Ember testing", "https://guides.emberjs.com/release/testing/"),
                new FrameworkReference("Storybook for Ember", "https://storybook.js.org/docs/get-started/frameworks/ember")
            ],
            Standards =
            [
                "Use Octane Glimmer components with co-located templates and @tracked state; avoid legacy observers/computed patterns for new code.",
                "Keep routes thin: load models in route model() hooks and delegate data access to adapters/services.",
                "Use services via @service for shared state; avoid singleton god services.",
                "Use template-lint and accessible semantic markup; no heavy logic inside templates.",
                "Keep controllers minimal; derive state in getters or tracked fields."
            ],
            Architecture =
            [
                "Organise by route/feature under app/{feature}; shared components live under app/components.",
                "Keep app/styles app-wide and avoid component CSS leaking outside its scope.",
                "Scope tests to unit/integration/acceptance folders matching Ember conventions."
            ],
            Tree = """
                app/
                  components/
                    {component-name}/
                      {component-name}.hbs
                      {component-name}.ts
                      {component-name}.test.ts
                      {component-name}.stories.ts
                      index.ts
                  routes/
                    {route}.ts
                  templates/
                    {route}.hbs
                  controllers/
                  models/
                  services/
                  styles/
                tests/
                  unit/
                  integration/
                  acceptance/
                public/
                """,
            LayoutNotes =
            [
                "One Glimmer component per folder with its template, class/test and story colocated.",
                "Route modules own loading/transition logic; templates compose components.",
                "Services are domain-scoped and injected explicitly."
            ],
            Testing =
            [
                "Unit/integration tests: ember-qunit/QUnit with @ember/test-helpers (setupRenderingTest/setupTest).",
                "Test rendered output, actions and tracked state changes; use Mirage or MSW for network boundaries where configured.",
                "End-to-end/acceptance tests with ember-testing or Playwright for critical flows.",
                "Storybook (@storybook/ember) for component states where configured."
            ],
            Tooling =
            [
                "Ember CLI build/test commands from package.json; template-lint (ember-template-lint).",
                "ESLint with Ember/TypeScript plugins and Prettier.",
                "Ember Inspector and Storybook."
            ],
            Validation =
            [
                "ember-template-lint, ESLint and Prettier checks pass.",
                "ember test (focused tests where supported) passes.",
                "Production build succeeds."
            ]
        };
    }
}
