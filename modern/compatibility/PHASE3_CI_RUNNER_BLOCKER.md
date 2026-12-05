# Phase 3 CI runner blocker

- Date observed: 2026-12-05
- Branch: `work/legacy-mysql-local-setup`
- Status: BLOCKED — runner execution evidence unavailable

## Observed evidence

The following GitHub Actions runs were created for the branch and completed as failures:

| Commit | Workflow | Run ID | Result |
|---|---|---:|---|
| `922e6953f29529c6565d10023bc8dc8d8e242e3c` | Modern scaffold build | 47527264703 | Failure |
| `922e6953f29529c6565d10023bc8dc8d8e242e3c` | Legacy SeekerGateway build | 47527264689 | Failure |
| `d3480905ab252e017657d45a28483d82639f30d3` | Modern scaffold build (push) | 47527872760 | Failure |
| `d3480905ab252e017657d45a28483d82639f30d3` | Modern scaffold build (pull request) | 47527877010 | Failure |
| `d3480905ab252e017657d45a28483d82639f30d3` | Legacy SeekerGateway build | 47527877129 | Failure |

For the latest commit, GitHub's job records showed all four modern jobs and the legacy build job as completed failures. Their recorded start and completion timestamps were approximately one to two seconds apart. The job-step endpoint returned empty step arrays, the job records had no logs URL, and the job-log download endpoint returned `BlobNotFound`.


A subsequent run for commit `4ca2456099b488d7c52b77243815b0223f883f75` also completed with all four modern jobs failing (run `47545465533`) and the legacy workflow failing (run `47545465563`). The modern job records again had no logs URL; the step endpoint for the API job returned an empty array and downloading its logs returned `BlobNotFound`. This repeats the same evidence gap after the isolated Identity prototype and its CI step were added; it does not establish whether the new prototype compiles or passes.


The workflow commit `aeec08369c6868330921be88cbe9d03a086db74c` produced push run `47545513651` and pull-request runs `47545517152` / `47545517427`; all four modern jobs in the push run completed as failures. Job records again had no logs URLs. This does not reveal whether the new Identity package metadata gate or the Identity smoke prototype executed.


A later push run for commit `9284c320efe9ea50a37061a7f71dc1fedd9f7d65` (`47555695895`) again reported all four modern jobs as completed failures. The job records had no logs URLs or step data. The latest PR-triggered runs for the same commit were queued when checked. This run was triggered after adding an explicit normalized-email unique index and a direct duplicate-row rejection assertion; the available CI evidence still cannot confirm whether either assertion executed.

## What this does and does not establish

This is evidence that the workflows did not provide normal step-level execution evidence. It is **not** evidence that a particular .NET test, npm build, MySQL test, or legacy MSBuild command failed. No failing command or compiler diagnostic is available from these records.

The failure pattern affects all jobs, including independent React, API, MySQL, and legacy build jobs. This makes a common workflow-runner/service/repository Actions configuration issue a reasonable investigation target, but the available records do not identify its cause. Do not change application code or weaken test gates based on an assumed cause.

## Required recovery checks

1. In the repository's GitHub Actions UI, inspect repository Actions settings and any billing/usage or policy banner that prevents hosted runner allocation.
2. Confirm GitHub Actions is enabled for the repository and that the selected workflows are permitted to run on GitHub-hosted runners.
3. Inspect check-run annotations for the job-level failure reason; the connector currently exposes no annotation retrieval and job logs are unavailable.
4. Once runner allocation is restored, re-run the failed jobs for the current branch head.
5. Require normal step-level logs and green results for both modern and legacy workflows before treating the branch as CI-verified.

## Phase 3 guardrail

Until CI runs produce normal step logs and pass on the exact branch head, mark automated verification as BLOCKED. Do not merge PR #6, do not start Phase 4, and do not claim that tests pass. No production database, credentials, or customer data were accessed in this investigation.
