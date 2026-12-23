using AioMcp.Plugins.CodeIntelligence.Sdk.Syntax;
using AioMcp.Plugins.CodeIntelligence.Sdk.Tokenisation;
using Xunit;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Tests
{
    /// <summary>Unit tests for the TypeScript/JavaScript syntax and file extension contribution surfaces.</summary>
    public sealed class SyntaxContributorTests
    {
        /// <summary>Verifies TypeScript keywords and JSX-safe literal/comment registrations.</summary>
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
            Assert.Contains('`', recorder.StringTypes);
            Assert.Contains("\"", recorder.Prefixes);
            Assert.Contains("'", recorder.Prefixes);
            Assert.Contains("//", recorder.LineComments);
            Assert.Contains(("/*", "*/"), recorder.BlockComments);
        }

        /// <summary>Verifies JSX text quotes fall back to single-character tokens when unclosed on the line.</summary>
        [Fact]
        public void Literal_readers_handle_strings_and_jsx_apostrophes()
        {
            var recorder = new RecordingSyntaxRegistration();
            new TypeScriptSyntaxContributor().RegisterTokenKinds(recorder);
            var singleQuoteReader = recorder.Readers["'"];
            var doubleQuoteReader = recorder.Readers["\""];

            Assert.Equal(6, singleQuoteReader("'text'".AsSpan(), 1));
            var jsxText = "Don't panic".AsSpan();
            var apostropheIndex = jsxText.IndexOf('\'');
            Assert.Equal(apostropheIndex + 1, singleQuoteReader(jsxText, apostropheIndex + 1));

            Assert.Equal(6, doubleQuoteReader("\"text\"".AsSpan(), 1));
            var jsxDouble = "say \"hello".AsSpan();
            var quoteIndex = jsxDouble.IndexOf('"');
            Assert.Equal(quoteIndex + 1, doubleQuoteReader(jsxDouble, quoteIndex + 1));
        }

        /// <summary>Verifies the file extension handler advertises TypeScript, JavaScript and JSX sources.</summary>
        [Fact]
        public void File_extension_handler_reports_typescript_extensions()
        {
            var extensions = new TypeScriptFileExtensionHandler().GetSupportedExtensions();
            Assert.Contains(".ts", extensions);
            Assert.Contains(".tsx", extensions);
            Assert.Contains(".mts", extensions);
            Assert.Contains(".cts", extensions);
            Assert.Contains(".jsx", extensions);
            Assert.Contains(".js", extensions);
            Assert.Contains(".mjs", extensions);
            Assert.Contains(".cjs", extensions);
        }

        private sealed class RecordingSyntaxRegistration : ISyntaxRegistration
        {
            public Dictionary<string, TokenKind> Keywords { get; } = new(StringComparer.Ordinal);
            public List<char> StringTypes { get; } = [];
            public List<string> Prefixes { get; } = [];
            public Dictionary<string, CustomStringReader> Readers { get; } = new(StringComparer.Ordinal);
            public List<string> LineComments { get; } = [];
            public List<(string Open, string Close)> BlockComments { get; } = [];

            public void When(string keyword, TokenKind tokenKind) => Keywords[keyword] = tokenKind;

            public void RegisterStringType(char delimiter) => StringTypes.Add(delimiter);

            public void AddCustomStringReader(string prefix) => Prefixes.Add(prefix);

            public void AddCustomStringReader(string prefix, CustomStringReader reader)
            {
                Prefixes.Add(prefix);
                Readers[prefix] = reader;
            }

            public void RegisterLineComment(string prefix) => LineComments.Add(prefix);

            public void RegisterBlockComment(string open, string close) => BlockComments.Add((open, close));
        }
    }
}
