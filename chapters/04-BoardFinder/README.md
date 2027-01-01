# Chapter 4. Build a bounded agent loop

The team wants the same board it used last week. Cedar had two boards. Which fact can the note prove that the equipment list cannot?

## Run the starter

From this folder with the .NET 11 SDK, use the following commands. [BoardFinder](BoardFinder.csproj) targets net11.0 and C# 15, with no package dependencies. The application uses synthetic records in memory. No service credentials, booking tool or live model are involved.

```sh
dotnet restore --locked-mode
dotnet run -c Release
```

Start with the Repeat row. Predict the number of different keys in memory after two calls for the same note. The four values in each result give the decision, turns spent, physical reads and distinct keys. The default command changes one guard at a time. The weaker policies exist only inside these isolated examples.

## Follow the decisions

[Program.cs](Program.cs) runs one mode or all twelve. A failed check exits with an error. A fresh run resets all state. Compare the output to the [captured runs and analysis](Comparison.md).

```sh
dotnet run -c Release -- trace
dotnet run -c Release -- scope
dotnet run -c Release -- revise
dotnet run -c Release -- cancel
dotnet run -c Release -- routes
dotnet run -c Release -- correct
dotnet run -c Release -- graph
dotnet run -c Release -- beam
dotnet run -c Release -- repair
dotnet run -c Release -- tree
dotnet run -c Release -- lab
dotnet run -c Release -- all
```

| Source | Experiments |
| --- | --- |
| [Loop.cs](Loop.cs) | Follow note and inventory reads, check series and citation, change the directory, cancel on a boundary, compare two fixed routes and try one correction. |
| [Plans.cs](Plans.cs) | Order a join, prune a search and compare a fresh plan with unchecked reuse and selective repair. The four-call limit counts the work already spent. |
| [Policies.cs](Policies.cs) | Run the Part I lab. Compare fixed order, a policy tree and a scripted planner on four cases with two and three reads each. |

## Exercise

Disable the first-turn correction. Which request fails first? Predict how many calls have reached the store when the user receives that failure. Run the correct mode to see both settings without editing the host. [Worked solution](Solution.md).

## Claude Code vs. ChatGPT Codex

From the repository root after a Release build, run the first line directly. The next two lines preview identical requests. See the [subscription instructions](../../AgentRuns.md) before using the optional live mode.

```powershell
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 4 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 4 -Full
```

[Play Round 04](Comparison.md) · [All chapter projects](../../README.md) · [Next chapter](../05-RoomTools/)
