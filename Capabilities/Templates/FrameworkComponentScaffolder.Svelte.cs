namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Capabilities
{
    internal static partial class FrameworkComponentScaffolder
    {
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
    }
}
