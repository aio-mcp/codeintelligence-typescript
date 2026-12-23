using AioMcp.Plugins.CodeIntelligence.Sdk.Grammar;
using AioMcp.Plugins.CodeIntelligence.Sdk.Tokenisation;
using static AioMcp.Plugins.CodeIntelligence.Sdk.Grammar.Grammar;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript
{
    internal sealed partial class TypeScriptGrammarBuilder
    {
        private void BuildDeclarationRules()
        {
            _typeAliasRule = WithChildren(
                Sequence(
                    _declarationPrefix,
                    Token.Exact(TokenKind.KeywordType),
                    _identifier.As("name"),
                    Optional(_genericParameterList),
                    Token.Character('='),
                    _typeAliasType,
                    Optional(Token.Character(';'))),
                AstNodeType.TypeAlias,
                "TypeAlias");

            _interfaceRule = WithChildren(
                Sequence(
                    _decorators,
                    _declarationPrefix,
                    Token.Exact(TokenKind.KeywordInterface),
                    _identifier.As("name"),
                    Optional(_genericParameterList),
                    Optional(_interfaceExtendsClause),
                    _interfaceBody),
                AstNodeType.Interface,
                "Interface");

            _classRule = WithChildren(
                Sequence(
                    _decorators,
                    _declarationPrefix,
                    _decorators,
                    _classModifiers,
                    Token.Exact(TokenKind.KeywordClass),
                    _identifier.As("name"),
                    Optional(_genericParameterList),
                    Optional(_extendsClause),
                    Optional(_implementsClause),
                    _classBody),
                AstNodeType.Class,
                "Class");

            _enumRule = WithChildren(
                Sequence(
                    _declarationPrefix,
                    Optional(Token.Exact(TokenKind.KeywordConst)),
                    Token.Exact(TokenKind.KeywordEnum),
                    _identifier.As("name"),
                    _braceBlock),
                AstNodeType.Enum,
                "Enum");

            _functionRule = WithChildren(
                Sequence(
                    _declarationPrefix,
                    Optional(Token.Exact(TokenKind.KeywordAsync)),
                    Token.Exact(TokenKind.KeywordFunction),
                    Optional(Token.Character('*')),
                    _identifier.As("name"),
                    Optional(_genericParameterList),
                    _parameterList,
                    Optional(_functionReturnType),
                    Choice(_braceBlock, Token.Character(';'))),
                AstNodeType.Function,
                "Function");

            var functionExpression = Sequence(
                Token.Exact(TokenKind.KeywordFunction),
                Optional(_identifier),
                Optional(_genericParameterList),
                _parameterList,
                Optional(_functionReturnType),
                _braceBlock);

            var arrowFunction = Sequence(
                Optional(_genericParameterList),
                _parameterList,
                Optional(_arrowReturnType),
                Token.Character('='),
                Token.Character('>'),
                SkipExpression(StopChars(';')),
                Optional(Token.Character(';')));

            _functionVariableRule = WithChildren(
                Sequence(
                    _declarationPrefix,
                    _variableKeyword,
                    _identifier.As("name"),
                    Optional(_variableType),
                    Token.Character('='),
                    Optional(Token.Exact(TokenKind.KeywordAsync)),
                    Choice(functionExpression, arrowFunction)),
                AstNodeType.Function,
                "Function");

            _variableRule = Sequence(
                    _declarationPrefix,
                    _variableKeyword.As("keyword"),
                    _identifier.As("name"),
                    Optional(Token.Character('?')),
                    Optional(Token.Character('!')),
                    Optional(_variableType),
                    Optional(Sequence(Token.Character('='), SkipExpression(StopChars(';', ',')))),
                    Optional(Sequence(Token.Character(','), SkipExpression(StopChars(';')))),
                    Optional(Token.Character(';')))
                .Node(AstNodeType.Variable, "Variable", (context, fields) =>
                {
                    var keyword = fields["keyword"].GetText(context.Source);
                    var isConstant = keyword.SequenceEqual("const".AsSpan());
                    var nodeType = isConstant ? AstNodeType.Constant : AstNodeType.Variable;
                    return new AstNode(
                        isConstant ? "Constant" : "Variable",
                        context.Start,
                        context.End,
                        children: context.Children,
                        fields: fields,
                        nodeType: nodeType);
                });
        }
    }
}
