# Project Brief

This document describes the current implementation scope and its technical boundaries. It is not the complete product design.

The intended game direction is a 2D top-down mech action game centered on one player-controlled mech, solo/crewed operating configurations, and character interaction that supports roster and crew development. See [GDD.md](GDD.md) for the product vision and open design decisions.

## Current Product Prototype

The current goal is a tiny playable combat loop that can be evaluated through actual gameplay, not a reusable combat framework.

## Current Playable Slice

- Move around a bounded arena with WASD or arrow keys.
- Press Space once to commit to a directional dash. WASD/arrow input selects the dash direction; with no movement input, the mech dashes in its current facing direction. Releasing Space early does not interrupt the dash.
- Keep holding Space after the dash to accelerate in the current movement direction, or in the facing direction when no movement key is held. Releasing Space ends boost after any active dash completes.
- The camera keeps the player horizontally centered and below the viewport midpoint. The mouse controls horizontal facing only: left half faces left, right half faces right.
- Pick up one pistol by pressing E nearby.
- Use the currently equipped item with the left mouse button.
- The pistol performs one hitscan shot per use through its own RayCast2D and displays a brief muzzle flash.
- One red enemy follows the player, has 3 HP and takes 1 damage per shot.
- The enemy disappears when its HP reaches zero.

## Controls

| Input | Action |
|---|---|
| W / A / S / D or arrow keys | Move |
| Space (press) | Commit to one dash in the movement direction, or facing direction if no movement key is held |
| Space (hold) | Continue accelerating after the dash |
| Release Space | Stop boost; an already-started dash still completes |
| Mouse left/right | Face left or right; the camera does not follow the cursor |
| E | Interact with a nearby object |
| Left mouse button | Use the currently equipped item |

## Implementation Boundaries

- MainComposition connects the top-level Player and Enemy; Enemy receives its target instead of searching the Scene Tree.
- PlayerComposition connects the player's controller, movement, equipment, interaction detector and aim component through direct-child dependencies.
- PlayerController receives its collaborators and actor reference; it reads input and forwards requests without resolving sibling paths.
- PlayerMovement receives the body it controls; it does not assume its parent is the player body. It owns movement velocity, a committed dash that cannot be cancelled by releasing Space, and sustained boost acceleration; it does not poll input.
- PlayerEquipment receives its equipment mount; EquipmentState owns the one-item equipment rule independently of Godot.
- PlayerAim owns and resolves its direct children, including the pistol and hand visuals; it exposes a horizontal facing direction based on the mouse's left/right screen position.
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

## Not Yet Implemented

The following features belong to the broader product direction but are not part of the current playable slice:

- Mech weight classes and solo/crewed operating configurations.
- Character recruitment, interaction, development and crew assignment.
- Crew-driven stat modifiers, buffs or synergies.
- Mech progression, additional weapons and combat resources.
- Enemy attacks, player health, waves, spawning, pathfinding or combat balancing.
- Polished art, animation, sound and particles.
- Inventory UI, progression UI, economy and upgrades.

The detailed design status and unresolved questions are tracked in the [GDD](GDD.md). Do not treat an open GDD question as an implementation requirement until it has been decided.

## Automated Verification

- Unit tests cover HealthState initialization, invalid maximum health, positive damage, non-positive damage, overkill and damage after defeat.
- Unit tests cover equipping one usable item, rejecting null/conflicting items and using only the equipped item.
- Unit tests cover finite/non-negative speed and finite/positive interaction-radius validation, including non-finite inputs.
- CI runs repository checks, the .NET build and test suite, Godot 4.7.2 .NET headless resource import, a main-scene startup smoke test, and a headless physics test for interaction acceptance/rejection.
- Headless checks do not replace manual gameplay verification of movement, dash/boost feel, pickup, aiming, firing and enemy defeat.

## Acceptance Criteria

- Player movement, dash/boost, collision, camera, aiming and pickup continue to work.
- Dash occurs once per Space press in the movement direction captured at activation.
- Holding Space after the dash accelerates movement up to MaxBoostSpeed; releasing Space does not cancel the committed dash and ends boost once the dash is complete.
- With no movement key held, dash and boost use the mech's current horizontal facing direction.
- The mouse changes facing left/right only; the player remains at a fixed lower-center screen position.
- Diagonal movement remains normalized during normal movement and boost.
- Arena collision constrains movement during normal movement, dash and boost.
- The enemy moves toward the player and cannot pass through arena walls.
- PlayerController handles all player input; interaction objects do not poll keyboard input.
- Before pickup, using an item does nothing.
- After pickup, each left-click sends one Use() request to the equipped item, which is the pistol in this prototype.
- The pistol's ray does not hit the player.
- A shot that hits the enemy removes exactly 1 HP; the enemy remains after two hits and disappears after the third.
- Scene composition reports missing required dependencies clearly instead of allowing null-reference failures.
- Invalid Enemy health/speed and interaction-radius configuration is rejected with actionable diagnostics.
- Interaction requests are accepted only while the requesting physics body overlaps the interactable area.
