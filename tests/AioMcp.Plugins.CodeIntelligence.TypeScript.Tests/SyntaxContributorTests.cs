using AioMcp.Plugins.CodeIntelligence.Sdk.Syntax;
using AioMcp.Plugins.CodeIntelligence.Sdk.Tokenisation;
using Xunit;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Tests
{
    /// <summary>Unit tests for the TypeScript syntax and file extension contribution surfaces.</summary>
    public sealed class SyntaxContributorTests
    {
        /// <summary>Verifies TypeScript keywords, type keywords and comment/string registrations.</summary>
        [Fact]
        public void Syntax_contributor_registers_typescript_keywords_and_delimiters()
        {
            var recorder = new RecordingSyntaxRegistration();
            new TypeScriptSyntaxContributor().RegisterTokenKinds(recorder);

            Assert.Equal(TokenKind.KeywordClass, recorder.Keywords["class"]);
            Assert.Equal(TokenKind.KeywordInterface, recorder.Keywords["interface"]);
            Assert.Equal(TokenKind.KeywordExport, recorder.Keywords["export"]);
            Assert.Equal(TokenKind.KeywordImport, recorder.Keywords["import"]);
            Assert.Equal(TokenKind.KeywordFunction, recorder.Keywords["function"]);
            Assert.Equal(TokenKind.KeywordAsync, recorder.Keywords["async"]);
            Assert.Equal(TokenKind.KeywordType, recorder.Keywords["type"]);
            Assert.Equal(TokenKind.KeywordType, recorder.Keywords["string"]);
            Assert.Equal(TokenKind.KeywordType, recorder.Keywords["number"]);
            Assert.Equal(TokenKind.KeywordType, recorder.Keywords["boolean"]);
            Assert.Equal(TokenKind.KeywordVoid, recorder.Keywords["void"]);
            Assert.Equal(TokenKind.KeywordConst, recorder.Keywords["const"]);
            Assert.Equal(TokenKind.KeywordLet, recorder.Keywords["let"]);
            Assert.Equal(TokenKind.KeywordReadonly, recorder.Keywords["readonly"]);
            Assert.Contains('"', recorder.StringTypes);
            Assert.Contains('\'', recorder.StringTypes);
            Assert.Contains('`', recorder.StringTypes);
            Assert.Contains("//", recorder.LineComments);
            Assert.Contains(("/*", "*/"), recorder.BlockComments);
        }

        /// <summary>Verifies the file extension handler advertises TypeScript sources.</summary>
        [Fact]
        public void File_extension_handler_reports_typescript_extensions()
        {
            var extensions = new TypeScriptFileExtensionHandler().GetSupportedExtensions();
            Assert.Contains(".ts", extensions);
            Assert.Contains(".tsx", extensions);
            Assert.Contains(".mts", extensions);
            Assert.Contains(".cts", extensions);
        }

        private sealed class RecordingSyntaxRegistration : ISyntaxRegistration
        {
            public Dictionary<string, TokenKind> Keywords { get; } = new(StringComparer.Ordinal);
            public List<char> StringTypes { get; } = [];
            public List<string> LineComments { get; } = [];
            public List<(string Open, string Close)> BlockComments { get; } = [];

            public void When(string keyword, TokenKind tokenKind) => Keywords[keyword] = tokenKind;

            public void RegisterStringType(char delimiter) => StringTypes.Add(delimiter);

            public void AddCustomStringReader(string prefix) { }

            public void AddCustomStringReader(string prefix, CustomStringReader reader) { }

            public void RegisterLineComment(string prefix) => LineComments.Add(prefix);

            public void RegisterBlockComment(string open, string close) => BlockComments.Add((open, close));
        }
    }
}
