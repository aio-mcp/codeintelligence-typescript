using System.Text.Json.Nodes;
using AIO.Sdk;
using AIO.Sdk.Capabilities;
using AioMcp.Plugins.CodeIntelligence.Sdk.Frameworks;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Capabilities
{
    /// <summary>Descriptor, schema and handler factory shared by framework component-creation capabilities.</summary>
    internal static class FrameworkComponentCapability
    {
        internal static string CapabilityId(string frameworkId) =>
            $"codeintelligence.{frameworkId}.component.create";

        internal static string SkillId(string frameworkId) => $"{frameworkId}-engineering";

        internal static CapabilityDescriptor Describe(FrameworkDescriptor descriptor, string skillId)
        {
            var frameworkDisplay = descriptor.Name;
            return new CapabilityDescriptor
            {
                Id = CapabilityId(descriptor.Id),
                Name = $"Create {frameworkDisplay} Component",
                Description =
                    $"Creates a focused, directory-scoped {frameworkDisplay} component folder using framework conventions (component, styles, index barrel, optional framework-appropriate test and Storybook story). " +
                    "Use `directory` to scope generation to a workspace/package (for example apps/web or packages/admin) and `output_path` to override the component folder. " +
                    "Does not parse framework source; use Code Intelligence symbol/search/edit capabilities for inspection and existing code edits.",
                Tags = ["javascript", "typescript", descriptor.Id, "framework", "component", "scaffold", "code.generate"],
                Categories = ["typescript", "javascript", "codeintelligence", $"software.{descriptor.Id}-engineering"],
                Inputs = ["project"],
                Outputs = ["files"],
                Skills = [skillId],
                Permissions = [AioPermission.FileSystemRead, AioPermission.FileSystemWrite],
                InputSchema = JsonNode.Parse(
                    """
                {
                  "type": "object",
                  "properties": {
                    "name": {
                      "type": "string",
                      "description": "Component name in PascalCase (for example UserCard). Must be a valid identifier."
                    },
                    "directory": {
                      "type": "string",
                      "description": "Optional workspace/package directory relative to the project root (for example packages/web). Defaults to the project root. Keeps framework work scoped to its owning directory."
                    },
                    "output_path": {
                      "type": "string",
                      "description": "Optional component folder path relative to the directory scope. Defaults to the framework convention (for example src/components/UserCard)."
                    },
                    "language": {
                      "type": "string",
                      "enum": ["ts", "js"],
                      "description": "Use TypeScript (ts, default) or JavaScript (js) templates."
                    },
                    "style": {
                      "type": "string",
                      "enum": ["module.css", "module.scss", "module.less", "css", "scss", "less", "tailwind", "none"],
                      "description": "Styling strategy. Defaults to the framework's conventional style (typically module.css or css; Angular uses scss)."
                    },
                    "tests": {
                      "type": "boolean",
                      "description": "Create a framework-appropriate component test file. Defaults to true."
                    },
                    "storybook": {
                      "type": "boolean",
                      "description": "Create a Storybook story where the framework supports it. Defaults to false."
                    },
                    "index": {
                      "type": "boolean",
                      "description": "Create an index barrel file in the component folder. Defaults to true."
                    }
                  },
                  "required": ["name"],
                  "additionalProperties": false
                }
                """),
                OutputSchema = JsonNode.Parse(
                    """
                {
                  "type": "object",
                  "properties": {
                    "framework": { "type": "string" },
                    "componentName": { "type": "string" },
                    "directory": { "type": "string" },
                    "componentDirectory": { "type": "string" },
                    "language": { "type": "string" },
                    "style": { "type": "string" },
                    "files": { "type": "array", "items": { "type": "string" } },
                    "notes": { "type": "array", "items": { "type": "string" } }
                  },
                  "required": ["framework", "componentName", "directory", "componentDirectory", "files"]
                }
                """)
            };
        }

        internal static CapabilityHandler CreateHandler(string frameworkId) =>
            (invocation, cancellationToken) => FrameworkComponentScaffolder.CreateAsync(frameworkId, invocation, cancellationToken);
    }
}
