# Account for a third attempt

In `Program.cs`, replace the final trial in `fixedRoute`. Keep the synthetic end time unchanged to isolate the accounting change.

```csharp
    new Trial("C", 130, Outcome.Timeout, [new(100, 10), new(100, 10), new(100, 10)])
```

Replace all three `Check` invocations before the `Check` method.

```csharp
Check("Fixed", fixedRoute, new(3, 5, 2, 110, 0.60m, 0.30m));
Check("Adaptive", adaptive, new(3, 4, 2, 90, 0.36m, 0.18m));
Check("No successes", fixedRoute.Select(t => t with { Result = Outcome.Timeout }).ToArray(),
    new(3, 5, 0, 110, 0.60m, null));
```

Run `dotnet run -c Release` from this chapter’s directory. Five calls at 0.12 fictional credits each cost 0.60. Two correct outcomes yield 0.30 per correct outcome. With no successes the ratio stays undefined.
