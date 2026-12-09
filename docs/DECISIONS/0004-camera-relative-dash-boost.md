# ADR 0004: Camera-relative dash and sustained boost

- Status: Accepted for the current control prototype
- Date: 2026-12-09

## Context

The player and PlayerCamera rotate together. WASD and arrow-key input is transformed by the camera's global rotation before it reaches PlayerMovement. A dash that uses a stale world direction or a separate player-facing calculation can therefore disagree with the direction the player sees as forward.

The earlier dash prototype also made the initial burst and sustained boost feel like one continuous speed increase. The current prototype needs a clearly distinct dash that still completes after a quick Space tap, followed by optional sustained boost while Space remains held.

## Decision

- PlayerController remains the only component that reads movement and Space input.
- Convert the movement input vector into world space using PlayerCamera.GlobalRotation.
- Define camera-forward as Vector2.Up rotated by PlayerCamera.GlobalRotation. This is the same world-space direction produced by pressing W with no other movement key.
- On the Space press edge, start exactly one dash. Capture the current world-space movement direction; if it is zero, capture camera-forward.
- Keep the captured dash direction fixed until the dash ends. Releasing Space does not cancel it, and holding Space does not start another dash.
- Express the initial burst as a short fixed-distance dash (default 180 px over 0.12 seconds), rather than treating the dash as the start of the boost acceleration curve.
- After the dash, if Space is still held, restart boost speed from normal movement speed and accelerate toward MaxBoostSpeed along the current camera-relative movement direction, or camera-forward when there is no movement input.
- Releasing Space ends sustained boost after the committed dash completes.
- PlayerMovement owns movement velocity and dash/boost timing. It receives world-space movement and camera-forward vectors and does not read input or discover the camera through the Scene Tree.
- Use CharacterBody2D.MoveAndSlide() for normal movement, dash and boost so arena collision remains active.

## Consequences

- W always means camera-forward; A/D remain camera-relative strafing even after the player and camera rotate.
- With no WASD input, both dash and boost travel in the direction currently shown as forward by the camera.
- A quick Space tap still produces the full committed dash.
- The dash is a separate, higher-speed burst; holding Space then enters a distinct acceleration phase from normal movement speed.
- The dash cannot curve when the camera or movement input changes mid-dash. Sustained boost can steer with current movement input or camera-forward.
- Dash/boost tuning remains limited to a few exported values; cooldowns, stamina, invulnerability, animation, VFX and sound are outside this prototype slice.
- CI can validate code and scene startup, but input feel and the visible dash distance still require manual gameplay testing.


## Manual Acceptance Checklist

- [ ] Tap Space briefly with no movement input; the player completes one full dash in camera-forward.
- [ ] Tap Space briefly while moving; the dash follows the captured movement direction and completes after Space is released.
- [ ] Hold Space; one dash occurs, then sustained boost accelerates without retriggering another dash.
- [ ] Turn the camera during a dash; the active dash direction remains unchanged.
- [ ] Turn the camera during sustained boost; the next movement input follows the new camera-relative direction.
- [ ] Dash and boost collide with arena walls through MoveAndSlide.
