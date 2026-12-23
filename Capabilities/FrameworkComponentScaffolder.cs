using System.Text.Json;
using System.Text.Json.Nodes;
using AIO.Sdk;
using AIO.Sdk.Capabilities;
using AioMcp.Plugins.CodeIntelligence.Sdk.Frameworks;
using AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Capabilities
{
    /// <summary>
    /// Shared component-creation capability implementation for every supported framework. Generates
    /// idiomatic, colocated component folders scoped to a workspace/package directory. It only writes
    /// deterministic templates; it does not implement a framework parser.
    /// </summary>
    internal static partial class FrameworkComponentScaffolder
    {
        private const string TsLanguage = "ts";
        private const string JsLanguage = "js";

        private static readonly HashSet<string> AllowedStyles = new(StringComparer.OrdinalIgnoreCase)
        {
            "module.css", "module.scss", "module.less", "css", "scss", "less", "tailwind", "none"
        };


        internal static async Task<CapabilityResult> CreateAsync(
            string frameworkId,
            CapabilityInvocation invocation,
            CancellationToken cancellationToken)
        {
            if (!TypeScriptFrameworkCatalog.Has(frameworkId))
            {
                return CapabilityResult.Fail($"Unknown framework '{frameworkId}'.", "framework_not_found");
            }

            string name;
            string? directoryArgument;
            string? outputPathArgument;
            string languageArgument;
            string styleArgument;
            bool includeTests;
            bool includeStorybook;
            bool includeIndex;
            try
            {
                var arguments = invocation.Arguments;
                name = CapabilityArguments.GetRequiredString(arguments, "name");
                directoryArgument = CapabilityArguments.GetOptionalString(arguments, "directory");
                outputPathArgument = CapabilityArguments.GetOptionalString(arguments, "output_path");
                languageArgument = (CapabilityArguments.GetOptionalString(arguments, "language") ?? TsLanguage).Trim().ToLowerInvariant();
                styleArgument = (CapabilityArguments.GetOptionalString(arguments, "style") ?? DefaultStyle(frameworkId)).Trim().ToLowerInvariant();
                includeTests = CapabilityArguments.GetOptionalBool(arguments, "tests", true);
                includeStorybook = CapabilityArguments.GetOptionalBool(arguments, "storybook", false);
                includeIndex = CapabilityArguments.GetOptionalBool(arguments, "index", true);
            }
            catch (ArgumentException ex)
            {
                return CapabilityResult.Fail(ex.Message, "invalid_arguments");
            }

            if (!IsValidComponentName(name))
            {
                return CapabilityResult.Fail(
                    "Argument 'name' must be a PascalCase identifier such as UserCard.",
                    "invalid_arguments");
            }

            var isTs = languageArgument switch
            {
                "ts" or "typescript" => true,
                "js" or "javascript" => false,
                _ => (bool?)null
            };
            if (isTs is null)
            {
                return CapabilityResult.Fail("Argument 'language' must be 'ts' or 'js'.", "invalid_arguments");
            }

            if (frameworkId == "angular" && isTs == false)
            {
                return CapabilityResult.Fail("Angular components require TypeScript; use language 'ts'.", "invalid_arguments");
            }

            if (!AllowedStyles.Contains(styleArgument))
            {
                return CapabilityResult.Fail(
                    "Argument 'style' must be one of module.css, module.scss, module.less, css, scss, less, tailwind or none.",
                    "invalid_arguments");
            }

            var project = invocation.Services.Project;
            var projectRoot = NormalizePath(Path.GetFullPath(project.RootPath));
            string scopeRoot;
            try
            {
                scopeRoot = string.IsNullOrWhiteSpace(directoryArgument)
                    ? projectRoot
                    : NormalizePath(Path.GetFullPath(project.ResolvePath(directoryArgument.Trim())));
            }
            catch (UnauthorizedAccessException ex)
            {
                return CapabilityResult.Fail(ex.Message, "path_outside_project");
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
            {
                return CapabilityResult.Fail(ex.Message, "invalid_path");
            }

            if (!IsWithinRoot(projectRoot, scopeRoot))
            {
                return CapabilityResult.Fail("The directory scope must stay inside the project root.", "path_outside_project");
            }

            if (!Directory.Exists(scopeRoot))
            {
                return CapabilityResult.Fail(
                    $"Directory scope '{directoryArgument}' was not found. Create or choose an existing workspace/package directory.",
                    "directory_not_found");
            }

            var outputPath = string.IsNullOrWhiteSpace(outputPathArgument)
                ? DefaultOutputPath(frameworkId, name)
                : outputPathArgument.Trim().Replace('\\', '/');
            if (Path.IsPathRooted(outputPath))
            {
                return CapabilityResult.Fail("Argument 'output_path' must be relative to the directory scope.", "invalid_arguments");
            }

            string componentDirectory;
            try
            {
                componentDirectory = NormalizePath(Path.GetFullPath(Path.Combine(scopeRoot, outputPath)));
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
            {
                return CapabilityResult.Fail(ex.Message, "invalid_path");
            }

            if (!IsWithinRoot(projectRoot, componentDirectory) || !IsWithinRoot(scopeRoot, componentDirectory))
            {
                return CapabilityResult.Fail("The component folder must stay inside the directory scope and project root.", "path_outside_project");
            }

            var notes = new List<string>();
            var files = BuildFiles(frameworkId, name, styleArgument, isTs == true, includeTests, includeStorybook, includeIndex, notes);
            var written = new List<string>();
            foreach (var file in files)
            {
                var fullPath = NormalizePath(Path.GetFullPath(Path.Combine(componentDirectory, file.Name)));
                if (!IsWithinRoot(componentDirectory, fullPath))
                {
                    return CapabilityResult.Fail($"Generated file path '{file.Name}' escapes the component directory.", "path_outside_project");
                }

                if (File.Exists(fullPath))
                {
                    return CapabilityResult.Fail(
                        $"Target file '{RelativePath(projectRoot, fullPath)}' already exists; choose another name, output_path or directory.",
                        "file_exists");
                }
            }

            try
            {
                Directory.CreateDirectory(componentDirectory);
                foreach (var file in files)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var fullPath = Path.Combine(componentDirectory, file.Name);
                    Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
                    await File.WriteAllTextAsync(fullPath, file.Content, cancellationToken).ConfigureAwait(false);
                    written.Add(RelativePath(projectRoot, fullPath));
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return CapabilityResult.Fail($"Could not write generated component files: {ex.Message}", "file_write_failed");
            }

            var payload = new JsonObject
            {
                ["framework"] = frameworkId,
                ["componentName"] = name,
                ["directory"] = RelativePath(projectRoot, scopeRoot),
                ["componentDirectory"] = RelativePath(projectRoot, componentDirectory),
                ["language"] = isTs == true ? TsLanguage : JsLanguage,
                ["style"] = styleArgument,
                ["files"] = new JsonArray(written.Select(path => (JsonNode?)path).ToArray()),
                ["notes"] = new JsonArray(notes.Select(note => (JsonNode?)note).ToArray())
            };
            return CapabilityResult.Ok(payload);
        }

        private static string DefaultStyle(string frameworkId) => frameworkId switch
        {
            "angular" => "scss",
            "react" or "nextjs" or "remix" or "preact" or "solidjs" or "qwik" => "module.css",
            _ => "css"
        };

        private static string DefaultOutputPath(string frameworkId, string name)
        {
            var kebab = ToKebabCase(name);
            return frameworkId switch
            {
                "angular" => $"src/app/components/{kebab}",
                "svelte" => $"src/lib/components/{name}",
                "nuxt" => $"components/{name}",
                "ember" => $"app/components/{kebab}",
                _ => $"src/components/{name}"
            };
        }

        private static List<ScaffoldFile> BuildFiles(
            string frameworkId,
            string name,
            string style,
            bool isTs,
            bool tests,
            bool storybook,
            bool index,
            List<string> notes)
        {
            return frameworkId switch
            {
                "react" => BuildReact(frameworkId, name, style, isTs, tests, storybook, index, notes),
                "nextjs" => BuildNextJs(frameworkId, name, style, isTs, tests, storybook, index, notes),
                "preact" => BuildPreact(frameworkId, name, style, isTs, tests, storybook, index, notes),
                "solidjs" => BuildSolid(frameworkId, name, style, isTs, tests, storybook, index, notes),
                "vue" => BuildVue(frameworkId, name, style, isTs, tests, storybook, index, notes),
                "nuxt" => BuildNuxt(frameworkId, name, style, isTs, tests, storybook, index, notes),
                "angular" => BuildAngular(frameworkId, name, style, isTs, tests, storybook, index, notes),
                "svelte" => BuildSvelte(frameworkId, name, style, isTs, tests, storybook, index, notes),
                "astro" => BuildAstro(frameworkId, name, style, isTs, tests, storybook, index, notes),
                "qwik" => BuildQwik(frameworkId, name, style, isTs, tests, storybook, index, notes),
                "lit" => BuildLit(frameworkId, name, style, isTs, tests, storybook, index, notes),
                "ember" => BuildEmber(frameworkId, name, style, isTs, tests, storybook, index, notes),
                "remix" => BuildRemix(frameworkId, name, style, isTs, tests, storybook, index, notes),
                _ => []
            };
        }

        private static bool IsValidComponentName(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Length > 64 || !char.IsUpper(name[0]))
            {
                return false;
            }

            foreach (var character in name)
            {
                if (!char.IsLetterOrDigit(character))
                {
                    return false;
                }
            }

            return true;
        }

        private static string ToKebabCase(string name)
        {
            var builder = new System.Text.StringBuilder();
            for (var i = 0; i < name.Length; i++)
            {
                var character = name[i];
                if (char.IsUpper(character) && i > 0)
                {
                    builder.Append('-');
                }

                builder.Append(char.ToLowerInvariant(character));
            }

            return builder.ToString();
        }

        private static bool IsWithinRoot(string root, string path)
        {
            if (string.Equals(root, path, StringComparison.Ordinal))
            {
                return true;
            }

            var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            var prefix = root.EndsWith(Path.DirectorySeparatorChar) ? root : root + Path.DirectorySeparatorChar;
            return path.StartsWith(prefix, comparison);
        }

        private static string RelativePath(string rootPath, string fullPath)
        {
            var relative = Path.GetRelativePath(rootPath, fullPath).Replace('\\', '/');
            return relative.Length == 0 ? "." : relative;
        }

        private static string NormalizePath(string path)
        {
            var full = Path.GetFullPath(path);
            return !OperatingSystem.IsWindows() && full.StartsWith("/private/", StringComparison.Ordinal)
                ? full["/private".Length..]
                : full;
        }

        private sealed record ScaffoldFile(string Name, string Content);

        private sealed record StyleInfo(ScaffoldFile? StyleFile, string? ImportLine, Func<string, string> ClassNameExpression)
        {
            internal static StyleInfo Create(string frameworkId, string name, string style, bool isTs)
            {
                if (style.Equals("none", StringComparison.OrdinalIgnoreCase))
                {
                    return new StyleInfo(null, null, variable => variable);
                }

                if (style.Equals("tailwind", StringComparison.OrdinalIgnoreCase))
                {
                    return new StyleInfo(null, null, variable =>
                        $"[ \"flex flex-col gap-2\", {variable} ].filter(Boolean).join(\" \")");
                }

                var extension = style.EndsWith("scss", StringComparison.OrdinalIgnoreCase) ? "scss"
                    : style.EndsWith("less", StringComparison.OrdinalIgnoreCase) ? "less"
                    : "css";
                var modular = style.StartsWith("module.", StringComparison.OrdinalIgnoreCase);
                var fileName = modular ? $"{name}.module.{extension}" : $"{name}.{extension}";
                var styleFile = new ScaffoldFile(
                    fileName,
                    $".root {{\n  display: flex;\n  flex-direction: column;\n  gap: 0.5rem;\n}}\n");
                var importLine = modular
                    ? $"import styles from \"./{fileName}\";"
                    : $"import \"./{fileName}\";";
                Func<string, string> classNameExpression = modular
                    ? variable => $"[styles.root, {variable}].filter(Boolean).join(\" \")"
                    : variable => $"[ \"{ToKebabCase(name)}\", {variable} ].filter(Boolean).join(\" \")";
                return new StyleInfo(styleFile, importLine, classNameExpression);
            }
        }
    }
}
