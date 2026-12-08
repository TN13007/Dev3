# ADR 0002: Explicit scene composition boundaries

- Status: Accepted
- Date: 2026-12-08

## Context

Gameplay scripts previously located collaborators through relative parent/sibling paths or assumed that a particular actor existed under their parent. Reparenting a reusable scene could therefore break behavior without making the dependency visible at the composition boundary.

The prototype is still a small Godot project. A global dependency-injection container, service locator or event bus would add more machinery than the project needs.

## Decision

- Scene composition nodes are the intentional owners of cross-object wiring.
- MainComposition connects top-level actors; PlayerComposition connects components owned by the player scene.
- Gameplay components receive collaborators through explicit initialization methods.
- A component may look up stable children it directly owns, such as a pistol's RayCast2D or an interactable's CollisionShape2D.
- Narrow capability contracts are used at gameplay boundaries: IDamageReceiver for damage and IPistolPickupReceiver for the pickup result.
- Required dependencies and exported gameplay configuration fail early with actionable Godot diagnostics.
- Interaction requests are accepted only while the requesting physics body overlaps the interactable area.

## Consequences

- Gameplay scripts no longer need to know unrelated parent/sibling paths.
- The composition nodes intentionally depend on the authored scene hierarchy; that dependency is localized and visible.
- Reusable components can be reparented without changing their internal gameplay code, provided their owned child structure and injected contracts remain valid.
- This is not a general-purpose dependency-injection framework. Add new composition logic only when a scene actually owns the relevant wiring.
