using AIO.Sdk;
using AioMcp.Plugins.CodeIntelligence.TypeScript.Capabilities;
using Xunit;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Tests
{
    /// <summary>Verifies the TypeScript engineering skills are registered, metadata-rich and individually loadable.</summary>
    public sealed class TypeScriptSkillTests
    {
        private static readonly string[] ExpectedSkillIds =
        [
            "typescript-engineering", "typescript-solid", "typescript-dry", "typescript-kiss", "typescript-yagni",
            "typescript-architecture", "typescript-project-structure", "typescript-api-design",
            "typescript-language-and-types", "typescript-collections-and-iterators", "typescript-errors-and-resources",
            "typescript-async", "typescript-concurrency", "typescript-modules-and-dependencies", "typescript-testing",
            "typescript-performance", "typescript-memory-management", "typescript-static-analysis",
            "typescript-code-quality", "typescript-security", "typescript-build-and-ci", "typescript-technical-debt"
        ];

        /// <summary>Verifies the plugin registers every skill and both language-specific capabilities.</summary>
        [Fact]
        public void Plugin_configure_registers_typescript_skills_category_and_capabilities()
        {
            var builder = new PluginBuilder();
            new TypeScriptPlugin().Configure(builder);

            Assert.Equal(ExpectedSkillIds.Length, builder.Skills.Count);
            var ids = builder.Skills.Select(item => item.Descriptor.Id).OrderBy(id => id).ToList();
            Assert.Equal(ExpectedSkillIds.OrderBy(id => id).ToList(), ids);

            var category = Assert.Single(builder.Categories).Descriptor;
            Assert.Equal("software.typescript-engineering", category.Id);
            Assert.Contains("typescript", category.Tags);
            foreach (var id in ExpectedSkillIds)
            {
                Assert.Contains(id, category.Skills);
            }

            var capabilityIds = builder.Capabilities.Select(item => item.Descriptor.Id).ToList();
            Assert.Contains(TypeScriptProjectInspectCapability.CapabilityId, capabilityIds);
            Assert.Contains(TypeScriptDiagnosticsCapability.CapabilityId, capabilityIds);
        }

        /// <summary>Verifies each skill has practical content, discovery metadata and TypeScript task triggers.</summary>
        [Fact]
        public void Every_skill_has_practical_guidance_and_discovery_metadata()
        {
            var builder = new PluginBuilder();
            new TypeScriptPlugin().Configure(builder);

            foreach (var registration in builder.Skills)
            {
                var skill = registration.Descriptor;
                Assert.False(string.IsNullOrWhiteSpace(skill.Name), skill.Id);
                Assert.True(skill.Description.Length > 60, $"{skill.Id} description is too short.");
                Assert.True(skill.Instructions.Length > 1000, $"{skill.Id} instructions are too short.");
                Assert.Contains("## ", skill.Instructions);
                Assert.Contains("Validat", skill.Instructions, StringComparison.OrdinalIgnoreCase);
                Assert.NotEmpty(skill.Categories);
                Assert.Contains("typescript", skill.Categories);
                Assert.Contains(".ts", skill.FileTypes);
                Assert.NotEmpty(skill.Examples);
                Assert.NotEmpty(skill.WorkflowGuidance);
            }
        }
    }
}
