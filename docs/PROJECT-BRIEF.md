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

- PlayerController is the single input entry point: it reads movement, interaction and item-use input, then delegates each request.
- PlayerMovement applies movement to the CharacterBody2D and does not read input.
- PlayerController's interaction detector finds nearby InteractableObject areas; InteractableObject exposes an Interact(actor) request and does not poll input.
- PistolPickup handles the pistol-specific pickup result and asks PlayerEquipment to equip the pistol.
- PlayerEquipment owns the currently equipped IUsable reference and forwards Use() to that one item only.
- IUsable defines the common Use() contract; Pistol implements it and owns the shot RayCast2D, muzzle flash and damage application to Enemy.
- PlayerAim independently rotates AimPivot toward the mouse; it does not handle item input or firing.
- Enemy movement is direct steering toward the player using CharacterBody2D movement and collision.
- Enemy health is a small integer owned by the Enemy node; no health component or shared damage framework.

## Constraints

- Engine: Godot 4.7.2 .NET.
- Language: C#.
- Use placeholder geometry and existing scenes.
- Keep the implementation small enough to judge through actual gameplay.

## Explicit non-goals

- Ammo, reload, automatic fire, fire-rate systems or weapon switching.
- Enemy attacks, player health, waves, spawning, pathfinding or combat balancing.
- Damage types, reusable health/damage frameworks, components or event buses.
- Recoil, sound, particles, polished art or animation.
- Inventory UI, progression, economy or upgrades.

## Acceptance criteria

- Player movement, collision, camera, aiming and pickup continue to work.
- PlayerController handles all player input; interaction objects do not poll keyboard input.
- Before pickup, using an item does nothing.
- After pickup, each left-click sends one Use() request to the equipped item, which is the pistol in this prototype.
- The pistol's ray does not hit the player.
- A shot that hits the enemy removes exactly 1 HP; the enemy remains after two hits and disappears after the third.
