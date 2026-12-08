# Project brief

## Product direction

Dev3 is a small top-down 2D game project exploring how recognizable game mechanics can be preserved while their presentation and production scope are simplified. The current goal is a tiny playable combat loop, not a reusable combat framework.

## Current playable slice

- Move around a bounded arena with WASD or arrow keys.
- Aim toward the mouse cursor.
- Pick up one pistol by pressing E nearby.
- Use the currently equipped item with the left mouse button.
- The pistol performs one hitscan shot per use through its own RayCast2D and displays a brief muzzle flash.
- One red enemy follows the player, has 3 HP and takes 1 damage per shot.
- The enemy disappears when its HP reaches zero.

## Controls

| Input | Action |
|---|---|
| W / A / S / D or arrow keys | Move |
| Mouse | Aim and shift the camera view |
| E | Interact with a nearby object |
| Left mouse button | Use the currently equipped item |

## Implementation boundaries

- MainComposition connects the top-level Player and Enemy; Enemy receives its target instead of searching the Scene Tree.
- PlayerComposition connects the player's controller, movement, equipment, interaction detector, pistol and hand visuals.
- PlayerController receives its collaborators and actor reference; it reads input and forwards requests without resolving sibling paths.
- PlayerMovement receives the body it controls; it does not assume its parent is the player body.
- PlayerEquipment receives its pistol and held visuals; EquipmentState owns the one-item equipment rule independently of Godot.
- Pistol keeps lookups limited to its own RayCast2D and MuzzleFlash children, receives its shooter explicitly and applies damage through IDamageReceiver.
- PistolPickup uses the IPistolPickupReceiver capability exposed by the interacting actor; it does not search that actor's children.
- InteractableObject owns its local collision shape and validates that the requesting physics body is still overlapping before emitting Interacted.
- Enemy owns movement and delegates health/damage rules to HealthState; invalid health or movement configuration is rejected and the invalid enemy is removed.
- HealthState requires positive maximum health, ignores non-positive damage and damage after defeat, and clamps overkill at zero.
- Audited movement speeds must be finite and non-negative. InteractionRadius must be finite and greater than zero.
- Scene composition is the intentional place that knows the authored scene hierarchy. Gameplay components should not discover unrelated collaborators through parent or sibling paths.

## Constraints

- Engine: Godot 4.7.2 .NET.
- Language: C#.
- Use placeholder geometry and existing scenes.
- Keep the implementation small enough to judge through actual gameplay.

## Explicit non-goals

- Ammo, reload, automatic fire, fire-rate systems or weapon switching.
- Enemy attacks, player health, waves, spawning, pathfinding or combat balancing.
- Damage types, reusable combat frameworks, buffs or a modifier registry.
- Recoil, sound, particles, polished art or animation.
- Inventory UI, progression, economy or upgrades.

## Automated verification

- Unit tests cover HealthState initialization, invalid maximum health, positive damage, non-positive damage, overkill and damage after defeat.
- Unit tests cover equipping one usable item, rejecting null/conflicting items and using only the equipped item.
- Unit tests cover finite/non-negative speed and finite/positive interaction-radius validation, including non-finite inputs.
- CI runs repository checks, the .NET build and test suite, Godot 4.7.2 .NET headless resource import, a main-scene startup smoke test, and a headless physics test for interaction acceptance/rejection.
- Headless checks do not replace manual gameplay verification of movement, pickup, aiming, firing and enemy defeat.

## Acceptance criteria

- Player movement, collision, camera, aiming and pickup continue to work.
- The enemy moves toward the player and cannot pass through arena walls.
- PlayerController handles all player input; interaction objects do not poll keyboard input.
- Before pickup, using an item does nothing.
- After pickup, each left-click sends one Use() request to the equipped item, which is the pistol in this prototype.
- The pistol's ray does not hit the player.
- A shot that hits the enemy removes exactly 1 HP; the enemy remains after two hits and disappears after the third.
- Scene composition reports missing required dependencies clearly instead of allowing null-reference failures.
- Invalid Enemy health/speed and interaction-radius configuration is rejected with actionable diagnostics.
- Interaction requests are accepted only while the requesting physics body overlaps the interactable area.
