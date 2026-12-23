# TypeScript Build, Packaging, CI & Quality Gates

A reliable TypeScript pipeline runs deterministic checks in a clear order and fails on actionable problems. Respect the repository's existing tooling instead of adding redundant gates.

## Inspect the project first

Use `codeintelligence.typescript.project.inspect` and read `package.json` scripts, workspace config, tsconfig files, lockfile and CI workflow:
- Which package manager and lockfile are used?
- What Node versions are supported (`engines`, CI matrix)?
- Does the build use `tsc` emit, a bundler, or both?
- Are there separate `tsconfig.json`, `tsconfig.build.json` and test configs?
- Which scripts already run type checks, tests, lint and format?

## Typical verification order

A practical sequence for CI and local verification:
1. **Install deterministically**: `npm ci`, `pnpm install --frozen-lockfile` or `yarn install --immutable` according to the project.
2. **Type check**: `tsc --noEmit` or the project's `typecheck` script. Use `codeintelligence.typescript.diagnostics` for structured compiler errors.
3. **Lint and format check**: run configured ESLint/Biome/Prettier checks without rewriting files in CI.
4. **Unit/integration tests**: run with the configured runner; upload coverage only if the project uses it.
5. **Build**: compile declarations/bundles for libraries and packages, verifying `package.json` `exports` and emitted files.
6. **Packaging smoke test** (for libraries): `npm pack`/`pnpm pack`, install into a temporary consumer or verify exported type declarations resolve.

Use `--frozen-lockfile`/`ci` so CI fails when lockfile and manifest drift. Cache package-manager stores carefully keyed by lockfile hash; do not cache `node_modules` blindly across OS/Node versions.

## tsconfig for builds

- Use separate configs when needed: a base config, a build config with `outDir`/`declaration` enabled and excludes for tests, and test config if the test runner requires it.
- Ensure `rootDir`, `outDir` and `include` produce the expected package layout used by `exports` and `types`.
- Enable `declaration` and `declarationMap` for published libraries as appropriate.
- Avoid emitting build outputs into source folders; keep generated directories ignored in version control and type-check excludes.

## Monorepos and workspaces

Build shared packages before dependents, either through the package manager's workspace tooling or a task runner already present (Turborepo, Nx, pnpm recursive scripts). Ensure CI runs only affected tasks if the repo supports it, without skipping required checks. Keep package versions and workspace protocols consistent.

## Configuration hygiene

- Commit lockfiles and shared configs; keep `.gitignore` aligned with outputs (`dist`, `coverage`, `.tsbuildinfo`, caches).
- Pin or constrain tool versions via the package manager and `engines` where important.
- Use the same commands locally and in CI; document them in `package.json` scripts.
- Publish with provenance or trusted publishing when supported by the registry and project policy.

## Common mistakes

- CI only runs tests that transpile without type checking, letting type errors ship.
- Formatting checks rewrite files and make CI dirty; use check mode.
- Building packages in arbitrary order in a workspace.
- Missing files in published package because `files`/`exports`/build output mismatch.
- Caching stale build artifacts across config changes.

## Validation

- CI runs install, type check, lint/format check, tests and build for the supported matrix.
- Lockfile matches `package.json`; frozen install passes.
- Built/packed package exposes working entry points and type declarations.
- Local scripts reproduce CI failures with clear, actionable output.
