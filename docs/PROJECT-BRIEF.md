# Project Brief

This document describes the current implementation scope and its technical boundaries. It is not the complete product design.

The intended game direction is a 2D top-down mech action game centered on one player-controlled mech, solo/crewed operating configurations, and character interaction that supports roster and crew development. See [GDD.md](GDD.md) for the product vision and open design decisions.

## Current Product Prototype

The current goal is a tiny playable combat loop that can be evaluated through actual gameplay, not a reusable combat framework.

## Current Playable Slice

- Move around a bounded arena with WASD or arrow keys relative to the camera orientation.
- Press Space to commit one 180 px dash over 0.12 seconds. The dash direction is captured at activation and cannot be steered or cancelled mid-dash.
- Keep holding Space after the dash to accelerate into sustained boost. If no movement key is held, dash and boost use camera-forward; releasing Space ends boost but does not interrupt the dash.
- Rotate the player and camera with horizontal relative mouse movement.
- Keep the player at the lower-center of the viewport while the camera follows and rotates with the player.
- Move a virtual crosshair along the screen's vertical center line with vertical relative mouse movement.
- Aim the equipped pistol toward the virtual crosshair.
- Pick up one pistol by pressing E nearby.
- Use the currently equipped item with the left mouse button.
- The pistol performs one hitscan shot per use through its own RayCast2D and displays a brief muzzle flash.
- One red enemy follows the player, has 3 HP and takes 1 damage per shot.
- The enemy disappears when its HP reaches zero.

## Controls

| Input | Action |
|---|---|
| W / A / S / D or arrow keys | Move relative to the camera |
| Space (press) | Commit one dash in the current movement direction, or camera-forward if there is no movement input |
| Space (hold) | After the dash, accelerate into sustained boost along current movement input or camera-forward |
| Release Space | End boost; an active dash still completes |
| Mouse horizontal movement | Rotate the player and camera |
| Mouse vertical movement | Move the virtual crosshair along the vertical screen-center line and adjust pistol aim |
| E | Interact with a nearby object |
| Left mouse button | Use the currently equipped item |
| Escape | Release mouse capture and show the cursor |
| Any mouse button after Escape | Recapture and hide the cursor; the first left-click only recaptures and does not fire |
| Return to the game window | Restore mouse capture if it was active before focus was lost |

## Player Composition Lifecycle

| Phase | Status | Responsibility |
|---|---|---|
| Discover | Implemented | Find the required direct-child components. |
| Validate | Implemented | Report missing or incorrectly typed dependencies before initialization. |
| Compose | Implemented | Connect the selected components through explicit references. |
| Initialize | Implemented | Initialize components in their required dependency order. |
| Cleanup | Not separately implemented | Godot owns the lifetime of child Nodes. Add explicit cleanup only if PlayerComposition later owns external subscriptions, registrations or resources that Godot will not release automatically. |

## Implementation Boundaries

- MainComposition connects the top-level Player and Enemy; Enemy receives its target instead of searching the Scene Tree. It also injects the scene-level MouseCaptureManager into PlayerComposition.
- MouseCaptureManager owns operating-system cursor capture and application-focus recovery. PlayerController requests capture/release but does not manage window focus or cursor lifecycle.
- PlayerComposition connects the player's controller, movement, equipment, interaction detector, aim component and camera through direct-child dependencies.
- PlayerController reads raw input and forwards commands. It does not discover sibling nodes through the Scene Tree.
- PlayerCamera owns camera presentation and the camera-relative coordinate frame. Its ToWorldDirection method converts camera-local input into world space; ForwardDirection provides the canonical forward vector. PlayerController does not reproduce camera rotation math.
- PlayerMovement receives an immutable PlayerMovementInput snapshot containing normalized world-space movement direction, camera-forward, dash-pressed edge and boost-held state. It does not read Input or depend on Camera2D.
- PlayerMovement owns the Normal, Dashing and Boosting phases. A dash press is latched until consumed by the physics loop; the dash captures its world-space direction and completes independently of the held state. Boost is a separate phase entered only after the dash when the action remains held.
- PlayerMovement is the only component that writes CharacterBody2D.Velocity and calls MoveAndSlide. The current normal movement remains direct velocity control; acceleration/inertia has deliberately not been added by this architecture refactor.
- PlayerAim owns its direct equipment children and the authoritative AimDistance/AimPoint state. The pistol and crosshair consume this same aim point; neither reads absolute mouse coordinates.
- PlayerEquipment receives its equipment mount; EquipmentState owns the one-item equipment rule independently of Godot.
- Pistol keeps lookups limited to its own RayCast2D and MuzzleFlash children, receives its shooter explicitly and applies damage through IDamageReceiver.
- PistolPickup uses the IPistolPickupReceiver capability exposed by the interacting actor; it does not search that actor's children.
- InteractableObject owns its local collision shape and validates that the requesting physics body is still overlapping before emitting Interacted.
- Enemy owns movement and delegates health/damage rules to HealthState; invalid health or movement configuration is rejected and the invalid enemy is removed.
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
- Headless checks do not replace manual gameplay verification of movement, pickup, aiming, firing and enemy defeat.

## Acceptance Criteria

- Player movement is relative to camera orientation: after a 90-degree clockwise camera/player turn, forward input moves right in world space, left input moves up, backward input moves left, and right input moves down in world space.
- Player remains horizontally centered and appears below the viewport center by the configured PlayerScreenVerticalOffset; the offset rotates with the camera/player so the player remains at lower-center after turning.
- Player movement, dash/boost, collision, camera, aiming and pickup continue to work.
- A quick Space tap produces the complete dash even when Space is released before the dash duration ends.
- One Space press produces at most one dash; holding Space does not retrigger it.
- Dash direction uses the current camera-relative movement vector, or camera-forward when there is no movement input, and remains fixed until the dash completes.
- Holding Space after the dash accelerates from normal movement speed toward MaxBoostSpeed along current movement input or camera-forward.
- Releasing Space ends sustained boost but never cancels an active dash.
- Turning the camera changes the world-space mapping of WASD and the camera-forward fallback without changing the meaning of forward, backward or strafing.
- Horizontal relative mouse movement rotates the player and camera without warping the hardware cursor.
- When application focus is lost, MouseCaptureManager releases operating-system capture but preserves the requested capture state; on focus regain, it restores capture only when the player had not intentionally released it with Escape.
- Vertical relative mouse movement moves the crosshair only along the screen-center line.
- The crosshair, aim pivot and pistol use the same virtual aim point.
- The enemy moves toward the player and cannot pass through arena walls.
- PlayerController handles all player input; interaction objects do not poll keyboard input.
- Before pickup, using an item does nothing.
- After pickup, each left-click sends one Use() request to the equipped item, which is the pistol in this prototype.
- The pistol's ray does not hit the player.
- A shot that hits the enemy removes exactly 1 HP; the enemy remains after two hits and disappears after the third.
- Scene composition reports missing required dependencies clearly instead of allowing null-reference failures.
- Invalid Enemy health/speed and interaction-radius configuration is rejected with actionable diagnostics.
- Interaction requests are accepted only while the requesting physics body overlaps the interactable area.
