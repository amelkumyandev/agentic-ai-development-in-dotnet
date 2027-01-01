# Which facts survive a handoff?

Run `dotnet run -c Release` here. Start with the last two lines and trace them back to `CompareEvidence` and `CompareAllowances` in [Program.cs](Program.cs).

```text
Reply alone=Birch at 13:00 | originals=Review altered evidence
Separate budgets=2 | shared=1
```

## Keep an independent copy of the evidence

The meeting note says the team needs a digital board. In the conflict case the directory lists a whiteboard. A scripted specialist returns a proposal for Birch and changes the directory claim to digital while preserving its source label.

Both paths receive this proposal and call the same `Review` function. The difference is who supplies the facts used to check it.

| Facts passed to the reviewer | What the reviewer sees | Result |
| --- | --- | --- |
| Claims copied from the reply | Both boards are digital. The identifiers are present. | Birch at 13:00 |
| Original claims retained by the host | The proposal changed the directory entry. | Review altered evidence |

Matching source names alone would miss this substitution. Keeping the originals costs space for two claims and the request window. It also lets the host distinguish an honest disagreement between two sources from a changed claim. A missing source, an altered deadline and a start exactly at the excluded upper bound have separate checks. The fixture assumes that the original records are trustworthy and current.

## Give both specialists the same allowance

Suppose one more scripted turn is available for the entire job. Two separate counters each start at one. Both specialists pass their local check, allowing two turns. With one counter the first debit leaves zero, so the second request stops before dispatch. These counters run sequentially in one process. The test gives no concurrency guarantee across workers.

Now read the earlier rows. Both the solo and paired routes reach the same answer on matching evidence. The pair uses two scripted turns and the solo route uses one. Keep the simpler route for these cases. A second specialist would need to improve judged outcomes on additional cases enough to justify its extra call and handoff.

Each run rebuilds the claims and counters. Try the [directory lookup exercise](Solution.md) to replace the second scripted turn with a deterministic read. The original evidence checks still apply.

## Claude Code vs. ChatGPT Codex · Round 16

The specialist cited the right source, but would you trust the board type in the reply?

**Play before looking.** Three specialists cite D, a copy of D, and E respectively. A second vote requires an independent original. All agree. A shared budget of two calls admits the first two specialists in order. Is a second vote established (A yes, B no)? How many independent originals have the admitted calls supplied?

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code | ChatGPT Codex | Required answer |
| --- | --- | --- |
| B 1 | B 1 | B 1 |

The first two calls exhaust the budget and trace back to D. E could have changed the decision, but the host never consulted it.

Each contestant has 17 of 17 points. Award yourself one point only for both the decision and the number. [Play the rounds](../../Contest.md) or check the [recorded answers](../../results/score.png).

</details>

## Reproduce the C# comparison

From the repository root, prepare the [Release build and optional subscription sessions](../../AgentRuns.md). Chapter 16 selects this project. These previews show the instruction before you send it. Add `-Live` only to the last two commands for an actual service request.

```powershell
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 16 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 16 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 16 -Full
```

### Did the specialist change a fact?

Reviewing only the specialist’s reply accepts Birch at one o’clock. Comparing it with the original directory entry exposes the change from whiteboard to digital under the same source label.

![The two command events agree on 1 case. Reviewing only the specialist’s reply accepts Birch at one o’clock. Comparing it with the original directory entry exposes the change from whiteboard to digital under the same source label.](runs/paired.png)

If the result says conflicting evidence, inspect the copy of the directory claim in the reply. A faithful report of two disagreeing sources differs from an altered claim. Comparing copies can expose that alteration only if the host kept an independent original.

The chapter view above selects actual rows from the complete 30-case run. Open the two records below for each case. The viewer displays the clients’ tool events. Only the separate prediction round earns a point.

<details>
<summary>Claude Code · default · command, result and text</summary>

![Claude Code default result. The reply alone admits Birch. Original records expose the altered claim. Separate allowances admit two turns and a shared allowance admits one.](runs/default-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/16-HandoffDesk] dotnet run -c Release --no-build
Solo  calls=1/2  Birch at 13:00
Solo  calls=1/2  Review conflicting evidence
Solo  calls=1/2  Review missing source
Pair  calls=2/2  Birch at 13:00
Pair  calls=2/2  Review conflicting evidence
Pair  calls=2/2  Review missing source
Pair  calls=1/1  Stop at the call limit
Reply alone=Birch at 13:00 | originals=Review altered evidence
Separate budgets=2 | shared=1
Exit 0
16/default PASS Reply alone=Birch at 13:00 | originals=Review altered evidence
```

</details>

<details>
<summary>ChatGPT Codex · default · command, result and text</summary>

![ChatGPT Codex default result. The reply alone admits Birch. Original records expose the altered claim. Separate allowances admit two turns and a shared allowance admits one.](runs/default-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/16-HandoffDesk] dotnet run -c Release --no-build
Solo  calls=1/2  Birch at 13:00
Solo  calls=1/2  Review conflicting evidence
Solo  calls=1/2  Review missing source
Pair  calls=2/2  Birch at 13:00
Pair  calls=2/2  Review conflicting evidence
Pair  calls=2/2  Review missing source
Pair  calls=1/1  Stop at the call limit
Reply alone=Birch at 13:00 | originals=Review altered evidence
Separate budgets=2 | shared=1
Exit 0
16/default PASS Reply alone=Birch at 13:00 | originals=Review altered evidence
```

</details>

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build`

![The reply alone admits Birch. Original records expose the altered claim. Separate allowances admit two turns and a shared allowance admits one.](runs/default.png)

<details>
<summary>Read the output as text</summary>

```text
Solo  calls=1/2  Birch at 13:00
Solo  calls=1/2  Review conflicting evidence
Solo  calls=1/2  Review missing source
Pair  calls=2/2  Birch at 13:00
Pair  calls=2/2  Review conflicting evidence
Pair  calls=2/2  Review missing source
Pair  calls=1/1  Stop at the call limit
Reply alone=Birch at 13:00 | originals=Review altered evidence
Separate budgets=2 | shared=1
```

</details>
