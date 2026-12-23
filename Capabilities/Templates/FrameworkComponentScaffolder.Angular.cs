namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Capabilities
{
    internal static partial class FrameworkComponentScaffolder
    {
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
    }
}
