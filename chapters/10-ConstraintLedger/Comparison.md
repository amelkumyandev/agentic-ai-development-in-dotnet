# Which speaker can move a deadline?

The organizer wants a meeting that starts before 15:00. A directory later reports that a room is open before 16:00. Does 15:00 qualify?

Run the checks from this project directory.

```sh
dotnet run -c Release
```

## Trace the first divergence

[Program.cs](Program.cs) supplies the same two starts, 14:30 and 15:00, to both selectors. The turns and extracted fields are scripted. U1 is the organizer’s instruction. S1 and S2 are successive summaries. [Comparison.cs](Comparison.cs) adds availability from the directory as T5 and tests both selectors on that identical extended history.

| Available evidence | If the newest text controls the search | If the organizer controls the deadline |
| --- | --- | --- |
| S1 retains U1 | 14:30 | 14:30 |
| S2 omits U1 | 14:30 and 15:00 | 14:30 |
| T5 supplies 16:00 | 14:30 and 15:00 | 14:30 |

Two distinct errors create the same extra candidate. S2 removes the constraint, so a missing value lets every candidate through. T5 supplies a real clock reading from the wrong speaker. A presence check catches only the first error. In both cases 15:00 violates the original strict boundary. Even a perfect summary would produce the same error if the comparison changed from less than to less than or equal.

## Repair the search

The host walks the trusted history for an explicit organizer deadline. It retains both the value and the source ID. Reapplying U1 to the available times removes 15:00. The run tests the selected times before any external request. If only the last three turns survive, even a valid directory time provides no organizer deadline. The final check requires a clarification instead of a wider search.

A new turn can make a previous deadline obsolete. The exercise allows the organizer to correct U1 and tests a later directory response. Repeating the original deadline forever would fail that case.

## Choose what to keep

A short summary works for this decision while it preserves the verified constraint. A history costs storage and has to be searched. Retaining only the current value and its source reduces that work but also loses the ability to reconstruct a disputed change unless supporting evidence remains available. This example assumes verified speaker IDs and chronological order. It measures neither summarization quality nor the cost of a live request. Rerun to rebuild the original seven turns.

[Project guide](README.md)    [Worked exercise](Solution.md)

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

## Reproduce the C# comparison

From the repository root, prepare the [Release build and optional subscription sessions](../../AgentRuns.md). Chapter 10 selects this project. These previews show the instruction before you send it. Add `-Live` only to the last two commands for an actual service request.

```powershell
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 10 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 10 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 10 -Full
```

### Who supplied the later deadline?

The directory’s later time admits two starts, including three o’clock. The organizer’s instruction U1 admits just the earlier start because the meeting must begin before three.

![The two command events agree on 1 case. The directory’s later time admits two starts, including three o’clock. The organizer’s instruction U1 admits just the earlier start because the meeting must begin before three.](runs/paired.png)

If both searches admit three o’clock, examine the earlier summary S2 before the directory speaks. S2 omits the deadline altogether. The same extra start can follow from a missing value or a value supplied by the wrong speaker, so inspect the source as well as the time.

The chapter view above selects actual rows from the complete 30-case run. Open the two records below for each case. The viewer displays the clients’ tool events. Only the separate prediction round earns a point.

<details>
<summary>Claude Code · default · command, result and text</summary>

![Claude Code default result. S2 admits two starts. The organizer’s deadline selects one. The last three turns alone trigger a question.](runs/default-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build
Original deadline 15:00 from U1
S1 Try Birch before three. Candidate times 14:30
  Search with U1 -> 14:30
S2 Try Birch. Candidate times 14:30, 15:00
  Search with U1 -> 14:30
Latest time T5 -> 2 slots | Organizer U1 -> 1 slot
Only the last three turns -> ask the organizer
First mismatch at S2. Restored U1.
Exit 0
10/default PASS Latest time T5 -> 2 slots | Organizer U1 -> 1 slot
```

</details>

<details>
<summary>ChatGPT Codex · default · command, result and text</summary>

![ChatGPT Codex default result. S2 admits two starts. The organizer’s deadline selects one. The last three turns alone trigger a question.](runs/default-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/10-ConstraintLedger] dotnet run -c Release --no-build
Original deadline 15:00 from U1
S1 Try Birch before three. Candidate times 14:30
  Search with U1 -> 14:30
S2 Try Birch. Candidate times 14:30, 15:00
  Search with U1 -> 14:30
Latest time T5 -> 2 slots | Organizer U1 -> 1 slot
Only the last three turns -> ask the organizer
First mismatch at S2. Restored U1.
Exit 0
10/default PASS Latest time T5 -> 2 slots | Organizer U1 -> 1 slot
```

</details>

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build`

![S2 admits two starts. The organizer’s deadline selects one. The last three turns alone trigger a question.](runs/default.png)

<details>
<summary>Read the output as text</summary>

```text
Original deadline 15:00 from U1
S1 Try Birch before three. Candidate times 14:30
  Search with U1 -> 14:30
S2 Try Birch. Candidate times 14:30, 15:00
  Search with U1 -> 14:30
Latest time T5 -> 2 slots | Organizer U1 -> 1 slot
Only the last three turns -> ask the organizer
First mismatch at S2. Restored U1.
```

</details>
