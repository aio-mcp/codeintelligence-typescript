# TypeScript Public API Design

A public API is a contract you must support. In TypeScript that includes runtime behaviour, emitted type declarations and package entry points. Keep it minimal, explicit and hard to misuse.

## Minimal exported surface

Export only what consumers need. Everything exported from a module or package becomes compatibility burden. Use non-exported helpers inside the module; for packages, use `package.json` `exports` and deliberate entry files rather than exposing every source file.

Avoid accidental public types from internal frameworks: if a public function signature references an internal type, consumers become coupled to it. Define public interfaces deliberately.

## Make invalid states hard to represent

Prefer discriminated unions and literal types over loosely related booleans and optional fields.

```ts
// Hard to misuse:
export type RetryPolicy =
  | { kind: "none" }
  | { kind: "fixed"; delayMs: number; maxAttempts: number }
  | { kind: "exponential"; baseDelayMs: number; maxAttempts: number };

// Easier to misuse:
export interface RetryOptions {
  enabled?: boolean;
  exponential?: boolean;
  delayMs?: number;
  attempts?: number;
}
```

Use branded types or validated constructors when identifiers of the same primitive type are easy to confuse.

## Parameter and options design

Avoid long positional parameter lists and multiple boolean flags. Use:
1. Simple functions for one or two obvious inputs.
2. An options object with required fields for richer configuration.
3. Named overloads when different input shapes genuinely need different return types.

```ts
export interface FetchJsonOptions {
  signal?: AbortSignal;
  headers?: HeadersInit;
  timeoutMs?: number;
}

export async function fetchJson<T>(url: string, options: FetchJsonOptions = {}): Promise<T> { /* ... */ }
```

Document whether callback functions are called once or multiple times and what errors they may receive.

## Types and declarations

- Avoid `any` in public signatures; use `unknown` for unvalidated input and narrow or validate inside.
- Be explicit about nullable/optional semantics. `exactOptionalPropertyTypes` distinguishes `prop?: T` from `prop?: T | undefined`; make the intended contract clear.
- Prefer `readonly` arrays and properties on data contracts when mutation is not part of the contract.
- Avoid exporting complex conditional types unless consumers need them; provide friendly named aliases.
- Check emitted `.d.ts` output if the package publishes types.

## Async, cancellation and errors

Async public functions should accept `signal?: AbortSignal` where cancellation is meaningful, return clear Promise types and document error behaviour. Do not leak internal error objects with sensitive details; expose typed error classes or result unions when callers need to branch on failures.

Be cautious with `throw` in constructors or getters; prefer validation factories or explicit result types for expected invalid input.

## Versioning and compatibility

Additive changes are safest. Changing parameter types, return types, narrowing optionality, removing exports, or changing runtime error behaviour can break consumers. For published packages:
- Follow semantic versioning for the package and its exported API.
- Deprecate with `@deprecated` JSDoc and migration guidance before removing.
- Add new functions or overloads rather than mutating old ones.
- Verify declaration output and consumer builds for major changes.

## Documentation and tests

Write TSDoc/JSDoc for exported symbols: purpose, units, error conditions, cancellation behaviour and examples. Test public API usage from a consumer perspective, including invalid input, nullable boundaries, cancellation and error paths. Type tests (with `tsd`, `expect-type` or compiler assertions) are useful for tricky generic signatures.

## Validation

- Export list is minimal and every exported symbol has a clear owner.
- Public types reject invalid shapes at compile time and validate runtime input.
- Async APIs propagate cancellation and document error behaviour.
- Emitted declarations build cleanly and compatibility changes follow versioning policy.
