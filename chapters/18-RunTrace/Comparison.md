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

| Claude Code | ChatGPT Codex | Required answer |
| --- | --- | --- |
| B 29 | B 29 | B 29 |

A and its check occupy 25 milliseconds. B finishes sooner already. The join adds four milliseconds to the longer branch.

Each contestant has 19 of 19 points. Award yourself one point only for both the decision and the number. [Play the rounds](../../Contest.md) or check the [recorded answers](../../results/score.png).

</details>

## Reproduce the C# comparison

From the repository root, prepare the [Release build and optional subscription sessions](../../AgentRuns.md). Chapter 18 selects this project. These previews show the instruction before you send it. Add `-Live` only to the last two commands for an actual service request.

```powershell
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 18 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 18 -Full
```

### Which operation did the lookup confirm?

Pause the trace while M8 has the only confirmed lookup. Accepting any lookup credits M7 too early, while matching the identifiers leaves M7 unknown until its own lookup arrives.

![The two command events agree on 1 case. Pause the trace while M8 has the only confirmed lookup. Accepting any lookup credits M7 too early, while matching the identifiers leaves M7 unknown until its own lookup arrives.](runs/paired.png)

If M7 looks confirmed in both views, remove its lookup from the replay and check the operation, trace and parent identifiers on the remaining span. A trace missing that lookup cannot settle the booking without a separate receipt for M7.

The chapter view above selects actual rows from the complete 30-case run. Open the two records below for each case. The viewer displays the clients’ tool events. Only the separate prediction round earns a point.

<details>
<summary>Claude Code · default · command, result and text</summary>

![Claude Code default result. M8’s lookup cannot establish M7’s outcome. Matching the identifiers leaves M7 unknown until its own lookup arrives.](runs/default-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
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
<summary>ChatGPT Codex · default · command, result and text</summary>

![ChatGPT Codex default result. M8’s lookup cannot establish M7’s outcome. Matching the identifiers leaves M7 unknown until its own lookup arrives.](runs/default-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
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

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build`

![M8’s lookup cannot establish M7’s outcome. Matching the identifiers leaves M7 unknown until its own lookup arrives.](runs/default.png)

<details>
<summary>Read the output as text</summary>

```text
M7  move=reply-lost  lookup=confirmed
M8  move=reply-lost  lookup=confirmed
M7 without the lookup span = unknown
Synthetic private marker rejected.
M7 | any lookup=confirmed | matching=unknown | after M7 lookup=confirmed
```

</details>
