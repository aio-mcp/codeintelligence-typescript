using System.Diagnostics;
using AioMcp.Plugins.CodeIntelligence.Capabilities;
using Xunit;
using Xunit.Abstractions;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Tests
{
    /// <summary>
    /// End-to-end integration test that creates a multi-file TypeScript application, exercises symbol
    /// search, full symbol reads, precision renames and edits through the Code Intelligence
    /// capabilities, and executes the edited TypeScript program with Node.js to prove the result is valid.
    /// </summary>
    public sealed class TypeScriptEndToEndTests
    {
        private readonly ITestOutputHelper _output;

        public TypeScriptEndToEndTests(ITestOutputHelper output)
        {
            _output = output;
        }

        private const string CalculatorSource = """
            /**
             * Precision calculator used for integration testing.
             */
            export class Calculator {
              private seed: number;

              constructor(seed: number) {
                this.seed = seed;
              }

              /**
               * Computes the result of adding two values and a scale.
               */
              compute(left: number, right: number, scale: number = 1): number {
                return (left + right) * scale + this.seed;
              }

              square(value: number): number {
                return value * value;
              }

              get seedValue(): number {
                return this.seed;
              }
            }
            """;

        private const string ProgramSource = """
            import { Calculator } from "./Calculator.ts";

            export function run(): number {
              const calculator = new Calculator(7);
              const value = calculator.compute(2, 3, 4);
              const squared = calculator.square(value);
              return squared;
            }

            console.log(`Result=${run()}`);
            """;

        private const string TypesSource = """
            export interface Formatter {
              format(value: number): string;
            }

            export type Operation = {
              name: string;
              value: number;
            };

            export enum Mode {
              Fast,
              Precise
            }

            export class Pair {
              left: number = 0;
              right: number = 0;
            }
            """;

        /// <summary>
        /// Runs the complete scenario and verifies the edited TypeScript project executes successfully.
        /// </summary>
        [Fact]
        public async Task Complex_typescript_project_can_be_search_read_edited_and_executed()
        {
            using var fixture = new ComplexFixture();
            var search = new SearchSymbolsCapability();
            var read = new ReadSymbolCapability();
            var edit = new EditCodeCapability();

            _output.WriteLine("Fixture project: " + fixture.RootPath);
            _output.WriteLine("--- initial Program.ts ---");
            _output.WriteLine(fixture.Read("Program.ts"));

            var classes = await fixture.InvokeAsync(search, """{"kind":"class"}""");
            Assert.True(classes.Success, classes.Error);
            var classNames = classes.Output!["symbols"]!.AsArray()
                .Select(node => node!["qualifiedName"]!.GetValue<string>())
                .ToList();
            _output.WriteLine("Classes found: " + string.Join(", ", classNames));
            Assert.Contains("Calculator", classNames);
            Assert.Contains("Pair", classNames);

            var declarations = await fixture.InvokeAsync(
                search,
                """{"kind":["interface","type-alias","enum","property","field"]}""");
            Assert.True(declarations.Success, declarations.Error);
            var declarationNames = declarations.Output!["symbols"]!.AsArray()
                .Select(node => node!["qualifiedName"]!.GetValue<string>())
                .ToList();
            _output.WriteLine("Other declarations: " + string.Join(", ", declarationNames));
            Assert.Contains("Formatter", declarationNames);
            Assert.Contains("Operation", declarationNames);
            Assert.Contains("Mode", declarationNames);
            Assert.Contains("Calculator.seed", declarationNames);
            Assert.Contains("Calculator.seedValue", declarationNames);
            Assert.Contains("Pair.left", declarationNames);
            Assert.Contains("Pair.right", declarationNames);

            var readCompute = await fixture.InvokeAsync(
                read,
                """{"path":"Calculator.ts","name":"Calculator.compute"}""");
            Assert.True(readCompute.Success, readCompute.Error);
            var readText = readCompute.Output!["text"]!.GetValue<string>();
            _output.WriteLine("--- read compute (with comment context) ---");
            _output.WriteLine(readText);
            Assert.True(readCompute.Output["hasComment"]!.GetValue<bool>());
            Assert.Contains("/**", readText);
            Assert.Contains("Computes the result of adding two values and a scale.", readText);
            Assert.Contains("compute(left: number, right: number, scale: number = 1): number", readText);

            var renameMethod = await fixture.InvokeAsync(
                edit,
                """{"operation":"rename_symbol","path":"Calculator.ts","name":"compute","new_name":"ComputePrecision"}""");
            Assert.True(renameMethod.Success, renameMethod.Error);
            _output.WriteLine($"Rename compute -> ComputePrecision: occurrences={renameMethod.Output!["occurrences"]}, files={renameMethod.Output["filesChanged"]!.ToJsonString()}");
            Assert.Equal(2, renameMethod.Output["occurrences"]!.GetValue<int>());
            Assert.Contains("ComputePrecision(left: number, right: number, scale: number = 1): number", fixture.Read("Calculator.ts"));
            Assert.Contains("calculator.ComputePrecision(2, 3, 4)", fixture.Read("Program.ts"));

            var renameClass = await fixture.InvokeAsync(
                edit,
                """{"operation":"rename_symbol","path":"Calculator.ts","name":"Calculator","new_name":"PrecisionCalculator"}""");
            Assert.True(renameClass.Success, renameClass.Error);
            _output.WriteLine($"Rename Calculator -> PrecisionCalculator: occurrences={renameClass.Output!["occurrences"]}, files={renameClass.Output["filesChanged"]!.ToJsonString()}");
            Assert.Equal(3, renameClass.Output["occurrences"]!.GetValue<int>());
            Assert.Contains("export class PrecisionCalculator", fixture.Read("Calculator.ts"));
            Assert.Contains("import { PrecisionCalculator } from \"./Calculator.ts\"", fixture.Read("Program.ts"));
            Assert.Contains("new PrecisionCalculator(7)", fixture.Read("Program.ts"));

            var addMethod = await fixture.InvokeAsync(
                edit,
                """
                {
                  "operation": "add_method",
                  "path": "Calculator.ts",
                  "class_name": "PrecisionCalculator",
                  "source": "subtract(left: number, right: number): number { return left - right; }"
                }
                """);
            Assert.True(addMethod.Success, addMethod.Error);
            _output.WriteLine($"Added subtract method at offset {addMethod.Output!["insertedAt"]}");

            var parameters = await fixture.InvokeAsync(
                edit,
                """{"operation":"get_parameters","path":"Calculator.ts","name":"ComputePrecision"}""");
            Assert.True(parameters.Success, parameters.Error);
            _output.WriteLine("Parameters before edits: " + parameters.Output!["parameters"]!.ToJsonString());

            var addParameter = await fixture.InvokeAsync(
                edit,
                """{"operation":"add_parameter","path":"Calculator.ts","name":"ComputePrecision","parameter":"bonus: number = 0"}""");
            Assert.True(addParameter.Success, addParameter.Error);
            Assert.Contains("ComputePrecision(left: number, right: number, scale: number = 1, bonus: number = 0)", fixture.Read("Calculator.ts"));

            var renameParameter = await fixture.InvokeAsync(
                edit,
                """{"operation":"rename_parameter","path":"Calculator.ts","name":"ComputePrecision","parameter":"left","new_name":"lhs"}""");
            Assert.True(renameParameter.Success, renameParameter.Error);
            var afterRenameParameter = fixture.Read("Calculator.ts");
            Assert.Contains("ComputePrecision(lhs: number, right: number, scale: number = 1, bonus: number = 0)", afterRenameParameter);
            Assert.Contains("return (lhs + right) * scale + this.seed;", afterRenameParameter);

            var editParameter = await fixture.InvokeAsync(
                edit,
                """{"operation":"edit_parameter","path":"Calculator.ts","name":"ComputePrecision","parameter":"scale","replacement":"factor: number = 2"}""");
            Assert.True(editParameter.Success, editParameter.Error);
            Assert.Contains("factor: number = 2", fixture.Read("Calculator.ts"));

            var deleteParameter = await fixture.InvokeAsync(
                edit,
                """{"operation":"delete_parameter","path":"Calculator.ts","name":"ComputePrecision","parameter":"right"}""");
            Assert.True(deleteParameter.Success, deleteParameter.Error);
            _output.WriteLine("Calculator.ts after parameter edits:");
            _output.WriteLine(fixture.Read("Calculator.ts"));
            Assert.Contains("ComputePrecision(lhs: number, factor: number = 2, bonus: number = 0)", fixture.Read("Calculator.ts"));

            var replaceMethod = await fixture.InvokeAsync(
                edit,
                """
                {
                  "operation": "replace_function",
                  "path": "Calculator.ts",
                  "name": "ComputePrecision",
                  "include_comment": true,
                  "source": "/**\n * Computes the precision result.\n */\nComputePrecision(lhs: number, factor: number = 2, bonus: number = 0): number {\n  return (lhs + 8) * factor + this.seed + bonus;\n}"
                }
                """);
            Assert.True(replaceMethod.Success, replaceMethod.Error);
            Assert.Contains("return (lhs + 8) * factor + this.seed + bonus;", fixture.Read("Calculator.ts"));
            _output.WriteLine("Calculator.ts after replacing ComputePrecision:");
            _output.WriteLine(fixture.Read("Calculator.ts"));

            var replaceMain = await fixture.InvokeAsync(
                edit,
                """
                {
                  "operation": "replace_function",
                  "path": "Program.ts",
                  "name": "run",
                  "source": "export function run(): number {\n  const calculator = new PrecisionCalculator(7);\n  const value = calculator.ComputePrecision(2, 4, 0);\n  const difference = calculator.subtract(value, 5);\n  return difference * difference;\n}"
                }
                """);
            Assert.True(replaceMain.Success, replaceMain.Error);

            var readReplaced = await fixture.InvokeAsync(
                read,
                """{"path":"Calculator.ts","name":"PrecisionCalculator.ComputePrecision"}""");
            Assert.True(readReplaced.Success, readReplaced.Error);
            Assert.Contains("Computes the precision result.", readReplaced.Output!["text"]!.GetValue<string>());

            _output.WriteLine("--- edited Program.ts ---");
            _output.WriteLine(fixture.Read("Program.ts"));
            _output.WriteLine("--- edited Calculator.ts ---");
            _output.WriteLine(fixture.Read("Calculator.ts"));

            var run = await fixture.RunProgramAsync();
            _output.WriteLine("--- node Program.ts stdout ---");
            _output.WriteLine(run.StandardOutput);
            if (!string.IsNullOrWhiteSpace(run.StandardError))
            {
                _output.WriteLine("--- node Program.ts stderr ---");
                _output.WriteLine(run.StandardError);
            }

            Assert.Equal(0, run.ExitCode);
            Assert.Contains("Result=1764", run.StandardOutput);
        }

        private sealed class ComplexFixture : IDisposable
        {
            public ComplexFixture()
            {
                _ = typeof(TypeScriptSyntaxContributor).Assembly;
                RootPath = Path.Combine(Path.GetTempPath(), "aio-typescript-e2e-" + Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(RootPath);
                Write("package.json", """{"name": "complex-sample", "private": true, "type": "module"}""");
                Write("tsconfig.json", """{"compilerOptions": {"target": "ES2022", "module": "NodeNext", "moduleResolution": "NodeNext", "strict": true, "noEmit": true}}""");
                Write("Calculator.ts", CalculatorSource);
                Write("Program.ts", ProgramSource);
                Write("Types.ts", TypesSource);
            }

            public string RootPath { get; }

            public string Read(string relativePath) => File.ReadAllText(Path.Combine(RootPath, relativePath));

            public void Write(string relativePath, string content) =>
                File.WriteAllText(Path.Combine(RootPath, relativePath), content);

            public Task<AIO.Sdk.Capabilities.CapabilityResult> InvokeAsync(
                AIO.Sdk.Capabilities.ICapability capability,
                string json) =>
                new TestPluginContext(RootPath).InvokeAsync(capability, json);

            public async Task<ProcessResult> RunProgramAsync()
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = "node",
                    WorkingDirectory = RootPath,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false
                };
                startInfo.ArgumentList.Add("Program.ts");
                startInfo.Environment["NODE_NO_WARNINGS"] = "1";

                using var process = Process.Start(startInfo)
                    ?? throw new InvalidOperationException("Failed to start node.");
                var stdoutTask = process.StandardOutput.ReadToEndAsync();
                var stderrTask = process.StandardError.ReadToEndAsync();
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(90));
                try
                {
                    await process.WaitForExitAsync(timeout.Token);
                }
                catch (OperationCanceledException)
                {
                    process.Kill(entireProcessTree: true);
                    throw new TimeoutException("The edited TypeScript project did not finish executing within 90 seconds.");
                }

                return new ProcessResult(process.ExitCode, await stdoutTask, await stderrTask);
            }

            public void Dispose()
            {
                try
                {
                    Directory.Delete(RootPath, recursive: true);
                }
                catch (IOException)
                {
                }
            }
        }

        private sealed record ProcessResult(int ExitCode, string StandardOutput, string StandardError);
    }
}
