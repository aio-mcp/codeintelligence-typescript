namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Capabilities
{
    internal static partial class FrameworkComponentScaffolder
    {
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
    }
}
