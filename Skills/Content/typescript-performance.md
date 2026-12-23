# TypeScript Performance & Hot Paths

Performance work in TypeScript/JavaScript should start from measurement. The runtime, algorithm and allocation behaviour usually matter more than micro-level syntax choices.

## Measure before optimising

Identify the actual hot path with profiling before changing code:
- Node.js: `node --prof`, `--cpu-prof`, `--heap-prof`, Chrome DevTools inspector or APM traces.
- Browsers: DevTools Performance/Memory panels.
- Microbenchmarks: benchmark isolated functions with realistic inputs and warmup; beware dead-code elimination and unrealistic data.

Define the target: latency budget, throughput or memory ceiling. A change without a confirmed bottleneck is speculative complexity.

## Algorithmic wins first

Before low-level tuning, check for:
- Accidental O(n²) scans (`includes`/`find` inside loops). Build `Map`/`Set` indexes.
- Repeated parsing, serialization or regular-expression compilation in hot loops.
- N+1 network/database calls; batch or cache with clear invalidation.
- Synchronous heavy work blocking the event loop; move to workers or optimise.
- Unnecessary data copying and deep clones on every request.

## Allocation awareness

Reduce avoidable allocations on measured hot paths:
- Avoid creating closures, arrays or objects per item when a simple loop reuses state.
- Use `for...of` or indexed loops when chaining multiple array operations would create intermediate arrays.
- Prefer streaming or generators for large data sets instead of materializing everything.
- Reuse immutable constants outside hot loops; be careful not to mutate shared objects.
- For binary data, use typed arrays and avoid converting to arrays of numbers/strings repeatedly.

Keep optimisations readable and local. If a faster version is much harder to understand, document the measured reason and keep tests/benchmarks alongside it.

## TypeScript compile-time performance

Type-checking speed also matters in large codebases:
- Avoid extremely deep conditional/mapped type recursion and huge union types in hot public APIs.
- Use named interfaces/types and avoid needless re-exports.
- Keep `include`/`exclude` scoped in tsconfig; avoid type-checking build output or node_modules.
- Project references can speed up large monorepo builds when structured properly.

## Strings, regex and JSON

- Compile reusable regular expressions once; avoid regex backtracking patterns on untrusted input.
- Prefer simple string operations for straightforward checks; measure regex vs hand-written parsing.
- JSON parsing/stringifying large payloads is often a bottleneck; avoid repeated parse/stringify and select only needed fields.

## I/O and caching

Network and disk I/O dominate most applications. Cache only with bounded size, clear eviction and invalidation; unbounded module-level caches leak memory. Use connection pooling, batching and concurrency limits. Measure before adding complexity such as manual pooling.

## Common mistakes

- Micro-optimising cold startup code while an N+1 query dominates requests.
- Claiming speedup without benchmarks or profiles.
- Replacing clear code with cryptic loops for negligible gains.
- Caching mutable objects and accidentally sharing state across callers.
- Ignoring compile-time or memory costs while optimising CPU.

## Validation

- Baseline and after measurements exist with realistic workloads.
- Benchmarks or profiles cover the changed path and include variance/warmup.
- Tests confirm behaviour is unchanged, including error and cancellation paths.
- Added complexity is justified in comments/PR description and does not harm maintainability without measurable gain.
