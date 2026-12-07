# JunctionLMS — Remaining File-by-File Review Instructions

**Purpose:** Continue the existing JunctionLMS review without restarting discovery. The previous agent did not personally read every repository file. The next agent must finish the remaining review one complete file at a time and maintain resumable progress.

## Mandatory workflow

1. Read `modern/MASTER_AGENT_CONTEXT.md` first, followed by its linked canonical handoff, requirements, functionality map, repository inventory, and audit reports.
2. Inspect the actual repository tree on the active branch and create a complete inventory of relevant files: application source, configuration, scripts, views, assets, migrations, and Markdown documentation. Record binary/generated/vendor files and explain any exclusion; do not silently omit them.
3. Review one file fully from beginning to end before moving to the next. Do not substitute snippet review for whole-file review. Process deterministically by path or documented module order.
4. Keep a persistent checklist with path, file type, purpose, status, key findings, dependencies/cross-references, and the report that records the review.
5. Use only these statuses: `NOT REVIEWED`, `IN PROGRESS`, `READ — SUMMARIZED`, `UNREADABLE/BINARY`, `EXCLUDED WITH REASON`. Mark a file read only after its complete contents have been read. Existing review documents provide context but do not prove the underlying source file was directly read in full during this review.
6. For each source/config file, record purpose, module/workflow, inputs/outputs, dependencies and callers/callees where ascertainable, persistence, identity/authorization/tenant boundaries, and relevant gaps. Clearly separate observed facts from assumptions and recommendations.
7. For every Markdown file, read the whole document, summarize decisions and links, and identify stale progress numbers, contradictions, duplicate notes, and claims requiring source verification. Preserve useful history and decisions rather than silently deleting them.
8. Cross-reference controllers, views, domain models, EF mappings/DbSets, SQL schema, API endpoints, frontend screens, and services. Maintain a feature-to-file traceability map and explicitly distinguish legacy features from modern rebuild features.
9. Discover and review all `modern/` documents, including detailed module reviews, focused file reviews, action-level reviews, implementation logs, runbooks, requirements, and files not already linked from the master context. The master list is useful but may not be exhaustive.
10. This is a static reading/documentation task. Do not implement application code, run tests/builds, execute SQL, apply migrations, or deploy unless the owner separately authorizes it.
11. Track branch, commit and review date/batch. If a file changes after review, mark it stale and re-review it. Do not reread unchanged fully reviewed files without a reason.
12. Update the master context and review index incrementally. Keep the checklist in the repository so another agent can resume exactly where work stopped. Never claim 100% until all in-scope files have a terminal status and every exclusion has a reason.
13. If time or token limits are reached, stop at a whole-file boundary, save the checklist, state remaining counts, and name the exact next file path. Next session resumes there instead of starting over.

## Required final report

Include: total files inventoried; fully reviewed files; not reviewed/in-progress files; binary/excluded files and reasons; modules completed; documents updated; contradictions and unresolved questions; and the exact next file path. Do not claim tests or runtime checks were performed unless explicitly authorized and actually done.
