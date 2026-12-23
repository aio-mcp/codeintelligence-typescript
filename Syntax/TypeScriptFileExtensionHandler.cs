using System.Collections.Generic;
using AioMcp.Plugins.CodeIntelligence.Sdk.Files;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript
{
    /// <summary>Advertises TypeScript source file extensions supported by this module.</summary>
    public sealed class TypeScriptFileExtensionHandler : ILanguageFileExtensionHandler
    {
        /// <summary>Gets the stable language identifier used in TypeScript event names.</summary>
        public string LanguageId => "typescript";

        /// <summary>Returns the TypeScript file extension patterns handled by this module.</summary>
        /// <returns>The extensions <c>.ts</c>, <c>.tsx</c>, <c>.mts</c> and <c>.cts</c>.</returns>
        public IReadOnlyList<string> GetSupportedExtensions() => [".ts", ".tsx", ".mts", ".cts"];
    }
}
