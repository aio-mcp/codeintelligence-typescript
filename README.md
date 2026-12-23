<div align="center">

<img src="docs/assets/images/logo.svg" width="400" alt="AIO Code Intelligence — TypeScript" />

### TypeScript language support for AIO Code Intelligence

[![Build](https://github.com/aio-mcp/codeintelligence-typescript/actions/workflows/ci.yml/badge.svg)](https://github.com/aio-mcp/codeintelligence-typescript/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/AioMcp.Plugins.CodeIntelligence.TypeScript?label=AioMcp.Plugins.CodeIntelligence.TypeScript&logo=nuget&color=004880)](https://www.nuget.org/packages/AioMcp.Plugins.CodeIntelligence.TypeScript)
[![Docs](https://img.shields.io/badge/docs-aio--mcp.github.io%2Fcodeintelligence--typescript-0f766e?logo=readthedocs&logoColor=white)](https://aio-mcp.github.io/codeintelligence-typescript/)
[![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)

[Documentation](https://aio-mcp.github.io/codeintelligence-typescript/) · [Installation](https://aio-mcp.github.io/codeintelligence-typescript/install/) · [Features](https://aio-mcp.github.io/codeintelligence-typescript/features/) · [Development](https://aio-mcp.github.io/codeintelligence-typescript/development/) · [Code Intelligence](https://aio-mcp.github.io/code-intelligence/)

</div>

---

AIO Code Intelligence — TypeScript is the TypeScript language module for the [AIO Code Intelligence](https://aio-mcp.github.io/code-intelligence/) plugin. It implements the public `AioMcp.Plugins.CodeIntelligence.Sdk` contracts and plugs into the existing Code Intelligence tokeniser, declarative grammar engine, symbol capabilities and edit engine — it does not ship a separate parser:

- `ISyntaxContributor` — registers TypeScript keywords, primitive type keywords, strings and comments.
- `IGrammarContributor` — registers a declarative TypeScript grammar using SDK combinators that produces AST nodes with semantic `AstNodeType` values for the Code Intelligence grammar engine.
- `IFileExtensionHandler` — advertises `.ts`, `.tsx`, `.mts` and `.cts` support.

## Install globally

The TypeScript module is a global AIO MCP plugin. Install it once and use it from every TypeScript project — no project-level package reference is required:

```bash
dotnet tool install --global AIO.Core

aio-mcp install nuget:AioMcp.Plugins.CodeIntelligence@1.2.0 --grant --trust
aio-mcp install nuget:AioMcp.Plugins.CodeIntelligence.TypeScript@1.0.0 --grant --trust
```

`aio-mcp` downloads the NuGet packages, resolves dependencies and installs the plugins into the global `~/.aiomcp/extensions/` directory. The TypeScript plugin declares a dependency on `aio.code-intelligence`, so both are installed globally once. See the [installation guide](https://aio-mcp.github.io/codeintelligence-typescript/install/) for details.

## Features

- **TypeScript syntax rules** — keywords, primitive type keywords, string/template literals, line comments and block/JSDoc documentation comments.
- **Declarative TypeScript grammar** — imports, exports, namespaces/modules, classes, interfaces, type aliases, enums, functions, arrow functions, constructors, accessors, methods, properties, fields and parameters parsed by the Code Intelligence grammar engine.
- **`codeintelligence.symbol.search`** — wildcard/kind/path searches for TypeScript declarations and parameters with qualified names and source positions.
- **`codeintelligence.symbol.read`** — returns complete TypeScript declarations and directly preceding JSDoc comment blocks.
- **`codeintelligence.symbol.context`** — declaration, enclosing declarations, siblings and cross-file identifier references.
- **`codeintelligence.code.edit`** — rename symbols with project dependency lookup, add methods, get/add/rename/edit/delete parameters, and replace full declarations with or without comments.
- **TypeScript project inspection** — `codeintelligence.typescript.project.inspect` reports package.json/tsconfig.json (JSONC) metadata, compiler options, scripts, dependencies, workspaces, test frameworks, frameworks, ESLint/Prettier config and lockfiles.
- **Structured compiler diagnostics** — `codeintelligence.typescript.diagnostics` runs `tsc --noEmit` and returns structured TypeScript diagnostics with id, severity, category, file, line, column, origin and suggested remediation.
- **TypeScript engineering skills** — 22 focused, individually loadable skills covering SOLID, DRY, KISS, YAGNI, architecture, project structure, API design, types, collections, errors/resources, async, concurrency, modules/dependencies, testing, performance, memory, static analysis, code quality, security, build/CI and technical debt.
- **File handling** — supports `.ts`, `.tsx`, `.mts` and `.cts`, with actionable guidance for unsupported extensions.
- **End-to-end tested** — the integration test creates a multi-file TypeScript project, performs all edits through Code Intelligence capabilities, then executes the edited project with Node.js and asserts its output.

## Build and test

```bash
dotnet build CodeIntelligence.TypeScript.slnx
dotnet test CodeIntelligence.TypeScript.slnx
```

Run the complex end-to-end test with visible logs:

```bash
dotnet test CodeIntelligence.TypeScript.slnx \
  --filter "FullyQualifiedName~TypeScriptEndToEndTests" \
  --logger "console;verbosity=detailed"
```

The project references the published NuGet package `AioMcp.Plugins.CodeIntelligence.Sdk` `1.1.0` by default. When the sibling `../codeintelligence` repository is present, tests use its local plugin project automatically; to use the local SDK explicitly:

```bash
dotnet test CodeIntelligence.TypeScript.slnx -p:UseLocalCodeIntelligenceSdk=true
```

The end-to-end test runs `node Program.ts` using Node.js built-in TypeScript type stripping (Node 22.18+/24+ recommended).

## Load locally in Code Intelligence

Code Intelligence can load local language plugins by assembly DLL, build-output directory, `.csproj` or project directory without installing or publishing anything to NuGet. Point either `CODE_INTELLIGENCE_LOCAL_PLUGINS` or `aio.config` settings at this repository:

```bash
CODE_INTELLIGENCE_LOCAL_PLUGINS="../codeintelligence-typescript" \
aio-mcp --plugin ../codeintelligence/modules/AioPlugin/Source --project ./sample-project
```

```json
{
  "plugins": {
    "aio.code-intelligence": {
      "settings": {
        "languagePlugins": ["../codeintelligence-typescript"]
      }
    }
  }
}
```

## Documentation

- [Introduction](https://aio-mcp.github.io/codeintelligence-typescript/) — overview and quick start.
- [Installation](https://aio-mcp.github.io/codeintelligence-typescript/install/) — NuGet install and local loading.
- [Features](https://aio-mcp.github.io/codeintelligence-typescript/features/) — tokenisation, grammar, symbols, reads, edits, project inspection and diagnostics.
- [TypeScript Engineering Skills](https://aio-mcp.github.io/codeintelligence-typescript/skills/) — the 22 skills and how to discover/load them through MCP.
- [Development & Testing](https://aio-mcp.github.io/codeintelligence-typescript/development/) — build, tests, local workflows and releases.
- [AIO Code Intelligence](https://aio-mcp.github.io/code-intelligence/) — the host plugin and SDK documentation.

## GitHub workflows

- `.github/workflows/ci.yml` — restores, builds, tests and packs the solution in Release.
- `.github/workflows/pages.yml` — builds the Jekyll docs from `docs/` and deploys to GitHub Pages.
- `.github/workflows/publish-nuget.yml` — runs on GitHub releases, derives the version from the tag, packs and publishes the NuGet package using trusted publishing. Add the `NUGET_USER` repository secret before creating a release.
