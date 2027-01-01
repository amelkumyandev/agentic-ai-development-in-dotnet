# Chapter 20 · Release the scheduling assistant

One meeting, two eligible rooms. The organizer wants the earliest one. Can you prove which operation the calendar accepted after its reply disappeared?

## Run the example

Start here with the .NET 11 SDK. The [project](ReviewDesk.csproj) uses C# 15, net11.0 and no external packages. The reference run used Windows x64, SDK 11.0.101, runtime 11.0.1 and Release.

```powershell
dotnet restore
dotnet run -c Release
```

Oak has the right equipment. Compare its time with Birch. Check which operation the replacement host can confirm. Before revealing the contest results, try the [eight-event question](Final.txt).

```powershell
dotnet run -c Release --no-build -- all
```

Run the last command twice to check the reset. The [console entry point](Program.cs) fixes numeric formatting and calls all 24 cases in order. Each case owns its state. A failed invariant stops the process. The service and pending entry survive a simulated host replacement inside the process. Exiting resets both.

- [Release.cs](Release.cs) checks feasibility against earliest selection, versions, permission, timeouts, recording a pending operation and the [retry exercise](Solution.md).
- [Studies.cs](Studies.cs) separates language errors from stale facts. It tests leakage across meeting series, a bounded pilot, a change in demand and when to reopen writes. Training examples and model outputs are supplied by the fixture. No model is trained.
- [Lab.cs](Lab.cs) grades three histories, tracks a changed tool choice and checks whether a routing estimate is supported.
- [Finish.cs](Finish.cs) checks every ordering of the eight events. Run it after making your own prediction.

No tests contact a model, directory or calendar. A write means changing the simulated calendar. The times, release identifiers, charges and policies belong to these examples. None constitute measured service performance or a deployed configuration.

## Build and test an isolated release package

Use this optional check in the project directory. It publishes locally. Use the same installed .NET 11 runtime to run both copies. Inspect both the exit code and the transcript.

```powershell
dotnet publish -c Release --no-restore -o bin/rehearsal
dotnet bin/rehearsal/ReviewDesk.dll all
```

## Follow a single case

The starter takes no argument. Choose one follow-up from this list.

```powershell
dotnet run -c Release -- versions
dotnet run -c Release -- build
dotnet run -c Release -- path
dotnet run -c Release -- expiry
dotnet run -c Release -- shadow
dotnet run -c Release -- exposure
dotnet run -c Release -- rollback
dotnet run -c Release -- exercise
dotnet run -c Release -- round
dotnet run -c Release -- diagnose
dotnet run -c Release -- facts
dotnet run -c Release -- tuning
dotnet run -c Release -- leakage
dotnet run -c Release -- bundle
dotnet run -c Release -- canary
dotnet run -c Release -- stop
dotnet run -c Release -- recheck
dotnet run -c Release -- probes
dotnet run -c Release -- resume
dotnet run -c Release -- order
dotnet run -c Release -- mix
dotnet run -c Release -- router
dotnet run -c Release -- finish
```

## Reproduce both clients’ checks

Use PowerShell 7.3 or later from the repository root. The first two commands prepare and check the project. The last two preview the separate client requests. Review the [client instructions](../../AgentRuns.md) before using subscription allowances.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 20
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 20 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 20 -Full
```

The [comparison guide](Comparison.md) shows results with and without each check, the recorded tool events, accessible transcripts and the release decision. The [contest](../../Contest.md) awards points only for the separate blind answers.
