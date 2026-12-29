# AGENTS.md — STONKO

## Priorities

- Implement the user's goal end to end. Prefer working software over plans, proposals or scaffolding.
- Work **as autonomously and token-efficiently as possible**.
- Work in **the largest safe steps possible and the smallest steps necessary**.
- Preserve correctness, reliability, performance and existing functionality. Never sacrifice verification or data safety to save tokens.

## Source of truth

- Read `GDD.md` before implementing game mechanics; follow its confirmed decisions.
- Treat open design questions and proposals in the GDD as non-binding. Choose reversible, sensible defaults where necessary and document meaningful assumptions.
- Use `MECHANICS.md` as the living idea catalog for licenses, consumables, characters, dice, boards, properties, infrastructure, bosses, synergies and additional mechanics. Read only relevant sections when designing or implementing related systems.
- Ideas in `MECHANICS.md` are non-binding until selected and approved or explicitly requested for implementation. Do not implement the entire catalog automatically. Confirmed GDD rules take precedence; maintain the catalog as new ideas emerge, and transfer approved decisions into the GDD or an approved specification.
- Keep the GDD aligned with subsequent user-approved design changes.
- Follow the user's latest explicit instructions when they supersede older decisions.

## Autonomous execution

- Inspect only relevant files, interfaces, dependencies and existing tests.
- For substantial work, use a short internal plan; do not turn the plan into an approval gate.
- Proceed continuously through implementation, integration, tests and fixes. Do not stop after analysis, planning, or partial implementation when the remaining work is feasible.
- Bundle related changes into coherent, substantial implementation batches. Split work only for genuine dependencies, complexity, debugging, risk or verification.
- Resolve routine ambiguities independently using existing conventions and the GDD. Ask only when a decision materially changes product direction, is irreversible, requires unavailable access, or cannot be safely inferred.
- Fix directly related defects discovered during implementation. Avoid unrelated refactors and scope creep.
- Respect required approvals, branch protections and user restrictions. Never bypass them.

## Token efficiency

- Use concise, targeted searches and bounded file reads. Avoid broad repository dumps, repeated reads and excessive command output.
- Reuse verified knowledge, existing code and established patterns instead of rediscovering or rewriting them.
- Batch independent tool operations where safe. Prefer efficient tools and scripts for repetitive tasks.
- Inspect relevant diffs and test failures rather than repeatedly printing complete files.
- Avoid redundant plans, explanations, status messages, documentation and speculative alternatives.
- Keep user-facing updates brief and meaningful; follow any required progress-reporting cadence.
- Use additional agents only when explicitly authorized and when independent parallel work provides a clear net benefit.

## GitHub Actions — runner-first execution

- Offload all suitable automated work to GitHub Actions runners whenever feasible: builds, unit/integration/regression tests, simulations, benchmarks, static analysis, packaging and artifact generation. Prefer CI over consuming agent tokens/time on routine execution.
- Reuse or add focused, reproducible workflows; batch checks, cache dependencies, and parallelize independent jobs where useful. Respect runner quotas, costs, credentials and approval requirements.
- Push the relevant changes to the appropriate branch and trigger or rely on the corresponding workflow. Continue independent work while runners execute; inspect concise job summaries and only relevant failure logs or artifacts.
- Avoid duplicating CI work locally unless needed for focused debugging, faster feedback or verification unavailable in CI. Verify results against the exact commit; never treat queued/running jobs as passed. Report pending, failed or unavailable checks honestly.

## Engineering

- Favor simple, maintainable, data-driven designs and reusable game systems over hardcoded per-item logic.
- Separate deterministic game rules and state from rendering, audio and input.
- Prioritize low CPU/RAM usage, minimal unnecessary allocations and wakeups, and responsive gameplay without compromising functionality or quality.
- Keep assets and presentation original. Do not copy existing games' artwork, text, music or proprietary layouts.
- Follow existing project conventions; minimize dependencies and unnecessary abstraction.
- Preserve save compatibility where applicable. Handle migrations explicitly and safely.

## Verification and completion

- Run relevant builds, tests and checks through GitHub Actions wherever possible after coherent implementation batches; use focused local checks only when justified. Require broader regression checks before completion.
- Add or update tests for changed behavior, especially game rules, economy, deterministic randomness and progression.
- Fix failures caused by the work. Never claim tests passed if they were not run or did not pass.
- Review the final diff for correctness, unintended changes and missing integration. Do not overwrite unrelated user changes.
- When requested to commit or push, use descriptive commits and verify the resulting repository state. Do not force-push or perform destructive Git operations without explicit authorization.
- Finish with a short summary of implemented changes, verification results and any remaining blockers or material assumptions. Do not claim incomplete work is complete.
