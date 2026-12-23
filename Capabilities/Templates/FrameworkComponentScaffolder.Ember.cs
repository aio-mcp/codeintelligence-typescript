namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Capabilities
{
    internal static partial class FrameworkComponentScaffolder
    {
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
    }
}
