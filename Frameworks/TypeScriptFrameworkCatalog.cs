namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks
{
    /// <summary>
    /// Framework profile registry for the major JavaScript/TypeScript frameworks. Each framework's
    /// metadata, knowledge, skill and capability configuration lives in its own partial file under
    /// <c>Definitions/</c> and is turned into a profile by <see cref="FrameworkProfileBuilder"/>.
    /// </summary>
    internal static partial class TypeScriptFrameworkCatalog
    {
        private static readonly IReadOnlyList<FrameworkProfile> ProfileList = BuildAll();
        private static readonly IReadOnlyDictionary<string, FrameworkProfile> Profiles =
            ProfileList.ToDictionary(profile => profile.Descriptor.Id, StringComparer.OrdinalIgnoreCase);

        internal static IReadOnlyList<FrameworkProfile> All => ProfileList;

        internal static FrameworkProfile Get(string id)
        {
            if (!Profiles.TryGetValue(id, out var profile))
            {
                throw new KeyNotFoundException($"Unknown TypeScript framework profile '{id}'.");
            }

            return profile;
        }

        internal static bool Has(string id) => Profiles.ContainsKey(id);

        private static IReadOnlyList<FrameworkProfile> BuildAll() =>
        [
            FrameworkProfileBuilder.Build(React()),
            FrameworkProfileBuilder.Build(NextJs()),
            FrameworkProfileBuilder.Build(Vue()),
            FrameworkProfileBuilder.Build(Nuxt()),
            FrameworkProfileBuilder.Build(Angular()),
            FrameworkProfileBuilder.Build(SolidJs()),
            FrameworkProfileBuilder.Build(Svelte()),
            FrameworkProfileBuilder.Build(Astro()),
            FrameworkProfileBuilder.Build(Preact()),
            FrameworkProfileBuilder.Build(Ember()),
            FrameworkProfileBuilder.Build(Qwik()),
            FrameworkProfileBuilder.Build(Remix()),
            FrameworkProfileBuilder.Build(Lit())
        ];
    }
}
