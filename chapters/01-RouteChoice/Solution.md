# RouteChoice exercise solution

Six people need a digital board for 30 minutes. Birch, Pine and Oak are all available at 13:00. Birch is 35 metres away. Pine and Oak are each 20 metres away. The earliest start still comes first. When starts are equal, choose the shortest walk. When distances also match, compare room IDs in ordinal order.

## Reproduce the failure

In [Examples.cs](Examples.cs), add the following at the end of `CheckBoundaries`, just before its closing brace. Use its existing `rooms`, `free`, `length` and `Expect`. The two new rooms inherit Birch’s capacity, equipment and availability. The changes stay local to this check.

```csharp
Room birch = rooms.Single(r => r.Id == "Birch");
Room pine = birch with { Id = "Pine", Metres = 20 };
Room oak = birch with { Id = "Oak", Metres = 20 };
var expected = new Suggest("Oak", new(13, 0));

Expect(Schedule.Choose([birch, pine, oak], 6, Need.Digital, free, length),
    expected);
Expect(Schedule.Choose([birch, oak, pine], 6, Need.Digital, free, length),
    expected);
```

From this folder, run the room checks.

```shell
dotnet run -c Release -- rooms
```

The first new check fails. The current query orders only by start time, so Birch keeps first place. Leave the original checks unchanged. They still use the original set of rooms.

## Break both ties

In [Schedule.cs](Schedule.cs), find `Schedule.Choose`. Between `.OrderBy(x => x.Start)` and `.FirstOrDefault();`, insert these two lines.

```csharp
.ThenBy(x => x.Room.Metres)
.ThenBy(x => x.Room.Id, StringComparer.Ordinal)
```

Try the first line alone. The shorter walk eliminates Birch, but the first check now receives Pine. Add the second line. The ordinal comparison places Oak before Pine in both orders.

```shell
dotnet run -c Release -- rooms
dotnet run -c Release -- all
```

Both runs should print `Boundary checks passed.` and exit successfully. The original digital request still selects Birch. The two new checks require Oak at 13:00. To reset, remove just the added test block and the two `ThenBy` calls.
