# TypeScript Project Structure & Organisation

Organise TypeScript code for navigation, ownership and clear dependency boundaries. Let the size of the project decide how much structure is justified.

## Small projects

A single package with a compact, purposeful layout is usually best:

```text
src/
  domain/          # pure types and rules
  services/        # orchestration and I/O adapters
  http/            # transport handlers and validation
  index.ts         # deliberate public entry point
tests/
tsconfig.json
package.json
```

Avoid deep folder hierarchies and a layer per file for projects with only a few modules. Prefer feature folders when features are cohesive and owned independently.

## Growing projects

Consider feature-oriented folders when a codebase has several distinct capabilities:

```text
src/
  orders/
    order.ts
    order-service.ts
    order-repository.ts
    order-routes.ts
  billing/
  shared/
```

Feature folders keep related code discoverable and reduce cross-feature imports. Shared modules should contain only genuinely reusable primitives.

## Workspaces and monorepos

Use workspaces (`pnpm-workspace.yaml`, npm/yarn workspaces) when packages need independent versioning, deployment, or enforcement of dependency boundaries. Typical split:

- `packages/core` — domain types and pure logic
- `packages/api` — application service and HTTP entry point
- `packages/ui` — frontend components (if applicable)
- `tests/` or package-local tests

Keep package count modest. Splitting too early multiplies configuration, build scripts and cross-package type wiring. Inspect with `codeintelligence.typescript.project.inspect` before moving packages to see workspaces, tsconfigs and scripts.

## tsconfig organisation

- Extend a shared base config (`tsconfig.base.json`) for consistent strictness and target settings.
- Give each package its own `tsconfig.json` with accurate `include`/`exclude` and `references` when using project references.
- Keep compiler options aligned with the actual runtime (browser, Node version, bundler).
- Avoid broad path aliases that hide fragile cross-package imports; prefer workspace package names.

## Exports and internal boundaries

For published libraries, use `package.json` `exports` to expose only intended entry points. Do not rely solely on file paths to hide internals if the package is consumed directly.

Inside applications, avoid barrel files that re-export an entire folder. Prefer direct imports from the owning module so dependencies are visible and deleting a module does not accidentally break unrelated imports.

## Tests and fixtures

- Co-locate unit tests (`order.test.ts`) or keep a clear `tests/` mirror; be consistent with the existing project.
- Keep integration test fixtures near the boundary they exercise.
- Do not place production helpers in test folders or test factories in production paths unless genuinely shared.

## Naming and file conventions

Match existing project conventions. Common clear defaults:
- `kebab-case.ts` for files, `PascalCase` for classes/components and types, `camelCase` for functions and variables.
- One primary concept per module; avoid vague names such as `helpers.ts`, `misc.ts` or `index.ts` beyond entry points.
- Keep test file names aligned with the module under test.

## Validation

- New files live where similar code already lives unless there is a clear ownership reason.
- Imports respect the intended dependency direction; no accidental cycles are introduced.
- `tsc --noEmit`, tests and package build scripts pass after moves.
- Public package exports and tsconfig includes/excludes remain accurate.
