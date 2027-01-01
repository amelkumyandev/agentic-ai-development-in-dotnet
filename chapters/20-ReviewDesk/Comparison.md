# What survives a rollback?

Run `dotnet run -c Release` in this folder. [Program.cs](Program.cs) checks two decisions. First, should the candidate planner be released? Then, if the booking service has committed and the reply disappears, what must the replacement host remember?

## Test the candidate against the full request

The organizer wants the earliest room with a digital board inside the requested window. Oak at 14:00 meets the equipment and time restrictions. Birch at 13:00 meets them earlier.

```text
Oak | fits=True | earliest=False
```

`CompareSelection` applies both predicates to the same candidate. A feasibility check lets Oak through. A comparison with the expected earliest slot blocks the release. The shadow planner reads the same directory as the original and has no access to the booking service. This buys a safe comparison at the cost of running a second planner and maintaining a trustworthy expected outcome.

The separate approval check protects the write itself. Approval for Birch never authorizes Oak, even though Oak fits. The test verifies zero writes after the host rejects the changed proposal.

## Keep the operation identity

The corrected plan submits M7. The service records the move once and loses the reply. Two replacement hosts now examine the same service. Both disable new writes. Only the pending queue changes.

| Queue supplied at rollback | Next observation | What the host can conclude |
| --- | --- | --- |
| Fresh, empty queue | No operation identifier | The worker has no local work. |
| Original queue holding M7 | Receipt matches M7 and its target | The approved move committed. |

```text
New queue=Idle | retained queue=Confirmed | writes=1
```

`Idle` is accurate about the empty queue. It says nothing about the calendar. Keeping the pending operation lets the host find the receipt, clear M7 and return to idle on its next check. M8 has no receipt and stays pending. Disabling new writes alone could never supply either missing fact.

Keeping pending work across releases requires compatible state and a way to reconcile old operations. Here the queue and service survive a host replacement in memory. A process restart discards both and resets the demonstration. The [retry exercise](Solution.md) checks a different guard by retrying while the original host still has permission to write.

## Claude Code vs. ChatGPT Codex · Round 20

For the last round, predict what the replacement host can prove with new writes switched off.

**Play before looking.** On rollback disable new writes. Three pending IDs are M7, M8 and M9. Receipts confirm M9 twice, M7 once and M6 once. Close only matching pending IDs, once each. Can the host announce that every pending move succeeded (A yes, B no)? How many remain unresolved?

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| B 1 | B 1 | B 1 |

Only M7 and M9 close. The duplicate for M9 and the unrelated M6 leave M8 unresolved.

Claude Code has 21 of 21 points. ChatGPT Codex has 21 of 21 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>

## Reproduce the C# comparison

Use PowerShell 7.3 or later at the repository root. The first command prepares the Release build and runs the starter. The second runs the comparisons locally. The last two preview the separate subscription requests. Review [the setup and limits](../../AgentRuns.md) before adding `-Live` to either preview.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 20
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 20 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 20 -Full
```

The [tested project](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/d5d04c0f9747ceef63d06aef2acead2dfcf3d993/chapters/20-ReviewDesk) ran on Windows x64 with SDK 11.0.101, net11.0, .NET 11.0.1 and C# 15. Run individual commands in this project folder. Start a new process to reset the fixture.

### What the two clients ran

Claude Code ‒ Opus 5.6 (client 2.1.335) and ChatGPT Codex ‒ GPT-6.3 Astra (client 0.180.0-alpha.5.1) each ran the same chapter command. We explicitly selected `high` effort in both clients. The shared label cannot establish equal reasoning budgets. The application uses local test data. A successful run earns no prediction points.

The Windows viewer shows recorded command events. Paired views select one result per case. The direct and client captures below include the full case output. A pass means the program reproduced the expected behavior, including deliberate failures. If a result differs, compare the command and exit status first, then find the first output line that diverges.

### What did the replacement host inherit?

A new queue reports Idle after rollback, while the retained queue lets the host confirm M7. In both cases, the only write happened before the replacement host took over.

![A new queue reports Idle after rollback, while the retained queue lets the host confirm M7. In both cases, the only write happened before the replacement host took over.](runs/default-pair.png)

*Both clients · comparison results* · [Read both client results as text](runs/default-pair.txt)

If the replacement host reports every move confirmed, follow M8 through the same check. Its missing receipt should keep it pending for review. The queue and service survive this in-memory handoff, so the result leaves recovery after a process crash untested.

## Captured runs

### `default`

`dotnet run -c Release --no-build`

![A fresh queue reports idle. Retaining M7 confirms one write after rollback. M8 remains pending because it has no receipt.](runs/default.png)

*Direct run · default · exit 0* · [Command and result](runs/default.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Shadow selected Oak. Release blocked. No writes.
Oak | fits=True | earliest=False
M7 pending. Reply lost after commit.
New queue=Idle | retained queue=Confirmed | writes=1
M7 confirmed after rollback. Birch at 13:00. One receipt.
M8 remains pending for review.
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · default · command, result and text</summary>

![Claude Code ‒ Opus 5.6. A fresh queue reports idle. Retaining M7 confirms one write after rollback. M8 remains pending because it has no receipt.](runs/default-claude.png)

*Claude Code ‒ Opus 5.6 · default · exit 0* · [Command and result](runs/default-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build
Shadow selected Oak. Release blocked. No writes.
Oak | fits=True | earliest=False
M7 pending. Reply lost after commit.
New queue=Idle | retained queue=Confirmed | writes=1
M7 confirmed after rollback. Birch at 13:00. One receipt.
M8 remains pending for review.
Exit 0
20/default PASS New queue=Idle | retained queue=Confirmed | writes=1
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · default · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. A fresh queue reports idle. Retaining M7 confirms one write after rollback. M8 remains pending because it has no receipt.](runs/default-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · default · exit 0* · [Command and result](runs/default-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build
Shadow selected Oak. Release blocked. No writes.
Oak | fits=True | earliest=False
M7 pending. Reply lost after commit.
New queue=Idle | retained queue=Confirmed | writes=1
M7 confirmed after rollback. Birch at 13:00. One receipt.
M8 remains pending for review.
Exit 0
20/default PASS New queue=Idle | retained queue=Confirmed | writes=1
```

