namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Capabilities
{
    internal static partial class FrameworkComponentScaffolder
    {
        private static List<ScaffoldFile> BuildNextJs(
            string frameworkId,
            string name,
            string style,
            bool isTs,
            bool tests,
            bool storybook,
            bool index,
            List<string> notes) =>
            BuildReactFamily("nextjs", name, style, isTs, tests, storybook, index, notes);
    }
}
