# Guard a new submission by policy revision

Replace the `Checkpoint` declaration in `Program.cs`. The nullable field lets version 1 records load without the new property.

```csharp
record Checkpoint(int Version, Move Request, DateTimeOffset ApprovedUntil,
    bool Completed, int? PolicyRevision = null);
```

Replace the version guard in `Resume`.

```csharp
    if (state.Version is not (1 or 2)) return Outcome.Incompatible;
```

Inside `if (found is null)`, replace the expiry check with both checks. This preserves the ability to recognize a past commit under a previous policy.

```csharp
        const int currentPolicy = 7;
        if (state.Version == 2 && state.PolicyRevision != currentPolicy)
            return Outcome.Incompatible;
        if (clock >= state.ApprovedUntil) return Outcome.Expired;
```

Replace the existing version 2 test, including its `Incompatible` check. Leave the subsequent room conflict test in place.

```csharp
    Write(ledger, Array.Empty<Move>());
    Write(progress, checkpoint with { Version = 2, PolicyRevision = 6 });
    Check(now, Outcome.Incompatible, 0);
    Write(progress, checkpoint with { Version = 2, PolicyRevision = 7 });
    Check(now, Outcome.Submitted, 1);
    Write(progress, checkpoint with { Version = 3 });
    Check(now, Outcome.Incompatible, 1);
```

Run `dotnet run -c Release` from this chapter’s directory. Revision 6 must leave the ledger empty. Revision 7 can submit exactly one move. An unsupported format still stops recovery.
