using AioMcp.Plugins.CodeIntelligence.Sdk.Grammar;
using AioMcp.Plugins.CodeIntelligence.Sdk.Tokenisation;
using static AioMcp.Plugins.CodeIntelligence.Sdk.Grammar.Grammar;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript
{
    internal sealed partial class TypeScriptGrammarBuilder
    {
        private void BuildTopLevelRules()
        {
            _importRule = Sequence(
                Token.Exact(TokenKind.KeywordImport),
                Optional(Token.Exact(TokenKind.KeywordType)),
                ZeroOrMore(Choice(
                    _braceBlock,
                    Sequence(
                        Not(Choice(
                            Token.Character(';'),
                            Token.Text("from"),
                            Token.Text("="))),
                        Token.AnyToken()))),
                Optional(Sequence(
                    Token.Text("from"),
                    _stringLiteral,
                    Optional(Token.Character(';')))),
                Optional(Token.Character(';')));

            _exportListRule = Sequence(
                Token.Exact(TokenKind.KeywordExport),
                Optional(Token.Exact(TokenKind.KeywordType)),
                Choice(
                    _braceBlock,
                    Sequence(
                        Token.Character('*'),
                        Optional(Sequence(Token.Text("as"), _identifier)))),
                Optional(Sequence(Token.Text("from"), _stringLiteral)),
                Optional(Token.Character(';')));

            var namespaceItem = Recursive(() => Choice(
                _importRule,
                _exportListRule,
                _namespaceRule,
                _moduleRule,
                _typeAliasRule,
                _interfaceRule,
                _classRule,
                _enumRule,
                _functionRule,
                _functionVariableRule,
                _variableRule,
                Sequence(Not(Token.Character('}')), Token.AnyToken())));

            var namespaceBody = Between(
                Token.Character('{'),
                ZeroOrMore(namespaceItem),
                Token.Character('}'));

            _namespaceRule = WithChildren(
                Sequence(
                    _declarationPrefix,
                    Token.Exact(TokenKind.KeywordNamespace),
                    _qualifiedName.As("name"),
                    Choice(namespaceBody, Token.Character(';'))),
                AstNodeType.Namespace,
                "Namespace");

            _moduleRule = WithChildren(
                Sequence(
                    _declarationPrefix,
                    Token.Exact(TokenKind.KeywordModule),
                    Choice(_qualifiedName, _stringLiteral).As("name"),
                    Choice(namespaceBody, Token.Character(';'))),
                AstNodeType.Module,
                "Module");

            _topLevel = Choice(
                _importRule,
                _exportListRule,
                _namespaceRule,
                _moduleRule,
                _typeAliasRule,
                _interfaceRule,
                _classRule,
                _enumRule,
                _functionRule,
                _functionVariableRule,
                _variableRule,
                Token.AnyToken());
        }
    }
}
