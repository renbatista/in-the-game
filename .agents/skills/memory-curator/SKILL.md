---
name: memory-curator
description: "Organize long-term memory into timestamped single facts filed by future use, stale entries marked, deletions owner-confirmed; plus context engineering: just-in-time retrieval, compaction care, layered loading and context/cost audits."
---

# Memory Curator

## When to use this skill

- Use this skill when the assistant's long-term memory has grown messy, when old and new statements about the same thing disagree, or when the user asks to tidy, audit or review what is remembered.

- Use this skill before deleting, merging or rewriting remembered facts, and when a finished task, a changed preference or a past date may have made an entry no longer current.

- Do not use this skill as a production skill for video, design or web development. It organises memory only; it does not create, render or test anything else.
- Context-engineering mode (merged 2026-12-18): also use the context section at the end when starting/resuming work, after compaction, across several chats/projects, or when answers start drifting in a long conversation.

## One entry, one dated fact

- Write each memory as a single timestamped fact: a date or date range, then one sentence that states one thing only.

- Never pack two facts into one sentence, and never write an entry with no date when a date can be established from the conversation, a file or a tool result.

- When the date is genuinely unknown, mark the entry as undated and set it aside for the owner to confirm, instead of guessing a date.

- Keep names, dates and numbers exactly as the user gave them or as a verified source gave them, and keep the source or conversation reference with the entry when it matters later.

## Log first, classify later

- Capture a new fact quickly in a running log first, without stopping to classify it perfectly.

- In a later pass, sort logged facts by one question only: in what future situation will this be needed again.

- File by that future use, using the default groups of user, rules, methods, information, tasks, decisions and favourites, plus a domain group when the topic clearly needs one, such as a channel, a project or a course.

- Put a fact in the one group where it will most likely be looked for, and do not duplicate it across groups to cover uncertainty.

## Mark stale, do not silently drop

- When a newer dated fact replaces an older one on the same subject, mark the older entry as outdated and keep it beside the current statement, with its original date and source, so the change can still be traced.

- When two entries conflict, the newer dated entry wins for current use. Keep the older one marked outdated rather than deleting it.

- When an entry is undated, or one sentence holds several facts, set it aside as a separate item to ask the owner about before changing it.

- A completed task, a past event date or an explicitly changed preference does not by itself justify deleting the record. Mark it as completed or superseded and keep the history.

## Deletion needs the owner

- Never delete a remembered fact on the assistant's own initiative.

- To propose a deletion, list each candidate with its date, its text and the reason it looks deletable, then wait for the owner's explicit confirmation for that list.

- Apply only the deletions the owner confirmed, exactly as listed, and report what was removed and what was kept.

- Treat secrets with extra care: record only where a password, key or token is stored, never its value, and never write a secret into a memory file, a log or a report.

## Audit the current memory

- Start an audit by stating the current state first: how many entries exist, which groups they sit in, and what looks conflicting, undated or multi-fact.

- Then produce three lists: entries that look outdated and what replaces them, entries that need a date or a split before they can be trusted, and entries proposed for deletion with a reason for each.

- Make no change from an audit until the owner has seen those lists and confirmed what to mark outdated and what to delete.

- After the owner confirms, apply the marks and deletions, then re-read the memory files to verify the result before reporting completion.

## Scope limits for this assistant

- Only edit the curated memory files, such as `~/MEMORY.md` and dated notes under `~/memory/`.

- Do not edit the runtime-owned memory bank or index directly, and do not touch groups, products or other memory areas that belong to the assistant's own bookkeeping.

- Do not use a memory audit to change a production decision, a publication date or a file in the user's Drive. Those need their own confirmation in their own task.

## Origin and limits

- Adapt this skill in your own words from the upstream memory-curator skill at https://github.com/Rick-newbit/memory-curator, which covers one timestamped fact per entry, log-first classification, stale marking and owner-confirmed deletion, plus a companion note on when a memory counts as stale.

- Copy no files from that repository into the workspace, and run no code from it without reading it first.

- Treat the upstream wording as guidance, not as the assistant's own memory rules, and follow the scope limits above where they are stricter.

## Alternatives for better results

- Pair this skill with the relevant project checklist when the audit touches project decisions, so a marked-outdated entry does not silently change something that was already approved.

- Run a short audit after a large batch of work, such as a set of videos, rather than waiting until contradictions have piled up.

## Context engineering (merged from context-engineering, 2026-12-18)

Context is the infrastructure layer: planning, subagents and verification all run on what the model can still see. Patterns (only the non-duplicated core; dated-fact, stale-marking and secret rules above already cover the rest):

1. Just-in-time retrieval: keep file paths, IDs and queries in context; load content with a tool only when needed. Do not paste whole files speculatively.
2. Structured notes outside the window: decisions, state and next steps go in memory/project files, read back when relevant. Persistent rules belong in re-read files, not only in early turns compaction may summarise away.
3. Compaction with care: when summarising, preserve decisions, authorisations, open tasks, exact identifiers and what was already delivered. A summary is not proof; recover originals before acting on details that matter.
4. Layered loading: start from indexes/summaries, open the specific file only when the task touches it. Relevant context beats more context.
5. Split work to protect context: independent tasks go to subagents with fresh windows, returning condensed results.
6. Health check: if quality degrades, suspect stale or bloated context before the task. Re-read the source of truth instead of arguing from memory; never answer from what merely seems remembered when a file/memory search/original can settle it. Distinguish verified / hypothesis / pending in notes so a guess is not promoted to fact.

### Stocktake and cost audit (from ECC, via context-engineering)

- Periodically audit which skills/rules/instructions are actually loaded and used. A skill that never triggers is context tax; one that always triggers and duplicates another is worse. Retire, merge or narrow triggers instead of accumulating.
- Audit token bloat before blaming the model: oversized always-on instructions, repeated file dumps, stale summaries carried across chats. The fix is usually loading less, later — not more guidance.
- Route by complexity/cost: cheap fast handling for simple lookup/formatting, deep reasoning only where warranted. Report quota/cost spent after tasks where the owner asked for that transparency, especially Antigravity work.
- A harness audit is evidence first: list active components, what each costs in context, and what it last changed. Remove by evidence, not fashion.
- Origin: adapted in own words from context-engineering guidance trending in Dec 2026 agent-skill rankings (incorporated 2026-12-15); written guidance is the weakest layer — pair it with real files.
