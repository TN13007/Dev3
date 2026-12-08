# Game Design Document

- **Project:** Dev3
- **Document version:** 0.1
- **Status:** Working direction — several design details intentionally remain open
- **Genre:** 2D top-down mech action
- **Engine:** Godot 4.7.2 .NET / C#

> This document describes the intended game, not the current implementation. The current playable prototype is much smaller; see [Project Brief](PROJECT-BRIEF.md) for implemented behavior and technical boundaries.

## 1. Product Vision

### 1.1 High Concept

A 2D top-down mech action game in which the player directly pilots one combat mech. Depending on the mech's weight class and operating configuration, it can be piloted solo or supported by a crew.

The player builds a roster of individual characters and interacts with them outside combat. Characters assigned to a crew influence the mech's combat performance through stat changes and buffs. The visual appearance of the mech is expected to remain largely consistent between solo and crewed operation; the meaningful difference is primarily systemic rather than cosmetic.

### 1.2 Player Fantasy

- **Pilot a mech:** Directly control one machine in combat and master its movement, aiming and weapons.
- **Build a crew:** Recruit, get to know and develop individual characters, then choose who operates the mech with the player.
- **Prepare with intent:** Make meaningful choices about the pilot and crew configuration before entering combat.
- **Prove the build:** Experience the effect of those choices through the mech's performance in battle.

### 1.3 Design Pillars

| Pillar | Design intent |
|---|---|
| Direct Mech Control | The player remains in direct control of one mech during combat. |
| Pilot and Crew Builds | Solo and crewed operation create different ways to configure the mech. |
| Character-driven Preparation | Interactions with individual characters support roster building and development. |
| Readable Action | Movement, aiming, attacks and combat feedback must be clear and responsive. |
| Focused Production | Prove the core control and combat loop before expanding content or systems. |

## 2. Core Game Structure

The intended experience has two connected activity spaces:

- **Out of combat:** Interact with individual characters, learn about them, make decisions and manage the pilot/crew configuration.
- **In combat:** Pilot one mech, fight enemies and test the effectiveness of the selected configuration.

The exact setting, narrative structure and transitions between these spaces are not yet defined.

## 3. Core Gameplay Loop

1. Return to or enter the out-of-combat space.
2. Interact with characters and learn more about them.
3. Recruit or develop characters as those systems become defined.
4. Select a solo-pilot or crewed operating configuration.
5. Configure the mech and its crew.
6. Enter a combat encounter.
7. Pilot the mech and defeat the opposition.
8. Receive the outcome and any progression opportunities.
9. Return to character interaction and preparation.

This is the target loop. The current prototype only implements a small portion of the combat stage.

## 4. Mech and Operating Configurations

### 4.1 One Player-Controlled Mech

The player directly pilots one mech. The core combat experience is not based on commanding a squad of independently controlled mechs.

Characters assigned to the mech are crew members. Their primary gameplay purpose is to influence the performance of the player's mech, rather than become additional player-controlled combat units.

### 4.2 Solo Pilot

- Intended for light and medium mech classes.
- One pilot operates the mech without an assigned supporting crew.
- Represents a more independent operating configuration.
- Its exact advantages, limitations and balancing rules remain undecided.

### 4.3 Team Pilot

- Intended for medium and heavy mech classes.
- The player still directly controls the mech.
- Additional characters are assigned as crew members.
- Crew composition changes mech statistics and can provide buffs.
- Visual changes caused by crew assignment should be minimal; the primary difference is in gameplay effects.

The exact crew size, assignment rules and character positions are not yet defined.

### 4.4 Weight Classes

| Class | Intended operating configuration | Status |
|---|---|---|
| Light | Solo Pilot | Direction established |
| Medium | Solo Pilot or Team Pilot | Direction established |
| Heavy | Team Pilot | Direction established |

The classes' movement, durability, weapon capacity, energy use and other characteristics are not yet specified. Do not assume that a heavier mech is always a strictly better choice.

## 5. Characters and Crew

### 5.1 Individual Characters

Characters are distinct individuals that the player can recruit, interact with and develop.

A character may eventually have:
- A personal identity and narrative context.
- A set of combat-relevant traits or specialties.
- A progression path.
- Compatibility with particular crew assignments or mech configurations.

These are design possibilities, not finalized character requirements.

### 5.2 Crew Contribution

Crew members influence the mech through:
- **Stat modifiers:** Changes to selected mech attributes.
- **Buffs:** Additional effects that improve a capability or combat condition.
- **Synergies:** Potential bonuses produced by particular crew combinations.

