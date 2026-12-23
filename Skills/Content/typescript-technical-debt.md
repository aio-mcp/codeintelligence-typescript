# TypeScript Technical Debt & Refactoring Strategy

Technical debt is a trade-off, not a moral failure. Distinguish deliberate, documented shortcuts from accidental complexity, and pay debt down where it causes risk or slows real work.

## Make debt visible and prioritised

Avoid a vague "clean up later" backlog. For each item record:
- Where it is and what makes it risky or costly.
- Impact on correctness, security, performance or delivery speed.
- Blast radius and test coverage.
- A small next step that improves the situation.

Prioritise by risk and change frequency, not by code aesthetics. A messy module nobody touches is lower priority than a fragile payment path changing weekly.

## Incremental refactoring

1. Establish a safety net: characterisation or regression tests around current behaviour, plus type checks.
2. Make the smallest behaviour-preserving change.
3. Run type check, tests and lint after each step.
4. Keep compatibility where external consumers or sibling packages depend on existing exports.
5. Remove obsolete code paths only after references are confirmed gone.

Use code intelligence (`symbol.search`, `symbol.read`, `symbol.context`) to inspect declarations and references before moving or renaming. Avoid giant rewrite branches that diverge from ongoing work.

## Modernising JavaScript to TypeScript

A practical migration path:
- Enable TypeScript incrementally (`allowJs`, `checkJs` optionally) and convert leaf modules with clear data shapes first.
- Add types at module boundaries before internal details; avoid replacing `any` with just-as-broad casts.
- Introduce `strict` checks module-by-module where full-project strict is too noisy, or fix errors by area with scoped configs, then tighten globally.
- Keep runtime behaviour unchanged while converting; add tests for untested modules before refactoring.

## Handling legacy `any` and suppressions

Track broad `any`, `@ts-ignore` and `eslint-disable` usages as debt. Replace them gradually with `unknown` plus validation, precise interfaces or focused type guards. When a suppression must remain temporarily, include a reason and a trigger to revisit it.

## Deprecating APIs safely

- Mark deprecated exports with `@deprecated` JSDoc and migration guidance.
- Keep compatibility layers until documented removal window passes.
- Prefer additive new APIs/overloads before removing old signatures.
- Update docs, examples and tests together with deprecation.
- For published packages, follow semantic versioning; breaking changes belong in a major release.

## Documentation of intentional compromises

Document non-obvious workarounds with context: the constraint that forced the choice, the risk accepted, and conditions for revisiting. Do not leave misleading comments claiming code does something it does not. Link to issues for deferred work when the team uses them.

## Common mistakes

- Large rewrites that break behaviour and stall feature work.
- Refactoring without tests and relying on types alone for runtime correctness.
- Blindly deleting "unused" public exports without checking consumers.
- Adding new features while migrating everything at once.
- Chasing metrics or style debt instead of risk and comprehension.

## Validation

- Each incremental change keeps type checks and tests green.
- Behaviour compatibility is verified for public/exported contracts.
- Debt items have clear scope, risk and next action; suppressions are reduced or documented.
- Migration steps are reproducible and leave CI/build scripts working.
