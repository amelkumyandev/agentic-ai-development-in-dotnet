# Exercise · Retry M7 before replacing the host

Run this from the project folder.

```powershell
dotnet run -c Release -- exercise
```

Birch at 13:00 was approved. At tick nine the calendar stored the change and lost its reply. Retry with the same identifier and target while the original host still permits writes. What should happen to the pending entry?

## Work through both calls

The Retry helper creates an independent calendar and pending slot for each path. Both first submissions return Unknown. Compare the second submission in [Exercise](Release.cs#L268-L277).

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

The simulated service recognizes a repeat of the same operation and target. Without the guard, the second call discovers the saved receipt and the host clears M7. With the guard, the call stops before dispatch. The host still owes the organizer a receipt lookup. Either path has one write, so that count alone cannot reveal the duplicate dispatch.

Repeat the exercise after switching off all writes and both attempts would be blocked by the outer switch. That would test a different condition. Use the [rollback comparison](Comparison.md) to see why the retained entry matters. A fresh process restores the starting state.
