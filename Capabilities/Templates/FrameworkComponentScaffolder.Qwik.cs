namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Capabilities
{
    internal static partial class FrameworkComponentScaffolder
    {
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
    }
}
