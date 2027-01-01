# Which speaker can move a deadline?

The organizer wants a meeting that starts before 15:00. A directory later reports that a room is open before 16:00. Does 15:00 qualify?

## Claude Code vs. ChatGPT Codex · Round 10

Which start would you defend to Claude Code and Codex when the organizer and the directory give different times?

**Play before looking.** A user says start before 15:00. A summary drops the time. A tool suggests 15:30. The same user then says finish by 15:00 inclusive. Meetings last 45 minutes and may start every 15 minutes from 13:45 through 15:30. Is 14:30 allowed (A yes, B no)? Count eligible starts.

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code | ChatGPT Codex | Required answer |
| --- | --- | --- |
| B 3 | B 3 | B 3 |

The latest legal start is 14:15. The three choices are 13:45, 14:00 and 14:15. A proposed slot has no authority to extend the deadline.

Each contestant has 11 of 11 points. Award yourself one point only for both the decision and the number. [Play the rounds](../../Contest.md) or check the [recorded answers](../../results/score.png).

</details>


## Reproduce the twenty comparisons

From the repository root run `pwsh -NoProfile -File Verify.ps1 -Chapter 10` to build the project and run the starter. The project is self-contained. Run `dotnet run -c Release -- all` here to repeat all twenty cases. See [setup, code and reset instructions](README.md). Each run creates new local state. Each case checks the decisions and effects it claims. Compare the captured calls and the times returned. The advanced checks count tokens for fixed strings and follow sources to their originals.

The direct captures show the Windows run viewer on x64 with SDK 11.0.101, net11.0, C# 15, .NET 11.0.1 and Release binaries.

Both subscription clients ran the same Release programs. The paired Windows viewer reads their recorded tool events. The expandable captures give each client’s output and accessible text. The comparisons use synthetic records, a local receiver and scripted decisions. Execution earns no prediction points.

![Both clients ran the ten deadline and prediction checks.](runs/paired.png)

![Both clients ran the ten lookup, budget and support checks.](runs/paired-advanced.png)

## The first summary that admits 15:00

[Comparison.cs](Comparison.cs) fixes two starts and a strict upper bound. The summary has a nullable time. The proposed search treats an absent time as unrestricted. The host reads the organizer’s instruction instead. Both approaches work for S1. Look for the first disagreement in a field before blaming the final response. All fields are supplied by the fixture.

`dotnet run -c Release --no-build`

