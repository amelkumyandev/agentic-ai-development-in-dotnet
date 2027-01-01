# Replay a delayed lookup

Assume one final status for each operation. Only an immediate lookup child of the same run, with the right operation and trace, can settle it. Preserve a conflicting report for review. Do not submit another move.

First try the change with the starter. Then compare your implementation with [Verdict and Exercise in Investigation.cs](Investigation.cs#L316-L346).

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

A search for the first lookup gets the second row wrong. Using a single-element query on all the matching rows fails when the same observation arrives again. The solution selects the matching results, removes repeated values and handles each possible set. An unfamiliar single value also goes to review.

This sample scans each prefix from scratch. Five events need at most 1 + 2 + 3 + 4 + 5 visits to the input rows. That keeps every intermediate answer easy to inspect. A complete single lookup can use the simpler classifier. The fixture has no transition from one legitimate final status to another. A service with revisions would need its own ordering rule.

Run the command again to reset. The assertion also checks that reversing the full set leaves the conflict unresolved. Compare the [two clients and direct run](Comparison.md).
