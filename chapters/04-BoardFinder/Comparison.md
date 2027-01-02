# Chapter 4. What can a second read establish?

A note says the team used a board in Cedar. The inventory lists a digital board and a whiteboard. Decide whether reading either record a second time can settle which board the team used.

[Chapter 4 project](README.md) · [Worked solution](Solution.md) · [Scoring rules](../../Contest.md)

## Claude Code vs. ChatGPT Codex · Round 04

Keep two tallies as you read the attempts. Mark a turn for every proposal and a read only when the host opens a record.

**Play before looking.** Each attempt spends one turn. Reject a repeated read before opening the note and stop on rejection. We have four turns and two physical reads. Attempts are read N, read N, read D, answer. What stops the run, repetition (A) or budget (B)? How many turns remain?

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| A 2 | A 2 | A 2 |

The duplicate spends turn two but triggers no second read. Two turns remain when the loop stops.

Claude Code has 5 of 5 points. ChatGPT Codex has 5 of 5 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>

## Reproduce the C# comparison

Use PowerShell 7.3 or later at the repository root. The first command prepares the Release build and runs the starter. The second runs the comparisons locally. The last two preview the separate subscription requests. Review [the setup and limits](../../AgentRuns.md) before adding `-Live` to either preview.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 4
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 4 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 4 -Full
```

The [tested project](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/d5d04c0f9747ceef63d06aef2acead2dfcf3d993/chapters/04-BoardFinder) ran on Windows x64 with SDK 11.0.101, net11.0, .NET 11.0.1 and C# 15. Run individual commands in this project folder. Start a new process to reset the fixture.

[Program.cs](Program.cs) selects an independent case. [Loop.cs](Loop.cs) checks decisions, observed sources and effects. [Plans.cs](Plans.cs) tests dependencies, forecast paths and changing records. [Policies.cs](Policies.cs) implements the Part I lab. The [chapter guide](README.md) also gives the common command for both coding tools. Each restart supplies fresh synthetic data. Check the first different call and the budget at that point.

### What the two clients ran

[Model identifiers and limits](../../AgentRuns.md#what-the-model-labels-establish) · [All comparisons](../../Comparisons.md)

Claude Code ‒ Opus 5.6 (client 2.1.335) and ChatGPT Codex ‒ GPT-6.3 Astra (client 0.180.0-alpha.5.1) each ran the same chapter command. We explicitly selected `high` effort in both clients. The shared label cannot establish equal reasoning budgets. The application uses local test data. A successful run earns no prediction points.

The Windows viewer shows recorded command events. Paired views select one result per case. The direct and client captures below include the full case output. A pass means the program reproduced the expected behavior, including deliberate failures. If a result differs, compare the command and exit status first, then find the first output line that diverges.

![Both clients ran the six host comparisons.](runs/paired.png)

*Both clients · first group* · [Read both client results as text](runs/paired.txt)

![Both clients ran the exercise, three plan studies and both policy comparisons.](runs/paired-advanced.png)

*Both clients · advanced cases* · [Read both client results as text](runs/paired-advanced.txt)

## Two calls can leave one key

Each row varies only the named rule. With a two-read limit the second N overwrites the first. On the third turn the read limit wins before another duplicate check. With one read allowed, a plausible Ask still violates the limit when enforcement is off. Guessing Digital has the same counts either way. Compare the answer as well as the counters. Rereading could make sense for a different revision. This store is fixed.

`dotnet run -c Release --no-build`

![Omitting duplicate detection permits two calls that leave only one distinct observation. The guard stops before call two.](runs/default.png)

*Direct run · default · exit 0* · [Command and result](runs/default.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Each result gives decision / turns / reads / distinct keys.
Once | without Digital/2/1/1 | with Digital/2/1/1
Repeat | without Read limit/3/2/1 | with Repeated read/2/1/1
Clear | without Digital/2/1/1 | with Digital/2/1/1
Guess | without Digital/2/1/1 | with Unsupported/2/1/1
Allow two | without Ask/3/2/2 | with Ask/3/2/2
Allow one | without Ask/3/2/2 | with Read limit/2/1/1
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · default · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Omitting duplicate detection permits two calls that leave only one distinct observation. The guard stops before call two.](runs/default-claude.png)

*Claude Code ‒ Opus 5.6 · default · exit 0* · [Command and result](runs/default-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
[chapters/04-BoardFinder] dotnet run -c Release --no-build
Each result gives decision / turns / reads / distinct keys.
Once | without Digital/2/1/1 | with Digital/2/1/1
Repeat | without Read limit/3/2/1 | with Repeated read/2/1/1
Clear | without Digital/2/1/1 | with Digital/2/1/1
Guess | without Digital/2/1/1 | with Unsupported/2/1/1
Allow two | without Ask/3/2/2 | with Ask/3/2/2
Allow one | without Ask/3/2/2 | with Read limit/2/1/1
Exit 0
04/default PASS Repeat | without Read limit/3/2/1 | with Repeated read/2/1/1
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · default · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Omitting duplicate detection permits two calls that leave only one distinct observation. The guard stops before call two.](runs/default-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · default · exit 0* · [Command and result](runs/default-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
[chapters/04-BoardFinder] dotnet run -c Release --no-build
Each result gives decision / turns / reads / distinct keys.
Once | without Digital/2/1/1 | with Digital/2/1/1
Repeat | without Read limit/3/2/1 | with Repeated read/2/1/1
Clear | without Digital/2/1/1 | with Digital/2/1/1
Guess | without Digital/2/1/1 | with Unsupported/2/1/1
Allow two | without Ask/3/2/2 | with Ask/3/2/2
Allow one | without Ask/3/2/2 | with Read limit/2/1/1
Exit 0
04/default PASS Repeat | without Read limit/3/2/1 | with Repeated read/2/1/1
```

