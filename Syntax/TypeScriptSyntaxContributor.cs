using AioMcp.Plugins.CodeIntelligence.Sdk.Syntax;
using AioMcp.Plugins.CodeIntelligence.Sdk.Tokenisation;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript
{
    /// <summary>
    /// Registers TypeScript and JavaScript keywords, primitive type keywords, JSX-safe string
    /// literals, template literals and comment forms with the AIO Code Intelligence tokeniser.
    /// </summary>
    public sealed class TypeScriptSyntaxContributor : ISyntaxContributor
    {
        private static readonly (string Keyword, TokenKind Kind)[] Keywords =
        [
            ("abstract", TokenKind.KeywordAbstract),
            ("any", TokenKind.KeywordType),
            ("as", TokenKind.KeywordAs),
            ("asserts", TokenKind.Keyword),
            ("async", TokenKind.KeywordAsync),
            ("await", TokenKind.KeywordAwait),
            ("bigint", TokenKind.KeywordType),
            ("boolean", TokenKind.KeywordType),
            ("break", TokenKind.KeywordBreak),
            ("case", TokenKind.KeywordCase),
            ("catch", TokenKind.KeywordCatch),
            ("class", TokenKind.KeywordClass),
            ("const", TokenKind.KeywordConst),
            ("continue", TokenKind.KeywordContinue),
            ("debugger", TokenKind.Keyword),
            ("declare", TokenKind.Keyword),
            ("default", TokenKind.KeywordDefault),
            ("delete", TokenKind.Keyword),
            ("do", TokenKind.KeywordDo),
            ("else", TokenKind.KeywordElse),
            ("enum", TokenKind.KeywordEnum),
            ("export", TokenKind.KeywordExport),
            ("extends", TokenKind.KeywordExtends),
            ("false", TokenKind.KeywordFalse),
            ("finally", TokenKind.KeywordFinally),
            ("for", TokenKind.KeywordFor),
            ("from", TokenKind.Keyword),
            ("function", TokenKind.KeywordFunction),
            ("get", TokenKind.KeywordGet),
            ("if", TokenKind.KeywordIf),
            ("implements", TokenKind.KeywordImplements),
            ("import", TokenKind.KeywordImport),
            ("in", TokenKind.KeywordIn),
            ("infer", TokenKind.Keyword),
            ("instanceof", TokenKind.Keyword),
            ("interface", TokenKind.KeywordInterface),
            ("is", TokenKind.KeywordIs),
            ("keyof", TokenKind.Keyword),
            ("let", TokenKind.KeywordLet),
            ("module", TokenKind.KeywordModule),
            ("namespace", TokenKind.KeywordNamespace),
            ("never", TokenKind.KeywordType),
            ("new", TokenKind.KeywordNew),
            ("null", TokenKind.KeywordNull),
            ("number", TokenKind.KeywordType),
            ("object", TokenKind.KeywordType),
            ("of", TokenKind.KeywordOf),
            ("out", TokenKind.KeywordOut),
            ("override", TokenKind.KeywordOverride),
            ("package", TokenKind.KeywordPackage),
            ("private", TokenKind.KeywordPrivate),
            ("protected", TokenKind.KeywordProtected),
            ("public", TokenKind.KeywordPublic),
            ("readonly", TokenKind.KeywordReadonly),
            ("require", TokenKind.Keyword),
            ("return", TokenKind.KeywordReturn),
            ("satisfies", TokenKind.Keyword),
            ("set", TokenKind.KeywordSet),
            ("static", TokenKind.KeywordStatic),
            ("string", TokenKind.KeywordType),
            ("super", TokenKind.KeywordSuper),
            ("switch", TokenKind.KeywordSwitch),
            ("symbol", TokenKind.KeywordType),
            ("this", TokenKind.KeywordThis),
            ("throw", TokenKind.KeywordThrow),
            ("true", TokenKind.KeywordTrue),
            ("try", TokenKind.KeywordTry),
            ("type", TokenKind.KeywordType),
            ("typeof", TokenKind.Keyword),
            ("undefined", TokenKind.KeywordType),
            ("unique", TokenKind.Keyword),
            ("unknown", TokenKind.KeywordType),
            ("var", TokenKind.KeywordVar),
            ("void", TokenKind.KeywordVoid),
            ("while", TokenKind.KeywordWhile),
            ("with", TokenKind.KeywordWith),
            ("yield", TokenKind.KeywordYield)
        ];

        /// <summary>Registers TypeScript keyword, string and comment rules.</summary>
        /// <param name="registration">The system-provided syntax registration surface.</param>
        public void RegisterTokenKinds(ISyntaxRegistration registration)
        {
            RegisterKeywords(registration);
            RegisterLiteralsAndComments(registration);
        }

        private static void RegisterKeywords(ISyntaxRegistration registration)
        {
            foreach (var (keyword, kind) in Keywords)
            {
                registration.When(keyword, kind);
            }
        }

        private static void RegisterLiteralsAndComments(ISyntaxRegistration registration)
        {
            // Backtick template literals keep built-in multiline/escaped scanning.
            registration.RegisterStringType('`');

            // JSX text may contain unpaired quotes such as "Don't" or a lone double quote.
            // Standard JS strings close on the same line; when no closing quote exists before a
            // line break, emit just the quote character as a token so JSX markup continues scanning
            // instead of swallowing code, braces or closing tags.
            registration.AddCustomStringReader("\"", static (source, contentStart) =>
                ReadQuotedLiteralOrFallback(source, contentStart, '"'));
            registration.AddCustomStringReader("'", static (source, contentStart) =>
                ReadQuotedLiteralOrFallback(source, contentStart, '\''));
            registration.RegisterLineComment("//");
            registration.RegisterBlockComment("/*", "*/");
        }

        private static int ReadQuotedLiteralOrFallback(ReadOnlySpan<char> source, int contentStart, char quote)
        {
            var index = contentStart;
            while (index < source.Length)
            {
                var c = source[index];
                if (c == '\\')
                {
                    index += index + 1 < source.Length ? 2 : 1;
                    continue;
                }

                if (c == quote)
                {
                    return index + 1;
                }

                if (c == '\n' || c == '\r')
                {
                    return contentStart;
                }

                index++;
            }

            return contentStart;
        }
    }
}
