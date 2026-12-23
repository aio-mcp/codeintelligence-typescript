using System.Collections.Generic;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Skills
{
    /// <summary>Static metadata and embedded-content location for one TypeScript engineering skill.</summary>
    internal sealed record TypeScriptSkillDefinition(
        string Id,
        string Name,
        string Description,
        IReadOnlyList<string> Categories,
        IReadOnlyList<string> Examples,
        IReadOnlyList<string> WorkflowGuidance,
        IReadOnlyList<string> Prerequisites,
        IReadOnlyList<string> RequiredCapabilities,
        IReadOnlyList<string> RecommendedCapabilities,
        IReadOnlyList<string> Dependencies);
}
