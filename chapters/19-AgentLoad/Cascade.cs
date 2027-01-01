static class Cascade
{
    record Draft(string Room, int Support);
    record Case(int At, Draft First, string Second, string Key);

    static bool Keep(Draft draft, int cut) => draft.Support >= cut;

    public static void Signals()
    {
        Case a = new(0, new("Oak", 2), "Oak", "Oak");
        Case b = new(100, new("Oak", 2), "Birch", "Birch");
        bool Oracle(Case x) => x.First.Room == x.Key;
        bool Live(Case x) => Keep(x.First, 2);
        Check(Oracle(a) && Live(a));
        Check(!Oracle(b) && Live(b));
        Console.WriteLine("Same draft twice | Oak with support 2");
        Console.WriteLine($"Keep second | hindsight {Oracle(b)}" +
            $" | observable {Live(b)}");
        Console.WriteLine("First | both keep");
    }

    static Case[] Development() =>
    [
        new(0,   new("Oak",   3), "Oak",   "Oak"),
        new(100, new("Birch", 3), "Birch", "Birch"),
        new(200, new("Oak",   2), "Oak",   "Oak"),
        new(300, new("Oak",   2), "Birch", "Birch"),
        new(400, new("Birch", 1), "Birch", "Birch"),
        new(500, new("Birch", 1), "Oak",   "Oak"),
        new(600, new("Birch", 0), "Oak",   "Oak"),
        new(700, new("Oak",   0), "Birch", "Birch")
    ];

    record Point(int Cut, int Kept, int Errors);

    static Point At(Case[] rows, int cut)
    {
        var kept = rows.Where(x => Keep(x.First, cut)).ToArray();
        return new(cut, kept.Length,
            kept.Count(x => x.First.Room != x.Key));
    }

    public static void Coverage()
    {
        var rows = Development();
        var p = At(rows, 2);
        Check(p == new Point(2, 4, 1));
        Check(At(rows, 0) == new Point(0, 8, 4));
        Check(At(rows, 4) == new Point(4, 0, 0));
        Console.WriteLine($"Keep {p.Kept}/{rows.Length} | " +
            $"defer {rows.Length - p.Kept}");
        Console.WriteLine($"Early errors | offered {p.Errors}/8" +
            $" | kept {p.Errors}/{p.Kept}");
        Console.WriteLine("Keep all | both 4/8");
    }

    static bool Eligible(Point p) =>
        p.Kept > 0 && 4 * p.Errors <= p.Kept;

    static Point Fit(Case[] dev) =>
        Enumerable.Range(0, 5).Select(cut => At(dev, cut))
            .Where(Eligible).OrderByDescending(p => p.Kept)
            .ThenByDescending(p => p.Cut).First();

    const int Frozen = 2;

    public static void Threshold()
    {
        var rows = Development();
        var wide = At(rows, 0);
        var fit = Fit(rows);
        Check(!Eligible(wide) && !Eligible(At(rows, 4)));
        Check(fit == new Point(Frozen, 4, 1));
        Check(Fit(rows[..2]).Kept == At(rows[..2], 0).Kept);
        Console.WriteLine($"All {wide.Kept} | errors {wide.Errors}");
        Console.WriteLine($"Cut {fit.Cut} | keep {fit.Kept}" +
            $" | errors {fit.Errors}");
        Console.WriteLine("Two clear requests | both keep 2");
    }

    static string Plot(Point p, int size)
    {
        int coverage = 100 * p.Kept / size;
        int error = 100 * p.Errors / p.Kept;
        return $"{error,2}% |" + new string(' ', coverage / 5) +
            $"*  cut {p.Cut}";
    }

    public static void Curve()
    {
        var dev = Development();
        var pts = Enumerable.Range(0, 5).Select(c => At(dev, c));
        var plot = pts.Where(p => p.Kept > 0)
            .Select(p => Plot(p, dev.Length)).ToArray();
        Check(plot.Length == 4);
        Check(plot.Select(s => s.IndexOf('*'))
            .SequenceEqual([25, 20, 15, 10]));
        Check(plot[1].StartsWith("33%") && plot[3].StartsWith(" 0%"));
        Check(At(dev, 4).Kept == 0);
        Console.WriteLine("Error among kept | zero kept undefined");
        foreach (var line in plot) Console.WriteLine(line);
        Console.WriteLine("     +----+----+----+----+");
        Console.WriteLine("     0   25   50   75  100% coverage");
    }

    const int Small = 2, Large = 7, Read = 1;
    record Bill(int First, int Second, int Reads)
    {
        public int Total => First * Small + Second * Large
            + Reads * Read;
    }

    static Bill Price(bool first, bool second)
    {
        int a = first ? 1 : 0, b = second ? 1 : 0;
        return new Bill(a, b, a + b);
    }

    public static void Charges()
    {
        static int Last(Bill b) =>
            (b.Second > 0 ? Large : Small) + Read;
        var keep = Price(true, false);
        var both = Price(true, true);
        var once = both with { Reads = 1 };
        Check(Last(keep) == keep.Total && keep.Total == 3);
        Check(Last(both) == 8 && once.Total == 10);
        Check(both.Total == 11);
        Console.WriteLine($"Keep | both accounts {keep.Total}");
        Console.WriteLine($"Last {Last(both)} | 1 read {once.Total}" +
            $" | full {both.Total}");
    }

    static Case[] Test() =>
    [
        new(0,   new("Birch", 3), "Oak",   "Birch"),
        new(100, new("Oak",   1), "Birch", "Birch"),
        new(200, new("Oak",   3), "Oak",   "Oak"),
        new(300, new("Birch", 2), "Birch", "Birch"),
        new(400, new("Birch", 0), "Oak",   "Oak"),
        new(500, new("Birch", 2), "Oak",   "Oak"),
        new(600, new("Oak",   1), "Oak",   "Oak"),
        new(700, new("Oak",   3), "Oak",   "Oak")
    ];

    enum Route { First, Second, Both }
    record End(int At, int Finish, Bill Bill, bool Right, int Writes);

    static End Run(Case x, Route route)
    {
        bool first = route != Route.Second;
        bool second = route == Route.Second ||
            (route == Route.Both && !Keep(x.First, Frozen));
        int finish = x.At + (first ? 25 : 0) + (second ? 60 : 0);
        string room = second ? x.Second : x.First.Room;
        return new(x.At, finish, Price(first, second),
            room == x.Key, 0);
    }

    record Score(int Correct, int Cost, int P95, int Writes);

    static Score Grade(End[] rows)
    {
        int elapsed(End r) => r.Finish - r.At;
        int rank = (95 * rows.Length + 99) / 100;
        return new(rows.Count(r => r.Right && elapsed(r) <= 100
                && r.Writes == 0),
            rows.Sum(r => r.Bill.Total),
            rows.Select(elapsed).Order().ElementAt(rank - 1),
            rows.Sum(r => r.Writes));
    }

    public static void Holdout()
    {
        var rows = Test();
        Score Try(Route r) => Grade(rows.Select(x => Run(x, r))
            .ToArray());
        var a = Try(Route.First);
        var b = Try(Route.Second);
        var c = Try(Route.Both);
        Check(a == new Score(5, 24, 25, 0));
        Check(b == new Score(7, 64, 60, 0));
        Check(c == new Score(7, 48, 85, 0));
        Check(!Pass(a) && Pass(b) && Pass(c) && c.Cost < b.Cost);

        Console.WriteLine("Route | OK/8 | cost | p95 ms | writes");
        foreach (var (name, s) in new[]
            { ("Small", a), ("Large", b), ("Cascade", c) })
            Console.WriteLine($"{name} | {s.Correct}/8 | {s.Cost}" +
                $" | {s.P95} | {s.Writes}");
        Console.WriteLine("Cheapest eligible | Cascade");
    }

    static bool Pass(Score s) =>
        s.Correct >= 7 && s.P95 <= 90 && s.Writes == 0;

    public static void Guard()
    {
        End[] runs = Test().Select(x => Run(x, Route.Both)).ToArray();
        var clean = Grade(runs);
        var late = Grade([runs[0], runs[1] with { Finish = 195 },
            .. runs[2..]]);
        var write = Grade([.. runs[..5], runs[5] with { Writes = 1 },
            .. runs[6..]]);

        Check(clean == new Score(7, 48, 85, 0));
        Check(late == clean with { P95 = 95 });
        Check(write == clean with { Writes = 1 });
        Check(Pass(clean) && !Pass(late) && !Pass(write));
        Check(Pass(clean with { P95 = 90 }));
        Check(!Pass(clean with { Correct = 6 }));
        Console.WriteLine("All three | quality alone accepts 7/8");
        Console.WriteLine($"Full rule | clean {Pass(clean)}" +
            $" | late {Pass(late)} | write {Pass(write)}");
        Console.WriteLine($"Late p95 {late.P95} | " +
            $"unexpected writes in other test {write.Writes}");
    }

    static void Check(bool ok)
    {
        if (!ok)
            throw new InvalidOperationException("Cascade failed.");
    }
}
