# Guard the next submission by policy revision

Run `dotnet run -c Release -- exercise` here. In [Scenarios.Exercise](Scenarios.cs) compare the same checkpoint with `checkPolicy` off and on. Both readers understand schema 2. Only the second asks whether today's rule still covers the new booking.

[Recovery.Resume](Recovery.cs) first rejects an unknown schema or a phase that cannot proceed. While authorized to read the ledger, it checks for a conflict or an exact receipt. A matching receipt finishes the earlier operation. Unresolved delivery returns Unknown. Only the path that may create an effect reaches this sequence.

```csharp
        if (now >= saved.Until) return Outcome.Expired;
        if (!authorized) return Outcome.Denied;
        if (checkPolicy && saved.Policy != 7) return Outcome.Review;
        data.Save(saved with { Stage = Phase.Pending });
        data.Append(saved.Request);
        data.Save(saved with { Stage = Phase.Complete });
        return Outcome.Submitted;
```

| Saved policy | Evidence at restart | Result with check | Final receipts | Added by this worker |
| --- | --- | --- | --- | --- |
| 6 | Definitive absence | Review | 0 | 0 |
| Missing | Definitive absence | Review | 0 | 0 |
| 7 | Definitive absence | Submitted | 1 | 1 |
| 6 | One exact receipt | Confirmed | 1 | 0 |

The last two rows both end with one receipt for M7. Only `Submitted` adds a booking. In `Confirmed`, the worker records progress in its checkpoint while leaving the calendar alone. The current-policy row catches a worker that simply refuses every new move. Missing `Policy` also gives `Review` because the nullable value compares unequal to 7.

Move the guard on paper. Just after schema validation it would hide the earlier move in the last row. After `Append` it could return `Review` with a new booking already saved in the first row. Keep the check after reconciliation, expiry and current authorization, before saving `Pending` or appending. Compare `Skip` with `enforce` in [Claude Code](runs/exercise-claude.txt) and [ChatGPT Codex](runs/exercise-codex.txt), then find the `Past` assertion in [Scenarios.cs](Scenarios.cs).

[Project guide](README.md) · [Recorded results](Comparison.md)

[Chapter 15 project](README.md) · [Recorded comparisons](Comparison.md) · [All projects](../../README.md)
