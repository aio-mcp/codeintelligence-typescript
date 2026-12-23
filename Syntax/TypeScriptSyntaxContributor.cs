using AioMcp.Plugins.CodeIntelligence.Sdk.Syntax;
using AioMcp.Plugins.CodeIntelligence.Sdk.Tokenisation;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript
{
    /// <summary>
    /// Registers TypeScript keywords, primitive type keywords, string literals and comment forms with
    /// the AIO Code Intelligence tokeniser.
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
            registration.RegisterStringType('"');
            registration.RegisterStringType('\'');
            registration.RegisterStringType('`');
            registration.RegisterLineComment("//");
            registration.RegisterBlockComment("/*", "*/");
        }
    }
}
