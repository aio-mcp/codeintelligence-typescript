using AioMcp.Plugins.CodeIntelligence.Capabilities;
using Xunit;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Tests
{
    /// <summary>
    /// End-to-end tests for TypeScript syntax, grammar AST symbols, symbol reads and targeted edits
    /// through the Code Intelligence capabilities.
    /// </summary>
    public sealed class TypeScriptCapabilityTests
    {
        private const string CalculatorSource = """
            /**
             * Performs calculations.
             */
            export class Calculator {
              private seed: number;

              constructor(seed: number) {
                this.seed = seed;
              }

              /**
               * Adds two numbers.
               */
              add(left: number, right: number): number {
                return left + right + this.seed;
              }

              multiply(left: number, right: number): number {
                return left * right;
              }

              get current(): number {
                return this.seed;
              }
            }
            """;

        private const string ProgramSource = """
            import { Calculator } from "./models/calculator.js";

            export function run(): number {
              const calculator = new Calculator(10);
              return calculator.add(1, 2);
            }
            """;

        private const string TypesSource = """
            export interface Worker {
              work(input: string): number;
              label?: string;
            }

            export type Person = {
              name: string;
              age: number;
            };

            export type Handler = (value: number) => void;

            export const enum Color {
              Red,
              Green
            }

            export namespace Sample.Types {
              export function helper(value: number): number {
                return value + 1;
              }
            }

            export const double = (value: number): number => value * 2;

            export const DEFAULT_SCALE = 1;

            export let counter: number = 0;
            """;

        /// <summary>Verifies symbol search finds TypeScript declarations and wildcards.</summary>
        [Fact]
        public async Task Symbol_search_finds_typescript_declarations_and_wildcards()
        {
            using var fixture = new TypeScriptFixture();
            var capability = new SearchSymbolsCapability();

            var classes = await fixture.InvokeAsync(capability, """{"kind":"class"}""");
            Assert.True(classes.Success, classes.Error);
            var names = classes.Output!["symbols"]!.AsArray()
                .Select(node => node!["qualifiedName"]!.GetValue<string>())
                .ToList();
            Assert.Contains("Calculator", names);

            var methods = await fixture.InvokeAsync(capability, """{"query":"add","kind":"method"}""");
            Assert.True(methods.Success, methods.Error);
            Assert.Equal(1, methods.Output!["total"]!.GetValue<int>());
            var add = methods.Output["symbols"]![0]!;
            Assert.Equal("add", add["name"]!.GetValue<string>());
            Assert.Equal("Calculator.add", add["qualifiedName"]!.GetValue<string>());

            var wildcard = await fixture.InvokeAsync(capability, """{"query":"mult*"}""");
            Assert.True(wildcard.Success, wildcard.Error);
            Assert.Equal("multiply", wildcard.Output!["symbols"]![0]!["name"]!.GetValue<string>());

            var parameters = await fixture.InvokeAsync(capability, """{"kind":"parameter","path":"models"}""");
            Assert.True(parameters.Success, parameters.Error);
            var parameterNames = parameters.Output!["symbols"]!.AsArray()
                .Select(node => node!["name"]!.GetValue<string>())
                .ToList();
            Assert.Contains("left", parameterNames);
            Assert.Contains("right", parameterNames);
            Assert.Contains("seed", parameterNames);

            var properties = await fixture.InvokeAsync(capability, """{"kind":"property"}""");
            Assert.True(properties.Success, properties.Error);
            var propertyNames = properties.Output!["symbols"]!.AsArray()
                .Select(node => node!["name"]!.GetValue<string>())
                .ToList();
            Assert.Contains("current", propertyNames);
            Assert.Contains("label", propertyNames);

            var fields = await fixture.InvokeAsync(capability, """{"kind":"field","path":"models"}""");
            Assert.True(fields.Success, fields.Error);
            Assert.Contains("seed", fields.Output!["symbols"]!.AsArray()
                .Select(node => node!["name"]!.GetValue<string>()));
        }

        /// <summary>Verifies reading a TypeScript method includes its JSDoc comment block.</summary>
        [Fact]
        public async Task Symbol_read_includes_typescript_jsdoc_comment()
        {
            using var fixture = new TypeScriptFixture();
            var capability = new ReadSymbolCapability();

            var result = await fixture.InvokeAsync(
                capability,
                """{"path":"models/calculator.ts","name":"Calculator.add"}""");
            Assert.True(result.Success, result.Error);
            var output = result.Output!;
            Assert.Equal("method", output["kind"]!.GetValue<string>());
            Assert.True(output["hasComment"]!.GetValue<bool>());
            Assert.Contains("/**", output["comment"]!["text"]!.GetValue<string>());
            Assert.Contains("* Adds two numbers.", output["comment"]!["text"]!.GetValue<string>());
            Assert.Contains("add(left: number, right: number): number", output["symbolText"]!.GetValue<string>());
            Assert.Contains("return left + right + this.seed;", output["text"]!.GetValue<string>());
            Assert.StartsWith("/**", output["text"]!.GetValue<string>());

            var property = await fixture.InvokeAsync(
                capability,
                """{"path":"models/calculator.ts","name":"current","kind":"property"}""");
            Assert.True(property.Success, property.Error);
            Assert.Contains("get current(): number", property.Output!["text"]!.GetValue<string>());
        }

        /// <summary>Verifies edits rename TypeScript symbols with dependency lookup and edit parameters.</summary>
        [Fact]
        public async Task Edits_support_rename_dependency_lookup_and_parameter_operations()
        {
            using var fixture = new TypeScriptFixture();
            var capability = new EditCodeCapability();

            var rename = await fixture.InvokeAsync(
                capability,
                """{"operation":"rename_symbol","path":"models/calculator.ts","name":"add","new_name":"sum"}""");
            Assert.True(rename.Success, rename.Error);
            Assert.Equal(2, rename.Output!["occurrences"]!.GetValue<int>());
            Assert.Contains("sum(left: number, right: number): number", fixture.Read("models/calculator.ts"));
            Assert.Contains("calculator.sum(1, 2)", fixture.Read("program.ts"));

            var parameters = await fixture.InvokeAsync(
                capability,
                """{"operation":"get_parameters","path":"models/calculator.ts","name":"sum"}""");
            Assert.True(parameters.Success, parameters.Error);
            Assert.Equal(
                ["left", "right"],
                parameters.Output!["parameters"]!.AsArray().Select(node => node!["name"]!.GetValue<string>()));

            var addParameter = await fixture.InvokeAsync(
                capability,
                """{"operation":"add_parameter","path":"models/calculator.ts","name":"sum","parameter":"scale: number"}""");
            Assert.True(addParameter.Success, addParameter.Error);
            Assert.Contains("sum(left: number, right: number, scale: number)", fixture.Read("models/calculator.ts"));

            var replaceBody = await fixture.InvokeAsync(
                capability,
                """
                {
                  "operation": "replace_body",
                  "path": "models/calculator.ts",
                  "name": "multiply",
                  "source": "multiply(left: number, right: number): number { return left * right * 2; }"
                }
                """);
            Assert.True(replaceBody.Success, replaceBody.Error);
            Assert.Contains("return left * right * 2;", fixture.Read("models/calculator.ts"));

            var commentReplace = await fixture.InvokeAsync(
                capability,
                """
                {
                  "operation": "replace_function",
                  "path": "models/calculator.ts",
                  "name": "sum",
                  "source": "sum(left: number, right: number): number { return left + right; }",
                  "include_comment": true
                }
                """);
            Assert.True(commentReplace.Success, commentReplace.Error);
            Assert.DoesNotContain("Adds two numbers", fixture.Read("models/calculator.ts"));
        }

        /// <summary>Verifies adding a method inserts it inside the TypeScript class body.</summary>
        [Fact]
        public async Task Edit_add_method_inserts_into_typescript_class()
        {
            using var fixture = new TypeScriptFixture();
            var capability = new EditCodeCapability();

            var result = await fixture.InvokeAsync(
                capability,
                """
                {
                  "operation": "add_method",
                  "path": "models/calculator.ts",
                  "class_name": "Calculator",
                  "source": "subtract(left: number, right: number): number { return left - right; }"
                }
                """);
            Assert.True(result.Success, result.Error);
            var text = fixture.Read("models/calculator.ts");
            var subtract = text.IndexOf("subtract", StringComparison.Ordinal);
            Assert.True(subtract > text.IndexOf("multiply", StringComparison.Ordinal), text);
            Assert.True(subtract < text.LastIndexOf('}'), text);
        }

        /// <summary>Verifies interfaces, type aliases, enums, namespaces, arrow functions and variables parse.</summary>
        [Fact]
        public async Task Symbol_search_handles_broad_typescript_declaration_forms()
        {
            using var fixture = new TypeScriptFixture();
            var capability = new SearchSymbolsCapability();

            foreach (var (kind, expected) in new[]
                     {
                         ("interface", "Worker"),
                         ("type-alias", "Person"),
                         ("type-alias", "Handler"),
                         ("enum", "Color"),
                         ("namespaces", "Sample.Types"),
                         ("function", "run"),
                         ("function", "double"),
                         ("function", "Sample.Types.helper"),
                         ("constant", "DEFAULT_SCALE"),
                         ("variable", "counter")
                     })
            {
                var result = await fixture.InvokeAsync(capability, $$"""{"kind":"{{kind}}"}""");
                Assert.True(result.Success, result.Error);
                var qualified = result.Output!["symbols"]!.AsArray()
                    .Select(node => node!["qualifiedName"]!.GetValue<string>())
                    .ToList();
                Assert.Contains(expected, qualified);
            }

            var interfaceMethod = await fixture.InvokeAsync(capability, """{"kind":"method","path":"types.ts"}""");
            Assert.True(interfaceMethod.Success, interfaceMethod.Error);
            Assert.Contains("work", interfaceMethod.Output!["symbols"]!.AsArray()
                .Select(node => node!["name"]!.GetValue<string>()));

            var constructor = await fixture.InvokeAsync(capability, """{"kind":"constructor","path":"models"}""");
            Assert.True(constructor.Success, constructor.Error);
            Assert.Contains("Calculator.constructor", constructor.Output!["symbols"]!.AsArray()
                .Select(node => node!["qualifiedName"]!.GetValue<string>()));

            var arrowParameter = await fixture.InvokeAsync(
                capability,
                """{"kind":"parameter","path":"types.ts","query":"value"}""");
            Assert.True(arrowParameter.Success, arrowParameter.Error);
            Assert.NotEmpty(arrowParameter.Output!["symbols"]!.AsArray());
        }

        /// <summary>Verifies unsupported file extensions return module guidance.</summary>
        [Fact]
        public async Task Unsupported_extension_returns_handler_guidance()
        {
            using var fixture = new TypeScriptFixture();
            fixture.Write("notes.txt", "class NotTypeScript {}");
            var capability = new EditCodeCapability();

            var result = await fixture.InvokeAsync(
                capability,
                """{"operation":"rename_symbol","path":"notes.txt","name":"NotTypeScript","new_name":"Other"}""");
            Assert.False(result.Success);
            Assert.Equal("no_file_handler", result.ErrorCode);
            Assert.Contains("IFileExtensionHandler", result.Error);
            Assert.Contains("language-support", result.Error);
        }

        private sealed class TypeScriptFixture : IDisposable
        {
            private readonly string _root;

            public TypeScriptFixture()
            {
                _ = typeof(TypeScriptSyntaxContributor).Assembly;
                _root = Path.Combine(Path.GetTempPath(), "aio-typescript-tests-" + Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(Path.Combine(_root, "models"));
                Write("models/calculator.ts", CalculatorSource);
                Write("program.ts", ProgramSource);
                Write("types.ts", TypesSource);
            }

            public string Read(string relativePath) => File.ReadAllText(Path.Combine(_root, relativePath));

            public void Write(string relativePath, string content)
            {
                var path = Path.Combine(_root, relativePath);
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.WriteAllText(path, content);
            }

            public Task<AIO.Sdk.Capabilities.CapabilityResult> InvokeAsync(
                AIO.Sdk.Capabilities.ICapability capability,
                string json) =>
                new TestPluginContext(_root).InvokeAsync(capability, json);

            public void Dispose()
            {
                try
                {
                    Directory.Delete(_root, recursive: true);
                }
                catch (IOException)
                {
                }
            }
        }
    }
}
