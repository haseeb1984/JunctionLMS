# GitHub Actions Runner Troubleshooting

**Status:** Owner-side checks required  
**Last evidence review:** 2026-11-30  
**Affected repository:** `haseeb1984/JunctionLMS`  
**Affected working branch:** `work/legacy-mysql-local-setup`

## Why this runbook exists

The modern scaffold workflow and the independent legacy workflow have both produced failed jobs before any job step ran. The available job records show `runner_id: 0`, an empty `runner_name`, and `steps: []`. Job-log retrieval returned `BlobNotFound`.

Observed examples:

| Workflow | Run | Event | Job evidence |
|---|---:|---|---|
| Modern scaffold build | `46257287093` | push | API, Web and MySQL jobs failed before steps |
| Modern scaffold build | `46257292497` | pull request | API, Web and MySQL jobs failed before steps |
| Legacy SeekerGateway build | `46257292404` | pull request | Single build job: `runner_id: 0`, empty steps |

This evidence points to a runner/job-start problem before repository commands execute. It does **not** identify the cause. It is not evidence of a C#, TypeScript, NuGet, npm or MySQL test failure.

## Owner checks in GitHub

Please check these in order and record the exact result. Do not broaden permissions or change billing/settings without understanding the current policy.

1. Open [repository Actions settings](https://github.com/haseeb1984/JunctionLMS/settings/actions) (**Settings → Actions → General**).
2. Under **Actions permissions**, confirm GitHub Actions are enabled for this repository and check whether an organization/enterprise policy restricts this repository.
3. Under **Workflow permissions**, confirm the repository policy permits the workflow's requested read-only repository access. The modern workflow currently declares only `contents: read`; do not grant write permissions for this build.
4. Check whether the organization or enterprise has an Actions policy that blocks GitHub-hosted runners or restricts allowed runner types.
5. Check the repository/organization **Actions → Runners** page:
   - The current workflow uses GitHub-hosted `ubuntu-latest` runners, not a self-hosted runner.
   - If self-hosted runners are required by policy, confirm an online runner exists with compatible labels and explicitly decide whether the workflow should be changed. Do not silently switch runner type.
6. Check the account/organization Actions usage, spending limits, and any plan-level restrictions. Treat these as checks only; no billing or quota cause has been established by the run records.
7. Open the [Modern scaffold build workflow page](https://github.com/haseeb1984/JunctionLMS/actions/workflows/modern-scaffold-build.yml), choose **Run workflow**, select `work/legacy-mysql-local-setup`, and start it manually. Record the run URL and whether any job step starts.
8. If it still fails before steps, capture the run's **Annotations**, job page, and any GitHub-provided message. Share the exact text; do not share secrets or tokens.

## What not to change

- Do not add repository or organization secrets for this runner issue.
- Do not grant `contents: write` or broader token permissions; the build does not need them.
- Do not enable unrestricted third-party actions as a speculative fix.
- Do not switch to self-hosted runners without owner approval and a security/maintenance plan.
- Do not change billing, plan, organization policy or branch protections based only on `runner_id: 0`.
- Do not merge the existing draft PR #6. It targets the historic `work/phase-1-discovery` branch rather than `main` and is unrelated to resolving runner provisioning.

## Verification criteria

The blocker is cleared only when a fresh workflow run shows actual job steps executing. After that:

1. Confirm API restore/build completes.
2. Confirm web dependency install/build completes.
3. Confirm the isolated MySQL 8.4 / EF Core 10 compatibility smoke test completes against its disposable CI database.
4. Inspect and resolve any actual build/test failures.
5. Record run URLs, commit SHA, job results and any remaining limitations in the compatibility report and implementation roadmap.

Until those criteria pass, API/Web builds and MySQL runtime compatibility remain **NOT RUN / NOT VERIFIED**, and Phase 3 remains **IN PROGRESS**.


## Evidence refresh — 2026-11-30

Fresh runs on head `ca23938cc5d41b9f35a398b4a810e8808bd4a541`:

| Workflow | Run | Jobs | Result |
|---|---:|---|---|
| Modern scaffold build | [46321919371](https://github.com/haseeb1984/JunctionLMS/actions/runs/46321919371) | API, Web, MySQL compatibility | All failed; each job returned `steps: null` |
| Legacy SeekerGateway build | [46321919377](https://github.com/haseeb1984/JunctionLMS/actions/runs/46321919377) | Legacy build | Failed; no job steps available |

Log retrieval for the latest Modern API job returned GitHub's `BlobNotFound` response. This is consistent with the absence of usable job-step logs; it does not reveal the runner provisioning root cause.

Additional repository facts checked:
- Repository metadata reports the connected account has repository **admin** permission and the default branch is `main`.
- The working branch `work/legacy-mysql-local-setup` currently exists and is unprotected.
- The existing open draft PR #6 still targets `work/phase-1-discovery`, not `main`. It was not retargeted, merged or otherwise changed; its historic base should be handled separately under the agreed one-working-branch/phase merge policy.
- The GitHub Actions permissions endpoint could not be inspected through the connected integration. Therefore repository/org Actions policy, hosted-runner entitlement and billing/usage limits remain unverified. Admin permission alone does not prove any of those settings.

No settings, billing, secrets, runner configuration, branch protection or PR target were changed. The workflow YAML currently requests only `contents: read` for the modern build and uses GitHub-hosted `ubuntu-latest` / `windows-latest` runners. The owner-side checklist above remains the required unblock.


## 2026-12-02 — successful runner startup and newly exposed build finding

A controlled rerun of Modern run [46321919371](https://github.com/haseeb1984/JunctionLMS/actions/runs/46321919371) was accepted and actual hosted-runner steps executed. The jobs API reported:

- Web: setup, checkout, Node.js setup, npm dependency installation and production build all completed successfully.
- API: runner setup, checkout and .NET 10 SDK setup completed; NuGet restore failed with NU1903 because transitive `Microsoft.OpenApi 2.0.0` is flagged by GHSA-v5pm-xwqc-g5wc. API build was skipped.
- MySQL: runner setup completed; MySQL service container initialization was still in progress at the last observation. The provider smoke-test step had not started.

**Important:** This rerun belongs to existing PR #6. The API log shows checkout of merge ref `f4617aa78763335fee22003e43687233da7dac6f`, so these results are diagnostic and are not a verification run for current branch `work/legacy-mysql-local-setup`.

The advisory identifies Microsoft.OpenApi 2.x versions below 2.7.5 as affected and 2.7.5+ as patched. Microsoft.AspNetCore.OpenApi 10.0.15 is a .NET 10 package whose dependency range selects Microsoft.OpenApi 2.13.0 or later below 3.0.0. The API project reference was updated from 10.0.0 to 10.0.15 in commit `7b238290e7e5fb4b98c07b80847853d64ffd2498`. The fix is not considered verified until a working-branch restore/build succeeds and the resolved package graph is inspected.

The runner-startup blocker is therefore no longer reproducing in this rerun. Do not infer that all CI configuration problems are permanently resolved; verify the push-triggered run for the current working branch. No settings, billing, secrets, branch protections, PR targets, or main-branch contents were changed.


### 2026-12-02 follow-up — current fix verification run

Modern run [46825050381](https://github.com/haseeb1984/JunctionLMS/actions/runs/46825050381), associated with commit d2318bc440d98a1480e024b1a2a570279d3ba002, has actual runner execution. The API and Web logs both show checkout of merge commit 297ccb11859fe67ee40c79d3aec42a77ca17b9fe, which merges the current working-branch commit into PR #6's historic base.

- API NuGet restore: **PASS**.
- API Release build: **PASS**.
- Web npm install and production build: **PASS**.
- MySQL job: container initialization, checkout and .NET SDK setup completed; isolated compatibility smoke-test step remains **IN PROGRESS** at the latest poll.

The earlier runner-startup failure is not reproducing in this run. The API package security fix is now verified by successful restore/build on the PR merge containing the working-branch commit. The MySQL runtime gate is still pending. These results do not authorize merging PR #6 or main.


### Final result for run 46825050381 — 2026-12-02

All three Modern scaffold jobs completed successfully:

- API: NuGet restore and Release build PASS.
- Web: npm install and Vite/TypeScript production build PASS.
- MySQL: service health check, .NET 10 setup and isolated compatibility command PASS.

The MySQL log explicitly records successful migration application and repeated-migrate idempotence, insert/generated-key/query round-trip, transaction rollback, optimistic concurrency detection, and unique-index duplicate rejection, ending with MYSQL EF CORE COMPATIBILITY SMOKE TEST PASSED.

The previous no-step runner-startup symptom is cleared for this run. The API dependency update to Microsoft.AspNetCore.OpenApi 10.0.15 is verified by successful restore/build. The run checks out merge commit 297ccb11859fe67ee40c79d3aec42a77ca17b9fe, which contains working-branch commit d2318bc440d98a1480e024b1a2a570279d3ba002 merged into PR #6's historic base. Do not infer that PR #6 has been merged or change its target. No main merge was performed.
