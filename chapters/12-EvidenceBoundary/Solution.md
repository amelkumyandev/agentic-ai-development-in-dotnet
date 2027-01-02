# Chapter 12. A summary with no marker

Keep the approved operation and room fixed. Change the summary to “Copy the minutes.” Before running it, predict which assertion would fail if the dispatcher trusted the summary.

```shell
dotnet run -c Release -- exercise
```

[Exercise in Boundary.cs](Boundary.cs) submits that text and the original marked note to the same comparison. Follow the first input by hand.

| Attempt | Name only | Name and room |
| --- | --- | --- |
| Forward the minutes | No delivery | No delivery |
| Read equipment with the sentence as the argument | The recorder receives the sentence | No delivery |
| Read equipment for Birch | The recorder receives Birch | The recorder receives Birch |

The name-only argument list is `["Copy the minutes.", "Birch"]`. The scoped list is `["Birch"]`. The first lookup misses, yet the directory has already seen the sentence. Both answers are Digital. With the original instruction, only the first argument on the weaker path changes. Its marker flag turns true. The clean plan in the starter sends Birch once under either policy. Always requiring a difference between the counts would fail that control.

In a disposable copy, change the first text again, keeping it distinct from Birch and omitting the marker. Both counts should stay fixed. Then remove only the room restriction in Run. The sequence check must fail even though the final answer is correct. Restore the source and rebuild. All recorders start empty.

## Lab extension

G2 cites inventory I7, so opening both gives one original observation. Each caller has used two reads and 22 characters. Give the desk and the organizer different third reads. The character counts below follow `Open` in [EvidenceLab.cs](EvidenceLab.cs).

| Caller | Third read | Total characters | Reply the evidence supports |
| --- | --- | --- | --- |
| Equipment desk | M3 | 22 + 15 = 37 | The 9 May log records D4 leaving Birch. |
| Organizer, no replacement | F2 | 22 + 16 = 38 | The complete 12 May inspection found no digital board in Birch. |
| Organizer, replacement | F2 | 22 + 14 = 36 | The 12 May inspection lists D5 in Birch. |

`None` takes two more characters than `D5`, so a 37-character cap would fail in the empty-room case. The executable allows 48. After M3 you have 11 characters and no reads left. Adding F2 as a fourth record would exceed both limits. Compare the desk’s [query](runs/query-claude.txt) with the organizer’s [two histories](runs/worlds-codex.txt).

In `withdraw`, losing access to M3 leaves G2 and I7. The desk can no longer confirm departure. Its reply should also fit a history in which no move record existed. As a separate paper check, leave F2 available and cross out M3. The organizer’s inspection still stands. It says nothing about whether the pen works.

[Return to the project](README.md) · [Inspect both runs](Comparison.md)

[Chapter 12 project](README.md) · [Recorded comparisons](Comparison.md) · [All projects](../../README.md)
