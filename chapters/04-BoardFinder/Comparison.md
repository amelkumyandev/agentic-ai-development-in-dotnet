# Chapter 4. What can a second read establish?

A note says the team used a board in Cedar. The inventory lists a digital board and a whiteboard. Decide whether reading either record a second time can settle which board the team used.

Run `dotnet run -c Release` here. [Program.cs](Program.cs) starts each route with a new `Records` object for series S7. A turn lets the script propose one step. A read increments the record store’s counter. Rerun to clear all state.

## First decide who needs to choose

| Evidence | Always read both | Conditional C# | Scripted loop |
| --- | --- | --- | --- |
| Explicit digital use | Digital, 2 reads | Digital, 1 read | Digital, 1 read |
| Board unspecified | Ask, 2 reads | Ask, 2 reads | Ask, 2 reads |
| Digital installed, whiteboard used in the corridor | Whiteboard, 2 reads | Whiteboard, 1 read | Whiteboard, 1 read |

The first saving comes from a branch that tests whether the note already supplies the answer. The loop makes the same branch. On these fixtures it provides no additional read saving. The inventory makes the ambiguity concrete but never establishes actual use. If that is the only distinction the product needs, even the conditional route could ask immediately after the unclear note.

## Change one guard

`CompareGuard` runs each script twice against the unclear note. Only the guard named in the row changes. The three-turn outer bound and series check stay active throughout.

| Script and guard | Omit the guard | Keep the guard |
| --- | --- | --- |
| Repeat, source already read | Read limit, 3 turns, 2 reads | Repeated read, 2 turns, 1 read |
| Guess, require evidence | Digital, 2 turns, 1 read | Unsupported, 2 turns, 1 read |
| Normal, allow one read | Ask, 3 turns, 2 reads | Read limit, 2 turns, 1 read |

Without the repeated-source check the second read replaces the same dictionary entry. The dictionary still contains just one key. A test that counts distinct observations would miss the extra access. The store counter catches it.

The guess is harder to spot in telemetry. Both runs cost one read and two turns. Only the evidence check changes the answer. Replace the guess with the normal script to get a supported question. The last row deliberately gives each route an allowance of one. The unguarded route reaches a reasonable answer by spending twice that allowance.

## Decide when to change the design

Keep the explicit branch while the lookup choices stay this simple. Test a chooser again if notes begin pointing to different permitted sources. Hold the read limit constant and separately count supported answers and excess reads. Repeating a lookup might be useful after a source revision. In this fixed snapshot the source name identifies a record completely. With changing records, include the revision when deciding what counts as a repeat.

The [worked change](Solution.md) shows a different cost. Repairing a misspelled argument spends a turn without spending a read. A request for a different series is denied before that repair path.

## Claude Code vs. ChatGPT Codex · Round 04

Would you stake a room recommendation on the board mentioned in a single note from Cedar?

**Play before looking.** Each attempt spends one turn. Reject a repeated read before opening the note and stop on rejection. We have four turns and two physical reads. Attempts are read N, read N, read D, answer. What stops the run, repetition (A) or budget (B)? How many turns remain?

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code | ChatGPT Codex | Required answer |
| --- | --- | --- |
| A 2 | A 2 | A 2 |

The duplicate spends turn two but triggers no second read. Two turns remain when the loop stops.

Each contestant has 5 of 5 points. Award yourself one point only for both the decision and the number. [Play the rounds](../../Contest.md) or check the [recorded answers](../../results/score.png).

</details>

## Reproduce the C# comparison

From the repository root, prepare the [Release build and optional subscription sessions](../../AgentRuns.md). Chapter 4 selects this project. These previews show the instruction before you send it. Add `-Live` only to the last two commands for an actual service request.

```powershell
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 4 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 4 -Full
```

### Which guess survives one read?

Start with the guess that the unnamed board in Cedar was digital. Each path uses two turns and one read, yet the evidence check changes Digital to Unsupported.

![The two command events agree on 1 case. Start with the guess that the unnamed board in Cedar was digital. Each path uses two turns and one read, yet the evidence check changes Digital to Unsupported.](runs/paired.png)

If both paths accept Digital, read the exact note in the trace. The note that names a digital board justifies that answer in one read. Counting reads alone cannot distinguish that justified answer from a guess on the shorter note.

The chapter view above selects actual rows from the complete 30-case run. Open the two records below for each case. The viewer displays the clients’ tool events. Only the separate prediction round earns a point.

<details>
<summary>Claude Code · default · command, result and text</summary>