</details>

## The last release gate

Try the [eight-event challenge](Final.txt) before you open the [counter](Finish.cs) or the results. Write down three counts in the order asked. If you share the lead, only a correct triple wins the tie-break against an incorrect one. Any remaining tie stands.

<details>
<summary>Compare the last two predictions with the answer key</summary>

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| 5040 192 70 | 5040 192 70 | 5040 192 70 |

Both got all three counts right. The two clients finish in a draw. The release question carries no extra point. Compare your own triple separately using the [rules](../../Contest.md).

</details>

Read the first event in the history BACDEFGH. Birch was written before approval, although both bookings end in the requested rooms. ABCDEFGH leaves the same rooms and passes the ordering checks. The eight distinct events have 40,320 possible orders. Requiring three independent pairs in the specified direction leaves 5,040. The program assigns each event a position once per permutation and keeps only positions satisfying all the stated inequalities.

![Both clients reproduce all three release counts.](runs/finish-pair.png)

*Both clients · release check* · [Read both client results as text](runs/finish-pair.txt)

`dotnet run -c Release --no-build -- finish`

![Of 5,040 possible histories, 192 satisfy the ordering rule and 70 of those have one late receipt.](runs/finish.png)

*Direct run · finish · exit 0* · [Command and result](runs/finish.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Final bookings alone | accepted 5040
Also check order | accepted 192
Exactly one late receipt among legal histories | 70
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · finish · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Of 5,040 possible histories, 192 satisfy the ordering rule and 70 of those have one late receipt.](runs/finish-claude.png)

*Claude Code ‒ Opus 5.6 · finish · exit 0* · [Command and result](runs/finish-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- finish
Final bookings alone | accepted 5040
Also check order | accepted 192
Exactly one late receipt among legal histories | 70
Exit 0
20/finish PASS Bookings 5040 | order 192 | one late 70
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · finish · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Of 5,040 possible histories, 192 satisfy the ordering rule and 70 of those have one late receipt.](runs/finish-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · finish · exit 0* · [Command and result](runs/finish-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- finish
Final bookings alone | accepted 5040
Also check order | accepted 192
Exactly one late receipt among legal histories | 70
Exit 0
20/finish PASS Bookings 5040 | order 192 | one late 70
```

</details>

The order check rejects 4,848 histories that a final snapshot accepts. Requiring both receipts by the freeze would go too far. A receipt can arrive after a permitted write. Exact enumeration works here because eight events fit into a small search. With a longer trace, check the relevant pairs in the observed history. The result depends on whether the recorder captured every event in its true order.

![The two client events show the rollback and the release counts in one chapter run.](runs/paired.png)

*Both clients · full chapter* · [Read both client results as text](runs/paired.txt)
