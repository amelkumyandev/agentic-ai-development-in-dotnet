internal readonly record struct Vector(double X, double Y)
{
    public double Cosine(Vector b)
    {
        double length = Math.Sqrt(X * X + Y * Y) * Math.Sqrt(b.X * b.X + b.Y * b.Y);
        if (length == 0) throw new ArgumentException("A zero vector has no direction.");
        return (X * b.X + Y * b.Y) / length;
    }
}

internal sealed record Passage(string Id, string Organization, DateOnly From,
    DateOnly? Until, string Text, Vector Feature)
{
    public bool Visible(string organization, DateOnly day) =>
        Organization == organization && From <= day && (Until is null || day < Until);
}

internal static class Comparison
{
    internal static readonly DateOnly Day = new(2026, 6, 4);
    internal static readonly Passage P4 =
        new("P4", "North", Day.AddDays(-3), null,
            "B17 has an electronic display.", new(4, 1));
    internal static readonly Passage P8 =
        new("P8", "North", Day.AddDays(-2), null, "C12 has a lectern.", new(0, 1));
    internal static readonly Passage X =
        new("X", "South", Day, null, "B17 has a digital board.", new(1, 0));
    private static readonly Passage Old =
        new("Old", "North", Day.AddYears(-1), Day, "B17 has a whiteboard.", new(1, 0));
    private static readonly Passage Future =
        new("Future", "North", Day.AddDays(1), null, "B17 will close.", new(1, 0));

    internal static bool Current(Passage item) => item.Visible("North", Day);
    private static Passage[] Eligible() =>
        new[] { X, Old, Future, P4, P8 }.Where(Current).ToArray();

    private static Passage? Best(IEnumerable<Passage> rows, Func<Passage, double> score,
        double floor = 0.9, bool recent = false)
    {
        var ranked = rows.Select(p => (Item: p, Score: score(p)))
            .Where(h => h.Score >= floor)
            .OrderByDescending(h => h.Score);
        if (recent) ranked = ranked.ThenByDescending(h => h.Item.From);
        return ranked.ThenBy(h => h.Item.Id, StringComparer.Ordinal)
            .Select(h => h.Item).FirstOrDefault();
    }

    private static void Scope()
    {
        Console.WriteLine("Extra    limit then filter     filter then limit");
        Console.WriteLine("         answer / scored IDs   answer / scored IDs");
        foreach (Passage? extra in new Passage?[] { null, X, Old, Future })
        {
            Passage[] rows = extra is null ? [P4, P8] : [P4, P8, extra];
            var scored = new List<string>();
            double Score(Passage item)
            {
                scored.Add(item.Id);
                return new Vector(1, 0).Cosine(item.Feature);
            }

            var winner = Best(rows, Score);
            var late = winner is not null && Current(winner) ? winner : null;
            Check(winner == (extra ?? P4) && late == (extra is null ? P4 : null));
            Check(scored.SequenceEqual(rows.Select(p => p.Id)));
            var left = $"{late?.Id ?? "none"}/{string.Join(',', scored)}";

            scored.Clear();
            var early = Best(rows.Where(Current), Score);
            Check(early == P4 && scored.SequenceEqual(["P4", "P8"]));
            Console.WriteLine($"{extra?.Id ?? "-",-8} {left,-21} " +
                $"{early!.Id}/{string.Join(',', scored)}");
        }
    }

    private static void Dates()
    {
        var oneDay = P4 with { From = Day, Until = Day.AddDays(1) };
        Console.WriteLine("Day          inclusive end    exclusive end");
        foreach (var (offset, left, right) in new[]
        {
            (-1, false, false), (0, true, true), (1, true, false), (2, false, false)
        })
        {
            var day = Day.AddDays(offset);
            bool closed = oneDay.Organization == "North" && oneDay.From <= day
                && (oneDay.Until is null || day <= oneDay.Until);
            bool open = oneDay.Visible("North", day);
            Check(closed == left && open == right);
            Console.WriteLine($"{day:yyyy-MM-dd}   {closed,-16} {open}");
        }
    }

