# AgentLoad · Chapter 19

Two routes answer A and B correctly. Both spend 0.24 fictional credits on those answers. Which one costs less once you include the work done for C?

## Start in this directory

Use the .NET 11 SDK. The project targets net11.0 and C# 15. The reference run used Windows x64, SDK 11.0.101, .NET 11.0.1 and Release. This project has no external package dependencies.

```powershell
dotnet restore
dotnet run -c Release
```

Read the columns in order, Fixed then Adaptive. First compare the two values after `omit`. Next compare the values after `all`. Keep the number of correct tasks fixed while you explain the change.

```powershell
dotnet run -c Release --no-build -- all
```

Run that last command twice. Each process constructs fresh examples in memory. All twenty checks should exit together with code zero and print identical results. An invariant failure stops the run. The C# project needs no accounts, network service or model credentials. All prices, timings, traffic, decisions and outcomes in the exercises are supplied data. The program does no live load testing.

## Follow one question at a time

- [Billing.cs](Billing.cs) separates submitted work from attempts. Try a duplicate success, a cache hit, a different agreement, a missing first token and a full channel. Compare retries and a run with no correct answers. Take Round 19 before opening the [worked exercise](Solution.md).
- [Cascade.cs](Cascade.cs) decides which drafts to keep using information available at decision time. It traces the error rate as coverage changes, freezes a rule on one set of examples and tests it on eight others. Cost includes both proposals.
- [OffPolicy.cs](OffPolicy.cs) asks what another policy would cost using randomized decisions in an old log. It enumerates the sampling distribution in a small case, then shows why an action that never occurred can prevent identification.
- [Program.cs](Program.cs) selects a case and fixes numeric formatting. [AgentLoad.csproj](AgentLoad.csproj) specifies the build settings.

The starter takes no argument. To run a single follow-up, pick one line.

```powershell
dotnet run -c Release -- workload
dotnet run -c Release -- usage
dotnet run -c Release -- rates
dotnet run -c Release -- latency
dotnet run -c Release -- queue
dotnet run -c Release -- retries
dotnet run -c Release -- zero
dotnet run -c Release -- round
dotnet run -c Release -- exercise
dotnet run -c Release -- signals
dotnet run -c Release -- coverage
dotnet run -c Release -- threshold
dotnet run -c Release -- curve
dotnet run -c Release -- charges
dotnet run -c Release -- holdout
dotnet run -c Release -- guard
dotnet run -c Release -- weights
dotnet run -c Release -- variance
dotnet run -c Release -- support
```

## Reproduce the comparison from the repository root

Use PowerShell 7.3 or later. The first two commands verify the project and compare all twenty cases with the recorded output. The last two preview the requests for Claude Code and ChatGPT Codex. See the [client guide](../../AgentRuns.md) for subscription use and the separate live execution step.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 19
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 19 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 19 -Full
```

The [side-by-side results](Comparison.md) separate the original blind prediction from the later execution of identical C# checks. A matching transcript establishes reproducibility for this fixture. It cannot establish which model is cheaper or faster.
