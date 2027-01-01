internal static class Claims
{
    private sealed record Note(string Id, string Room, string Fact,
        DateOnly From, DateOnly Until)
    {
        public bool Covers(DateOnly day) => From <= day && day < Until;
    }

    private static readonly DateOnly AliasDay = new(2026, 4, 20);
    private static readonly DateOnly BoardDay = new(2026, 5, 5);
    private static readonly Note Alias =
        new("A1", "R7", "Alder", new(2026, 4, 1), new(2026, 5, 1));
    private static readonly Note Stock =
        new("I1", "R7", "D4", new(2026, 5, 1), new(2026, 5, 8));
    private static readonly Note Other =
        Stock with { Id = "X1", Room = "R8" };

    private static bool Supports(Note name, Note item, DateOnly day) =>
        name.Fact == "Alder" && name.Covers(AliasDay)
        && item.Fact == "D4" && item.Covers(day)
        && name.Room == item.Room;

    // Only D4 is in scope. A failed proof leaves the question open.
    private static bool Proves(Note[] notes, DateOnly day) =>
        notes.Any(a => notes.Any(i => Supports(a, i, day)));

    private static void Replay()
    {
        Note[] verified = [Alias, Stock];
        Console.WriteLine("Reader date   retrieved   answer   A1+I1 replay");
        Compare(BoardDay, [Alias, Other], ("?", "D4"));
        Compare(BoardDay, verified, ("D4", "D4"));
        // Simulate a reader that uses the move date for the May 5 question.
        Compare(Stock.Until, [Alias, Other], ("?", "?"));
        Compare(Stock.Until, verified, ("?", "?"));

        void Compare(DateOnly day, Note[] hits, (string, string) expected)
        {
            string Read(Note[] rows) => Proves(rows, day) ? "D4" : "?";
            var (a, b) = (Read(hits), Read(verified));
            Check((a, b) == expected);
            var ids = string.Join("+", hits.Select(n => n.Id));
            Console.WriteLine($"{day:MMM dd}        {ids,-12}{a,-9}{b}");
        }
    }

    private static void Support()
    {
        Console.WriteLine("Alias   board   whole set   per claim");
        Cite(Alias, Stock, (true, true));
        Cite(Stock, Alias, (true, false));
        Cite(Alias, Other, (false, false));

        static void Cite(Note name, Note item, (bool, bool) expected)
        {
            bool bag = Proves([name, item], BoardDay);
            bool each = Supports(name, item, BoardDay);
            Check((bag, each) == expected);
            Console.WriteLine($"{name.Id,-8}{item.Id,-8}{bag,-12}{each}");
        }
    }

    // Keys are record versions. Every listed parent is required.
    // Only verified originals may have empty parent lists.
    // N1 and N2 report I1. P1 is a separate inspection of D4 in R7.
    // Q1 and Q2 assert the same answer using different evidence.
    private static Dictionary<string, string[]> Graph() => new()
    {
        ["A1"] = [], ["I1"] = [], ["P1"] = [],
        ["M1"] = ["I1"], ["N1"] = ["M1"], ["N2"] = ["I1"],
        ["Q1"] = ["A1", "N1"], ["Q2"] = ["A1", "P1"]
    };

    private static HashSet<string>? Trace(Dictionary<string, string[]> graph,
        string id, HashSet<string> path)
    {
        if (!graph.TryGetValue(id, out var parents) || !path.Add(id))
            return null;
        HashSet<string> roots = [];
        if (parents.Length == 0) roots.Add(id);
        foreach (var parent in parents)
        {
            var found = Trace(graph, parent, path);
            if (found is null) return null;
            roots.UnionWith(found);
        }
        path.Remove(id);
        return roots;
    }

    private static void Roots()
    {
        var graph = Graph();
        Console.WriteLine("Reports    count   originals   count");
        Compare("N1", "P1", ["I1", "P1"]);
        Compare("N1", "N2", ["I1"]);

        void Compare(string left, string right, string[] expected)
        {
            graph["Both"] = [left, right];
            int reports = graph["Both"].Distinct().Count();
            var roots = Trace(graph, "Both", []);
            if (roots is null) throw new InvalidOperationException();
            Check(reports == 2 && roots.SetEquals(expected));
            var ids = string.Join("+", roots.Order(StringComparer.Ordinal));
            Console.WriteLine($"{left}+{right}      {reports,-8}{ids,-12}" +
                roots.Count);
        }
    }

    private static void Withdraw()
    {
        var graph = Graph();
        Console.WriteLine("Change     claim   direct   all links");
        Test("None", "Q1", (true, true));
        graph.Remove("I1");
        Test("Remove I1", "Q1", (true, false));
        Test("Remove I1", "Q2", (true, true));
        graph = Graph();
        graph["M1"] = ["N1"];
        Test("Cycle", "Q1", (true, false));

        // A new edition cannot silently replace I1 in old proofs.
        var revised = Stock with { Id = "I2", Until = BoardDay };
        bool before = Proves([Alias, Stock], BoardDay);
        bool after = Proves([Alias, revised], BoardDay);
        Check(before && !after);
        Console.WriteLine($"May 5 proof with I1 {before} | with I2 {after}");

        void Test(string change, string claim, (bool, bool) expected)
        {
            bool direct = graph[claim].All(graph.ContainsKey);
            bool full = Trace(graph, claim, []) is not null;
            Check((direct, full) == expected);
            Console.WriteLine($"{change,-11}{claim,-8}{direct,-9}{full}");
        }
    }

    private static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Evidence changed.");
    }

    public static void Run(string mode)
    {
        switch (mode)
        {
            case "replay": Replay(); break;
            case "support": Support(); break;
            case "roots": Roots(); break;
            case "withdraw": Withdraw(); break;
            default: throw new ArgumentException(mode);
        }
    }
}
