---
name: verification-before-completion
description: "Never claim done without fresh evidence: run the check that proves the claim, read its output, and report what was verified and what was not. Use before telling the owner any task is finished, fixed, passing, published, scheduled or delivered."
---

# Verification Before Completion

## When to use this skill

- Use this skill before telling the owner anything is done, fixed, passing, published, scheduled, sent or delivered.
- This is the last step of every task, whatever other skills were used.

## The rule

No completion claim without fresh evidence from this run.

1. Name the claim precisely: tests pass, file exists, page is live, post is scheduled, video renders.
2. Run the check that proves exactly that claim. Not a related check, not last time's output.
3. Read the output. Exit code, counts, dates, sizes, the actual page or file.
4. Report what was verified and, just as plainly, what was not: not tested on Windows, not seen by the owner yet, quota not measurable per call.
5. If the check fails, the task is not done. Say what failed and what happens next, instead of softening the claim.

## Traps

- A subagent, worker or tool reporting success is a report, not verification. Check the artefact.
- A scheduled job existing is not proof it ran or delivered.
- A file saved on this machine has not reached the owner until it is attached or linked in the message that says it is ready.
- Partial success is reported as partial, with the missing part named.

## Verification gates and self-evaluation (merged from ECC, 2026-12-15)

- For code, run the gates in order and report each: build, tests, lint or typecheck where the project has them, then a security pass over the change. A gate that does not exist in the project is named as missing, not silently skipped.
- After any non-trivial task, self-rate the output on five axes with concrete evidence per axis: accuracy, completeness, clarity, actionability, conciseness. A low axis names the fix, not an apology.
- Self-evaluation never replaces the owner's approval where he asked for one, and never upgrades a partial result into a finished one.

## Origin and limits

- Adapted in own words from obra/superpowers verification-before-completion (MIT), incorporated 2026-12-15 at the owner's request. No files copied, no code run.
- Verification proves the checked claim only. It does not prove the owner will like the result; his approval is a separate gate where he asked for one.
