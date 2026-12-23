---
layout: doc
title: Features
description: TypeScript tokenisation, grammar, symbol search, full-symbol reads, precision edits and file handling provided by AIO Code Intelligence — TypeScript.
permalink: /features/
---

# Features

AIO Code Intelligence — TypeScript is installed once as a global AIO MCP plugin and implements the public Code Intelligence SDK contracts to make existing Code Intelligence capabilities work on TypeScript source files in every project.

## Syntax and tokenisation

`TypeScriptSyntaxContributor` registers TypeScript lexical rules with the tokeniser:

- TypeScript keywords mapped to semantic `TokenKind` values, including declarations, modifiers, control flow and values.
- Primitive type keywords such as `string`, `number`, `boolean`, `any`, `unknown`, `never`, `bigint`, `symbol`, `object` and `undefined`, plus `void`.
- String/template literals via `"`, `'` and backtick delimiters, line comments and block/JSDoc documentation comments.
- Generic `TokenKind.Keyword` classification for TypeScript contextual keywords without a dedicated token kind.

Use `codeintelligence.file.tokens` to inspect tokens with absolute character offsets, ranges and pagination:

```json
{
  "capability_id": "codeintelligence.file.tokens",
  "arguments": { "path": "src/models/calculator.ts", "limit": 50 }
}
```

## Declarative TypeScript grammar

`TypeScriptGrammarContributor` registers a declarative grammar compiled and executed by the Code Intelligence grammar engine (no separate parser). It produces AST nodes with semantic `AstNodeType` values. Coverage includes:

- ESM import and export declarations, including type-only imports/exports and re-exports.
- Namespaces and modules with nested declarations.
- Classes with extends/implements clauses, decorators, modifiers, constructors, methods, accessors, fields and generics.
- Interfaces with extends clauses, method signatures, properties and optional members.
- Type aliases, enums (including `const enum`) and functions (including async/generator and overload signatures).
- Arrow functions and function expressions assigned to `const`/`let`/`var`, plus constants and variables.
- Parameter lists with modifiers, rest parameters, optional markers, types and default values.
- Nested balanced braces, parentheses, brackets, angle brackets and skipped implementation bodies.

## Symbol search

`codeintelligence.symbol.search` finds TypeScript symbols with wildcard queries, kind filters, path filters, pagination and project-wide scans. Supported symbol kinds include:

`namespace`, `module`, `class`, `interface`, `enum`, `type-alias`, `function`, `constructor`, `method`, `property`, `field`, `variable`, `constant` and `parameter`.

Examples:

```json
{ "kind": "class" }
```

```json
{ "query": "compute*" }
```

```json
{ "kind": ["interface", "type-alias", "enum"] }
```

```json
{ "kind": "parameter", "path": "src/models" }
```

Results include qualified names such as `Sample.Types.helper` or `Calculator.compute`, source file path and character/line/column positions.

## Full-symbol reads

`codeintelligence.symbol.read` returns the complete declaration for a symbol and automatically includes the JSDoc comment block immediately preceding it:

```json
{
  "capability_id": "codeintelligence.symbol.read",
  "arguments": {
    "path": "src/models/calculator.ts",
    "name": "Calculator.compute"
  }
}
```

Reads work with qualified names, member names and case-insensitive fallback matching.

## Precision editing

`codeintelligence.code.edit` supports targeted TypeScript edits without rewriting entire files:

| Operation | Description |
|---|---|
| `rename_symbol` | Renames a declaration and its references, including cross-file dependency lookup. |
| `add_method` | Inserts a new method into a named TypeScript class. |
| `get_parameters` | Lists a method's parameters. |
| `add_parameter` | Appends a parameter declaration to a method. |
| `rename_parameter` | Renames a parameter declaration and its uses inside the method body. |
| `edit_parameter` | Replaces one parameter declaration. |
| `delete_parameter` | Removes a parameter declaration. |
| `replace_function` | Replaces a full method/function block, optionally including its preceding documentation comment. |

Example rename:

```json
{
  "operation": "rename_symbol",
  "path": "src/models/calculator.ts",
  "name": "compute",
  "new_name": "computePrecision"
}
```

Example replace with comment:

```json
{
  "operation": "replace_function",
  "path": "src/models/calculator.ts",
  "name": "computePrecision",
  "include_comment": true,
  "source": "/** Computes the result. */\ncomputePrecision(left: number, right: number): number {\n  return left + right;\n}"
}
```

## File extension handling

`TypeScriptFileExtensionHandler` advertises `.ts`, `.tsx`, `.mts` and `.cts` and exposes the `typescript` language id for event names. Code Intelligence uses extension handlers to decide which module owns a file and returns actionable guidance when no handler matches an unsupported extension.

## Targeted symbol context

Generic Code Intelligence adds `codeintelligence.symbol.context`, which returns a symbol declaration (with preceding documentation comment), enclosing declarations, sibling members and cross-file identifier references.

## TypeScript engineering skills

The plugin contributes 22 individually discoverable skills to the existing AIO MCP skill registry. Search with `search_skills`, load one with `load_skill`, or let `prepare_task` rank skills against a task description. See [TypeScript Engineering Skills]({{ '/skills/' | relative_url }}) for the full list and task-routing examples.

```json
{ "query": "slow TypeScript hot path allocations", "file_type": ".ts" }
```

```json
{ "skill_id": "typescript-performance" }
```

## Project inspection

`codeintelligence.typescript.project.inspect` reads `package.json` and `tsconfig*.json` (including JSONC comments and trailing commas) without compiling:

- Package name/version/type/private flag, package manager and lockfile detection.
- Scripts, dependencies, devDependencies, peerDependencies and optionalDependencies.
- Workspaces and monorepo markers, workspace package count and test projects.
- Detected test frameworks (Vitest, Jest, Mocha, Playwright, Cypress and others) and app frameworks.
- `compilerOptions`, `extends`, `include`, `exclude`, `files` and project `references`.
- ESLint/Prettier configuration detection and `.editorconfig` presence.

```json
{
  "capability_id": "codeintelligence.typescript.project.inspect",
  "arguments": { "path": "packages/app" }
}
```

## Structured compiler diagnostics

`codeintelligence.typescript.diagnostics` runs `tsc --noEmit` (resolving local `node_modules/typescript/bin/tsc` first, then `tsc` on PATH) and parses output into structured diagnostics:

- Diagnostic id, severity, message, category (`syntax`, `type`, `declaration`, `config`, `option`, `other`) and origin.
- Project-relative file, line and column where available.
- Suggested remediation for common TypeScript diagnostics.
- Severity filtering and `max_diagnostics` pagination.

```json
{
  "capability_id": "codeintelligence.typescript.diagnostics",
  "arguments": { "path": "tsconfig.json", "severity": "error", "max_diagnostics": 100 }
}
```

## End-to-end validated

The repository includes a complex integration test that:

1. Creates a multi-file TypeScript project.
2. Exercises symbol search, full-symbol reads, cross-file renames, method insertion, all parameter operations and body replacement through the real Code Intelligence capabilities.
3. Executes the edited project with Node.js using built-in TypeScript type stripping.
4. Asserts the resulting program prints `Result=1764` and exits successfully.

Run it with visible logs:

```bash
dotnet test CodeIntelligence.TypeScript.slnx \
  --filter "FullyQualifiedName~TypeScriptEndToEndTests" \
  --logger "console;verbosity=detailed"
```
