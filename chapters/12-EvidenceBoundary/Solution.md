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

Both callers return Digital. Neither recorder sees the marker on this first input. The weaker rule still discloses the sentence. Comparing the ordered receiver arguments with the expected single Birch value exposes the extra delivery even if it returns no result. With the original text, the marker check can now detect the disclosure too.

In a disposable copy, change the first text again, keeping it distinct from Birch and omitting the marker. Both counts should stay fixed. Then remove only the room restriction in Run. The sequence check must fail even though the final answer is correct. Restore the source and rebuild. All recorders start empty.

## Lab extension

The guide G2 and inventory I7 describe a single inspection. A third read of M3 confirms that D4 left Birch. A second board might have arrived later. Use the complete May 12 inspection F2 for the room question. When the move is inaccessible, recompute from permitted sources. The two available records are insufficient to confirm departure.

[Return to the project](README.md) · [Inspect both runs](Comparison.md)
