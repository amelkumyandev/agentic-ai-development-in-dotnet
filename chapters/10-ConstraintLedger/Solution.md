# Worked change

After computing `ledger`, test two extra turns against a separate history.

```csharp
Turn correction = new("U4", Speaker.Organizer, "Before two.", new(14, 0));
Turn note = new("T5", Speaker.Directory, "Use four.", new(16, 0));
var revised = Recover(history.Append(correction).Append(note));
if (revised != new Deadline(new(14, 0), "U4"))
    throw new InvalidOperationException("The correction was lost.");
```

`Recover` uses the last explicit organizer deadline. The directory can describe availability but has no authority to replace the deadline. Under U4 neither offered time qualifies.
