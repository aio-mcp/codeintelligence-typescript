using AioMcp.Plugins.CodeIntelligence.Sdk.Grammar;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript
{
    /// <summary>
    /// Declarative TypeScript grammar covering imports, exports, namespaces, classes, interfaces,
    /// type aliases, enums, functions, arrow functions, constructors, accessors, methods, properties,
    /// fields and parameters.
    /// </summary>
    public sealed class TypeScriptGrammarContributor : IGrammarContributor
    {
        /// <summary>Registers the TypeScript root document grammar with the grammar engine.</summary>
        /// <param name="engine">The system-provided grammar rule engine.</param>
        public void RegisterGrammar(IGrammarEngine engine)
        {
            new TypeScriptGrammarBuilder(engine).RegisterDocument();
        }
    }
}