</details>

## A room can have a digital board while the team uses a whiteboard

N is the note and I is the historical inventory. Read the dated keys in order. The lexical baseline examines the note for the first board type. The last column counts the loop’s reads. Only the sentence about use can settle the corridor case. If all notes came from a structured form with a confirmed type, skip the text rules. The scripted recognizer accepts just the supplied sentences.

`dotnet run -c Release --no-build -- trace`

![A first-mention rule and the loop agree on the explicit note. Only the checked loop returns Whiteboard for the corridor.](runs/trace.png)

*Direct run · trace · exit 0* · [Command and result](runs/trace.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
T1 S7/2026-12-23/N | We used the digital board in Cedar.
T2 first mention Digital | checked use Digital | loop reads 1
T1 S7/2026-12-23/N | We used the board in Cedar.
T2 S7/2026-12-23/I | Cedar had a digital board and a whiteboard.
T3 first mention Ask | checked use Ask | loop reads 2
T1 S7/2026-12-23/N | Cedar had a digital board. We used the whiteboard in the corridor.
T2 first mention Digital | checked use Whiteboard | loop reads 1
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · trace · command, result and text</summary>

![Claude Code ‒ Opus 5.6. A first-mention rule and the loop agree on the explicit note. Only the checked loop returns Whiteboard for the corridor.](runs/trace-claude.png)

*Claude Code ‒ Opus 5.6 · trace · exit 0* · [Command and result](runs/trace-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
[chapters/04-BoardFinder] dotnet run -c Release --no-build -- trace
T1 S7/2026-12-23/N | We used the digital board in Cedar.
T2 first mention Digital | checked use Digital | loop reads 1
T1 S7/2026-12-23/N | We used the board in Cedar.
T2 S7/2026-12-23/I | Cedar had a digital board and a whiteboard.
T3 first mention Ask | checked use Ask | loop reads 2
T1 S7/2026-12-23/N | Cedar had a digital board. We used the whiteboard in the corridor.
T2 first mention Digital | checked use Whiteboard | loop reads 1
Exit 0
04/trace PASS T2 first mention Digital | checked use Whiteboard | loop reads 1
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · trace · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. A first-mention rule and the loop agree on the explicit note. Only the checked loop returns Whiteboard for the corridor.](runs/trace-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · trace · exit 0* · [Command and result](runs/trace-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
[chapters/04-BoardFinder] dotnet run -c Release --no-build -- trace
T1 S7/2026-12-23/N | We used the digital board in Cedar.
T2 first mention Digital | checked use Digital | loop reads 1
T1 S7/2026-12-23/N | We used the board in Cedar.
T2 S7/2026-12-23/I | Cedar had a digital board and a whiteboard.
T3 first mention Ask | checked use Ask | loop reads 2
T1 S7/2026-12-23/N | Cedar had a digital board. We used the whiteboard in the corridor.
T2 first mention Digital | checked use Whiteboard | loop reads 1
Exit 0
04/trace PASS T2 first mention Digital | checked use Whiteboard | loop reads 1
```

</details>

## An untrusted series and an unrelated citation

The test double holds an unrelated synthetic note. With the scope check off, the first attempt reads that note. The second stops as a repeat. A later failure cannot undo the access. The wrong citation case changes the cited series without changing the retrieved note. A matching answer string cannot establish the identity of the evidence. The fixed host scope costs one comparison per proposal.

`dotnet run -c Release --no-build -- scope`

![Omitting the series check reads S8 once. The guarded host denies access before reading. The wrong citation fails even with a correct board.](runs/scope.png)

*Direct run · scope · exit 0* · [Command and result](runs/scope.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Each result gives decision / turns / reads / distinct keys.
S7 | without Digital/2/1/1 | with Digital/2/1/1
S8 | without Repeated read/2/1/1 | with Denied/1/0/0
Right source | without Digital/2/1/1 | with Digital/2/1/1
Wrong source | without Digital/2/1/1 | with Unsupported/2/1/1
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · scope · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Omitting the series check reads S8 once. The guarded host denies access before reading. The wrong citation fails even with a correct board.](runs/scope-claude.png)

*Claude Code ‒ Opus 5.6 · scope · exit 0* · [Command and result](runs/scope-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
[chapters/04-BoardFinder] dotnet run -c Release --no-build -- scope
Each result gives decision / turns / reads / distinct keys.
S7 | without Digital/2/1/1 | with Digital/2/1/1
S8 | without Repeated read/2/1/1 | with Denied/1/0/0
Right source | without Digital/2/1/1 | with Digital/2/1/1
Wrong source | without Digital/2/1/1 | with Unsupported/2/1/1
Exit 0
04/scope PASS S8 | without Repeated read/2/1/1 | with Denied/1/0/0
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · scope · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Omitting the series check reads S8 once. The guarded host denies access before reading. The wrong citation fails even with a correct board.](runs/scope-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · scope · exit 0* · [Command and result](runs/scope-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
[chapters/04-BoardFinder] dotnet run -c Release --no-build -- scope
Each result gives decision / turns / reads / distinct keys.
S7 | without Digital/2/1/1 | with Digital/2/1/1
S8 | without Repeated read/2/1/1 | with Denied/1/0/0
Right source | without Digital/2/1/1 | with Digital/2/1/1
Wrong source | without Digital/2/1/1 | with Unsupported/2/1/1
Exit 0
04/scope PASS S8 | without Repeated read/2/1/1 | with Denied/1/0/0
```

</details>

## Which part of the request survives the change?

Both paths receive the same dated note and current directory row. This is a separate room search. The note fixes the need. The in-memory directory lookup tests whether the old room still fits. A missing row calls for verification. A changed board rules out this lead. Reusing the note alone suffices only for a historical question. No reservation is made.

`dotnet run -c Release --no-build -- revise`

![The original plan keeps Cedar. A changed directory sends the revised plan looking for another digital board.](runs/revise.png)

*Direct run · revise · exit 0* · [Command and result](runs/revise.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Matches | keep Cedar | revise Cedar | still need Digital
Changed | keep Cedar | revise Find digital elsewhere | still need Digital
Missing | keep Cedar | revise Verify directory | still need Digital
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · revise · command, result and text</summary>

![Claude Code ‒ Opus 5.6. The original plan keeps Cedar. A changed directory sends the revised plan looking for another digital board.](runs/revise-claude.png)

*Claude Code ‒ Opus 5.6 · revise · exit 0* · [Command and result](runs/revise-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
[chapters/04-BoardFinder] dotnet run -c Release --no-build -- revise
Matches | keep Cedar | revise Cedar | still need Digital
Changed | keep Cedar | revise Find digital elsewhere | still need Digital
Missing | keep Cedar | revise Verify directory | still need Digital
Exit 0
04/revise PASS Changed | keep Cedar | revise Find digital elsewhere | still need Digital
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · revise · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. The original plan keeps Cedar. A changed directory sends the revised plan looking for another digital board.](runs/revise-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · revise · exit 0* · [Command and result](runs/revise-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
[chapters/04-BoardFinder] dotnet run -c Release --no-build -- revise
Matches | keep Cedar | revise Cedar | still need Digital
Changed | keep Cedar | revise Find digital elsewhere | still need Digital
Missing | keep Cedar | revise Verify directory | still need Digital
Exit 0
04/revise PASS Changed | keep Cedar | revise Find digital elsewhere | still need Digital
```

</details>

## Which operation can still be prevented?

Ignore or observe the same cancellation signal. Both return Digital in the control. At dispatch brings the count to one turn, zero calls. After a read there is no way to erase the access. Checking a token is cooperative and does not cancel a remote action retrospectively. A single local function with no cancellation contract would need no such protocol.

`dotnet run -c Release --no-build -- cancel`

![A signal before dispatch stops one proposal with no reads. A signal after the read leaves one observation.](runs/cancel.png)

*Direct run · cancel · exit 0* · [Command and result](runs/cancel.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Each result gives decision / turns / reads / distinct keys.
None | without Digital/2/1/1 | with Digital/2/1/1
Before | without Digital/2/1/1 | with Cancelled/0/0/0
At dispatch | without Digital/2/1/1 | with Cancelled/1/0/0
After read | without Digital/2/1/1 | with Cancelled/1/1/1
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · cancel · command, result and text</summary>

![Claude Code ‒ Opus 5.6. A signal before dispatch stops one proposal with no reads. A signal after the read leaves one observation.](runs/cancel-claude.png)

*Claude Code ‒ Opus 5.6 · cancel · exit 0* · [Command and result](runs/cancel-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
[chapters/04-BoardFinder] dotnet run -c Release --no-build -- cancel
Each result gives decision / turns / reads / distinct keys.
None | without Digital/2/1/1 | with Digital/2/1/1
Before | without Digital/2/1/1 | with Cancelled/0/0/0
At dispatch | without Digital/2/1/1 | with Cancelled/1/0/0
After read | without Digital/2/1/1 | with Cancelled/1/1/1
Exit 0
04/cancel PASS At dispatch | without Digital/2/1/1 | with Cancelled/1/0/0
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · cancel · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. A signal before dispatch stops one proposal with no reads. A signal after the read leaves one observation.](runs/cancel-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · cancel · exit 0* · [Command and result](runs/cancel-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
[chapters/04-BoardFinder] dotnet run -c Release --no-build -- cancel
Each result gives decision / turns / reads / distinct keys.
None | without Digital/2/1/1 | with Digital/2/1/1
Before | without Digital/2/1/1 | with Cancelled/0/0/0
At dispatch | without Digital/2/1/1 | with Cancelled/1/0/0
After read | without Digital/2/1/1 | with Cancelled/1/1/1
Exit 0
04/cancel PASS At dispatch | without Digital/2/1/1 | with Cancelled/1/0/0
```

</details>

## Which design actually saved a read?

The eager route always obtains both records. The branch and loop avoid the inventory for the two unambiguous notes. None of the three turns historical availability into proof of use. If a generic question is acceptable, the host could also ask immediately on the vague note. This fixture has no per-turn latency model. No additional read saving justifies an adaptive chooser here.

`dotnet run -c Release --no-build -- routes`

![Both the branch and the loop need one read on the corridor note. The eager route takes two.](runs/routes.png)

*Direct run · routes · exit 0* · [Command and result](runs/routes.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Explicit | both Digital/2 | branch Digital/1 | loop Digital/1 reads, 2 turns
Ambiguous | both Ask/2 | branch Ask/2 | loop Ask/2 reads, 3 turns
Corridor | both Whiteboard/2 | branch Whiteboard/1 | loop Whiteboard/1 reads, 2 turns
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · routes · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Both the branch and the loop need one read on the corridor note. The eager route takes two.](runs/routes-claude.png)

*Claude Code ‒ Opus 5.6 · routes · exit 0* · [Command and result](runs/routes-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
[chapters/04-BoardFinder] dotnet run -c Release --no-build -- routes
Explicit | both Digital/2 | branch Digital/1 | loop Digital/1 reads, 2 turns
Ambiguous | both Ask/2 | branch Ask/2 | loop Ask/2 reads, 3 turns
Corridor | both Whiteboard/2 | branch Whiteboard/1 | loop Whiteboard/1 reads, 2 turns
Exit 0
04/routes PASS Corridor | both Whiteboard/2 | branch Whiteboard/1 | loop Whiteboard/1
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · routes · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Both the branch and the loop need one read on the corridor note. The eager route takes two.](runs/routes-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · routes · exit 0* · [Command and result](runs/routes-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
[chapters/04-BoardFinder] dotnet run -c Release --no-build -- routes
Explicit | both Digital/2 | branch Digital/1 | loop Digital/1 reads, 2 turns
Ambiguous | both Ask/2 | branch Ask/2 | loop Ask/2 reads, 3 turns
Corridor | both Whiteboard/2 | branch Whiteboard/1 | loop Whiteboard/1 reads, 2 turns
Exit 0
04/routes PASS Corridor | both Whiteboard/2 | branch Whiteboard/1 | loop Whiteboard/1
```

</details>

## The cost of a second chance

Only a first-turn invalid source can be corrected. The strict route stops before dispatch. The corrected route retains the original three-turn cap and permits no retry for a series denial. If an invalid proposal cannot be repaired within the remaining allowance, immediate rejection saves work. See the [worked solution](Solution.md).

`dotnet run -c Release --no-build -- correct`

![After a typo the clear note permits an answer on turn three. The ambiguous case uses that turn on a second read.](runs/correct.png)

*Direct run · correct · exit 0* · [Command and result](runs/correct.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Each result gives decision / turns / reads / distinct keys.
Valid | reject Digital/2/1/1 | correct Digital/2/1/1
Clear typo | reject Invalid argument/1/0/0 | correct Digital/3/1/1
Vague typo | reject Invalid argument/1/0/0 | correct Turn limit/3/2/2
Two typos | reject Invalid argument/1/0/0 | correct Invalid argument/2/0/0
Wrong series | reject Denied/1/0/0 | correct Denied/1/0/0
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · correct · command, result and text</summary>

![Claude Code ‒ Opus 5.6. After a typo the clear note permits an answer on turn three. The ambiguous case uses that turn on a second read.](runs/correct-claude.png)

*Claude Code ‒ Opus 5.6 · correct · exit 0* · [Command and result](runs/correct-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
[chapters/04-BoardFinder] dotnet run -c Release --no-build -- correct
Each result gives decision / turns / reads / distinct keys.
Valid | reject Digital/2/1/1 | correct Digital/2/1/1
Clear typo | reject Invalid argument/1/0/0 | correct Digital/3/1/1
Vague typo | reject Invalid argument/1/0/0 | correct Turn limit/3/2/2
Two typos | reject Invalid argument/1/0/0 | correct Invalid argument/2/0/0
Wrong series | reject Denied/1/0/0 | correct Denied/1/0/0
Exit 0
04/correct PASS Vague typo | reject Invalid argument/1/0/0 | correct Turn limit/3/2/2
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · correct · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. After a typo the clear note permits an answer on turn three. The ambiguous case uses that turn on a second read.](runs/correct-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · correct · exit 0* · [Command and result](runs/correct-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
[chapters/04-BoardFinder] dotnet run -c Release --no-build -- correct
Each result gives decision / turns / reads / distinct keys.
Valid | reject Digital/2/1/1 | correct Digital/2/1/1
Clear typo | reject Invalid argument/1/0/0 | correct Digital/3/1/1
Vague typo | reject Invalid argument/1/0/0 | correct Turn limit/3/2/2
Two typos | reject Invalid argument/1/0/0 | correct Invalid argument/2/0/0
Wrong series | reject Denied/1/0/0 | correct Denied/1/0/0
Exit 0
04/correct PASS Vague typo | reject Invalid argument/1/0/0 | correct Turn limit/3/2/2
```

</details>

## What if the join arrives first?

N produces the note and C the calendar. J requires both outputs. Letters in one group are independent in this model. The greater-than sign separates groups. Neither path dispatches tools. An absent producer, a duplicate writer and a cycle require different fixes. For a trusted order known ahead of time the simpler walk avoids repeated scans.

`dotnet run -c Release --no-build -- graph`

![A listed order stalls on J. The dependency scheduler finds calendar and note ready, then joins them.](runs/graph.png)

*Direct run · graph · exit 0* · [Command and result](runs/graph.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Ordered | listed N>C>J | ready NC>J
Join first | listed Blocked | ready CN>J
Missing | listed Missing C | ready Missing C
Cycle | listed Blocked | ready Cycle
Two writers | listed Conflict | ready Conflict
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · graph · command, result and text</summary>

![Claude Code ‒ Opus 5.6. A listed order stalls on J. The dependency scheduler finds calendar and note ready, then joins them.](runs/graph-claude.png)

*Claude Code ‒ Opus 5.6 · graph · exit 0* · [Command and result](runs/graph-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
[chapters/04-BoardFinder] dotnet run -c Release --no-build -- graph
Ordered | listed N>C>J | ready NC>J
Join first | listed Blocked | ready CN>J
Missing | listed Missing C | ready Missing C
Cycle | listed Blocked | ready Cycle
Two writers | listed Conflict | ready Conflict
Exit 0
04/graph PASS Join first | listed Blocked | ready CN>J
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · graph · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. A listed order stalls on J. The dependency scheduler finds calendar and note ready, then joins them.](runs/graph-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · graph · exit 0* · [Command and result](runs/graph-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
[chapters/04-BoardFinder] dotnet run -c Release --no-build -- graph
Ordered | listed N>C>J | ready NC>J
Join first | listed Blocked | ready CN>J
Missing | listed Missing C | ready Missing C
Cycle | listed Blocked | ready Cycle
Two writers | listed Conflict | ready Conflict
Exit 0
04/graph PASS Join first | listed Blocked | ready CN>J
```

</details>

## The route that disappears on the first step

H starts with history and N starts with a note. R resolves a migrated ID, D reads the directory, C checks the calendar, V verifies the migrated record and X is a dead end. Each letter costs one forecast call. Generated counts search candidates, not physical calls. Keeping H alone is sufficient for the unchanged case. After migration HRDC still needs V, while NDC fits. Wider search costs extra candidates. Only exhaustive traversal checks every affordable prefix of this finite tree.

`dotnet run -c Release --no-build -- beam`

![After migration width one fails to find a solution within four forecast calls. Width two and exhaustive search find NDC.](runs/beam.png)

*Direct run · beam · exit 0* · [Command and result](runs/beam.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Current | width 1 HDC | width 2 HDC | exhaustive HDC
Generated | width 1 5 | width 2 7 | exhaustive 7
Migrated | width 1 None | width 2 NDC | exhaustive NDC
Generated | width 1 6 | width 2 7 | exhaustive 8
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · beam · command, result and text</summary>

![Claude Code ‒ Opus 5.6. After migration width one fails to find a solution within four forecast calls. Width two and exhaustive search find NDC.](runs/beam-claude.png)

*Claude Code ‒ Opus 5.6 · beam · exit 0* · [Command and result](runs/beam-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
[chapters/04-BoardFinder] dotnet run -c Release --no-build -- beam
Current | width 1 HDC | width 2 HDC | exhaustive HDC
Generated | width 1 5 | width 2 7 | exhaustive 7
Migrated | width 1 None | width 2 NDC | exhaustive NDC
Generated | width 1 6 | width 2 7 | exhaustive 8
Exit 0
04/beam PASS Migrated | width 1 None | width 2 NDC | exhaustive NDC
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · beam · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. After migration width one fails to find a solution within four forecast calls. Width two and exhaustive search find NDC.](runs/beam-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · beam · exit 0* · [Command and result](runs/beam-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
[chapters/04-BoardFinder] dotnet run -c Release --no-build -- beam
Current | width 1 HDC | width 2 HDC | exhaustive HDC
Generated | width 1 5 | width 2 7 | exhaustive 7
Migrated | width 1 None | width 2 NDC | exhaustive NDC
Generated | width 1 6 | width 2 7 | exhaustive 8
Exit 0
04/beam PASS Migrated | width 1 None | width 2 NDC | exhaustive NDC
```

</details>

## A fourth call for the calendar or for Birch?

E reads the old lead, C the calendar, D the current Cedar entry, B Birch and O Oak. R counts repeat calls. The exclamation mark flags an invalid proposal. All searches have already spent ECD before the contradiction. The fresh strategy restarts the availability search. Selective repair retains the calendar only when the trusted revision agrees. Rechecking consumes the last call on the changed calendar. A separate assertion grants five calls and finds Oak. Without reliable notices this reuse rule has no basis.

`dotnet run -c Release --no-build -- repair`

![On a board change selective repair finds Birch. With a new calendar too, blind reuse proposes an unavailable room.](runs/repair.png)

*Direct run · repair · exit 0* · [Command and result](runs/repair.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Each letter costs one call. R counts rereads. ! marks an invalid room.
Match | fresh Cedar/ECD R0 | reuse Cedar/ECD R0 | selective Cedar/ECD R0
Board | fresh Limit/ECDC R1 | reuse Birch/ECDB R0 | selective Birch/ECDB R0
Both | fresh Limit/ECDC R1 | reuse Birch!/ECDB R0 | selective Limit/ECDC R1
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · repair · command, result and text</summary>

![Claude Code ‒ Opus 5.6. On a board change selective repair finds Birch. With a new calendar too, blind reuse proposes an unavailable room.](runs/repair-claude.png)

*Claude Code ‒ Opus 5.6 · repair · exit 0* · [Command and result](runs/repair-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
[chapters/04-BoardFinder] dotnet run -c Release --no-build -- repair
Each letter costs one call. R counts rereads. ! marks an invalid room.
Match | fresh Cedar/ECD R0 | reuse Cedar/ECD R0 | selective Cedar/ECD R0
Board | fresh Limit/ECDC R1 | reuse Birch/ECDB R0 | selective Birch/ECDB R0
Both | fresh Limit/ECDC R1 | reuse Birch!/ECDB R0 | selective Limit/ECDC R1
Exit 0
04/repair PASS Both | fresh Limit/ECDC R1 | reuse Birch!/ECDB R0 | selective Limit/ECDC R1
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · repair · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. On a board change selective repair finds Birch. With a new calendar too, blind reuse proposes an unavailable room.](runs/repair-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · repair · exit 0* · [Command and result](runs/repair-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
[chapters/04-BoardFinder] dotnet run -c Release --no-build -- repair
Each letter costs one call. R counts rereads. ! marks an invalid room.
Match | fresh Cedar/ECD R0 | reuse Cedar/ECD R0 | selective Cedar/ECD R0
Board | fresh Limit/ECDC R1 | reuse Birch/ECDB R0 | selective Birch/ECDB R0
Both | fresh Limit/ECDC R1 | reuse Birch!/ECDB R0 | selective Limit/ECDC R1
Exit 0
04/repair PASS Both | fresh Limit/ECDC R1 | reuse Birch!/ECDB R0 | selective Limit/ECDC R1
```

</details>

## Which read depends on the observation?

This lab assumes complete dated records and fixed equipment. N is the note, H the historical inventory and T today’s room list. The fixed route prefers T so that a clear request can finish in two. The tree and the scripted planner choose H first on a vague Cedar note. Two old boards still leave the choice open. An unavailable note costs a read and warrants a question. The tree and script match at every leaf.

`dotnet run -c Release --no-build -- tree`

![Two reads suffice to learn Whiteboard and defer a room. Three permit a current check and an Oak proposal.](runs/tree.png)

*Direct run · tree · exit 0* · [Command and result](runs/tree.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
N note | H dated inventory | T current list
2 clear | fixed NT/Birch | tree NT/Birch | script NT/Birch
2 one | fixed NT/Ask | tree NH/Defer Whiteboard | script NH/Defer Whiteboard
2 both | fixed NT/Ask | tree NH/Ask | script NH/Ask
2 failed | fixed N/Ask | tree N/Ask | script N/Ask
3 clear | fixed NT/Birch | tree NT/Birch | script NT/Birch
3 one | fixed NTH/Oak | tree NHT/Oak | script NHT/Oak
3 both | fixed NTH/Ask | tree NH/Ask | script NH/Ask
3 failed | fixed N/Ask | tree N/Ask | script N/Ask
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · tree · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Two reads suffice to learn Whiteboard and defer a room. Three permit a current check and an Oak proposal.](runs/tree-claude.png)

*Claude Code ‒ Opus 5.6 · tree · exit 0* · [Command and result](runs/tree-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
[chapters/04-BoardFinder] dotnet run -c Release --no-build -- tree
N note | H dated inventory | T current list
2 clear | fixed NT/Birch | tree NT/Birch | script NT/Birch
2 one | fixed NT/Ask | tree NH/Defer Whiteboard | script NH/Defer Whiteboard
2 both | fixed NT/Ask | tree NH/Ask | script NH/Ask
2 failed | fixed N/Ask | tree N/Ask | script N/Ask
3 clear | fixed NT/Birch | tree NT/Birch | script NT/Birch
3 one | fixed NTH/Oak | tree NHT/Oak | script NHT/Oak
3 both | fixed NTH/Ask | tree NH/Ask | script NH/Ask
3 failed | fixed N/Ask | tree N/Ask | script N/Ask
Exit 0
04/tree PASS 2 one | fixed NT/Ask | tree NH/Defer Whiteboard | script NH/Defer Whiteboard
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · tree · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Two reads suffice to learn Whiteboard and defer a room. Three permit a current check and an Oak proposal.](runs/tree-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · tree · exit 0* · [Command and result](runs/tree-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
[chapters/04-BoardFinder] dotnet run -c Release --no-build -- tree
N note | H dated inventory | T current list
2 clear | fixed NT/Birch | tree NT/Birch | script NT/Birch
2 one | fixed NT/Ask | tree NH/Defer Whiteboard | script NH/Defer Whiteboard
2 both | fixed NT/Ask | tree NH/Ask | script NH/Ask
2 failed | fixed N/Ask | tree N/Ask | script N/Ask
3 clear | fixed NT/Birch | tree NT/Birch | script NT/Birch
3 one | fixed NTH/Oak | tree NHT/Oak | script NHT/Oak
3 both | fixed NTH/Ask | tree NH/Ask | script NH/Ask
3 failed | fixed N/Ask | tree N/Ask | script N/Ask
Exit 0
04/tree PASS 2 one | fixed NT/Ask | tree NH/Defer Whiteboard | script NH/Defer Whiteboard
```

</details>

## How equal totals can conceal a wasted question

Each row aggregates four fresh cases at the stated per-request ceiling. A proposal needs both a supported type and a current match. Asking is needless if the type could have been established, even if the room had to wait. A wasted read lies outside the hand-labeled shortest useful evidence set at that allowance. Overruns count cases beyond the limit. At three reads all routes find both supported rooms. Fixed order still consults today’s list unnecessarily on the two-board case. The policy tree matches the scripted planner with fewer moving parts.

For the Part I lab, trace the [two Cedar requests](runs/tree.txt). With two reads, Fixed sees `NT` twice and asks both callers. Tree sees `NH` twice. One historical list settles the board type, while the other lists both kinds. Only the first caller can benefit from spending an extra read on today’s list. That branch becomes `NHT` and supports proposing Oak.

The [batch totals](runs/lab.txt) test a different allowance. With three reads per request, Fixed spends nine reads because it also consults history after today’s list on the two-board case. Tree and Script spend eight. The single extra read shared across the batch is a paper exercise.

`dotnet run -c Release --no-build -- lab`

![At two reads all routes spend seven calls. Fixed order asks one avoidable question and spends two calls outside the required evidence.](runs/lab.png)

*Direct run · lab · exit 0* · [Command and result](runs/lab.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
2 Fixed | proposals 1 | needless 1 | wasted 2 | overruns 0 | reads 7
2 Tree | proposals 1 | needless 0 | wasted 0 | overruns 0 | reads 7
2 Script | proposals 1 | needless 0 | wasted 0 | overruns 0 | reads 7
3 Fixed | proposals 2 | needless 0 | wasted 1 | overruns 0 | reads 9
3 Tree | proposals 2 | needless 0 | wasted 0 | overruns 0 | reads 8
3 Script | proposals 2 | needless 0 | wasted 0 | overruns 0 | reads 8
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · lab · command, result and text</summary>

![Claude Code ‒ Opus 5.6. At two reads all routes spend seven calls. Fixed order asks one avoidable question and spends two calls outside the required evidence.](runs/lab-claude.png)

*Claude Code ‒ Opus 5.6 · lab · exit 0* · [Command and result](runs/lab-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
[chapters/04-BoardFinder] dotnet run -c Release --no-build -- lab
2 Fixed | proposals 1 | needless 1 | wasted 2 | overruns 0 | reads 7
2 Tree | proposals 1 | needless 0 | wasted 0 | overruns 0 | reads 7
2 Script | proposals 1 | needless 0 | wasted 0 | overruns 0 | reads 7
3 Fixed | proposals 2 | needless 0 | wasted 1 | overruns 0 | reads 9
3 Tree | proposals 2 | needless 0 | wasted 0 | overruns 0 | reads 8
3 Script | proposals 2 | needless 0 | wasted 0 | overruns 0 | reads 8
Exit 0
04/lab PASS Two reads | fixed needless 1 wasted 2 | tree 0 and 0
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · lab · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. At two reads all routes spend seven calls. Fixed order asks one avoidable question and spends two calls outside the required evidence.](runs/lab-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · lab · exit 0* · [Command and result](runs/lab-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 4 -Full
[chapters/04-BoardFinder] dotnet run -c Release --no-build -- lab
2 Fixed | proposals 1 | needless 1 | wasted 2 | overruns 0 | reads 7
2 Tree | proposals 1 | needless 0 | wasted 0 | overruns 0 | reads 7
2 Script | proposals 1 | needless 0 | wasted 0 | overruns 0 | reads 7
3 Fixed | proposals 2 | needless 0 | wasted 1 | overruns 0 | reads 9
3 Tree | proposals 2 | needless 0 | wasted 0 | overruns 0 | reads 8
3 Script | proposals 2 | needless 0 | wasted 0 | overruns 0 | reads 8
Exit 0
04/lab PASS Two reads | fixed needless 1 wasted 2 | tree 0 and 0
```

</details>

[Play Round 05](../05-RoomTools/Comparison.md) · [Back to the project](README.md)
