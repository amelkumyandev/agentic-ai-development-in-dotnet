using Microsoft.ML.Tokenizers;

internal static class Lookup
{
    private sealed record Row(string Id, string Room, string Fact,
        DateOnly From, DateOnly Until)
    {
        public bool Covers(DateOnly day) => From <= day && day < Until;

        public string Pack() =>
            $"{Id} {Room} {Fact} {From:yyyyMMdd} {Until:yyyyMMdd}";
    }

    private static DateOnly May(int day) => new(2026, 5, day);
    private static readonly DateOnly Then = new(2026, 4, 20);
    private static readonly Row Alias =
        new("A1", "R7", "Alder", new(2026, 4, 1), May(1));
    private static readonly Row Stock =
        new("I1", "R7", "Birch D4", May(1), May(8));

    // The fixed schema has one name entry and one board assignment.
    private static readonly Row[] File = [Alias, Stock];
    private static readonly TiktokenTokenizer Codec =
        TiktokenTokenizer.CreateForEncoding("cl100k_base");
    private static string Question(int day) =>
        $"Room called Alder on {Then:yyyy-MM-dd}. " +
        $"Board on {May(day):yyyy-MM-dd}?";
    private const int Limit = 53;

    private static int Tokens(string input) => Codec.CountTokens(input);

    private static string Answer(Row[] rows, DateOnly day)
    {
        if (rows is not [var name, var board]) return "hold";
        if (name.Room != board.Room || !name.Covers(Then)
            || !board.Covers(day)) return "hold";
        return $"yes {name.Id}+{board.Id}";
    }

    public static void Run(string mode)
    {
        switch (mode)
        {
            case "hops": Hops(); break;
            case "interval": Interval(); break;
            case "budget": Budget(); break;
            case "compress": Compress(); break;
            case "reopen": Reopen(); break;
            default: throw new ArgumentOutOfRangeException(nameof(mode));
        }
    }

    private static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Record mismatch.");
    }

    private static Row[] Search(string key) =>
        File.Where(r => r.Room == key || r.Fact == key).ToArray();

    private static string Input(Row[] rows, int day = 5) =>
        string.Join('\n', [Question(day), .. rows.Select(r => r.Pack())]);

    private static void Hops()
    {
        Console.WriteLine($"Key    plan    reads   IDs    tokens/{Limit}" +
            "   result");
        Trial("R7", false, 1, "A1,I1", "yes A1+I1");
        Trial("R7", true, 1, "A1,I1", "yes A1+I1");
        Trial("Alder", false, 1, "A1", "hold");
        Trial("Alder", true, 2, "A1,I1", "yes A1+I1");

        static void Trial(string key, bool follow, int n, string ids,
            string reply)
        {
            int reads = 1;
            var rows = Search(key);
            if (follow && rows is [var name] && name.Covers(Then))
            {
                rows = Search(name.Room);
                reads++;
            }
            int size = Tokens(Input(rows));
            string found = string.Join(',', rows.Select(r => r.Id));
            string result = size <= Limit ? Answer(rows, May(5)) : "hold";
            Check(reads == n && found == ids && result == reply);
            Check(size == (rows.Length == 1 ? 37 : 53) && size <= Limit);
            string plan = follow ? "follow" : "single";
            Console.WriteLine($"{key,-7}{plan,-8}{reads,-8}{found,-7}" +
                $"{size,-12}{result}");
        }
    }

    private static void Interval()
    {
        Console.WriteLine("May   room   ID only   dated join");
        Trial(1, Stock, "yes A1+I1");
        Trial(5, Stock, "yes A1+I1");
        Trial(8, Stock, "hold");
        Trial(5, Stock with { Room = "R8" }, "hold");

        static void Trial(int d, Row stock, string expected)
        {
            string same = Alias.Room == stock.Room ? "yes" : "hold";
            string dated = Answer([Alias, stock], May(d));
            Check(same == (stock.Room == "R7" ? "yes" : "hold"));
            Check(dated == expected);
            Console.WriteLine($"{d,2}    {stock.Room}     {same,-9} {dated}");
        }
    }

    private static void Budget()
    {
        string[] lines = [Question(5), Alias.Pack(), Stock.Pack()];
        int parts = lines.Sum(Tokens);
        int separate = parts + (lines.Length - 1) * Tokens("\n");
        int whole = Tokens(Input(File));
        Check(parts == 52 && separate == 54 && whole == 53);

        var ids = Codec.EncodeToIds(Input(File));
        Check(lines.Select(Tokens).SequenceEqual([23, 14, 15]));
        Check(Codec.EncodeToIds("?").Single() == 30);
        Check(Codec.EncodeToIds("\n").Single() == 198);
        Check(Codec.EncodeToIds("?\n").Single() == 5380);
        Check(ids[22] == 5380 && ids[37] == 198);
        Console.WriteLine($"joined IDs at breaks {ids[22]} and {ids[37]}");
        Console.WriteLine($"lines {parts}   add LF {separate}   joined {whole}");
        Console.WriteLine("limit   lines   add LF   joined");
        foreach (int cap in new[] { 54, 53, 52 })
        {
            string Plan(int n) => n <= cap ? "send" : "hold";
            Check(Plan(parts) == "send");
            Check(Plan(separate) == (cap == 54 ? "send" : "hold"));
            Check(Plan(whole) == (cap == 52 ? "hold" : "send"));
            Console.WriteLine($"{cap,-8}{Plan(parts),-8}" +
                $"{Plan(separate),-9}{Plan(whole)}");
        }
    }

    private static void Compress()
    {
        var links = File.Select(r => $"{r.Room} {r.Fact}").ToArray();
        Console.WriteLine("May  names  dated   names only    dated evidence");
        foreach (int day in new[] { 5, 8 })
        {
            string text = string.Join('\n', [Question(day), .. links]);
            int brief = Tokens(text);
            int full = Tokens(Input(File, day));
            Check(brief == 33 && full == Limit);
            bool linked = links[0].Split(' ')[0] == links[1].Split(' ')[0];
            string bare = linked ? "yes" : "hold";
            string dated = Answer(File, May(day));
            Check(linked && dated == (day == 5 ? "yes A1+I1" : "hold"));
            Console.WriteLine($"{day,2}   {brief,-7}{full,-8}" +
                $"{bare,-14}{dated}");
        }
    }

    private static void Reopen()
    {
        Console.WriteLine("I1        found IDs   same records");
        Trial("original", File, true, true);
        Trial("edited", [Alias, Stock with { Until = May(5) }], true, false);
        Trial("absent", [Alias], false, false);

        static void Trial(string test, Row[] now, bool present, bool equal)
        {
            var live = now.ToDictionary(r => r.Id);
            bool found = File.All(r => live.ContainsKey(r.Id));
            bool same = found && File.All(r => live[r.Id] == r);
            Check(found == present && same == equal);
            Console.WriteLine($"{test,-10}{found,-12}{same}");
        }
    }
}
