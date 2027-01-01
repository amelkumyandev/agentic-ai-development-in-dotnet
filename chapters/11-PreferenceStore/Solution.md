# Worked exercise. Alex asked us to forget

Run `dotnet run -c Release -- exercise`. [Sessions.cs](Sessions.cs) warms both paths with Alex’s Digital choice. Sam supplies a control for account isolation. The two paths read the same files at the same instant.

`cached` keeps whatever the first read returned. `evicted` discards Alex’s entry after each successful store change. A cache miss then reads the current file.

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

Remove only the second call to `evicted.Remove` on a working copy. The deletion test fails because that cache still contains Paper. Undo the edit and rerun. A broad flush could hide the bug in this example. The exercise removes only the changed key. The assertions check Sam’s returned value and file. They do not count Sam’s cache misses.

The fixed clock holds expiry out of this comparison. Even a current cache entry would need a time check if the clock could advance. A cached absence also needs invalidation after a later save. This solution assumes one writer, one in-process cache and a successful call to Remove. The [delayed event and request comparisons](Comparison.md) show why other copies need a separate test.
