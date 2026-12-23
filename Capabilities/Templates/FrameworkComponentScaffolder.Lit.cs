namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Capabilities
{
    internal static partial class FrameworkComponentScaffolder
    {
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
    }
}
