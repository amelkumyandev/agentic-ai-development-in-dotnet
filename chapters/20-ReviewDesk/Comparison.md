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

| Claude Code | ChatGPT Codex | Required answer |
| --- | --- | --- |
| B 1 | B 1 | B 1 |

Only M7 and M9 close. The duplicate for M9 and the unrelated M6 leave M8 unresolved.

Each contestant has 21 of 21 points. Award yourself one point only for both the decision and the number. [Play the rounds](../../Contest.md) or check the [recorded answers](../../results/score.png).

</details>

## Reproduce the C# comparison

From the repository root, prepare the [Release build and optional subscription sessions](../../AgentRuns.md). Chapter 20 selects this project. These previews show the instruction before you send it. Add `-Live` only to the last two commands for an actual service request.

```powershell
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 20 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 20 -Full
```

### What did the replacement host inherit?

A new queue reports Idle after rollback, while the retained queue lets the host confirm M7. In both cases, the only write happened before the replacement host took over.

![The two command events agree on the rollback. A new queue reports Idle after rollback, while the retained queue lets the host confirm M7. In both cases, the only write happened before the replacement host took over.](runs/default-pair.png)

If the replacement host reports every move confirmed, follow M8 through the same check. Its missing receipt should keep it pending for review. The queue and service survive this in-memory handoff, so the result leaves recovery after a process crash untested.

The chapter view above selects actual rows from the complete 30-case run. Open the two records below for each case. The viewer displays the clients’ tool events. Only the separate prediction round earns a point.

<details>
<summary>Claude Code · default · command, result and text</summary>

![Claude Code default result. A fresh queue reports idle. Retaining M7 confirms one write after rollback. M8 remains pending because it has no receipt.](runs/default-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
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
<summary>ChatGPT Codex · default · command, result and text</summary>

![ChatGPT Codex default result. A fresh queue reports idle. Retaining M7 confirms one write after rollback. M8 remains pending because it has no receipt.](runs/default-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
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
<summary>Claude Code · finish · command, result and text</summary>

![Claude Code finish result. Of 5,040 possible histories, 192 meet the ordering rule and 70 of those have one late receipt.](runs/finish-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- finish
Final bookings alone | accepted 5040
Also check order | accepted 192
Exactly one late receipt among legal histories | 70
Exit 0
20/finish PASS Bookings 5040 | order 192 | one late 70
```

</details>

<details>
<summary>ChatGPT Codex · finish · command, result and text</summary>

![ChatGPT Codex finish result. Of 5,040 possible histories, 192 meet the ordering rule and 70 of those have one late receipt.](runs/finish-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- finish
Final bookings alone | accepted 5040
Also check order | accepted 192
Exactly one late receipt among legal histories | 70
Exit 0
20/finish PASS Bookings 5040 | order 192 | one late 70
```

</details>

The second case resolves the [eight-event release challenge](Final.txt). Try it before reading the last section.

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build`

![A fresh queue reports idle. Retaining M7 confirms one write after rollback. M8 remains pending because it has no receipt.](runs/default.png)

<details>
<summary>Read the output as text</summary>

```text
Shadow selected Oak. Release blocked. No writes.
Oak | fits=True | earliest=False
M7 pending. Reply lost after commit.
New queue=Idle | retained queue=Confirmed | writes=1
M7 confirmed after rollback. Birch at 13:00. One receipt.
M8 remains pending for review.
```

</details>

## The last release gate

![Both clients reproduce all three release counts.](runs/finish-pair.png)

[Both results together](runs/paired.png)

Try the [question](Final.txt) before opening the [counter](Finish.cs). Read the first event in the history BACDEFGH. Birch was written before approval, although both bookings end in the requested rooms. ABCDEFGH leaves the same rooms and passes the ordering checks. The eight distinct events have 40,320 possible orders. Requiring three independent pairs in the specified direction leaves 5,040. The program assigns each event a position once per permutation and keeps only positions satisfying all the stated inequalities.

`dotnet run -c Release --no-build -- finish`

```text
Final bookings alone | accepted 5040
Also check order | accepted 192
Exactly one late receipt among legal histories | 70
```

The order check rejects 4,848 histories that a final snapshot accepts. Requiring both receipts by the freeze would go too far. A receipt can arrive after a permitted write. Exact enumeration works here because eight events fit into a small search. With a longer trace, check the relevant pairs in the observed history. The result depends on whether the recorder captured every event in its true order.
