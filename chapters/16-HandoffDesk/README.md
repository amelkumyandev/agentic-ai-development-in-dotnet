# Chapter 16. When a second agent helps

A specialist offers Birch at 13:00. The source label is right. The directory entry under it says whiteboard, and the team needs a digital board. Which fact will the reviewer see?

[Review the proposal](Review.cs) · [Project](HandoffDesk.csproj) · [Results and screenshots](Comparison.md)

From this directory use the .NET 11 SDK. A first restore requires the locked packages in a cache or access to a package source. Use a writable temporary directory.

```powershell
dotnet restore --locked-mode
dotnet run -c Release
```

The starter gives the same altered proposal to two reviewers. The first trusts the records in the reply. The second compares those records with the originals. Birch is a recommendation. A write requires its own check.

Before running the suite, play [Round 16](Comparison.md). Draw one line from each admitted specialist to the original record behind the report. The `round` and `all` commands show the answer.

Run all 24 cases twice against the Release build above and compare the output. A new invocation resets the data and counters. Lab trials create private temporary stores, wait for child processes and remove their files on normal completion.

```powershell
dotnet run -c Release --no-build -- all
```

## Trace a single decision

Use the starter for `default`. Each additional command runs one case.

```powershell
dotnet run -c Release -- routes
dotnet run -c Release -- plan
dotnet run -c Release -- parallel
dotnet run -c Release -- handoff
dotnet run -c Release -- window
dotnet run -c Release -- cycle
dotnet run -c Release -- allowance
dotnet run -c Release -- owner
dotnet run -c Release -- exercise
dotnet run -c Release -- card
dotnet run -c Release -- submit
dotnet run -c Release -- cancel
dotnet run -c Release -- match
dotnet run -c Release -- cite
dotnet run -c Release -- origins
dotnet run -c Release -- majority
dotnet run -c Release -- round
dotnet run -c Release -- race
dotnet run -c Release -- settle
dotnet run -c Release -- processes
dotnet run -c Release -- resolve
dotnet run -c Release -- withdraw
dotnet run -c Release -- crash
```

- [Desk](Desk.cs) and [Review](Review.cs) use the same synthetic request, an exclusive time window and structured inventory. Count scripted turns, reads and writes separately.
- [Remote](Remote.cs) and [Wire](Wire.cs) send a small set of Agent-to-Agent messages through a local HTTP test handler. No network service is contacted. The fixture covers only the fields and transitions in the tests.
- [Votes](Votes.cs) separates the number of agreeing reports from the number of observations behind them.
- [Capacity](Capacity.cs) tests a shared allowance inside one process. [Lab](Lab.cs) and [LabStore](LabStore.cs) examine competing processes, missing evidence, withdrawal and an interrupted dispatch with local files. Deliberate interruptions happen in child processes. The parent checks their outcomes.

The scheduling examples use no live models, real invitations or booking credentials. The two coding clients in the recordings ran the same checks. These experiments measure no model quality or end-to-end latency.

## Replace the second specialist

Give each route one scripted turn. Mark where it spends the turn and where it reads the directory. Now allow two turns and file today’s correct Birch record under two misleading keys, Birch tomorrow and Oak today. Predict both results before running `exercise`. Keep the original reviewer in place for a wrong board and try a zero-turn budget. [Worked solution](Solution.md).

## Design lab IV. Parallel agents competing for one call

Prepare a handoff for the night shift. In `processes` and `crash`, count grants, calls and replies separately. Which entry would let the replacement spend the last call? In `resolve`, decide which record could settle a disagreement. In `withdraw`, move withdrawal across the instant the host releases the booking. Write down what you can tell the organizer in each order. [Compare the four lab cases](Comparison.md#whose-last-call-did-each-process-reserve).

## Verify from the repository root

Use PowerShell 7.3 or later. The first two commands build and compare. The last two preview the subscription requests. Read [Agent runs](../../AgentRuns.md) before requesting live execution.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 16
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 16 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 16 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 16 -Full
```

[All projects](../../README.md) · [Round 16 and evidence](Comparison.md) · [Worked solution](Solution.md) · [Chapter 17. Evaluate the whole task](../17-OutcomeLab/)
