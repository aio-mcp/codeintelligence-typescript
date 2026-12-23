# TypeScript Static Analysis, Linting & Formatting

Static checks catch defects early and communicate project conventions. Read diagnostics carefully, fix root causes and keep suppressions narrow and justified.

## Compiler diagnostics first

Run the project's type check (`tsc --noEmit` or a script that runs it) and use `codeintelligence.typescript.diagnostics` for structured compiler output including ids such as `TS2322`, `TS2345`, `TS2352` or `TS18048`.

Resolve type errors by understanding the message:
- Narrow nullable/unknown values with guards instead of non-null `!` assertions.
- Fix incorrect generic constraints or return types rather than casting.
- Validate external data with a parser/schema instead of `as MyType`.
- For library type conflicts, fix versions or declaration overrides deliberately.

Use `// @ts-expect-error` only with a comment explaining why the error is expected and when it can be removed; prefer `@ts-expect-error` over `@ts-ignore` because it fails when the error disappears. Avoid file-wide suppressions.

## Strictness flags

New projects should start with `strict: true`. For existing projects, enabling checks incrementally is often practical:
- `noImplicitAny`, `strictNullChecks`, `strictFunctionTypes`, `strictBindCallApply` are core.
- `noUncheckedIndexedAccess` and `exactOptionalPropertyTypes` catch real edge cases but require deliberate typing; assess migration cost and enable if the codebase can adopt them consistently.
- `noImplicitOverride`, `noFallthroughCasesInSwitch`, `noUnusedLocals`/`noUnusedParameters` (if not noisy) improve safety.
- `isolatedModules` / `verbatimModuleSyntax` align with modern bundlers/Node ESM.

Do not silently disable a strict flag to make errors disappear; fix code or document scoped exceptions with owner and follow-up.

## ESLint and typescript-eslint

Use the project's existing config (flat `eslint.config.*` or legacy `.eslintrc*`). Prefer type-aware rules where configured for bugs such as floating promises (`@typescript-eslint/no-floating-promises`), misused promises and unsafe `any` propagation. Avoid rule churn that reformats/rewrites unrelated code.

When suppressing:
- Use `// eslint-disable-next-line rule-name -- reason` narrowly rather than file-level disables.
- Remove unused disables when fixed.
- Never add a broad rule disable merely to get a change through CI.

## Formatting

Match the project's formatter (Prettier, Biome, dprint or ESLint stylistic rules). Format only touched files or follow repository practice; avoid mixing large formatting changes into behaviour changes. Ensure CI format check matches local scripts.

## Common mistakes

- Casting through `as unknown as T` to silence type errors.
- Leaving stale `@ts-ignore`/`eslint-disable` comments that hide future bugs.
- Weakening tsconfig globally when one file is difficult.
- Editing generated files or node_modules declarations as a workaround.
- Adding a second linter/formatter when one already exists.

## Validation

- Project type check and lint commands pass for changed code.
- No new suppressions were added without a specific reason comment.
- Strictness or rule config changes are intentional, reviewed and documented.
- Formatting matches the repository; generated files are handled per project convention.
