# Chapter 19. What a correct outcome costs

Two routes answer A and B correctly. Both spend 0.24 fictional credits on those answers. Which one costs less once you include the work done for C?

[Play Round 19](Comparison.md) before running `round` or `all`. The contest uses cents and six tasks. Keep that invoice separate from the starter’s three requests in fictional credits.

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

- [Billing.cs](Billing.cs) separates submitted work from attempts. Try a duplicate success, a cache hit, a different agreement, a missing first token and a full channel. Compare retries and a run with no correct answers. Watch which arrivals stay in the denominator when you change the metric.
- [Cascade.cs](Cascade.cs) decides which drafts to keep using information available at decision time. It traces the error rate as coverage changes, freezes a rule on one set of examples and tests it on eight others. When the router escalates, the bill includes both proposals.
- [OffPolicy.cs](OffPolicy.cs) asks what another policy would cost using randomized decisions in an old log. It enumerates the sampling distribution in a small case, then asks whether the old router ever gave the proposed action a chance on that input.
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

## Exercise. What did the last retry buy?

Give C a third attempt on Fixed. Hold the arrival and finish times constant and add one call with 100 input and 10 output tokens. Record the charge and number of correct tasks. Now let every request time out with the same five calls. How would you quote a single price per correct task across both days? [Check the worked solution](Solution.md).

## Test the routing decision

For `holdout`, require seven correct outcomes out of eight, a 95th percentile wait of at most 90 ms and zero writes. Use `guard` to find a response that meets its own deadline yet blocks the release. Then open `variance`. When the old router requests review one time in four, can all sixteen possible two-row estimates miss the true cost and still average to it?

## Reproduce the comparison from the repository root

Use PowerShell 7.3 or later. The first two commands verify the project and compare all twenty cases with the recorded output. The last two preview the requests for Claude Code and ChatGPT Codex. See the [client guide](../../AgentRuns.md) for subscription use and the separate live execution step.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 19
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 19 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 19 -Full
```

The [side-by-side results](Comparison.md) separate the original blind prediction from the later execution of identical C# checks. A matching transcript establishes reproducibility for this fixture. It cannot establish which model is cheaper or faster.

[All projects](../../README.md) · [Round 19 and evidence](Comparison.md) · [Worked solution](Solution.md) · [Chapter 20. Release the scheduling assistant](../20-ReviewDesk/)