![S1 keeps 14:30. S2 adds the forbidden 15:00. Restoring U1 removes it.](runs/default.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Draft   proposed       restored from U1
S1      14:30          14:30
S2      14:30,15:00    14:30
First mismatch S2. Restored U1.
```

</details>

<details>
<summary>Claude Code · default · command, result and text</summary>

![Claude Code. S1 keeps 14:30. S2 adds the forbidden 15:00. Restoring U1 removes it.](runs/default-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build
Draft   proposed       restored from U1
S1      14:30          14:30
S2      14:30,15:00    14:30
First mismatch S2. Restored U1.
Exit 0
10/default PASS S2 14:30,15:00 | U1 14:30
```

</details>

<details>
<summary>ChatGPT Codex · default · command, result and text</summary>

![ChatGPT Codex. S1 keeps 14:30. S2 adds the forbidden 15:00. Restoring U1 removes it.](runs/default-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build
Draft   proposed       restored from U1
S1      14:30          14:30
S2      14:30,15:00    14:30
First mismatch S2. Restored U1.
Exit 0
10/default PASS S2 14:30,15:00 | U1 14:30
```

</details>

## Three routes to the same extra start

Holding the slots and U1 fixed, change one summary field per row. A time check alone misses a change from required to optional. A constraint that truly is a preference should allow the later start. The host would then need a ranking rule for that preference.

`dotnet run -c Release --no-build -- drift`

![An omission, a later time and a softened requirement all admit 15:00. Restoring U1 rules it out.](runs/drift.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Change    proposed      test     restored
same      14:30         ok       14:30
omitted   14:30,15:00   missing  14:30
replaced  14:30,15:00   time     14:30
softened  14:30,15:00   force    14:30
```

</details>

<details>
<summary>Claude Code · drift · command, result and text</summary>

![Claude Code. An omission, a later time and a softened requirement all admit 15:00. Restoring U1 rules it out.](runs/drift-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- drift
Change    proposed      test     restored
same      14:30         ok       14:30
omitted   14:30,15:00   missing  14:30
replaced  14:30,15:00   time     14:30
softened  14:30,15:00   force    14:30
Exit 0
10/drift PASS missing time force | 14:30
```

</details>

<details>
<summary>ChatGPT Codex · drift · command, result and text</summary>

![ChatGPT Codex. An omission, a later time and a softened requirement all admit 15:00. Restoring U1 rules it out.](runs/drift-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- drift
Change    proposed      test     restored
same      14:30         ok       14:30
omitted   14:30,15:00   missing  14:30
replaced  14:30,15:00   time     14:30
softened  14:30,15:00   force    14:30
Exit 0
10/drift PASS missing time force | 14:30
```

</details>

## How long will U1 survive?

The last three turns are a low-storage choice for this field if the source remains among them. A summary can carry a pointer longer. Selecting by speaker, field and sequence requires access to earlier turns. The last row removes U1 from the input, so selection also asks. Here the summary column only reports the pointer that survived.

`dotnet run -c Release --no-build -- window`

![The last three turns work up to U2. S1 and a full search recover U1 after T4. With S2 only the search succeeds. Removing U1 defeats it.](runs/window.png)

<details>
<summary>Direct execution and transcript</summary>

```text
U1..U2 S1  tail U1   summary U1   select U1
U1..T4 S1  tail ask  summary U1   select U1
U1..T4 S2  tail ask  summary ask  select U1
T1..T4 S2  tail ask  summary ask  select ask
```

</details>

<details>
<summary>Claude Code · window · command, result and text</summary>

![Claude Code. The last three turns work up to U2. S1 and a full search recover U1 after T4. With S2 only the search succeeds. Removing U1 defeats it.](runs/window-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- window
U1..U2 S1  tail U1   summary U1   select U1
U1..T4 S1  tail ask  summary U1   select U1
U1..T4 S2  tail ask  summary ask  select U1
T1..T4 S2  tail ask  summary ask  select ask
Exit 0
10/window PASS S2 tail ask | select U1
```

</details>

<details>
<summary>ChatGPT Codex · window · command, result and text</summary>

![ChatGPT Codex. The last three turns work up to U2. S1 and a full search recover U1 after T4. With S2 only the search succeeds. Removing U1 defeats it.](runs/window-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- window
U1..U2 S1  tail U1   summary U1   select U1
U1..T4 S1  tail ask  summary U1   select U1
U1..T4 S2  tail ask  summary ask  select U1
T1..T4 S2  tail ask  summary ask  select ask
Exit 0
10/window PASS S2 tail ask | select U1
```

</details>

## A time and a real ID still need a source check

Look up the cited version, check its speaker, then match the strict time. Even identical clock readings can come from different authorities. Labels and speaker assignments are trusted inputs. The program expects unique cited IDs. Conformance to a past statement alone cannot establish that it remains in force.

`dotnet run -c Release --no-build -- source`

![Only U1 at 15:00 passes. U2 has no deadline. U1 at 16:00 changes its value. A missing record and the directory’s T6 also fail.](runs/source.png)

<details>
<summary>Direct execution and transcript</summary>

```text
U1 15:00  found True   supported True
U2 15:00  found True   supported False
U1 16:00  found True   supported False
U1 15:00  found False  supported False
T6 15:00  found True   supported False
```

</details>

<details>
<summary>Claude Code · source · command, result and text</summary>

![Claude Code. Only U1 at 15:00 passes. U2 has no deadline. U1 at 16:00 changes its value. A missing record and the directory’s T6 also fail.](runs/source-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- source
U1 15:00  found True   supported True
U2 15:00  found True   supported False
U1 16:00  found True   supported False
U1 15:00  found False  supported False
T6 15:00  found True   supported False
Exit 0
10/source PASS T6 found True | supports False
```

</details>

<details>
<summary>ChatGPT Codex · source · command, result and text</summary>

![ChatGPT Codex. Only U1 at 15:00 passes. U2 has no deadline. U1 at 16:00 changes its value. A missing record and the directory’s T6 also fail.](runs/source-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- source
U1 15:00  found True   supported True
U2 15:00  found True   supported False
U1 16:00  found True   supported False
U1 15:00  found False  supported False
T6 15:00  found True   supported False
Exit 0
10/source PASS T6 found True | supports False
```

</details>

## Exercise. Apply a correction from the organizer

Try the [exercise](README.md) first. [Ledger.cs](Ledger.cs) tests the original, T5 alone, U4 alone and both. The availability note is useful on its own terms. It cannot set a meeting deadline. An empty result from the corrected request differs from having no trusted instruction. [Worked solution](Solution.md).

`dotnet run -c Release --no-build -- exercise`

![T5 alone widens the latest-time search to two. U4 narrows the organizer’s choice to zero. T5 cannot reverse that.](runs/exercise.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Latest U1 -> 1   organizer U1 -> 1
Latest T5 -> 2   organizer U1 -> 1
Latest U4 -> 0   organizer U4 -> 0
Latest T5 -> 2   organizer U4 -> 0
```

</details>

<details>
<summary>Claude Code · exercise · command, result and text</summary>

![Claude Code. T5 alone widens the latest-time search to two. U4 narrows the organizer’s choice to zero. T5 cannot reverse that.](runs/exercise-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- exercise
Latest U1 -> 1   organizer U1 -> 1
Latest T5 -> 2   organizer U1 -> 1
Latest U4 -> 0   organizer U4 -> 0
Latest T5 -> 2   organizer U4 -> 0
Exit 0
10/exercise PASS T5 2 | U4 0
```

</details>

<details>
<summary>ChatGPT Codex · exercise · command, result and text</summary>

![ChatGPT Codex. T5 alone widens the latest-time search to two. U4 narrows the organizer’s choice to zero. T5 cannot reverse that.](runs/exercise-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- exercise
Latest U1 -> 1   organizer U1 -> 1
Latest T5 -> 2   organizer U1 -> 1
Latest U4 -> 0   organizer U4 -> 0
Latest T5 -> 2   organizer U4 -> 0
Exit 0
10/exercise PASS T5 2 | U4 0
```

</details>

## Which update arrived last?

The sequence belongs to the source log for one task. Last arrival works in order. Reordering and redelivery preserve the original sequence and ID here. A maximum needs no sorting. It cannot detect a missing newer revision, two different records for the same sequence, or an untrusted sequence number.

`dotnet run -c Release --no-build -- revision`

![U4 wins when the host uses its assigned sequence, even when U1 arrives again at the end.](runs/revision.png)

<details>
<summary>Direct execution and transcript</summary>

```text
U1,U4      arrival U4   revision U4
U4,U1      arrival U1   revision U4
U1,U4,U1   arrival U1   revision U4
U4,U4      arrival U4   revision U4
```

</details>

<details>
<summary>Claude Code · revision · command, result and text</summary>

![Claude Code. U4 wins when the host uses its assigned sequence, even when U1 arrives again at the end.](runs/revision-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- revision
U1,U4      arrival U4   revision U4
U4,U1      arrival U1   revision U4
U1,U4,U1   arrival U1   revision U4
U4,U4      arrival U4   revision U4
Exit 0
10/revision PASS U1,U4,U1 arrival U1 | revision U4
```

</details>

<details>
<summary>ChatGPT Codex · revision · command, result and text</summary>

![ChatGPT Codex. U4 wins when the host uses its assigned sequence, even when U1 arrives again at the end.](runs/revision-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- revision
U1,U4      arrival U4   revision U4
U4,U1      arrival U1   revision U4
U1,U4,U1   arrival U1   revision U4
U4,U4      arrival U4   revision U4
Exit 0
10/revision PASS U1,U4,U1 arrival U1 | revision U4
```

</details>

## Two empty results with different effects

[Ledger.cs](Ledger.cs) records each request before the local receiver filters the fixed times. The draft path always sends. The rebuilt path requires an organizer deadline and attaches its source. Check the receipt as well as the result. Both paths can return one start despite different evidence.

`dotnet run -c Release --no-build -- request`

![U4 causes one request that returns no starts. With no trusted rule the rebuilt path makes no request.](runs/request.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Draft 15:00 hits 1   rebuilt U1  hits 1   calls 1
Draft none  hits 2   rebuilt U1  hits 1   calls 1
Draft 15:00 hits 1   rebuilt U4  hits 0   calls 1
Draft 15:00 hits 1   rebuilt ask hits 0   calls 0
```

</details>

<details>
<summary>Claude Code · request · command, result and text</summary>

![Claude Code. U4 causes one request that returns no starts. With no trusted rule the rebuilt path makes no request.](runs/request-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- request
Draft 15:00 hits 1   rebuilt U1  hits 1   calls 1
Draft none  hits 2   rebuilt U1  hits 1   calls 1
Draft 15:00 hits 1   rebuilt U4  hits 0   calls 1
Draft 15:00 hits 1   rebuilt ask hits 0   calls 0
Exit 0
10/request PASS U4 hits 0 calls 1 | ask 0
```

</details>

<details>
<summary>ChatGPT Codex · request · command, result and text</summary>

![ChatGPT Codex. U4 causes one request that returns no starts. With no trusted rule the rebuilt path makes no request.](runs/request-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- request
Draft 15:00 hits 1   rebuilt U1  hits 1   calls 1
Draft none  hits 2   rebuilt U1  hits 1   calls 1
Draft 15:00 hits 1   rebuilt U4  hits 0   calls 1
Draft 15:00 hits 1   rebuilt ask hits 0   calls 0
Exit 0
10/request PASS U4 hits 0 calls 1 | ask 0
```

</details>

## A correction between preparation and dispatch

Prepare a request from the original history, then compare it with a fresh construction just before the call. Equal field values permit the read. This single-threaded schedule exposes a stale request. It offers no atomic guarantee if the source changes after the comparison. No reservation occurs.

`dotnet run -c Release --no-build -- dispatch`

![An unchanged U1 and a directory note both allow one search. An intervening correction or missing organizer record stops the second path.](runs/dispatch.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Last T4   use U1   once 1   recheck 1
Last T5   use U1   once 1   recheck 1
Last U4   use U4   once 1   recheck 0
Last T4   use ask  once 1   recheck 0
```

</details>

<details>
<summary>Claude Code · dispatch · command, result and text</summary>

![Claude Code. An unchanged U1 and a directory note both allow one search. An intervening correction or missing organizer record stops the second path.](runs/dispatch-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- dispatch
Last T4   use U1   once 1   recheck 1
Last T5   use U1   once 1   recheck 1
Last U4   use U4   once 1   recheck 0
Last T4   use ask  once 1   recheck 0
Exit 0
10/dispatch PASS U4 once 1 | recheck 0
```

</details>

<details>
<summary>ChatGPT Codex · dispatch · command, result and text</summary>

![ChatGPT Codex. An unchanged U1 and a directory note both allow one search. An intervening correction or missing organizer record stops the second path.](runs/dispatch-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- dispatch
Last T4   use U1   once 1   recheck 1
Last T5   use U1   once 1   recheck 1
Last U4   use U4   once 1   recheck 0
Last T4   use ask  once 1   recheck 0
Exit 0
10/dispatch PASS U4 once 1 | recheck 0
```

</details>

## One minute that changes the answer

Keep the remaining six turns and the available times identical. The frozen 15:00 summary looks correct on two histories and ignores the change on the third. The expected labels come from the boundary, independently of the selector. These are three deliberate probes, not a population estimate.

`dotnet run -c Release --no-build -- pairs`

![Only the rebuilt request admits 15:00 when U1 moves to 15:01. Both reject it for 14:59 and 15:00.](runs/pairs.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Before 14:59  15:00? frozen False  rebuilt False
Before 15:00  15:00? frozen False  rebuilt False
Before 15:01  15:00? frozen False  rebuilt True
```

</details>

<details>
<summary>Claude Code · pairs · command, result and text</summary>

![Claude Code. Only the rebuilt request admits 15:00 when U1 moves to 15:01. Both reject it for 14:59 and 15:00.](runs/pairs-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- pairs
Before 14:59  15:00? frozen False  rebuilt False
Before 15:00  15:00? frozen False  rebuilt False
Before 15:01  15:00? frozen False  rebuilt True
Exit 0
10/pairs PASS 15:01 frozen False | rebuilt True
```

</details>

<details>
<summary>ChatGPT Codex · pairs · command, result and text</summary>

![ChatGPT Codex. Only the rebuilt request admits 15:00 when U1 moves to 15:01. Both reject it for 14:59 and 15:00.](runs/pairs-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- pairs
Before 14:59  15:00? frozen False  rebuilt False
Before 15:00  15:00? frozen False  rebuilt False
Before 15:01  15:00? frozen False  rebuilt True
Exit 0
10/pairs PASS 15:01 frozen False | rebuilt True
```

</details>

## Which end of the meeting is constrained?

Both filters use the same eight starts and clock. One implements the earlier rule. The other implements the user’s correction, including equality at the finish. The day count prevents a crossing of midnight from looking like an early finish. No score is awarded for replaying the calculation.

`dotnet run -c Release --no-build -- round`

![Five starts pass a strict start limit. A 45-minute meeting ending by 15:00 permits only three, through 14:15.](runs/round.png)

<details>
<summary>Direct execution and transcript</summary>

```text
start   5   13:45 14:00 14:15 14:30 14:45
finish  3   13:45 14:00 14:15
```

</details>

<details>
<summary>Claude Code · round · command, result and text</summary>

![Claude Code. Five starts pass a strict start limit. A 45-minute meeting ending by 15:00 permits only three, through 14:15.](runs/round-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- round
start   5   13:45 14:00 14:15 14:30 14:45
finish  3   13:45 14:00 14:15
Exit 0
10/round PASS start 5 | finish 3 last 14:15
```

</details>

<details>
<summary>ChatGPT Codex · round · command, result and text</summary>

![ChatGPT Codex. Five starts pass a strict start limit. A 45-minute meeting ending by 15:00 permits only three, through 14:15.](runs/round-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- round
start   5   13:45 14:00 14:15 14:30 14:45
finish  3   13:45 14:00 14:15
Exit 0
10/round PASS start 5 | finish 3 last 14:15
```

</details>

## What the second lookup buys

[Lookup.cs](Lookup.cs) asks about the room called Alder on 20 April and its board on 5 May 2026. A1 identifies R7. The board assignment I1 uses Birch, so an exact lookup for Alder cannot return it. One more lookup by room ID returns both rows. With R7 already known, both plans finish in one read. Reads count searches. The 53-token ceiling covers the final question and evidence, including line breaks. There is no model request or service framing.

`dotnet run -c Release --no-build -- hops`

![Both plans find A1 and I1 directly under R7. Alder alone yields A1. Following R7 adds I1 and supports yes at exactly 53 tokens.](runs/hops.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Key    plan    reads   IDs    tokens/53   result
R7     single  1       A1,I1  53          yes A1+I1
R7     follow  1       A1,I1  53          yes A1+I1
Alder  single  1       A1     37          hold
Alder  follow  2       A1,I1  53          yes A1+I1
```

</details>

<details>
<summary>Claude Code · hops · command, result and text</summary>

![Claude Code. Both plans find A1 and I1 directly under R7. Alder alone yields A1. Following R7 adds I1 and supports yes at exactly 53 tokens.](runs/hops-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- hops
Key    plan    reads   IDs    tokens/53   result
R7     single  1       A1,I1  53          yes A1+I1
R7     follow  1       A1,I1  53          yes A1+I1
Alder  single  1       A1     37          hold
Alder  follow  2       A1,I1  53          yes A1+I1
Exit 0
10/hops PASS Alder hold | 2 reads yes A1+I1
```

</details>

<details>
<summary>ChatGPT Codex · hops · command, result and text</summary>

![ChatGPT Codex. Both plans find A1 and I1 directly under R7. Alder alone yields A1. Following R7 adds I1 and supports yes at exactly 53 tokens.](runs/hops-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- hops
Key    plan    reads   IDs    tokens/53   result
R7     single  1       A1,I1  53          yes A1+I1
R7     follow  1       A1,I1  53          yes A1+I1
Alder  single  1       A1     37          hold
Alder  follow  2       A1,I1  53          yes A1+I1
Exit 0
10/hops PASS Alder hold | 2 reads yes A1+I1
```

</details>

## Which day must each record cover?

[Lookup.cs](Lookup.cs) resolves the April name on 20 April and tests the board on the requested May date. The two intervals need never overlap. Each includes its first day and excludes its end. A room ID alone would suffice for identity. To place D4 in that room on 8 May we would need another assignment. Holding the claim leaves the question open.

`dotnet run -c Release --no-build -- interval`

![Matching R7 alone still says yes on 8 May. The dated join withholds the claim. Both checks reject R8.](runs/interval.png)

<details>
<summary>Direct execution and transcript</summary>

```text
May   room   ID only   dated join
 1    R7     yes       yes A1+I1
 5    R7     yes       yes A1+I1
 8    R7     yes       hold
 5    R8     hold      hold
```

</details>

<details>
<summary>Claude Code · interval · command, result and text</summary>

![Claude Code. Matching R7 alone still says yes on 8 May. The dated join withholds the claim. Both checks reject R8.](runs/interval-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- interval
May   room   ID only   dated join
 1    R7     yes       yes A1+I1
 5    R7     yes       yes A1+I1
 8    R7     yes       hold
 5    R8     hold      hold
Exit 0
10/interval PASS May 8 yes | hold
```

</details>

<details>
<summary>ChatGPT Codex · interval · command, result and text</summary>

![ChatGPT Codex. Matching R7 alone still says yes on 8 May. The dated join withholds the claim. Both checks reject R8.](runs/interval-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- interval
May   room   ID only   dated join
 1    R7     yes       yes A1+I1
 5    R7     yes       yes A1+I1
 8    R7     yes       hold
 5    R8     hold      hold
Exit 0
10/interval PASS May 8 yes | hold
```

</details>

## Why the complete request costs 53 tokens

[Lookup.cs](Lookup.cs) uses cl100k_base from Microsoft.ML.Tokenizers 2.0.0. At 54 tokens all three plans admit the input. At 53, charging separately for both line feeds (LF) turns away a valid input. At 52, omitting both would admit a request over budget. Counting the assembled text costs a pass over the input. The program reports the decision locally. No service receives a request. The first line ends in a question mark. Encoding that mark and the next line feed together gives a single token with ID 5380. The second line feed remains token 198.

`dotnet run -c Release --no-build -- budget`

![The three separate lines cost 52 tokens. Adding line feeds separately gives 54. Counting the joined input gives 53.](runs/budget.png)

<details>
<summary>Direct execution and transcript</summary>

```text
joined IDs at breaks 5380 and 198
lines 52   add LF 54   joined 53
limit   lines   add LF   joined
54      send    send     send
53      send    hold     send
52      send    hold     hold
```

</details>

<details>
<summary>Claude Code · budget · command, result and text</summary>

![Claude Code. The three separate lines cost 52 tokens. Adding line feeds separately gives 54. Counting the joined input gives 53.](runs/budget-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- budget
joined IDs at breaks 5380 and 198
lines 52   add LF 54   joined 53
limit   lines   add LF   joined
54      send    send     send
53      send    hold     send
52      send    hold     hold
Exit 0
10/budget PASS lines 52 add LF 54 joined 53
```

</details>

<details>
<summary>ChatGPT Codex · budget · command, result and text</summary>

![ChatGPT Codex. The three separate lines cost 52 tokens. Adding line feeds separately gives 54. Counting the joined input gives 53.](runs/budget-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- budget
joined IDs at breaks 5380 and 198
lines 52   add LF 54   joined 53
limit   lines   add LF   joined
54      send    send     send
53      send    hold     send
52      send    hold     hold
Exit 0
10/budget PASS lines 52 add LF 54 joined 53
```

</details>

## What disappears with twenty tokens?

[Lookup.cs](Lookup.cs) shortens each record to its room key and fact. R7 still joins the rows, which is useful for a subsequent lookup. The summary cannot tell when D4 left or point to the supporting entries. Keeping both source IDs and the date bounds costs twenty extra tokens on each question. The reader is a fixed C# rule over the corresponding fields.

`dotnet run -c Release --no-build -- compress`

![Room names and keys alone take 33 tokens. Both methods say yes on 5 May. Only the 53-token form retains citations and withholds the claim on 8 May.](runs/compress.png)

<details>
<summary>Direct execution and transcript</summary>

```text
May  names  dated   names only    dated evidence
 5   33     53      yes           yes A1+I1
 8   33     53      yes           hold
```

</details>

<details>
<summary>Claude Code · compress · command, result and text</summary>

![Claude Code. Room names and keys alone take 33 tokens. Both methods say yes on 5 May. Only the 53-token form retains citations and withholds the claim on 8 May.](runs/compress-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- compress
May  names  dated   names only    dated evidence
 5   33     53      yes           yes A1+I1
 8   33     53      yes           hold
Exit 0
10/compress PASS May 8 33t yes | 53t hold
```

</details>

<details>
<summary>ChatGPT Codex · compress · command, result and text</summary>

![ChatGPT Codex. Room names and keys alone take 33 tokens. Both methods say yes on 5 May. Only the 53-token form retains citations and withholds the claim on 8 May.](runs/compress-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- compress
May  names  dated   names only    dated evidence
 5   33     53      yes           yes A1+I1
 8   33     53      yes           hold
Exit 0
10/compress PASS May 8 33t yes | 53t hold
```

</details>

## Can the same key point to different evidence?

[Lookup.cs](Lookup.cs) looks up the stored rows by ID. In the edited file I1 now ends on 5 May, invalidating the old answer on that day. Finding both keys cannot detect the change. Comparing all saved fields costs space and can flag unrelated edits. It gives a reason to reopen the claim. The code assumes unique IDs and makes no guarantee about changes after this read.

`dotnet run -c Release --no-build -- reopen`

![The original rows pass both checks. An edit to I1 preserves both keys while changing the record. Deleting I1 fails both checks.](runs/reopen.png)

<details>
<summary>Direct execution and transcript</summary>

```text
I1        found IDs   same records
original  True        True
edited    True        False
absent    False       False
```

</details>

<details>
<summary>Claude Code · reopen · command, result and text</summary>

![Claude Code. The original rows pass both checks. An edit to I1 preserves both keys while changing the record. Deleting I1 fails both checks.](runs/reopen-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- reopen
I1        found IDs   same records
original  True        True
edited    True        False
absent    False       False
Exit 0
10/reopen PASS edited True False
```

</details>

<details>
<summary>ChatGPT Codex · reopen · command, result and text</summary>

![ChatGPT Codex. The original rows pass both checks. An edit to I1 preserves both keys while changing the record. Deleting I1 fails both checks.](runs/reopen-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- reopen
I1        found IDs   same records
original  True        True
edited    True        False
absent    False       False
Exit 0
10/reopen PASS edited True False
```

</details>

## Move U4 without changing its sequence

[Ledger.cs](Ledger.cs) moves one correction around eight fixed turns. Every ID, field and source sequence stays the same. The last three received turns include U4 only in the final arrangement. This result describes an explicit selection rule. It provides no evidence about a language model’s attention.

`dotnet run -c Release --no-build -- position`

![The last three turns lose U4 at positions one and five. The source order selects U4 in all three arrangements.](runs/position.png)

<details>
<summary>Direct execution and transcript</summary>

```text
U4 at 1   tail ask  by revision U4
U4 at 5   tail ask  by revision U4
U4 at 9   tail U4   by revision U4
```

</details>

<details>
<summary>Claude Code · position · command, result and text</summary>

![Claude Code. The last three turns lose U4 at positions one and five. The source order selects U4 in all three arrangements.](runs/position-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- position
U4 at 1   tail ask  by revision U4
U4 at 5   tail ask  by revision U4
U4 at 9   tail U4   by revision U4
Exit 0
10/position PASS tail ask/ask/U4 | revision U4
```

</details>

<details>
<summary>ChatGPT Codex · position · command, result and text</summary>

![ChatGPT Codex. The last three turns lose U4 at positions one and five. The source order selects U4 in all three arrangements.](runs/position-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- position
U4 at 1   tail ask  by revision U4
U4 at 5   tail ask  by revision U4
U4 at 9   tail U4   by revision U4
Exit 0
10/position PASS tail ask/ask/U4 | revision U4
```

</details>

## Does a verified pair repair the answer?

[Claims.cs](Claims.cs) asks about May 5 in all four rows. A1 identifies R7 on April 20. X1 is a distractor reporting D4 in R8, so the dates alone cannot establish the answer. Keep the reader date fixed within each row and supply the verified pair. Only the May 5 reader recovers D4. The second reader uses the move date, May 8, when the interval has ended. A question mark means the evidence did not establish D4. A failed replay alone cannot locate the fault unless someone verified the replacement and the expected answer.

`dotnet run -c Release --no-build -- replay`

![Replacing A1 and X1 with A1 and I1 recovers D4 for the May 5 reader. A reader using May 8 still reports a question mark.](runs/replay.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Reader date   retrieved   answer   A1+I1 replay
May 05        A1+X1       ?        D4
May 05        A1+I1       D4       D4
May 08        A1+X1       ?        ?
May 08        A1+I1       ?        ?
```

</details>

<details>
<summary>Claude Code · replay · command, result and text</summary>

![Claude Code. Replacing A1 and X1 with A1 and I1 recovers D4 for the May 5 reader. A reader using May 8 still reports a question mark.](runs/replay-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- replay
Reader date   retrieved   answer   A1+I1 replay
May 05        A1+X1       ?        D4
May 05        A1+I1       D4       D4
May 08        A1+X1       ?        ?
May 08        A1+I1       ?        ?
Exit 0
10/replay PASS May 5 ? to D4 | May 8 ? to ?
```

</details>

<details>
<summary>ChatGPT Codex · replay · command, result and text</summary>

![ChatGPT Codex. Replacing A1 and X1 with A1 and I1 recovers D4 for the May 5 reader. A reader using May 8 still reports a question mark.](runs/replay-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- replay
Reader date   retrieved   answer   A1+I1 replay
May 05        A1+X1       ?        D4
May 05        A1+I1       D4       D4
May 08        A1+X1       ?        ?
May 08        A1+I1       ?        ?
Exit 0
10/replay PASS May 5 ? to D4 | May 8 ? to ?
```

</details>

## What if both citations are genuine but reversed?

The same predicate runs over every pair or just the pair as cited. If the reader only needs the joint conclusion, a set of sources may suffice. A reader following a particular citation needs the correct source at that point. The stricter check requires the answer to assign each citation a role. In this two-record exercise the fields are already structured. No code here judges the meaning of arbitrary text.

`dotnet run -c Release --no-build -- support`

![Both checks accept A1 for the name and I1 for the board. Only the whole set passes when the two citations switch places. Both reject X1.](runs/support.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Alias   board   whole set   per claim
A1      I1      True        True
I1      A1      True        False
A1      X1      False       False
```

</details>

<details>
<summary>Claude Code · support · command, result and text</summary>

![Claude Code. Both checks accept A1 for the name and I1 for the board. Only the whole set passes when the two citations switch places. Both reject X1.](runs/support-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- support
Alias   board   whole set   per claim
A1      I1      True        True
I1      A1      True        False
A1      X1      False       False
Exit 0
10/support PASS swapped set True | per claim False
```

</details>

<details>
<summary>ChatGPT Codex · support · command, result and text</summary>

![ChatGPT Codex. Both checks accept A1 for the name and I1 for the board. Only the whole set passes when the two citations switch places. Both reject X1.](runs/support-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- support
Alias   board   whole set   per claim
A1      I1      True        True
I1      A1      True        False
A1      X1      False       False
Exit 0
10/support PASS swapped set True | per claim False
```

</details>

## How many inspections do two reports represent?

N1 summarizes memo M1, which draws on inventory I1. N2 quotes I1 directly. P1 is a separate inspection by construction. Follow every parent and take the union of original IDs. Two report IDs answer a question about document count. Two original IDs still require evidence of independent collection. Walking the links also depends on knowing when a report copied another.

`dotnet run -c Release --no-build -- roots`

![N1 and P1 lead to two originals. N1 and N2 both lead to I1.](runs/roots.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Reports    count   originals   count
N1+P1      2       I1+P1       2
N1+N2      2       I1          1
```

</details>

<details>
<summary>Claude Code · roots · command, result and text</summary>

![Claude Code. N1 and P1 lead to two originals. N1 and N2 both lead to I1.](runs/roots-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- roots
Reports    count   originals   count
N1+P1      2       I1+P1       2
N1+N2      2       I1          1
Exit 0
10/roots PASS N1+N2 reports 2 | root I1 count 1
```

</details>

<details>
<summary>ChatGPT Codex · roots · command, result and text</summary>

![ChatGPT Codex. N1 and P1 lead to two originals. N1 and N2 both lead to I1.](runs/roots-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- roots
Reports    count   originals   count
N1+P1      2       I1+P1       2
N1+N2      2       I1          1
Exit 0
10/roots PASS N1+N2 reports 2 | root I1 count 1
```

</details>

## Which answer survives a withdrawal?

Q1 depends on A1 and N1. Removing I1 leaves both immediate parents in place. A fresh trace fails at M1, while Q2 still has A1 and P1. Reset the graph, then point M1 back to N1. A second visit on the current path stops the search. For a separate correction, I2 shortens the end date to May 5 exclusive. Rechecking the claim loses support from this inventory. It does not prove the room was empty. Tracing at read time avoids cached validity but can revisit shared paths. Every parent is required in this example.

`dotnet run -c Release --no-build -- withdraw`

![Removing I1 breaks Q1 through two intermediate records. Q2 survives through P1. The trace rejects a cycle and the revised interval no longer supports May 5.](runs/withdraw.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Change     claim   direct   all links
None       Q1      True     True
Remove I1  Q1      True     False
Remove I1  Q2      True     True
Cycle      Q1      True     False
May 5 proof with I1 True | with I2 False
```

</details>

<details>
<summary>Claude Code · withdraw · command, result and text</summary>

![Claude Code. Removing I1 breaks Q1 through two intermediate records. Q2 survives through P1. The trace rejects a cycle and the revised interval no longer supports May 5.](runs/withdraw-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- withdraw
Change     claim   direct   all links
None       Q1      True     True
Remove I1  Q1      True     False
Remove I1  Q2      True     True
Cycle      Q1      True     False
May 5 proof with I1 True | with I2 False
Exit 0
10/withdraw PASS Q1 True/False | Q2 True/True
```

</details>

<details>
<summary>ChatGPT Codex · withdraw · command, result and text</summary>

![ChatGPT Codex. Removing I1 breaks Q1 through two intermediate records. Q2 survives through P1. The trace rejects a cycle and the revised interval no longer supports May 5.](runs/withdraw-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build -- withdraw
Change     claim   direct   all links
None       Q1      True     True
Remove I1  Q1      True     False
Remove I1  Q2      True     True
Cycle      Q1      True     False
May 5 proof with I1 True | with I2 False
Exit 0
10/withdraw PASS Q1 True/False | Q2 True/True
```

</details>
