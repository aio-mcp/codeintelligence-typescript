---
layout: doc
title: TypeScript Engineering Skills
description: Practical TypeScript engineering skills served through AIO MCP for refactoring, testing, diagnostics, performance, security and architecture decisions.
permalink: /skills/
---

# TypeScript Engineering Skills

AIO Code Intelligence — TypeScript contributes 22 focused engineering skills through the existing AIO MCP skill registry. Each skill is retrieved individually with `search_skills` and `load_skill`, so an agent only loads guidance relevant to the task at hand.

Skills combine:
- Practical criteria for when a principle applies and when it does not.
- Common TypeScript and JavaScript mistakes and anti-patterns.
- TypeScript examples appropriate for the project's tsconfig and runtime.
- A workflow for investigating existing code and validating the result.
- Recommended Code Intelligence capabilities for gathering facts before editing.

## Available skills

| Skill ID | Focus |
|---|---|
| `typescript-engineering` | Entry playbook and task routing across TypeScript skills |
| `typescript-solid` | SRP, OCP, LSP, ISP, DIP with practical TypeScript applications |
| `typescript-dry` | Genuine duplication vs coincidental similarity, abstraction trade-offs |
| `typescript-kiss` | Readable control flow, simpler abstractions, avoiding overengineering |
| `typescript-yagni` | Avoiding speculative features, generics and unnecessary extensibility |
| `typescript-architecture` | Separation of concerns, layering, Clean/Hexagonal trade-offs, boundaries, dependency direction |
| `typescript-project-structure` | Packages, workspaces, folders, exports, shared modules, tests |
| `typescript-api-design` | Minimal public APIs, unions, options objects, async contracts, versioning |
| `typescript-language-and-types` | Strictness, unions/narrowing, generics, type-only imports, erasable syntax |
| `typescript-collections-and-iterators` | Collection selection, Map/Set/records, iterators and generators |
| `typescript-errors-and-resources` | Unknown errors, meaningful error types, cleanup and cancellation |
| `typescript-async` | Async all the way, Promise composition, AbortSignal, floating promises |
| `typescript-concurrency` | Event loop, interleaving races, queues, workers, safe coordination |
| `typescript-modules-and-dependencies` | ESM/CJS, moduleResolution, package exports, DI and dependency hygiene |
| `typescript-testing` | Unit/integration/e2e testing, isolation, fakes/mocks, async and type tests |
| `typescript-performance` | Hot path identification, profiling, measured optimisation, compile-time cost |
| `typescript-memory-management` | GC awareness, leaks, closures, listeners, WeakMap, buffers and streaming |
| `typescript-static-analysis` | Compiler errors, strict flags, typescript-eslint, formatting, suppressions |
| `typescript-code-quality` | Code smells and complexity indicators as investigation prompts |
| `typescript-security` | Trust boundaries, validation, injection/XSS, prototype pollution, secrets, dependencies |
| `typescript-build-and-ci` | Type checks, builds, packaging, workspaces, quality gates and CI hygiene |
| `typescript-technical-debt` | Prioritisation, incremental refactoring, JS-to-TS migration and compatibility |

## Discover and load a skill

Search by task wording, category, file type or capability through MCP:

```json
{
  "name": "search_skills",
  "arguments": {
    "query": "refactor class with multiple responsibilities solid",
    "file_type": ".ts",
    "limit": 5
  }
}
```

Load one skill to receive its full instructions and metadata:

```json
{
  "name": "load_skill",
  "arguments": { "skill_id": "typescript-solid" }
}
```

Task awareness also works through `prepare_task`, which ranks relevant skills alongside capabilities from the task description:

```json
{
  "name": "prepare_task",
  "arguments": {
    "description": "Investigate slow TypeScript function and allocations",
    "context": "Hot path in computeResult"
  }
}
```

## Task routing examples

| Task | Relevant skills |
|---|---|
| Refactor a class | `typescript-solid`, `typescript-kiss`, `typescript-dry`, `typescript-code-quality` |
| Investigate slow execution | `typescript-performance`, `typescript-memory-management`, `typescript-collections-and-iterators` |
| Fix type or lint errors | `typescript-static-analysis`, `typescript-language-and-types` |
| Add unit tests | `typescript-testing`, `typescript-errors-and-resources` |
| Improve async code | `typescript-async`, `typescript-concurrency` |
| Review security | `typescript-security`, `typescript-errors-and-resources` |
| Prepare a release | `typescript-build-and-ci`, `typescript-static-analysis`, `typescript-technical-debt` |
| Review architecture/project layout | `typescript-architecture`, `typescript-project-structure`, `typescript-api-design` |

These mappings are guidance, not rigid rules. Use `search_skills` or `prepare_task` when the task spans several disciplines.

## Skills paired with TypeScript tooling

The skills use the TypeScript plugin's own capabilities in addition to generic Code Intelligence:

- `codeintelligence.typescript.project.inspect` — package.json, tsconfig.json, scripts, dependencies, workspaces, test frameworks, ESLint/Prettier config and lockfiles.
- `codeintelligence.typescript.diagnostics` — structured TypeScript compiler diagnostics from `tsc --noEmit`.
- `codeintelligence.symbol.context` — declaration, enclosing containers, sibling members and cross-file references for a specific symbol.

All skills are trusted when the plugin is installed with `--trust` and are served through the standard AIO MCP skill registry.
