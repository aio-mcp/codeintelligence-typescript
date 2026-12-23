using AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks
{
    /// <summary>Framework contributor for Ember.</summary>
    public sealed class EmberFrameworkContributor : TypeScriptFrameworkContributorBase
    {
        /// <inheritdoc />
        protected override string FrameworkId => "ember";
    }
}
