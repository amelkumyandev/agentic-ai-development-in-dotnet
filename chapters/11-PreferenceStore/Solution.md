# Worked exercise. Alex asked us to forget

Run `dotnet run -c Release -- exercise`. [Sessions.cs](Sessions.cs) warms both paths with Alex’s Digital choice. Sam supplies a control for account isolation. The two paths read the same files at the same instant.

`cached` keeps the first answer. `evicted` removes Alex’s key after each successful change. Trace three distinct states. A missing key forces `Load`. A cached board and a cached `null` both count as hits. Saving a new preference must invalidate a cached absence too.

```csharp
Console.WriteLine("Step      cached     invalidate    Sam");
var cached = new Dictionary<string, string?>();
var evicted = new Dictionary<string, string?>();
Test("Before", "Digital");
store.Save("Alex", "Paper", End, true);
evicted.Remove("Alex");
Test("Edit", "Paper");
store.Delete("Alex");
evicted.Remove("Alex");
Test("Delete", null);

string? Get(Dictionary<string, string?> cache, string who)
{
    if (cache.TryGetValue(who, out var hit)) return hit;
    return cache[who] = store.Load(who, Now);
}

void Test(string step, string? expected)
{
    var stale = Get(cached, "Alex");
    var current = Get(evicted, "Alex");
    var sam = Get(evicted, "Sam");
    Check(stale == "Digital" && current == expected);
    Check(sam == "Whiteboard" && store.Load("Sam", Now) == sam);
    Console.WriteLine($"{step,-10}{stale,-11}{current ?? "none",-14}{sam}");
}
```

| Observation | Cached | Invalidate Alex | Sam on the checked path |
| --- | --- | --- | --- |
| Before | Digital | Digital | Whiteboard |
| After correction | Digital | Paper | Whiteboard |
| After deletion | Digital | No value | Whiteboard |

An untouched cache keeps suggesting Digital. To reproduce the complaint about **Paper**, keep the eviction after the edit and omit only the one after deletion in a disposable copy. The edit reloads Paper. The subsequent hit returns Paper without consulting the store, so the check for `null` fails. Restore the second `Remove` and run again. Compare the original three rows in [Claude Code](runs/exercise-claude.txt) and [ChatGPT Codex](runs/exercise-codex.txt).

Count Sam’s misses inside `Get` on paper. Removing Alex’s key leaves one initial miss for Sam. Clearing the whole dictionary twice would cause three. Both could return Whiteboard every time. The assertions check Sam’s value and read Sam’s file separately on each row. They never measure misses.

The clock stays fixed. If it advanced, a hit could skip the expiry check in `Load`. This solution assumes one writer and no overlapping reload. A reader could otherwise fetch Digital, pause while the writer saves Paper and removes the key, then put Digital back. Follow the [delayed updates and outgoing requests](Comparison.md) to see how other copies can outlive a deletion.

[Chapter 11 project](README.md) · [Recorded comparisons](Comparison.md) · [All projects](../../README.md)
