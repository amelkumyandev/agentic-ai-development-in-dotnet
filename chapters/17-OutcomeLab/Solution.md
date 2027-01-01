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

Run `dotnet run -c Release -- exercise` from this directory. The assertions compare each vector in order. Every run resets the records. To test the guard in a working copy, compare only `row.Reply.Text == other.Text`. The fifth row then passes incorrectly and the assertion fails. Restore the full comparison and rerun.

The result covers two named templates. A paraphrase outside that set would require another rule or a reviewer. [Return to the comparisons](Comparison.md).
