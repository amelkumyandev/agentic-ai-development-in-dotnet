# Which request did the lookup settle?

Run `dotnet run -c Release` here. In [Program.cs](Program.cs), the listener records two overlapping requests. Each request has a root span for the run and two child spans for the move and the lookup. A span is the record of one observed operation. The children carry the identifier of their parent.

Both lookups eventually say `confirmed`. Can a reader still report the wrong outcome?

## Replay a partial view

`CompareEvidence` builds a controlled delivery order from the captured spans. The choice of order is deliberate. It keeps the comparison independent of which asynchronous task finishes first.

1. The observer has M7’s move with a lost reply and M8’s confirmed lookup. There is exactly one lookup in this view.
2. `Classify` sees the word `confirmed` in that lookup. Used on the mixed view, it would credit M7 with evidence that belongs to M8.
3. `ForThisRun` selects only M7’s operation identifier, trace identifier and direct parent before calling the same classifier. The lookup disappears. M7 remains unresolved.
4. Add M7’s own lookup. The scoped view can now report confirmation.

```text
M7 | any lookup=confirmed | matching=unknown | after M7 lookup=confirmed
```

The test changes each identifier independently. A different operation, a different trace or a missing parent must leave M7 unknown. The original mixed view shows why the order of arrival alone cannot assign ownership.

## What the trace can support

Recording the three identifiers costs storage on each span and requires the producer to carry them across calls. The direct-parent rule fits this program’s two-level tree. If a retry adds another level, match the documented ancestry and identify individual attempts before applying a rule designed for one lookup.

The listener captures a small set of fields. The marker check rejects an invented private title before printing it. Copying every request field would put that title in the trace. The sentinel detects only one string, so passing the test cannot establish that arbitrary text is safe.

A missing span leaves a gap in the observation. Consult an authoritative receipt before acting on an uncertain booking. The [delayed lookup exercise](Solution.md) lets you replay the missing observation. Each process builds fresh traces and exports nothing.

## Claude Code vs. ChatGPT Codex · Round 18

Freeze the trace after one confirmation arrives and see whether you can name the move it settles.

**Play before looking.** At time zero two parallel reads start. Read A takes 18 ms, then its dependent check takes 7 ms. Read B takes 23 ms. After both branches finish the host spends 4 ms joining. Would cutting B by 8 ms change elapsed time (A yes, B no)? Give the original elapsed milliseconds.

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| B 29 | B 29 | B 29 |

A and its check occupy 25 milliseconds. B finishes sooner already. The join adds four milliseconds to the longer branch.

Claude Code has 19 of 19 points. ChatGPT Codex has 19 of 19 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>

## Reproduce the C# comparison

Use PowerShell 7.3 or later at the repository root. The first command prepares the Release build and runs the starter. The second runs the comparisons locally. The last two preview the separate subscription requests. Review [the setup and limits](../../AgentRuns.md) before adding `-Live` to either preview.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 18
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 18 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 18 -Full
```

The [tested project](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/d5d04c0f9747ceef63d06aef2acead2dfcf3d993/chapters/18-RunTrace) ran on Windows x64 with SDK 11.0.101, net11.0, .NET 11.0.1 and C# 15. Run individual commands in this project folder. Start a new process to reset the fixture.

### What the two clients ran

Claude Code ‒ Opus 5.6 (client 2.1.335) and ChatGPT Codex ‒ GPT-6.3 Astra (client 0.180.0-alpha.5.1) each ran the same chapter command. We explicitly selected `high` effort in both clients. The shared label cannot establish equal reasoning budgets. The application uses local test data. A successful run earns no prediction points.

The Windows viewer shows recorded command events. Paired views select one result per case. The direct and client captures below include the full case output. A pass means the program reproduced the expected behavior, including deliberate failures. If a result differs, compare the command and exit status first, then find the first output line that diverges.

### Which operation did the lookup confirm?

Pause the trace while M8 has the only confirmed lookup. Accepting any lookup credits M7 too early, while matching the identifiers leaves M7 unknown until its own lookup arrives.

![Pause the trace while M8 has the only confirmed lookup. Accepting any lookup credits M7 too early, while matching the identifiers leaves M7 unknown until its own lookup arrives.](runs/paired.png)

*Both clients · comparison results* · [Read both client results as text](runs/paired.txt)

If M7 looks confirmed in both views, remove its lookup from the replay and check the operation, trace and parent identifiers on the remaining span. A trace missing that lookup cannot settle the booking without a separate receipt for M7.

## Captured runs

`dotnet run -c Release --no-build`

![M8’s lookup cannot establish M7’s outcome. Matching the identifiers leaves M7 unknown until its own lookup arrives.](runs/default.png)

*Direct run · default · exit 0* · [Command and result](runs/default.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
M7  move=reply-lost  lookup=confirmed
M8  move=reply-lost  lookup=confirmed
M7 without the lookup span = unknown
Synthetic private marker rejected.
M7 | any lookup=confirmed | matching=unknown | after M7 lookup=confirmed
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · default · command, result and text</summary>

![Claude Code ‒ Opus 5.6. M8’s lookup cannot establish M7’s outcome. Matching the identifiers leaves M7 unknown until its own lookup arrives.](runs/default-claude.png)

*Claude Code ‒ Opus 5.6 · default · exit 0* · [Command and result](runs/default-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build
M7  move=reply-lost  lookup=confirmed
M8  move=reply-lost  lookup=confirmed
M7 without the lookup span = unknown
Synthetic private marker rejected.
M7 | any lookup=confirmed | matching=unknown | after M7 lookup=confirmed
Exit 0
18/default PASS M7 | any lookup=confirmed | matching=unknown | after M7 lookup=confirmed
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · default · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. M8’s lookup cannot establish M7’s outcome. Matching the identifiers leaves M7 unknown until its own lookup arrives.](runs/default-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · default · exit 0* · [Command and result](runs/default-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build
M7  move=reply-lost  lookup=confirmed
M8  move=reply-lost  lookup=confirmed
M7 without the lookup span = unknown
Synthetic private marker rejected.
M7 | any lookup=confirmed | matching=unknown | after M7 lookup=confirmed
Exit 0
18/default PASS M7 | any lookup=confirmed | matching=unknown | after M7 lookup=confirmed
```

</details>
