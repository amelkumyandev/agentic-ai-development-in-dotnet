# Replay a delayed lookup

Assume one final status for each operation. Only an immediate lookup child of the same run, with the right operation and trace, can settle it. Preserve a conflicting report for review. Do not submit another move.

Write a verdict after each arrival, then reverse all five on paper. Mark the first point where the same operation has conflicting results. Compare your implementation with [Verdict and Exercise in Investigation.cs](Investigation.cs#L316-L346).

```powershell
dotnet run -c Release -- exercise
```

| Last observation added | Answer for M7 | Reason |
| --- | --- | --- |
| M7 lost its reply | unknown | A missing reply cannot establish a commit. |
| M8 confirmed | unknown | This is the first lookup, but for another booking. |
| M7 confirmed | confirmed | The operation, trace and parent match. |
| The same M7 confirmation again | confirmed | Repeated agreement adds no new status. |
| The M7 observation with a contradictory result | review | The evidence now violates the single final status assumption. |

```csharp
static string Verdict(Row root, IEnumerable<Row> delivered)
{
    var seen = delivered.Where(r => Own(root, r)
        && r.Name == "lookup").Select(r => r.Result).Distinct();
    return seen.ToArray() switch
    {
        [] => "unknown",
        [var only] when only is "confirmed" or "rejected" => only,
        _ => "review"
    };
}
```

The unscoped `Status` takes M8’s lookup on row two. A second lookup makes its `SingleOrDefault` throw on row three. Filtering for M7 first postpones that failure to row four, where two copies match. `Verdict` keeps each matching status once with `Distinct`. An unfamiliar single value also goes to review.

**Reverse the delivery.** The first row now says `rejected`. The next introduces `confirmed` and the answer changes to `review`. The remaining rows cannot resolve the conflict. The code checks the final verdict in reverse order. The intermediate reverse answers are your paper check.

This sample scans each prefix from scratch. Checking the five forward prefixes visits 1 + 2 + 3 + 4 + 5 = 15 input rows. That keeps every intermediate answer easy to inspect. A complete single lookup can use the simpler classifier. The fixture has no transition from one legitimate final status to another. A service with revisions would need its own ordering rule.

Run the command again to reset. The assertion also checks that reversing the full set leaves the conflict unresolved. Compare the five forward answers in the [direct run](runs/exercise.txt), [Claude Code](runs/exercise-claude.txt) and [ChatGPT Codex](runs/exercise-codex.txt).

[Chapter 18 project](README.md) · [Recorded comparisons](Comparison.md) · [All projects](../../README.md)
