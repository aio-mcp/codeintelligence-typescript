using System.Text.Json;
using System.Text.Json.Nodes;
using AIO.Sdk;
using AIO.Sdk.Capabilities;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Capabilities
{
    /// <summary>
    /// Exposes TypeScript project metadata needed by engineering skills: package manifests, tsconfig
    /// compiler options, scripts, dependencies, workspaces, detected test frameworks, ESLint/Prettier
    /// configuration and monorepo markers.
    /// </summary>
    public sealed class TypeScriptProjectInspectCapability : ICapability
    {
        /// <summary>The stable capability identifier.</summary>
        public const string CapabilityId = "codeintelligence.typescript.project.inspect";

        private static readonly string[] IgnoredDirectories =
        [
            ".git", ".idea", ".vs", ".vscode", "node_modules", "bower_components",
            "dist", "build", "out", "coverage", ".next", ".nuxt", ".turbo", ".cache",
            ".svelte-kit", ".angular", ".output", "bin", "obj", "target"
        ];

        private static readonly string[] WorkspaceMarkers =
            ["pnpm-workspace.yaml", "lerna.json", "nx.json", "turbo.json", "rush.json"];

        private static readonly string[] Lockfiles =
            ["package-lock.json", "npm-shrinkwrap.json", "yarn.lock", "pnpm-lock.yaml", "bun.lockb", "bun.lock"];

        private static readonly (string Package, string Label)[] TestFrameworkDetectors =
        [
            ("vitest", "vitest"),
            ("jest", "jest"),
            ("mocha", "mocha"),
            ("ava", "ava"),
            ("tap", "tap"),
            ("@playwright/test", "playwright"),
            ("cypress", "cypress"),
            ("@web/test-runner", "web-test-runner"),
            ("karma", "karma"),
            ("jasmine", "jasmine"),
            ("ts-jest", "ts-jest"),
            ("@swc/jest", "swc-jest")
        ];

        private static readonly (string Package, string Label)[] FrameworkDetectors =
        [
            ("react", "react"),
            ("react-dom", "react"),
            ("vue", "vue"),
            ("@angular/core", "angular"),
            ("svelte", "svelte"),
            ("@sveltejs/kit", "svelte"),
            ("next", "nextjs"),
            ("nuxt", "nuxt"),
            ("@nestjs/core", "nestjs"),
            ("express", "express"),
            ("fastify", "fastify"),
            ("koa", "koa"),
            ("astro", "astro"),
            ("solid-js", "solidjs"),
            ("@solidjs/start", "solidjs"),
            ("preact", "preact"),
            ("lit", "lit"),
            ("lit-element", "lit"),
            ("@builder.io/qwik", "qwik"),
            ("@builder.io/qwik-city", "qwik"),
            ("ember-source", "ember"),
            ("ember-cli", "ember"),
            ("@remix-run/react", "remix"),
            ("@remix-run/node", "remix"),
            ("@remix-run/dev", "remix"),
            ("electron", "electron"),
            ("vite", "vite"),
            ("webpack", "webpack")
        ];

        private static readonly (string FileNameOrPrefix, string Label)[] FrameworkConfigDetectors =
        [
            ("angular.json", "angular"),
            ("next.config.", "nextjs"),
            ("nuxt.config.", "nuxt"),
            ("svelte.config.", "svelte"),
            ("astro.config.", "astro"),
            ("remix.config.", "remix"),
            ("solid.config.", "solidjs"),
            ("ember-cli-build.js", "ember"),
            (".ember-cli", "ember")
        ];

        private static readonly Dictionary<string, string> FrameworkSkillMap = new(StringComparer.OrdinalIgnoreCase)
        {
            ["react"] = "react-engineering",
            ["nextjs"] = "nextjs-engineering",
            ["vue"] = "vue-engineering",
            ["nuxt"] = "nuxt-engineering",
            ["angular"] = "angular-engineering",
            ["solidjs"] = "solidjs-engineering",
            ["svelte"] = "svelte-engineering",
            ["astro"] = "astro-engineering",
            ["preact"] = "preact-engineering",
            ["ember"] = "ember-engineering",
            ["qwik"] = "qwik-engineering",
            ["remix"] = "remix-engineering",
            ["lit"] = "lit-engineering"
        };

        /// <summary>Describes the TypeScript project inspection capability.</summary>
        public CapabilityDescriptor Describe() => new()
        {
            Id = CapabilityId,
            Name = "Inspect TypeScript Project",
            Description =
                "Reads TypeScript/JavaScript project metadata: package.json and tsconfig.json files (including JSONC comments), " +
                "compiler options, scripts, dependencies, workspaces/monorepos, per-directory framework and framework-skill detection, test framework detection, " +
                "ESLint/Prettier configuration and lockfiles.",
            Tags = ["file.read", "typescript", "node", "npm", "project", "metadata", "diagnostics"],
            Categories = ["typescript", "software.typescript-engineering", "codeintelligence"],
            Inputs = ["project"],
            Outputs = ["metadata"],
            Permissions = [AioPermission.FileSystemRead],
            InputSchema = JsonNode.Parse(
                """
                {
                  "type": "object",
                  "properties": {
                    "path": {
                      "type": "string",
                      "description": "Optional project, package.json, tsconfig, directory or source file path relative to the project root. Defaults to the whole project."
                    }
                  },
                  "additionalProperties": false
                }
                """)
        };

        /// <summary>Inspects the requested TypeScript package or project metadata.</summary>
        public Task<CapabilityResult> ExecuteAsync(CapabilityInvocation invocation, CancellationToken cancellationToken)
        {
            string? path;
            try
            {
                path = CapabilityArguments.GetOptionalString(invocation.Arguments, "path");
            }
            catch (ArgumentException ex)
            {
                return Task.FromResult(CapabilityResult.Fail(ex.Message, "invalid_arguments"));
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
                return Task.FromResult(CapabilityResult.Fail(ex.Message, "path_outside_project"));
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
            {
                return Task.FromResult(CapabilityResult.Fail(ex.Message, "invalid_path"));
            }

            if (!File.Exists(targetPath) && !Directory.Exists(targetPath))
            {
                return Task.FromResult(CapabilityResult.Fail($"Path '{path}' was not found.", "file_not_found"));
            }

            try
            {
                var packages = new List<string>();
                var tsconfigs = new List<string>();
                var markers = new MarkerCollector(rootPath);

                if (File.Exists(targetPath))
                {
                    var directory = Path.GetDirectoryName(targetPath)!;
                    var fileName = Path.GetFileName(targetPath);
                    if (fileName.Equals("package.json", StringComparison.OrdinalIgnoreCase))
                    {
                        packages.Add(Path.GetFullPath(targetPath));
                        AddTopLevelTsconfigs(directory, tsconfigs);
                    }
                    else if (IsTsconfigFile(fileName))
                    {
                        tsconfigs.Add(Path.GetFullPath(targetPath));
                        var package = FindNearestFile(rootPath, directory, "package.json");
                        if (package is not null)
                        {
                            packages.Add(package);
                        }
                    }
                    else
                    {
                        var package = FindNearestFile(rootPath, directory, "package.json");
                        if (package is not null)
                        {
                            packages.Add(package);
                        }

                        var tsconfig = FindNearestTsconfig(rootPath, directory);
                        if (tsconfig is not null)
                        {
                            tsconfigs.Add(tsconfig);
                        }
                    }

                    foreach (var file in SafeEnumerateFiles(directory, SearchOption.TopDirectoryOnly))
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        markers.Observe(file);
                    }
                }
                else
                {
                    ScanDirectory(rootPath, Path.GetFullPath(targetPath), packages, tsconfigs, markers, cancellationToken);
                }

                var projects = BuildProjects(rootPath, packages, tsconfigs, markers);
                var testProjects = new JsonArray();
                foreach (var project in projects)
                {
                    if (project["isTestProject"] is JsonValue testValue && testValue.TryGetValue<bool>(out var isTest) && isTest &&
                        project["path"] is JsonValue pathValue && pathValue.TryGetValue<string>(out var projectPath))
                    {
                        testProjects.Add(projectPath);
                    }
                }

                var payload = new JsonObject
                {
                    ["target"] = RelativePath(rootPath, targetPath),
                    ["projectCount"] = projects.Count,
                    ["projects"] = new JsonArray(projects.Select(project => (JsonNode?)project).ToArray()),
                    ["testProjects"] = testProjects,
                    ["testProjectCount"] = testProjects.Count,
                    ["analysis"] = markers.Build(projects)
                };

                return Task.FromResult(CapabilityResult.Ok(payload));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                return Task.FromResult(CapabilityResult.Fail(
                    $"Could not inspect TypeScript project metadata: {ex.Message}",
                    "project_inspection_failed"));
            }
        }

        private static void ScanDirectory(
            string rootPath,
            string directory,
            List<string> packages,
            List<string> tsconfigs,
            MarkerCollector markers,
            CancellationToken cancellationToken)
        {
            var stack = new Stack<string>();
            stack.Push(directory);
            while (stack.Count > 0)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var current = stack.Pop();
                foreach (var file in SafeEnumerateFiles(current, SearchOption.TopDirectoryOnly))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var fileName = Path.GetFileName(file);
                    if (fileName.Equals("package.json", StringComparison.OrdinalIgnoreCase))
                    {
                        packages.Add(Path.GetFullPath(file));
                    }
                    else if (IsTsconfigFile(fileName))
                    {
                        tsconfigs.Add(Path.GetFullPath(file));
                    }

                    markers.Observe(file);
                }

                foreach (var child in SafeEnumerateDirectories(current))
                {
                    if (!IsIgnored(rootPath, child))
                    {
                        stack.Push(child);
                    }
                }
            }
        }

        private static void AddTopLevelTsconfigs(string directory, List<string> tsconfigs)
        {
            foreach (var file in SafeEnumerateFiles(directory, SearchOption.TopDirectoryOnly))
            {
                if (IsTsconfigFile(Path.GetFileName(file)))
                {
                    tsconfigs.Add(Path.GetFullPath(file));
                }
            }
        }

        private static List<JsonObject> BuildProjects(
            string rootPath,
            List<string> packages,
            List<string> tsconfigs,
            MarkerCollector markers)
        {
            var groups = new Dictionary<string, ProjectGroup>(StringComparer.OrdinalIgnoreCase);
            foreach (var package in packages.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                var directory = Path.GetDirectoryName(package)!;
                var group = GetOrAddGroup(groups, directory);
                group.PackageJson = package;
            }

            foreach (var tsconfig in tsconfigs.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                var directory = Path.GetDirectoryName(tsconfig)!;
                var group = GetOrAddGroup(groups, directory);
                group.Tsconfigs.Add(tsconfig);
            }

            var projects = new List<JsonObject>();
            foreach (var group in groups.Values)
            {
                projects.Add(BuildProject(rootPath, group, markers));
            }

            projects.Sort((left, right) => string.CompareOrdinal(
                (string?)left["path"],
                (string?)right["path"]));
            return projects;
        }

        private static ProjectGroup GetOrAddGroup(Dictionary<string, ProjectGroup> groups, string directory)
        {
            if (!groups.TryGetValue(directory, out var group))
            {
                group = new ProjectGroup(directory);
                groups[directory] = group;
            }

            return group;
        }

        private static JsonObject BuildProject(string rootPath, ProjectGroup group, MarkerCollector markers)
        {
            var directory = group.Directory;
            JsonObject? packageRoot = null;
            string? packageJsonError = null;
            if (group.PackageJson is not null)
            {
                try
                {
                    packageRoot = JsonConfigReader.ParseFile(group.PackageJson) as JsonObject;
                    if (packageRoot is null)
                    {
                        packageJsonError = "package.json must contain a JSON object.";
                    }
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
                {
                    packageJsonError = ex.Message;
                }
            }

            group.Tsconfigs.Sort(StringComparer.Ordinal);
            var primaryTsconfig = group.Tsconfigs
                .FirstOrDefault(path => Path.GetFileName(path).Equals("tsconfig.json", StringComparison.OrdinalIgnoreCase))
                ?? group.Tsconfigs.FirstOrDefault();

            JsonObject? tsconfigRoot = null;
            string? tsconfigError = null;
            if (primaryTsconfig is not null)
            {
                try
                {
                    tsconfigRoot = JsonConfigReader.ParseFile(primaryTsconfig) as JsonObject;
                    if (tsconfigRoot is null)
                    {
                        tsconfigError = "tsconfig must contain a JSON object.";
                    }
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
                {
                    tsconfigError = ex.Message;
                }
            }

            var scripts = CloneObjectOrEmpty(packageRoot, "scripts");
            var dependencies = CloneObjectOrEmpty(packageRoot, "dependencies");
            var devDependencies = CloneObjectOrEmpty(packageRoot, "devDependencies");
            var peerDependencies = CloneObjectOrEmpty(packageRoot, "peerDependencies");
            var optionalDependencies = CloneObjectOrEmpty(packageRoot, "optionalDependencies");

            var dependencyObjects = new[] { dependencies, devDependencies, peerDependencies, optionalDependencies };
            var dependencyNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var dependencyObject in dependencyObjects)
            {
                foreach (var pair in dependencyObject)
                {
                    dependencyNames.Add(pair.Key);
                }
            }

            var workspaces = new List<string>();
            if (packageRoot?["workspaces"] is JsonArray workspaceArray)
            {
                foreach (var item in workspaceArray)
                {
                    if (item is JsonValue value && value.TryGetValue<string>(out var workspace) &&
                        !string.IsNullOrWhiteSpace(workspace))
                    {
                        workspaces.Add(workspace);
                    }
                }
            }
            else if (packageRoot?["workspaces"] is JsonObject workspaceObject &&
                     workspaceObject["packages"] is JsonArray packageArray)
            {
                foreach (var item in packageArray)
                {
                    if (item is JsonValue value && value.TryGetValue<string>(out var workspace) &&
                        !string.IsNullOrWhiteSpace(workspace))
                    {
                        workspaces.Add(workspace);
                    }
                }
            }

            var testFrameworks = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var (package, label) in TestFrameworkDetectors)
            {
                if (dependencyNames.Contains(package))
                {
                    testFrameworks.Add(label);
                }
            }

            foreach (var pair in scripts)
            {
                if (pair.Value is not JsonValue commandValue || !commandValue.TryGetValue<string>(out var command))
                {
                    continue;
                }

                if (command.Contains("node --test", StringComparison.OrdinalIgnoreCase))
                {
                    testFrameworks.Add("node-test");
                }

                if (command.Contains("vitest", StringComparison.OrdinalIgnoreCase))
                {
                    testFrameworks.Add("vitest");
                }
                else if (command.Contains("jest", StringComparison.OrdinalIgnoreCase))
                {
                    testFrameworks.Add("jest");
                }
                else if (command.Contains("mocha", StringComparison.OrdinalIgnoreCase))
                {
                    testFrameworks.Add("mocha");
                }
                else if (command.Contains("playwright", StringComparison.OrdinalIgnoreCase))
                {
                    testFrameworks.Add("playwright");
                }
                else if (command.Contains("cypress", StringComparison.OrdinalIgnoreCase))
                {
                    testFrameworks.Add("cypress");
                }
            }

            var frameworks = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var (package, label) in FrameworkDetectors)
            {
                if (dependencyNames.Contains(package))
                {
                    frameworks.Add(label);
                }
            }

            foreach (var (pattern, label) in FrameworkConfigDetectors)
            {
                try
                {
                    var matched = pattern.EndsWith('.')
                        ? Directory.EnumerateFiles(directory, pattern + "*", SearchOption.TopDirectoryOnly).Any()
                        : File.Exists(Path.Combine(directory, pattern));
                    if (matched)
                    {
                        frameworks.Add(label);
                    }
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                }
            }

            var frameworkSkills = frameworks
                .Where(FrameworkSkillMap.ContainsKey)
                .Select(label => FrameworkSkillMap[label])
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(skill => skill, StringComparer.Ordinal)
                .ToList();

            var hasTestScript = scripts.Any(pair => pair.Key.Equals("test", StringComparison.OrdinalIgnoreCase));
            var isTestProject = testFrameworks.Count > 0 || (hasTestScript && HasTestPath(directory));
            var hasTypeScriptDependency = dependencyNames.Contains("typescript");
            string? typescriptVersion = null;
            foreach (var dependencyObject in dependencyObjects)
            {
                if (dependencyObject["typescript"] is JsonValue versionValue &&
                    versionValue.TryGetValue<string>(out var version))
                {
                    typescriptVersion = version;
                    break;
                }
            }

            var packageName = GetString(packageRoot, "name");
            var name = string.IsNullOrWhiteSpace(packageName)
                ? Path.GetFileName(directory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar))
                : packageName;

            var projectPath = group.PackageJson is not null
                ? RelativePath(rootPath, group.PackageJson)
                : primaryTsconfig is not null
                    ? RelativePath(rootPath, primaryTsconfig)
                    : RelativePath(rootPath, directory);

            var project = new JsonObject
            {
                ["path"] = projectPath,
                ["directory"] = RelativePath(rootPath, directory),
                ["name"] = name,
                ["version"] = GetString(packageRoot, "version"),
                ["packageJson"] = group.PackageJson is null ? null : RelativePath(rootPath, group.PackageJson),
                ["tsconfig"] = primaryTsconfig is null ? null : RelativePath(rootPath, primaryTsconfig),
                ["tsconfigs"] = new JsonArray(group.Tsconfigs
                    .Select(path => (JsonNode?)RelativePath(rootPath, path))
                    .ToArray()),
                ["packageType"] = GetString(packageRoot, "type"),
                ["isPrivate"] = GetBool(packageRoot, "private"),
                ["isWorkspaceRoot"] = workspaces.Count > 0,
                ["workspaces"] = new JsonArray(workspaces.Select(workspace => (JsonNode?)workspace).ToArray()),
                ["packageManager"] = GetString(packageRoot, "packageManager") ?? DetectPackageManager(directory),
                ["scripts"] = scripts,
                ["dependencies"] = dependencies,
                ["devDependencies"] = devDependencies,
                ["peerDependencies"] = peerDependencies,
                ["optionalDependencies"] = optionalDependencies,
                ["testFrameworks"] = new JsonArray(testFrameworks
                    .OrderBy(label => label, StringComparer.Ordinal)
                    .Select(label => (JsonNode?)label)
                    .ToArray()),
                ["isTestProject"] = isTestProject,
                ["frameworks"] = new JsonArray(frameworks
                    .OrderBy(label => label, StringComparer.Ordinal)
                    .Select(label => (JsonNode?)label)
                    .ToArray()),
                ["frameworkSkills"] = new JsonArray(frameworkSkills
                    .Select(skill => (JsonNode?)skill)
                    .ToArray()),
                ["hasTypeScriptDependency"] = hasTypeScriptDependency,
                ["typescriptVersion"] = typescriptVersion,
                ["compilerOptions"] = CloneNode(tsconfigRoot?["compilerOptions"]),
                ["extends"] = CloneNode(tsconfigRoot?["extends"]),
                ["include"] = CloneNode(tsconfigRoot?["include"]),
                ["exclude"] = CloneNode(tsconfigRoot?["exclude"]),
                ["files"] = CloneNode(tsconfigRoot?["files"]),
                ["references"] = CloneNode(tsconfigRoot?["references"]),
                ["packageJsonError"] = packageJsonError,
                ["tsconfigError"] = tsconfigError
            };

            if (workspaces.Count > 0 && group.PackageJson is not null)
            {
                markers.AddWorkspaceFile(RelativePath(rootPath, group.PackageJson));
            }

            return project;
        }

        private static JsonObject CloneObjectOrEmpty(JsonObject? source, string property)
        {
            return source?[property] is JsonObject value
                ? (JsonObject)CloneNode(value)!
                : new JsonObject();
        }

        private static JsonNode? CloneNode(JsonNode? node) =>
            node is null ? null : JsonNode.Parse(node.ToJsonString());

        private static string? GetString(JsonObject? source, string property)
        {
            return source?[property] is JsonValue value && value.TryGetValue<string>(out var text)
                ? text
                : null;
        }

        private static bool? GetBool(JsonObject? source, string property)
        {
            return source?[property] is JsonValue value && value.TryGetValue<bool>(out var flag)
                ? flag
                : null;
        }

        private static bool IsTsconfigFile(string fileName) =>
            fileName.StartsWith("tsconfig", StringComparison.OrdinalIgnoreCase) &&
            fileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase);

        private static string? DetectPackageManager(string directory)
        {
            if (File.Exists(Path.Combine(directory, "pnpm-lock.yaml")))
            {
                return "pnpm";
            }

            if (File.Exists(Path.Combine(directory, "yarn.lock")))
            {
                return "yarn";
            }

            if (File.Exists(Path.Combine(directory, "bun.lockb")) || File.Exists(Path.Combine(directory, "bun.lock")))
            {
                return "bun";
            }

            if (File.Exists(Path.Combine(directory, "package-lock.json")) ||
                File.Exists(Path.Combine(directory, "npm-shrinkwrap.json")))
            {
                return "npm";
            }

            return null;
        }

        private static bool HasTestPath(string directory)
        {
            var segments = directory.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            return segments.Any(segment =>
                segment.Equals("test", StringComparison.OrdinalIgnoreCase) ||
                segment.Equals("tests", StringComparison.OrdinalIgnoreCase) ||
                segment.Equals("__tests__", StringComparison.OrdinalIgnoreCase) ||
                segment.Equals("spec", StringComparison.OrdinalIgnoreCase) ||
                segment.Equals("specs", StringComparison.OrdinalIgnoreCase));
        }

        private static string? FindNearestTsconfig(string rootPath, string startDirectory)
        {
            return FindNearest(rootPath, startDirectory, parent =>
                SafeEnumerateFiles(parent, SearchOption.TopDirectoryOnly)
                    .Where(file => IsTsconfigFile(Path.GetFileName(file)))
                    .OrderBy(file => Path.GetFileName(file).Equals("tsconfig.json", StringComparison.OrdinalIgnoreCase) ? 0 : 1)
                    .ThenBy(file => file, StringComparer.Ordinal)
                    .FirstOrDefault());
        }

        private static string? FindNearestFile(string rootPath, string startDirectory, string fileName)
        {
            return FindNearest(rootPath, startDirectory, parent =>
            {
                var candidate = Path.Combine(parent, fileName);
                return File.Exists(candidate) ? candidate : null;
            });
        }

        private static string? FindNearest(string rootPath, string startDirectory, Func<string, string?> probe)
        {
            var root = NormalizePath(rootPath);
            var directory = Path.GetFullPath(startDirectory);
            while (!string.IsNullOrWhiteSpace(directory))
            {
                var found = probe(directory);
                if (!string.IsNullOrWhiteSpace(found))
                {
                    return Path.GetFullPath(found);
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

        private static IEnumerable<string> SafeEnumerateFiles(string directory, SearchOption option)
        {
            try
            {
                return Directory.EnumerateFiles(directory, "*", option).ToList();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return [];
            }
        }

        private static IEnumerable<string> SafeEnumerateDirectories(string directory)
        {
            try
            {
                return Directory.EnumerateDirectories(directory, "*", SearchOption.TopDirectoryOnly).ToList();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return [];
            }
        }

        private static bool IsIgnored(string rootPath, string directory)
        {
            var relative = Path.GetRelativePath(rootPath, directory);
            var segments = relative.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            return segments.Any(segment => IgnoredDirectories.Contains(segment, StringComparer.OrdinalIgnoreCase));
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

        private static string RelativePath(string rootPath, string fullPath)
        {
            var normalizedRoot = NormalizePath(rootPath);
            var normalizedFull = NormalizePath(fullPath);
            var relative = Path.GetRelativePath(normalizedRoot, normalizedFull).Replace('\\', '/');
            return relative.StartsWith("..", StringComparison.Ordinal) ? normalizedFull : relative;
        }

        private static string NormalizePath(string path)
        {
            var full = Path.GetFullPath(path);
            return !OperatingSystem.IsWindows() &&
                   full.StartsWith("/private/", StringComparison.Ordinal)
                ? full["/private".Length..]
                : full;
        }

        private sealed class ProjectGroup
        {
            internal ProjectGroup(string directory)
            {
                Directory = directory;
            }

            internal string Directory { get; }
            internal string? PackageJson { get; set; }
            internal List<string> Tsconfigs { get; } = [];
        }

        private sealed class MarkerCollector
        {
            private readonly string _rootPath;
            private readonly HashSet<string> _workspaceFiles = new(StringComparer.OrdinalIgnoreCase);
            private readonly HashSet<string> _lockfiles = new(StringComparer.OrdinalIgnoreCase);
            private readonly HashSet<string> _eslintConfigs = new(StringComparer.OrdinalIgnoreCase);
            private readonly HashSet<string> _prettierConfigs = new(StringComparer.OrdinalIgnoreCase);
            private string? _editorConfig;

            internal MarkerCollector(string rootPath)
            {
                _rootPath = rootPath;
            }

            internal void Observe(string filePath)
            {
                var fileName = Path.GetFileName(filePath);
                var relative = RelativePath(_rootPath, filePath);
                if (WorkspaceMarkers.Contains(fileName, StringComparer.OrdinalIgnoreCase))
                {
                    _workspaceFiles.Add(relative);
                }

                if (Lockfiles.Contains(fileName, StringComparer.OrdinalIgnoreCase))
                {
                    _lockfiles.Add(relative);
                }

                if (fileName.StartsWith(".eslintrc", StringComparison.OrdinalIgnoreCase) ||
                    fileName.StartsWith("eslint.config.", StringComparison.OrdinalIgnoreCase))
                {
                    _eslintConfigs.Add(relative);
                }

                if (fileName.StartsWith(".prettierrc", StringComparison.OrdinalIgnoreCase) ||
                    fileName.StartsWith("prettier.config.", StringComparison.OrdinalIgnoreCase))
                {
                    _prettierConfigs.Add(relative);
                }

                if (fileName.Equals(".editorconfig", StringComparison.OrdinalIgnoreCase) && _editorConfig is null)
                {
                    _editorConfig = relative;
                }
            }

            internal void AddWorkspaceFile(string relativePath) => _workspaceFiles.Add(relativePath);

            internal JsonObject Build(List<JsonObject> projects)
            {
                var tsconfigFiles = projects
                    .SelectMany(project => project["tsconfigs"] is JsonArray array
                        ? array.Select(item => item?.GetValue<string>()).Where(item => item is not null).Cast<string>()
                        : [])
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(path => path, StringComparer.Ordinal)
                    .ToList();
                var packageJsonFiles = projects
                    .Select(project => project["packageJson"]?.GetValue<string>())
                    .Where(path => !string.IsNullOrWhiteSpace(path))
                    .Cast<string>()
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(path => path, StringComparer.Ordinal)
                    .ToList();
                var frameworkProjects = new SortedDictionary<string, SortedSet<string>>(StringComparer.OrdinalIgnoreCase);
                foreach (var project in projects)
                {
                    var projectPath = project["path"]?.GetValue<string>();
                    if (string.IsNullOrWhiteSpace(projectPath) || project["frameworks"] is not JsonArray frameworks)
                    {
                        continue;
                    }

                    foreach (var frameworkNode in frameworks)
                    {
                        if (frameworkNode is not JsonValue value || !value.TryGetValue<string>(out var framework))
                        {
                            continue;
                        }

                        if (!frameworkProjects.TryGetValue(framework, out var owners))
                        {
                            owners = new SortedSet<string>(StringComparer.Ordinal);
                            frameworkProjects[framework] = owners;
                        }

                        owners.Add(projectPath);
                    }
                }

                var frameworkProjectsJson = new JsonObject();
                foreach (var (framework, owners) in frameworkProjects)
                {
                    frameworkProjectsJson[framework] = new JsonArray(owners.Select(path => (JsonNode?)path).ToArray());
                }

                return new JsonObject
                {
                    ["isMonorepo"] = _workspaceFiles.Count > 0,
                    ["workspaceFiles"] = ToJsonArray(_workspaceFiles),
                    ["lockfiles"] = ToJsonArray(_lockfiles),
                    ["eslintConfigs"] = ToJsonArray(_eslintConfigs),
                    ["prettierConfigs"] = ToJsonArray(_prettierConfigs),
                    ["editorConfig"] = _editorConfig,
                    ["tsconfigFiles"] = new JsonArray(tsconfigFiles.Select(path => (JsonNode?)path).ToArray()),
                    ["packageJsonFiles"] = new JsonArray(packageJsonFiles.Select(path => (JsonNode?)path).ToArray()),
                    ["frameworkProjects"] = frameworkProjectsJson
                };
            }

            private static JsonArray ToJsonArray(IEnumerable<string> values) =>
                new(values
                    .OrderBy(value => value, StringComparer.Ordinal)
                    .Select(value => (JsonNode?)value)
                    .ToArray());
        }
    }
}
