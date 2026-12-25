---
name: systematic-debugging
description: "Debug with method instead of guessing: build a reliable reproduction loop, reproduce and minimise, form one hypothesis at a time, instrument to verify, fix the root cause and add a regression test. Use for hard bugs, performance regressions, flaky behaviour, and any bug that survived a first fix attempt."
---

# Systematic Debugging

## When to use this skill

- Use this skill for hard bugs, performance regressions, flaky behaviour, and any bug that survived a first fix.
- Use this skill instead of guessing when the cause is not obvious from reading the code.
- For a trivial typo with an obvious cause, just fix it and verify.

## The method

1. Build a reliable reproduction loop first: a test, script or exact steps that fail the same way every time. No reproduction, no fix claim.
2. Reproduce and minimise: shrink the failing case until removing anything makes the bug disappear.
3. Form one hypothesis at a time. State what evidence would prove or kill it.
4. Instrument to verify: logs, assertions, debugger, timing. Redact secrets from any output shown.
5. Fix the root cause, not the symptom. Check whether the same cause exists elsewhere.
6. Add a regression test that fails without the fix and passes with it.
7. Verify the original reproduction now passes, and say what was checked.

## Hard rules

- Never change three things at once and call the result a diagnosis.
- A fix that cannot be explained is a coincidence until proven otherwise.
- If the bug cannot be reproduced, say so plainly, list what was tried, and ask the owner for the exact steps or evidence instead of inventing a cause.
- Performance bugs need measurement before and after, on the same workload.

## Origin and limits

- Adapted in own words from obra/superpowers systematic-debugging and mattpocock/skills diagnosing-bugs (both MIT), incorporated 2026-12-15 at the owner's request. No files copied, no code run.
