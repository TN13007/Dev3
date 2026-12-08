# ADR 0002: Explicit scene composition boundaries

- Status: Accepted
- Date: 2026-12-08

## Context

Gameplay scripts previously located collaborators through relative parent/sibling paths or assumed that a particular actor existed under its parent. Reparenting a reusable scene could therefore break behavior without making the dependency visible at the composition boundary.

The prototype is still a small Godot project. A global dependency-injection container, service locator or event bus would add more machinery than the project needs.

## Decision

- Scene composition nodes are the intentional owners of cross-object wiring.
- MainComposition connects top-level actors; PlayerComposition connects only the components that are direct children of the player scene.
- A composition node resolves direct children by their names and expected types. Sibling order in the .tscn file is not a dependency and may be changed without changing the composition code.
- A composition node must not reach through a child to resolve grandchildren or deeper descendants. It passes a direct child component to the next boundary; that component owns and resolves its own direct children.
- Gameplay components receive collaborators through explicit initialization methods.
- A component may look up stable children it directly owns, such as a pistol's RayCast2D or an interactable's CollisionShape2D.
- Narrow capability contracts are used at gameplay boundaries: IDamageReceiver for damage, IPistolPickupReceiver for the pickup result, and IEquipmentMount for the equipment slot and visuals owned by the aim pivot.
- Required dependencies and exported gameplay configuration fail early with actionable Godot diagnostics.
- Interaction requests are accepted only while the requesting physics body overlaps the interactable area.

## Consequences

- Gameplay scripts no longer need to know unrelated parent/sibling paths.
- Each composition boundary depends only on its own direct-child contract; internal subtrees remain private to their owning component.
- Reusable components can be reparented without changing their internal gameplay code, provided their owned child structure and injected contracts remain valid.
- Reordering sibling declarations does not change dependency resolution. Initialization is performed explicitly after the scene's child nodes have entered the ready lifecycle.
- This is not a general-purpose dependency-injection framework. Add new composition logic only when a scene actually owns the relevant wiring.
