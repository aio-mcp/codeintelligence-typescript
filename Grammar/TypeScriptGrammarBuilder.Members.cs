using AioMcp.Plugins.CodeIntelligence.Sdk.Grammar;
using AioMcp.Plugins.CodeIntelligence.Sdk.Tokenisation;
using static AioMcp.Plugins.CodeIntelligence.Sdk.Grammar.Grammar;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript
{
    internal sealed partial class TypeScriptGrammarBuilder
    {
        private void BuildMemberRules()
        {
            _constructor = WithChildren(
                Sequence(
                    _decorators,
                    _memberModifiers,
                    Token.Text("constructor").As("name"),
                    _parameterList,
                    Choice(_braceBlock, Token.Character(';'))),
                AstNodeType.Constructor,
                "Constructor");

            _accessor = WithChildren(
                Sequence(
                    _decorators,
                    _memberModifiers,
                    Choice(Token.Exact(TokenKind.KeywordGet), Token.Exact(TokenKind.KeywordSet)),
                    _memberName.As("name"),
                    _parameterList,
                    Optional(_functionReturnType),
                    Choice(_braceBlock, Token.Character(';'))),
                AstNodeType.Property,
                "Property");

            _method = WithChildren(
                Sequence(
                    _decorators,
                    _memberModifiers,
                    Optional(Token.Character('*')),
                    _memberName.As("name"),
                    Optional(Token.Character('?')),
                    Optional(_genericParameterList),
                    _parameterList,
                    Optional(_functionReturnType),
                    Choice(_braceBlock, Token.Character(';'))),
                AstNodeType.Method,
                "Method");

            var initializer = Sequence(
                Token.Character('='),
                SkipExpression(StopChars(';')));

            _field = WithChildren(
                Sequence(
                    _decorators,
                    _memberModifiers,
                    _memberName.As("name"),
                    Optional(Token.Character('?')),
                    Optional(Token.Character('!')),
                    Optional(_propertyType),
                    Optional(initializer),
                    Token.Character(';')),
                AstNodeType.Field,
                "Field");

            _interfaceMethod = WithChildren(
                Sequence(
                    _decorators,
                    _memberModifiers,
                    _memberName.As("name"),
                    Optional(Token.Character('?')),
                    Optional(_genericParameterList),
                    _parameterList,
                    Optional(_functionReturnType),
                    Choice(Token.Character(';'), Token.Character(','))),
                AstNodeType.Method,
                "Method");

            _interfaceProperty = WithChildren(
                Sequence(
                    _decorators,
                    _memberModifiers,
                    _memberName.As("name"),
                    Optional(Token.Character('?')),
                    Optional(_propertyType),
                    Choice(Token.Character(';'), Token.Character(','))),
                AstNodeType.Property,
                "Property");

            _classMember = Choice(
                _constructor,
                _accessor,
                _method,
                _field,
                Sequence(Not(Token.Character('}')), Token.AnyToken()));

            _interfaceMember = Choice(
                _interfaceMethod,
                _interfaceProperty,
                Sequence(Not(Token.Character('}')), Token.AnyToken()));

            _classBody = Between(
                Token.Character('{'),
                ZeroOrMore(_classMember),
                Token.Character('}'));

            _interfaceBody = Between(
                Token.Character('{'),
                ZeroOrMore(_interfaceMember),
                Token.Character('}'));
        }
    }
}
