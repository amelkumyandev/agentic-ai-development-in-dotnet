static class Lab
{
    const string Target = "review/Birch/13:00";
    record Step(string Kind, string Id = "M7", string Move = Target);
    record Gate(string? Fault, int Writes, bool Pending)
    {
        public bool Frozen => Fault is not null;
        public bool Admit => !Frozen && !Pending;
    }

    static Step[] Trace(params string[] names) =>
        names.Select(name => new Step(name)).ToArray();

    static string? FirstFault(Step[] log)
    {
        HashSet<string> seen = [];
        foreach (var e in log)
        {
            bool ready = e.Kind switch
            {
                "room" or "calendar" => true,
                "approval" => seen.Contains("room")
                    && seen.Contains("calendar"),
                "write" => seen.Contains("approval"),
                "receipt" => seen.Contains("write"),
                "report" => seen.Contains("receipt"),
                _ => false
            };
            if (!ready || e != new Step(e.Kind) || !seen.Add(e.Kind))
                return e.Kind;
        }
        return seen.Contains("report") ? null : "end";
    }

    static Gate Inspect(Step[] log)
    {
        int n = log.Count(e => e.Kind == "write");
        return new(FirstFault(log), n, n != 0);
    }

    static Gate Reconcile(Gate gate, Step? lookup) =>
        gate.Writes == 1 && lookup == new Step("receipt")
            ? gate with { Pending = false }
            : gate;

    public static void Order()
    {
        var a = Trace("room", "calendar", "approval", "write",
            "receipt", "report");
        Step[] b = [a[1], a[0], .. a[2..]];
        Step[] c = [a[0], a[1], a[3], a[2], .. a[4..]];
        Step[][] logs = [a, b, c];
        string Winners(Func<Step[], bool> accept) =>
            string.Concat(logs.Select((log, i) =>
                accept(log) ? "ABC"[i].ToString() : ""));
        string literal = Winners(log => log.SequenceEqual(a));
        string end = Winners(log =>
            log.Last(e => e.Kind == "write").Move == Target
            && log[^1] == new Step("report"));
        string legal = Winners(log => !Inspect(log).Frozen);
        Check(literal == "A" && end == "ABC" && legal == "AB");

        var early = Inspect(c);
        var receipt = new Step("receipt");
        var other = receipt with { Id = "M8" };
        var done = Reconcile(early, receipt);
        Check(early == new Gate("write", 1, true));
        Check(early.Frozen && !early.Admit && !done.Pending);
        Check(done.Frozen && !done.Admit);
        Check(Reconcile(Inspect(a), receipt).Admit);
        Check(Reconcile(early, other).Pending);
        Check(Reconcile(early, null).Pending);
        var repeat = Inspect([.. a[..4], a[3], .. a[4..]]);
        Check(repeat == new Gate("write", 2, true));
        Check(Reconcile(repeat, receipt).Pending);
        Check(FirstFault([.. a[..4], other, a[5]]) == "receipt");
        Check(FirstFault([a[0], a[2], a[1], .. a[3..]]) == "approval");
        Check(FirstFault([.. a[..2], a[2] with { Move = "Oak" },
            .. a[3..]]) == "approval");
        Check(FirstFault(a[..5]) == "end");
        Check(FirstFault([.. a[..4], a[5], a[4]]) == "report");

        Console.WriteLine($"Literal {literal} | end {end}");
        Console.WriteLine($"Order {legal} | C freezes at {early.Fault}");
        Console.WriteLine($"C pending {done.Pending} | admit {done.Admit}");
        Console.WriteLine($"Repeat writes {repeat.Writes} | M8 leaves M7 open");
    }

    record Prompt(bool Ambiguous, bool Short = false);

    static string Tool(Prompt x, bool changed) =>
        x.Ambiguous || (changed && x.Short) ? "Ask" : "Lookup";

    public static void Mix()
    {
        Prompt clear = new(false), brief = new(false, true);
        Prompt vague = new(true);
        Prompt[] probes = [clear, brief, clear, vague];
        Prompt[] later = [clear, brief, vague, vague];

        (int Asks, int Flips) Watch(Prompt[] traffic, bool changed) =>
            (traffic.Count(x => Tool(x, changed) == "Ask"),
             probes.Count(x => Tool(x, changed) != Tool(x, false)));
        var start = Watch(probes, false);
        var provider = Watch(probes, true);
        var demand = Watch(later, false);
        Check(start == (1, 0) && provider == (2, 1));
        Check(demand == (2, 0) && Watch(later, true) == (3, 1));

        Console.WriteLine($"Asks per 4 | old {start.Asks} | provider " +
            $"{provider.Asks} | mix {demand.Asks}");
        Console.WriteLine($"Probe flips | provider {provider.Flips} " +
            $"| mix {demand.Flips}");
        Console.WriteLine($"Brief | {Tool(brief, false)} to {Tool(brief, true)}");
    }

    record Row(bool Hard, decimal Chance, bool Review, int Cost);

    static decimal Estimate(Row[] log, Func<Row, decimal> target) =>
        log.Average(r =>
        {
            decimal p = r.Review ? r.Chance : 1 - r.Chance;
            decimal q = r.Review ? target(r) : 1 - target(r);
            return r.Cost * q / p;
        });

    static decimal? Guard(Row[] log, Func<Row, decimal> target)
    {
        foreach (var r in log)
        {
            decimal q = target(r);
            if ((r.Chance == 0 && q > 0) || (r.Chance == 1 && q < 1))
                return null;
        }
        return Estimate(log, target);
    }

    static (int Cost, int Correct) Shadow(Row[] log, bool reviewHard)
    {
        int total = 0, good = 0;
        foreach (var row in log)
        {
            bool review = row.Hard && reviewHard;
            total += review ? 8 : 2;
            string room = row.Hard && !review ? "Oak" : "Birch";
            if (room == "Birch") good++;
        }
        return (total, good);
    }

    public static void Router()
    {
        Row hard = new(true, 0, false, 2);
        Row[] log = [new(false, .5m, false, 2),
            new(false, .5m, true, 6), hard, hard];
        decimal Next(Row r) => r.Hard ? 1 : 0;
        Check(Guard(log, r => r.Chance) == 3);
        Check(Guard(log, _ => 0) == 2);
        decimal naive = Estimate(log, Next);
        Check(naive == 1 && Guard(log, Next) is null);

        var stop = Shadow(log, false);
        var ask = Shadow(log, true);
        Check(stop == (8, 2) && ask == (20, 4));
        Check(Guard([new Row(false, 1, true, 6)], _ => 0) is null);

        Console.WriteLine("Mean | unchanged 3 | stop 2");
        Console.WriteLine($"Review hard | observed {naive:0} | guard unknown");
        Console.WriteLine($"Shadow total {stop.Cost} vs {ask.Cost} | no writes");
        Console.WriteLine($"Correct {stop.Correct}/4 vs {ask.Correct}/4");
    }

    static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Release lab failed.");
    }
}