The exact stats, buff rules, synergy rules and stacking behavior remain open. Avoid implementing a generic modifier framework before the actual character and crew rules are designed.

### 5.3 Interaction and Relationships

Interaction exists because characters are an important part of the game's progression and crew-building experience. The player should have reasons to spend time with individual characters outside combat.

The precise relationship between interaction, character development and combat bonuses is intentionally undecided. In particular, it has not yet been determined whether relationship levels directly improve stats, unlock abilities, provide synergy, unlock narrative content, or use a combination of these.

Do not treat relationship-based stat bonuses as a locked requirement.

## 6. Combat Design

### 6.1 Perspective and Control

The current prototype uses a 2D top-down perspective. The player moves with WASD/arrow keys; mouse position left or right of screen center controls horizontal facing. The camera keeps the player at a fixed lower-center screen position.

Current prototype controls:

| Input | Current action |
|---|---|
| WASD / Arrow keys | Move |
| Space (press) | Commit to one dash; use facing direction when no movement key is held |
| Space (hold) | Continue accelerating after the dash |
| Release Space | End boost after any active dash completes |
| Mouse left/right | Face left or right |
| E | Interact with a nearby object |
| Left mouse button | Use the equipped item |

These are current prototype controls, not a final input specification. Mech-specific controls and additional actions will be defined as combat design develops.

### 6.2 Movement

Movement is a foundational part of the combat experience. It should be responsive, readable and consistent with the mech's weight class.

The current control prototype uses constant-speed directional movement plus a mobility action: pressing Space commits the mech to one dash in the current movement direction, or its horizontal facing direction when no movement key is held. The dash completes even if Space is released early. Continuing to hold Space after the dash accelerates the mech toward a boosted maximum speed; releasing Space ends boost after the committed dash completes. Mouse position controls horizontal facing only, while the camera keeps the player at a fixed lower-center screen position. These are prototype control decisions, not finalized rules for every mech class.

Movement should be validated through actual gameplay before adding complexity. Class-specific acceleration, deceleration, turning response, dash tuning and other mobility options remain open.

### 6.3 Aiming and Attacks

The current prototype has horizontal mouse-facing and a pistol that performs a hitscan shot in the facing direction. This is a technical starting point, not a final weapon design.

Future combat design should define:
- Weapon categories and their intended roles.
- Attack timing and feedback.
- Range and accuracy behavior.
- Defensive actions, if any.
- How mech class and crew configuration affect weapon performance.

No final weapon roster or combat resource system has been established.

### 6.4 Enemies and Encounters

Enemies should create readable combat problems that reward movement, aiming and appropriate mech preparation.

Enemy archetypes, attack patterns, encounter structure and boss design remain open. The first priority is to make one basic combat encounter satisfying before expanding enemy variety.

## 7. Progression

The intended progression has at least two connected subjects:

1. **Mech progression:** Improving or configuring the machine.
2. **Character progression:** Recruiting and developing individuals who may contribute as pilots or crew.

How these progression paths interact is not yet finalized. Resource types, upgrade costs, unlock conditions and long-term progression pacing remain open.

## 8. World, Narrative and Level Design

The setting, story premise, tone and narrative structure have not yet been established.

The initial production target is one focused combat arena. A single well-designed arena is sufficient to validate movement, aiming, enemy behavior and combat feedback before building multiple levels.

Out-of-combat spaces should initially support the character interaction and preparation loop without requiring a large explorable world.

## 9. Art, Animation and Audio Direction

### 9.1 Visual Readability

The game uses a top-down 2D presentation. Mech silhouettes, facing direction, movement state and attack feedback must remain readable from the gameplay camera.

Crew assignment should not require major mech model changes. Character and crew identity can be communicated through UI, portraits, dialogue and other presentation elements; the exact approach remains open.

### 9.2 Animation

Animation should communicate gameplay state, not merely decorate the mech.

Expected categories to investigate:
- Idle.
- Movement.
- Aiming or weapon orientation.
- Attacking.
- Hit reaction.
- Defensive movement, if introduced.
- Destruction or defeat.

The animation set and production method will be decided after the core movement and combat behavior are validated.

### 9.3 Audio

Audio should reinforce movement, weapon use, impacts, damage and important combat state changes. The final sound identity and music direction are not yet defined.

## 10. UI and Player Information

