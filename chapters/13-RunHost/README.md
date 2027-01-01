# Chapter 13. Hosting a run in ASP.NET Core

When the first caller stops reading, who still owns the directory lookup? The starter opens a real HTTP connection on the loopback interface and checks the result at both ends. The scheduling assistant reads a synthetic directory. No model credentials or external service are needed.

## Start in this directory

Use the .NET 11 SDK with the ASP.NET Core shared framework. RunHost targets net11.0 and C# 15. Allow a local listener on a dynamically assigned loopback port. Each scenario starts with fresh state.

```shell
dotnet restore --locked-mode
dotnet run -c Release
```

[Loopback.cs](Loopback.cs) starts two Kestrel hosts in turn. Keep one slow lookup open, issue the competing request, then close the unfinished response. Expect 200 with three events at two slots and 429 with an empty body at one. [Comparison.cs](Comparison.cs) checks both responses and the next successful read. The two generated identifiers vary. Within each group the three records must share one identifier.

## The request and the worker

[Program.cs](Program.cs) selects the case. [Ownership.cs](Ownership.cs) isolates a scope, the meaning of a complete stream, cancellation, cleanup, handoff and a misleading sequential test. These are smaller in-process tests. The exercise uses the real server again. Predict the difference between closing the reader and expiring only the slow operation before opening the [worked solution](Solution.md).

```shell
dotnet run -c Release -- scope
dotnet run -c Release -- stream
dotnet run -c Release -- abort
dotnet run -c Release -- cleanup
dotnet run -c Release -- worker
dotnet run -c Release -- capacity
dotnet run -c Release -- exercise
dotnet run -c Release -- signals
dotnet run -c Release -- round
```

## Pressure, admission and replay

[Pressure.cs](Pressure.cs) connects a scripted producer to a bounded channel. [Fairness.cs](Fairness.cs) divides permits and queue space between two synthetic tenants. Its ticks are assigned costs. [Scale.cs](Scale.cs) models competing hosts and a scheduling policy. [Replay.cs](Replay.cs) tests how a viewer reconnects to records already in memory. No durable store, external provider or distributed coordinator is involved.

```shell
dotnet run -c Release -- buffer
dotnet run -c Release -- receipt
dotnet run -c Release -- tenants
dotnet run -c Release -- queue
dotnet run -c Release -- cancellation
dotnet run -c Release -- quota
dotnet run -c Release -- starvation
dotnet run -c Release -- resume
dotnet run -c Release -- expiry
dotnet run -c Release -- identity
```

## Reset and verify

Use a new process for each replay. The program owns and closes its clients, listeners, scopes and in-memory state. Run this twice. Compare the identifiers by first appearance and all other output exactly. A failed assertion exits unsuccessfully.

```shell
dotnet run -c Release -- all
```

From the repository root run the chapter build and comparison checks. The last two commands preview the prompts without starting either client. See [subscription controls](../../AgentRuns.md) before requesting live execution.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 13
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 13 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 13 -Full
```

[Comparisons, screenshots and output](Comparison.md)
