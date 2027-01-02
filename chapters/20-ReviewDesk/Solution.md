# Exercise · Retry M7 before replacing the host

Start with writes enabled. The organizer presses twice at tick nine with the same approval, identifier and target. Predict the two replies and the state of the help desk ticket under each policy. Then run this from the project folder.

```powershell
dotnet run -c Release -- exercise
```

The service stored Birch at 13:00 and lost the first reply. A calendar showing one write is consistent with both policies. Which evidence lets the host confirm the booking?

## Work through both calls

Start with [Exercise](Release.cs#L268-L277). Both calls to the [Retry helper](Release.cs#L256-L266) start with a fresh calendar and pending slot. Both first submissions return `Unknown`. Follow the second submission to line 263, where the helper checks the pending slot that the output omits.

| Pending guard | Second result | Calendar dispatches | Writes | Pending after retry |
| --- | --- | ---: | ---: | --- |
| Off | Confirmed | 2 | 1 | Empty |
| On | Paused | 1 | 1 | M7 |

```csharp
public static void Exercise()
{
    var loose = Retry(false);
    var held = Retry(true);
    Check(loose == (State.Confirmed, 2, 1));
    Check(held == (State.Paused, 1, 1));
    Console.WriteLine("Retry M7 | both calendars have one write");
    Console.WriteLine($"Dispatches | unguarded {loose.Calls} | guarded {held.Calls}");
    Console.WriteLine($"Reply | {loose.Reply} vs {held.Reply}");
}
```

**Guard off.** [Send](Release.cs#L107-L119) counts both calls. On the second, the existing receipt matches the target, so the service skips the write. The host clears M7. Close the ticket and confirm Birch at 13:00.

**Guard on.** [Submit](Release.cs#L125-L136) returns `Paused` before the second call can reach the calendar. Keep the ticket open. Tell the organizer you’re checking the move and [look up M7](Release.cs#L138-L144). Even though the test can see one write, the host still needs a matching receipt.

Find the line that distinguishes these paths in the [direct result](runs/exercise.txt), [Claude Code](runs/exercise-claude.txt) and [ChatGPT Codex](runs/exercise-codex.txt).

On paper, switch writes off before the first press. Both submissions would stop at the outer switch, leaving the pending guard untested. Use the [rollback comparison](runs/rollback.txt) to see why the retained entry matters. A fresh process restores the starting state.

[Chapter 20 project](README.md) · [Recorded comparisons](Comparison.md) · [All projects](../../README.md)
