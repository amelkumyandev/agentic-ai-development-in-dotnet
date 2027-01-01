static class Ordering
{
    record Receipt(string Id, int Version, string Room);
    static readonly Receipt Birch = new("M7", 8, "Birch");
    static readonly Receipt Oak = new("M8", 9, "Oak");

    static Receipt Display(bool byVersion, params Receipt[] arrivals)
    {
        var seen = new HashSet<string>();
        var current = new Receipt("M6", 7, "Cedar");
        foreach (var item in arrivals)
        {
            if (!seen.Add(item.Id))
                continue;
            if (!byVersion || item.Version > current.Version)
                current = item;
        }
        return current;
    }

    public static void Reverse()
    {
        var last = Display(false, Oak, Birch);
        var high = Display(true, Oak, Birch);
        if (Display(false, Birch, Oak) != Oak ||
            Display(true, Birch, Oak) != Oak ||
            last != Birch || high != Oak)
            throw new InvalidOperationException("Wrong room");

        Console.WriteLine("reverse | v9 then v8");
        Console.WriteLine($"Arrival {last.Room} v{last.Version} | " +
            $"version {high.Room} v{high.Version}");
        Console.WriteLine("v8 then v9 | Oak v9 in both");
    }

    static (string M7, int Reads) Explain(
        bool verify, Receipt? ledger, params Receipt[] arrivals)
    {
        if (arrivals.Contains(Birch))
            return ("Confirmed", 0);
        if (!arrivals.Any(r => r.Version > Birch.Version))
            return ("Unknown", 0);
        if (!verify)
            return ("Confirmed", 0);

        return (ledger == Birch ? "Confirmed" : "Unknown", 1);
    }

    public static void Gap()
    {
        var guess = Explain(false, null, Oak);
        var missing = Explain(true, null, Oak);
        var found = Explain(true, Birch, Oak);
        if (Explain(false, null, Birch, Oak) != ("Confirmed", 0) ||
            Explain(true, null, Birch, Oak) != ("Confirmed", 0) ||
            guess != ("Confirmed", 0) || missing != ("Unknown", 1) ||
            Explain(true, Oak, Oak) != missing ||
            found != ("Confirmed", 1))
            throw new InvalidOperationException("Wrong gap decision");

        Console.WriteLine("gap | v9 only | did M7 commit?");
        Console.WriteLine($"Infer {guess.M7} | verify {missing.M7}");
        Console.WriteLine($"M7 receipt | {found.M7} " +
            $"after {found.Reads} read");
        Console.WriteLine("v8 then v9 | Confirmed without lookup in both");
    }

    static IEnumerable<Receipt[]> Schedules()
    {
        for (int first = 0; first < 3; first++)
        for (int second = first + 1; second < 4; second++)
        {
            Receipt[] order = [Oak, Oak, Oak, Oak];
            order[first] = order[second] = Birch;
            yield return order;
        }
    }

    public static void History()
    {
        var orders = Schedules().ToArray();
        int last = orders.Count(a => Display(false, a) == Oak);
        int high = orders.Count(a => Display(true, a) == Oak);
        if (orders.Length != 6 || last != 3 || high != 6)
            throw new InvalidOperationException("Wrong schedule count");

        Console.WriteLine("history | v8 twice and v9 twice");
        Console.WriteLine($"Oak by arrival {last}/{orders.Length} | " +
            $"by version {high}/{orders.Length}");
        Console.WriteLine("Both suppress repeated operation IDs");
    }
}
