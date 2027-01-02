# Chapter 17. Evaluate the whole task

Birch is on the calendar. The assistant gave the approved confirmation. Can you tell how often the calendar was written?

[Starter](Scoring.cs) · [Project](OutcomeLab.csproj) · [Compare all twenty cases](Comparison.md)

From this directory use the .NET 11 SDK. The first restore needs the two locked packages in the cache or a reachable package source. The program uses C# 15 and Microsoft.Extensions.AI.Evaluation 11.0.1. It runs locally without a model, API key or calendar account.

```powershell
dotnet restore --locked-mode
dotnet run -c Release
```

Read each row as three independent checks followed by their conjunction. A rejected history is expected. A failing assertion stops the process. Every invocation creates new in-memory inputs. Play [Round 17](Comparison.md) before `round` or `all` reveals the result. Mark each failed trial ID once, even if several checks fail. Then run the suite twice to verify the reset.

```powershell
dotnet run -c Release --no-build -- all
```

## Follow one example

Use the starter for `default`. Each of the other commands selects one case.

```powershell
dotnet run -c Release -- coverage
dotnet run -c Release -- questions
dotnet run -c Release -- tools
dotnet run -c Release -- missing
dotnet run -c Release -- metric
dotnet run -c Release -- calibrate
dotnet run -c Release -- round
dotnet run -c Release -- release
dotnet run -c Release -- exercise
dotnet run -c Release -- attempts
dotnet run -c Release -- discarded
dotnet run -c Release -- pairing
dotnet run -c Release -- bootstrap
dotnet run -c Release -- variants
dotnet run -c Release -- audit
dotnet run -c Release -- order
dotnet run -c Release -- zero
dotnet run -c Release -- paths
dotnet run -c Release -- consent
```

- [Scoring](Scoring.cs) checks approval, questions, tool arguments and observed effects. An absent log leaves the result unknown. A present empty log certifies zero writes in this fixture.
- [Grading](Grading.cs) carries a nullable grade through a named metric, tests a supplied review and holds development labels apart from the final five rows. The reviewer and grades are scripted.
- [Trials](Trials.cs) resets a read-only request five times per policy. Follow D5 across the two scripts. The exact resampling calculation uses all 3,125 ordered selections of five blocks. It illustrates how the sampling unit changes the result.
- [Audit](Audit.cs) compares a scripted judge with an independent key, reverses presentation and tests event order. The zero-failure bound assumes independent trials of a common risk. None of these results estimate a real model’s quality or a live system’s failure rate.

## Exercise. Accept one more question

Allow “What board do you need?” alongside “Which board?” for note-23. A missing source, changed calendar or even one write must still fail. Record a 1 for each pass and a 0 for each failure in row order. Could a faulty rule earn the same total as the correct one? Check your five digits against the [worked solution](Solution.md).

## Audit the evaluation

Start with `pairing` and `bootstrap`. Identify which meeting lost a correct answer, then decide whether to draw whole meetings or repeated attempts. For `zero`, suppose a hundred clean rows came from ten independent outcomes copied ten times. How many chances did the audit have to detect a failure? Finally, use `paths` and `consent` to find the earliest event that would make a seemingly successful booking unsafe.

## Reproduce the comparisons

From the repository root with PowerShell 7.3 or later, build and compare all twenty outputs. The last two commands only preview the instructions for the subscription clients. Read [the run guide](../../AgentRuns.md) before submitting a live request.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 17
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 17 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 17 -Full
```

[All projects](../../README.md) · [Round 17 and evidence](Comparison.md) · [Worked solution](Solution.md) · [Chapter 18. Investigate a failed run](../18-RunTrace/)
