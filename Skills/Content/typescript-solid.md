# SOLID in TypeScript

Use SOLID as a set of diagnostic lenses for change pressure and coupling, not as a checklist that forces interfaces and inheritance into every module.

## Single Responsibility Principle

A module or class should have one reason to change. In TypeScript, watch for classes that mix transport concerns, validation, persistence and business rules.

- Prefer cohesive modules with clear exports over large utility grab-bags.
- Extract pure functions for rules that change independently.
- Do not split a cohesive class into many tiny files just to match a folder pattern.

```ts
// Instead of one service that parses HTTP, validates and writes storage:
export function parseOrderRequest(input: unknown): OrderInput { /* ... */ }
export function validateOrder(order: OrderInput): ValidationResult { /* ... */ }
export class OrderRepository { /* persistence only */ }
```

## Open/Closed Principle

Extension should be possible without editing fragile conditionals everywhere. In TypeScript, discriminated unions and small strategy maps are often clearer than deep class hierarchies.

```ts
type Shape =
  | { kind: "circle"; radius: number }
  | { kind: "rectangle"; width: number; height: number };

function area(shape: Shape): number {
  switch (shape.kind) {
    case "circle":
      return Math.PI * shape.radius ** 2;
    case "rectangle":
      return shape.width * shape.height;
  }
}
```

Exhaustiveness checking with `never` makes new variants visible at compile time.

## Liskov Substitution Principle

Subtypes must honour the contract of their base type. In TypeScript this is often a structural typing problem: a class that implements an interface but throws on methods it does not support is not a valid substitute. Prefer composition or narrower interfaces.

## Interface Segregation Principle

Keep interfaces role-focused. A consumer should not depend on members it never uses. Split large `Service` interfaces into `Reader`, `Writer` or capability-specific contracts when consumers genuinely differ. Avoid creating an interface for a class with a single implementation unless a real boundary exists.

## Dependency Inversion Principle

High-level policy should not import low-level details. Define ports near the domain and adapt infrastructure at composition roots.

```ts
export interface Clock { now(): Date; }
export class SubscriptionService {
  constructor(private readonly clock: Clock) {}
  isExpired(expiresAt: Date): boolean {
    return this.clock.now() >= expiresAt;
  }
}
```

Inject implementations through constructors or factory functions rather than importing singletons from infrastructure modules.

## Common mistakes

- Adding interfaces for every class and then mocking them everywhere.
- Using `abstract class` hierarchies where a union or composition is simpler.
- Hiding dependencies behind module-level singletons.
- Splitting by technical layer when the domain responsibilities are not actually separate.

## Validation

- The refactor preserves public behaviour and is covered by focused tests.
- Dependencies point from infrastructure toward domain contracts, not the reverse.
- Interfaces describe real consumers and can be implemented by simple fakes.
- New variants or implementations do not require editing unrelated modules.
