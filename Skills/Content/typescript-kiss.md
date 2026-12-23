# KISS in TypeScript

Keep TypeScript code simple enough that its behaviour is obvious at the point of change. Complexity is justified only when it solves a real problem that simpler code cannot handle safely.

## Prefer straightforward control flow

Use early returns, named intermediate values and explicit conditions. Deeply nested ternaries, optional chaining chains and callback pyramids hide branches.

```ts
// Harder to follow:
const label = order.customer?.type === "vip" ? (order.total > 100 ? "priority" : "standard") : "standard";

// Clearer:
function shippingLabel(order: Order): string {
  if (order.customer?.type !== "vip") return "standard";
  return order.total > 100 ? "priority" : "standard";
}
```

Do not compress multiple behaviours into a single expression just to save lines.

## Remove needless indirection

Every wrapper, factory and abstraction layer should hide variability or enforce an invariant. If a function simply forwards all arguments to another function, if a class has one method that returns a constant, or if a generic adds no type safety, delete the layer.

Be careful with frameworks and public APIs where indirection is required for dependency injection, testing or compatibility.

## Prefer data over control logic

Represent states with unions and literal values instead of multiple booleans.

```ts
// Instead of isLoading / isError / isSuccess flags that can contradict each other:
type LoadState<T> =
  | { status: "loading" }
  | { status: "error"; error: Error }
  | { status: "success"; value: T };
```

A discriminated union makes impossible combinations unrepresentable and simplifies rendering logic.

## Simplify type signatures

Complex conditional types, mapped types and overload sets often look clever but are hard to debug and slow to type-check. Prefer a readable union, a small generic helper, or a couple of explicit overloads. If you need `// @ts-expect-error` to test your own type helper, consider a simpler design.

## Avoid over-abstracting async and error handling

- Await sequential steps plainly instead of chaining `.then`.
- Use `try/finally` or explicit cleanup instead of custom resource state machines when a scope is enough.
- Return early for invalid input instead of nesting the success path.

## Common mistakes

- Wrapping every function in a class or object namespace without state.
- Building a generic event bus for two known events.
- Using `any` or unsafe casts to hide a type complexity you created yourself.
- Introducing configuration layers for values that are fixed requirements.

## Validation

- A new reader can explain the function's behaviour without tracing helper layers.
- Tests confirm behaviour is unchanged after simplification.
- `tsc --noEmit` and lint pass with no new suppressions.
- Required invariants, validation and cancellation boundaries still hold.
