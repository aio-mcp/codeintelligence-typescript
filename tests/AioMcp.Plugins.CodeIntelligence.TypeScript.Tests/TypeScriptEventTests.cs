using AioMcp.Plugins.CodeIntelligence.Sdk.Files;
using Xunit;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Tests
{
    /// <summary>
    /// Verifies TypeScript language identity published to the Code Intelligence event bridge.
    /// </summary>
    public sealed class TypeScriptEventTests
    {
        /// <summary>Verifies the handler advertises its language id and extensions.</summary>
        [Fact]
        public void File_extension_handler_exposes_typescript_language_id()
        {
            var handler = new TypeScriptFileExtensionHandler();

            ILanguageFileExtensionHandler languageHandler = handler;
            Assert.Equal("typescript", languageHandler.LanguageId);
            Assert.Equal([".ts", ".tsx", ".mts", ".cts", ".jsx", ".js", ".mjs", ".cjs"], handler.GetSupportedExtensions());
        }
    }
}
