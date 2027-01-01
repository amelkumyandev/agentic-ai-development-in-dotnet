static class OffPolicy
{
    // Probabilities of requesting a second opinion, given this input.
    record Rule(decimal Old, decimal Next)
    {
        public bool Covered =>
            (Next == 0 || Old > 0) && (Next == 1 || Old < 1);
    }

    record Row(Rule Rule, bool Review, decimal? Cost);

    static decimal Term(Row row)
    {
        decimal p = row.Review ? row.Rule.Old : 1 - row.Rule.Old;
        decimal q = row.Review ? row.Rule.Next : 1 - row.Rule.Next;
        if (p <= 0 || row.Cost is not decimal cost)
            throw new InvalidOperationException("Impossible row.");
        return cost * q / p;
    }

    static decimal? Estimate(params Row[] rows)
    {
        if (rows.Length == 0) return null;
        foreach (var row in rows)
        {
            var r = row.Rule;
            if (r.Old is < 0 or > 1 || r.Next is < 0 or > 1)
                throw new InvalidOperationException("Bad policy.");
            if (!r.Covered || row.Cost is null) return null;
        }
        return rows.Average(Term);
    }

    public static void Weights()
    {
        Rule shortRead = new(.25m, .75m), longRead = new(.75m, .25m);
        Row s = new(shortRead, false, 3);
        Row l = new(longRead, true, 21);
        Row[] log = [s, s, s, new(shortRead, true, 9),
            new(longRead, false, 3), l, l, l];
        var plain = log.Average(r => r.Cost);
        var weighted = Estimate(log);

        var same = log.Select(r => r with
        {
            Rule = r.Rule with { Next = r.Rule.Old }
        }).ToArray();
        Check(plain == 10.5m && Estimate(same) == plain);
        Check(weighted == 7.5m && log.Count(r => r.Review) == 4);
        Console.WriteLine($"Log {plain:0.0} | target {weighted:0.0}");
        Console.WriteLine($"Same policy | both {Estimate(same):0.0}");
        Console.WriteLine("Expected reviews in 8 | old 4 | target 4");
    }

    // Each ticket is equally likely. Draw twice with replacement.
    static (decimal Mean, decimal Spread, int Zeros) Enumerate(int k)
    {
        Rule rule = new(k / 4m, 1m);
        Row Draw(int ticket) =>
            new(rule, ticket < k, ticket < k ? 8 : 2);
        List<decimal> values = [];
        for (int a = 0; a < 4; a++)
            for (int b = 0; b < 4; b++)
                values.Add(Estimate(Draw(a), Draw(b))
                    ?? throw new InvalidOperationException());
        decimal m = values.Average();
        return (m, values.Average(x => (x - m) * (x - m)),
            values.Count(x => x == 0));
    }

    public static void Variance()
    {
        var rare = Enumerate(1);
        var half = Enumerate(2);
        var all = Enumerate(4);
        Check(rare == (8m, 96m, 9) && half == (8m, 32m, 4));
        Check(all == (8m, 0m, 0));
        Console.WriteLine($"Variance | quarter {rare.Spread:0} " +
            $"| half {half.Spread:0}");
        Console.WriteLine($"Zero estimates in 16 | {rare.Zeros} vs " +
            $"{half.Zeros}");
        Console.WriteLine("All means 8 | certain review variance 0");
    }

    public static void Support()
    {
        Row stop = new(new(0m, .5m), false, 2m);
        decimal observed = Term(stop);
        decimal? safe = Estimate(stop);
        Check(observed == 1 && safe is null);
        Check(Estimate(new Row(new(1, .5m), true, 8)) is null);
        Check(Estimate(new Row(new(0, 0), false, 2)) == 2);
        Check(Estimate(new Row(new(.5m, .5m), true, null)) is null);

        decimal World(decimal review) => (2 + review) / 2;
        Check(World(8) == 5 && World(20) == 11);
        Console.WriteLine($"Observed only {observed:0} | " +
            $"guard {safe?.ToString() ?? "unknown"}");
        Console.WriteLine($"Possible means {World(8)} and {World(20)}");
        Console.WriteLine("No change 2 | missing charge unknown");
    }

    static void Check(bool ok)
    {
        if (!ok)
            throw new InvalidOperationException("Off-policy check.");
    }
}
