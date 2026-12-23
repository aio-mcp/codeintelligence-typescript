using AioMcp.Plugins.CodeIntelligence.Sdk.Frameworks;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks
{
    /// <summary>Declarative input describing one framework's metadata, knowledge and capability configuration.</summary>
    internal sealed record FrameworkInput
    {
        public required string Id { get; init; }
        public required string Name { get; init; }
        public required string Description { get; init; }
        public IReadOnlyList<string> Packages { get; init; } = [];
        public IReadOnlyList<string> Files { get; init; } = [];
        public IReadOnlyList<string> FileExtensions { get; init; } = [];
        public IReadOnlyList<string> ImportMarkers { get; init; } = [];
        public IReadOnlyList<string> Tags { get; init; } = [];
        public IReadOnlyList<string> Examples { get; init; } = [];
        public IReadOnlyList<FrameworkReference> References { get; init; } = [];
        public IReadOnlyList<string> Standards { get; init; } = [];
        public IReadOnlyList<string> Architecture { get; init; } = [];
        public required string Tree { get; init; }
        public IReadOnlyList<string> LayoutNotes { get; init; } = [];
        public IReadOnlyList<string> Testing { get; init; } = [];
        public IReadOnlyList<string> Tooling { get; init; } = [];
        public IReadOnlyList<string> Validation { get; init; } = [];
        public IReadOnlyList<string> SkillFileTypes { get; init; } = [];
    }
}
