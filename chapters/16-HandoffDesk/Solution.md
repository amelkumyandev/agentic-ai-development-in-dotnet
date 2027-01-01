# Replace the second specialist with a room lookup

Run `dotnet run -c Release -- exercise` in this chapter directory. Start with one turn available. In [Review.Run](Review.cs), preserve the initial charge and the handoff. Charge the second turn only when the room specialist actually runs.

```csharp
        if (route != Route.Rule && !purse.Take()) return End(Decision.Stop);
        var packet = new Handoff(f.Goal, f.Need, purse.Left);
        if (route == Route.Team && !purse.Take()) return End(Decision.Stop);

        reads++;
        directory ??= new() { [("Birch", f.Room.Day)] = f.Room };
        if (!directory.TryGetValue(("Birch", packet.Goal.Day), out var row))
            return End(Decision.Unknown);

        Proposal reply = route switch
        {
            Route.Team => Specialist(packet, row),
            Route.Lookup => new(packet.Goal, packet.Need, row, One),
            Route.Solo => Suggest(f with { Room = row }),
            _ => new(f.Goal, f.Need, row, One)
        };
        return End(Judge(f, reply));
```

`Route.Lookup` builds the proposal from the packet and the returned row. Using the packet for this step does not give it the last word. The call to `Judge` still uses the file kept by the coordinator. A missing key returns Unknown before any room can be recommended. The structured key includes both room and day. Matching only one component could offer the wrong evidence.

| Case | Team | Local lookup |
|---|---|---|
| One available turn, matching inventory | Stop, 1 turn, 0 reads | Birch, 1 turn, 1 read |
| Zero turns | Stop before reading | Stop before reading |
| Two turns, correct room only tomorrow or different room today | Unknown | Unknown |
| Two turns, wrong board | Conflict | Conflict |

[Desk.Exercise](Desk.cs) supplies both misleading keys in the same dictionary. Try replacing the room in the lookup with Oak. The test must fail. Restore Birch and rerun. The first ten [comparisons](Comparison.md) also include the direct rule. If the requirement is already structured, even the first scripted turn may be unnecessary.

[Return to the project](README.md)
