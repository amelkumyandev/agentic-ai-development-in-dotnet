# Chapter 4. Build a bounded agent loop

The team wants the same board it used last week. Cedar had two boards. Which fact can the note prove that the equipment list cannot?

[Play Round 04](Comparison.md) before comparing the read counts.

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

With three turns available, let the script say `notes` instead of `N` on turn one. For clear and vague notes, predict the reply, turns, reads and distinct keys under strict rejection and one correction. Can the host honor both limits and still owe the organizer a reply? Run `dotnet run -c Release -- correct` to try both policies, a second typo and a request for the wrong series. [Worked solution](Solution.md).

## Part I lab. Which caller gets the eighth read?

Use the first four rows of `tree` to draw the four possible outcomes under a two-read limit. Compare `Fixed` with `Tree` in `lab`. Both spend seven reads. Which caller had to answer a needless question?

On paper, give the whole batch just one more read. Choose the caller using only records that each desk already saw. The three-read rows in the program raise the limit for **every** request. Use those rows to check your chosen branch.

## Claude Code vs. ChatGPT Codex

At the repository root, build the starter and run all twelve comparisons locally with the first two commands. The last two preview identical requests. See the [subscription instructions](../../AgentRuns.md) before using the optional live mode.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 4
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 4 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 4 -Full
```

[All projects](../../README.md) · [Round 04 and evidence](Comparison.md) · [Worked solution](Solution.md) · [Chapter 5. Tools as C# contracts](../05-RoomTools/)
