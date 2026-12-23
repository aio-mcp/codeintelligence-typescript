using System.ComponentModel;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Text.Json.Nodes;
using AIO.Sdk;
using AIO.Sdk.Capabilities;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Capabilities
{
    /// <summary>
    /// Runs the TypeScript compiler in no-emit mode for a tsconfig project and returns compiler
    /// diagnostics as structured objects instead of raw console output.
    /// </summary>
    public sealed class TypeScriptDiagnosticsCapability : ICapability
    {
        /// <summary>The stable capability identifier.</summary>
        public const string CapabilityId = "codeintelligence.typescript.diagnostics";

        private static readonly Regex LocatedDiagnosticRegex = new(
            @"^(?<file>.+?)\((?<line>\d+),(?<column>\d+)\):\s+(?<severity>error|warning|message|suggestion|info)\s+(?<id>TS\d+):\s+(?<message>.+)$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private static readonly Regex GlobalDiagnosticRegex = new(
            @"^(?<severity>error|warning|message|suggestion|info)\s+(?<id>TS\d+):\s+(?<message>.+)$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        /// <summary>Describes the structured TypeScript diagnostics capability.</summary>
        public CapabilityDescriptor Describe() => new()
        {
            Id = CapabilityId,
            Name = "TypeScript Diagnostics",
            Description =
                "Type-checks a TypeScript project with tsc --noEmit and returns structured compiler diagnostics with " +
                "id, severity, message, category, file, line, column, origin and suggested remediation.",
            Tags = ["typescript", "node", "diagnostics", "warnings", "errors", "build", "static-analysis", "code.quality"],
            Categories = ["typescript", "software.typescript-engineering", "codeintelligence"],
            Inputs = ["project"],
            Outputs = ["diagnostics"],
            Permissions = [AioPermission.FileSystemRead, AioPermission.ProcessExecution],
            InputSchema = JsonNode.Parse(
                """
                {
                  "type": "object",
                  "properties": {
                    "path": {
                      "type": "string",
                      "description": "Optional project, tsconfig, package directory or source file path relative to the project root. Defaults to the project root."
                    },
                    "tsconfig": {
                      "type": "string",
                      "description": "Optional explicit tsconfig path relative to the project root. Overrides tsconfig discovery."
                    },
                    "severity": {
                      "oneOf": [{ "type": "string" }, { "type": "array", "items": { "type": "string" } }],
                      "description": "Optional severity filter: error, warning, message, suggestion or info."
                    },
                    "max_diagnostics": {
                      "type": "integer",
                      "minimum": 1,
                      "maximum": 1000,
                      "description": "Maximum diagnostics returned. Defaults to 200."
                    }
                  },
                  "additionalProperties": false
                }
                """)
        };

        /// <summary>Runs tsc --noEmit for the target project and parses diagnostics.</summary>
        public async Task<CapabilityResult> ExecuteAsync(CapabilityInvocation invocation, CancellationToken cancellationToken)
        {
            string? path;
            string? tsconfigArgument;
            int maxDiagnostics;
            IReadOnlyList<string> severityFilter;
            try
            {
                path = CapabilityArguments.GetOptionalString(invocation.Arguments, "path");
                tsconfigArgument = CapabilityArguments.GetOptionalString(invocation.Arguments, "tsconfig");
                maxDiagnostics = Math.Clamp(CapabilityArguments.GetOptionalInt(invocation.Arguments, "max_diagnostics") ?? 200, 1, 1000);
                severityFilter = CapabilityArguments.GetOptionalStringList(invocation.Arguments, "severity");
            }
            catch (ArgumentException ex)
            {
                return CapabilityResult.Fail(ex.Message, "invalid_arguments");
            }

            var rootPath = invocation.Services.Project.RootPath;
            string targetPath;
            try
            {
                targetPath = string.IsNullOrWhiteSpace(path)
                    ? Path.GetFullPath(rootPath)
                    : invocation.Services.Project.ResolvePath(path);
            }
            catch (UnauthorizedAccessException ex)
            {
                return CapabilityResult.Fail(ex.Message, "path_outside_project");
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
            {
                return CapabilityResult.Fail(ex.Message, "invalid_path");
            }

            if (!File.Exists(targetPath) && !Directory.Exists(targetPath))
            {
                return CapabilityResult.Fail($"Path '{path}' was not found.", "file_not_found");
            }

            string? explicitTsconfig = null;
            if (!string.IsNullOrWhiteSpace(tsconfigArgument))
            {
                try
                {
                    explicitTsconfig = invocation.Services.Project.ResolvePath(tsconfigArgument);
                }
                catch (UnauthorizedAccessException ex)
                {
                    return CapabilityResult.Fail(ex.Message, "path_outside_project");
                }
                catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
                {
                    return CapabilityResult.Fail(ex.Message, "invalid_path");
                }

                if (!File.Exists(explicitTsconfig))
                {
                    return CapabilityResult.Fail($"tsconfig '{tsconfigArgument}' was not found.", "file_not_found");
                }
            }

            var tsconfigPath = ResolveTsconfig(rootPath, targetPath, explicitTsconfig);
            if (tsconfigPath is null)
            {
                return CapabilityResult.Fail(
                    "No tsconfig.json was found for the requested path. Add a tsconfig.json project configuration or pass 'tsconfig'.",
                    "project_not_found");
            }

            var tsconfigDirectory = Path.GetDirectoryName(tsconfigPath)!;
            var localCompiler = FindLocalCompiler(rootPath, tsconfigDirectory);
            var useNode = localCompiler is not null;
            var startInfo = new ProcessStartInfo
            {
                FileName = useNode ? "node" : "tsc",
                WorkingDirectory = rootPath,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };
            if (useNode)
            {
                startInfo.ArgumentList.Add(localCompiler!);
            }

            startInfo.ArgumentList.Add("--noEmit");
            startInfo.ArgumentList.Add("--pretty");
            startInfo.ArgumentList.Add("false");
            startInfo.ArgumentList.Add("--project");
            startInfo.ArgumentList.Add(tsconfigPath);

            Process? process;
            try
            {
                process = Process.Start(startInfo);
            }
            catch (Win32Exception ex)
            {
                return CapabilityResult.Fail(
                    useNode
                        ? $"Could not start node to run the local TypeScript compiler: {ex.Message}. Ensure Node.js is installed and available on PATH."
                        : $"Could not start tsc: {ex.Message}. Install TypeScript in the project (for example npm install --save-dev typescript) or make tsc available on PATH.",
                    useNode ? "node_not_found" : "typescript_not_found");
            }

            if (process is null)
            {
                return CapabilityResult.Fail(
                    useNode ? "Could not start node." : "Could not start tsc.",
                    useNode ? "node_not_found" : "typescript_not_found");
            }

            using (process)
            {
                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                timeout.CancelAfter(TimeSpan.FromMinutes(2));
                var stdoutTask = process.StandardOutput.ReadToEndAsync(timeout.Token);
                var stderrTask = process.StandardError.ReadToEndAsync(timeout.Token);
                try
                {
                    await process.WaitForExitAsync(timeout.Token);
                }
                catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
                {
                    TryKill(process);
                    return CapabilityResult.Fail("tsc timed out after 2 minutes.", "build_timeout");
                }

                var stdout = await stdoutTask;
                var stderr = await stderrTask;
                var output = stdout + "\n" + stderr;
                var parsed = ParseDiagnostics(
                    rootPath,
                    output,
                    maxDiagnostics,
                    severityFilter,
                    out var truncated);
                var errors = parsed.Count(item =>
                    string.Equals((string?)item["severity"], "error", StringComparison.OrdinalIgnoreCase));
                var warnings = parsed.Count(item =>
                    string.Equals((string?)item["severity"], "warning", StringComparison.OrdinalIgnoreCase));

                return CapabilityResult.Ok(new JsonObject
                {
                    ["target"] = RelativePath(rootPath, tsconfigPath),
                    ["success"] = process.ExitCode == 0,
                    ["exitCode"] = process.ExitCode,
                    ["errorCount"] = errors,
                    ["warningCount"] = warnings,
                    ["diagnosticCount"] = parsed.Count,
                    ["truncated"] = truncated,
                    ["diagnostics"] = new JsonArray(parsed.ToArray<JsonNode?>()),
                    ["outputSummary"] = parsed.Count == 0 && process.ExitCode != 0
                        ? Truncate(output, 1500)
                        : null
                });
            }
        }

        private static List<JsonObject> ParseDiagnostics(
            string rootPath,
            string output,
            int maxDiagnostics,
            IReadOnlyList<string> severityFilter,
            out bool truncated)
        {
            var results = new List<JsonObject>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            truncated = false;
            foreach (var rawLine in output.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries))
            {
                var line = rawLine.Trim();
                if (line.Length == 0)
                {
                    continue;
                }

                var located = LocatedDiagnosticRegex.Match(line);
                Match? match = located.Success ? located : null;
                if (match is null)
                {
                    var global = GlobalDiagnosticRegex.Match(line);
                    if (global.Success)
                    {
                        match = global;
                    }
                }

                if (match is null)
                {
                    continue;
                }

                var severity = match.Groups["severity"].Value.ToLowerInvariant();
                if (severityFilter.Count > 0 &&
                    !severityFilter.Contains(severity, StringComparer.OrdinalIgnoreCase))
                {
                    continue;
                }

                var id = match.Groups["id"].Value;
                var rawFile = match.Groups["file"].Success ? match.Groups["file"].Value.Trim() : string.Empty;
                var message = match.Groups["message"].Value.Trim();
                var filePath = ResolveDiagnosticPath(rootPath, rawFile);
                var lineNumber = match.Groups["line"].Success && int.TryParse(match.Groups["line"].Value, out var parsedLine)
                    ? parsedLine
                    : (int?)null;
                var columnNumber = match.Groups["column"].Success && int.TryParse(match.Groups["column"].Value, out var parsedColumn)
                    ? parsedColumn
                    : (int?)null;
                var key = $"{severity}|{id}|{filePath}|{lineNumber}|{columnNumber}|{message}";
                if (!seen.Add(key))
                {
                    continue;
                }

                if (results.Count >= maxDiagnostics)
                {
                    truncated = true;
                    continue;
                }

                results.Add(new JsonObject
                {
                    ["id"] = id,
                    ["severity"] = severity,
                    ["message"] = message,
                    ["category"] = DiagnosticCategory(id),
                    ["origin"] = "typescript",
                    ["file"] = string.IsNullOrWhiteSpace(filePath) ? null : filePath,
                    ["line"] = lineNumber,
                    ["column"] = columnNumber,
                    ["suggestedRemediation"] = SuggestedRemediation(id)
                });
            }

            return results;
        }

        private static string? ResolveTsconfig(string rootPath, string targetPath, string? explicitTsconfig)
        {
            if (explicitTsconfig is not null)
            {
                return explicitTsconfig;
            }

            if (File.Exists(targetPath))
            {
                var fileName = Path.GetFileName(targetPath);
                if (fileName.StartsWith("tsconfig", StringComparison.OrdinalIgnoreCase) &&
                    fileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
                {
                    return Path.GetFullPath(targetPath);
                }
            }

            var directory = File.Exists(targetPath)
                ? Path.GetDirectoryName(targetPath)!
                : Path.GetFullPath(targetPath);
            return FindUpwards(rootPath, directory, "tsconfig.json");
        }

        private static string? FindLocalCompiler(string rootPath, string startDirectory)
        {
            var root = NormalizePath(rootPath);
            var directory = Path.GetFullPath(startDirectory);
            while (!string.IsNullOrWhiteSpace(directory))
            {
                var candidate = Path.Combine(directory, "node_modules", "typescript", "bin", "tsc");
                if (File.Exists(candidate))
                {
                    return Path.GetFullPath(candidate);
                }

                var parent = Path.GetDirectoryName(directory);
                if (parent is null ||
                    string.Equals(parent, directory, StringComparison.Ordinal) ||
                    !IsWithinRoot(root, NormalizePath(parent)))
                {
                    break;
                }

                directory = parent;
            }

            return null;
        }

        private static string? FindUpwards(string rootPath, string startDirectory, string fileName)
        {
            var root = NormalizePath(rootPath);
            var directory = Path.GetFullPath(startDirectory);
            while (!string.IsNullOrWhiteSpace(directory))
            {
                var candidate = Path.Combine(directory, fileName);
                if (File.Exists(candidate))
                {
                    return candidate;
                }

                var parent = Path.GetDirectoryName(directory);
                if (parent is null ||
                    string.Equals(parent, directory, StringComparison.Ordinal) ||
                    !IsWithinRoot(root, NormalizePath(parent)))
                {
                    break;
                }

                directory = parent;
            }

            return null;
        }

        private static bool IsWithinRoot(string root, string path)
        {
            if (string.Equals(root, path, StringComparison.Ordinal))
            {
                return true;
            }

            var comparison = OperatingSystem.IsWindows()
                ? StringComparison.OrdinalIgnoreCase
                : StringComparison.Ordinal;
            var prefix = root.EndsWith(Path.DirectorySeparatorChar) ? root : root + Path.DirectorySeparatorChar;
            return path.StartsWith(prefix, comparison);
        }

        private static string DiagnosticCategory(string id)
        {
            if (id.Length < 3 || !int.TryParse(id.AsSpan(2), out var number))
            {
                return "other";
            }

            return number switch
            {
                >= 1000 and < 2000 => "syntax",
                >= 2000 and < 3000 => "type",
                >= 4000 and < 5000 => "declaration",
                >= 5000 and < 6000 => "config",
                >= 6000 and < 7000 => "option",
                _ => "other"
            };
        }

        private static string? SuggestedRemediation(string id)
        {
            return id.ToUpperInvariant() switch
            {
                "TS2322" => "Type is not assignable: narrow or convert the value, or correct the declared type.",
                "TS2345" => "Argument type does not match the parameter type; adapt the argument or the function signature.",
                "TS2307" => "Module not found: verify the import path, tsconfig moduleResolution/baseUrl/paths and installed type declarations.",
                "TS2339" or "TS2551" => "Property does not exist on the type: check the type definition or add the missing member.",
                "TS2554" => "Wrong number of arguments: update the call site or the function signature.",
                "TS2531" or "TS2532" or "TS18048" => "Value may be null or undefined: narrow with a check, optional chaining or a default value.",
                "TS18046" or "TS2571" => "Type is unknown: validate or narrow the value before accessing members.",
                "TS7006" or "TS7031" => "Implicit any: add an explicit type annotation or improve context so inference can work.",
                "TS7053" => "Implicit any index: type the key or use a typed Map/Record instead.",
                "TS2741" or "TS2739" or "TS2740" => "Missing or incompatible required properties: satisfy the target interface or type fully.",
                "TS6133" or "TS6192" or "TS6196" => "Unused declaration: remove it or use it as intended.",
                "TS1005" or "TS1128" or "TS1109" => "Syntax error: inspect the reported token and the surrounding punctuation or brackets.",
                "TS18003" => "No inputs found: check include/files/exclude in tsconfig.json.",
                "TS5053" or "TS5055" => "Compiler option conflict: align tsconfig options such as noEmit, declaration and composite.",
                "TS5083" => "Cannot read an extended config: verify the extends path exists and resolves from tsconfig.json.",
                "TS2304" => "Cannot find name: check imports, declarations, and lib/types configuration in tsconfig.json.",
                "TS2367" => "Comparison appears unintentional because the operand types do not overlap; verify the condition.",
                "TS2300" or "TS2451" => "Duplicate or conflicting declaration: rename or remove the duplicate symbol.",
                "TS2416" or "TS2420" => "Class or interface does not correctly implement the base contract; update members to match.",
                "TS2769" => "No overload matches the call: check argument types and overload signatures.",
                _ => null
            };
        }

        private static string? ResolveDiagnosticPath(string rootPath, string rawFile)
        {
            if (string.IsNullOrWhiteSpace(rawFile))
            {
                return null;
            }

            if (Path.IsPathRooted(rawFile))
            {
                return RelativePath(rootPath, rawFile);
            }

            var combined = Path.Combine(rootPath, rawFile);
            try
            {
                return RelativePath(rootPath, Path.GetFullPath(combined));
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
            {
                return rawFile;
            }
        }

        private static string RelativePath(string rootPath, string fullPath)
        {
            if (string.IsNullOrWhiteSpace(fullPath))
            {
                return string.Empty;
            }

            try
            {
                var normalizedRoot = NormalizePath(rootPath);
                var normalizedFull = NormalizePath(fullPath);
                var relative = Path.GetRelativePath(normalizedRoot, normalizedFull).Replace('\\', '/');
                return relative.StartsWith("..", StringComparison.Ordinal) ? normalizedFull : relative;
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
            {
                return fullPath;
            }
        }

        private static string NormalizePath(string path)
        {
            var full = Path.GetFullPath(path);
            return !OperatingSystem.IsWindows() &&
                   full.StartsWith("/private/", StringComparison.Ordinal)
                ? full["/private".Length..]
                : full;
        }

        private static string Truncate(string text, int maxLength) =>
            text.Length <= maxLength ? text.Trim() : text[..maxLength].Trim() + "...";

        private static void TryKill(Process process)
        {
            try
            {
                process.Kill(entireProcessTree: true);
            }
            catch (InvalidOperationException)
            {
            }
            catch (Win32Exception)
            {
            }
        }
    }
}