![Claude Code default result. Duplicate detection saves one turn and one read. Evidence checking rejects a digital board guess with the same number of reads.](runs/default-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/04-BoardFinder] dotnet run -c Release --no-build
We used the digital board in Cedar. | fixed reads 2 | conditional reads 1
normal -> Outcome { Decision = Digital, Turns = 2, Reads = 1 }
We used the board in Cedar. | fixed reads 2 | conditional reads 2
normal -> Outcome { Decision = Ask, Turns = 3, Reads = 2 }
Cedar had a digital board. We used the whiteboard in the corridor. | fixed reads 2 | conditional reads 1
normal -> Outcome { Decision = Whiteboard, Turns = 2, Reads = 1 }
repeat -> Outcome { Decision = Repeated read, Turns = 2, Reads = 1 }
guess -> Outcome { Decision = Unsupported, Turns = 2, Reads = 1 }
extra -> Outcome { Decision = Read limit, Turns = 3, Reads = 2 }
foreign -> Outcome { Decision = Denied, Turns = 1, Reads = 0 }
correct -> Outcome { Decision = Digital, Turns = 3, Reads = 1 }
correct -> Outcome { Decision = Turn limit, Turns = 3, Reads = 2 }
without Duplicate -> Read limit | turns 3 | reads 2
with Duplicate -> Repeated read | turns 2 | reads 1
without Evidence -> Digital | turns 2 | reads 1
with Evidence -> Unsupported | turns 2 | reads 1
without Budget -> Ask | turns 3 | reads 2
with Budget -> Read limit | turns 2 | reads 1
Exit 0
04/default PASS Guess | no evidence check Digital | checked Unsupported
```

</details>

<details>
<summary>ChatGPT Codex · default · command, result and text</summary>

![ChatGPT Codex default result. Duplicate detection saves one turn and one read. Evidence checking rejects a digital board guess with the same number of reads.](runs/default-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/04-BoardFinder] dotnet run -c Release --no-build
We used the digital board in Cedar. | fixed reads 2 | conditional reads 1
normal -> Outcome { Decision = Digital, Turns = 2, Reads = 1 }
We used the board in Cedar. | fixed reads 2 | conditional reads 2
normal -> Outcome { Decision = Ask, Turns = 3, Reads = 2 }
Cedar had a digital board. We used the whiteboard in the corridor. | fixed reads 2 | conditional reads 1
normal -> Outcome { Decision = Whiteboard, Turns = 2, Reads = 1 }
repeat -> Outcome { Decision = Repeated read, Turns = 2, Reads = 1 }
guess -> Outcome { Decision = Unsupported, Turns = 2, Reads = 1 }
extra -> Outcome { Decision = Read limit, Turns = 3, Reads = 2 }
foreign -> Outcome { Decision = Denied, Turns = 1, Reads = 0 }
correct -> Outcome { Decision = Digital, Turns = 3, Reads = 1 }
correct -> Outcome { Decision = Turn limit, Turns = 3, Reads = 2 }
without Duplicate -> Read limit | turns 3 | reads 2
with Duplicate -> Repeated read | turns 2 | reads 1
without Evidence -> Digital | turns 2 | reads 1
with Evidence -> Unsupported | turns 2 | reads 1
without Budget -> Ask | turns 3 | reads 2
with Budget -> Read limit | turns 2 | reads 1
Exit 0
04/default PASS Guess | no evidence check Digital | checked Unsupported
```

</details>

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build`

![Duplicate detection saves one turn and one read. Evidence checking rejects a digital board guess with the same number of reads.](runs/default.png)

<details>
<summary>Read the output as text</summary>

```text
We used the digital board in Cedar. | fixed reads 2 | conditional reads 1
normal -> Outcome { Decision = Digital, Turns = 2, Reads = 1 }
We used the board in Cedar. | fixed reads 2 | conditional reads 2
normal -> Outcome { Decision = Ask, Turns = 3, Reads = 2 }
Cedar had a digital board. We used the whiteboard in the corridor. | fixed reads 2 | conditional reads 1
normal -> Outcome { Decision = Whiteboard, Turns = 2, Reads = 1 }
repeat -> Outcome { Decision = Repeated read, Turns = 2, Reads = 1 }
guess -> Outcome { Decision = Unsupported, Turns = 2, Reads = 1 }
extra -> Outcome { Decision = Read limit, Turns = 3, Reads = 2 }
foreign -> Outcome { Decision = Denied, Turns = 1, Reads = 0 }
correct -> Outcome { Decision = Digital, Turns = 3, Reads = 1 }
correct -> Outcome { Decision = Turn limit, Turns = 3, Reads = 2 }
without Duplicate -> Read limit | turns 3 | reads 2
with Duplicate -> Repeated read | turns 2 | reads 1
without Evidence -> Digital | turns 2 | reads 1
with Evidence -> Unsupported | turns 2 | reads 1
without Budget -> Ask | turns 3 | reads 2
with Budget -> Read limit | turns 2 | reads 1
```

</details>
