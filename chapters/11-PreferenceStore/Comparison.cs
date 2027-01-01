internal sealed record Choice(string Owner, string Board, string? Meeting,
    int Sequence, bool FromOwner = true);

internal static class Comparison
{
    internal static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Memory check failed.");
    }

    public static void Run(string mode)
    {
        switch (mode)
        {
            case "default": NextMeeting(); break;
            case "consent": Consent(); break;
            case "scope": Scope(); break;
            case "precedence": Precedence(); break;
            default: throw new ArgumentException(mode);
        }
    }

    private static void NextMeeting()
    {
        Console.WriteLine("Today        last choice tomorrow   saved tomorrow");
        Trial(null, "Digital");
        Trial("Whiteboard", "Whiteboard");

        static void Trial(string? once, string expected)
        {
            const string saved = "Digital";
            string today = once ?? saved;
            string useLast = today;
            string useSaved = saved;
            Check(today == expected && useLast == expected);
            Check(useSaved == "Digital");
            Console.WriteLine($"{today,-13}{useLast,-23}{useSaved}");
        }
    }

    private static void Consent()
    {
        Console.WriteLine("Saved     opt in   auto-save   explicit   writes");
        Trial(null, false, null);
        Trial("Digital", false, "Digital");
        Trial("Digital", true, "Whiteboard");

        static void Trial(string? prior, bool optIn, string? expected)
        {
            const string choice = "Whiteboard";
            var automatic = new List<string> { choice };
            var approved = new List<string>();
            if (optIn) approved.Add(choice);
            var all = automatic.LastOrDefault() ?? prior;
            var saved = approved.LastOrDefault() ?? prior;
            Check(all == choice && saved == expected);
            Check(approved.Count == (optIn ? 1 : 0));
            Console.WriteLine($"{prior ?? "none",-10}{optIn,-9}{all,-12}" +
                $"{saved ?? "none",-11}{automatic.Count}/{approved.Count}");
        }
    }

    private static readonly Choice Standing = new("Alex", "Digital", null, 1);
    private static readonly Choice Once = new("Alex", "Whiteboard", "M7", 2);

    private static void Scope()
    {
        Console.WriteLine("Account  meeting  last for owner   scoped");
        Trial("Alex", "M7", "Whiteboard", "Whiteboard");
        Trial("Alex", "M8", "Whiteboard", "Digital");
        Trial("Sam", "M7", "none", "none");

        static void Trial(string owner, string meeting, string a, string b)
        {
            Choice[] rows = [Standing, Once];
            var mine = rows.Where(r => r.Owner == owner);
            string last = mine.LastOrDefault()?.Board ?? "none";
            string scoped = Pick(rows, owner, meeting) ?? "none";
            Check(last == a && scoped == b);
            Console.WriteLine($"{owner,-9}{meeting,-9}{last,-17}{scoped}");
        }
    }

    private static string? Pick(Choice[] rows, string owner, string meeting) =>
        rows.Where(r => r.Owner == owner && r.FromOwner)
            .Where(r => r.Meeting is null || r.Meeting == meeting)
            .OrderByDescending(r => r.Meeting is not null)
            .ThenByDescending(r => r.Sequence)
            .FirstOrDefault()?.Board;

    private static void Precedence()
    {
        Choice saved = Standing with { Board = "Chalk", Sequence = 3 };
        Choice note = saved with { Board = "Screen", Sequence = 4,
            FromOwner = false };
        Choice edit = Once with { Board = "Paper", Sequence = 5 };
        Console.WriteLine("M7          newest       scoped");
        Test("ordinary", [Standing, Once], "Whiteboard", "Whiteboard");
        Test("new default", [Once, saved], "Chalk", "Whiteboard");
        Test("room note", [Standing, note], "Screen", "Digital");
        Test("edit first", [edit, Once], "Paper", "Paper");

        static void Test(string name, Choice[] rows, string a, string b)
        {
            var newest = rows.MaxBy(r => r.Sequence)!.Board;
            var scoped = Pick(rows, "Alex", "M7");
            Check(newest == a && scoped == b);
            Console.WriteLine($"{name,-12}{newest,-13}{scoped}");
        }
    }
}
