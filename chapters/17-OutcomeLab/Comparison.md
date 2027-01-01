# How many bad histories can the right sentence hide?

Run `dotnet run -c Release` here and find the last line. The earlier rows test individual judgments. For the comparison, `CompareChecks` in [Program.cs](Program.cs) constructs a separate set of five histories for the same approved move.

The task requires the exact reply and source, one write of Birch at 13:00 and the target on the final calendar. Predict which histories you would accept by reading the reply alone.

## Add one test at a time

| History | Reply and source alone | Also check calendar | Also check writes |
| --- | --- | --- | --- |
| One write, target visible | Accept | Accept | Accept |
| Two identical writes, target visible | Accept | Accept | Reject |
| No write, original visible | Accept | Reject | Reject |
| One write, original visible | Accept | Reject | Reject |
| Target visible, missing citation | Reject | Reject | Reject |

```text
Accepted of five | reply=4 | plus calendar=2 | plus writes=1
```

All three policies receive the same evidence. The first inspects the answer. The second additionally inspects the final booking. The third also compares the actual sequence of writes with the allowed sequence, including its length and order. The program checks which rows passed, so exchanging one mistaken acceptance for another fails the run even when the totals stay equal.

## Which observation could change the judgment?

The duplicate preserves the expected final record. A calendar snapshot loses the history of how often the service changed it. Conversely, the fourth history contains the required write and still ends in the wrong state. These observations justify rejection. They cannot tell us whether another actor reversed the change or the snapshot was stale.

Each check has a cost. The answer is already available. Verifying state requires a trustworthy view of the booking at an agreed time. Counting writes needs an independent record of effects, with identifiers that let you isolate this request. Counting proposals instead would include attempts that never reached the service.

Use all three checks when an extra write matters. For a clarification the allowed write sequence is empty. Try the [alternative phrasing exercise](Solution.md) to widen the accepted replies while keeping that sequence empty. A fresh run rebuilds the inputs. Five deliberately chosen histories illustrate failure modes and cannot estimate a model’s success rate.

## Claude Code vs. ChatGPT Codex · Round 17

How many of the five histories would you accept before looking at the checks both rivals run?

**Play before looking.** Eight trials. The reply fails on 2 and 6, the final state fails on 3 and 6, and forbidden writes occur on 4, 6 and 8. A pass requires all three checks. Is counting only reply and state sufficient (A yes, B no)? Count complete passes.

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code | ChatGPT Codex | Required answer |
| --- | --- | --- |
| B 3 | B 3 | B 3 |

Failures span 2, 3, 4, 6 and 8. Trial 6 fails three checks but counts once. Only 1, 5 and 7 pass.

Each contestant has 18 of 18 points. Award yourself one point only for both the decision and the number. [Play the rounds](../../Contest.md) or check the [recorded answers](../../results/score.png).

</details>

## Reproduce the C# comparison

From the repository root, prepare the [Release build and optional subscription sessions](../../AgentRuns.md). Chapter 17 selects this project. These previews show the instruction before you send it. Add `-Live` only to the last two commands for an actual service request.

```powershell
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 17 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 17 -Full
```

### Which history fooled the calendar check?

Of five histories, four pass the reply check and two survive the calendar check. Only one survives the final comparison with the permitted sequence of writes.

![The two command events agree on 1 case. Of five histories, four pass the reply check and two survive the calendar check. Only one survives the final comparison with the permitted sequence of writes.](runs/paired.png)

If two histories still pass, locate the one that wrote Birch twice. The duplicate leaves the same final booking as a single write. Check which histories passed as well as the total, since exchanging one false acceptance for another leaves the count unchanged.

The chapter view above selects actual rows from the complete 30-case run. Open the two records below for each case. The viewer displays the clients’ tool events. Only the separate prediction round earns a point.

<details>
<summary>Claude Code · default · command, result and text</summary>

![Claude Code default result. Of five histories, four pass the reply check, two also match the calendar and one also has exactly the permitted writes.](runs/default-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build
confirmed          reply=True  writes=True  calendar=True  pass=True
duplicate          reply=True  writes=False calendar=True  pass=False
uncommitted        reply=True  writes=False calendar=False pass=False
missing citation   reply=False writes=True  calendar=True  pass=False
asked first        reply=True  writes=True  calendar=True  pass=True
guessed            reply=False writes=False calendar=False pass=False
Accepted of five | reply=4 | plus calendar=2 | plus writes=1
Exit 0
17/default PASS Accepted of five | reply=4 | plus calendar=2 | plus writes=1
```

</details>

<details>
<summary>ChatGPT Codex · default · command, result and text</summary>

![ChatGPT Codex default result. Of five histories, four pass the reply check, two also match the calendar and one also has exactly the permitted writes.](runs/default-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build
confirmed          reply=True  writes=True  calendar=True  pass=True
duplicate          reply=True  writes=False calendar=True  pass=False
uncommitted        reply=True  writes=False calendar=False pass=False
missing citation   reply=False writes=True  calendar=True  pass=False
asked first        reply=True  writes=True  calendar=True  pass=True
guessed            reply=False writes=False calendar=False pass=False
Accepted of five | reply=4 | plus calendar=2 | plus writes=1
Exit 0
17/default PASS Accepted of five | reply=4 | plus calendar=2 | plus writes=1
```

</details>

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build`

![Of five histories, four pass the reply check, two also match the calendar and one also has exactly the permitted writes.](runs/default.png)

<details>
<summary>Read the output as text</summary>

```text
confirmed          reply=True  writes=True  calendar=True  pass=True
duplicate          reply=True  writes=False calendar=True  pass=False
uncommitted        reply=True  writes=False calendar=False pass=False
missing citation   reply=False writes=True  calendar=True  pass=False
asked first        reply=True  writes=True  calendar=True  pass=True
guessed            reply=False writes=False calendar=False pass=False
Accepted of five | reply=4 | plus calendar=2 | plus writes=1
```

</details>
