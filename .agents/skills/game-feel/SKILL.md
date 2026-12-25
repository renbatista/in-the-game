---
name: game-feel
description: "Adds engine-neutral juice to a working mechanic: trauma-based screen shake, hit-stop, eased tweens, squash and stretch, and knockback. Use when the game feels flat, weightless or not punchy, or hits and jumps should feel satisfying."
---

# Game Feel

## When to use this skill

- Use this skill when an action works but feels weak, weightless or unsatisfying, and you want it to feel responsive and punchy.
- Use this skill to add or tune screen shake, hit-stop, eased motion, squash and stretch, flash, knockback or number pops on hits, jumps, pickups and deaths.
- Do not use this skill for the raw controller math, such as jump height or coyote time. That belongs to the platformer skill.
- Do not use this skill for camera follow, deadzones or look-ahead, for HUD layout, or for audio mixing. Those belong to their own skills.

## The core principle

- Feedback sells an action. One satisfying hit is usually 5 to 8 tiny responses firing together within about 100 milliseconds: a sound, a particle burst, a brief hit-stop, a flash, a knockback, a small screen shake and a number popping up.
- Two rules keep it from becoming a mess: exaggerate briefly and return to rest, juice is transient, not a new resting state; and scale the juice to the importance of the event, a footstep is not a boss death.
- Juice adds polish on top of a working mechanic. It never changes the simulation, so shake moves the camera and hit-stop scales time, neither moves bodies or stalls gameplay logic.

## The workflow

- Find the event hooks first. Juice attaches to discrete events such as hit, landed, picked up or died. If the mechanic emits none, add signals first, never poll for them.
- Assign each event a tier, then fire that tier's bundle from one feedback call, so the whole game stays proportional.
- Start with 2 to 3 channels per event, such as sound, particles and shake, play it, and add channels until the event reads, then stop.
- Ease everything that moves. Use overshoot for pops, ease-out for settling, and ease-in only for anticipation.
- Decide what runs during hit-stop and what does not, and tick the recovery timer on the real clock, or a freeze can last forever.

## Tiers

- Small: trauma 0.10 to 0.20, no hit-stop, 0 to 4 particles, a tick sound. Footstep, coin, UI hover.
- Medium: trauma 0.30 to 0.50, hit-stop 0.04 to 0.06 seconds, 6 to 12 particles, a flash. Normal hit, landing, pickup.
- Large: trauma 0.70 to 1.00, hit-stop 0.10 to 0.15 seconds, 20 to 40 particles, a flash, a zoom and a number. Critical hit, boss hit, death, explosion.
- If you add only one effect, add hit-stop. It is the highest-value effect.

## Patterns

- Screen shake from decaying trauma: add trauma on impact, decay it continuously, and scale the offset by trauma squared, so light hits barely move and heavy hits punch.
- Hit-stop that survives overlapping hits: keep one timer, let a new hit refresh it rather than stacking freezes.
- Squash, stretch and overshoot: deform the visible character by 10 to 25 percent on jump and landing. Beyond about 30 percent it reads as cartoon.
- Knockback: 150 to 400 units per second, decaying fast, or it feels floaty.

## What this skill must not do

- Never apply juice to the physics body. Deform, rotate, flash and shake only the visible presentation, and keep gameplay and collision authoritative.
- Never let juice become a new resting state, and never scale a small event to a large tier.
- Never add so many channels that the player cannot tell what happened, and never use a flash or shake that could hide a hazard.

## Origin and limits

- Adapt this skill in your own words from the upstream game-feel skill in https://github.com/gamedev-skills/awesome-gamedev-agent-skills, Apache-2.0, at skills/disciplines/game-feel/SKILL.md.
- Copy no files from that repository into the workspace, and run no code from it without reading it first.
- This skill is a polish playbook, not a mechanic. A mechanic that does not work cannot be saved by juice.

## Alternatives for better results

- Pair this skill with platformer when the jump itself feels flat, with level-design when a room feels flat.
