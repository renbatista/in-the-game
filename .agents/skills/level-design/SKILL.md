---
name: level-design
description: "Level design for this Unity project: player metrics from the real controller, key and ability gating with a soft-lock check, and pacing. Use when laying out a level or metroidvania gates, or players get lost or a key sits behind its own door."
---

# Level Design


## When to use this skill

- Use this skill when planning a level's structure: critical path, optional branches, gating order, encounters, and where a mechanic is taught versus tested.
- Use this skill when building a blockout and checking that every required jump and gate is possible, and when reviewing a level that confuses, bores or soft-locks players.
- Do not use this skill for layout generators or dungeon algorithms, for painting tiles, or for jump and movement tuning. Those belong to their own skills.

## The core workflow

- A level is a sequence of intended experiences delivered through space. The order that works is: measure the character, block out with primitives, check reachability and pacing, get playtest reports, then dress the level.
- Measure the metrics from the game, not from memory. Read the movement constants from the player script, then measure the real jump to get the true apex, reach and airtime. Size every gap, ledge and corridor in those units.
- Block out the whole level with untextured primitives at true scale. In Unity, use ProBuilder or plain cubes with colliders on. Blockout is for prototyping only; replace with final meshes before shipping.
- Write the room graph and the beat list next to the level. The room graph says each room, its exits, what each exit needs and what each exit grants. The beat list says the intended intensity of each moment.
- Lay the critical path first, then the golden path, the route most players will take, then optional branches that rejoin it.
- Pace and teach in a sawtooth: intensity rises, then a rest before each spike. Teach a mechanic in a safe place, then test it in a harder place, never both at once.

## Gating and the critical path

- Gate progress with a key or an ability, and check the graph so a key is never behind its own door and a required ability is never behind the gate it opens.
- Run a reachability check from the start to the goal on the room graph, in a headless test, before calling a level done.
- Check for soft-locks: a player who falls, misses a jump or uses a power-up at the wrong time must always be able to reach the goal or return to the last checkpoint.
- Keep the golden path readable for a child of 6: the way forward is visible, the next platform is in reach, and the checkpoint is never hidden behind a hazard.

## What this skill must not do

- Never size a gap from a remembered jump height. Measure the real jump in the game first.
- Never dress a level before the blockout is checked for reachability, pacing and soft-locks.
- Never hide the critical path, the checkpoint or the exit behind a hazard, and never put a required jump at the edge of what the character can barely reach.
- Never add a new mechanic and a hard test of it in the same room.

## Origin and limits

- Adapt this skill in your own words from the upstream level-design skill in https://github.com/gamedev-skills/awesome-gamedev-agent-skills, Apache-2.0, at skills/disciplines/level-design/SKILL.md.
- Copy no files from that repository into the workspace, and run no code from it without reading it first.
- This skill is a design playbook, not a level generator. A level is only done after a playtest report says it is reachable, paced and fun.

## Alternatives for better results

- Pair this skill with platformer when tuning the jump that sizes the level, with game-feel when a room feels flat.
