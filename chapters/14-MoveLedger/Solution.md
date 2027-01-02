# Which room did the receipt confirm?

Predict all three replies under each policy before running the [exercise](Comparison.cs). Start in this project directory.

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

| What the service compares | First Birch | Oak under M7 | Exact Birch replay |
| --- | --- | --- | --- |
| Operation ID | Committed | Committed | Committed |
| ID and complete command | Committed | Conflict | Committed |

Send the organizer to **Birch at 13:00**. Both trials finish with one receipt, one write and D1 at version 8. The Oak reply distinguishes the policies. Replaying Birch tests whether the service preserved the original receipt when it refused Oak. Compare the printed Oak rows in [Claude Code](runs/exercise-claude.txt) and [ChatGPT Codex](runs/exercise-codex.txt). Look in `Exercise` for the assertions on the first and third calls.

As a paper variation, keep Birch and use `M7 with { Start = new TimeOnly(14, 0) }`. A check on ID and room would miss that change. The record comparison also checks the meeting, expected version and start. If the organizer actually wants Oak, obtain permission for the new intent and check the current version. A fresh identifier alone supplies no authority.

[Results and screenshots](Comparison.md) · [Project guide](README.md)

[Chapter 14 project](README.md) · [Recorded comparisons](Comparison.md) · [All projects](../../README.md)
