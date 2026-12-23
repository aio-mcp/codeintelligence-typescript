# YAGNI in TypeScript

You Aren't Gonna Need It: build for current, evidenced requirements. TypeScript makes speculative abstraction especially easy because generics, interfaces and advanced types can encode flexibility nobody uses.

## Signs of speculative complexity

- Generic parameters that always resolve to one concrete type at call sites.
- Options objects with settings no caller changes.
- Interfaces with a single implementation that exists only "for testing".
- Plugin registries, event buses or strategies added before a second real variation exists.
- Public exports for internals that are not part of a supported API.
- Forwarding wrapper layers that add no validation or transformation.

## Apply the rule of real variation

Introduce an abstraction when at least two concrete callers or implementations vary along the same axis, or when a real external boundary needs isolation. Until then, write the direct version with a clear name.

```ts
// Speculative:
interface StorageStrategy<T, C, R> { read(config: C): Promise<R>; write(value: T, config: C): Promise<void>; }
class ConfigurableStorageFactory<T, C, R> { /* ... */ }

// Sufficient for the known requirement:
export async function readSettings(path: string): Promise<Settings> {
  const text = await readFile(path, "utf8");
  return JSON.parse(text) as Settings;
}
```

When a second storage backend is actually required, refactor then using tests as protection.

## Keep public surface small

Default to module-private helpers. Export only what consumers need. A smaller exported API is easier to understand, version and maintain, and leaves room to change internals without breaking callers. For packages, ensure `package.json` exports expose only deliberate entry points.

## When to bend YAGNI

Some requirements are known even if not yet exercised:
- Compatibility with a currently supported runtime or browser matrix.
- Security boundaries and validation that are required by the threat model.
- Cleanup hooks needed to prevent resource leaks from day one.
- Migrations that must preserve a published API contract.

Document these cases in code comments or design notes so future maintainers know why the extra structure exists.

## Avoid deleting useful compatibility blindly

Before removing an "unused" option or export, search the workspace and consider downstream consumers for published packages. Use code intelligence symbol search and reference lookup to confirm actual usage. Deprecate first when external consumers may exist.

## Common mistakes

- Designing a framework for one use case.
- Adding configuration flags instead of deciding the desired behaviour.
- Creating a generic "repository" layer around an ORM that already provides one.
- Keeping dead code because it "might be useful later".

## Validation

- Each abstraction has a concrete current justification or a documented compatibility reason.
- Symbol search shows exported members are used or intentionally public.
- Removing speculative code leaves type checks and tests passing.
- The simpler implementation satisfies today's requirements cleanly.
