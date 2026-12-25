---
name: ponytail
description: "Write only the code the task needs: climb the ladder from does-it-need-to-exist through reuse, standard library and native platform features before writing the minimum that works, never cutting validation, security, error handling or accessibility. Use when building features, fixing bugs, reviewing diffs for over-engineering, or when code is growing faster than the problem."
---

# Ponytail

## When to use this skill

- Use this skill before writing any new code for the project owner: features, fixes, scripts, pages, game systems.
- Use this skill when reviewing a change for over-engineering, or when a solution is growing abstractions faster than the problem.
- Do not use this skill to skip reading. Lazy about the solution, never about understanding.

## The ladder

The ladder runs after understanding the problem, not instead of it. First read the code the change touches and trace the real flow. Then stop at the first rung that holds:

1. Does this need to exist at all? If not, skip it and say so in one line.
2. Does it already exist in this codebase? Reuse the helper, util or pattern. Do not rewrite it.
3. Does the standard library cover it? Use that.
4. Does a native platform feature cover it? A Unity built-in component, a browser date picker, a CSS feature. Use that.
5. Does an already-installed dependency solve it? Use it. Never add a new dependency for a few lines.
6. Can it be one line? Make it one line, without golfing it into unreadability.
7. Only then: the minimum code that works.

## Hard rules

- Never cut trust-boundary validation, data-loss handling, security, error handling or accessibility. Small code comes from being necessary, not from removing guards.
- Logic with a branch, a loop, a parser, money or security leaves one small test behind.
- Map everything a change must reach before writing: callers, tests, config, saved data.
- End the reply with one or two lines about what was skipped or not checked, and any risk the owner should know.
- Review like the person who gets paged when it breaks: read the code the change touches, not only the diff, and check bugs, security, real load, missing tests, speed, and what to cut.

## Regex before LLM (merged from ECC, 2026-12-15)

- For structured text with a stable shape, parse it with regex or a real parser before reaching for a model call. Deterministic, free and testable beats clever.
- Reach for the model only when the input is genuinely unstructured or the judgement is semantic, and keep a deterministic check on its output where the result matters.

## Origin and limits

- Adapted in own words from DietrichGebert/ponytail (MIT, about 214k stars at the 2026-12-15 check), incorporated 2026-12-15 at the owner's request. No files copied, no hooks installed, no code run.
- Upstream benchmark claims (about 53% less code, 26% less cost) are the author's own measurements. Treat them as a hypothesis to test on the owner's projects, not a promise.