The combat interface should eventually communicate:
- Current mech and operating configuration.
- Relevant mech status and combat resources.
- Active crew and their contributions.
- Weapon and action availability.
- Enemy and encounter information.

The out-of-combat interface should support character interaction, roster management and mech preparation.

Detailed layouts and presentation are not yet defined.

## 11. Technical and Production Principles

- Use Godot 4.7.2 .NET and C#.
- Keep scene composition explicit and dependency boundaries understandable.
- Keep gameplay components focused on clear responsibilities.
- Prefer small, testable rules over broad frameworks.
- Do not implement speculative systems solely because they might be useful later.
- Validate movement, aiming and combat through playable tests, not only unit tests or headless startup checks.
- Keep the GDD focused on player experience and design intent; keep implementation details in the Project Brief and technical decision records.

## 12. Development Milestones

### Milestone 1 — Mech Control Foundation
- Establish the player-controlled mech representation.
- Complete movement and collision behavior.
- Complete aiming behavior.
- Establish the first useful animation states.
- Verify that movement and aiming feel good together.

**Exit condition:** The player can control the mech reliably in the test arena.

### Milestone 2 — Basic Combat
- Establish a satisfying basic attack.
- Add clear hit and damage feedback.
- Implement a basic enemy encounter.
- Verify the complete combat loop.

**Exit condition:** The player can enter, understand and complete a basic encounter.

### Milestone 3 — Mech Class Identity
- Define meaningful differences between light, medium and heavy classes.
- Prototype solo operation for light/medium classes.
- Prototype the intended crewed operation for medium/heavy classes.
- Ensure class differences affect gameplay rather than being only numerical labels.

**Exit condition:** The operating configurations have understandable trade-offs.

### Milestone 4 — Character and Crew Foundation
- Define character data and individual capabilities.
- Define recruitment and development.
- Define crew assignment.
- Implement a small, explicit set of stat modifiers or buffs based on finalized rules.

**Exit condition:** Selecting crew members produces a visible and understandable change in mech performance.

### Milestone 5 — Interaction and Progression Loop
- Build the out-of-combat interaction space.
- Establish the purpose and outcomes of character interactions.
- Connect finalized character progression rules to crew preparation.
- Connect preparation to combat outcomes.

**Exit condition:** The player has a meaningful reason to interact with and develop characters between encounters.

### Milestone 6 — Encounter Expansion
- Expand enemy behaviors.
- Add a more demanding encounter or boss.
- Tune the relationship between mech classes, crew configuration and encounter demands.

**Exit condition:** The core loop supports more than one viable preparation and combat approach.

## 13. Initial Scope Boundaries

Do not prioritize the following before the core loop is proven:
- Multiple player-controlled mechs.
- Commanding a squad of independent combat units.
- A large open world.
- A large roster of characters.
- Complex relationship simulation.
- Large-scale skill, buff or modifier frameworks.
- Multiple combat arenas.
- Multiplayer.

These boundaries are intended to protect the prototype's focus, not to permanently prohibit future expansion.

## 14. Open Design Decisions

The following decisions are intentionally unresolved:

| Topic | Current understanding |
|---|---|
| Setting and narrative premise | Undecided |
| Mech visual style | Top-down 2D; final style undecided |
| Exact light/medium/heavy stat profiles | Undecided |
| Solo Pilot advantages and limitations | Undecided |
| Team Pilot crew size | Undecided |
| Crew positions and specialties | Undecided |
| Character recruitment rules | Undecided |
| Character progression model | Undecided |
| Whether relationships directly affect combat stats | Undecided |
| Buff and synergy rules | Undecided |
| Weapon categories and combat resources | Undecided |
| Defensive actions and mobility abilities | Prototype uses one directional dash on Space press followed by continuous boost while held; class-specific tuning and other defensive actions remain undecided |
| Enemy archetypes and boss structure | Undecided |
| Narrative structure and out-of-combat location | Undecided |

## 15. Success Criteria

The first meaningful version of the game should demonstrate that:

1. Piloting the mech feels responsive and understandable.
2. Movement, aiming and attacks work together as a coherent action experience.
3. Mech weight classes can create meaningful gameplay differences.
4. Solo and crewed operation provide distinct preparation choices.
5. Crew assignment has understandable effects on mech performance.
6. Character interaction has a clear purpose in the larger progression loop.
7. The player can experience the connection between out-of-combat preparation and combat results.

---

**Design rule:** Build the smallest playable version that proves the intended experience. Keep unresolved design decisions open until a prototype or a deliberate design decision provides enough evidence to close them.
