# Which room did the receipt confirm?

Predict both replies before running the [exercise](Comparison.cs). Start in this project directory.

```shell
dotnet restore --locked-mode
dotnet run -c Release -- exercise
```

The first call saves M7 for Birch. The second keeps M7, D1, version 7 and 13:00 while changing the room to Oak.

```csharp
var other = M7 with { Room = "Oak" };
var answer = book.Apply(other);
```

With binding disabled, the [lookup](Ledger.cs) finds M7 and returns its saved result. Read the row before trusting that reply. Birch is still there. Even an assertion of exactly one write would pass.

For a known key, compare the complete immutable command before returning its saved decision.

```csharp
if (bind && saved.Command != move) return Status.Conflict;
return saved.Result;
```

With binding enabled the caller receives Conflict. The service leaves the original decision in place. An exact retry of M7 for Birch still receives Committed. Both trials finish with one write, one receipt and D1 at Birch, version 8.

Try changing only Start to `new TimeOnly(14, 0)` in the copy. The bound comparison should reject that change too. Restore the room variant before comparing saved transcripts. If the organizer actually wants Oak, obtain permission for that new intent and check its current version. Changing the identifier alone cannot authorize it.

[Results and screenshots](Comparison.md) · [Project guide](README.md)
