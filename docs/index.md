---
layout: doc
title: Introduction
description: AIO Code Intelligence — TypeScript adds TypeScript syntax, grammar, symbol discovery, full-symbol reads and precision edits to AIO MCP.
permalink: /
---

# AIO Code Intelligence — TypeScript

AIO Code Intelligence — TypeScript is the TypeScript language module for [AIO Code Intelligence](https://aio-mcp.github.io/code-intelligence/) and [AIO MCP](https://aio-mcp.github.io/core/). It plugs into Code Intelligence through the public `AioMcp.Plugins.CodeIntelligence.Sdk` contracts and adds TypeScript language support for `.ts`, `.tsx`, `.mts` and `.cts` files. Symbol discovery, reads, context and edits are performed by the existing Code Intelligence capabilities — this module registers syntax rules, a declarative grammar, file handling and TypeScript-specific tooling rather than shipping another parser.

## Install globally

```bash
dotnet tool install --global AIO.Core

aio-mcp install nuget:AioMcp.Plugins.CodeIntelligence@1.1.0 --grant --trust
aio-mcp install nuget:AioMcp.Plugins.CodeIntelligence.TypeScript@1.0.0 --grant --trust
```

No project-level package reference is needed. The plugins live in the global AIO MCP extensions directory and load automatically for every project. See [Installation]({{ '/install/' | relative_url }}) for version pinning, updates and verification.

## What it does

- **TypeScript syntax rules** — registers TypeScript keywords, primitive type keywords, string/template literals, line comments and block/JSDoc documentation comments with the Code Intelligence tokeniser.
- **Declarative TypeScript grammar** — composes SDK grammar combinators and AST node builders for imports, exports, namespaces/modules, classes, interfaces, type aliases, enums, functions, arrow functions, constructors, accessors, methods, properties, fields and parameters.
- **Symbol search** — finds TypeScript declarations by wildcard, kind, path and name through `codeintelligence.symbol.search`.
- **Full-symbol reads** — returns complete declarations together with directly preceding JSDoc comments through `codeintelligence.symbol.read`.
- **Targeted context** — generic `codeintelligence.symbol.context` returns declarations, enclosing declarations, siblings and cross-file references.
- **Precision editing** — renames symbols across files, adds methods, gets/adds/renames/edits/deletes parameters and replaces function bodies through `codeintelligence.code.edit`.
- **File extension handling** — advertises `.ts`, `.tsx`, `.mts` and `.cts` and returns actionable guidance for unsupported file types.
- **TypeScript engineering skills** — 22 individually loadable skills for design, architecture, typing, testing, performance, diagnostics, security and maintenance served through the existing MCP skill registry.
- **Project and diagnostic tooling** — inspect package.json/tsconfig.json metadata and workspaces, and obtain structured compiler diagnostics from `tsc --noEmit`.

## Quick start

After installing the plugins globally, start the MCP host in any TypeScript project and search for classes:

```json
{
  "capability_id": "codeintelligence.symbol.search",
  "arguments": { "kind": "class" }
}
```

Read a method with its JSDoc comment:

```json
{
  "capability_id": "codeintelligence.symbol.read",
  "arguments": {
    "path": "src/models/calculator.ts",
    "name": "Calculator.compute"
  }
}
```

Rename a symbol across the project:

```json
{
  "capability_id": "codeintelligence.code.edit",
  "arguments": {
    "operation": "rename_symbol",
    "path": "src/models/calculator.ts",
    "name": "compute",
    "new_name": "computePrecision"
  }
}
```

## Documentation

- [Installation]({{ '/install/' | relative_url }}) — install from NuGet, configure dependencies and load local builds.
- [Features]({{ '/features/' | relative_url }}) — tokenisation, grammar, symbols, reads, edits, project inspection and diagnostics.
- [TypeScript Engineering Skills]({{ '/skills/' | relative_url }}) — discover and load focused TypeScript engineering skills through MCP.
- [Development & Testing]({{ '/development/' | relative_url }}) — build, test, local SDK/plugin workflows and GitHub Actions.
- [AIO Code Intelligence Documentation](https://aio-mcp.github.io/code-intelligence/) — the host plugin, SDK and language contributor guide.
- [AIO MCP Documentation](https://aio-mcp.github.io/core/) — the host platform, plugin loading and capabilities.
