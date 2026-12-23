# TypeScript Concurrency & the Event Loop

TypeScript concurrency depends on the JavaScript runtime. In browsers and Node.js, most code runs on a single event-loop thread; `await` yields control and other tasks can interleave between awaits. Concurrency bugs therefore often appear as interleaving races rather than data races on threads.

## Understand interleaving points

State read before an `await` can be stale after it. Do not assume operations between two awaits run atomically.

```ts
// Race: two concurrent calls can both see balance >= amount.
async function withdraw(account: Account, amount: number) {
  if (account.balance < amount) throw new Error("Insufficient funds");
  await savePending(account.id, amount); // another call may interleave here
  account.balance -= amount;
  await persist(account);
}
```

Solutions depend on the domain:
- Perform the check-and-update atomically in the database (conditional update/transaction).
- Serialise operations per key with an in-process queue/mutex where only one process exists.
- Use optimistic concurrency (version column) and retry conflicts.

A simple async mutex can protect an in-memory critical section:

```ts
class SerialQueue {
  private tail: Promise<void> = Promise.resolve();
  run<T>(task: () => Promise<T>): Promise<T> {
    const result = this.tail.then(task, task);
    this.tail = result.then(() => undefined, () => undefined);
    return result;
  }
}
```

## Do not block the event loop

Synchronous CPU-heavy work (large JSON parsing, image processing, crypto, tight loops) delays all other requests and timers in Node.js. Options:
- Optimise the algorithm or stream/chunk work.
- Offload to `worker_threads` (Node.js) or Web Workers (browser) for CPU-bound parallelism.
- Keep synchronous setup minimal at startup; avoid blocking I/O in request paths.

Chunking with yielding (`await setImmediate`/`setTimeout(0)`) can improve fairness but does not give true parallelism.

## Shared state and workers

When using `worker_threads`:
- Workers do not share JavaScript objects by default; communicate via messages or `SharedArrayBuffer` with explicit Atomics synchronisation.
- Copying large messages has cost; consider transfer lists for `ArrayBuffer`/typed arrays.
- Coordinate lifecycle (startup, error, exit) and clean up workers when no longer needed.

## Timers, microtasks and ordering

Microtasks (Promise callbacks) run before timers/macrotasks. Do not rely on timing races between `setTimeout(0)` and promise chains for correctness. Use explicit coordination (promises/queues) instead of sleeps. In tests, use fake timers or deterministic hooks.

## Retries, idempotency and cancellation

Concurrent retries can amplify load and duplicate side effects. Use exponential backoff with jitter, bound attempts and make mutations idempotent where possible. Propagate `AbortSignal` so cancelled operations stop early.

## Common mistakes

- Reading checking then mutating shared state across `await` without atomicity.
- Assuming `async` means parallel; sequential awaits are serial.
- Creating unbounded parallel requests with `Promise.all` over large arrays.
- Busy-waiting or sleeping loops instead of event-driven coordination.
- Using module-level mutable caches without considering concurrent callers.

## Validation

- Race-prone flows have tests that simulate interleaving or use concurrency limits.
- Critical sections are atomic at the correct layer (database/queue/in-process mutex).
- Event loop blocking is measured or avoided on request hot paths.
- Workers/queues shut down cleanly; cancellation and error paths are covered.
