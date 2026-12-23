# TypeScript Memory, Leaks & Object Lifetimes

JavaScript manages memory with garbage collection, but leaks still happen through retained references, forgotten listeners, caches and closures. Understand lifetimes and release resources when their owner ends.

## Finding leaks

Use heap snapshots/profilers or `process.memoryUsage()` trends under realistic load. Compare snapshots before and after repeated operations to identify retained objects. A leak is a path from a long-lived root (module, global, timer, listener, cache) to objects that should have been collected.

## Common leak sources

- **Event listeners and subscriptions**: listeners registered on long-lived emitters/EventTargets/window/document keep callbacks and captured objects alive. Remove them on teardown (`removeEventListener`, `unsubscribe`, `AbortSignal` listeners).
- **Timers**: `setInterval` keeps Node processes alive and retains closures; clear intervals/timeouts in `finally` or disposal hooks.
- **Unbounded caches**: module-level `Map` caches grow forever unless bounded/evicted. Use LRU or explicit invalidation and document ownership.
- **Closures**: closures capture outer scopes. Long-lived callbacks can accidentally retain large buffers or entire request objects. Capture only needed primitive values.
- **Streams and buffers**: unconsumed streams, listeners that accumulate, or repeatedly buffering large files can exhaust memory. Use `stream.pipeline`/`for await` and stream large data.
- **Global registries**: static arrays/maps that append without removal.

## Correct teardown patterns

Use explicit lifecycle methods and cleanup in `finally`:

```ts
class Poller {
  private timer: ReturnType<typeof setInterval> | undefined;
  start(): void {
    if (this.timer) return;
    this.timer = setInterval(() => this.tick(), 1000);
  }
  stop(): void {
    if (this.timer) {
      clearInterval(this.timer);
      this.timer = undefined;
    }
  }
}
```

For event listeners, prefer `AbortController` signal where supported (`addEventListener(..., { signal })`) and abort on cleanup, or ensure every `on` has a matching `off`/`dispose`. In Node.js, handle `close`/`error` events and destroy streams on failure.

## Weak references

`WeakMap` and `WeakSet` hold weak keys for metadata without preventing collection, useful for attaching data to objects you do not own. They only accept object keys and are not iterable; use them when metadata lifetime should follow the key. `FinalizationRegistry` exists but is non-deterministic and unsuitable for required resource cleanup; prefer explicit disposal.

## Value types and copying

- Avoid deep-cloning large object graphs per request; clone only what changes.
- Typed arrays/`Buffer` views share underlying memory; slicing vs copying semantics matter (`subarray` shares, `slice` copies for typed arrays).
- Be careful with `Buffer` pooling in Node.js; copying or converting when retaining small slices avoids retaining large backing buffers.

## Do not over-optimise GC

Manual pooling or object reuse rarely pays off in typical application code and can cause aliasing bugs. Prefer clear allocation patterns unless profiling shows GC pressure on a hot path. Keep objects short-lived and scoped.

## Common mistakes

- Adding listeners inside requests or render loops without cleanup.
- Keeping the whole request object in a long-lived closure or cache.
- Growing arrays of history/metrics forever.
- Using `FinalizationRegistry` for deterministic cleanup of files/sockets.
- Assuming `WeakMap` makes the value collectable while its key is alive.

## Validation

- Heap or memory measurements show stable usage under repeated workloads.
- Teardown/cleanup is covered by tests or lifecycle checks; no open handles keep tests/process alive.
- Caches have explicit size limits or invalidation.
- Large data paths stream or bound memory rather than buffering unbounded input.
