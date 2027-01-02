# Chapter 18. Investigate a failed run

M7 and M8 lose their replies. A lookup confirms a change. Can you tell which organizer to notify?

[Starter](Investigation.cs) · [Project](RunTrace.csproj) · [Twenty comparisons](Comparison.md) · [Worked exercise](Solution.md)

From this directory use the .NET 11 SDK. The first restore needs the locked packages in the cache or a reachable package source. The project uses C# 15 and OpenTelemetry 1.22.0. No calendar, model account or telemetry backend is needed.

```powershell
dotnet restore --locked-mode
dotnet run -c Release
```

The starter holds both asynchronous lookups until both moves have ended. It records two real traces in process. It then constructs a particular delivery order from their spans. Identify M7's earliest defensible confirmation. Change only the parent in the matching lookup and try again.

## Follow the investigation

Each case has a fresh set of synthetic inputs and throws on a failed assertion. Use the starter for `default`. Before using `round` or `all`, make your [Round 18 prediction](Comparison.md). Draw a separate line for each parallel branch. Both commands print the answer. After building, run the full suite twice to check that fresh collectors give the same results.

```powershell
dotnet run -c Release --no-build -- all
```

Select any one comparison below. The last ten investigate a different room decision and overlap between required reads. The durations are inputs in milliseconds, independent of machine speed.

```powershell
dotnet run -c Release -- identity
dotnet run -c Release -- listener
dotnet run -c Release -- telemetry
dotnet run -c Release -- privacy
dotnet run -c Release -- metrics
dotnet run -c Release -- retries
dotnet run -c Release -- rerun
dotnet run -c Release -- diagnosis
dotnet run -c Release -- exercise
dotnet run -c Release -- capture
dotnet run -c Release -- gaps
dotnet run -c Release -- fidelity
dotnet run -c Release -- recompute
dotnet run -c Release -- intervene
dotnet run -c Release -- causes
dotnet run -c Release -- links
dotnet run -c Release -- waits
dotnet run -c Release -- overlap
dotnet run -c Release -- round
```

| File | What to compare |
| --- | --- |
| [Investigation.cs](Investigation.cs) | Narrow the evidence by operation, trace and parent. Remove a listener, change a provider subscription, test private titles and reconcile attempts with writes. |
| [Replay.cs](Replay.cs) | Reproduce the wrong booking under the original rule before changing the note, the rule or both. Check what happens when a form field disappears. |
| [Timing.cs](Timing.cs) | Identify the required waits, account for overlapping intervals and challenge both coding tools in Round 18. |
| [Program.cs](Program.cs) | Select one case or run all twenty. The harness checks each full transcript independently. |

The booking calls, inputs, history and calendar are local fixtures. The listener, meter, activities and OpenTelemetry processor run for real. This experiment assumes a standalone console process with no extra instrumentation. It deliberately omits private titles from output. A diagnostic trace cannot authorize a new move.

## Exercise. Deliver the missing lookup

Keep M7’s run as your reference. Deliver its lost reply, M8’s confirmation, M7’s confirmation, a copy of that confirmation and a conflicting rejection. What can you tell M7’s organizer after each observation? Reverse the sequence on paper. Which answers change? [Check the worked solution](Solution.md).

## Reconstruct the decision

In `causes`, cover the two middle digits in each four-digit result. Can you decide whether the note or the rule needs repair? Uncover each digit separately. Then try `waits` and `overlap` with a timeline. Mark when each input arrives and when the host can actually combine the results. [Compare the advanced cases](runs/paired-advanced.txt) after playing Round 18.

## Verify from the repository root

In PowerShell 7.3 or later the first two commands build and check the local project. The last two preview the requests to the subscription clients. See the [client instructions](../../AgentRuns.md) before any live run.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 18
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 18 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 18 -Full
```

[All projects](../../README.md) · [Round 18 and evidence](Comparison.md) · [Worked solution](Solution.md) · [Chapter 19. What a correct outcome costs](../19-AgentLoad/)
