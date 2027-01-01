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

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| B 1 | B 1 | B 1 |

The first two calls exhaust the budget and trace back to D. E could have changed the decision, but the host never consulted it.

Claude Code has 17 of 17 points. ChatGPT Codex has 17 of 17 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>

## Reproduce the C# comparison

Use PowerShell 7.3 or later at the repository root. The first command prepares the Release build and runs the starter. The second runs the comparisons locally. The last two preview the separate subscription requests. Review [the setup and limits](../../AgentRuns.md) before adding `-Live` to either preview.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 16
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 16 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 16 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 16 -Full
```

The [tested project](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/d5d04c0f9747ceef63d06aef2acead2dfcf3d993/chapters/16-HandoffDesk) ran on Windows x64 with SDK 11.0.101, net11.0, .NET 11.0.1 and C# 15. Run individual commands in this project folder. Start a new process to reset the fixture.

### What the two clients ran

Claude Code ‒ Opus 5.6 (client 2.1.335) and ChatGPT Codex ‒ GPT-6.3 Astra (client 0.180.0-alpha.5.1) each ran the same chapter command. We explicitly selected `high` effort in both clients. The shared label cannot establish equal reasoning budgets. The application uses local test data. A successful run earns no prediction points.

The Windows viewer shows recorded command events. Paired views select one result per case. The direct and client captures below include the full case output. A pass means the program reproduced the expected behavior, including deliberate failures. If a result differs, compare the command and exit status first, then find the first output line that diverges.

### Did the specialist change a fact?

Reviewing only the specialist’s reply accepts Birch at one o’clock. Comparing it with the original directory entry exposes the change from whiteboard to digital under the same source label.

![Reviewing only the specialist’s reply accepts Birch at one o’clock. Comparing it with the original directory entry exposes the change from whiteboard to digital under the same source label.](runs/paired.png)

*Both clients · comparison results* · [Read both client results as text](runs/paired.txt)

If the result says conflicting evidence, inspect the copy of the directory claim in the reply. A faithful report of two disagreeing sources differs from an altered claim. Comparing copies can expose that alteration only if the host kept an independent original.

## Captured runs

`dotnet run -c Release --no-build`

![The reply alone admits Birch. Original records expose the altered claim. Separate allowances admit two turns and a shared allowance admits one.](runs/default.png)

*Direct run · default · exit 0* · [Command and result](runs/default.txt)

<details>
<summary>Direct execution and transcript</summary>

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

<details>
<summary>Claude Code ‒ Opus 5.6 · default · command, result and text</summary>

![Claude Code ‒ Opus 5.6. The reply alone admits Birch. Original records expose the altered claim. Separate allowances admit two turns and a shared allowance admits one.](runs/default-claude.png)

*Claude Code ‒ Opus 5.6 · default · exit 0* · [Command and result](runs/default-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 16 -Full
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
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · default · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. The reply alone admits Birch. Original records expose the altered claim. Separate allowances admit two turns and a shared allowance admits one.](runs/default-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · default · exit 0* · [Command and result](runs/default-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 16 -Full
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
