namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Capabilities
{
    internal static partial class FrameworkComponentScaffolder
    {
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
    }
}
