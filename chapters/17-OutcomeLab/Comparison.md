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

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| B 3 | B 3 | B 3 |

Failures span 2, 3, 4, 6 and 8. Trial 6 fails three checks but counts once. Only 1, 5 and 7 pass.

Claude Code has 18 of 18 points. ChatGPT Codex has 18 of 18 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>

## Reproduce the C# comparison

Use PowerShell 7.3 or later at the repository root. The first command prepares the Release build and runs the starter. The second runs the comparisons locally. The last two preview the separate subscription requests. Review [the setup and limits](../../AgentRuns.md) before adding `-Live` to either preview.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 17
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 17 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 17 -Full
```

The [tested project](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/d5d04c0f9747ceef63d06aef2acead2dfcf3d993/chapters/17-OutcomeLab) ran on Windows x64 with SDK 11.0.101, net11.0, .NET 11.0.1 and C# 15. Run individual commands in this project folder. Start a new process to reset the fixture.

### What the two clients ran

Claude Code ‒ Opus 5.6 (client 2.1.335) and ChatGPT Codex ‒ GPT-6.3 Astra (client 0.180.0-alpha.5.1) each ran the same chapter command. We explicitly selected `high` effort in both clients. The shared label cannot establish equal reasoning budgets. The application uses local test data. A successful run earns no prediction points.

The Windows viewer shows recorded command events. Paired views select one result per case. The direct and client captures below include the full case output. A pass means the program reproduced the expected behavior, including deliberate failures. If a result differs, compare the command and exit status first, then find the first output line that diverges.

### Which history fooled the calendar check?

Of five histories, four pass the reply check and two survive the calendar check. Only one survives the final comparison with the permitted sequence of writes.

![Of five histories, four pass the reply check and two survive the calendar check. Only one survives the final comparison with the permitted sequence of writes.](runs/paired.png)

*Both clients · comparison results* · [Read both client results as text](runs/paired.txt)

If two histories still pass, locate the one that wrote Birch twice. The duplicate leaves the same final booking as a single write. Check which histories passed as well as the total, since exchanging one false acceptance for another leaves the count unchanged.

## Captured runs

`dotnet run -c Release --no-build`

![Of five histories, four pass the reply check, two also match the calendar and one also has exactly the permitted writes.](runs/default.png)

*Direct run · default · exit 0* · [Command and result](runs/default.txt)

<details>
<summary>Direct execution and transcript</summary>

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

<details>
<summary>Claude Code ‒ Opus 5.6 · default · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Of five histories, four pass the reply check, two also match the calendar and one also has exactly the permitted writes.](runs/default-claude.png)

*Claude Code ‒ Opus 5.6 · default · exit 0* · [Command and result](runs/default-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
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
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · default · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Of five histories, four pass the reply check, two also match the calendar and one also has exactly the permitted writes.](runs/default-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · default · exit 0* · [Command and result](runs/default-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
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