    private static void Literal()
    {
        var rows = Eligible();
        Check(rows.SequenceEqual([P4, P8]));
        Console.WriteLine("Query            literal    cosine");
        Compare("B17", new(1, 0), P4, P4);
        Compare("digital board", new(1, 0), null, P4);
        Compare("C12", new(1, 1), P8, null);
        Compare("catering", new(-1, -1), null, null);

        void Compare(string text, Vector query, Passage? expectedA, Passage? expectedB)
        {
            var a = Best(rows, p =>
                p.Text.Contains(text, StringComparison.OrdinalIgnoreCase) ? 1 : 0);
            var b = Best(rows, p => query.Cosine(p.Feature));
            Check(a == expectedA && b == expectedB);
            Console.WriteLine($"{text,-16} {a?.Id ?? "none",-10} {b?.Id ?? "none"}");
        }
    }

    private static void Cutoff()
    {
        Console.WriteLine("Question   top score    always top   floor 0.9");
        Compare("B17", new(1, 0), P4, P4);
        Compare("C12", new(1, 1), P4, null);
        Compare("catering", new(-1, -1), P8, null);

        static void Compare(string label, Vector q, Passage top, Passage? kept)
        {
            double Score(Passage p) => q.Cosine(p.Feature);
            var a = Best(Eligible(), Score, double.NegativeInfinity);
            var b = Best(Eligible(), Score);
            Check(a == top && b == kept);
            Console.WriteLine($"{label,-10} {Score(a!),8:F3}     " +
                $"{a!.Id,-12} {b?.Id ?? "none"}");
        }
    }

    private static void Exercise()
    {
        var p9 = new Passage("P9", "North", Day, null,
            "B17 has a digital board.", P4.Feature);
        Console.WriteLine("Same query       ID only    newest then ID");
        Trial("P4 alone", [P4], P4, P4);
        Trial("P9 first", [p9, P4], P4, p9);
        Trial("P4 first", [P4, p9], P4, p9);
        Trial("equal date", [p9 with { From = P4.From }, P4], P4, P4);
        Trial("future P9", [p9 with { From = Day.AddDays(1) }, P4], P4, P4);
        Trial("weaker P9", [p9 with { Feature = new(3, 1) }, P4], P4, P4);

        static void Trial(string label, Passage[] rows, Passage id, Passage newest)
        {
            double Score(Passage p) => new Vector(1, 0).Cosine(p.Feature);
            var a = Best(rows.Where(Current), Score);
            var b = Best(rows.Where(Current), Score, recent: true);
            Check(a == id && b == newest);
            Console.WriteLine($"{label,-16} {a!.Id,-10} {b!.Id}");
        }
    }

    private static void Round()
    {
        (string Id, bool Eligible)[] ranked =
            [("P1", false), ("P2", false), ("P3", true), ("P4", false), ("P5", true)];
        Console.WriteLine("Depth   limit then filter    filter then take two");
        for (int depth = 2; depth <= ranked.Length; depth++)
        {
            var kept = ranked.Take(depth).Where(x => x.Eligible).Take(2).ToArray();
            var full = ranked.Where(x => x.Eligible).Take(2).ToArray();
            string left = kept.Length == 0 ? "none" : string.Join(',', kept.Select(x => x.Id));
            string right = string.Join(',', full.Select(x => x.Id));
            Check(left == (depth == 2 ? "none" : depth == 5 ? "P3,P5" : "P3"));
            Check(right == "P3,P5");
            Console.WriteLine($"{depth,-7} {left,-20} {right}");
        }
    }

    internal static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Unexpected search outcome.");
    }

    public static void Run(string mode)
    {
        switch (mode)
        {
            case "default": Scope(); break;
            case "dates": Dates(); break;
            case "literal": Literal(); break;
            case "cutoff": Cutoff(); break;
            case "exercise": Exercise(); break;
            case "round": Round(); break;
            default: throw new ArgumentException(mode);
        }
    }
}
