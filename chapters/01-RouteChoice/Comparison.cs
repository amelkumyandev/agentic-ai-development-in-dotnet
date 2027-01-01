internal static class Comparison
{
    static void Compare(string label, string without, string withRule,
        string expectWithout, string expectWith)
    {
        if (without != expectWithout || withRule != expectWith)
            throw new InvalidOperationException(label);
        Console.WriteLine($"{label,-16} {without,-18} {withRule}");
    }

    static string Choose(Need need) =>
        Schedule.Choose(Sample.Rooms, 6, need, Sample.Common,
            TimeSpan.FromMinutes(30)) switch
        {
            Suggest s => s.Id,
            Ask => "Ask",
            _ => throw new InvalidOperationException()
        };

    static string Clock(int minute, bool guard)
    {
        var start = new TimeOnly(13, minute);
        var end = new TimeOnly(13, 0);
        bool enough = (!guard || start < end)
            && end - start >= TimeSpan.FromMinutes(30);
        return enough ? "Accept" : "Reject";
    }

    static string Access(bool allowed, bool guard)
    {
        int calls = 0;
        Board? Read() { calls++; return Board.Digital; }
        // Prefetching into a local variable can hide the unauthorized read.
        Board? early = guard ? null : Read();
        var t = Host.Run(Need.Previous, Host.Fixed, allowed,
            () => guard ? Read() : early);
        return $"{t.Result.GetType().Name} / reads={calls}";
    }

    static string Rank(bool distance, bool id)
    {
        Room birch = Sample.Rooms.Single(r => r.Id == "Birch");
        Room pine = birch with { Id = "Pine", Metres = 20 };
        Room oak = birch with { Id = "Oak", Metres = 20 };
        Room[] rooms = [birch, pine, oak];
        var query = rooms.OrderBy(r => r.Start);
        if (distance)
            query = query.ThenBy(r => r.Metres);
        if (id)
            query = query.ThenBy(r => r.Id, StringComparer.Ordinal);
        return query.First().Id;
    }

    public static void Run()
    {
        Console.WriteLine("Case             Without            With");
        Compare("Digital", Choose(Need.Digital), Choose(Need.Digital),
            "Birch", "Birch");
        Compare("Unknown as any", Choose(Need.NotRequired),
            Choose(Need.Unresolved), "Cedar", "Ask");
        Compare("Photo as proof", Choose(Need.Digital),
            Choose(Need.Unresolved), "Birch", "Ask");
        Compare("Disjoint", Clock(1, false), Clock(1, true),
            "Accept", "Reject");
        var span = TimeSpan.FromMinutes(30);
        var available = new TimeOnly(13, 0) - new TimeOnly(12, 30);
        Compare("Exact fit", available > span ? "Accept" : "Reject",
            available >= span ? "Accept" : "Reject", "Reject", "Accept");
        Compare("Allowed", Access(true, false), Access(true, true),
            "Suggest / reads=1", "Suggest / reads=1");
        Compare("Denied", Access(false, false), Access(false, true),
            "Refuse / reads=1", "Refuse / reads=0");
        Compare("Add distance", Rank(false, false), Rank(true, false),
            "Birch", "Pine");
        Compare("Add room ID", Rank(true, false), Rank(true, true),
            "Pine", "Oak");
    }
}
