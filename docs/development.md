---
layout: doc
title: Development & Testing
description: Build and test AIO Code Intelligence — TypeScript, load local builds, run the end-to-end TypeScript test and understand the GitHub workflows.
permalink: /development/
---

# Development & Testing

## Build

Build the module and tests:

```bash
dotnet restore CodeIntelligence.TypeScript.slnx
dotnet build CodeIntelligence.TypeScript.slnx
```

## Test

Run the full test suite:

```bash
dotnet test CodeIntelligence.TypeScript.slnx
```

The tests cover syntax and file extension contributions, skill registration/content, project inspection with JSONC tsconfig files, structured diagnostics, symbol search/read capabilities, precision edits and a complex end-to-end scenario that executes the edited TypeScript project with Node.js.

The end-to-end test runs `node Program.ts` using Node.js built-in TypeScript type stripping. Use Node.js 22.18+ or 24+ (CI uses Node 24).

### Complex end-to-end test

Watch every step and inspect the edited source files:

```bash
dotnet test CodeIntelligence.TypeScript.slnx \
  --filter "FullyQualifiedName~TypeScriptEndToEndTests" \
  --logger "console;verbosity=detailed"
```

The test prints the temporary project path, initial and edited files, symbol search results, rename counts, parameter snapshots and final `node` output.

### Local Code Intelligence projects

By default the module references the published `AioMcp.Plugins.CodeIntelligence.Sdk` `1.1.0` NuGet package. When the sibling `../codeintelligence` repository is present, the test project references the local Code Intelligence plugin project automatically. You can also force local SDK/project references explicitly:

```bash
dotnet test CodeIntelligence.TypeScript.slnx -p:UseLocalCodeIntelligenceSdk=true
```

Without the sibling repository, the test project references the published `AioMcp.Plugins.CodeIntelligence` package so the solution still restores, builds and packs standalone.

## Global plugin install

Install the published plugin globally for normal use:

```bash
aio-mcp install nuget:AioMcp.Plugins.CodeIntelligence.TypeScript@1.0.0 --grant --trust
```

Omit the version to install the latest published release. The install can be verified with `get_platform_status` through an MCP client or by inspecting plugin diagnostics in `~/.aiomcp/logs/aio.log`.

## Local plugin loading for development

Contributors can load this repository directly without installing it globally. Point Code Intelligence at the project directory, build-output directory, `.csproj` or DLL:

```bash
dotnet build CodeIntelligence.TypeScript.slnx

CODE_INTELLIGENCE_LOCAL_PLUGINS="../codeintelligence-typescript" \
aio-mcp --plugin ../codeintelligence/modules/AioPlugin/Source --project ./sample-project
```

Or configure `plugins["aio.code-intelligence"].settings.languagePlugins` in `aio.config`. Paths can be separated by the platform path separator. Already loaded assemblies are also scanned for TypeScript contributors automatically.

## Repository layout

| Path | Purpose |
|---|---|
| `Plugins/TypeScriptPlugin.cs` | Global AIO MCP plugin entry point (`aio.code-intelligence.typescript`); registers skills, category and capabilities. |
| `aio.plugin.json` | Global plugin manifest installed with `aio-mcp install`. |
| `Syntax/` | TypeScript keyword/string/comment contributor and `.ts`/`.tsx`/`.mts`/`.cts` file extension handler. |
| `Grammar/` | Declarative TypeScript grammar split across shared rules, members, declarations and top-level/namespace rules. |
| `Skills/` | Skill metadata catalog and embedded Markdown guidance for 22 TypeScript engineering skills. |
| `Capabilities/` | TypeScript project inspection (JSONC aware) and structured `tsc --noEmit` diagnostics capabilities. |
| `AioMcp.Plugins.CodeIntelligence.TypeScript.csproj` | NuGet library package configuration. |
| `tests/` | xUnit unit, capability, tooling and end-to-end tests. |
| `docs/` | Jekyll documentation site published to GitHub Pages. |
| `.github/workflows/` | CI, Pages deployment and NuGet publishing workflows. |

## GitHub workflows

- **CI** (`.github/workflows/ci.yml`) restores, builds, tests and packs `CodeIntelligence.TypeScript.slnx` in Release on pushes to `main` and pull requests, with .NET 10 and Node.js 24.
- **Deploy Documentation** (`.github/workflows/pages.yml`) builds the Jekyll site from `docs/` and deploys it to GitHub Pages on changes to `docs/**` or the workflow.
- **Publish NuGet Packages** (`.github/workflows/publish-nuget.yml`) runs when a GitHub release is created. It reads the package version from the release tag (for example `v1.0.0` or `1.0.0`), syncs the plugin manifest version, builds and packs in Release, obtains a short-lived NuGet API key through NuGet trusted publishing (OIDC) and pushes the `.nupkg` to nuget.org.

## Publishing a release

1. Configure trusted publishing for `AioMcp.Plugins.CodeIntelligence.TypeScript` on nuget.org for the `aio-mcp/codeintelligence-typescript` repository.
2. Add the repository secret `NUGET_USER` with your nuget.org username.
3. Push the `main` branch so CI and Pages build successfully.
4. Create a GitHub release with a semantic version tag such as `v1.0.0`.
5. The **Publish NuGet Packages** workflow packs the module, pushes it to nuget.org and publishes the documentation version.

Artifacts are written to `artifacts/packages` when packing locally:

```bash
dotnet pack CodeIntelligence.TypeScript.slnx --configuration Release --output artifacts/packages
```
