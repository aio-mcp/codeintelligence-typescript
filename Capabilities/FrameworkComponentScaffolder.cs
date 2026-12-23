using System.Text.Json;
using System.Text.Json.Nodes;
using AIO.Sdk;
using AIO.Sdk.Capabilities;
using AioMcp.Plugins.CodeIntelligence.Sdk.Frameworks;
using AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Capabilities
{
    /// <summary>
    /// Shared component-creation capability implementation for every supported framework. Generates
    /// idiomatic, colocated component folders scoped to a workspace/package directory. It only writes
    /// deterministic templates; it does not implement a framework parser.
    /// </summary>
    internal static class FrameworkComponentScaffolder
    {
        private const string TsLanguage = "ts";
        private const string JsLanguage = "js";

        private static readonly HashSet<string> AllowedStyles = new(StringComparer.OrdinalIgnoreCase)
        {
            "module.css", "module.scss", "module.less", "css", "scss", "less", "tailwind", "none"
        };

        internal static string CapabilityId(string frameworkId) =>
            $"codeintelligence.{frameworkId}.component.create";

        internal static string SkillId(string frameworkId) => $"{frameworkId}-engineering";

        internal static CapabilityDescriptor DescribeCapability(FrameworkDescriptor descriptor, string skillId)
        {
            var frameworkDisplay = descriptor.Name;
            return new CapabilityDescriptor
            {
                Id = CapabilityId(descriptor.Id),
                Name = $"Create {frameworkDisplay} Component",
                Description =
                    $"Creates a focused, directory-scoped {frameworkDisplay} component folder using framework conventions (component, styles, index barrel, optional framework-appropriate test and Storybook story). " +
                    "Use `directory` to scope generation to a workspace/package (for example apps/web or packages/admin) and `output_path` to override the component folder. " +
                    "Does not parse framework source; use Code Intelligence symbol/search/edit capabilities for inspection and existing code edits.",
                Tags = ["javascript", "typescript", descriptor.Id, "framework", "component", "scaffold", "code.generate"],
                Categories = ["typescript", "javascript", "codeintelligence", $"software.{descriptor.Id}-engineering"],
                Inputs = ["project"],
                Outputs = ["files"],
                Skills = [skillId],
                Permissions = [AioPermission.FileSystemRead, AioPermission.FileSystemWrite],
                InputSchema = JsonNode.Parse(
                    """
                    {
                      "type": "object",
                      "properties": {
                        "name": {
                          "type": "string",
                          "description": "Component name in PascalCase (for example UserCard). Must be a valid identifier."
                        },
                        "directory": {
                          "type": "string",
                          "description": "Optional workspace/package directory relative to the project root (for example packages/web). Defaults to the project root. Keeps framework work scoped to its owning directory."
                        },
                        "output_path": {
                          "type": "string",
                          "description": "Optional component folder path relative to the directory scope. Defaults to the framework convention (for example src/components/UserCard)."
                        },
                        "language": {
                          "type": "string",
                          "enum": ["ts", "js"],
                          "description": "Use TypeScript (ts, default) or JavaScript (js) templates."
                        },
                        "style": {
                          "type": "string",
                          "enum": ["module.css", "module.scss", "module.less", "css", "scss", "less", "tailwind", "none"],
                          "description": "Styling strategy. Defaults to the framework's conventional style (typically module.css or css; Angular uses scss)."
                        },
                        "tests": {
                          "type": "boolean",
                          "description": "Create a framework-appropriate component test file. Defaults to true."
                        },
                        "storybook": {
                          "type": "boolean",
                          "description": "Create a Storybook story where the framework supports it. Defaults to false."
                        },
                        "index": {
                          "type": "boolean",
                          "description": "Create an index barrel file in the component folder. Defaults to true."
                        }
                      },
                      "required": ["name"],
                      "additionalProperties": false
                    }
                    """),
                OutputSchema = JsonNode.Parse(
                    """
                    {
                      "type": "object",
                      "properties": {
                        "framework": { "type": "string" },
                        "componentName": { "type": "string" },
                        "directory": { "type": "string" },
                        "componentDirectory": { "type": "string" },
                        "language": { "type": "string" },
                        "style": { "type": "string" },
                        "files": { "type": "array", "items": { "type": "string" } },
                        "notes": { "type": "array", "items": { "type": "string" } }
                      },
                      "required": ["framework", "componentName", "directory", "componentDirectory", "files"]
                    }
                    """)
            };
        }

        internal static CapabilityHandler CreateHandler(string frameworkId) =>
            (invocation, cancellationToken) => CreateAsync(frameworkId, invocation, cancellationToken);

        internal static async Task<CapabilityResult> CreateAsync(
            string frameworkId,
            CapabilityInvocation invocation,
            CancellationToken cancellationToken)
        {
            if (!TypeScriptFrameworkCatalog.Has(frameworkId))
            {
                return CapabilityResult.Fail($"Unknown framework '{frameworkId}'.", "framework_not_found");
            }

            string name;
            string? directoryArgument;
            string? outputPathArgument;
            string languageArgument;
            string styleArgument;
            bool includeTests;
            bool includeStorybook;
            bool includeIndex;
            try
            {
                var arguments = invocation.Arguments;
                name = CapabilityArguments.GetRequiredString(arguments, "name");
                directoryArgument = CapabilityArguments.GetOptionalString(arguments, "directory");
                outputPathArgument = CapabilityArguments.GetOptionalString(arguments, "output_path");
                languageArgument = (CapabilityArguments.GetOptionalString(arguments, "language") ?? TsLanguage).Trim().ToLowerInvariant();
                styleArgument = (CapabilityArguments.GetOptionalString(arguments, "style") ?? DefaultStyle(frameworkId)).Trim().ToLowerInvariant();
                includeTests = CapabilityArguments.GetOptionalBool(arguments, "tests", true);
                includeStorybook = CapabilityArguments.GetOptionalBool(arguments, "storybook", false);
                includeIndex = CapabilityArguments.GetOptionalBool(arguments, "index", true);
            }
            catch (ArgumentException ex)
            {
                return CapabilityResult.Fail(ex.Message, "invalid_arguments");
            }

            if (!IsValidComponentName(name))
            {
                return CapabilityResult.Fail(
                    "Argument 'name' must be a PascalCase identifier such as UserCard.",
                    "invalid_arguments");
            }

            var isTs = languageArgument switch
            {
                "ts" or "typescript" => true,
                "js" or "javascript" => false,
                _ => (bool?)null
            };
            if (isTs is null)
            {
                return CapabilityResult.Fail("Argument 'language' must be 'ts' or 'js'.", "invalid_arguments");
            }

            if (frameworkId == "angular" && isTs == false)
            {
                return CapabilityResult.Fail("Angular components require TypeScript; use language 'ts'.", "invalid_arguments");
            }

            if (!AllowedStyles.Contains(styleArgument))
            {
                return CapabilityResult.Fail(
                    "Argument 'style' must be one of module.css, module.scss, module.less, css, scss, less, tailwind or none.",
                    "invalid_arguments");
            }

            var project = invocation.Services.Project;
            var projectRoot = NormalizePath(Path.GetFullPath(project.RootPath));
            string scopeRoot;
            try
            {
                scopeRoot = string.IsNullOrWhiteSpace(directoryArgument)
                    ? projectRoot
                    : NormalizePath(Path.GetFullPath(project.ResolvePath(directoryArgument.Trim())));
            }
            catch (UnauthorizedAccessException ex)
            {
                return CapabilityResult.Fail(ex.Message, "path_outside_project");
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
            {
                return CapabilityResult.Fail(ex.Message, "invalid_path");
            }

            if (!IsWithinRoot(projectRoot, scopeRoot))
            {
                return CapabilityResult.Fail("The directory scope must stay inside the project root.", "path_outside_project");
            }

            if (!Directory.Exists(scopeRoot))
            {
                return CapabilityResult.Fail(
                    $"Directory scope '{directoryArgument}' was not found. Create or choose an existing workspace/package directory.",
                    "directory_not_found");
            }

            var outputPath = string.IsNullOrWhiteSpace(outputPathArgument)
                ? DefaultOutputPath(frameworkId, name)
                : outputPathArgument.Trim().Replace('\\', '/');
            if (Path.IsPathRooted(outputPath))
            {
                return CapabilityResult.Fail("Argument 'output_path' must be relative to the directory scope.", "invalid_arguments");
            }

            string componentDirectory;
            try
            {
                componentDirectory = NormalizePath(Path.GetFullPath(Path.Combine(scopeRoot, outputPath)));
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
            {
                return CapabilityResult.Fail(ex.Message, "invalid_path");
            }

            if (!IsWithinRoot(projectRoot, componentDirectory) || !IsWithinRoot(scopeRoot, componentDirectory))
            {
                return CapabilityResult.Fail("The component folder must stay inside the directory scope and project root.", "path_outside_project");
            }

            var notes = new List<string>();
            var files = BuildFiles(frameworkId, name, styleArgument, isTs == true, includeTests, includeStorybook, includeIndex, notes);
            var written = new List<string>();
            foreach (var file in files)
            {
                var fullPath = NormalizePath(Path.GetFullPath(Path.Combine(componentDirectory, file.Name)));
                if (!IsWithinRoot(componentDirectory, fullPath))
                {
                    return CapabilityResult.Fail($"Generated file path '{file.Name}' escapes the component directory.", "path_outside_project");
                }

                if (File.Exists(fullPath))
                {
                    return CapabilityResult.Fail(
                        $"Target file '{RelativePath(projectRoot, fullPath)}' already exists; choose another name, output_path or directory.",
                        "file_exists");
                }
            }

            try
            {
                Directory.CreateDirectory(componentDirectory);
                foreach (var file in files)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var fullPath = Path.Combine(componentDirectory, file.Name);
                    Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
                    await File.WriteAllTextAsync(fullPath, file.Content, cancellationToken).ConfigureAwait(false);
                    written.Add(RelativePath(projectRoot, fullPath));
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return CapabilityResult.Fail($"Could not write generated component files: {ex.Message}", "file_write_failed");
            }

            var payload = new JsonObject
            {
                ["framework"] = frameworkId,
                ["componentName"] = name,
                ["directory"] = RelativePath(projectRoot, scopeRoot),
                ["componentDirectory"] = RelativePath(projectRoot, componentDirectory),
                ["language"] = isTs == true ? TsLanguage : JsLanguage,
                ["style"] = styleArgument,
                ["files"] = new JsonArray(written.Select(path => (JsonNode?)path).ToArray()),
                ["notes"] = new JsonArray(notes.Select(note => (JsonNode?)note).ToArray())
            };
            return CapabilityResult.Ok(payload);
        }

        private static string DefaultStyle(string frameworkId) => frameworkId switch
        {
            "angular" => "scss",
            "react" or "nextjs" or "remix" or "preact" or "solidjs" or "qwik" => "module.css",
            _ => "css"
        };

        private static string DefaultOutputPath(string frameworkId, string name)
        {
            var kebab = ToKebabCase(name);
            return frameworkId switch
            {
                "angular" => $"src/app/components/{kebab}",
                "svelte" => $"src/lib/components/{name}",
                "nuxt" => $"components/{name}",
                "ember" => $"app/components/{kebab}",
                _ => $"src/components/{name}"
            };
        }

        private static List<ScaffoldFile> BuildFiles(
            string frameworkId,
            string name,
            string style,
            bool isTs,
            bool tests,
            bool storybook,
            bool index,
            List<string> notes)
        {
            return frameworkId switch
            {
                "react" or "nextjs" or "remix" => BuildReactFamily(frameworkId, name, style, isTs, tests, storybook, index, notes),
                "preact" => BuildPreact(frameworkId, name, style, isTs, tests, storybook, index, notes),
                "solidjs" => BuildSolid(frameworkId, name, style, isTs, tests, storybook, index, notes),
                "vue" or "nuxt" => BuildVue(frameworkId, name, style, isTs, tests, storybook, index, notes),
                "angular" => BuildAngular(frameworkId, name, style, isTs, tests, storybook, index, notes),
                "svelte" => BuildSvelte(frameworkId, name, style, isTs, tests, storybook, index, notes),
                "astro" => BuildAstro(frameworkId, name, style, isTs, tests, storybook, index, notes),
                "qwik" => BuildQwik(frameworkId, name, style, isTs, tests, storybook, index, notes),
                "lit" => BuildLit(frameworkId, name, style, isTs, tests, storybook, index, notes),
                "ember" => BuildEmber(frameworkId, name, style, isTs, tests, storybook, index, notes),
                _ => []
            };
        }

        private static List<ScaffoldFile> BuildReactFamily(
            string frameworkId,
            string name,
            string style,
            bool isTs,
            bool tests,
            bool storybook,
            bool index,
            List<string> notes)
        {
            var files = new List<ScaffoldFile>();
            var ext = isTs ? "tsx" : "jsx";
            var kebab = ToKebabCase(name);
            var styleInfo = StyleInfo.Create(frameworkId, name, style, isTs);
            var classNameExpr = styleInfo.ClassNameExpression("className");
            var component = new System.Text.StringBuilder();
            if (isTs)
            {
                component.AppendLine("import type { ReactNode } from \"react\";");
            }

            if (styleInfo.ImportLine is not null)
            {
                component.AppendLine(styleInfo.ImportLine);
            }

            component.AppendLine();
            if (isTs)
            {
                component.AppendLine($"export interface {name}Props {{");
                component.AppendLine("  title?: string;");
                component.AppendLine("  className?: string;");
                component.AppendLine("  children?: ReactNode;");
                component.AppendLine("}");
                component.AppendLine();
                component.AppendLine($"export function {name}({{ title = \"{name}\", className, children }}: {name}Props) {{");
            }
            else
            {
                component.AppendLine($"export function {name}({{ title = \"{name}\", className, children }}) {{");
            }

            component.AppendLine("  return (");
            component.AppendLine($"    <section className={{{classNameExpr}}}>");
            component.AppendLine("      <h2>{title}</h2>");
            component.AppendLine("      {children}");
            component.AppendLine("    </section>");
            component.AppendLine("  );");
            component.AppendLine("}");
            if (styleInfo.StyleFile is not null)
            {
                files.Add(styleInfo.StyleFile);
            }

            files.Add(new ScaffoldFile($"{name}.{ext}", component.ToString()));
            if (tests)
            {
                files.Add(new ScaffoldFile($"{name}.test.{ext}", BuildReactTest(frameworkId, name)));
            }

            if (storybook)
            {
                var storyPackage = frameworkId switch
                {
                    "nextjs" => "@storybook/nextjs-vite",
                    _ => "@storybook/react-vite"
                };
                files.Add(new ScaffoldFile($"{name}.stories.{ext}", BuildReactStory(name, storyPackage)));
            }

            if (index)
            {
                files.Add(new ScaffoldFile(isTs ? "index.ts" : "index.js", $"export * from \"./{name}\";\n"));
            }

            return files;
        }

        private static List<ScaffoldFile> BuildPreact(
            string frameworkId,
            string name,
            string style,
            bool isTs,
            bool tests,
            bool storybook,
            bool index,
            List<string> notes)
        {
            var files = new List<ScaffoldFile>();
            var ext = isTs ? "tsx" : "jsx";
            var styleInfo = StyleInfo.Create(frameworkId, name, style, isTs);
            var classNameExpr = styleInfo.ClassNameExpression("className");
            var component = new System.Text.StringBuilder();
            if (isTs)
            {
                component.AppendLine("import type { ComponentChildren } from \"preact\";");
            }

            if (styleInfo.ImportLine is not null)
            {
                component.AppendLine(styleInfo.ImportLine);
            }

            component.AppendLine();
            if (isTs)
            {
                component.AppendLine($"export interface {name}Props {{");
                component.AppendLine("  title?: string;");
                component.AppendLine("  className?: string;");
                component.AppendLine("  children?: ComponentChildren;");
                component.AppendLine("}");
                component.AppendLine();
                component.AppendLine($"export function {name}({{ title = \"{name}\", className, children }}: {name}Props) {{");
            }
            else
            {
                component.AppendLine($"export function {name}({{ title = \"{name}\", className, children }}) {{");
            }

            component.AppendLine("  return (");
            component.AppendLine($"    <section className={{{classNameExpr}}}>");
            component.AppendLine("      <h2>{title}</h2>");
            component.AppendLine("      {children}");
            component.AppendLine("    </section>");
            component.AppendLine("  );");
            component.AppendLine("}");
            if (styleInfo.StyleFile is not null)
            {
                files.Add(styleInfo.StyleFile);
            }

            files.Add(new ScaffoldFile($"{name}.{ext}", component.ToString()));
            if (tests)
            {
                var test = $$"""
                    import { render, screen } from "@testing-library/preact";
                    import { describe, expect, it } from "vitest";
                    import { {{name}} } from "./{{name}}";

                    describe("{{name}}", () => {
                      it("renders its title", () => {
                        render(<{{name}} />);
                        expect(screen.getByText("{{name}}")).toBeTruthy();
                      });
                    });
                    """;
                files.Add(new ScaffoldFile($"{name}.test.{ext}", test + "\n"));
            }

            if (storybook)
            {
                files.Add(new ScaffoldFile($"{name}.stories.{ext}", BuildReactStory(name, "@storybook/preact-vite")));
            }

            if (index)
            {
                files.Add(new ScaffoldFile(isTs ? "index.ts" : "index.js", $"export * from \"./{name}\";\n"));
            }

            return files;
        }

        private static List<ScaffoldFile> BuildSolid(
            string frameworkId,
            string name,
            string style,
            bool isTs,
            bool tests,
            bool storybook,
            bool index,
            List<string> notes)
        {
            var files = new List<ScaffoldFile>();
            var ext = isTs ? "tsx" : "jsx";
            var styleInfo = StyleInfo.Create(frameworkId, name, style, isTs);
            var classNameExpr = styleInfo.ClassNameExpression("props.class");
            var component = new System.Text.StringBuilder();
            if (isTs)
            {
                component.AppendLine("import type { Component, JSX } from \"solid-js\";");
            }

            if (styleInfo.ImportLine is not null)
            {
                component.AppendLine(styleInfo.ImportLine);
            }

            component.AppendLine();
            if (isTs)
            {
                component.AppendLine($"export interface {name}Props {{");
                component.AppendLine("  title?: string;");
                component.AppendLine("  class?: string;");
                component.AppendLine("  children?: JSX.Element;");
                component.AppendLine("}");
                component.AppendLine();
                component.AppendLine($"export const {name}: Component<{name}Props> = (props) => {{");
            }
            else
            {
                component.AppendLine($"export function {name}(props) {{");
            }

            component.AppendLine("  return (");
            component.AppendLine($"    <section class={{{classNameExpr}}}>");
            component.AppendLine($"      <h2>{{props.title ?? \"{name}\"}}</h2>");
            component.AppendLine("      {props.children}");
            component.AppendLine("    </section>");
            component.AppendLine("  );");
            component.AppendLine("}");
            if (styleInfo.StyleFile is not null)
            {
                files.Add(styleInfo.StyleFile);
            }

            files.Add(new ScaffoldFile($"{name}.{ext}", component.ToString()));
            if (tests)
            {
                var test = $$"""
                    import { render } from "@solidjs/testing-library";
                    import { describe, expect, it } from "vitest";
                    import { {{name}} } from "./{{name}}";

                    describe("{{name}}", () => {
                      it("renders its title", () => {
                        const result = render(() => <{{name}} />);
                        expect(result.getByText("{{name}}")).toBeTruthy();
                      });
                    });
                    """;
                files.Add(new ScaffoldFile($"{name}.test.{ext}", test + "\n"));
            }

            if (storybook)
            {
                files.Add(new ScaffoldFile($"{name}.stories.{ext}", BuildReactStory(name, "storybook-solidjs-vite")));
            }

            if (index)
            {
                files.Add(new ScaffoldFile(isTs ? "index.ts" : "index.js", $"export * from \"./{name}\";\n"));
            }

            return files;
        }

        private static string BuildReactTest(string frameworkId, string name)
        {
            return $$"""
                import { render, screen } from "@testing-library/react";
                import { describe, expect, it } from "vitest";
                import { {{name}} } from "./{{name}}";

                describe("{{name}}", () => {
                  it("renders its title", () => {
                    render(<{{name}} />);
                    expect(screen.getByText("{{name}}")).toBeTruthy();
                  });
                });
                """ + "\n";
        }

        private static string BuildReactStory(string name, string storybookPackage)
        {
            return $$"""
                import type { Meta, StoryObj } from "{{storybookPackage}}";
                import { {{name}} } from "./{{name}}";

                const meta = {
                  title: "Components/{{name}}",
                  component: {{name}},
                  args: { title: "{{name}}" },
                } satisfies Meta<typeof {{name}}>;

                export default meta;
                type Story = StoryObj<typeof meta>;

                export const Default: Story = {};
                """ + "\n";
        }

        private static List<ScaffoldFile> BuildVue(
            string frameworkId,
            string name,
            string style,
            bool isTs,
            bool tests,
            bool storybook,
            bool index,
            List<string> notes)
        {
            var files = new List<ScaffoldFile>();
            var kebab = ToKebabCase(name);
            var tailwind = style.Equals("tailwind", StringComparison.OrdinalIgnoreCase);
            var classAttribute = tailwind ? $"{kebab} flex flex-col gap-2" : kebab;
            var hasStyle = !style.Equals("none", StringComparison.OrdinalIgnoreCase) && !tailwind;
            var component = new System.Text.StringBuilder();
            component.AppendLine(isTs ? "<script setup lang=\"ts\">" : "<script setup>");
            if (isTs)
            {
                component.AppendLine($"const props = withDefaults(defineProps<{{ title?: string }}>(), {{ title: \"{name}\" }});");
            }
            else
            {
                component.AppendLine($"const props = defineProps({{ title: {{ type: String, default: \"{name}\" }} }});");
            }

            component.AppendLine("</script>");
            component.AppendLine();
            component.AppendLine("<template>");
            component.AppendLine($"  <section class=\"{classAttribute}\">");
            component.AppendLine("    <h2>" + "{{ props.title }}" + "</h2>");
            component.AppendLine("    <slot />");
            component.AppendLine("  </section>");
            component.AppendLine("</template>");
            if (hasStyle)
            {
                var module = style.StartsWith("module.", StringComparison.OrdinalIgnoreCase);
                var lang = style.EndsWith("scss", StringComparison.OrdinalIgnoreCase) || style.Equals("scss", StringComparison.OrdinalIgnoreCase) ? " lang=\"scss\""
                    : style.EndsWith("less", StringComparison.OrdinalIgnoreCase) || style.Equals("less", StringComparison.OrdinalIgnoreCase) ? " lang=\"less\""
                    : string.Empty;
                component.AppendLine();
                component.AppendLine(module ? $"<style module{lang}>" : $"<style scoped{lang}>");
                component.AppendLine($".{kebab} {{");
                component.AppendLine("  display: flex;");
                component.AppendLine("  flex-direction: column;");
                component.AppendLine("  gap: 0.5rem;");
                component.AppendLine("}");
                component.AppendLine("</style>");
            }

            files.Add(new ScaffoldFile($"{name}.vue", component.ToString()));
            if (tests)
            {
                var test = $$"""
                    import { mount } from "@vue/test-utils";
                    import { describe, expect, it } from "vitest";
                    import {{name}} from "./{{name}}.vue";

                    describe("{{name}}", () => {
                      it("renders its title", () => {
                        const wrapper = mount({{name}});
                        expect(wrapper.text()).toContain("{{name}}");
                      });
                    });
                    """;
                files.Add(new ScaffoldFile($"{name}.test.ts", test + "\n"));
            }

            if (storybook)
            {
                files.Add(new ScaffoldFile($"{name}.stories.ts", BuildVueStory(name)));
            }

            if (index)
            {
                files.Add(new ScaffoldFile("index.ts", $"export {{ default as {name} }} from \"./{name}.vue\";\n"));
            }

            return files;
        }

        private static string BuildVueStory(string name)
        {
            return $$"""
                import type { Meta, StoryObj } from "@storybook/vue3-vite";
                import {{name}} from "./{{name}}.vue";

                const meta = {
                  title: "Components/{{name}}",
                  component: {{name}},
                  args: { title: "{{name}}" },
                } satisfies Meta<typeof {{name}}>;

                export default meta;
                type Story = StoryObj<typeof meta>;

                export const Default: Story = {};
                """ + "\n";
        }

        private static List<ScaffoldFile> BuildAngular(
            string frameworkId,
            string name,
            string style,
            bool isTs,
            bool tests,
            bool storybook,
            bool index,
            List<string> notes)
        {
            var files = new List<ScaffoldFile>();
            var kebab = ToKebabCase(name);
            var selector = $"app-{kebab}";
            var styleInfo = StyleInfo.Create(frameworkId, name, style, isTs);
            var hasStyle = styleInfo.StyleFile is not null;
            var styleExtension = styleInfo.StyleFile?.Name.Split('.').Last() ?? "css";
            var tailwind = style.Equals("tailwind", StringComparison.OrdinalIgnoreCase);
            var classAttribute = tailwind ? $"{kebab} flex flex-col gap-2" : kebab;
            var component = new System.Text.StringBuilder();
            component.AppendLine("import { Component, Input } from \"@angular/core\";");
            component.AppendLine();
            component.AppendLine("@Component({");
            component.AppendLine($"  selector: \"{selector}\",");
            component.AppendLine("  standalone: true,");
            component.AppendLine("  imports: [],");
            component.AppendLine($"  templateUrl: \"./{kebab}.component.html\",");
            if (hasStyle)
            {
                component.AppendLine($"  styleUrl: \"./{kebab}.component.{styleExtension}\"");
            }
            else
            {
                component.AppendLine("  styles: []");
            }

            component.AppendLine("})");
            component.AppendLine($"export class {name}Component {{");
            component.AppendLine($"  @Input() title = \"{name}\";");
            component.AppendLine("}");
            files.Add(new ScaffoldFile($"{kebab}.component.ts", component.ToString()));
            var template = "<section class=\"" + classAttribute + "\">\n  <h2>" + "{{ title }}" + "</h2>\n  <ng-content />\n</section>\n";
            files.Add(new ScaffoldFile($"{kebab}.component.html", template));
            if (styleInfo.StyleFile is not null)
            {
                var styleFileName = $"{kebab}.component.{styleExtension}";
                files.Add(new ScaffoldFile(styleFileName, styleInfo.StyleFile.Content));
            }

            if (tests)
            {
                var spec = $$"""
                    import { TestBed } from "@angular/core/testing";
                    import { {{name}}Component } from "./{{kebab}}.component";

                    describe("{{name}}Component", () => {
                      beforeEach(async () => {
                        await TestBed.configureTestingModule({
                          imports: [{{name}}Component],
                        }).compileComponents();
                      });

                      it("should create", () => {
                        const fixture = TestBed.createComponent({{name}}Component);
                        expect(fixture.componentInstance).toBeTruthy();
                      });
                    });
                    """;
                files.Add(new ScaffoldFile($"{kebab}.component.spec.ts", spec + "\n"));
            }

            if (storybook)
            {
                var story = $$"""
                    import type { Meta, StoryObj } from "@storybook/angular";
                    import { {{name}}Component } from "./{{kebab}}.component";

                    const meta = {
                      title: "Components/{{name}}",
                      component: {{name}}Component,
                      args: { title: "{{name}}" },
                    } satisfies Meta<{{name}}Component>;

                    export default meta;
                    type Story = StoryObj<typeof meta>;

                    export const Default: Story = {};
                    """;
                files.Add(new ScaffoldFile($"{kebab}.stories.ts", story + "\n"));
            }

            if (index)
            {
                files.Add(new ScaffoldFile("index.ts", $"export * from \"./{kebab}.component\";\n"));
            }

            return files;
        }

        private static List<ScaffoldFile> BuildSvelte(
            string frameworkId,
            string name,
            string style,
            bool isTs,
            bool tests,
            bool storybook,
            bool index,
            List<string> notes)
        {
            var files = new List<ScaffoldFile>();
            var kebab = ToKebabCase(name);
            var tailwind = style.Equals("tailwind", StringComparison.OrdinalIgnoreCase);
            var classAttribute = tailwind ? $"{kebab} flex flex-col gap-2" : kebab;
            var hasStyle = !style.Equals("none", StringComparison.OrdinalIgnoreCase) && !tailwind;
            var component = new System.Text.StringBuilder();
            component.AppendLine(isTs ? "<script lang=\"ts\">" : "<script>");
            component.AppendLine($"  let {{ title = \"{name}\" }} = $props();");
            component.AppendLine("</script>");
            component.AppendLine();
            component.AppendLine($"<section class=\"{classAttribute}\">");
            component.AppendLine("  <h2>{title}</h2>");
            component.AppendLine("  <slot />");
            component.AppendLine("</section>");
            if (hasStyle)
            {
                var lang = style.EndsWith("scss", StringComparison.OrdinalIgnoreCase) || style.Equals("scss", StringComparison.OrdinalIgnoreCase) ? " lang=\"scss\""
                    : style.EndsWith("less", StringComparison.OrdinalIgnoreCase) || style.Equals("less", StringComparison.OrdinalIgnoreCase) ? " lang=\"less\""
                    : string.Empty;
                component.AppendLine();
                component.AppendLine($"<style{lang}>");
                component.AppendLine($"  .{kebab} {{");
                component.AppendLine("    display: flex;");
                component.AppendLine("    flex-direction: column;");
                component.AppendLine("    gap: 0.5rem;");
                component.AppendLine("  }");
                component.AppendLine("</style>");
            }

            files.Add(new ScaffoldFile($"{name}.svelte", component.ToString()));
            if (tests)
            {
                var test = $$"""
                    import { render, screen } from "@testing-library/svelte";
                    import { describe, expect, it } from "vitest";
                    import {{name}} from "./{{name}}.svelte";

                    describe("{{name}}", () => {
                      it("renders its title", () => {
                        render({{name}}, { props: { title: "{{name}}" } });
                        expect(screen.getByText("{{name}}")).toBeTruthy();
                      });
                    });
                    """;
                files.Add(new ScaffoldFile($"{name}.test.ts", test + "\n"));
            }

            if (storybook)
            {
                var story = $$"""
                    import type { Meta, StoryObj } from "@storybook/svelte-vite";
                    import {{name}} from "./{{name}}.svelte";

                    const meta = {
                      title: "Components/{{name}}",
                      component: {{name}},
                      args: { title: "{{name}}" },
                    } satisfies Meta<typeof {{name}}>;

                    export default meta;
                    type Story = StoryObj<typeof meta>;

                    export const Default: Story = {};
                    """;
                files.Add(new ScaffoldFile($"{name}.stories.ts", story + "\n"));
            }

            if (index)
            {
                files.Add(new ScaffoldFile("index.ts", $"export {{ default as {name} }} from \"./{name}.svelte\";\n"));
            }

            return files;
        }

        private static List<ScaffoldFile> BuildAstro(
            string frameworkId,
            string name,
            string style,
            bool isTs,
            bool tests,
            bool storybook,
            bool index,
            List<string> notes)
        {
            var files = new List<ScaffoldFile>();
            var kebab = ToKebabCase(name);
            var tailwind = style.Equals("tailwind", StringComparison.OrdinalIgnoreCase);
            var classAttribute = tailwind ? $"{kebab} flex flex-col gap-2" : kebab;
            var hasStyle = !style.Equals("none", StringComparison.OrdinalIgnoreCase) && !tailwind;
            var component = new System.Text.StringBuilder();
            component.AppendLine("---");
            if (isTs)
            {
                component.AppendLine("interface Props {");
                component.AppendLine("  title?: string;");
                component.AppendLine("}");
                component.AppendLine();
                component.AppendLine($"const {{ title = \"{name}\" }} = Astro.props;");
            }
            else
            {
                component.AppendLine($"const {{ title = \"{name}\" }} = Astro.props;");
            }

            component.AppendLine("---");
            component.AppendLine();
            component.AppendLine($"<section class=\"{classAttribute}\">");
            component.AppendLine("  <h2>{title}</h2>");
            component.AppendLine("  <slot />");
            component.AppendLine("</section>");
            if (hasStyle)
            {
                var lang = style.EndsWith("scss", StringComparison.OrdinalIgnoreCase) || style.Equals("scss", StringComparison.OrdinalIgnoreCase) ? " lang=\"scss\""
                    : style.EndsWith("less", StringComparison.OrdinalIgnoreCase) || style.Equals("less", StringComparison.OrdinalIgnoreCase) ? " lang=\"less\""
                    : string.Empty;
                component.AppendLine();
                component.AppendLine($"<style{lang}>");
                component.AppendLine($"  .{kebab} {{");
                component.AppendLine("    display: flex;");
                component.AppendLine("    flex-direction: column;");
                component.AppendLine("    gap: 0.5rem;");
                component.AppendLine("  }");
                component.AppendLine("</style>");
            }

            files.Add(new ScaffoldFile($"{name}.astro", component.ToString()));
            if (tests)
            {
                var test = $$"""
                    import { experimental_AstroContainer as AstroContainer } from "astro/container";
                    import { describe, expect, it } from "vitest";
                    import {{name}} from "./{{name}}.astro";

                    describe("{{name}}", () => {
                      it("renders its title", async () => {
                        const container = await AstroContainer.create();
                        const html = await container.renderToString({{name}}, { props: { title: "{{name}}" } });
                        expect(html).toContain("{{name}}");
                      });
                    });
                    """;
                files.Add(new ScaffoldFile($"{name}.test.ts", test + "\n"));
            }

            if (storybook)
            {
                notes.Add("Storybook generation is skipped for Astro; use Playwright/Container API tests or document framework islands with their own Storybook setup.");
            }

            if (index)
            {
                files.Add(new ScaffoldFile("index.ts", $"export {{ default as {name} }} from \"./{name}.astro\";\n"));
            }

            return files;
        }

        private static List<ScaffoldFile> BuildQwik(
            string frameworkId,
            string name,
            string style,
            bool isTs,
            bool tests,
            bool storybook,
            bool index,
            List<string> notes)
        {
            var files = new List<ScaffoldFile>();
            var ext = isTs ? "tsx" : "jsx";
            var kebab = ToKebabCase(name);
            var styleInfo = StyleInfo.Create(frameworkId, name, style, isTs);
            var classNameExpr = styleInfo.ClassNameExpression("props.class");
            var component = new System.Text.StringBuilder();
            component.AppendLine("import { component$, Slot } from \"@builder.io/qwik\";");
            if (styleInfo.ImportLine is not null)
            {
                component.AppendLine(styleInfo.ImportLine);
            }

            component.AppendLine();
            if (isTs)
            {
                component.AppendLine($"export interface {name}Props {{");
                component.AppendLine("  title?: string;");
                component.AppendLine("  class?: string;");
                component.AppendLine("}");
                component.AppendLine();
                component.AppendLine($"export const {name} = component$<{name}Props>((props) => {{");
            }
            else
            {
                component.AppendLine($"export const {name} = component$((props) => {{");
            }

            component.AppendLine("  return (");
            component.AppendLine($"    <section class={{{classNameExpr}}}>");
            component.AppendLine($"      <h2>{{props.title ?? \"{name}\"}}</h2>");
            component.AppendLine("      <Slot />");
            component.AppendLine("    </section>");
            component.AppendLine("  );");
            component.AppendLine("});");
            if (styleInfo.StyleFile is not null)
            {
                files.Add(styleInfo.StyleFile);
            }

            files.Add(new ScaffoldFile($"{name}.{ext}", component.ToString()));
            if (tests)
            {
                var test = $$"""
                    import { createDOM } from "@builder.io/qwik/testing";
                    import { describe, expect, it } from "vitest";
                    import { {{name}} } from "./{{name}}";

                    describe("{{name}}", () => {
                      it("renders its title", async () => {
                        const { render, screen } = await createDOM();
                        await render(<{{name}} />);
                        expect(screen.innerHTML).toContain("{{name}}");
                      });
                    });
                    """;
                files.Add(new ScaffoldFile($"{name}.test.{ext}", test + "\n"));
            }

            if (storybook)
            {
                notes.Add("Storybook generation is skipped for Qwik; use Vitest component tests and Playwright for route/interaction coverage.");
            }

            if (index)
            {
                files.Add(new ScaffoldFile(isTs ? "index.ts" : "index.js", $"export {{ {name} }} from \"./{name}\";\n"));
            }

            return files;
        }

        private static List<ScaffoldFile> BuildLit(
            string frameworkId,
            string name,
            string style,
            bool isTs,
            bool tests,
            bool storybook,
            bool index,
            List<string> notes)
        {
            var files = new List<ScaffoldFile>();
            var kebab = ToKebabCase(name);
            var tailwind = style.Equals("tailwind", StringComparison.OrdinalIgnoreCase);
            var classAttribute = tailwind ? $"{kebab} flex flex-col gap-2" : kebab;
            var component = new System.Text.StringBuilder();
            component.AppendLine("import { LitElement, css, html } from \"lit\";");
            if (isTs)
            {
                component.AppendLine("import { customElement, property } from \"lit/decorators.js\";");
            }

            component.AppendLine();
            if (isTs)
            {
                component.AppendLine($"@customElement(\"{kebab}\")");
            }

            component.AppendLine($"export class {name} extends LitElement {{");
            if (!isTs)
            {
                component.AppendLine($"  static properties = {{ title: {{ type: String }} }};");
            }

            component.AppendLine("  static styles = css`");
            component.AppendLine("    :host {");
            component.AppendLine("      display: block;");
            component.AppendLine("    }");
            component.AppendLine("    section {");
            component.AppendLine("      display: flex;");
            component.AppendLine("      flex-direction: column;");
            component.AppendLine("      gap: 0.5rem;");
            component.AppendLine("    }");
            component.AppendLine("  `;");
            component.AppendLine();
            if (isTs)
            {
                component.AppendLine("  @property({ type: String }) title = \"" + name + "\";");
            }
            else
            {
                component.AppendLine("  constructor() {");
                component.AppendLine("    super();");
                component.AppendLine("    this.title = \"" + name + "\";");
                component.AppendLine("  }");
            }

            component.AppendLine();
            component.AppendLine("  render() {");
            component.AppendLine("    return html`");
            component.AppendLine($"      <section class=\"{classAttribute}\">");
            component.AppendLine("        <h2>${this.title}</h2>");
            component.AppendLine("        <slot></slot>");
            component.AppendLine("      </section>");
            component.AppendLine("    `;");
            component.AppendLine("  }");
            component.AppendLine("}");
            if (!isTs)
            {
                component.AppendLine();
                component.AppendLine($"customElements.define(\"{kebab}\", {name});");
            }

            var extension = isTs ? "ts" : "js";
            files.Add(new ScaffoldFile($"{name}.{extension}", component.ToString()));
            if (tests)
            {
                var test = isTs
                    ? $$"""
                        import { expect, fixture, html } from "@open-wc/testing";
                        import { {{name}} } from "./{{name}}";

                        describe("{{name}}", () => {
                          it("renders its title", async () => {
                            const element = await fixture<{{name}}>(html`<{{kebab}} title="{{name}}"></{{kebab}}>`);
                            expect(element.shadowRoot?.textContent).toContain("{{name}}");
                          });
                        });
                        """
                    : $$"""
                        import { expect, fixture, html } from "@open-wc/testing";
                        import "./{{name}}";

                        describe("{{name}}", () => {
                          it("renders its title", async () => {
                            const element = await fixture(html`<{{kebab}} title="{{name}}"></{{kebab}}>`);
                            expect(element.shadowRoot?.textContent).toContain("{{name}}");
                          });
                        });
                        """;
                files.Add(new ScaffoldFile($"{name}.test.{extension}", test + "\n"));
            }

            if (storybook)
            {
                var story = isTs
                    ? $$"""
                        import type { Meta, StoryObj } from "@storybook/web-components-vite";
                        import { html } from "lit";
                        import "./{{name}}";

                        const meta = {
                          title: "Components/{{name}}",
                          render: (args: { title: string }) => html`<{{kebab}} .title=${args.title}></{{kebab}}>`,
                          args: { title: "{{name}}" },
                        } satisfies Meta;

                        export default meta;
                        type Story = StoryObj<typeof meta>;

                        export const Default: Story = {};
                        """
                    : $$"""
                        import { html } from "lit";
                        import "./{{name}}";

                        export default {
                          title: "Components/{{name}}",
                          render: (args) => html`<{{kebab}} .title=${args.title}></{{kebab}}>`,
                          args: { title: "{{name}}" },
                        };

                        export const Default = {};
                        """;
                files.Add(new ScaffoldFile($"{name}.stories.{extension}", story + "\n"));
            }

            if (index)
            {
                files.Add(new ScaffoldFile(isTs ? "index.ts" : "index.js", $"export * from \"./{name}\";\n"));
            }

            return files;
        }

        private static List<ScaffoldFile> BuildEmber(
            string frameworkId,
            string name,
            string style,
            bool isTs,
            bool tests,
            bool storybook,
            bool index,
            List<string> notes)
        {
            var files = new List<ScaffoldFile>();
            var kebab = ToKebabCase(name);
            var tailwind = style.Equals("tailwind", StringComparison.OrdinalIgnoreCase);
            var classAttribute = tailwind ? $"{kebab} flex flex-col gap-2" : kebab;
            var hasStyle = !style.Equals("none", StringComparison.OrdinalIgnoreCase) && !tailwind;
            var classContent = isTs
                ? $$"""
                    import Component from "@glimmer/component";

                    interface {{name}}Signature {
                      Args: { title?: string };
                      Blocks: { default: [] };
                    }

                    export default class {{name}}Component extends Component<{{name}}Signature> {}
                    """
                : $$"""
                    import Component from "@glimmer/component";

                    export default class {{name}}Component extends Component {}
                    """;
            files.Add(new ScaffoldFile($"{kebab}.ts", classContent + "\n"));
            files.Add(new ScaffoldFile($"{kebab}.hbs", "<section class=\"" + classAttribute + "\">\n  <h2>{{@title}}</h2>\n  {{yield}}\n</section>\n"));
            if (hasStyle)
            {
                var styleInfo = StyleInfo.Create(frameworkId, name, style, isTs);
                if (styleInfo.StyleFile is not null)
                {
                    files.Add(new ScaffoldFile($"{kebab}.{styleInfo.StyleFile.Name.Split('.').Last()}", styleInfo.StyleFile.Content));
                }
            }

            if (tests)
            {
                var test = $$"""
                    import { module, test } from "qunit";
                    import { setupRenderingTest } from "ember-qunit";
                    import { render } from "@ember/test-helpers";
                    import { hbs } from "ember-cli-htmlbars";

                    module("Integration | Component | {{kebab}}", function (hooks) {
                      setupRenderingTest(hooks);

                      test("it renders its title", async function (assert) {
                        await render(hbs`<{{name}} @title="{{name}}" />`);
                        assert.dom("section").includesText("{{name}}");
                      });
                    });
                    """;
                files.Add(new ScaffoldFile($"{kebab}-test.ts", test + "\n"));
            }

            if (storybook)
            {
                var story = $$"""
                    import type { Meta, StoryObj } from "@storybook/ember";
                    import { hbs } from "ember-cli-htmlbars";

                    const meta = {
                      title: "Components/{{name}}",
                      render: (args: { title: string }) => ({
                        template: hbs`<{{name}} @title="{{name}}" />`,
                        context: args,
                      }),
                      args: { title: "{{name}}" },
                    } satisfies Meta;

                    export default meta;
                    type Story = StoryObj<typeof meta>;

                    export const Default: Story = {};
                    """;
                files.Add(new ScaffoldFile($"{kebab}.stories.ts", story + "\n"));
            }

            if (index)
            {
                files.Add(new ScaffoldFile("index.ts", $"export {{ default }} from \"./{kebab}\";\n"));
            }

            return files;
        }

        private static bool IsValidComponentName(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Length > 64 || !char.IsUpper(name[0]))
            {
                return false;
            }

            foreach (var character in name)
            {
                if (!char.IsLetterOrDigit(character))
                {
                    return false;
                }
            }

            return true;
        }

        private static string ToKebabCase(string name)
        {
            var builder = new System.Text.StringBuilder();
            for (var i = 0; i < name.Length; i++)
            {
                var character = name[i];
                if (char.IsUpper(character) && i > 0)
                {
                    builder.Append('-');
                }

                builder.Append(char.ToLowerInvariant(character));
            }

            return builder.ToString();
        }

        private static bool IsWithinRoot(string root, string path)
        {
            if (string.Equals(root, path, StringComparison.Ordinal))
            {
                return true;
            }

            var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            var prefix = root.EndsWith(Path.DirectorySeparatorChar) ? root : root + Path.DirectorySeparatorChar;
            return path.StartsWith(prefix, comparison);
        }

        private static string RelativePath(string rootPath, string fullPath)
        {
            var relative = Path.GetRelativePath(rootPath, fullPath).Replace('\\', '/');
            return relative.Length == 0 ? "." : relative;
        }

        private static string NormalizePath(string path)
        {
            var full = Path.GetFullPath(path);
            return !OperatingSystem.IsWindows() && full.StartsWith("/private/", StringComparison.Ordinal)
                ? full["/private".Length..]
                : full;
        }

        private sealed record ScaffoldFile(string Name, string Content);

        private sealed record StyleInfo(ScaffoldFile? StyleFile, string? ImportLine, Func<string, string> ClassNameExpression)
        {
            internal static StyleInfo Create(string frameworkId, string name, string style, bool isTs)
            {
                if (style.Equals("none", StringComparison.OrdinalIgnoreCase))
                {
                    return new StyleInfo(null, null, variable => variable);
                }

                if (style.Equals("tailwind", StringComparison.OrdinalIgnoreCase))
                {
                    return new StyleInfo(null, null, variable =>
                        $"[ \"flex flex-col gap-2\", {variable} ].filter(Boolean).join(\" \")");
                }

                var extension = style.EndsWith("scss", StringComparison.OrdinalIgnoreCase) ? "scss"
                    : style.EndsWith("less", StringComparison.OrdinalIgnoreCase) ? "less"
                    : "css";
                var modular = style.StartsWith("module.", StringComparison.OrdinalIgnoreCase);
                var fileName = modular ? $"{name}.module.{extension}" : $"{name}.{extension}";
                var styleFile = new ScaffoldFile(
                    fileName,
                    $".root {{\n  display: flex;\n  flex-direction: column;\n  gap: 0.5rem;\n}}\n");
                var importLine = modular
                    ? $"import styles from \"./{fileName}\";"
                    : $"import \"./{fileName}\";";
                Func<string, string> classNameExpression = modular
                    ? variable => $"[styles.root, {variable}].filter(Boolean).join(\" \")"
                    : variable => $"[ \"{ToKebabCase(name)}\", {variable} ].filter(Boolean).join(\" \")";
                return new StyleInfo(styleFile, importLine, classNameExpression);
            }
        }
    }
}
