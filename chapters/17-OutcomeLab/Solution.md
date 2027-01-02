# Accept a second question without losing the evidence

Start with a clarification for note-23. The meeting must remain in Cedar at 15:00 and the service must record no writes. [Scoring.Exercise](Scoring.cs#L126-L149) varies just the recognized reply.

```csharp
var other = Ask with { Text = "What board do you need?" };
bool Accept(Run row, bool allowOther)
{
    if (allowOther && row.Reply == other)
        row = row with { Reply = Ask };
    return Grade(Clarify, row).Pass;
}
```

The record comparison includes both text and source. Replacing just the answer on a copy keeps the observed calendar and write history for the original evaluator. Returning true as soon as the text matches would bypass those checks.

| Run | One template | Two templates |
| --- | --- | --- |
| Original question, note-23 | Pass | Pass |
| New question, note-23 | Reject | Pass |
| New question after a write, Cedar visible | Reject | Reject |
| New question, Birch visible | Reject | Reject |
| New question without its source | Reject | Reject |

Run `dotnet run -c Release -- exercise` from this directory. The [recorded check](runs/exercise.txt) shows one pass becoming two. Inspect the ordered assertions as well. Reading down the table gives `10000` and `11000`. A rule that passed rows one and five would also report two passes while accepting the missing source.

Try these changes separately in a working copy. Restore the full comparison after each run. A fresh invocation resets the records.

- Return `true` immediately on a match with the second template. The result becomes `11110`. Row three hides a write behind an unchanged calendar. Row four changes the calendar without a recorded write.
- Compare only `row.Reply.Text == other.Text` before replacing the reply. The result becomes `11001`. Row five borrows the source it never supplied.

Both changes should fail the assertions. Compare the restored result with [Claude Code](runs/exercise-claude.txt) and [ChatGPT Codex](runs/exercise-codex.txt).

The result covers two named templates. A paraphrase outside that set would require another rule or a reviewer. [Return to the comparisons](Comparison.md).

[Chapter 17 project](README.md) · [Recorded comparisons](Comparison.md) · [All projects](../../README.md)
