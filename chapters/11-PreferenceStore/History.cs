internal static class History
{
    // One approved fact for Alex. Each revision replaces the entire interval.
    private sealed record Edition(string Id, string Board,
        DateOnly From, DateOnly Until, DateOnly Recorded)
    {
        public bool Covers(DateOnly day) => From <= day && day < Until;
    }

    internal static DateOnly June(int day) => new(2026, 6, day);
    private static readonly Edition First =
        new("R1", "Digital", June(1), June(10), June(5));
    private static readonly Edition Second =
        First with { Id = "R2", Until = June(4), Recorded = June(8) };
    private static readonly Edition[] Log = [First, Second];

    private static Edition? Known(DateOnly cutoff) =>
        Log.Where(r => r.Recorded <= cutoff).MaxBy(r => r.Recorded);

    private static string Answer(Edition? row, DateOnly day) =>
        row is not null && row.Covers(day) ? row.Board : "none";

    public static void Run(string mode)
    {
        switch (mode)
        {
            case "effective":
                Console.WriteLine("June   recorded as start   effective start");
                Start(1, "none", "Digital");
                Start(3, "none", "Digital");
                Start(5, "Digital", "Digital");
                Start(10, "none", "none");
                break;
            case "asof":
                Console.WriteLine("Day   known by   selected   latest   as of");
                Ask(3, 3, "-", "Digital", "none");
                Ask(3, 5, "R1", "Digital", "Digital");
                Ask(4, 5, "R1", "none", "Digital");
                Ask(4, 8, "R2", "none", "none");
                break;
            case "order":
                Console.WriteLine("Day   known by   filter first   version first");
                Order(3, 8, "R2", "R2");
                Order(4, 5, "R1", "R1");
                Order(4, 8, "R1", "-");
                Order(10, 8, "-", "-");
                break;
            case "sql": Temporal.Run(); break;
            case "business":
                Console.WriteLine("Day   known by   version only   also check day");
                Business(3, 3, "none", "none");
                Business(3, 8, "Digital", "Digital");
                Business(4, 5, "Digital", "Digital");
                Business(4, 8, "Digital", "none");
                break;
            default: throw new ArgumentOutOfRangeException(nameof(mode));
        }
    }

    private static void Start(int d, string a, string b)
    {
        var inferred = First with { From = First.Recorded };
        string left = Answer(inferred, June(d)), right = Answer(First, June(d));
        Check(left == a && right == b);
        Console.WriteLine($"{d,-7}{left,-20}{right}");
    }

    private static void Ask(int d, int by, string id, string a, string b)
    {
        var row = Known(June(by));
        string latest = Answer(Log.MaxBy(r => r.Recorded), June(d));
        string then = Answer(row, June(d));
        string key = row?.Id ?? "-";
        Check(key == id && latest == a && then == b);
        Console.WriteLine($"{d,-6}{by,-11}{key,-11}{latest,-9}{then}");
    }

    private static void Order(int d, int by, string a, string b)
    {
        var candidates = Log.Where(r => r.Recorded <= June(by));
        var early = candidates.Where(r => r.Covers(June(d)))
            .MaxBy(r => r.Recorded);
        var current = Known(June(by));
        string late = current is not null && current.Covers(June(d))
            ? current.Id : "-";
        string first = early?.Id ?? "-";
        Check(first == a && late == b);
        Console.WriteLine($"{d,-6}{by,-11}{first,-15}{late}");
    }

    private static void Business(int d, int by, string a, string b)
    {
        var row = Known(June(by));
        string selected = row?.Board ?? "none";
        string eligible = Answer(row, June(d));
        Check(selected == a && eligible == b);
        Console.WriteLine($"{d,-6}{by,-11}{selected,-15}{eligible}");
    }

    internal static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Unexpected history.");
    }
}
