# TypeScript Collections & Iteration

Choose collections based on access pattern, ordering, mutation and key type. Clear straightforward code usually wins unless profiling shows a hot path.

## Choosing a collection

| Need | Preferred structure | Notes |
|---|---|---|
| Ordered sequence, map/filter/reduce | `T[]` / `readonly T[]` | Simple, familiar, fast for iteration and small sizes |
| Frequent membership checks by value | `Set<T>` | O(1) average lookup; preserves insertion order |
| Lookup by key (including non-string keys) | `Map<K, V>` | Better than object for dynamic keys, object keys and frequent inserts/deletes |
| Fixed string-keyed record | `Record<string, V>` or an explicit interface | Nice property access; beware prototype-inherited keys |
| Immutable package output | `readonly T[]`, `ReadonlyMap`, `ReadonlySet` | Signals non-mutation in public contracts |
| Numeric buffers | `Int32Array`, `Uint8Array`, etc. | Use for binary data and numeric performance work |

Use `Map`/`Set` when keys are untrusted or arbitrary strings, or when you iterate/delete often. Plain objects are fine for static configuration shapes but can have prototype key hazards if used as dictionaries.

```ts
const counts = new Map<string, number>();
for (const word of words) {
  counts.set(word, (counts.get(word) ?? 0) + 1);
}
```

## Avoid accidental quadratic work

Repeated `array.includes` or `array.find` inside a loop over a large collection is O(n²). Build a `Set` or `Map` index once:

```ts
// Instead of ids.includes(item.id) for every item:
const allowed = new Set(ids);
const allowedItems = items.filter(item => allowed.has(item.id));
```

For deduplication, `new Set(items)` is concise; if object identity matters, verify whether reference equality is intended. For deduplicating by field, use a `Map` keyed by that field.

## Array transformation clarity

- Use `map`, `filter`, `reduce` for cohesive transformations; use `for...of` when several side effects or early exits make a loop clearer.
- Avoid chaining many array methods in a hot path if it creates multiple intermediate arrays; measure first.
- Remember `sort` mutates in place and sorts lexicographically by default; always provide a comparator for numbers and objects, and copy first (`[...items].sort(...)`) when mutating input is undesirable.
- `splice` and `sort` mutate arrays; prefer immutable helpers (`toSorted`, `toSpliced` where supported) or explicit copies in shared data.

## Records, Objects and prototype safety

When treating an object as a dictionary with external keys, prefer `Object.create(null)`, `Map`, or `Object.hasOwn` checks. Avoid `for...in` without `hasOwn`; use `Object.keys`/`Object.entries` when appropriate.

When `noUncheckedIndexedAccess` is enabled, `record[key]` returns `V | undefined`. Handle the missing-key case explicitly rather than using `!` unless the key is proven to exist.

## Iterators and generators

Generators are useful for lazy sequences and custom traversal:

```ts
function* chunks<T>(items: readonly T[], size: number): Generator<T[]> {
  if (size <= 0) throw new RangeError("size must be positive");
  for (let i = 0; i < items.length; i += size) {
    yield items.slice(i, i + size);
  }
}
```

Prefer generators when consumers may stop early or data is too large to materialize. Remember a generator is single-use; document whether a function returns an iterable that can be consumed repeatedly or a stateful iterator.

## Common mistakes

- Using `for...in` on arrays or objects with inherited keys.
- Expecting `Set`/`Map` to dedupe objects by deep equality.
- Assuming `Array.prototype.sort` is numeric or stable across all edge cases without checking runtime/target.
- Mutating arrays or objects received as inputs.
- Keeping a parallel index array when a `Map` would prevent desynchronisation.

## Validation

- Collection choice matches dominant access pattern and key types.
- Tests cover empty collections, duplicates, missing keys and ordering assumptions.
- Performance changes are backed by measurements on realistic data sizes.
- Mutation boundaries are clear; public inputs are not modified unexpectedly.
