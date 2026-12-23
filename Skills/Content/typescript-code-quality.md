# TypeScript Code Quality & Maintainability

Code smells and complexity indicators are prompts to investigate, not automatic refactor orders. Prioritise changes that improve comprehension or reduce real risk.

## Investigate these signals

- **Large files/classes/functions**: many responsibilities or hundreds of lines make change risky; check whether responsibilities can be separated along real seams.
- **Deep nesting and high cyclomatic complexity**: hard-to-follow branches; prefer early returns, guard clauses and named helpers.
- **Long parameter lists**: especially booleans and optional flags; consider an options object or smaller functions with clear intent.
- **Many dependencies/injected services**: a constructor taking ten dependencies may indicate a god object splitting needed.
- **Primitive obsession and stringly-typed code**: statuses and kinds as arbitrary strings; consider literal unions/const objects.
- **Feature envy**: functions that mostly read data from another object/module may belong nearer that data.
- **Tight coupling and unstable dependencies**: modules that change together or import deeply across boundaries.
- **Dead code and unused exports**: hard to keep correct; remove when confirmed unused.
- **Inconsistent error/async conventions**: mixed patterns make behaviour unpredictable.

## Measure with judgement

Complexity metrics can help find outliers but do not encode domain difficulty. A long cohesive parser switch or a data table may be clearer than many tiny dynamic helpers. Look for code that is both complex and frequently changed or defect-prone.

Use code intelligence (`symbol.search`, `symbol.read`, `symbol.context`) to inspect declarations, enclosing containers, siblings and references before deciding to split or move code.

## Refactoring priorities

1. **Safety and correctness**: error handling, race conditions, security, type safety.
2. **High-churn pain points**: code changed often or repeatedly causing bugs.
3. **Comprehension**: confusing control flow, unclear names, hidden coupling.
4. **Cosmetic consistency**: naming and style, only when not disrupting focused changes.

Keep refactors behaviour-preserving and covered by tests. Avoid giant formatting/rename commits mixed with behaviour changes.

## Naming and readability

- Names should express intent and domain meaning: `remainingAttempts` over `n`, `isExpired` over `flag`.
- Avoid abbreviations unless conventional in the domain.
- Functions should do what their name says without surprising side effects.
- Keep comments for rationale, invariants and non-obvious trade-offs; avoid narrating code.

## Type-driven design for quality

Use unions, branded types and interfaces to make invalid states hard to represent. Remove impossible optional combinations, avoid `any` leaks and keep public types precise. Good types often eliminate defensive checks and complex runtime branches.

## Common mistakes

- Refactoring everything at once instead of incremental verified steps.
- Splitting functions mechanically into many one-line helpers that obscure flow.
- Extracting a shared abstraction from two coincidentally similar functions.
- Keeping dead code because it might be useful someday; version control keeps history.
- Chasing coverage or complexity numbers without considering real risk.

## Validation

- Behaviour is covered by tests before and after a refactor.
- Type check and lint pass; no new suppressions or broad casts.
- The refactor reduces measured comprehension or defect risk without adding needless indirection.
- Unused code is only removed after references are checked across the workspace.
