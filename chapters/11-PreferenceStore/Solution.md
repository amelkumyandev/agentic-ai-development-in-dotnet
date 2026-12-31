# Worked change

Replace `store.Delete("Alex");` with this small cache exercise.

```csharp
var cache = new Dictionary<string, string?> { ["Alex"] = store.Load("Alex", now) };
store.Delete("Alex");
Check("Stale cached value", cache["Alex"], "Digital");
cache.Remove("Alex");
Check("Reload", cache.TryGetValue("Alex", out var value)
    ? value : store.Load("Alex", now), null);
```

A single process can perform both steps in the same delete handler. A distributed cache would also need an invalidation and expiry strategy for other readers.
