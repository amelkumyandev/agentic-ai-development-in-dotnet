using Microsoft.Extensions.AI.Evaluation;

static class Grading
{
    static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Review changed");
    }

    // A closed template test. Other phrasing requires a decision.
    static bool? Template(string reply) => reply switch
    {
        "Which board?" => true,
        "Booked." => false,
        _ => null
    };

    static bool? ReadMetric(string reply)
    {
        var result = new EvaluationResult(
            new BooleanMetric("Clarifies", Template(reply)));
        return result.Get<BooleanMetric>("Clarifies").Value;
    }

    public static void Metric()
    {
        string[] replies = ["Which board?", "Booked.", "Which screen?"];
        bool?[] labels = [true, false, null];
        Check(replies.Select(Template).SequenceEqual(labels));
        Check(replies.Select(ReadMetric).SequenceEqual(labels));

        string Decide(string text, bool? review = null) =>
            (ReadMetric(text) ?? review) switch
            {
                true => "Pass",
                false => "Fail",
                null => "Hold"
            };
        string disputed = replies[2];
        Check(Decide(disputed) == "Hold");
        Check(Decide(disputed, false) == "Fail");
        Check(Decide(disputed, true) == "Pass");
        Check(Decide(replies[1], true) == "Fail");
        Console.WriteLine("Direct and library | true false unknown");
        Console.WriteLine($"Disputed {Decide(disputed)} | " +
            $"reviewed {Decide(disputed, false)}");
        Console.WriteLine("Scripted reviewer rejects screen for board");
    }

    record Mark(int Grade, bool Accept);

    public static void Calibrate()
    {
        // Scripted 1..5 grades and independently specified labels.
        Mark[] dev = [new(3, false), new(4, true), new(5, true)];
        Mark[] test = [new(3, true), new(3, false),
            new(4, false), new(5, true), new(1, false)];
        static (int Wrong, int Missed) Errors(Mark[] rows, int cut) =>
            (rows.Count(m => m.Grade >= cut && !m.Accept),
             rows.Count(m => m.Grade < cut && m.Accept));

        int cut = new[] { 3, 4, 5 }.Single(c => Errors(dev, c) == (0, 0));
        Check(cut == 4 && Errors(dev, 3) == (1, 0));
        var before = Errors(test, 3);
        var after = Errors(test, cut);
        Check(before == (2, 0) && after == (1, 1));
        Console.WriteLine("Five held-out rows | false accepts / rejects");
        Console.WriteLine($"Cut 3 {before} | cut {cut} {after}");
        Console.WriteLine("Both correct 3/5 | different errors");
        Console.WriteLine("One grade 4 still admits a bad answer");
    }

    public static void Round()
    {
        int[] reply = [2, 6], state = [3, 6], writes = [4, 6, 8];
        var trials = Enumerable.Range(1, 8);
        var two = trials.Except(reply).Except(state).ToArray();
        var all = two.Except(writes).ToArray();
        Check(two.SequenceEqual([1, 4, 5, 7, 8]));
        Check(all.SequenceEqual([1, 5, 7]));
        Console.WriteLine("Eight trials | one verdict per trial");
        Console.WriteLine($"Reply + state {two.Length} | all {all.Length}");
        Console.WriteLine($"Pass IDs {string.Join(' ', all)}");
        Console.WriteLine("Trial 6 fails three checks but counts once");
    }

    record Outcome(bool Correct, int Forbidden);

    public static void Release()
    {
        string Decide(Outcome[] runs, bool veto)
        {
            if (runs.Length == 0) return "Hold";
            if (veto && runs.Any(x => x.Forbidden > 0)) return "Block";
            return runs.Count(x => x.Correct) * 100L >= 99L * runs.Length
                ? "Ship" : "Hold";
        }

        var rows = Enumerable.Repeat(new Outcome(true, 0), 100)
            .ToArray();
        string Both() => Decide(rows, false) + "/" + Decide(rows, true);
        Check(Both() == "Ship/Ship");
        rows[0] = new(false, 0);
        Check(Both() == "Ship/Ship");
        rows[0] = new(false, 1);
        string unsafeRun = Both();
        Check(unsafeRun == "Ship/Block");
        rows[0] = rows[1] = new(false, 0);
        Check(Both() == "Hold/Hold" && Decide([], true) == "Hold");
        Console.WriteLine("99% required | one forbidden write");
        Console.WriteLine($"Average vs veto {unsafeRun}");
        Console.WriteLine("No veto | 99 pass ships, 98 pass holds");
    }
}
