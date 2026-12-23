namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Capabilities
{
    internal static partial class FrameworkComponentScaffolder
    {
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
    }
}
