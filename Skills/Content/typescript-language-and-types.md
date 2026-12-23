# Modern TypeScript Language & Type Design

Use TypeScript's type system deliberately. Good types make invalid states unrepresentable and document intent; clever types that slow compilation or confuse readers are a cost.

## Check the project configuration first

Before using newer syntax or stricter flags, inspect `tsconfig.json` and `package.json`:
- `target` and `lib` determine available runtime APIs and emitted syntax.
- `module` and `moduleResolution` determine import style and package resolution.
- `strict` enables a family of checks; also check `noUncheckedIndexedAccess`, `exactOptionalPropertyTypes`, `noImplicitOverride`, `verbatimModuleSyntax` and `isolatedModules`.
- `erasableSyntaxOnly` (when enabled) restricts constructs such as enums, parameter properties and namespaces that require transformation.

Use `codeintelligence.typescript.project.inspect` to read these settings before recommending language features.

## Prefer precise unions and narrowing

Model states explicitly instead of adding optional flags:

```ts
type PaymentState =
  | { status: "pending" }
  | { status: "paid"; paidAt: Date; receiptId: string }
  | { status: "failed"; reason: string };

function describe(payment: PaymentState): string {
  switch (payment.status) {
    case "pending": return "Awaiting payment";
    case "paid": return `Paid with receipt ${payment.receiptId}`;
    case "failed": return `Failed: ${payment.reason}`;
  }
}
```

Use exhaustive `never` checks when adding variants should fail compilation. Avoid type assertions (`as`) that bypass narrowing; use type guards and validation.

## unknown, any and validation

Use `unknown` for data from external sources (JSON, network, environment, files) and validate or narrow it. Reserve `any` for gradual migration or integration escapes, isolated at the boundary with a clear comment. Avoid non-null assertion `!` unless an invariant is proven immediately nearby; prefer checks or defaults.

## Interfaces vs type aliases vs classes

- Use `interface` for object contracts that may be extended or implemented, especially public APIs.
- Use `type` for unions, intersections, tuples, function types and mapped/utility compositions.
- Use `class` when you need runtime instances, encapsulation of mutable state, or lifecycle behaviour.
- Do not model plain data with classes if a typed object or union is enough; plain objects are easier to serialize and compare.

## Generics and constraints

Use generics when a relationship between input and output types matters, not to avoid writing two small concrete functions. Constrain generics to express requirements and preserve inference.

```ts
function pick<T, K extends keyof T>(obj: T, keys: readonly K[]): Pick<T, K> {
  const result = {} as Pick<T, K>;
  for (const key of keys) result[key] = obj[key];
  return result;
}
```

Prefer `unknown` with validation over generic `T` unconstrained when accepting arbitrary input. Avoid deeply nested conditional types; provide named aliases and test edge cases with type tests.

## Utility types and readonly

Built-in utilities (`Partial`, `Pick`, `Omit`, `Record`, `Readonly`, `ReturnType`, `Parameters`, `Awaited`) cover most transformations. Use them with intent:
- `Omit` on a public interface couples consumers to every existing property; define an explicit public type when the omitted set may grow.
- `readonly T[]` and `Readonly<T>` communicate non-mutation on input contracts.
- With `noUncheckedIndexedAccess`, indexing returns `T | undefined`; handle missing keys explicitly.

## Enums, namespaces and decorators

Prefer union literal types and `as const` objects over numeric enums unless the project already uses enums or needs runtime reverse mapping. String `const` objects often produce simpler emitted code and better narrowing.

Use namespaces sparingly for declaration merging or ambient types; ES modules are the default organisation. Decorators require supported compiler settings and framework conventions; use only when the framework relies on them.

## Type-only imports and isolated modules

Use `import type` for type-only imports to avoid runtime imports and improve compatibility with `verbatimModuleSyntax` and bundlers. Re-export types with `export type`.

## Common mistakes

- `any` spreading through public APIs and silencing real errors.
- Using `as SomeType` on unvalidated JSON instead of parsing.
- Enums that break type-only or erasable syntax constraints.
- Overloaded generics whose error messages become unreadable.
- Ignoring strictness flags and adding `@ts-ignore` instead of fixing types.

## Validation

- `tsc --noEmit` passes under the project's strictness flags with no new suppressions.
- Tests cover invalid inputs, discriminated union variants and optional/nullable paths.
- Type helpers have focused type tests if they are exported.
- Chosen syntax works for all configured targets and module formats.
