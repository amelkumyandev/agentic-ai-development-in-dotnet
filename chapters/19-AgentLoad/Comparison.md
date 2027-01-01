# Which calls paid for a correct answer?

Run `dotnet run -c Release` in this folder. Start with the two correct requests on each route. Would you choose a different route if the timed-out and abandoned requests appeared on the bill?

## Reconstruct the bill

Each call costs one fictional credit per thousand input tokens and two per thousand output tokens. In [Program.cs](Program.cs), `CompareAccounting` keeps all three arrivals, their outcomes and their completion times fixed. One calculation removes only the charges attached to failed trials. The other counts every attempt. Both divide total charges by the number of correct tasks.

| Route | Correct A | Correct B | Failed C | Total | Per correct task |
| --- | --- | --- | --- | --- | --- |
| Fixed | 0.12 | 0.12 | 0.12 + 0.12 | 0.48 | 0.24 |
| Adaptive | 0.07 | 0.07 + 0.10 | 0.12 | 0.36 | 0.18 |

The two successful tasks cost 0.24 on either route. Charging only those tasks makes the routes tie at 0.12 each. The fixed route spends two calls on C. The adaptive route spends one. Spread the difference of 0.12 over two successes and the unit cost differs by 0.06.

```text
Fixed | success charges only=0.12 | all charges=0.24 | omitted=0.24
Adaptive | success charges only=0.12 | all charges=0.18 | omitted=0.12
No successes | success charges only=undefined | all charges=undefined | omitted=0.48
```

## Keep the denominator visible

Dividing 0.48 by three answers a different question, the cost per submitted request. You could drive that number down by abandoning expensive work. Dividing by completed, correct tasks exposes the cost of the failures that remain. With zero correct tasks, report total spend and an undefined ratio.

A complete bill requires usage for every attempt, a consistent price schedule and a way to associate retries with the original request. The program also checks that removing charges leaves the maximum elapsed time unchanged. It keeps timeouts in the workload.

All inputs here are invented. These calculations establish the effect of an accounting choice. Choosing a production route would also require representative traffic, verified quality, latency and safety outcomes. Try the [third attempt exercise](Solution.md). A fresh run restores the original schedule in memory.

## Claude Code vs. ChatGPT Codex · Round 19

Give both rivals the bill for request C and predict whether the two routes will still tie.

**Play before looking.** Costs in cents for six tasks on route X are 5, 8, 13, 8, 5, 9. Four succeed. Route Y spends 55 cents across six tasks and five succeed. Include all charges. Which is cheaper per success (A X, B Y)? Give the cheaper cost in cents per success.

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code | ChatGPT Codex | Required answer |
| --- | --- | --- |
| B 11 | B 11 | B 11 |

X spends 48 cents for four successes. Y spends 55 for five. The larger bill buys a lower cost per correct task.

Each contestant has 20 of 20 points. Award yourself one point only for both the decision and the number. [Play the rounds](../../Contest.md) or check the [recorded answers](../../results/score.png).

</details>

## Reproduce the C# comparison

From the repository root, prepare the [Release build and optional subscription sessions](../../AgentRuns.md). Chapter 19 selects this project. These previews show the instruction before you send it. Add `-Live` only to the last two commands for an actual service request.

```powershell
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 19 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 19 -Full
```

### Who paid for the failed request?

Counting successful tasks alone gives both routes a cost of 0.12 fictional credits per correct task. Including failed attempts lifts the fixed route to 0.24 and the adaptive route to 0.18.

![The two command events agree on 1 case. Counting successful tasks alone gives both routes a cost of 0.12 fictional credits per correct task. Including failed attempts lifts the fixed route to 0.24 and the adaptive route to 0.18.](runs/paired.png)

If the routes still tie, count the charges for request C and keep the denominator at two correct tasks. The fixed route pays twice for C and the adaptive route pays once. These invented charges test the accounting rule and leave the price of a live run unknown.

The chapter view above selects actual rows from the complete 30-case run. Open the two records below for each case. The viewer displays the clients’ tool events. Only the separate prediction round earns a point.

<details>
<summary>Claude Code · default · command, result and text</summary>

![Claude Code default result. Counting only successful trials gives 0.12 credits on both routes. Including all attempts gives 0.24 for fixed and 0.18 for adaptive.](runs/default-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build
Synthetic accounting exercise. Prices in fictional credits.
Fixed         correct=2/3 calls=4 max=110ms total=0.48 per correct=0.24
Fixed | success charges only=0.12 | all charges=0.24 | omitted=0.24
Adaptive      correct=2/3 calls=4 max=90ms total=0.36 per correct=0.18
Adaptive | success charges only=0.12 | all charges=0.18 | omitted=0.12
No successes  correct=0/3 calls=4 max=110ms total=0.48 per correct=undefined
No successes | success charges only=undefined | all charges=undefined | omitted=0.48
Exit 0
19/default PASS Fixed cost per success | successes only=0.12 | all charges=0.24
```

</details>

<details>
<summary>ChatGPT Codex · default · command, result and text</summary>

![ChatGPT Codex default result. Counting only successful trials gives 0.12 credits on both routes. Including all attempts gives 0.24 for fixed and 0.18 for adaptive.](runs/default-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build
Synthetic accounting exercise. Prices in fictional credits.
Fixed         correct=2/3 calls=4 max=110ms total=0.48 per correct=0.24
Fixed | success charges only=0.12 | all charges=0.24 | omitted=0.24
Adaptive      correct=2/3 calls=4 max=90ms total=0.36 per correct=0.18
Adaptive | success charges only=0.12 | all charges=0.18 | omitted=0.12
No successes  correct=0/3 calls=4 max=110ms total=0.48 per correct=undefined
No successes | success charges only=undefined | all charges=undefined | omitted=0.48
Exit 0
19/default PASS Fixed cost per success | successes only=0.12 | all charges=0.24
```

</details>

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build`

![Counting only successful trials gives 0.12 credits on both routes. Including all attempts gives 0.24 for fixed and 0.18 for adaptive.](runs/default.png)

<details>
<summary>Read the output as text</summary>

```text
Synthetic accounting exercise. Prices in fictional credits.
Fixed         correct=2/3 calls=4 max=110ms total=0.48 per correct=0.24
Fixed | success charges only=0.12 | all charges=0.24 | omitted=0.24
Adaptive      correct=2/3 calls=4 max=90ms total=0.36 per correct=0.18
Adaptive | success charges only=0.12 | all charges=0.18 | omitted=0.12
No successes  correct=0/3 calls=4 max=110ms total=0.48 per correct=undefined
No successes | success charges only=undefined | all charges=undefined | omitted=0.48
```

</details>
