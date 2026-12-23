using AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks
{
    /// <summary>Framework contributor for Remix.</summary>
    public sealed class RemixFrameworkContributor : TypeScriptFrameworkContributorBase
    {
        /// <inheritdoc />
        protected override string FrameworkId => "remix";
    }
}
