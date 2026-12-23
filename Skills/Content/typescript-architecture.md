# TypeScript Software Architecture

Architecture in TypeScript should make dependency direction and ownership visible without burying a small project in ceremony. Start from structural facts, then apply only the boundaries the problem warrants.

## Establish the current shape

Inspect the workspace before recommending patterns:
- Which packages or modules exist, and what do they import?
- Where are the composition roots (HTTP handlers, CLI entry points, workers, queue consumers)?
- Which code performs I/O, validation, persistence and domain rules?
- Are there circular imports or deep relative paths that reveal missing boundaries?
- What does `tsconfig`/package `exports` allow consumers to import?

Use `codeintelligence.typescript.project.inspect` for packages, workspaces and compiler configuration, and symbol/context capabilities to inspect dependency chains.

## Choose boundaries by change and ownership

Good boundaries align with things that change together or are owned by different teams. Common useful boundaries:
- **Domain rules**: pure functions and types with no framework or I/O imports.
- **Application use cases**: orchestration that depends on domain and abstract ports.
- **Adapters**: HTTP controllers, database repositories, message consumers, external API clients.
- **Entry points**: wiring and configuration that construct concrete adapters.

Layers should depend inward: adapters import application/domain, domain imports neither. Enforce direction with package boundaries, lint rules or architecture tests rather than convention alone.

## Clean Architecture and Hexagonal trade-offs

Ports and adapters help when:
- Multiple delivery mechanisms share the same use cases.
- External services are unreliable or need test doubles.
- The domain is complex enough to justify isolating it from frameworks.

Avoid full Clean Architecture for a small service with a handful of endpoints. A single well-organised package with clear module boundaries may be simpler and equally safe. Do not create interfaces for every repository method unless multiple implementations or testing needs justify them.

## Module design in TypeScript

- Prefer named exports over default exports for refactor discoverability and consistent import names.
- Avoid barrel `index.ts` files that re-export everything; they create accidental coupling and can slow builds/type checking. Re-export only the public surface.
- Use `import type` for type-only imports to keep runtime dependency graphs explicit and compatible with `verbatimModuleSyntax`.
- Avoid circular imports; move shared contracts to a lower-level module or invert dependency with an interface.

## Async and runtime boundaries

TypeScript's types disappear at runtime. Treat data from HTTP, JSON, environment variables, queues and databases as `unknown` until validated. Architecture should place validation and mapping at the boundary, not scattered through domain code.

## Common mistakes

- A `shared` or `utils` package that every package imports, becoming a dumping ground.
- Domain modules importing Express, Prisma or React types directly.
- Interfaces mirroring every class without a real boundary.
- Package restructuring without migrating tests and CI paths.

## Validation

- Documented dependency direction matches actual imports; no cycles remain.
- Domain logic can be tested without starting servers or databases.
- Package exports expose only the intended surface; build and tests pass for all packages.
- The chosen architecture is proportionate to project size, team and change frequency.
