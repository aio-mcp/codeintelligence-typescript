# TypeScript Modules, Packaging & Dependencies

Module resolution and package metadata are frequent sources of TypeScript errors and runtime failures. Align compiler settings, `package.json`, build output and runtime environment.

## Align tsconfig with runtime

`module`, `moduleResolution`, `target` and `lib` should match how the code is executed and bundled:
- Node.js ESM projects typically use `"type": "module"` in `package.json`, `module: "NodeNext"` (or bundler equivalent) and explicit file extensions in relative imports where required.
- CommonJS libraries must emit CJS and types compatible with consumers.
- Bundler-based frontends often use `module: "ESNext"` with `moduleResolution: "Bundler"`.
- When publishing an ESM+CJS dual package, verify `exports` conditions, declaration files and default/named interop carefully.

Use `codeintelligence.typescript.project.inspect` to read package type, tsconfig options, dependencies and scripts.

## Package exports and public surface

Use `package.json` `exports` to define supported entry points and types:

```json
{
  "type": "module",
  "exports": {
    ".": {
      "types": "./dist/index.d.ts",
      "import": "./dist/index.js"
    }
  },
  "files": ["dist"]
}
```

Keep entry points intentional; deep imports into `dist/internal` are not a stable API. Ensure emitted declaration paths in `types` actually exist and match the build output. Verify `typesVersions` or conditional exports only if genuinely needed.

## Import hygiene

- Use `import type` for type-only imports, especially with `verbatimModuleSyntax` and `isolatedModules`.
- Avoid circular imports between modules; they can produce `undefined` bindings at runtime and make refactoring brittle.
- Prefer named exports over default exports for consistent discoverability.
- Do not rely on path aliases at runtime unless the runtime/bundler resolves them; map aliases in build/test configs or use actual workspace package names.

## Dependency management

- Declare direct dependencies you import in `package.json`; do not rely on transitive packages being hoisted.
- Distinguish `dependencies`, `devDependencies` and `peerDependencies` deliberately for libraries.
- Keep one package manager and lockfile per workspace; avoid mixing npm/yarn/pnpm lockfiles.
- Audit dependency versions and maintenance; minimise dependency surface for security and supply-chain risk.
- Pin or constrain versions according to project policy; review lockfile changes in pull requests.

## Dependency injection and composition roots

Explicit constructor/function injection makes dependencies testable and module boundaries clear. Wire concrete implementations at composition roots (application entry point, HTTP server bootstrap, worker startup) rather than importing singletons inside domain logic. Do not build a generic DI framework for a small application; simple factory functions are often enough.

## Common mistakes

- `ERR_MODULE_NOT_FOUND` because relative imports omit `.js` in NodeNext ESM output.
- Publishing types that reference source paths or internal files not included in the package.
- Importing dev-only packages in runtime code.
- Relying on global DOM/Node types not present in `tsconfig.lib`/`@types/node`.
- Mixing ESM/CJS in a single package without proper dual-build tooling and tests.

## Validation

- `tsc --noEmit` and the real build command pass with the project's module settings.
- Packed package (`npm pack`/`pnpm pack`) installs and imports cleanly in a consumer test.
- Declaration files resolve for all exported entry points.
- No duplicate lockfiles; dependency imports are declared where used.
