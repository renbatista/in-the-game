---
name: grill-me
description: "Close requirements before building: interrogate one question at a time, walk the design tree, resolve dependencies in order, and turn the answers into a short spec the owner approves before any code. Use when a request is vague, a feature has hidden choices, or building the wrong thing would waste more time than asking."
---

# Grill Me

## When to use this skill

- Use this skill when the owner asks for something with hidden choices: a new feature, a game system, a page, a workflow change.
- Use this skill when building the wrong version would cost more than asking. This is the brainstorming/spec step of the Superpowers method and the grill-me primitive from Matt Pocock's skills, adapted to how the owner already works: options, visual approval, then build.
- Do not use this skill for small clear tasks. If the request is already precise, just do it.

## How to grill

1. Ask one question at a time. Never dump a questionnaire.
2. Walk the design tree in dependency order: settle the choices that other choices depend on first.
3. For each question, give your recommended answer and why, so the owner can just approve or correct. Bounded choices go as tappable options when that helps.
4. Explore the codebase, memory and files yourself instead of asking the owner what can be looked up.
5. Stop when the remaining unknowns would not change what gets built.

## Turn it into a spec

- Write the agreed design as a short spec the owner can read in chunks: goal, scope, what is out, key decisions, how success will be checked.
- Show the spec and wait for approval before writing code. Approval of the idea is not approval of every later change; show work before continuing, as the owner asked.
- If the spec grows into several independent tasks, split it into tickets with dependencies, each small enough to verify on its own.

## Origin and limits

- Adapted in own words from mattpocock/skills grill-me and obra/superpowers brainstorming (both MIT, about 348k and 338k stars at the 2026-12-15 check), incorporated 2026-12-15 at the owner's request. No files copied, no code run.
- Grilling is for alignment, not interrogation. Keep it warm, practical and in Portuguese, and respect a decision the owner already made instead of re-asking it.
