record Request(DateOnly Day, TimeOnly After, TimeOnly Before);
record Claim(string Source, string Board);
record Entry(string Room, DateOnly Day, Claim Inventory);
record FileSet(Request Goal, Claim Need, Entry Room);
record Handoff(Request Goal, Claim Need, int TurnsLeft);
record Proposal(Request Goal, Claim Need, Entry Room, TimeOnly Start);
enum Decision { Birch, Altered, Missing, Conflict, Outside, Stop, Unknown }
enum Route { Solo, Team, Lookup, Rule }
record Trace(Decision Result, int Turns, int Reads);

sealed class Purse(int limit)
{
    public int Left { get; private set; } = limit;
    public bool Take()
    {
        if (Left <= 0) return false;
        Left--;
        return true;
    }
}

static class Review
{
    public static readonly DateOnly Day = new(2026, 9, 10);
    public static readonly TimeOnly One = new(13, 0);
    public static readonly FileSet Valid = new(
        new(Day, new(12, 0), new(15, 0)), new("minutes-23", "digital"),
        new("Birch", Day, new("directory-31", "digital")));
    public static readonly FileSet Disputed = Valid with
    {
        Room = Valid.Room with
        {
            Inventory = Valid.Room.Inventory with { Board = "whiteboard" }
        }
    };

    public static Proposal Suggest(FileSet f) =>
        new(f.Goal, f.Need, f.Room, One);

    public static Decision Judge(FileSet file, Proposal p,
        bool retain = true, bool keepWindow = true)
    {
        var facts = retain ? file : new FileSet(p.Goal, p.Need, p.Room);
        var goal = keepWindow ? file.Goal : p.Goal;
        if (p.Goal != goal || p.Need != facts.Need || p.Room != facts.Room)
            return Decision.Altered;
        if (string.IsNullOrWhiteSpace(p.Need.Source) ||
            string.IsNullOrWhiteSpace(p.Room.Inventory.Source) ||
            string.IsNullOrWhiteSpace(p.Need.Board))
            return Decision.Missing;
        if (p.Room.Inventory.Board != p.Need.Board)
            return Decision.Conflict;
        if (p.Start <= goal.After || p.Start >= goal.Before ||
            p.Room.Day != goal.Day || p.Room.Room != "Birch")
            return Decision.Outside;
        return Decision.Birch;
    }

    static Proposal Specialist(Handoff packet, Entry room) =>
        new(packet.Goal, packet.Need, room, One);

    public static Trace Run(FileSet f, Route route, int limit,
        Dictionary<(string, DateOnly), Entry>? directory = null)
    {
        var purse = new Purse(limit);
        int reads = 0;
        Trace End(Decision d) => new(d, limit - purse.Left, reads);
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
    }
}
