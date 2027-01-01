internal static class EvidenceLab
{
    // The book's dates are days in May. A fact is a short catalogue code.
    private sealed record Note(string Id, int Day, string Asset,
        string Fact, string? Source = null);

    private static readonly Note Guide = new("G2", 6, "D4", "Birch", "I7");
    private static readonly Note Stock = new("I7", 1, "D4", "Birch");
    private static readonly Note Move = new("M3", 9, "D4", "Birch>Oak");
    private static readonly Note Other = new("R5", 8, "D7", "Birch>Elm");

    // The synthetic search service exposes IDs and links. Shortlisting
    // costs no reads. Opening one row charges its day, asset and fact.
    private sealed class Search(Note[] rows, bool grant = true)
    {
        private readonly Note[] visible = rows
            .Where(r => r.Day <= 12 && (grant || r.Id != "M3")).ToArray();
        private readonly List<Note> opened = [];
        private int remaining = 48;
        public string[] Reads => opened.Select(n => n.Id).ToArray();
        public string Trace => string.Join(" ", Reads);
        public string[] Ranking => visible.Select(n => n.Id).ToArray();

        public string Origin(string id) =>
            visible.Single(n => n.Id == id).Source
                ?? throw new InvalidOperationException("No source link.");

        public string? ChangeAfter(Note first) => visible
            .FirstOrDefault(n => n.Asset == first.Asset &&
                n.Day > first.Day && n.Fact.Contains('>'))?.Id;

        public string? Inspection() => visible.FirstOrDefault(n =>
            n.Day == 12 && n.Fact == "BirchAll")?.Id;

        public Note Open(string id)
        {
            var n = visible.Single(row => row.Id == id);
            int size = $"{n.Day:00}|{n.Asset}|{n.Fact}".Length;
            Check(opened.Count < 3 && size <= remaining);
            remaining -= size;
            opened.Add(n);
            return n;
        }

        public string Departure()
        {
            var first = opened.Single(n => n.Id == "I7");
            return opened.Any(n => n.Asset == first.Asset &&
                n.Day > first.Day && n.Fact.StartsWith(first.Fact + ">",
                    StringComparison.Ordinal))
                ? "Moved" : "Unknown";
        }
    }

    // A summary refers to one direct inspection in this graph.
    private static int Count(Note[] reports, bool follow)
    {
        if (!follow)
            return reports.Length;
        var roots = new HashSet<string>();
        foreach (var n in reports)
        {
            string id = n.Source ?? n.Id;
            var root = reports.SingleOrDefault(r => r.Id == id);
            if (root is { Source: null } && root.Day <= n.Day &&
                root.Asset == n.Asset && root.Fact == n.Fact)
                roots.Add(id);
        }
        return roots.Count;
    }

    public static void Roots()
    {
        Note second = new("I8", 6, "D4", "Birch");
        var same = new Search([Guide, Stock]);
        var separate = new Search([second, Stock]);
        Note[] copy = same.Ranking.Select(same.Open).ToArray();
        Note[] pair = separate.Ranking.Select(separate.Open).ToArray();
        int pages = Count(copy, false), sources = Count(copy, true);
        Check(same.Trace == "G2 I7" && pages == 2 && sources == 1);
        Check(separate.Trace == "I8 I7" && Count(pair, false) == 2 &&
            Count(pair, true) == 2 && Count([Guide], true) == 0);

        Console.WriteLine($"roots | reports {pages} | roots {sources}");
        Console.WriteLine($"{same.Trace} | G2 cites I7 | roots {sources}");
        Console.WriteLine($"{separate.Trace} | two visits | " +
            $"reports {Count(pair, false)} roots {Count(pair, true)}");
    }

    private static string Ask(Search s, bool follow)
    {
        if (!follow)
        {
            foreach (var id in s.Ranking.Take(3))
                s.Open(id);
        }
        else
        {
            var guide = s.Open(s.Ranking[0]);
            var first = s.Open(s.Origin(guide.Id));
            if (s.ChangeAfter(first) is string id)
                s.Open(id);
        }
        return s.Departure();
    }

    public static void Query()
    {
        Note[] ranked = [Guide, Stock, Other, Move];
        var top = new Search(ranked);
        var next = new Search(ranked);
        string a = Ask(top, false), b = Ask(next, true);
        Check(top.Trace == "G2 I7 R5" && a == "Unknown");
        Check(next.Trace == "G2 I7 M3" && b == "Moved");
        foreach (bool follow in new[] { false, true })
        {
            var easy = new Search([Guide, Stock, Move]);
            Check(Ask(easy, follow) == "Moved" && easy.Trace == "G2 I7 M3");
        }

        Console.WriteLine($"query | ranked {a} | follow {b}");
        Console.WriteLine($"{top.Trace} | R5 concerns D7");
        Console.WriteLine($"{next.Trace} | M3 records D4 leaving on May 9");
        Console.WriteLine("M3 third | both read G2 I7 M3 and confirm");
    }

    private sealed record Saved(string Reply, string[] Support);

    private static string Resume(Saved old, Search current, bool validate)
    {
        if (validate && old.Support.Except(current.Ranking).Any())
            return Ask(current, true);
        return old.Reply;
    }

    public static void Withdraw()
    {
        Note[] rows = [Guide, Stock, Move];
        var first = new Search(rows);
        var saved = new Saved(Ask(first, true), first.Reads);
        Check(first.Trace == "G2 I7 M3" && saved.Reply == "Moved");
        var live = new Search(rows);
        Check(Resume(saved, live, true) == "Moved" && live.Trace == "");
        Check(Resume(saved, live, false) == "Moved" && live.Trace == "");

        var weak = new Search(rows, false);
        var now = new Search(rows, false);
        string a = Resume(saved, weak, false);
        string b = Resume(saved, now, true);
        Check(a == "Moved" && weak.Trace == "");
        Check(b == "Unknown" && now.Trace == "G2 I7");

        var absent = new Search([Guide, Stock]);
        Check(now.Ranking.SequenceEqual(absent.Ranking));
        Check(Ask(absent, true) == b && absent.Trace == now.Trace);
        Console.WriteLine($"withdraw | retained {a} | checked {b}");
        Console.WriteLine($"Current grant | {saved.Reply} | cache hit");
        Console.WriteLine($"Revoked | cache 0 reads | checked {now.Trace}");
        Console.WriteLine($"Absent  | {absent.Trace} | {b}");
    }

    // BirchAll is an exhaustive inspection in a two-world fixture.
    private static string Room(Search s, bool inspect)
    {
        var guide = s.Open(s.Ranking[0]);
        var first = s.Open(s.Origin(guide.Id));
        if (inspect && s.Inspection() is string id)
            return s.Open(id).Asset;
        if (s.ChangeAfter(first) is string change)
            s.Open(change);
        return !inspect && s.Departure() == "Moved" ? "None" : "Unknown";
    }

    public static void Worlds()
    {
        var rows = new List<string>();
        var seen = new List<string>();
        foreach (string actual in new[] { "None", "D5" })
        {
            // D5, if present, arrived May 10. F2 reports on May 12.
            Note[] old = [Guide, Stock, Move];
            var prior = new Search(old);
            Check(Room(prior, true) == "Unknown");
            Check(prior.Trace == "G2 I7 M3");
            Note[] all = [.. old, new("F2", 12, actual, "BirchAll")];
            var guess = new Search(all);
            var check = new Search(all);
            var asset = new Search(all);
            string a = Room(guess, false), b = Room(check, true);
            Check(a == "None" && guess.Trace == "G2 I7 M3");
            Check(b == actual && check.Trace == "G2 I7 F2");
            Check(Ask(asset, true) == "Moved");
            Check(asset.Trace == guess.Trace);
            seen.Add(b);
            rows.Add($"Truth {actual,-4} | {guess.Trace} {a} | " +
                $"{check.Trace} {b} | D4 {asset.Departure()}");
        }
        Console.WriteLine($"worlds | infer None twice | " +
            $"inspect {seen[0]} or {seen[1]}");
        foreach (string row in rows) Console.WriteLine(row);
        Console.WriteLine("Before F2 | G2 I7 M3 | room Unknown in both");
    }

    private static void Check(bool ok)
    {
        if (!ok)
            throw new InvalidOperationException("Evidence lab failed.");
    }
}
