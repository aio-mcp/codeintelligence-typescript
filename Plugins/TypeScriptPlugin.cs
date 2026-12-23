using System.Linq;
using AIO.Sdk;
using AIO.Sdk.Categories;
using AioMcp.Plugins.CodeIntelligence.Sdk.Frameworks;
using AioMcp.Plugins.CodeIntelligence.TypeScript.Capabilities;
using AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks;
using AioMcp.Plugins.CodeIntelligence.TypeScript.Skills;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript
{
    /// <summary>
    /// AIO MCP plugin entry point for the TypeScript language module. Registers the TypeScript
    /// engineering skills, TypeScript project/diagnostic capabilities and leaves syntax/grammar/file
    /// contributors for Code Intelligence to discover from this assembly.
    /// </summary>
    public sealed class TypeScriptPlugin : IAioPlugin
    {
        /// <summary>
        /// Registers the TypeScript engineering category, skills and language-specific capabilities.
        /// </summary>
        /// <param name="builder">The host plugin builder.</param>
        public void Configure(IPluginBuilder builder)
        {
            var skills = TypeScriptSkillCatalog.DescribeAll();
            builder
                .AddCategory(new TaskCategoryDescriptor
                {
                    Id = "software.typescript-engineering",
                    Name = "TypeScript Engineering",
                    Description =
                        "Professional TypeScript engineering guidance and language tooling: design principles, architecture, typing, testing, diagnostics, performance, security and build practices.",
                    Tags =
                    [
                        "typescript", "javascript", "node", "engineering", "solid", "dry", "kiss", "yagni",
                        "architecture", "testing", "performance", "static-analysis", "security", "refactoring"
                    ],
                    Capabilities =
                    [
                        "codeintelligence.file.tokens",
                        "codeintelligence.symbol.search",
                        "codeintelligence.symbol.read",
                        "codeintelligence.symbol.context",
                        "codeintelligence.code.edit",
                        TypeScriptProjectInspectCapability.CapabilityId,
                        TypeScriptDiagnosticsCapability.CapabilityId
                    ],
                    Skills = skills.Select(skill => skill.Id).ToList(),
                    Examples =
                    [
                        "Refactor a TypeScript class with multiple responsibilities",
                        "Review TypeScript compiler and ESLint diagnostics",
                        "Investigate a slow TypeScript function and reduce allocations",
                        "Plan unit and integration tests for a TypeScript service",
                        "Prepare a TypeScript package release quality gate"
                    ]
                })
                .AddCapability<TypeScriptProjectInspectCapability>()
                .AddCapability<TypeScriptDiagnosticsCapability>();

            foreach (var skill in skills)
            {
                builder.AddSkill(skill);
            }

            IFrameworkContributor[] frameworks =
            [
                new ReactFrameworkContributor(),
                new NextJsFrameworkContributor(),
                new VueFrameworkContributor(),
                new NuxtFrameworkContributor(),
                new AngularFrameworkContributor(),
                new SolidJsFrameworkContributor(),
                new SvelteFrameworkContributor(),
                new AstroFrameworkContributor(),
                new PreactFrameworkContributor(),
                new EmberFrameworkContributor(),
                new QwikFrameworkContributor(),
                new RemixFrameworkContributor(),
                new LitFrameworkContributor()
            ];
            foreach (var framework in frameworks)
            {
                builder.AddFramework(framework);
            }
        }
    }
}
