# Replace the second specialist with a room lookup

Run `dotnet run -c Release -- exercise` in this chapter directory. Start with one turn available. In [Review.Run](Review.cs), preserve the initial charge and the handoff. Only `Team` tries to reserve a second turn. Locate that check relative to `reads++` and predict which route will touch the directory.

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

[Desk.Exercise](Desk.cs) stores today’s valid Birch record under both misleading keys. Testing the room alone accepts tomorrow’s key. Testing the day alone accepts Oak’s. A reviewer inspecting either value would see the correct room and day. Only the exact key exposes the missing entry. In a working copy, add the missing Birch key for today to `wrong`. The `Unknown` check should now fail. Remove that key and rerun.

Check the turn and read counts in the [direct run](runs/exercise.txt), [Claude Code](runs/exercise-claude.txt) and [ChatGPT Codex](runs/exercise-codex.txt). The [direct rule](runs/routes.txt) saves even the first turn when the requirement is already structured. A room and day suffice here because the inventory holds for a whole day. If the board moves at noon, what observation would support a 13:00 recommendation?

[Return to the project](README.md)

[Chapter 16 project](README.md) · [Recorded comparisons](Comparison.md) · [All projects](../../README.md)
