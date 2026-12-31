# Replace a scripted specialist with a lookup

In `Decide` in `Program.cs`, replace the second budget check and the `Proposal result` assignment. Keep the first budget check. Each test supplies the inventory for Birch on the fixture date.

```csharp
    var day = new DateOnly(2026, 9, 10);
    var directory = new Dictionary<(string Room, DateOnly Day), Claim>
    {
        [("Birch", day)] = claims[1]
    };
    Proposal result = split
        ? Lookup(first, directory, "Birch", day)
        : new Proposal(goal, claims[0], claims[1], "Birch", new TimeOnly(13, 0));
```

Replace the `RoomSpecialist` function.

```csharp
static Proposal Lookup(Handoff input,
    IReadOnlyDictionary<(string Room, DateOnly Day), Claim> directory,
    string room, DateOnly day) =>
    new(input.Window, input.Required, directory[(room, day)], room, new TimeOnly(13, 0));
```

Change the `expectedCalls` line in `Check`. The budget here counts scripted model turns only.

```csharp
    int expectedCalls = Math.Min(limit, 1);
```

Replace the final one-turn test with two tests.

```csharp
Check(true, same, 1, "Birch at 13:00");
Check(true, same, 0, "Stop at the call limit");
```

Run `dotnet run -c Release` from this chapter’s directory. The `Pair` route now spends one scripted model turn plus a local lookup. Its original conflict and missing-source checks still run. The zero-turn case stops before the first step.
