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
