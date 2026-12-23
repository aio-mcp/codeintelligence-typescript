# DRY in TypeScript

DRY is about duplicated knowledge, not identical-looking characters. Two pieces of code that happen to look similar but change for different reasons are not duplication; merging them can create a fragile abstraction.

## Distinguish knowledge from coincidence

Ask whether the two fragments encode the same business rule:
- If the rule changes in both places at the same time, extract a shared function or module.
- If they only look alike today (for example two validation functions for different entities), consider leaving them separate.
- If a third variation appears along the same axis, introduce a parameterised helper or generic then, not speculatively.

## Prefer small cohesive helpers

Extract only when the helper has a meaningful name that describes the shared knowledge.

```ts
// Good: the rule has a name and a single owner.
export function isRetryableStatus(status: number): boolean {
  return status === 429 || (status >= 500 && status < 600);
}

// Duplication is clearer than a vague utility with booleans:
// handleStatus(status, true, false)
```

Avoid utility modules named `helpers.ts` that collect unrelated assumptions. Put shared logic near the domain concept it belongs to.

## Generics and type-level reuse

TypeScript generics can remove real duplication, but over-generalised utility types quickly become unreadable. Prefer a concrete helper or two small overloads over a type with five conditional branches.

```ts
export function groupBy<T, K extends PropertyKey>(
  items: readonly T[],
  keyOf: (item: T) => K,
): Record<K, T[]> {
  const groups = {} as Record<K, T[]>;
  for (const item of items) {
    const key = keyOf(item);
    (groups[key] ??= []).push(item);
  }
  return groups;
}
```

When a generic signature needs extensive documentation to use, it is often the wrong abstraction.

## Duplication across packages

In a workspace, some duplication between packages can preserve independent evolution. Sharing a package creates a compatibility contract and build coupling. Extract shared code when the packages genuinely share a stable domain model, not merely because a function is twenty lines long.

## Configuration duplication

Centralise configuration only when there is one source of truth:
- Keep tsconfig base configs in a shared `tsconfig.base.json` that packages extend.
- Avoid copying the same lint rules into every package when the tool supports shared configs.
- Do not generate code to eliminate trivial repeated declarations unless the generated source improves clarity and maintenance.

## Common mistakes

- Creating a `BaseService` with many optional hooks to avoid repeating five lines.
- Generic helpers with boolean flags that change behaviour in unrelated ways.
- Sharing internal utilities across package boundaries without considering versioning.
- Copying a config file and letting the copies drift silently.

## Validation

- The extracted abstraction has at least two real callers with the same change reason.
- Call sites are easier to read after extraction, not harder.
- Public behaviour is unchanged and tests cover each caller.
- Shared package/config changes are verified across affected workspaces.
