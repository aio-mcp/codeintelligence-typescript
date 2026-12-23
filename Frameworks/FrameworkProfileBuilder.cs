using System.Text;
using AioMcp.Plugins.CodeIntelligence.Sdk.Frameworks;
using AioMcp.Plugins.CodeIntelligence.TypeScript.Capabilities;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks
{
    /// <summary>Builds framework profiles and just-in-time skills from declarative framework inputs.</summary>
    internal static class FrameworkProfileBuilder
    {
        private static readonly string[] CommonScoping =
        [
            "Scope framework detection, code, tests and tooling to the directory/package that owns the framework (for example apps/web or packages/admin in a workspace); never assume one framework applies to the whole monorepo.",
            "Keep each component in its own folder with implementation, styles, tests and stories colocated; avoid god components, god hooks/composables and god route files.",
            "Keep feature/domain folders bounded and cohesive; import across packages only through public entry points or workspace aliases, never deep relative paths into another package's internals."
        ];

        private static readonly string[] CommonTesting =
        [
            "Test behaviour users observe rather than implementation details; cover success, empty/loading, error, boundary and accessibility states.",
            "Prefer integration tests through the real component/router; use test doubles only at network and external boundaries.",
            "Keep tests deterministic and isolated: no shared mutable fixtures, sleeps or order dependence."
        ];

        private static readonly string[] CommonToolingValidation =
        [
            "Lint and format the changed files with the repository's ESLint/Prettier configuration.",
            "Run TypeScript type checking and the framework's build command.",
            "Run the focused unit/component tests and the relevant E2E smoke test."
        ];

    internal static FrameworkProfile Build(FrameworkInput input)
    {
        var tags = new[] { "javascript", "typescript", "framework", input.Id }
            .Concat(input.Tags)
            .Where(tag => !string.IsNullOrWhiteSpace(tag))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var descriptor = new FrameworkDescriptor
        {
            Id = input.Id,
            Name = input.Name,
            Description = input.Description,
            Ecosystem = "javascript",
            Languages = ["typescript", "javascript"],
            Tags = tags,
            Version = "1.0.0",
            CategoryId = $"software.{input.Id}-engineering",
            CategoryName = $"{input.Name} Engineering",
            Examples = input.Examples,
            RecommendedSkills = ["typescript-engineering"]
        };
        var detection = new FrameworkDetectionRules
        {
            Packages = input.Packages,
            Files = input.Files,
            FileExtensions = input.FileExtensions,
            ImportMarkers = input.ImportMarkers
        };

        var validation = input.Validation.Count > 0 ? input.Validation : CommonToolingValidation;
        var standardsContent = new StringBuilder()
            .Append("## Standards\n\n").Append(Bullets(input.Standards))
            .Append("\n\n## Architecture and boundaries\n\n").Append(Bullets(input.Architecture))
            .Append("\n\n## Validation\n\n").Append(Bullets(validation))
            .ToString();
        var layoutContent = new StringBuilder()
            .Append("## Directory layout\n\n```text\n").Append(input.Tree.Trim()).Append("\n```\n\n")
            .Append("## Scoping rules\n\n").Append(Bullets(CommonScoping.Concat(input.LayoutNotes)))
            .Append("\n\n## Validation\n\n").Append(Bullets(validation))
            .ToString();
        var testingContent = new StringBuilder()
            .Append("## Recommended test stack\n\n").Append(Bullets(input.Testing))
            .Append("\n\n## Testing practices\n\n").Append(Bullets(CommonTesting))
            .Append("\n\n## Validation\n\n").Append(Bullets(CommonToolingValidation))
            .ToString();
        var toolingContent = new StringBuilder()
            .Append("## Recommended tooling\n\n").Append(Bullets(input.Tooling))
            .Append("\n\n## Validation\n\n").Append(Bullets(CommonToolingValidation))
            .ToString();

        var knowledge = new List<FrameworkKnowledge>
        {
            new()
            {
                Id = $"{input.Id}-standards",
                Kind = FrameworkKnowledgeKind.Standard,
                Title = $"{input.Name} standards and architecture",
                Summary = $"Core {input.Name} engineering standards, architecture boundaries and validation criteria.",
                Content = standardsContent,
                Tags = tags.Concat(["standards", "architecture"]).Distinct(StringComparer.OrdinalIgnoreCase).ToArray(),
                References = input.References
            },
            new()
            {
                Id = $"{input.Id}-project-structure",
                Kind = FrameworkKnowledgeKind.Pattern,
                Title = $"{input.Name} project structure and directory scoping",
                Summary = $"Recommended {input.Name} directory layout, component folder conventions and monorepo scoping rules.",
                Content = layoutContent,
                Tags = tags.Concat(["structure", "directories", "scoping"]).Distinct(StringComparer.OrdinalIgnoreCase).ToArray()
            },
            new()
            {
                Id = $"{input.Id}-testing",
                Kind = FrameworkKnowledgeKind.Checklist,
                Title = $"{input.Name} testing strategy",
                Summary = $"Testing frameworks, levels and practices for {input.Name} components, routes and features.",
                Content = testingContent,
                Tags = tags.Concat(["testing", "quality"]).Distinct(StringComparer.OrdinalIgnoreCase).ToArray()
            },
            new()
            {
                Id = $"{input.Id}-tooling",
                Kind = FrameworkKnowledgeKind.Guideline,
                Title = $"{input.Name} tooling, ESLint and Storybook",
                Summary = $"Recommended {input.Name} linting, formatting, Storybook, build and developer tooling.",
                Content = toolingContent,
                Tags = tags.Concat(["tooling", "eslint", "storybook"]).Distinct(StringComparer.OrdinalIgnoreCase).ToArray()
            }
        };

        var skillId = FrameworkComponentCapability.SkillId(input.Id);
        var capabilityDescriptor = FrameworkComponentCapability.Describe(descriptor, skillId);
        var capability = new FrameworkCapability(
            capabilityDescriptor,
            FrameworkComponentCapability.CreateHandler(input.Id));
        var baseSkill = FrameworkKnowledgeSkillBuilder.Build(descriptor, knowledge, [capability]);
        var skill = baseSkill with
        {
            Description =
                $"Focused {input.Name} guidance covering best practices, directory-scoped project structure, component conventions, testing, ESLint, Storybook and tooling. " +
                $"Load only when working with {input.Name} code or its framework capabilities.",
            Categories = new[] { "typescript", "javascript", "framework", input.Id, "engineering" }
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray(),
            FileTypes = input.SkillFileTypes.Count > 0 ? input.SkillFileTypes : [".ts", ".tsx", ".js", ".jsx"],
            Examples = input.Examples,
            WorkflowGuidance =
            [
                $"Load this skill just-in-time when the task touches {input.Name}; do not preload it for unrelated frameworks or stages.",
                "Scope work to the framework's workspace/package directory and its boundaries; use Code Intelligence capabilities for source inspection and edits.",
                "Follow the framework's structure, testing and ESLint/Storybook guidance and validate with lint, type checks, tests and build."
            ]
        };

        return new FrameworkProfile(descriptor, detection, knowledge, skill, capability);
    }

    private static string Bullets(IEnumerable<string> values) =>
        string.Join("\n", values.Where(value => !string.IsNullOrWhiteSpace(value)).Select(value => "- " + value.Trim()));
    }
}
