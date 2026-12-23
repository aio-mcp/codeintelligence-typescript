# TypeScript Testing Strategy

Tests protect behaviour and make refactoring and type changes safe. Choose the test level that gives confidence with the least brittleness.

## Match the project's test stack

Inspect `package.json` scripts and dependencies first. Common runners include Vitest, Jest, `node:test`, Mocha and Playwright/Cypress for end-to-end tests. Use the existing runner and assertion style rather than introducing another framework unless there is a clear gap.

Unit tests should be fast and deterministic. Integration tests cover boundaries such as HTTP handlers with a test server, database repositories against a test database/container, or file-system adapters in temporary directories. End-to-end tests cover critical user journeys without duplicating every unit case.

## Test behaviour, not implementation

Name tests by observable behaviour and expected outcome:

```ts
describe("calculateDiscount", () => {
  it("returns 0 for orders below the threshold", () => {
    expect(calculateDiscount({ total: 50, tier: "standard" })).toBe(0);
  });

  it("applies the VIP rate only to the discounted subtotal", () => {
    expect(calculateDiscount({ total: 300, tier: "vip" })).toBeCloseTo(45);
  });
});
```

Avoid asserting private call sequences or snapshots of huge objects. If a test breaks on every harmless refactor, it is coupled to implementation details.

## Prefer clear fakes for boundaries

Use real pure functions and lightweight in-memory fakes where clear. Mocking frameworks are useful for verifying external calls or simulating errors, but excessive module mocking can hide integration bugs. Design dependencies so they can be injected without module-level mocking where possible.

For HTTP and time, inject interfaces or use established test utilities (`fetch` mocking, fake timers with the runner's support). Restore all mocks, timers and globals in `afterEach` to prevent cross-test leakage.

## Async and error testing

- Always await promises returned by tests or actions; avoid arbitrary sleeps.
- Use fake timers deliberately; flush microtasks/timers using the runner's APIs.
- Test rejection paths with `await expect(fn()).rejects.toThrow(...)` or runner equivalents.
- Test cancellation with `AbortController` and assert both the cancellation result and cleanup.
- Cover boundaries: empty inputs, missing optional fields, malformed external data, large or duplicate collections, and error translation.

## Type-level tests

For exported generic helpers and public types, add type tests using `tsd`, `expect-type` or compiler-checked test files (for example `// @ts-expect-error` assertions with a type-check script). Keep type tests focused on public contracts; they should fail when an unintended signature change occurs.

## Isolation and determinism

Tests must not depend on execution order or shared mutable state. Use unique temporary directories and clean them in `afterEach`/`afterAll`. Avoid real network calls in unit tests; stub or use local test servers. Seed random generators where tests depend on randomness. Run tests with the same timezone/locale assumptions or make them explicit.

## Coverage and confidence

Coverage can reveal untested areas but is not a goal by itself. Prioritise tests around business rules, security boundaries, data parsing, concurrency behaviour and regressions. Every bug fix should add a regression test that fails before the fix.

## Validation

- The project's test script passes locally and in CI with no flaky retries hiding failures.
- New behaviour has success, boundary and error tests.
- Tests leave no open handles, pending timers or leaked globals.
- Public type changes are covered by type tests or compile-time assertions.
