# Exercise 9. When does P9 win?

Work inside this directory. Read [the two orderings and the six checks](Comparison.cs). The question has direction (1, 0). P4 is effective from 1 June. P9 becomes effective on 4 June. Both normally have coordinates (4, 1). A separate organization rule prefers the latest effective policy **only on an equal score**.

```sh
dotnet run -c Release -- exercise
```

| Input | Score, then ID | Score, then latest start, then ID |
| --- | --- | --- |
| P4 alone | P4 | P4 |
| P9 first | P4 | P9 |
| P4 first | P4 | P9 |
| Equal dates | P4 | P4 |
| P9 starts tomorrow | P4 | P4 |
| P9 has coordinates (3, 1) | P4 | P4 |

The two calls to Best receive the same filtered rows. Both order by score. The second inserts this line before the final ordering by ID.

```csharp
if (recent) ranked = ranked.ThenByDescending(h => h.Item.From);
```

A second OrderByDescending would restart the ordering. The weaker P9 is the counterexample. Its cosine is 3/√10, about 0.949, which clears the floor but loses to 4/√17, about 0.970. A tie policy cannot override that difference. Neither ordering can revive a future record because neither sees it.

In a disposable copy, omit the line and rebuild. The first row should pass and the second should fail. Restore it and try the run twice. Reversing the input order should have no effect. If the policy owner has never authorized a recency rule, a disagreement over the same fact may still need review.
