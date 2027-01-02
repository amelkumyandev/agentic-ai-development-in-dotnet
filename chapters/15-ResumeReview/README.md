# Chapter 15. Resume a long-running workflow

The worker has stopped. Its checkpoint says Pending. Is there already a booking? Predict the number of receipts before you read the answer.

[Play Round 15](Comparison.md) before `round` or `all`. Track the largest accepted fence after each arrival.

[Start in Scenarios.cs](Scenarios.cs) · [Project](ResumeReview.csproj) · [Compare the runs](Comparison.md)

Use the .NET 11 SDK with `dotnet` on `PATH`, a writable temporary directory and permission to launch a child process. [ResumeReview](ResumeReview.csproj) targets `net11.0` and C# 15. From this directory restore the locked packages and run the starter. The first restore needs a package source or an existing cache.

```powershell
dotnet restore --locked-mode
dotnet run -c Release
```

[Crash.cs](Crash.cs) starts a separate .NET process. Exit 37 is intentional for the interrupted **child**. The parent checks the exit, the saved phase and the receipts before recovery. In Chapter 14 a matching operation could return a saved decision. This service deliberately appends a row on every submission. Record how many receipts already existed and how many the restarting worker added. Can it report `Expired` even if the move succeeded?

Run all twenty comparisons using the build above. Start a fresh invocation to reset. Temporary files belong to the individual trials and are removed on normal completion. No calendar account, cloud resource or model is required.

```powershell
dotnet run -c Release --no-build -- all
```

## Change one condition

Use the starter for `default`. Run any of the following here. The first nine commands change what the worker knows at restart. The next five cover replay, stale workers and the prediction round. The last five examine a corrective booking, a delivered notice and three competing decisions.

```powershell
dotnet run -c Release -- state
dotnet run -c Release -- checkpoint
dotnet run -c Release -- receipts
dotnet run -c Release -- conflict
dotnet run -c Release -- wait
dotnet run -c Release -- consent
dotnet run -c Release -- schema
dotnet run -c Release -- exercise
dotnet run -c Release -- choice
dotnet run -c Release -- clock
dotnet run -c Release -- activity
dotnet run -c Release -- lease
dotnet run -c Release -- targets
dotnet run -c Release -- round
dotnet run -c Release -- restore
dotnet run -c Release -- compensate
dotnet run -c Release -- race
dotnet run -c Release -- duplicate
dotnet run -c Release -- orders
```

[Journal.cs](Journal.cs) uses two local SQLite files. Recovery assumes one writer and a definitive read unless the case says otherwise. A local exit between statements cannot settle the fate of a remote request still in flight. [Replay.cs](Replay.cs) drives the Durable Task Core 3.11.3 executor with supplied events and times. [Fences.cs](Fences.cs) pauses a worker just before its writes. [Saga.cs](Saga.cs) models separate services in memory.

In [Decisions.cs](Decisions.cs), `A` is approval, `W` withdrawal and `T` timeout. Before `orders`, try `WTA` with all three handlers reading Pending before any write. Predict the saved decision, the change log and each handler’s reply. Which observation would you lose by inspecting only the final row?

**Exercise.** Keep schema 2 and a pending M7 under policy 6. A new submission now requires policy 7. Try two ledgers you may inspect. One proves there is no move. The other has one exact receipt. For each, predict the outcome, final number of receipts and number added by this worker. Repeat with no saved policy and with policy 7 on the empty ledger. [Check your solution](Solution.md).

## Verify from the repository root

Use PowerShell 7.3 or later. The first two commands build and compare. The last two preview the client tasks. See [Agent runs](../../AgentRuns.md) before requesting any live execution.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 15
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 15 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 15 -Full
```

[All projects](../../README.md) · [Round 15 and evidence](Comparison.md) · [Worked solution](Solution.md) · [Chapter 16. When a second agent helps](../16-HandoffDesk/)
