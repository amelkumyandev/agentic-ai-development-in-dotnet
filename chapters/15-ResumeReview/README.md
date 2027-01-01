# Chapter 15. Resume a long-running workflow

The worker has stopped. Its checkpoint says Pending. Is there already a booking? Predict the number of receipts before you read the answer.

[Start in Scenarios.cs](Scenarios.cs) · [Project](ResumeReview.csproj) · [Compare the runs](Comparison.md)

Use the .NET 11 SDK and a writable temporary directory. From this folder restore the locked packages and run the starter. The first restore needs a package source or an existing cache.

```powershell
dotnet restore --locked-mode
dotnet run -c Release
```

[Crash.cs](Crash.cs) starts a separate .NET process. Exit 37 is intentional in the interrupted trials. The parent checks the exit, the saved phase and the receipts before it attempts recovery. Look at both the answer and the count. Blind recovery can report Expired for a move that already happened. In this deliberately permissive service every submission adds a row.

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

[Journal.cs](Journal.cs) uses two local SQLite files. Recovery assumes one writer and a definitive read unless the case says otherwise. A local process exit between statements cannot tell us what a remote request still in flight will do. [Replay.cs](Replay.cs) drives a real Durable Task executor with supplied events and times. [Fences.cs](Fences.cs) pauses a worker at a chosen point. [Saga.cs](Saga.cs) models separate services in memory. [Decisions.cs](Decisions.cs) reopens SQLite state under six scripted orders. The counts describe these schedules.

**Exercise** Keep format 2. Permit a new submission only under policy 7. An absent or older policy must hold the request for review. Explain why an exact receipt can still settle a past operation. [Check your solution](Solution.md).

## Verify from the repository root

Use PowerShell 7.3 or later. The first two commands build and compare. The last two preview the client tasks. See [Agent runs](../../AgentRuns.md) before requesting any live execution.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 15
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 15 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 15 -Full
```

[All chapter projects](../../README.md) · [Next chapter. When a second agent helps](../16-HandoffDesk/)
