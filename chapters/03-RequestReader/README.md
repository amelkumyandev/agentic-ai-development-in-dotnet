# Chapter 3. From a chat response to a C# value

An organizer confirms a digital board from 13:00 to 14:00. The reply gives noon as the end. Does the host blame inventory, ask for a correction or start a search? Predict the call count before running the starter.

[Play Round 03](Comparison.md) before inspecting the search results.

## Run locally

From this directory use the .NET 11 SDK. The project targets net11.0 and C# 15. Restore the locked Microsoft.Extensions.AI.Abstractions 11.1.0 package once. No model account is needed. All replies, ranked choices, inventory records, percentages and losses are synthetic.

```sh
dotnet restore --locked-mode
dotnet run -c Release
```

The default example holds each reply fixed while the fields, domain and confirmation checks get progressively stronger. Compare `reversed` with `wrong board`. Both can produce `No match`. Which extra fact lets the host stop each search? Run one study at a time or run the complete suite with the last command.

```sh
dotnet run -c Release -- messages
dotnet run -c Release -- fields
dotnet run -c Release -- values
dotnet run -c Release -- completion
dotnet run -c Release -- replay
dotnet run -c Release -- grammar
dotnet run -c Release -- evidence
dotnet run -c Release -- calibrate
dotnet run -c Release -- dates
dotnet run -c Release -- pipeline
dotnet run -c Release -- all
```

| Start here | Follow the value |
| --- | --- |
| [Program.cs](Program.cs) | Launch a single mode. Compare the three inventory checks with one complete scripted response. |
| [Exchange.cs](Exchange.cs) | Inspect roles, request a named schema, check the response envelope, cancel a pending call, replay an exact match and run the final search. |
| [WindowReader.cs](WindowReader.cs) | Reject unexpected fields, keep null distinct from omission and project a decision into a search or a reason to stop. |
| [BoundaryCases.cs](BoundaryCases.cs) | Change one rule, try midnight, check the default union and test the UTC exercise. |
| [Decoding.cs](Decoding.cs) | Step through a tiny language, hide two room codes and score the evidence behind each answer. |
| [Calibration.cs](Calibration.cs) | Choose a threshold on eight development rows. Pay for mistakes and questions on eight separate rows. |

## Reproduce both coding tools

See [the comparison guide](Comparison.md) for the local recordings, both clients’ command results, transcripts and the score for Round 03. From the repository root, build and run the starter first. The second command runs all eleven local comparisons using that build. The last two preview the requests.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 3
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 3 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 3 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 3 -Full
```

For a live coding session first read the [conditions for subscription runs](../../AgentRuns.md). The coding tool starts the program. It never chooses the fixture's room. The separate [prediction contest](../../Contest.md) gives each entrant the same decision and count to predict.

## Break a check and reset

In a disposable checkout change the interval comparison in [WindowReader.cs](WindowReader.cs) from `>=` to `>`. Run the fields mode. The equal-time case must fail. Restore the comparison and rebuild before using any command that skips the build. Each run creates new fixtures and leaves the calendar untouched. An invalid mode returns 2. A failed assertion stops the run.

## Exercise

Accept an explicitly dated slot only on 2026-12-30 in UTC. Keep the ordinary undated path working. Neither a bare date nor a bare zone supplies both facts. Predict the number of queries built and inventory calls made by `dates` under both policies. Change the day to the 31st and remove the zone. Which error appears first? Check the [worked solution](Solution.md).

[All projects](../../README.md) · [Round 03 and evidence](Comparison.md) · [Worked solution](Solution.md) · [Chapter 4. Build a bounded agent loop](../04-BoardFinder/)
