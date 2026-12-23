using AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks
{
    /// <summary>Framework contributor for Angular.</summary>
    public sealed class AngularFrameworkContributor : TypeScriptFrameworkContributorBase
    {
        /// <inheritdoc />
        protected override string FrameworkId => "angular";
    }
}
