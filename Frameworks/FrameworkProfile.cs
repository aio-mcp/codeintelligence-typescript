using AIO.Sdk.Skills;
using AioMcp.Plugins.CodeIntelligence.Sdk.Frameworks;
using AioMcp.Plugins.CodeIntelligence.TypeScript.Capabilities;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks
{
    /// <summary>Resolved metadata, knowledge, skill and capability for one JavaScript/TypeScript framework.</summary>
    internal sealed record FrameworkProfile(
        FrameworkDescriptor Descriptor,
        FrameworkDetectionRules Detection,
        IReadOnlyList<FrameworkKnowledge> Knowledge,
        SkillDescriptor Skill,
        FrameworkCapability Capability)
    {
        internal string Id => Descriptor.Id;
        internal string Name => Descriptor.Name;
    }
}
