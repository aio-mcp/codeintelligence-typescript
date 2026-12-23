namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Capabilities
{
    internal static partial class FrameworkComponentScaffolder
    {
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
    }
}
