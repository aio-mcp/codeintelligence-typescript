using AIO.Sdk.Skills;
using AioMcp.Plugins.CodeIntelligence.Sdk.Frameworks;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks
{
    /// <summary>
    /// Base implementation for the framework contributors published by this plugin. The framework id
    /// selects the descriptor, detection rules, knowledge/standards, just-in-time skill and
    /// component-creation capability from the shared framework catalog.
    /// </summary>
    public abstract class TypeScriptFrameworkContributorBase : IFrameworkContributor
    {
        private FrameworkProfile? _profile;

        /// <summary>Gets the stable framework identifier, such as <c>react</c> or <c>angular</c>.</summary>
        protected abstract string FrameworkId { get; }

        private FrameworkProfile Profile => _profile ??= TypeScriptFrameworkCatalog.Get(FrameworkId);

        /// <summary>Describes the framework identity, ecosystem, tags and recommended skills.</summary>
        public FrameworkDescriptor Describe() => Profile.Descriptor;

        /// <summary>Gets package, config-file, extension and import-marker detection rules.</summary>
        public FrameworkDetectionRules GetDetectionRules() => Profile.Detection;

        /// <summary>Gets framework standards, directory-structure guidance, testing and tooling knowledge.</summary>
        public IReadOnlyList<FrameworkKnowledge> GetKnowledge() => Profile.Knowledge;

        /// <summary>Gets the focused just-in-time framework skill.</summary>
        public IReadOnlyList<SkillDescriptor> GetSkills() => [Profile.Skill];

        /// <summary>Gets the framework component-creation capability.</summary>
        public IReadOnlyList<FrameworkCapability> GetCapabilities() => [Profile.Capability];
    }
}
