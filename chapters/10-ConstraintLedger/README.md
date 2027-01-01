# Chapter 10. How context drifts during a run

The organizer asks for a meeting **starting before 15:00**. Birch offers 14:30 and 15:00. Will a shorter conversation preserve the difference? Try the [prediction round](Comparison.md) before the worked examples.

## Start here

From this directory use the .NET 11 SDK. [ConstraintLedger](ConstraintLedger.csproj) targets net11.0 and C# 15. The recorded runs use SDK 11.0.101, runtime 11.0.1, Release and Windows x64. The lock file fixes Microsoft.ML.Tokenizers and its Cl100kBase data at 2.0.0 and Microsoft.Bcl.Memory at 11.0.1. Restore may need network access. All comparisons run locally with invented records and scripted summaries. No client credentials, calendar, model service or earlier chapter state are needed.

```sh
dotnet restore --locked-mode
dotnet run -c Release
```

The starter prints the proposal and the corrected search for each summary. S1 admits only 14:30. S2 loses the time, so the draft also admits 15:00. The original U1 still excludes it. Inspect [the fields and the selector](Comparison.cs) and the [case dispatcher](Program.cs). Change the strict comparison in Starts to include equality in a working copy. The starter should fail. Undo the edit before continuing.

## One controlled change at a time

[Comparison.cs](Comparison.cs) distinguishes omission, substitution and softening. Removing U1 from the available file forces clarification. The source test even supplies a matching time from a directory, T6. In the exercise T5 instead supplies 16:00. IDs and sequence numbers are assigned by the host, unique within one task and stable on redelivery. There is no natural-language parser. A deadline applies on one local calendar day.

```sh
dotnet run -c Release -- drift
dotnet run -c Release -- window
dotnet run -c Release -- source
```

**Exercise.** Apply a new deadline from the organizer and ignore a conflicting note. Insert U4 with “Before two” and T5 with availability until four. Keep the original two starts. Predict both the number of candidates and the number of requests when the organizer instruction is unavailable. Then compare your implementation with the [worked solution](Solution.md).

[Ledger.cs](Ledger.cs) compares delivery orders, rebuilds requests, records calls to a local directory and rechecks the current rule. Each test starts from a fresh fixture. The last command calculates the prediction answer independently.

```sh
dotnet run -c Release -- exercise
dotnet run -c Release -- revision
dotnet run -c Release -- request
dotnet run -c Release -- dispatch
dotnet run -c Release -- pairs
dotnet run -c Release -- round
```

## A room with two names

[Lookup.cs](Lookup.cs) asks about the room called Alder on 20 April 2026. It became Birch on 1 May. Was D4 in that room on 5 May? The directory has one alias and one equipment assignment. A1 and I1 refer to the same room, R7. Each interval excludes its end date. The limit of 53 cl100k_base tokens applies to the combined question and evidence string, including line feeds. Searches count separately. The application uses the structured rows to decide what they support. It never asks a model to read them.

```sh
dotnet run -c Release -- hops
dotnet run -c Release -- interval
dotnet run -c Release -- budget
dotnet run -c Release -- compress
dotnet run -c Release -- reopen
dotnet run -c Release -- position
```

The position control returns to U4 and moves it in a fixed set of nine turns. [Claims.cs](Claims.cs) then isolates two stages of the board answer. Substitute verified evidence, swap the citations, follow two reports to their original records and withdraw one source. A question mark means that this evidence leaves the answer open.

```sh
dotnet run -c Release -- replay
dotnet run -c Release -- support
dotnet run -c Release -- roots
dotnet run -c Release -- withdraw
```

## Reset and verify

Run again to reset all in-memory state. No files or bookings are written by the examples. Exit 0 means all selected assertions passed, including the deliberately wrong results. An unknown mode exits 2.

```sh
dotnet run -c Release -- all
```

From the repository root in PowerShell 7, build and replay all twenty comparisons against the [recorded results](Comparison.md). The last two commands preview the same instruction without starting either subscription session. See the [client run guide](../../AgentRuns.md) before choosing live execution.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 10
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 10 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 10 -Full
```

[All chapters](../../README.md)    [Next chapter. Memory across sessions](../11-PreferenceStore/)
