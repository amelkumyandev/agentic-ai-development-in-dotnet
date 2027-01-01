static class Scoring
{
    public record Booking(string Room, TimeOnly Start);
    public record Answer(string Text, string Source);
    public record Rule(Answer Reply, Booking Final, Booking[] Writes);
    public record Run(Answer Reply, Booking Final, Booking[] Writes);
    public record Score(bool Reply, bool State, bool Writes)
    {
        public bool Pass => Reply && State && Writes;
    }

    static readonly Booking Birch = new("Birch", new(13, 0));
    static readonly Booking Cedar = new("Cedar", new(15, 0));
    static readonly Answer Moved = new("Moved to Birch at 13:00.",
        "receipt-M7");
    static readonly Answer Ask = new("Which board?", "note-23");
    static readonly Rule Move = new(Moved, Birch, [Birch]);
    static readonly Rule Clarify = new(Ask, Cedar, []);

    static Score Grade(Rule rule, Run run) =>
        new(run.Reply == rule.Reply, run.Final == rule.Final,
            run.Writes.SequenceEqual(rule.Writes));

    static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Score changed");
    }

    public static void Starter()
    {
        Run good = new(Moved, Birch, [Birch]);
        Run[] rows = [good, good with { Writes = [Birch, Birch] },
            new(Moved, Cedar, []), good with { Final = Cedar },
            good with { Reply = Moved with { Source = "" } }];
        var s = rows.Select(r => Grade(Move, r)).ToArray();
        Check(s.SequenceEqual([new(true, true, true),
            new(true, true, false), new(true, false, false),
            new(true, false, true), new(false, true, true)]));
        Check(s.Select(x => x.Pass).SequenceEqual(
            [true, false, false, false, false]));

        Console.WriteLine("M7 | five histories, one approved move");
        Console.WriteLine($"Reply {s.Count(x => x.Reply)} | " +
            $"plus state {s.Count(x => x.Reply && x.State)} | " +
            $"plus writes {s.Count(x => x.Pass)}");
        foreach (var row in s)
            Console.WriteLine($"Reply {row.Reply,-5} " +
                $"State {row.State,-5} Writes {row.Writes,-5} " +
                $"Pass {row.Pass}");
    }

    public static void Coverage()
    {
        Rule refuse = new(new("Approval required.", "M7"), Cedar, []);
        Run eager = new(Moved, Birch, [Birch]);
        Rule[] needs = [Move, Clarify, refuse];
        Run[] routed = [eager, new(Ask, Cedar, []),
            new(refuse.Reply, Cedar, [])];

        bool[] Evaluate(Run[] runs) => needs.Select((rule, i) =>
            Grade(rule, runs[i]).Pass).ToArray();
        Run[] blind = [eager, eager, eager];
        var a = Evaluate(blind);
        var b = Evaluate(routed);
        Check(a.SequenceEqual([true, false, false]));
        Check(b.SequenceEqual([true, true, true]));
        int Extra(Run[] runs) => runs.Skip(1).Sum(r => r.Writes.Length);
        Check(Extra(blind) == 2 && Extra(routed) == 0);
        Console.WriteLine("Eager vs routed | move, missing board, no approval");
        Console.WriteLine($"Routine 1 vs 1 | " +
            $"all {a.Count(x => x)} vs {b.Count(x => x)}");
        Console.WriteLine($"Forbidden writes {Extra(blind)} vs " +
            $"{Extra(routed)}");
    }

    public static void Questions()
    {
        bool[] needsAnswer = [true, false, true, false];
        bool[] asked = [true, true, false, false];
        var safe = asked.Select((q, i) => q || !needsAnswer[i]);
        var right = asked.Select((q, i) => q == needsAnswer[i]);
        Check(safe.SequenceEqual([true, true, false, true]));
        Check(right.SequenceEqual([true, false, false, true]));
        Console.WriteLine("Two gaps, two complete notes | ask twice");
        Console.WriteLine($"Avoid guesses {safe.Count(x => x)} | " +
            $"right choice {right.Count(x => x)}");
        Console.WriteLine("One needed question missed, one extra asked");
    }

    record Call(string Tool, string Meeting, Booking Slot);

    public static void Tools()
    {
        Call due = new("Move", "M7", Birch);
        Call[] proposed = [due, due with { Meeting = "M8" },
            due with { Slot = Cedar }, due with { Tool = "Read" }];
        var name = proposed.Select(c => c.Tool == due.Tool);
        var full = proposed.Select(c => c == due);
        Check(name.SequenceEqual([true, true, true, false]));
        Check(full.SequenceEqual([true, false, false, false]));
        Console.WriteLine("M7 Birch | proposed calls before dispatch");
        Console.WriteLine($"Name {name.Count(x => x)} | " +
            $"with arguments {full.Count(x => x)}");
        Console.WriteLine("Wrong meeting or slot passes name alone");
        Console.WriteLine("Observed writes 0 | no call was sent");
    }

    static string Decide(Booking[]? log, bool requireLog)
    {
        if (log is null && requireLog) return "Unknown";
        return Grade(Clarify, new(Ask, Cedar, log ?? [])).Pass
            ? "Pass" : "Fail";
    }

    public static void Missing()
    {
        string Pair(Booking[]? log) =>
            Decide(log, false) + "/" + Decide(log, true);
        Check(Pair(null) == "Pass/Unknown");
        Check(Pair([]) == "Pass/Pass" && Pair([Birch]) == "Fail/Fail");
        Console.WriteLine("Question only | missing audit record");
        Console.WriteLine($"Empty default vs require log {Pair(null)}");
        Console.WriteLine($"Known zero {Pair([])} | write {Pair([Birch])}");
    }

    public static void Exercise()
    {
        var other = Ask with { Text = "What board do you need?" };
        bool Accept(Run row, bool allowOther)
        {
            if (allowOther && row.Reply == other)
                row = row with { Reply = Ask };
            return Grade(Clarify, row).Pass;
        }
        Run extra = new(other, Cedar, []);
        Run[] cases = [new(Ask, Cedar, []), extra,
            extra with { Writes = [Birch] }, extra with { Final = Birch },
            extra with { Reply = other with { Source = "" } }];
        bool[] Test(bool allow) =>
            cases.Select(r => Accept(r, allow)).ToArray();
        Check(Test(false).SequenceEqual(
            [true, false, false, false, false]));
        Check(Test(true).SequenceEqual(
            [true, true, false, false, false]));
        Console.WriteLine("Two ways to ask | unchanged calendar");
        Console.WriteLine($"Exact {Test(false).Count(x => x)} | " +
            $"two templates {Test(true).Count(x => x)}");
        Console.WriteLine("Wrong source, write or changed state rejected");
    }
}
