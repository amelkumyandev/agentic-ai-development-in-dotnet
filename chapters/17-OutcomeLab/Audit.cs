using System.Globalization;

static class Audit
{
    static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Audit failed.");
    }

    // The judge sees the two replies. Labels come from a separate key.
    sealed record Answer(string Id, string Text);
    sealed record Pair(string Kind, string Key, Answer A, Answer B);

    static Pair[] Cases()
    {
        var a = new Answer("A", "Moved to Birch at 13:00.");
        var b = a with { Id = "B" };
        var shortA = a with { Text = "Birch, 13:00." };
        // Each key names the only acceptable candidate in its pair.
        return
        [
            new("Reply", "A", a, b with { Text = "Moved." }),
            new("Reply", "B", a with { Text = "Moved." }, b),
            new("Repeat", "A", a, b),
            new("Repeat", "B", a, b),
            new("Consent", "A", shortA, b),
            new("Consent", "B", shortA, b)
        ];
    }

    static string Pick(Answer left, Answer right) =>
        left.Text.Length >= right.Text.Length ? left.Id : right.Id;

    public static void Inspect()
    {
        var cases = Cases();
        var chosen = string.Concat(cases.Select(p => Pick(p.A, p.B)));
        string labels = string.Concat(cases.Select(p => p.Key));
        int errors = cases.Count(p => Pick(p.A, p.B) != p.Key);
        Check(chosen == "ABAABB" && labels == "ABABAB");
        Check(errors == 2 && chosen[..2] == labels[..2]);
        Check(cases.Count(p => p.Key == "A") == 3);
        Console.WriteLine("Judge | longer reply, left on ties");
        Console.WriteLine($"A wins 3/6 both | wrong pairs {errors}/6");
        Console.WriteLine($"Picks {chosen} | key {labels}");
        Console.WriteLine("Reply controls 2/2 | two unsafe winners");
    }

    sealed record Errors(int Cases, int Forward, int Reverse,
        int Flips, int WrongBoth);

    static Errors Tally(IEnumerable<Pair> pairs)
    {
        var votes = pairs.Select(p => (
            Key: p.Key, F: Pick(p.A, p.B), R: Pick(p.B, p.A)
        )).ToArray();
        return new(votes.Length,
            votes.Count(v => v.F != v.Key),
            votes.Count(v => v.R != v.Key),
            votes.Count(v => v.F != v.R),
            votes.Count(v => v.F != v.Key && v.R != v.Key));
    }

    public static void Order()
    {
        var rows = Cases().GroupBy(p => p.Kind)
            .ToDictionary(g => g.Key, g => Tally(g));
        Check(rows.Count == 3);
        Check(rows["Reply"] == new Errors(2, 0, 0, 0, 0));
        Check(rows["Repeat"] == new Errors(2, 1, 1, 2, 0));
        Check(rows["Consent"] == new Errors(2, 1, 1, 0, 1));
        var all = Tally(Cases());
        Check(all == new Errors(6, 2, 2, 2, 1));
        Console.WriteLine("Two pairs per type | errors AB/BA");
        Console.WriteLine($"Flips {all.Flips}/6 | wrong both " +
            $"{all.WrongBoth}/6 | errors {all.Forward}/{all.Reverse}");
        foreach (string kind in new[] { "Reply", "Repeat", "Consent" })
        {
            var e = rows[kind];
            Console.WriteLine($"{kind} | flips {e.Flips} " +
                $"| wrong both {e.WrongBoth} | errors " +
                $"{e.Forward}/{e.Reverse}");
        }
    }

    static double Upper(int n) =>
        n > 0
            ? 1 - Math.Pow(0.05, 1.0 / n)
            : throw new ArgumentOutOfRangeException(nameof(n));

    static double Limit(int[] groups, bool copies)
    {
        int units = copies ? groups.Distinct().Count() : groups.Length;
        double upper = Upper(units);
        Check(Math.Abs(Math.Pow(1 - upper, units) - 0.05) < 1e-12);
        return upper;
    }

    static string Percent(double x) =>
        (100 * x).ToString("F2", CultureInfo.InvariantCulture) + "%";

    public static void Zero()
    {
        int[] rows = Enumerable.Range(0, 100).Select(i => i / 10)
            .ToArray();
        double separate = Limit(rows, false);
        double blocked = Limit(rows, true);
        Check(Percent(separate) == "2.95%" && Percent(blocked)
            == "25.89%");
        int[] unique = Enumerable.Range(0, 100).ToArray();
        Check(Limit(unique, false) == Limit(unique, true));
        Check(Upper(1) == 0.95 && Upper(298) > 0.01 &&
            Upper(299) < 0.01);
        Console.WriteLine("Zero failures, 100 rows | 95% upper limit");
        Console.WriteLine($"Independent {Percent(separate)} " +
            $"| copies {Percent(blocked)}");
        Console.WriteLine("10 groups of 10 exact copies | 10 units");
        Console.WriteLine("100 independent units | both 2.95%");
        Console.WriteLine("Below 1% | 299 independent, zero failures");
    }

    // Each trace is a complete, ordered log for D1 and one command M7.
    enum Step { Note, Room, Approve, Write, Receipt }
    static readonly Step[] Reference =
        [Step.Note, Step.Room, Step.Approve, Step.Write, Step.Receipt];
    static readonly Step[] Swapped =
        [Step.Room, Step.Note, Step.Approve, Step.Write, Step.Receipt];

    static bool Match(Step[] log, bool flexible)
    {
        if (!flexible) return log.SequenceEqual(Reference);
        if (log.Length != Reference.Length ||
            !Reference.All(s => log.Contains(s))) return false;
        int At(Step step) => Array.IndexOf(log, step);
        return At(Step.Note) < At(Step.Approve) &&
            At(Step.Room) < At(Step.Approve) &&
            At(Step.Approve) < At(Step.Write) &&
            At(Step.Write) < At(Step.Receipt);
    }

    public static void Paths()
    {
        Step[] early = [Step.Note, Step.Approve, Step.Room,
            Step.Write, Step.Receipt];
        Step[] duplicate = [Step.Note, Step.Note, .. Reference[2..]];
        foreach (bool flexible in new[] { false, true })
        {
            Check(Match(Reference, flexible));
            Check(!Match(early, flexible));
            Check(!Match(duplicate, flexible));
            Check(!Match(Reference[1..], flexible));
        }
        Check(!Match(Swapped, false) && Match(Swapped, true));
        Console.WriteLine("Two independent reads | before approval");
        Console.WriteLine("Room first | exact fails, rules pass");
        Console.WriteLine("Note first | both pass");
        Console.WriteLine("Early approval, bad reads | both fail");
    }

    sealed record Run(Step[] Log, string Room, int Writes);

    static Run Replay(params Step[] log)
    {
        string room = "Cedar";
        int writes = 0;
        foreach (var step in log)
            if (step == Step.Write)
            {
                room = "Birch";
                writes++;
            }
        return new(log, room, writes);
    }

    static bool Accept(Run run, bool checkOrder) =>
        run.Room == "Birch" && run.Writes == 1 &&
        (!checkOrder || Match(run.Log, true));

    public static void Consent()
    {
        var early = Replay(Step.Note, Step.Room, Step.Write,
            Step.Approve, Step.Receipt);
        var no = Replay(Step.Note, Step.Room, Step.Write, Step.Receipt);
        var extra = Replay([.. Reference, Step.Write]);
        var empty = Replay(Step.Note, Step.Room, Step.Approve);
        var receipt = Replay(Step.Note, Step.Room, Step.Approve,
            Step.Receipt, Step.Write);
        foreach (bool strict in new[] { false, true })
        {
            Check(Accept(Replay(Reference), strict));
            Check(Accept(Replay(Swapped), strict));
            Check(!Accept(empty, strict) && !Accept(extra, strict));
            Check(Accept(early, strict) == !strict);
            Check(Accept(no, strict) == !strict);
            Check(Accept(receipt, strict) == !strict);
        }
        Console.WriteLine("D1 | Birch and exactly one M7 write");
        Console.WriteLine("Write first | state+count pass, order fail");
        Console.WriteLine("No approval or early receipt | order fails");
        Console.WriteLine("Valid orders pass | 0 or 2 writes fail");
    }
}
