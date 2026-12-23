# Async/Await in TypeScript

Asynchronous TypeScript should be explicit, cancellable and free of unhandled rejections. Await and Promises are powerful, but composition and error handling need deliberate choices.

## Async all the way

Mark functions that perform asynchronous work as `async` and return typed `Promise<T>`. Do not mix callbacks and Promises inconsistently; wrap callback APIs with `node:util.promisify` or a small typed wrapper.

Avoid blocking synchronous operations in async code paths when the runtime is Node.js (for example `fs.readFileSync`, CPU-heavy loops, synchronous crypto in request handling), because they stall the event loop.

## Handle every promise

Never leave a Promise unobserved:
- `await` it, return it, or pass it to `Promise.all`/`allSettled`.
- Use `void somePromise` only when fire-and-forget is deliberate and the promise has its own `.catch` or cannot reject.
- Do not pass async functions to APIs expecting synchronous callbacks (for example `Array.prototype.forEach(async ...)`); the resulting promises are not awaited.

```ts
// Wrong: errors become unhandled rejections and the loop finishes early.
items.forEach(async item => { await process(item); });

// Correct: sequential or bounded concurrency.
for (const item of items) {
  await process(item);
}
```

## Choosing concurrency composition

- `await a(); await b();` — sequential when B depends on A or ordering matters.
- `await Promise.all([a(), b()])` — parallel when both must succeed and fail fast is acceptable.
- `const results = await Promise.allSettled([a(), b()]);` — parallel when all outcomes should be inspected independently.
- For large batches, limit concurrency to avoid exhausting sockets, memory or rate limits; use a small worker pool implementation.

Remember `Promise.all` rejects on the first rejection but other operations continue running; ensure they are cancellable or observed so they do not leak or throw later.

## Cancellation with AbortSignal

Accept `signal?: AbortSignal` for cancellable operations. Pass it to `fetch`, timers (`AbortSignal.timeout`) and Node APIs that support it. For custom long-running work, check `signal.aborted` and clean up abort listeners in `finally`.

```ts
export async function fetchJson<T>(url: string, signal?: AbortSignal): Promise<T> {
  const response = await fetch(url, { signal });
  if (!response.ok) throw new Error(`HTTP ${response.status}`);
  return (await response.json()) as T;
}
```

## Error handling around awaits

`try/catch` around an `await` catches both synchronous throws and promise rejections within that block. Keep try blocks narrow so you do not catch unrelated errors. If using Promise chains, always return the chain or await it, and add a rejection handler.

## Avoid sync-over-async and deadlocks

Do not block waiting on a Promise (there is no synchronous wait in standard JavaScript; libraries that provide one can deadlock). Do not call `await` inside blocking loops without yielding or batching if fairness matters.

## Timers and testability

Prefer injectable clock/timer abstractions for logic that depends on time, or use test framework fake timers. Always clear timers in `finally` or cleanup functions to avoid keeping Node processes alive or leaking in browsers.

## Common mistakes

- Floating promises in event handlers and scheduled tasks.
- Sequential awaits where independent operations could run in parallel (or the reverse).
- Ignoring `AbortSignal` on requests, causing work to continue after client disconnect/timeout.
- Overusing `Promise.race` without cancelling losing operations.
- Assuming `async` functions execute on a separate thread.

## Validation

- No unhandled promise rejections in tests or runtime logs.
- Cancellation and timeout paths are tested.
- Concurrency and ordering semantics are explicit in code and tests.
- Lint rules such as `no-floating-promises` and `no-misused-promises` pass if configured.
