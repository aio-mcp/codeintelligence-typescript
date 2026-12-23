# TypeScript Engineering Playbook

Use this skill as the routing layer for TypeScript work. It tells you how to combine focused skills with code intelligence instead of trying to apply every principle at once.

## What good TypeScript engineering looks like

Professional TypeScript code is:
- **Type-safe at the boundaries**: `strict` compiler options are respected, external data is validated, and `any` is avoided unless deliberately contained.
- **Readable** at the point of change: names express intent, unions model states, and control flow is easy to follow.
- **Right-sized**: abstractions exist because a real variation or boundary exists, not because a pattern is fashionable.
- **Verifiable**: behaviour is protected by deterministic tests, and type checking is part of the normal feedback loop.
- **Measured** when performance matters; optimisation is justified by profiles or benchmarks.

## Task routing

| Task | Load these skills |
|---|---|
| Refactor a class or function | `typescript-solid`, `typescript-kiss`, `typescript-dry`, `typescript-yagni`, `typescript-code-quality` |
| Review architecture or workspace layout | `typescript-architecture`, `typescript-project-structure`, `typescript-api-design`, `typescript-modules-and-dependencies` |
| Fix type or lint diagnostics | `typescript-static-analysis`, `typescript-language-and-types` |
| Add or improve tests | `typescript-testing`, `typescript-code-quality` |
| Async, event loop or race problem | `typescript-async`, `typescript-concurrency` |
| Slow execution or memory problem | `typescript-performance`, `typescript-memory-management`, `typescript-collections-and-iterators` |
| Security review | `typescript-security`, `typescript-errors-and-resources` |
| Prepare CI or release | `typescript-build-and-ci`, `typescript-static-analysis`, `typescript-modules-and-dependencies` |
| Legacy JavaScript/TypeScript change | `typescript-technical-debt`, `typescript-testing` |

Load only the skills that fit the task. When a task spans disciplines, load the smallest useful set and resolve conflicts using the project's actual constraints.

## Workflow for a TypeScript change

1. **Establish context** with code intelligence: search symbols relevant to the task, read the target implementation, and use `codeintelligence.typescript.project.inspect` to check tsconfig strictness, module settings, scripts and test runner.
2. **Find the bounded change**: identify the smallest behaviour-preserving refactor or implementation step.
3. **Protect behaviour**: add or run focused tests before risky refactors.
4. **Apply the change** with targeted edits where possible, keeping exported APIs deliberate.
5. **Verify**: run the repository's type check, tests and lint/format commands, and use `codeintelligence.typescript.diagnostics` for structured compiler output.
6. **Explain trade-offs** briefly: what changed, why, and what was intentionally not changed.

## Conflict resolution between principles

Principles are lenses, not laws:
- **DRY vs KISS**: if extracting a generic helper makes inference worse and call sites unreadable for two similar functions, prefer clear duplication until the rule truly changes together.
- **SOLID vs YAGNI**: do not introduce an interface for every class. Introduce an abstraction where a real dependency boundary, alternate implementation or testing seam exists.
- **Performance vs readability**: keep clear code unless profiling identifies a hot path. Then optimise locally and document the measured reason.
- **Architecture vs project size**: a small CLI does not need Clean Architecture layers; a long-lived multi-package workspace may need explicit boundaries.

## Validation checklist

- tsconfig target, module and strictness settings are known before using newer syntax.
- `tsc --noEmit` (or the project's type-check script) passes for changed files.
- Relevant tests pass; new behaviour has meaningful tests.
- No unrequested public API or package export breaks.
- No broad `@ts-ignore` or lint suppression was added without justification.
- Performance claims have measurements; security claims consider trust boundaries.
