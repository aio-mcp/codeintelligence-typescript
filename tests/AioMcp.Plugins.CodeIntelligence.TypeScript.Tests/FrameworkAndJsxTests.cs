using System.Text.Json;
using System.Text.Json.Nodes;
using AIO.Sdk;
using AIO.Sdk.Capabilities;
using AioMcp.Plugins.CodeIntelligence.Capabilities;
using AioMcp.Plugins.CodeIntelligence.Sdk.Frameworks;
using AioMcp.Plugins.CodeIntelligence.TypeScript.Capabilities;
using AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks;
using Xunit;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Tests
{
    /// <summary>
    /// Verifies JSX/TSX and JSX file support, framework knowledge/skills/capabilities, directory-scoped
    /// component generation and per-workspace framework inspection.
    /// </summary>
    public sealed class FrameworkAndJsxTests
    {
        private const string ButtonTsx = """
            import type { ReactNode } from "react";
            import styles from "./Button.module.css";

            export interface ButtonProps {
              label: string;
              children?: ReactNode;
            }

            /** Primary button component. */
            export function Button({ label, children }: ButtonProps) {
              return (
                <button className={styles.root} type="button">
                  {label}
                  {children}
                </button>
              );
            }

            export const IconButton = ({ label }: { label: string }) => (
              <button aria-label={label} className="icon-button">
                {label}
              </button>
            );
            """;

        private const string CardJsx = """
            import "./Card.css";

            export function Card({ title, children }) {
              return (
                <article className="card">
                  <h2>{title}</h2>
                  <p>Don't panic — it's still JSX.</p>
                  <div>{children}</div>
                </article>
              );
            }

            export const EmptyCard = () => <article className="card">Nothing here yet</article>;
            """;

        private const string AppTsx = """
            import { Button } from "./components/Button/Button";
            import { Card } from "./components/Card/Card";

            export default function App() {
              return (
                <main>
                  <h1>Demo</h1>
                  <Card title="Welcome">It's working</Card>
                  <Button label="Save" />
                </main>
              );
            }
            """;

        /// <summary>Verifies TSX and JSX components parse, read and edit through Code Intelligence.</summary>
        [Fact]
        public async Task Jsx_and_tsx_components_are_parsed_searchable_readable_and_editable()
        {
            using var fixture = new MilestoneFixture();
            fixture.Write("src/components/Button/Button.tsx", ButtonTsx);
            fixture.Write("src/components/Button/Button.module.css", ".root { color: inherit; }\n");
            fixture.Write("src/components/Card/Card.jsx", CardJsx);
            fixture.Write("src/components/Card/Card.css", ".card { display: grid; }\n");
            fixture.Write("src/App.tsx", AppTsx);

            var search = new SearchSymbolsCapability();
            var functions = await fixture.InvokeAsync(search, """{"kind":"function"}""");
            Assert.True(functions.Success, functions.Error);
            var names = functions.Output!["symbols"]!.AsArray()
                .Select(node => node!["name"]!.GetValue<string>())
                .ToList();
            Assert.Contains("Button", names);
            Assert.Contains("IconButton", names);
            Assert.Contains("Card", names);
            Assert.Contains("EmptyCard", names);
            Assert.Contains("App", names);

            var read = new ReadSymbolCapability();
            var button = await fixture.InvokeAsync(
                read,
                """{"path":"src/components/Button/Button.tsx","name":"Button"}""");
            Assert.True(button.Success, button.Error);
            Assert.True(button.Output!["hasComment"]!.GetValue<bool>());
            Assert.Contains("Primary button component.", button.Output["comment"]!["text"]!.GetValue<string>());
            Assert.Contains("<button className={styles.root} type=\"button\">", button.Output["symbolText"]!.GetValue<string>());

            var card = await fixture.InvokeAsync(
                read,
                """{"path":"src/components/Card/Card.jsx","name":"Card"}""");
            Assert.True(card.Success, card.Error);
            Assert.Contains("<article className=\"card\">", card.Output!["symbolText"]!.GetValue<string>());
            Assert.Contains("Don't panic", card.Output["text"]!.GetValue<string>());

            var edit = new EditCodeCapability();
            var rename = await fixture.InvokeAsync(
                edit,
                """{"operation":"rename_symbol","path":"src/components/Card/Card.jsx","name":"EmptyCard","new_name":"NoContentCard"}""");
            Assert.True(rename.Success, rename.Error);
            Assert.Contains("export const NoContentCard", fixture.Read("src/components/Card/Card.jsx"));
            Assert.DoesNotContain("export const EmptyCard", fixture.Read("src/components/Card/Card.jsx"));
        }

        /// <summary>Verifies every framework contributor publishes knowledge, skill and component capability.</summary>
        [Fact]
        public async Task Framework_contributors_publish_standards_skills_and_capabilities()
        {
            var builder = new PluginBuilder();
            new TypeScriptPlugin().Configure(builder);
            var categories = builder.Categories.Select(registration => registration.Descriptor).ToList();

            foreach (var frameworkId in TypeScriptSkillTests.FrameworkIds)
            {
                var contributor = CreateContributor(frameworkId);
                var descriptor = contributor.Describe();
                Assert.Equal(frameworkId, descriptor.Id);
                Assert.Equal("javascript", descriptor.Ecosystem);
                Assert.Contains("typescript", descriptor.Languages);
                Assert.Contains("framework", descriptor.Tags);
                Assert.True(descriptor.Description.Length > 60);
                Assert.Equal($"software.{frameworkId}-engineering", descriptor.CategoryId);

                var detection = contributor.GetDetectionRules();
                Assert.True(detection.Packages.Count + detection.Files.Count + detection.FileExtensions.Count + detection.ImportMarkers.Count > 0,
                    $"{frameworkId} must declare detection signals");

                var knowledge = contributor.GetKnowledge();
                Assert.Equal(4, knowledge.Count);
                Assert.Equal(
                    new[] { FrameworkKnowledgeKind.Standard, FrameworkKnowledgeKind.Pattern, FrameworkKnowledgeKind.Checklist, FrameworkKnowledgeKind.Guideline }.OrderBy(kind => kind),
                    knowledge.Select(item => item.Kind).OrderBy(kind => kind));
                foreach (var item in knowledge)
                {
                    Assert.Contains("## ", item.Content);
                    Assert.Contains("Validation", item.Content);
                    Assert.False(string.IsNullOrWhiteSpace(item.Summary));
                    Assert.False(string.IsNullOrWhiteSpace(item.Title));
                }

                var skill = Assert.Single(contributor.GetSkills());
                Assert.Equal($"{frameworkId}-engineering", skill.Id);
                Assert.Contains("Load only when working with", skill.Description);
                Assert.Contains("## Standards", skill.Instructions);
                Assert.Contains("## Patterns", skill.Instructions);
                Assert.Contains("## Checklists", skill.Instructions);
                Assert.Contains("## Guidelines", skill.Instructions);
                Assert.Contains("## Validation", skill.Instructions);
                Assert.Contains("Directory layout", skill.Instructions);
                Assert.Contains("ESLint", skill.Instructions);
                Assert.Contains("Storybook", skill.Instructions);
                Assert.True(skill.Instructions.Length > 2500, $"{skill.Id} instructions are too short.");

                var capability = Assert.Single(contributor.GetCapabilities());
                Assert.Equal($"codeintelligence.{frameworkId}.component.create", capability.Descriptor.Id);
                Assert.Contains($"{frameworkId}-engineering", capability.Descriptor.Skills);
                Assert.NotNull(capability.Descriptor.InputSchema);
                Assert.Contains(AioPermission.FileSystemRead, capability.Descriptor.Permissions);
                Assert.Contains(AioPermission.FileSystemWrite, capability.Descriptor.Permissions);

                var category = categories.Single(item => item.Id == $"software.{frameworkId}-engineering");
                Assert.Contains($"{frameworkId}-engineering", category.Skills);
                Assert.Contains(capability.Descriptor.Id, category.Capabilities);
            }

            using var fixture = new MilestoneFixture();
            fixture.Write("package.json", """{"name":"demo","dependencies":{"react":"^18.2.0"}}""");
            var frameworkCapability = new FrameworkKnowledgeCapability();
            var knowledgeResult = await fixture.InvokeAsync(frameworkCapability, "{}");
            Assert.True(knowledgeResult.Success, knowledgeResult.Error);
            var frameworkIds = knowledgeResult.Output!["frameworks"]!.AsArray()
                .Select(node => node!["id"]!.GetValue<string>())
                .ToList();
            foreach (var expected in TypeScriptSkillTests.FrameworkIds)
            {
                Assert.Contains(expected, frameworkIds);
            }

            Assert.Contains("react", knowledgeResult.Output["detectedFrameworks"]!.AsArray().Select(node => node!.GetValue<string>()));
            var react = knowledgeResult.Output["frameworks"]!.AsArray()
                .Select(node => node!.AsObject())
                .Single(node => node["id"]!.GetValue<string>() == "react");
            Assert.Equal(4, react["knowledgeCount"]!.GetValue<int>());
            Assert.Equal("react-engineering", Assert.Single(react["skills"]!.AsArray())!.GetValue<string>());

            var filtered = await fixture.InvokeAsync(frameworkCapability, """{"framework":"vue","kind":"stance"}""");
            Assert.False(filtered.Success);
            Assert.Equal("invalid_arguments", filtered.ErrorCode);

            var vueStandard = await fixture.InvokeAsync(frameworkCapability, """{"framework":"vue","kind":"standard"}""");
            Assert.True(vueStandard.Success, vueStandard.Error);
            var vue = Assert.Single(vueStandard.Output!["frameworks"]!.AsArray())!.AsObject();
            Assert.Equal("vue-standards", Assert.Single(vue["knowledge"]!.AsArray())!["id"]!.GetValue<string>());
        }

        /// <summary>Verifies framework component capabilities generate scoped component folders for all frameworks.</summary>
        [Fact]
        public async Task Framework_component_capabilities_scaffold_scoped_components_for_all_frameworks()
        {
            using var fixture = new MilestoneFixture();
            var builder = new PluginBuilder();
            new TypeScriptPlugin().Configure(builder);
            var registrations = builder.Capabilities.ToDictionary(
                registration => registration.Descriptor.Id,
                StringComparer.OrdinalIgnoreCase);

            var cases = new (string Id, string Scope, string MainFile, string Marker, bool Story)[]
            {
                ("react", "packages/web", "src/components/Card/Card.tsx", "export function Card", true),
                ("nextjs", "apps/next", "src/components/Card/Card.tsx", "export function Card", true),
                ("vue", "packages/admin", "src/components/Card/Card.vue", "<script setup lang=\"ts\">", true),
                ("nuxt", "apps/nuxt", "components/Card/Card.vue", "<script setup lang=\"ts\">", true),
                ("angular", "apps/angular", "src/app/components/card/card.component.ts", "@Component", true),
                ("solidjs", "packages/solid", "src/components/Card/Card.tsx", "Component<CardProps>", true),
                ("svelte", "apps/svelte", "src/lib/components/Card/Card.svelte", "$props()", true),
                ("astro", "apps/astro", "src/components/Card/Card.astro", "Astro.props", false),
                ("preact", "packages/preact", "src/components/Card/Card.tsx", "from \"preact\"", true),
                ("ember", "apps/ember", "app/components/card/card.hbs", "{{@title}}", true),
                ("qwik", "apps/qwik", "src/components/Card/Card.tsx", "component$", false),
                ("remix", "apps/remix", "src/components/Card/Card.tsx", "export function Card", true),
                ("lit", "packages/lit", "src/components/Card/Card.ts", "@customElement(\"card\")", true)
            };

            foreach (var item in cases)
            {
                fixture.Write($"{item.Scope}/.keep", string.Empty);
                var registration = registrations[$"codeintelligence.{item.Id}.component.create"];
                var invocation = CreateInvocation(
                    registration.Descriptor.Id,
                    $$"""{"name":"Card","directory":"{{item.Scope}}","tests":true,"storybook":true}""",
                    fixture.RootPath);
                var result = await registration.Handler(invocation, CancellationToken.None);
                Assert.True(result.Success, $"{item.Id}: {result.Error}");
                var files = result.Output!["files"]!.AsArray().Select(node => node!.GetValue<string>()).ToList();
                var mainPath = $"{item.Scope}/{item.MainFile}";
                Assert.Contains(mainPath, files);
                var content = fixture.Read(mainPath);
                Assert.Contains(item.Marker, content);
                Assert.Contains(files, path => path.EndsWith(".test.ts", StringComparison.Ordinal) ||
                                               path.EndsWith(".test.tsx", StringComparison.Ordinal) ||
                                               path.EndsWith(".test.jsx", StringComparison.Ordinal) ||
                                               path.EndsWith(".spec.ts", StringComparison.Ordinal) ||
                                               path.EndsWith("-test.ts", StringComparison.Ordinal));
                if (item.Story)
                {
                    Assert.Contains(files, path => path.Contains(".stories.", StringComparison.Ordinal));
                }
                else
                {
                    Assert.DoesNotContain(files, path => path.Contains(".stories.", StringComparison.Ordinal));
                    Assert.NotEmpty(result.Output["notes"]!.AsArray());
                }

                Assert.Contains(files, path => path.EndsWith("/index.ts", StringComparison.Ordinal) || path.EndsWith("/index.js", StringComparison.Ordinal));
                Assert.True(files.All(path => path.StartsWith(item.Scope + "/", StringComparison.Ordinal)), string.Join(", ", files));
            }

            // React options: JS + SCSS + storybook + missing style import should generate JSX/SCSS files.
            fixture.Write("packages/web/.keep", string.Empty);
            var reactCapability = registrations["codeintelligence.react.component.create"];
            var jsResult = await reactCapability.Handler(
                CreateInvocation(
                    reactCapability.Descriptor.Id,
                    """{"name":"UserCard","directory":"packages/web","language":"js","style":"scss","storybook":true}""",
                    fixture.RootPath),
                CancellationToken.None);
            Assert.True(jsResult.Success, jsResult.Error);
            var jsFiles = jsResult.Output!["files"]!.AsArray().Select(node => node!.GetValue<string>()).ToList();
            Assert.Contains("packages/web/src/components/UserCard/UserCard.jsx", jsFiles);
            Assert.Contains("packages/web/src/components/UserCard/UserCard.scss", jsFiles);
            Assert.Contains("packages/web/src/components/UserCard/UserCard.test.jsx", jsFiles);
            Assert.Contains("packages/web/src/components/UserCard/UserCard.stories.jsx", jsFiles);
            Assert.Contains("packages/web/src/components/UserCard/index.js", jsFiles);
            var userCard = fixture.Read("packages/web/src/components/UserCard/UserCard.jsx");
            Assert.Contains("import \"./UserCard.scss\";", userCard);
            Assert.DoesNotContain("interface UserCardProps", userCard);

            // Validation and scope errors.
            var angular = registrations["codeintelligence.angular.component.create"];
            var angularJs = await angular.Handler(
                CreateInvocation(angular.Descriptor.Id, """{"name":"Card","directory":"apps/angular","language":"js"}""", fixture.RootPath),
                CancellationToken.None);
            Assert.False(angularJs.Success);
            Assert.Equal("invalid_arguments", angularJs.ErrorCode);

            var badName = await reactCapability.Handler(
                CreateInvocation(reactCapability.Descriptor.Id, """{"name":"bad-name"}""", fixture.RootPath),
                CancellationToken.None);
            Assert.False(badName.Success);
            Assert.Equal("invalid_arguments", badName.ErrorCode);

            var badStyle = await reactCapability.Handler(
                CreateInvocation(reactCapability.Descriptor.Id, """{"name":"GoodName","style":"stylus"}""", fixture.RootPath),
                CancellationToken.None);
            Assert.False(badStyle.Success);
            Assert.Equal("invalid_arguments", badStyle.ErrorCode);

            var missingScope = await reactCapability.Handler(
                CreateInvocation(reactCapability.Descriptor.Id, """{"name":"GoodName","directory":"apps/missing"}""", fixture.RootPath),
                CancellationToken.None);
            Assert.False(missingScope.Success);
            Assert.Equal("directory_not_found", missingScope.ErrorCode);

            var traversal = await reactCapability.Handler(
                CreateInvocation(reactCapability.Descriptor.Id, """{"name":"GoodName","directory":"packages/web","output_path":"../../escape"}""", fixture.RootPath),
                CancellationToken.None);
            Assert.False(traversal.Success);
            Assert.Equal("path_outside_project", traversal.ErrorCode);

            var exists = await reactCapability.Handler(
                CreateInvocation(reactCapability.Descriptor.Id, """{"name":"UserCard","directory":"packages/web","language":"js","style":"scss"}""", fixture.RootPath),
                CancellationToken.None);
            Assert.False(exists.Success);
            Assert.Equal("file_exists", exists.ErrorCode);
        }

        /// <summary>Verifies project inspection scopes frameworks and framework skills to workspace packages.</summary>
        [Fact]
        public async Task Project_inspect_scopes_frameworks_and_framework_skills_per_workspace_directory()
        {
            using var fixture = new MilestoneFixture();
            fixture.Write("package.json", """{"name":"monorepo","private":true,"workspaces":["packages/*","apps/*"]}""");
            fixture.Write("packages/web/package.json", """
                {
                  "name": "@demo/web",
                  "dependencies": { "react": "^18.2.0", "vite": "^5.0.0" },
                  "devDependencies": { "vitest": "^2.0.0" }
                }
                """);
            fixture.Write("packages/web/src/components/Button/Button.stories.tsx", "export default {};\n");
            fixture.Write("packages/admin/package.json", """
                {
                  "name": "@demo/admin",
                  "dependencies": { "vue": "^3.4.0" }
                }
                """);
            fixture.Write("packages/solid/package.json", """
                {
                  "name": "@demo/solid",
                  "dependencies": { "solid-js": "^1.9.0" }
                }
                """);
            fixture.Write("apps/next/package.json", """
                {
                  "name": "@demo/next",
                  "dependencies": { "next": "^15.0.0" }
                }
                """);
            fixture.Write("apps/next/next.config.ts", "export default {};\n");

            var capability = new TypeScriptProjectInspectCapability();
            var result = await fixture.InvokeAsync(capability, "{}");
            Assert.True(result.Success, result.Error);
            Assert.Equal(5, result.Output!["projectCount"]!.GetValue<int>());

            var projects = result.Output["projects"]!.AsArray().Select(node => node!.AsObject()).ToList();
            var web = projects.Single(project => project["path"]!.GetValue<string>() == "packages/web/package.json");
            Assert.Contains("react", web["frameworks"]!.AsArray().Select(node => node!.GetValue<string>()));
            Assert.Contains("vite", web["frameworks"]!.AsArray().Select(node => node!.GetValue<string>()));
            Assert.Contains("react-engineering", web["frameworkSkills"]!.AsArray().Select(node => node!.GetValue<string>()));
            Assert.Contains("vitest", web["testFrameworks"]!.AsArray().Select(node => node!.GetValue<string>()));

            var admin = projects.Single(project => project["path"]!.GetValue<string>() == "packages/admin/package.json");
            Assert.Contains("vue", admin["frameworks"]!.AsArray().Select(node => node!.GetValue<string>()));
            Assert.Contains("vue-engineering", admin["frameworkSkills"]!.AsArray().Select(node => node!.GetValue<string>()));
            Assert.DoesNotContain("react", admin["frameworks"]!.AsArray().Select(node => node!.GetValue<string>()));

            var solid = projects.Single(project => project["path"]!.GetValue<string>() == "packages/solid/package.json");
            Assert.Contains("solidjs", solid["frameworks"]!.AsArray().Select(node => node!.GetValue<string>()));
            Assert.Contains("solidjs-engineering", solid["frameworkSkills"]!.AsArray().Select(node => node!.GetValue<string>()));

            var next = projects.Single(project => project["path"]!.GetValue<string>() == "apps/next/package.json");
            Assert.Contains("nextjs", next["frameworks"]!.AsArray().Select(node => node!.GetValue<string>()));
            Assert.Contains("nextjs-engineering", next["frameworkSkills"]!.AsArray().Select(node => node!.GetValue<string>()));

            var root = projects.Single(project => project["path"]!.GetValue<string>() == "package.json");
            Assert.True(root["isWorkspaceRoot"]!.GetValue<bool>());
            Assert.Empty(root["frameworkSkills"]!.AsArray());

            var analysis = result.Output["analysis"]!.AsObject();
            Assert.True(analysis["isMonorepo"]!.GetValue<bool>());
            var frameworkProjects = analysis["frameworkProjects"]!.AsObject();
            Assert.Contains("packages/web/package.json", frameworkProjects["react"]!.AsArray().Select(node => node!.GetValue<string>()));
            Assert.Contains("packages/admin/package.json", frameworkProjects["vue"]!.AsArray().Select(node => node!.GetValue<string>()));
            Assert.Contains("packages/solid/package.json", frameworkProjects["solidjs"]!.AsArray().Select(node => node!.GetValue<string>()));
            Assert.Contains("apps/next/package.json", frameworkProjects["nextjs"]!.AsArray().Select(node => node!.GetValue<string>()));
        }

        private static IFrameworkContributor CreateContributor(string id) => id switch
        {
            "react" => new ReactFrameworkContributor(),
            "nextjs" => new NextJsFrameworkContributor(),
            "vue" => new VueFrameworkContributor(),
            "nuxt" => new NuxtFrameworkContributor(),
            "angular" => new AngularFrameworkContributor(),
            "solidjs" => new SolidJsFrameworkContributor(),
            "svelte" => new SvelteFrameworkContributor(),
            "astro" => new AstroFrameworkContributor(),
            "preact" => new PreactFrameworkContributor(),
            "ember" => new EmberFrameworkContributor(),
            "qwik" => new QwikFrameworkContributor(),
            "remix" => new RemixFrameworkContributor(),
            "lit" => new LitFrameworkContributor(),
            _ => throw new ArgumentOutOfRangeException(nameof(id), id, "Unknown framework id")
        };

        private static CapabilityInvocation CreateInvocation(string capabilityId, string json, string root)
        {
            using var document = JsonDocument.Parse(json);
            return new CapabilityInvocation
            {
                ExecutionId = "exec_test",
                CapabilityId = capabilityId,
                Arguments = document.RootElement.Clone(),
                Services = new TestPluginContext(root),
                Execution = null!
            };
        }

        private sealed class MilestoneFixture : IDisposable
        {
            private readonly string _root;

            public MilestoneFixture()
            {
                _ = typeof(TypeScriptPlugin).Assembly;
                _root = Path.Combine(Path.GetTempPath(), "aio-typescript-frameworks-" + Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(_root);
            }

            public string RootPath => _root;

            public void Write(string relativePath, string content)
            {
                var fullPath = Path.Combine(_root, relativePath);
                Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
                File.WriteAllText(fullPath, content);
            }

            public string Read(string relativePath) => File.ReadAllText(Path.Combine(_root, relativePath));

            public async Task<CapabilityResult> InvokeAsync(ICapability capability, string json)
            {
                using var document = JsonDocument.Parse(json);
                var invocation = new CapabilityInvocation
                {
                    ExecutionId = "exec_test",
                    CapabilityId = capability.Describe().Id,
                    Arguments = document.RootElement.Clone(),
                    Services = new TestPluginContext(_root),
                    Execution = null!
                };
                return await capability.ExecuteAsync(invocation, CancellationToken.None);
            }

            public void Dispose()
            {
                try
                {
                    Directory.Delete(_root, recursive: true);
                }
                catch (IOException)
                {
                }
            }
        }
    }
}
