using System.Collections.Generic;
using AioMcp.Plugins.CodeIntelligence.Sdk.Grammar;
using AioMcp.Plugins.CodeIntelligence.Sdk.Tokenisation;
using static AioMcp.Plugins.CodeIntelligence.Sdk.Grammar.Grammar;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript
{
    /// <summary>
    /// Builds the declarative TypeScript document grammar in named stages so each rule can be read
    /// independently. Rules are compiled and executed by the Code Intelligence grammar engine; this
    /// builder only composes SDK grammar combinators and AST node builders.
    /// </summary>
    internal sealed partial class TypeScriptGrammarBuilder
    {
        private readonly IGrammarEngine _engine;

        private GrammarRule _identifier = null!;
        private GrammarRule _memberName = null!;
        private GrammarRule _stringLiteral = null!;
        private GrammarRule _qualifiedName = null!;
        private GrammarRule _genericParameterList = null!;
        private GrammarRule _decorator = null!;
        private GrammarRule _decorators = null!;
        private GrammarRule _declarationPrefix = null!;
        private GrammarRule _classModifiers = null!;
        private GrammarRule _memberModifier = null!;
        private GrammarRule _memberModifiers = null!;
        private GrammarRule _parameterModifier = null!;
        private GrammarRule _parameter = null!;
        private GrammarRule _parameterList = null!;
        private GrammarRule _braceBlock = null!;
        private GrammarRule _parenBlock = null!;
        private GrammarRule _bracketBlock = null!;
        private GrammarRule _angleBlock = null!;
        private GrammarRule _parameterType = null!;
        private GrammarRule _functionReturnType = null!;
        private GrammarRule _arrowReturnType = null!;
        private GrammarRule _propertyType = null!;
        private GrammarRule _variableType = null!;
        private GrammarRule _typeAliasType = null!;
        private GrammarRule _extendsClause = null!;
        private GrammarRule _implementsClause = null!;
        private GrammarRule _interfaceExtendsClause = null!;
        private GrammarRule _variableKeyword = null!;
        private GrammarRule _constructor = null!;
        private GrammarRule _accessor = null!;
        private GrammarRule _method = null!;
        private GrammarRule _field = null!;
        private GrammarRule _interfaceMethod = null!;
        private GrammarRule _interfaceProperty = null!;
        private GrammarRule _classMember = null!;
        private GrammarRule _interfaceMember = null!;
        private GrammarRule _classBody = null!;
        private GrammarRule _interfaceBody = null!;
        private GrammarRule _importRule = null!;
        private GrammarRule _exportListRule = null!;
        private GrammarRule _namespaceRule = null!;
        private GrammarRule _moduleRule = null!;
        private GrammarRule _typeAliasRule = null!;
        private GrammarRule _interfaceRule = null!;
        private GrammarRule _classRule = null!;
        private GrammarRule _enumRule = null!;
        private GrammarRule _functionRule = null!;
        private GrammarRule _functionVariableRule = null!;
        private GrammarRule _variableRule = null!;
        private GrammarRule _topLevel = null!;

        internal TypeScriptGrammarBuilder(IGrammarEngine engine)
        {
            _engine = engine;
        }

        internal void RegisterDocument()
        {
            BuildSharedRules();
            BuildMemberRules();
            BuildDeclarationRules();
            BuildTopLevelRules();

            var document = ZeroOrMore(_topLevel)
                .Node(AstNodeType.Document, "Document", (context, fields) => new AstNode(
                    "Document",
                    context.Start,
                    context.End,
                    children: context.Children,
                    fields: fields,
                    nodeType: AstNodeType.Document));

            _engine.Register(document);
        }

        private void BuildSharedRules()
        {
            _identifier = Token.Exact(TokenKind.Identifier);
            _memberName = Choice(
                Token.Exact(TokenKind.Identifier),
                Token.Exact(TokenKind.Keyword),
                Token.Exact(TokenKind.KeywordGet),
                Token.Exact(TokenKind.KeywordSet),
                Token.Exact(TokenKind.KeywordType),
                Token.Exact(TokenKind.KeywordDefault),
                Token.Exact(TokenKind.KeywordIn),
                Token.Exact(TokenKind.KeywordOf),
                Token.Exact(TokenKind.KeywordAs),
                Token.Exact(TokenKind.KeywordIs));
            _stringLiteral = Choice(Token.Exact(TokenKind.String), Token.Exact(TokenKind.Character));
            _qualifiedName = Sequence(_identifier, ZeroOrMore(Sequence(Token.Character('.'), _identifier)));

            _braceBlock = RecursiveBrace();
            _parenBlock = RecursiveParen();
            _bracketBlock = RecursiveBracket();
            _angleBlock = RecursiveAngle();
            _genericParameterList = _angleBlock;

            _decorator = Sequence(
                Token.Character('@'),
                _qualifiedName,
                Optional(_parenBlock));
            _decorators = ZeroOrMore(_decorator);

            _declarationPrefix = ZeroOrMore(Choice(
                Token.Exact(TokenKind.KeywordExport),
                Token.Exact(TokenKind.KeywordDefault),
                Token.Exact(TokenKind.Keyword, "declare")));

            _classModifiers = ZeroOrMore(Token.Exact(TokenKind.KeywordAbstract));
            _parameterModifier = Choice(
                Token.Exact(TokenKind.KeywordPublic),
                Token.Exact(TokenKind.KeywordPrivate),
                Token.Exact(TokenKind.KeywordProtected),
                Token.Exact(TokenKind.KeywordReadonly),
                Token.Exact(TokenKind.KeywordOverride));
            _memberModifier = Choice(
                Token.Exact(TokenKind.KeywordPublic),
                Token.Exact(TokenKind.KeywordPrivate),
                Token.Exact(TokenKind.KeywordProtected),
                Token.Exact(TokenKind.KeywordStatic),
                Token.Exact(TokenKind.KeywordReadonly),
                Token.Exact(TokenKind.KeywordAbstract),
                Token.Exact(TokenKind.KeywordOverride),
                Token.Exact(TokenKind.KeywordAsync),
                Token.Exact(TokenKind.Keyword, "declare"));
            _memberModifiers = ZeroOrMore(_memberModifier);
            _variableKeyword = Choice(
                Token.Exact(TokenKind.KeywordConst),
                Token.Exact(TokenKind.KeywordLet),
                Token.Exact(TokenKind.KeywordVar));

            BuildTypeSkipRules();
            BuildParameterRules();
        }

        private void BuildTypeSkipRules()
        {
            _parameterType = Sequence(
                Token.Character(':'),
                SkipTokens(true, true, StopChars(',', ')', '=', ';', '}')));
            _functionReturnType = Sequence(
                Token.Character(':'),
                SkipTokens(false, true, StopChars('{', ';', ',')));
            _arrowReturnType = Sequence(
                Token.Character(':'),
                SkipTokens(true, false, StopChars('=', '{', ';', ',')));
            _propertyType = Sequence(
                Token.Character(':'),
                SkipTokens(true, true, StopChars(';', ',', '=', '}')));
            _variableType = Sequence(
                Token.Character(':'),
                SkipTokens(true, true, StopChars('=', ',', ';')));
            _typeAliasType = SkipTokens(true, true, StopChars(';'));
            _extendsClause = Sequence(
                Token.Exact(TokenKind.KeywordExtends),
                SkipTokens(false, false, StopChoice(Token.Exact(TokenKind.KeywordImplements), Token.Character('{'))));
            _implementsClause = Sequence(
                Token.Exact(TokenKind.KeywordImplements),
                SkipTokens(false, false, StopChars('{')));
            _interfaceExtendsClause = Sequence(
                Token.Exact(TokenKind.KeywordExtends),
                SkipTokens(false, false, StopChars('{')));
        }

        private void BuildParameterRules()
        {
            var rest = Sequence(
                Token.Character('.'),
                Token.Character('.'),
                Token.Character('.'));
            var defaultClause = Sequence(
                Token.Character('='),
                SkipExpression(StopChars(',', ')')));
            var simpleParameter = Sequence(
                _identifier.As("name"),
                Optional(Token.Character('?')),
                Optional(_parameterType));
            var patternParameter = Sequence(
                Choice(_braceBlock, _bracketBlock),
                Optional(Token.Character('?')),
                Optional(_parameterType));

            _parameter = Sequence(
                    ZeroOrMore(_decorator),
                    ZeroOrMore(_parameterModifier),
                    Optional(rest),
                    Choice(simpleParameter, patternParameter),
                    Optional(defaultClause))
                .Node(AstNodeType.Parameter, "Parameter", (context, fields) => new AstNode(
                    "Parameter",
                    context.Start,
                    context.End,
                    fields: fields,
                    nodeType: AstNodeType.Parameter));

            _parameterList = Between(
                Token.Character('('),
                SeparatedList(_parameter, Token.Character(','), allowTrailing: true),
                Token.Character(')'));
        }

        private GrammarRule SkipTokens(bool includeBraces, bool includeArrowPair, GrammarRule stop)
        {
            var alternatives = new List<GrammarRule>
            {
                _parenBlock,
                _bracketBlock,
                _angleBlock
            };
            if (includeBraces)
            {
                alternatives.Add(_braceBlock);
            }

            if (includeArrowPair)
            {
                alternatives.Add(Sequence(Token.Character('='), Token.Character('>')));
            }

            alternatives.Add(Sequence(Not(stop), Token.AnyToken()));
            return ZeroOrMore(Choice(alternatives.ToArray()));
        }

        private GrammarRule SkipExpression(GrammarRule stop)
        {
            return ZeroOrMore(Choice(
                _parenBlock,
                _braceBlock,
                _bracketBlock,
                Sequence(Not(stop), Token.AnyToken())));
        }

        private static GrammarRule StopChars(params char[] characters)
        {
            var rules = new GrammarRule[characters.Length];
            for (var i = 0; i < characters.Length; i++)
            {
                rules[i] = Token.Character(characters[i]);
            }

            return rules.Length == 1 ? rules[0] : Choice(rules);
        }

        private static GrammarRule StopChoice(params GrammarRule[] rules) =>
            rules.Length == 1 ? rules[0] : Choice(rules);

        private static GrammarRule RecursiveBracket()
        {
            GrammarRule block = null!;
            block = Recursive(() => Between(
                Token.Character('['),
                ZeroOrMore(Choice(
                    block,
                    Sequence(Not(Token.Character(']')), Token.AnyToken()))),
                Token.Character(']')));
            return block;
        }

        private static GrammarRule RecursiveParen()
        {
            GrammarRule block = null!;
            block = Recursive(() => Between(
                Token.Character('('),
                ZeroOrMore(Choice(
                    block,
                    Sequence(Not(Token.Character(')')), Token.AnyToken()))),
                Token.Character(')')));
            return block;
        }

        private static GrammarRule RecursiveBrace()
        {
            GrammarRule block = null!;
            block = Recursive(() => Between(
                Token.Character('{'),
                ZeroOrMore(Choice(
                    block,
                    Sequence(Not(Token.Character('}')), Token.AnyToken()))),
                Token.Character('}')));
            return block;
        }

        private static GrammarRule RecursiveAngle()
        {
            GrammarRule block = null!;
            block = Recursive(() => Between(
                Token.Character('<'),
                ZeroOrMore(Choice(
                    block,
                    Sequence(Token.Character('='), Token.Character('>')),
                    Sequence(Not(Token.Character('>')), Token.AnyToken()))),
                Token.Character('>')));
            return block;
        }

        private static GrammarRule WithChildren(GrammarRule rule, AstNodeType nodeType, string kind) =>
            rule.Node(nodeType, kind, (context, fields) => new AstNode(
                kind,
                context.Start,
                context.End,
                children: context.Children,
                fields: fields,
                nodeType: nodeType));
    }
}
