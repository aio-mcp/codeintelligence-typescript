using AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks
{
    /// <summary>Framework contributor for SolidJS.</summary>
    public sealed class SolidJsFrameworkContributor : TypeScriptFrameworkContributorBase
    {
        /// <inheritdoc />
        protected override string FrameworkId => "solidjs";
    }
}
