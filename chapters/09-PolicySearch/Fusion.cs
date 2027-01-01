using static Comparison;

internal static class Fusion
{
    // Each input is already in the caller's scope. Ranks start at 1.
    private static (string Id, double Score)[] Combine(string[][] lists, bool unique)
    {
        var votes = new Dictionary<string, double>(StringComparer.Ordinal);
        foreach (string[] list in lists)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            int rank = 0;
            foreach (string id in list)
            {
                if (unique && !seen.Add(id)) continue;
                votes[id] = votes.GetValueOrDefault(id) + 1.0 / (60 + ++rank);
            }
        }
        return votes.Select(p => (Id: p.Key, Score: p.Value))
            .OrderByDescending(p => p.Score)
            .ThenBy(p => p.Id, StringComparer.Ordinal).ToArray();
    }

    private static void Hybrid()
    {
        Console.WriteLine("Lists           lexical   vector   fused    winning score");
        Show("agree", ["P4", "P8"], ["P4"], "P4", 2.0 / 61);
        Show("overlap", ["P8", "P4"], ["T1", "P4"], "P4", 2.0 / 62);
        Show("disjoint", ["P8"], ["P4"], "P4", 1.0 / 61);
        Show("lexical only", ["T1"], [], "T1", 1.0 / 61);

        static void Show(string name, string[] lex, string[] vec, string id, double score)
        {
            var result = Combine([lex, vec], true);
            Check(result[0].Id == id && Math.Abs(result[0].Score - score) < 1e-12);
            Check(result.Length == lex.Union(vec).Count());
            Console.WriteLine($"{name,-15} {lex.FirstOrDefault() ?? "-",-9} " +
                $"{vec.FirstOrDefault() ?? "-",-8} {result[0].Id,-8} {result[0].Score:F6}");
        }
    }

    private static void Duplicate()
    {
        Console.WriteLine("Lexical    vector   count repeated IDs    one vote per list");
        Trial(["P8", "P4"], "P4");
        Trial(["P8", "P8", "P4"], "P8");

        static void Trial(string[] lex, string expected)
        {
            string[][] lists = [lex, ["P4"]];
            var raw = Combine(lists, false);
            var clean = Combine(lists, true);
            Check(raw.Length == 2 && raw[0].Id == expected);
            Check(clean.Length == 2 && clean[0].Id == "P4");
            Check(Math.Abs(clean[0].Score - (1.0 / 62 + 1.0 / 61)) < 1e-12);
            Console.WriteLine($"{string.Join(',', lex),-10} P4       " +
                $"{raw[0].Id} {raw[0].Score:F6}           {clean[0].Id} {clean[0].Score:F6}");
        }
    }

    private sealed record Card(string Id, string Room, bool PenTest);
    private static void Rerank()
    {
        Card[] catalog = [new("P4", "B17", false), new("P8", "C12", false),
            new("T1", "B17", true)];
        var hits = Combine([["P8", "P4", "T1"], ["P4", "T1"]], true);
        Check(hits.Select(h => h.Id).SequenceEqual(["P4", "T1", "P8"]));
        Console.WriteLine("Need       window    fused top    reranked   verified answer");
        Trial("display", 2, false, "P4", "display");
        Trial("pen", 1, true, "P4", "decline");
        Trial("pen", 2, true, "T1", "tested");

        void Trial(string label, int width, bool pen, string expected, string status)
        {
            var pool = hits.Take(width)
                .Select(h => catalog.Single(c => c.Id == h.Id)).ToArray();
            bool Fits(Card c) => c.Room == "B17" && (pen ? c.PenTest : c.Id == "P4");
            var chosen = pool.OrderByDescending(Fits).First();
            string reply = Fits(chosen) ? (pen ? "tested" : "display") : "decline";
            Check(pool[0].Id == "P4" && chosen.Id == expected && reply == status);
            Console.WriteLine($"{label,-10} {width,-9} {pool[0].Id,-12} " +
                $"{chosen.Id,-10} {reply}");
        }
    }

    public static void Run(string mode)
    {
        switch (mode)
        {
            case "fusion": Hybrid(); break;
            case "duplicate": Duplicate(); break;
            case "rerank": Rerank(); break;
            default: throw new ArgumentException(mode);
        }
    }
}
