using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using AIO.Sdk.Skills;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Skills
{
    /// <summary>
    /// Single source of truth for the TypeScript engineering skills contributed by this plugin. Each
    /// skill keeps its metadata in code for discoverability and its detailed guidance in an embedded
    /// Markdown resource so individual skills can be loaded without loading the entire collection.
    /// </summary>
    internal static class TypeScriptSkillCatalog
    {
        private const string ResourcePrefix = "AioMcp.Plugins.CodeIntelligence.TypeScript.Skills.Content.";
        private const string SkillVersion = "1.0.0";
        private static readonly string[] TypeScriptFileTypes = [".ts", ".tsx", ".mts", ".cts"];
        private static readonly string[] AnalysisCapabilities =
            ["codeintelligence.symbol.search", "codeintelligence.symbol.read"];
        private static readonly string[] EditCapabilities = ["codeintelligence.code.edit"];
        private static readonly string[] ProjectCapabilities = ["codeintelligence.typescript.project.inspect"];
        private static readonly string[] DiagnosticCapabilities =
            ["codeintelligence.typescript.diagnostics", "codeintelligence.typescript.project.inspect"];

        private static readonly IReadOnlyList<TypeScriptSkillDefinition> Definitions =
        [
            Define(
                "typescript-engineering",
                "TypeScript Engineering Playbook",
                "Entry point for professional TypeScript engineering. Routes tasks such as refactoring, debugging, testing, performance, security, diagnostics and release preparation to the relevant focused TypeScript skills, and explains how to combine code intelligence with engineering judgement.",
                ["typescript", "software-engineering", "workflow"],
                ["Review this TypeScript project and decide what engineering guidance applies", "Refactor a TypeScript class safely", "Investigate a TypeScript function before changing it", "Prepare a TypeScript change for review"],
                ["Start by identifying the task type and loading only the focused skills that apply.", "Gather facts with code intelligence before proposing edits.", "Use the smallest justified change and verify it with type checks and tests."],
                ["Know the project's tsconfig target, module system, strictness flags and test runner before applying language-specific advice."],
                [],
                AnalysisCapabilities,
                []),

            Define(
                "typescript-solid",
                "SOLID in TypeScript",
                "Practical application of SRP, OCP, LSP, ISP and DIP in TypeScript: spotting real violations, choosing composition or interfaces only when justified, organising dependency direction and refactoring safely.",
                ["typescript", "design", "solid", "architecture"],
                ["Refactor a TypeScript class with multiple unrelated responsibilities", "Review an interface with too many members", "Fix a Liskov substitution violation in a class hierarchy", "Decide whether a service should depend on an interface"],
                ["Use SRP, OCP, LSP, ISP and DIP as diagnostic lenses, not automatic reasons to add interfaces.", "Prefer composition and small role-based interfaces over deep inheritance.", "Verify refactors with focused tests and code intelligence symbol context."],
                ["Identify actual change pressure and ownership before splitting classes or introducing abstractions."],
                [],
                AnalysisCapabilities.Concat(EditCapabilities).ToArray(),
                []),

            Define(
                "typescript-dry",
                "DRY in TypeScript",
                "Distinguishes duplicated knowledge from coincidentally similar code, guides extraction of shared helpers or generics, and explains when small duplication is cheaper than coupling TypeScript modules together.",
                ["typescript", "design", "dry", "maintainability"],
                ["Two functions duplicate validation rules that change together- should they share code?", "Find repeated logic in a TypeScript service", "Review whether a shared generic helper is justified"],
                ["Check whether duplicated fragments encode the same rule or merely look alike.", "Extract shared knowledge into a cohesive function or module with a meaningful name.", "Avoid generalising until at least two or three real callers vary along the same axis."],
                ["Do not merge code that is expected to evolve for different reasons."],
                [],
                AnalysisCapabilities.Concat(EditCapabilities).ToArray(),
                []),

            Define(
                "typescript-kiss",
                "KISS in TypeScript",
                "Reduces accidental complexity in TypeScript: flattens control flow, removes needless abstraction layers, simplifies type signatures and keeps intent obvious while preserving behaviour.",
                ["typescript", "design", "kiss", "readability"],
                ["Simplify a hard-to-read TypeScript function", "Remove unnecessary layers around a repository", "Make control flow explicit in a function with nested conditions"],
                ["Prefer straightforward control flow, early returns and named intermediate values.", "Remove abstractions that do not hide real variability.", "Keep behaviour identical and use tests as regression protection."],
                ["Do not simplify away required invariants, validation or async boundaries."],
                [],
                AnalysisCapabilities.Concat(EditCapabilities).ToArray(),
                []),

            Define(
                "typescript-yagni",
                "YAGNI in TypeScript",
                "Prevents speculative abstractions, unused generics, unused extension points and unnecessary configurability in TypeScript, while explaining how to recognise when a real near-term requirement justifies design for change.",
                ["typescript", "design", "yagni", "maintainability"],
                ["Remove speculative interfaces and extension points", "Decide whether to add a plugin architecture now", "Review a configuration object with unused settings"],
                ["Implement against current requirements and evidence of change.", "Delete or defer unused layers, flags and abstractions.", "Introduce extensibility only when a second concrete variation exists."],
                ["Do not remove public compatibility surfaces or documented extension points without checking consumers."],
                [],
                AnalysisCapabilities.Concat(EditCapabilities).ToArray(),
                []),

            Define(
                "typescript-architecture",
                "TypeScript Software Architecture",
                "Trade-off-driven architecture guidance for TypeScript: separation of concerns, layering, Clean/Hexagonal/Ports and Adapters, dependency direction, domain modelling, package boundaries and circular dependency avoidance.",
                ["typescript", "architecture", "design", "boundaries"],
                ["Review the layers and dependency direction of a TypeScript workspace", "Decide whether Clean Architecture is justified for this app", "Find circular imports between modules", "Design a port and adapter for an external service"],
                ["Expose accurate structural facts first, then apply only the architectural pattern the project's complexity warrants.", "Document dependency direction and enforce it with package boundaries, lint rules or tests.", "Prefer simple module boundaries and explicit contracts over ceremonial abstractions."],
                ["Assess team size, deployment model, change frequency and domain complexity before recommending Clean Architecture or DDD."],
                [],
                AnalysisCapabilities.Concat(ProjectCapabilities).Concat(EditCapabilities).ToArray(),
                []),

            Define(
                "typescript-project-structure",
                "TypeScript Project Structure & Organisation",
                "Practical TypeScript package, workspace, folder and module organisation for small, medium and larger applications: feature vs layer folders, shared packages, public exports, naming, tests and dependency management.",
                ["typescript", "architecture", "project-structure", "organisation"],
                ["Organise a new TypeScript workspace with app, domain and tests packages", "Review folders and module exports in a growing repository", "Find internal modules leaking into public package exports", "Decide where shared utilities and test projects belong"],
                ["Inspect actual packages, tsconfigs and workspace definitions before proposing moves.", "Optimise structure for navigation, ownership and dependency clarity.", "Keep small projects simple; split packages only for real boundaries."],
                ["Check package exports, path aliases, build scripts and CI configuration before moving files."],
                [],
                AnalysisCapabilities.Concat(ProjectCapabilities).ToArray(),
                []),

            Define(
                "typescript-api-design",
                "TypeScript Public API Design",
                "Designs deliberate, minimal and maintainable public TypeScript APIs: exported types, naming, unions and literals over boolean flags, options objects, generics, overloads, declaration output and versioning.",
                ["typescript", "design", "api", "public-api"],
                ["Review a public library API before release", "Reduce accidental public exports from a TypeScript package", "Improve discriminated unions and options types on a service interface"],
                ["Minimise public surface and make contracts explicit in exported types.", "Favour clear names, small interfaces and options objects over optional-parameter explosion.", "Check emitted declarations and compatibility for public members."],
                ["Do not break published API signatures without a versioning and compatibility plan."],
                [],
                AnalysisCapabilities.Concat(ProjectCapabilities).Concat(EditCapabilities).ToArray(),
                []),

            Define(
                "typescript-language-and-types",
                "Modern TypeScript Language & Type Design",
                "Applies modern TypeScript type design safely based on tsconfig: strictness flags, unions and narrowing, generics and constraints, discriminated unions, utility types, type-only imports and erasable syntax.",
                ["typescript", "language", "types", "strictness", "idioms"],
                ["Choose between interface, type alias and class for a domain value", "Replace boolean flags with a discriminated union", "Fix strictNullChecks errors in a model", "Decide whether to use a generic constraint"],
                ["Confirm tsconfig target, module and strictness flags before using newer syntax.", "Prefer precise unions and narrowing over broad any or unsafe casts.", "Keep public contracts explicit and test edge cases."],
                ["Features such as satisfies, const type parameters, decorators and erasableSyntaxOnly depend on the compiler version and configuration."],
                [],
                AnalysisCapabilities.Concat(ProjectCapabilities).Concat(EditCapabilities).ToArray(),
                []),

            Define(
                "typescript-collections-and-iterators",
                "TypeScript Collections & Iteration",
                "Selects appropriate JavaScript and TypeScript collections and uses iteration deliberately: arrays, Map, Set, Record, typed arrays, iterators and generators, avoiding accidental quadratic scans and mutation surprises.",
                ["typescript", "language", "collections", "performance"],
                ["Choose between Array, Set, Map and Record for a lookup", "Review iteration over a large collection in a hot path", "Replace repeated array scans with a Map index", "Decide whether a generator improves clarity"],
                ["Match the collection to lookup, ordering and mutation needs.", "Prefer Map/Set for frequent membership checks and non-string keys.", "Measure before rewriting readable collection code for performance."],
                ["Readability usually wins unless profiling shows allocation or CPU cost on a hot path."],
                [],
                AnalysisCapabilities.Concat(EditCapabilities).ToArray(),
                []),

            Define(
                "typescript-errors-and-resources",
                "TypeScript Errors & Resource Management",
                "Robust TypeScript error handling and deterministic cleanup: unknown catch values, narrowing errors, meaningful error types, typed Result alternatives, finally blocks, AbortSignal and resource ownership.",
                ["typescript", "reliability", "exceptions", "resources"],
                ["Review error handling in a TypeScript service", "Fix a resource leak around streams or file handles", "Replace swallowed errors with actionable handling"],
                ["Treat caught values as unknown and narrow or translate them deliberately.", "Preserve cause and context, and only catch errors you can handle.", "Use try/finally, explicit cleanup and AbortSignal for cancellation-sensitive resources."],
                ["Do not catch errors merely to hide failures or expose internals and secrets to untrusted callers."],
                [],
                AnalysisCapabilities.Concat(EditCapabilities).ToArray(),
                []),

            Define(
                "typescript-async",
                "Async/Await in TypeScript",
                "Correct and efficient asynchronous TypeScript: async all the way, Promise typing, AbortSignal propagation, avoiding floating promises and blocking calls, Promise.all/allSettled trade-offs and async disposal patterns.",
                ["typescript", "async", "reliability", "performance"],
                ["Review async/await usage in a TypeScript service", "Add cancellation with AbortSignal to an async function", "Fix unhandled promise rejections or floating promises"],
                ["Keep asynchronous code asynchronous end to end and propagate AbortSignal where supported.", "Await or explicitly handle every promise; use void only with a deliberate error strategy.", "Choose Promise.all, allSettled or sequential execution based on failure and ordering semantics."],
                ["Avoid shared mutable state across concurrent awaits unless synchronised deliberately."],
                [],
                AnalysisCapabilities.Concat(DiagnosticCapabilities).ToArray(),
                []),

            Define(
                "typescript-concurrency",
                "TypeScript Concurrency & the Event Loop",
                "Concurrency and scheduling guidance for TypeScript and Node.js: the event loop, microtasks and timers, races and interleaving, serial queues, worker_threads for CPU-bound work, shared state and cancellation.",
                ["typescript", "concurrency", "node", "reliability"],
                ["Review shared state accessed across multiple awaited operations", "Move CPU-bound work off the Node.js event loop", "Investigate a race condition in asynchronous TypeScript code"],
                ["Identify ownership and sharing boundaries before choosing a concurrency primitive.", "Do not block the event loop with synchronous CPU-heavy or I/O work.", "Prefer immutability, message passing and explicit queues over shared mutexes."],
                ["Async/await syntax does not make critical sections atomic; reason about interleaving points between awaits."],
                [],
                AnalysisCapabilities.Concat(EditCapabilities).ToArray(),
                []),

            Define(
                "typescript-modules-and-dependencies",
                "TypeScript Modules, Packaging & Dependencies",
                "Practical TypeScript module systems and dependency management: ESM vs CommonJS, moduleResolution, package exports, path aliases, dependency injection and composition roots, and dependency risk awareness.",
                ["typescript", "modules", "packaging", "dependencies", "architecture"],
                ["Fix ESM and CommonJS interop problems in a TypeScript package", "Review tsconfig moduleResolution and package exports", "Replace service locator usage with an explicit composition root", "Audit dependency boundaries and package versions"],
                ["Align tsconfig module/moduleResolution with the runtime and package.json type/exports.", "Inject explicit dependencies at composition roots and avoid hidden global singletons.", "Keep dependencies deliberate and check versions and maintenance status."],
                ["Changing module format affects consumers, build tools and test runners; verify all entry points and declarations."],
                [],
                AnalysisCapabilities.Concat(ProjectCapabilities).ToArray(),
                []),

            Define(
                "typescript-testing",
                "TypeScript Testing Strategy",
                "Behaviour-focused TypeScript testing: unit, integration and end-to-end tests, isolation, fixtures, parameterised tests, fakes and mocks trade-offs, async/error/boundary tests, type tests and deterministic naming.",
                ["typescript", "testing", "quality"],
                ["Add unit tests for a TypeScript service", "Test an async function with cancellation", "Decide whether to mock a dependency", "Fix flaky or order-dependent TypeScript tests"],
                ["Describe observable behaviour in test names and arrange explicit dependencies.", "Prefer real lightweight fakes when they are clearer than mocking frameworks.", "Cover success, boundaries, errors and cancellation deterministically."],
                ["Match the test framework and assertion style already used by the project, such as Vitest, Jest, node:test or Mocha."],
                [],
                AnalysisCapabilities.Concat(EditCapabilities).Concat(ProjectCapabilities).ToArray(),
                []),

            Define(
                "typescript-performance",
                "TypeScript Performance & Hot Paths",
                "Measurement-led performance engineering for TypeScript and JavaScript hot paths: identifying frequent or latency-sensitive operations, profiling, reducing allocations and redundant work, and avoiding speculative micro-optimisation.",
                ["typescript", "performance", "profiling", "hot-paths"],
                ["Investigate slow TypeScript execution", "Optimise allocations in a hot loop", "Profile a Node.js request path", "Review if repeated serialization is costing performance"],
                ["Measure before optimising and confirm the path is actually hot.", "Change one variable at a time and compare with benchmarks or profiles.", "Keep readability unless the measured gain justifies complexity."],
                ["Do not claim performance improvements without measurements or a confirmed performance requirement."],
                [],
                AnalysisCapabilities.Concat(EditCapabilities).ToArray(),
                []),

            Define(
                "typescript-memory-management",
                "TypeScript Memory, Leaks & Object Lifetimes",
                "Allocation- and lifetime-aware TypeScript engineering: garbage collection behaviour, closure captures, event listener leaks, timers and subscriptions, WeakMap/WeakSet, large buffers, streaming and measured optimisation.",
                ["typescript", "performance", "memory", "lifetimes"],
                ["Investigate a memory leak in a Node.js or browser TypeScript app", "Review event listener or subscription cleanup", "Decide when WeakMap is appropriate", "Stream a large file instead of buffering it"],
                ["Measure heap usage and identify retention paths first.", "Release listeners, timers, subscriptions and caches when their owner ends.", "Prefer streaming and bounded buffers for large data."],
                ["Do not store unbounded caches in module scope without eviction or a justified lifetime."],
                [],
                AnalysisCapabilities.Concat(EditCapabilities).ToArray(),
                []),

            Define(
                "typescript-static-analysis",
                "TypeScript Static Analysis, Linting & Formatting",
                "Interprets and resolves TypeScript compiler errors and strictness flags, configures typescript-eslint and formatting tools, manages ts-ignore and eslint-disable usage, and integrates type checks into CI.",
                ["typescript", "static-analysis", "diagnostics", "linting", "warnings"],
                ["Fix compiler errors and warnings in a TypeScript project", "Enable stricter tsconfig flags safely", "Investigate a typescript-eslint diagnostic", "Review unjustified ts-ignore suppressions"],
                ["Read the diagnostic id, severity and context before changing code.", "Fix root causes; suppress only narrowly with justification.", "Run the repository's type check, lint and format commands to verify changes."],
                ["Use the compiler flags, ESLint rules and formatter already configured rather than adding duplicate tooling."],
                [],
                DiagnosticCapabilities.Concat(AnalysisCapabilities).ToArray(),
                []),

            Define(
                "typescript-code-quality",
                "TypeScript Code Quality & Maintainability",
                "Uses code smells and complexity indicators as investigation prompts rather than mandates: large classes and functions, deep nesting, high complexity, long parameter lists, many dependencies, god objects, feature envy, primitive obsession and dead code.",
                ["typescript", "quality", "code-quality", "refactoring", "maintainability"],
                ["Review a large TypeScript class for maintainability problems", "Decide whether a long function needs refactoring", "Find dead code and excessive coupling in a TypeScript project"],
                ["Treat metrics and smells as signals to inspect, not automatic refactor instructions.", "Prioritise changes that improve comprehension or reduce real risk.", "Preserve behaviour with tests and avoid cosmetic churn."],
                ["A cohesive straightforward function can be long; splitting it into many tiny helpers may hurt comprehension."],
                [],
                AnalysisCapabilities.Concat(DiagnosticCapabilities).Concat(EditCapabilities).ToArray(),
                []),

            Define(
                "typescript-security",
                "TypeScript Security & Defensive Programming",
                "Secure TypeScript implementation: input validation, trust boundaries, XSS and injection risks, prototype pollution, path traversal, safe JSON parsing, URL handling, secret management, authentication boundaries and dependency risk.",
                ["typescript", "security", "defensive-programming"],
                ["Review a TypeScript endpoint for input validation and injection risks", "Check file path handling for traversal", "Review secrets, authentication and dependency security"],
                ["Validate at trust boundaries and use platform security primitives instead of custom crypto or parsers.", "Apply least privilege and avoid leaking internals in errors or logs.", "Check dependency versions, lockfiles and configuration defaults."],
                ["Security review requires knowing the threat model and trust boundaries; do not assume every internal function needs hardening."],
                [],
                AnalysisCapabilities.Concat(ProjectCapabilities).ToArray(),
                []),

            Define(
                "typescript-build-and-ci",
                "TypeScript Build, Packaging, CI & Quality Gates",
                "Practical TypeScript build and verification pipelines: tsc noEmit checks, emit or bundler builds, package exports and declaration output, ESLint/format checks, unit/integration tests, coverage, Node version matrix and CI caching.",
                ["typescript", "build", "ci", "quality-gates", "release"],
                ["Prepare a TypeScript release verification pipeline", "Review CI steps for a TypeScript workspace", "Add type check, lint and test steps to a TypeScript project"],
                ["Inspect existing CI, package manager, tsconfig files and scripts first.", "Run the repository's real type check, test, lint and build commands in a deterministic order.", "Gate on actionable failures and avoid adding redundant tools."],
                ["Respect repository-specific build scripts and only add gates that match project requirements."],
                [],
                DiagnosticCapabilities.Concat(ProjectCapabilities).ToArray(),
                []),

            Define(
                "typescript-technical-debt",
                "TypeScript Technical Debt & Refactoring Strategy",
                "Managing TypeScript technical debt deliberately: distinguishing intentional trade-offs from accidental complexity, prioritising by impact and risk, incremental refactoring, regression protection, gradual JS-to-TS migration and documenting exceptions.",
                ["typescript", "refactoring", "technical-debt", "maintenance"],
                ["Plan a safe refactoring sequence for a legacy TypeScript module", "Prioritise technical debt in a TypeScript codebase", "Migrate a JavaScript file to strict TypeScript without breaking callers"],
                ["Assess blast radius and establish regression tests before changing risky code.", "Refactor in small verifiable steps and preserve compatibility where required.", "Document intentional compromises and deferred work."],
                ["Prefer targeted improvements over large rewrites unless the current design is demonstrably unmaintainable."],
                [],
                AnalysisCapabilities.Concat(DiagnosticCapabilities).Concat(EditCapabilities).ToArray(),
                [])
        ];

        internal static IReadOnlyList<string> SkillIds { get; } = Definitions.Select(definition => definition.Id).ToArray();

        internal static IReadOnlyList<SkillDescriptor> DescribeAll()
        {
            var assembly = typeof(TypeScriptSkillCatalog).Assembly;
            return Definitions.Select(definition => Describe(definition, assembly)).ToList();
        }

        internal static SkillDescriptor Describe(string id)
        {
            var definition = Definitions.FirstOrDefault(item =>
                string.Equals(item.Id, id, StringComparison.OrdinalIgnoreCase));
            if (definition is null)
            {
                throw new KeyNotFoundException($"Unknown TypeScript skill '{id}'.");
            }

            return Describe(definition, typeof(TypeScriptSkillCatalog).Assembly);
        }

        private static SkillDescriptor Describe(TypeScriptSkillDefinition definition, Assembly assembly)
        {
            return new SkillDescriptor
            {
                Id = definition.Id,
                Name = definition.Name,
                Description = definition.Description,
                Instructions = LoadInstructions(definition, assembly),
                Version = SkillVersion,
                Prerequisites = definition.Prerequisites,
                RequiredCapabilities = definition.RequiredCapabilities,
                RecommendedCapabilities = definition.RecommendedCapabilities,
                Categories = definition.Categories,
                FileTypes = TypeScriptFileTypes,
                Examples = definition.Examples,
                WorkflowGuidance = definition.WorkflowGuidance,
                Dependencies = definition.Dependencies
            };
        }

        private static string LoadInstructions(TypeScriptSkillDefinition definition, Assembly assembly)
        {
            var resourceName = ResourcePrefix + definition.Id + ".md";
            using var stream = assembly.GetManifestResourceStream(resourceName)
                ?? throw new InvalidOperationException($"Embedded skill content '{resourceName}' was not found.");
            using var reader = new StreamReader(stream, Encoding.UTF8);
            return reader.ReadToEnd().Trim();
        }

        private static TypeScriptSkillDefinition Define(
            string id,
            string name,
            string description,
            IReadOnlyList<string> categories,
            IReadOnlyList<string> examples,
            IReadOnlyList<string> workflowGuidance,
            IReadOnlyList<string> prerequisites,
            IReadOnlyList<string> requiredCapabilities,
            IReadOnlyList<string> recommendedCapabilities,
            IReadOnlyList<string> dependencies)
        {
            return new TypeScriptSkillDefinition(
                id,
                name,
                description,
                categories,
                examples,
                workflowGuidance,
                prerequisites,
                requiredCapabilities,
                recommendedCapabilities,
                dependencies);
        }
    }
}
