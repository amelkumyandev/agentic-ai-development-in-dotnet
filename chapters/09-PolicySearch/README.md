# Chapter 9. Retrieve evidence the user may see

“Can I write on the board in Birch with a pen?” Start with a search for a digital board in B17. The highest score belongs to a South policy. The highest-scoring note available to the North employee mentions an electronic display. What evidence would settle the question about the pen? Follow the difference between a search hit, a delivered passage and a supported answer. [Try Round 09 and compare both coding clients](Comparison.md).

## Start in this directory

Use the .NET 11 SDK. This project uses C# 15, the shared framework and invented records. It needs no packages, hosted search, model credentials or data from earlier chapters.

```sh
dotnet run -c Release
```

In the X row, ranking the three inputs before checking visibility discards P4. Both paths reject X for the final answer. Filtering first lets P4 win. The strings after the slash identify every passage scored. [Program.cs](Program.cs) selects the case. [Comparison.cs](Comparison.cs) contains the first search.

## Is the passage usable?

The examples use North and 4 June 2026. Effective intervals include their first day and exclude their end. Vectors, query coordinates and the 0.9 cutoff are teaching inputs. [Evidence.cs](Evidence.cs) records what reaches a simulated recipient. Its strict answer policy accepts an exact quoted sentence. A display alone never establishes pen support.

```sh
dotnet run -c Release -- dates
dotnet run -c Release -- chunk
dotnet run -c Release -- literal
dotnet run -c Release -- cutoff
dotnet run -c Release -- exercise
dotnet run -c Release -- deliver
dotnet run -c Release -- cite
dotnet run -c Release -- judge
dotnet run -c Release -- round
```

**Exercise.** Add a second eligible policy with the same score. Prefer the latest effective date on ties. Keep the identifier as the last ordering key. Predict the results for a future policy and a weaker match before running exercise. [Worked solution](Solution.md).

## Search and follow-up

[GraphStudy.cs](GraphStudy.cs) constructs one small hierarchical navigable small world (HNSW) graph. Both query widths use the same graph. Compare with the exhaustive scan, then score against the topic assigned before generating each vector. [Fusion.cs](Fusion.cs) combines ranked lists. [FollowUp.cs](FollowUp.cs) spends at most three searches on the missing fact or a possible contradiction.

```sh
dotnet run -c Release -- exact
dotnet run -c Release -- graph
dotnet run -c Release -- effort
dotnet run -c Release -- relevance
dotnet run -c Release -- fusion
dotnet run -c Release -- duplicate
dotnet run -c Release -- rerank
dotnet run -c Release -- narrow
dotnet run -c Release -- contradict
dotnet run -c Release -- trace
```

Read [`graph`](runs/graph.txt), [`effort`](runs/effort.txt) and [`relevance`](runs/relevance.txt) together. Compare the Pen scan with the width 10 list and count the shared IDs, allowing ranks to change. Use `effort` for the totals on all four queries. Then compare those counts with the topic labels in `relevance`. In Video, both searches recover five scan IDs. Which returns more Video records? Compare your count with [Claude Code](runs/relevance-claude.txt) and [ChatGPT Codex](runs/relevance-codex.txt) before reading [the arithmetic](Measurements.md#count-the-ids-by-hand).

The round has its own list of P1 through P5. Numeric identifiers in the graph are local to that index. The follow-up file is a separate set of structured reports. No reader ever books a room.

## Repeat and measure

```sh
dotnet run -c Release -- all
dotnet run -c Release -- measure
```

Every run resets its in-memory fixtures. Run `all` twice to check the same twenty outputs. The separate `measure` command is outside that set. An unexpected observation fails the run. Unknown modes exit with code 2. The effort case measures and checks the three paths but prints stable counts. The measure case runs the same loop and reports host-dependent timing. [Sample export and five observed runs](Measurements.md).

## Claude Code vs. ChatGPT Codex

From the repository root the first command builds the project. The second replays all 20 cases. The last two preview the same request. See [the subscription guide](../../AgentRuns.md) before adding `-Live` to send a request.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 9
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 9 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 9 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 9 -Full
```

[All projects](../../README.md) · [Round 09 and evidence](Comparison.md) · [Worked solution](Solution.md) · [Chapter 10. How context drifts during a run](../10-ConstraintLedger/)
