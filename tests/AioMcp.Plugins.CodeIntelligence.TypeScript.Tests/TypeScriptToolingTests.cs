using AioMcp.Plugins.CodeIntelligence.TypeScript.Capabilities;
using Xunit;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Tests
{
    /// <summary>Verifies TypeScript project metadata inspection and structured compiler diagnostics.</summary>
    public sealed class TypeScriptToolingTests
    {
        /// <summary>Verifies project inspection reports packages, JSONC tsconfig options, workspaces and tests.</summary>
        [Fact]
        public async Task Project_inspect_reports_typescript_project_metadata_and_test_projects()
        {
            using var fixture = new ToolingFixture();
            fixture.Write(".editorconfig", "root = true\n[*.ts]\nindent_size = 2\n");
            fixture.Write(".prettierrc", """{"singleQuote": true}""");
            fixture.Write("eslint.config.js", "export default [];");
            fixture.Write("pnpm-workspace.yaml", "packages:\n  - 'packages/*'\n");
            fixture.Write("pnpm-lock.yaml", "lockfileVersion: '9.0'\n");
            fixture.Write("package.json", """
                {
                  "name": "demo-workspace",
                  "private": true,
                  "workspaces": ["packages/*"],
                  "packageManager": "pnpm@9.12.0",
                  "scripts": { "test": "pnpm -r test" },
                  "devDependencies": { "typescript": "^5.6.0" }
                }
                """);
            fixture.Write("packages/app/package.json", """
                {
                  "name": "@demo/app",
                  "version": "1.2.3",
                  "type": "module",
                  "packageManager": "pnpm@9.12.0",
                  "scripts": {
                    "build": "tsc -p tsconfig.build.json",
                    "test": "vitest run"
                  },
                  "dependencies": { "react": "^18.2.0" },
                  "devDependencies": {
                    "typescript": "^5.6.0",
                    "vite": "^5.0.0",
                    "vitest": "^2.0.0"
                  }
                }
                """);
            fixture.Write("packages/app/tsconfig.json", """
                {
                  // App compiler configuration
                  "compilerOptions": {
                    "target": "ES2022",
                    "module": "ESNext",
                    "moduleResolution": "Bundler",
                    "strict": true,
                    "jsx": "react-jsx",
                    "noEmit": true,
                  },
                  "include": ["src"],
                  "exclude": ["dist"],
                }
                """);
            fixture.Write("packages/app/tsconfig.build.json", """
                {
                  "extends": "./tsconfig.json",
                  "compilerOptions": { "noEmit": false, "declaration": true }
                }
                """);
            fixture.Write("packages/lib/package.json", """
                {
                  "name": "@demo/lib",
                  "version": "0.1.0",
                  "devDependencies": { "typescript": "^5.6.0" }
                }
                """);
            fixture.Write("packages/lib/tsconfig.json", """
                {
                  "compilerOptions": { "target": "ES2020", "strict": true }
                }
                """);

            var capability = new TypeScriptProjectInspectCapability();
            var result = await fixture.InvokeAsync(capability, "{}");

            Assert.True(result.Success, result.Error);
            Assert.Equal(3, result.Output!["projectCount"]!.GetValue<int>());
            Assert.Equal(1, result.Output["testProjectCount"]!.GetValue<int>());
            Assert.Contains(
                "packages/app/package.json",
                result.Output["testProjects"]!.AsArray().Select(node => node!.GetValue<string>()));

            var app = result.Output["projects"]!.AsArray()
                .Select(node => node!.AsObject())
                .First(project => project["path"]!.GetValue<string>() == "packages/app/package.json");
            Assert.Equal("@demo/app", app["name"]!.GetValue<string>());
            Assert.Equal("1.2.3", app["version"]!.GetValue<string>());
            Assert.Equal("module", app["packageType"]!.GetValue<string>());
            Assert.Equal("pnpm@9.12.0", app["packageManager"]!.GetValue<string>());
            Assert.True(app["hasTypeScriptDependency"]!.GetValue<bool>());
            Assert.Equal("^5.6.0", app["typescriptVersion"]!.GetValue<string>());
            Assert.True(app["isTestProject"]!.GetValue<bool>());
            Assert.Contains("vitest", app["testFrameworks"]!.AsArray().Select(node => node!.GetValue<string>()));
            var frameworks = app["frameworks"]!.AsArray().Select(node => node!.GetValue<string>()).ToList();
            Assert.Contains("react", frameworks);
            Assert.Contains("vite", frameworks);
            Assert.Equal("^18.2.0", app["dependencies"]!["react"]!.GetValue<string>());
            Assert.Equal("vitest run", app["scripts"]!["test"]!.GetValue<string>());
            var compilerOptions = app["compilerOptions"]!.AsObject();
            Assert.Equal("ES2022", compilerOptions["target"]!.GetValue<string>());
            Assert.Equal("Bundler", compilerOptions["moduleResolution"]!.GetValue<string>());
            Assert.True(compilerOptions["strict"]!.GetValue<bool>());
            Assert.Equal("react-jsx", compilerOptions["jsx"]!.GetValue<string>());
            Assert.Equal(["src"], app["include"]!.AsArray().Select(node => node!.GetValue<string>()));
            Assert.Equal(["dist"], app["exclude"]!.AsArray().Select(node => node!.GetValue<string>()));
            Assert.Equal(2, app["tsconfigs"]!.AsArray().Count);

            var analysis = result.Output["analysis"]!.AsObject();
            Assert.True(analysis["isMonorepo"]!.GetValue<bool>());
            var workspaceFiles = analysis["workspaceFiles"]!.AsArray().Select(node => node!.GetValue<string>()).ToList();
            Assert.Contains("pnpm-workspace.yaml", workspaceFiles);
            Assert.Contains("package.json", workspaceFiles);
            Assert.Contains("pnpm-lock.yaml", analysis["lockfiles"]!.AsArray().Select(node => node!.GetValue<string>()));
            Assert.Contains("eslint.config.js", analysis["eslintConfigs"]!.AsArray().Select(node => node!.GetValue<string>()));
            Assert.Contains(".prettierrc", analysis["prettierConfigs"]!.AsArray().Select(node => node!.GetValue<string>()));
            Assert.Equal(".editorconfig", analysis["editorConfig"]!.GetValue<string>());
            Assert.Equal(3, analysis["tsconfigFiles"]!.AsArray().Count);
            Assert.Equal(3, analysis["packageJsonFiles"]!.AsArray().Count);
        }

        /// <summary>Verifies tsc diagnostics are returned as structured compiler objects.</summary>
        [Fact]
        public async Task Diagnostics_returns_structured_typescript_diagnostics()
        {
            using var fixture = new ToolingFixture();
            fixture.Write("tsconfig.json", """{"compilerOptions": {"strict": true}}""");
            fixture.Write("src/app.ts", "export const value: number = 'wrong';");
            fixture.Write("node_modules/typescript/bin/tsc", """
                console.log("src/app.ts(3,7): error TS2322: Type 'string' is not assignable to type 'number'.");
                console.log("src/app.ts(10,11): error TS2345: Argument of type 'number' is not assignable to parameter of type 'string'.");
                console.log("src/app.ts(12,3): error TS6133: 'unused' is declared but its value is never read.");
                console.log("src/app.ts(1,1): warning TS9999: Sample warning diagnostic.");
                console.log("error TS5083: Cannot read file '/missing/tsconfig.json'.");
                process.exit(2);
                """);

            var capability = new TypeScriptDiagnosticsCapability();
            var result = await fixture.InvokeAsync(capability, """{"path":"tsconfig.json"}""");

            Assert.True(result.Success, result.Error);
            Assert.False(result.Output!["success"]!.GetValue<bool>());
            Assert.Equal(2, result.Output["exitCode"]!.GetValue<int>());
            Assert.Equal(4, result.Output["errorCount"]!.GetValue<int>());
            Assert.Equal(1, result.Output["warningCount"]!.GetValue<int>());
            Assert.Equal(5, result.Output["diagnosticCount"]!.GetValue<int>());
            Assert.False(result.Output["truncated"]!.GetValue<bool>());

            var diagnostics = result.Output["diagnostics"]!.AsArray().Select(node => node!.AsObject()).ToList();
            var typeError = diagnostics.First(item => item["id"]!.GetValue<string>() == "TS2322");
            Assert.Equal("error", typeError["severity"]!.GetValue<string>());
            Assert.Equal("type", typeError["category"]!.GetValue<string>());
            Assert.Equal("typescript", typeError["origin"]!.GetValue<string>());
            Assert.Equal("src/app.ts", typeError["file"]!.GetValue<string>());
            Assert.Equal(3, typeError["line"]!.GetValue<int>());
            Assert.Equal(7, typeError["column"]!.GetValue<int>());
            Assert.False(string.IsNullOrWhiteSpace(typeError["suggestedRemediation"]!.GetValue<string>()));

            var configError = diagnostics.First(item => item["id"]!.GetValue<string>() == "TS5083");
            Assert.Equal("config", configError["category"]!.GetValue<string>());
            Assert.Null(configError["file"]);
            Assert.Null(configError["line"]);

            var warnings = await fixture.InvokeAsync(capability, """{"path":"tsconfig.json","severity":"warning"}""");
            Assert.True(warnings.Success, warnings.Error);
            Assert.Equal(1, warnings.Output!["diagnosticCount"]!.GetValue<int>());
            Assert.Equal("TS9999", warnings.Output["diagnostics"]![0]!["id"]!.GetValue<string>());

            var truncated = await fixture.InvokeAsync(capability, """{"path":"tsconfig.json","max_diagnostics":2}""");
            Assert.True(truncated.Success, truncated.Error);
            Assert.Equal(2, truncated.Output!["diagnosticCount"]!.GetValue<int>());
            Assert.True(truncated.Output["truncated"]!.GetValue<bool>());
        }

        /// <summary>Verifies diagnostics reports a clear failure when no tsconfig is found.</summary>
        [Fact]
        public async Task Diagnostics_fails_when_no_tsconfig_exists()
        {
            using var fixture = new ToolingFixture();
            var capability = new TypeScriptDiagnosticsCapability();
            var result = await fixture.InvokeAsync(capability, "{}");

            Assert.False(result.Success);
            Assert.Equal("project_not_found", result.ErrorCode);
            Assert.Contains("tsconfig", result.Error, StringComparison.OrdinalIgnoreCase);
        }

        private sealed class ToolingFixture : IDisposable
        {
            private readonly string _root;

            public ToolingFixture()
            {
                _ = typeof(TypeScriptSyntaxContributor).Assembly;
                _root = Path.Combine(Path.GetTempPath(), "aio-typescript-tooling-" + Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(_root);
            }

            public void Write(string relativePath, string content)
            {
                var full = Path.Combine(_root, relativePath);
                Directory.CreateDirectory(Path.GetDirectoryName(full)!);
                File.WriteAllText(full, content);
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
