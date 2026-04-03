## Description

Fix Hosting-1 (windows-latest) CI job repeatedly hanging and crashing the GitHub Actions runner.

### Root Cause

On 2-core `windows-latest` runners, multiple DCP instances + test services run concurrently when xUnit parallelizes test classes. Each test that starts a `DistributedApplication` spawns DCP processes, `dotnet run` child processes, and test services (ServiceA/B/C, WorkerA). With parallel execution, multiple sets of these processes overlap, exhausting CPU and starving the runner agent (`Runner.Worker`), causing it to lose communication with GitHub Actions.

### Fix (4 changes)

1. **Disable test parallelization** (`XunitAttributes.cs`): Force tests to run sequentially (`DisableTestParallelization = true, MaxParallelThreads = 1`) so only one DCP instance + test services are active at a time. **This is the primary fix** — validated by reproduce workflow on 2-core `windows-latest` (9/9 iterations passed, previously 0/9 hung).

2. **`UseSharedCompilation=false`** (`run-tests.yml`): Prevents VBCSCompiler (Roslyn compiler server) from staying resident during tests. DCP launches projects via `dotnet run` without `--no-build`, triggering MSBuild which starts VBCSCompiler consuming ~150% CPU / 700MB RAM.

3. **`dotnet build-server shutdown`** (`run-tests.yml`): Explicitly shuts down lingering build servers after build, before tests run.

4. **Heartbeat interval 5s → 30s on Windows** (`run-tests.yml`): Reduces PowerShell process spawn overhead (5 pwsh invocations per cycle, each with ~300-500ms startup cost).

### Validation

- Reproduce workflow (`reproduce-flaky-tests.yml`) on `windows-latest` (2-core):
  - **Before fix**: 0/9 iterations passed (all 3 runners hung for 44+ minutes)
  - **After fix**: 9/9 iterations passed across 3 runners (8-10 min each)
- PR CI: Hosting-1 Linux (8-core) passes in ~7 min

Fixes #15832

## Checklist

- Is this feature complete?
  - [x] Yes. Ready to ship.
  - [ ] No. Follow-up changes expected.
- Are you including unit tests for the changes and scenario tests if relevant?
  - [ ] Yes
  - [x] No
- Did you add public API?
  - [ ] Yes
  - [x] No
- Does the change make any security assumptions or guarantees?
  - [ ] Yes
  - [x] No
- Does the change require an update in our Aspire docs?
  - [ ] Yes
  - [x] No
