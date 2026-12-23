using AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks
{
    /// <summary>Framework contributor for Nuxt.</summary>
    public sealed class NuxtFrameworkContributor : TypeScriptFrameworkContributorBase
    {
        /// <inheritdoc />
        protected override string FrameworkId => "nuxt";
    }
}
