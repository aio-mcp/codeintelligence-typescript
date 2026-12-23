using AIO.Sdk;
using AioMcp.Plugins.CodeIntelligence.TypeScript.Capabilities;
using Xunit;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Tests
{
    /// <summary>Verifies the TypeScript and framework engineering skills are registered, metadata-rich and individually loadable.</summary>
    public sealed class TypeScriptSkillTests
    {
        private static readonly string[] BaseSkillIds =
        [
            "typescript-engineering", "typescript-solid", "typescript-dry", "typescript-kiss", "typescript-yagni",
            "typescript-architecture", "typescript-project-structure", "typescript-api-design",
            "typescript-language-and-types", "typescript-collections-and-iterators", "typescript-errors-and-resources",
            "typescript-async", "typescript-concurrency", "typescript-modules-and-dependencies", "typescript-testing",
            "typescript-performance", "typescript-memory-management", "typescript-static-analysis",
            "typescript-code-quality", "typescript-security", "typescript-build-and-ci", "typescript-technical-debt"
        ];

        internal static readonly string[] FrameworkIds =
        [
            "react", "nextjs", "vue", "nuxt", "angular", "solidjs", "svelte",
            "astro", "preact", "ember", "qwik", "remix", "lit"
        ];

        private static string[] ExpectedSkillIds() =>
            BaseSkillIds.Concat(FrameworkIds.Select(id => $"{id}-engineering")).ToArray();

        /// <summary>Verifies the plugin registers every TypeScript and framework skill, category and capability.</summary>
        [Fact]
        public void Plugin_configure_registers_typescript_skills_categories_and_capabilities()
        {
            var builder = new PluginBuilder();
            new TypeScriptPlugin().Configure(builder);

            var expected = ExpectedSkillIds();
            Assert.Equal(expected.Length, builder.Skills.Count);
            var ids = builder.Skills.Select(item => item.Descriptor.Id).OrderBy(id => id).ToList();
            Assert.Equal(expected.OrderBy(id => id).ToList(), ids);

            var categories = builder.Categories.Select(registration => registration.Descriptor).ToList();
            var tsCategory = categories.Single(category => category.Id == "software.typescript-engineering");
            Assert.Contains("typescript", tsCategory.Tags);
            foreach (var id in BaseSkillIds)
            {
                Assert.Contains(id, tsCategory.Skills);
            }

            var capabilityIds = builder.Capabilities.Select(item => item.Descriptor.Id).ToList();
            Assert.Contains(TypeScriptProjectInspectCapability.CapabilityId, capabilityIds);
            Assert.Contains(TypeScriptDiagnosticsCapability.CapabilityId, capabilityIds);

            foreach (var frameworkId in FrameworkIds)
            {
                var category = categories.Single(item => item.Id == $"software.{frameworkId}-engineering");
                Assert.Contains("framework", category.Tags);
                Assert.Contains("typescript", category.Tags);
                Assert.Contains($"{frameworkId}-engineering", category.Skills);
                Assert.Contains($"codeintelligence.{frameworkId}.component.create", category.Capabilities);
                Assert.Contains($"codeintelligence.{frameworkId}.component.create", capabilityIds);
                Assert.Contains($"{frameworkId}-engineering", ids);
            }
        }

        /// <summary>Verifies each skill has practical content, discovery metadata and framework/language task triggers.</summary>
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

        /// <summary>Verifies each framework skill teaches scoped structure, testing, ESLint and Storybook best practices.</summary>
        [Fact]
        public void Framework_skills_include_structure_testing_and_tooling_guidance()
        {
            var builder = new PluginBuilder();
            new TypeScriptPlugin().Configure(builder);
            var skills = builder.Skills.Select(registration => registration.Descriptor)
                .ToDictionary(skill => skill.Id, StringComparer.OrdinalIgnoreCase);

            foreach (var frameworkId in FrameworkIds)
            {
                var skill = skills[$"{frameworkId}-engineering"];
                Assert.Contains("Load only when working with", skill.Description);
                Assert.Contains("Directory layout", skill.Instructions);
                Assert.Contains("Recommended test stack", skill.Instructions);
                Assert.Contains("Recommended tooling", skill.Instructions);
                Assert.Contains("ESLint", skill.Instructions);
                Assert.Contains("Storybook", skill.Instructions);
                Assert.Contains("Scoping rules", skill.Instructions);
                Assert.Contains("Validation", skill.Instructions);
                Assert.Contains(skill.WorkflowGuidance, line => line.Contains("just-in-time", StringComparison.OrdinalIgnoreCase));
                Assert.Contains("typescript", skill.Categories);
                Assert.Contains("framework", skill.Categories);
                Assert.Contains(frameworkId, skill.Categories);
                Assert.Contains($"codeintelligence.{frameworkId}.component.create", skill.RecommendedCapabilities);
            }
        }
    }
}
