# TypeScript Errors & Resource Management

Errors are part of your API contract. Handle them deliberately, preserve useful context and ensure resources are released on every path.

## Treat caught values as unknown

JavaScript allows throwing anything. With `useUnknownInCatchVariables` (part of `strict`), catch variables are `unknown`; narrow before use rather than assuming `Error`.

```ts
function toError(value: unknown): Error {
  return value instanceof Error ? value : new Error(String(value));
}

try {
  await loadConfig();
} catch (error: unknown) {
  if (error instanceof ConfigParseError) {
    logger.warn("Invalid config", { cause: error });
    return fallbackConfig;
  }
  throw new Error("Failed to load configuration", { cause: error });
}
```

Preserve the original cause when wrapping errors so logs and stack traces remain actionable. Avoid rethrowing a new error that discards context.

## Catch what you can handle

Catch at boundaries where recovery, translation, cleanup or user-facing mapping is needed. Do not use empty catches or broad catches that hide programming errors. Log with structured context but do not log secrets or full request bodies containing personal data.

Distinguish expected failures from exceptional bugs:
- Expected invalid input: validate and return a typed error or call `Result` union.
- Unexpected infrastructure failure: throw and let the boundary decide.

```ts
export type Result<T, E> =
  | { ok: true; value: T }
  | { ok: false; error: E };
```

Typed error classes should extend `Error`, set `name`, and preserve `cause` when wrapping. Avoid string-matching error messages to classify failures; use error codes, classes or discriminated result unions.

## Resource cleanup

Use `try/finally` for resources that must be released: file handles, locks, database transactions, temporary state and subscriptions.

```ts
const handle = await openFile(path);
try {
  await process(handle);
} finally {
  await handle.close();
}
```

When using streams, ensure error listeners and `.destroy()`/cancellation are handled so failed pipelines do not leak open descriptors. For async iterators, `for await...of` calls the iterator's `return()` on break/throw, but ensure custom iterators implement cleanup correctly.

## Cancellation and timeouts

Accept `AbortSignal` for operations that may outlive a request. Check `signal.throwIfAborted()` before starting work and listen for abort on long-running tasks. Clean up listeners when operations finish. Distinguish cancellation from failure in caller-facing errors so retries and logs are sensible.

## Do not leak internals

Public error messages should explain what the caller can do without exposing stack traces, file paths, SQL, tokens or upstream implementation details. Log detailed diagnostics server-side; return safe structured errors to clients.

## Common mistakes

- `catch (e) { console.log(e); }` followed by continuing as if nothing happened.
- `throw new Error(e.message)` losing stack and cause.
- Assuming `error.message` is safe because TypeScript says `error` is `Error` without a check.
- Forgetting cleanup in the success path only testing failure, or vice versa.
- Swallowing cancellation errors and retrying aborted operations.

## Validation

- Tests cover success, expected error and unexpected exception paths.
- `error.cause` chains preserve root cause; no internal details leak to untrusted callers.
- Resources are closed on success, failure and cancellation paths.
- Abort/timeout behaviour is tested where supported.
