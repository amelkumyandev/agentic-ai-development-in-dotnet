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

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| B 11 | B 11 | B 11 |

X spends 48 cents for four successes. Y spends 55 for five. The larger bill buys a lower cost per correct task.

Claude Code has 20 of 20 points. ChatGPT Codex has 20 of 20 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>

## Reproduce the C# comparison

Use PowerShell 7.3 or later at the repository root. The first command prepares the Release build and runs the starter. The second runs the comparisons locally. The last two preview the separate subscription requests. Review [the setup and limits](../../AgentRuns.md) before adding `-Live` to either preview.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 19
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 19 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 19 -Full
```

The [tested project](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/d5d04c0f9747ceef63d06aef2acead2dfcf3d993/chapters/19-AgentLoad) ran on Windows x64 with SDK 11.0.101, net11.0, .NET 11.0.1 and C# 15. Run individual commands in this project folder. Start a new process to reset the fixture.

### What the two clients ran

Claude Code ‒ Opus 5.6 (client 2.1.335) and ChatGPT Codex ‒ GPT-6.3 Astra (client 0.180.0-alpha.5.1) each ran the same chapter command. We explicitly selected `high` effort in both clients. The shared label cannot establish equal reasoning budgets. The application uses local test data. A successful run earns no prediction points.

The Windows viewer shows recorded command events. Paired views select one result per case. The direct and client captures below include the full case output. A pass means the program reproduced the expected behavior, including deliberate failures. If a result differs, compare the command and exit status first, then find the first output line that diverges.

### Who paid for the failed request?

Counting successful tasks alone gives both routes a cost of 0.12 fictional credits per correct task. Including failed attempts lifts the fixed route to 0.24 and the adaptive route to 0.18.

![Counting successful tasks alone gives both routes a cost of 0.12 fictional credits per correct task. Including failed attempts lifts the fixed route to 0.24 and the adaptive route to 0.18.](runs/paired.png)

*Both clients · comparison results* · [Read both client results as text](runs/paired.txt)

If the routes still tie, count the charges for request C and keep the denominator at two correct tasks. The fixed route pays twice for C and the adaptive route pays once. These invented charges test the accounting rule and leave the price of a live run unknown.

## Captured runs

`dotnet run -c Release --no-build`

![Counting only successful trials gives 0.12 credits on both routes. Including all attempts gives 0.24 for fixed and 0.18 for adaptive.](runs/default.png)

*Direct run · default · exit 0* · [Command and result](runs/default.txt)

<details>
<summary>Direct execution and transcript</summary>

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

<details>
<summary>Claude Code ‒ Opus 5.6 · default · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Counting only successful trials gives 0.12 credits on both routes. Including all attempts gives 0.24 for fixed and 0.18 for adaptive.](runs/default-claude.png)

*Claude Code ‒ Opus 5.6 · default · exit 0* · [Command and result](runs/default-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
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
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · default · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Counting only successful trials gives 0.12 credits on both routes. Including all attempts gives 0.24 for fixed and 0.18 for adaptive.](runs/default-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · default · exit 0* · [Command and result](runs/default-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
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
