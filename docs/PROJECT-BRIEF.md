# Project brief

## Product direction

Dev3 is a small top-down 2D game project exploring how recognizable game mechanics can be preserved while their presentation and production scope are simplified. The current goal is a tiny playable combat loop, not a reusable combat framework.

## Current playable slice

- Move around a bounded arena with WASD or arrow keys.
- Aim toward the mouse cursor.
- Pick up one pistol by pressing E nearby.
- Use the equipped pistol with the left mouse button.
- The pistol performs one hitscan shot per use through its own RayCast2D and displays a brief muzzle flash.
- One red enemy follows the player, has 3 HP and takes 1 damage per shot.
- The enemy disappears when its HP reaches zero.

## Controls

| Input | Action |
|---|---|
| W / A / S / D or arrow keys | Move |
| Mouse | Aim and shift the camera view |
| E | Pick up the pistol |
| Left mouse button | Use the equipped pistol |

## Implementation boundaries

- Enemy movement is direct steering toward the player using CharacterBody2D movement and collision.
- Enemy health is a small integer owned by the Enemy node; no health component or shared damage framework.
- PlayerUse reads the use input and delegates to PlayerEquipment.Use().
- PlayerEquipment owns the equipped-item reference and forwards use to the pistol.
- Pistol owns the shot RayCast2D, muzzle flash and damage application to Enemy.
- The shot ray excludes the player and starts at the player's center so a nearby enemy remains hittable.
- The enemy does not attack, deal damage, spawn additional enemies or use pathfinding.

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
- The enemy moves toward the player and cannot pass through arena walls.
- Before pickup, using the item does not damage the enemy.
- After pickup, each use that hits the enemy removes exactly 1 HP.
- The enemy remains after two hits and disappears after the third.
- The pistol's ray does not hit the player.
