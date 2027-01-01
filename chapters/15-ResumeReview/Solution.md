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

| Saved policy | Evidence | Result with check | Receipts |
|---|---|---|---|
| 6 | Definitive absence | Review | 0 |
| Missing | Definitive absence | Review | 0 |
| 7 | Definitive absence | Submitted | 1 |
| 6 | One exact receipt | Confirmed | 1 |

`Policy` is a nullable integer. A missing value compares unequal to 7. Removing the check permits one new move under policy 6. Moving the check above reconciliation would block confirmation of the older move. To see why both errors matter, change one condition at a time in a local copy and rerun the exercise.

[Back to the lab](README.md) · [Recorded results](Comparison.md)
