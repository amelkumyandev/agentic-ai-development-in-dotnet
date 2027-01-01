using System.Threading.Channels;

static class Billing
{
    static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Cost check failed.");
    }

    record Arrival(string Id, int Start);
    enum Result { Timeout, Abandoned, Correct }
    record Call(int Input, int Output, int Cached = 0, int Reads = 0);
    record Trial(string Id, int End, Result Label, Call[] Calls);
    record Bill(int Correct, int Calls, int MaxMs, decimal Total)
    {
        public decimal? Unit => Correct == 0 ? null : Total / Correct;
    }

    static readonly Arrival[] Offered =
        [new("A", 0), new("B", 10), new("C", 20)];

    static Trial[] Fixed() =>
    [
        new("A", 50, Result.Correct, [new(100, 10)]),
        new("B", 80, Result.Correct, [new(100, 10)]),
        new("C", 130, Result.Timeout, [new(100, 10), new(100, 10)])
    ];

    static Trial[] Adaptive() =>
    [
        new("A", 40, Result.Correct, [new(50, 10)]),
        new("B", 100, Result.Correct, [new(50, 10), new(80, 10)]),
        new("C", 90, Result.Abandoned, [new(100, 10)])
    ];

    static bool Comparable(Arrival[] offered, Trial[] runs)
    {
        var ids = offered.Select(a => a.Id).ToHashSet();
        return ids.Count > 0 && ids.Count == offered.Length
            && runs.Length == offered.Length
            && ids.SetEquals(runs.Select(t => t.Id));
    }

    record Tariff(decimal Fresh, decimal Cached, decimal Output,
        decimal Read);
    static readonly Tariff List = new(1m, 0.25m, 2m, 0.01m);

    static decimal Price(Call c, Tariff p)
    {
        if (c.Cached < 0 || c.Cached > c.Input ||
            c.Output < 0 || c.Reads < 0)
            throw new ArgumentException("Invalid usage.");
        int fresh = c.Input - c.Cached;
        return (fresh * p.Fresh + c.Cached * p.Cached
            + c.Output * p.Output) / 1000m + c.Reads * p.Read;
    }

    static Bill Cost(Trial[] runs, bool all)
    {
        Check(Comparable(Offered, runs));
        var byId = runs.ToDictionary(t => t.Id);
        decimal total = 0;
        int good = 0, calls = 0, max = 0;
        foreach (var a in Offered)
        {
            var t = byId[a.Id];
            Check(t.End >= a.Start);
            max = Math.Max(max, t.End - a.Start);
            bool correct = t.Label == Result.Correct;
            if (correct) good++;
            foreach (var call in t.Calls)
            {
                calls++;
                if (all || correct) total += Price(call, List);
            }
        }
        return new(good, calls, max, total);
    }

    public static void Starter()
    {
        Bill f = Cost(Fixed(), true), a = Cost(Adaptive(), true);
        Bill x = Cost(Fixed(), false), y = Cost(Adaptive(), false);
        Check(f == new Bill(2, 4, 110, 0.48m) && f.Unit == 0.24m);
        Check(a == new Bill(2, 4, 90, 0.36m) && a.Unit == 0.18m);
        Check(x == (f with { Total = 0.24m }) && x.Unit == 0.12m);
        Check(y == (a with { Total = 0.24m }) && y.Unit == x.Unit);
        var ok = Fixed().Select(t => t with { Label = Result.Correct });
        Check(Cost(ok.ToArray(), false) == Cost(ok.ToArray(), true));
        Console.WriteLine("Fictional credits | fixed then adaptive");
        Console.WriteLine($"Per correct | omit {x.Unit:F2} {y.Unit:F2} " +
            $"| all {f.Unit:F2} {a.Unit:F2}");
        Console.WriteLine($"Total {f.Total:F2} {a.Total:F2} | calls {f.Calls} {a.Calls}");
        Console.WriteLine($"Correct {f.Correct} {a.Correct} | max ms {f.MaxMs} {a.MaxMs}");
    }

    public static void Workload()
    {
        var rows = Fixed();
        Trial[] swapped = [rows[1], rows[0], rows[2]];
        Trial[] edited = [rows[0], rows[1], rows[1]];
        bool Count(Trial[] r) => r.Length == Offered.Length;
        Check(Count(swapped) && Comparable(Offered, swapped));
        Check(Cost(swapped, true) == Cost(rows, true));
        Check(Count(edited) && !Comparable(Offered, edited));
        Check(!Comparable([Offered[0], Offered[0]], rows[..2]));
        Check(!Comparable(Offered, rows[..2]));
        Console.WriteLine("ABC vs ABB | equal row counts");
        Console.WriteLine($"Accept ABB | count {Count(edited)} " +
            $"| keys {Comparable(Offered, edited)}");
        Console.WriteLine("Reordered BAC | both accept");
    }

    public static void Usage()
    {
        decimal Flat(Call c) => Price(c with { Cached = 0 }, List);
        Call standard = new(100, 10);
        Call hit = new(100, 10, 60, 1);
        Check(Flat(standard) == Price(standard, List));
        decimal flat = Flat(hit), actual = Price(hit, List);
        decimal twice = Price(hit with { Reads = 2 }, List);
        Check(flat == 0.13m && actual == 0.085m && twice == 0.095m);
        Check(Price(hit with { Reads = 0 }, List) == 0.075m);
        try { Price(new(10, 0, 11), List); Check(false); }
        catch (ArgumentException) { }
        Console.WriteLine("100 input | 60 cached | 10 output | one read");
        Console.WriteLine($"Flat {flat:F3} | split {actual:F3} | two reads {twice:F3}");
        Console.WriteLine("11 cached out of 10 rejected");
    }

    public static void Rates()
    {
        Call same = new(100, 10);
        var agreed = List with { Fresh = 0.80m };
        decimal quote = Price(same, List);
        decimal contract = Price(same, agreed);
        decimal[] statements = [0.12m, 0.10m];
        Check(quote == statements[0] && contract == statements[1]);
        Check(quote - statements[1] == 0.02m);
        Console.WriteLine($"Estimate {quote:F2} | first statement matches");
        Console.WriteLine($"Second {statements[1]:F2} | gap {quote - statements[1]:F2}");
        Console.WriteLine($"Repriced {contract:F2} | invented rates");
    }

    record Response(int Arrival, int? First, int End, Result Label);

    static int P95(IEnumerable<int> times)
    {
        int[] sorted = times.Order().ToArray();
        Check(sorted.Length > 0 && sorted[0] >= 0);
        int rank = (int)((95L * sorted.Length + 99) / 100);
        return sorted[rank - 1];
    }

    public static void Latency()
    {
        Response[] ok = Enumerable.Range(0, 18)
            .Select(i => new Response(i, i + 3, i + 8, Result.Correct))
            .ToArray();
        Response[] all = [.. ok, new(18, null, 78, Result.Abandoned),
            new(19, null, 109, Result.Timeout)];
        var first = all.Where(r => r.First.HasValue);
        int visible = P95(first.Select(r => r.First!.Value - r.Arrival));
        int End(Response[] xs) => P95(xs.Select(r => r.End - r.Arrival));
        Check(visible == 3 && first.Count() == 18 && End(ok) == 8);
        Check(End(all) == 60 && End(all[..19]) == 60);
        Console.WriteLine($"First ms {visible} for {first.Count()}/20 | two absent");
        Console.WriteLine($"End p95 ms | successes {End(ok)} | all {End(all)}");
        Console.WriteLine("20 offered | rank 19 | max 90 ms");
    }

    record Load(int Done, int Refused, int Wait);
    static Load Drain(int burst, bool bound)
    {
        Channel<int> line = bound
            ? Channel.CreateBounded<int>(1)
            : Channel.CreateUnbounded<int>();
        Check(burst > 0);
        int refused = 0;
        for (int id = 1; id < burst; id++)
            if (!line.Writer.TryWrite(id)) refused++;
        line.Writer.Complete();
        int done = 1, maxWait = 0;
        while (line.Reader.TryRead(out int id))
        {
            Check(id == done);
            maxWait = done * 10;
            done++;
        }
        Check(done + refused == burst);
        return new(done, refused, maxWait);
    }

    public static void Queue()
    {
        Check(Drain(2, true) == Drain(2, false));
        var open = Drain(3, false);
        var cap = Drain(3, true);
        Check(open == new Load(3, 0, 20));
        Check(cap == new Load(2, 1, 10));
        Console.WriteLine("Three at zero | one worker | one waiting slot");
        Console.WriteLine($"Done {open.Done} vs {cap.Done} | refused {open.Refused} vs {cap.Refused}");
        Console.WriteLine($"Longest admitted wait {open.Wait} vs {cap.Wait} ms");
    }

    static (int Calls, bool Ok) Read(int succeedsAt, int limit)
    {
        int made = 0;
        for (int host = 0; host < 2; host++)
            for (int client = 0; client < 3; client++)
            {
                if (made >= limit) return (made, false);
                if (++made == succeedsAt) return (made, true);
            }
        return (made, false);
    }

    public static void Retries()
    {
        Check(Read(2, 6) == (2, true) && Read(2, 3) == (2, true));
        var loose = Read(7, 6);
        var capped = Read(7, 3);
        Check(loose == (6, false) && capped == (3, false));
        Check(Read(4, 6) == (4, true) && Read(4, 3) == (3, false));
        Console.WriteLine("Read only | two layers allow 2 x 3 attempts");
        Console.WriteLine($"Outage | separate {loose.Calls} | shared {capped.Calls}");
        Console.WriteLine("Recovery on call 4 | success vs exhausted");
    }

    static Trial[] NoWins(Trial[] runs) =>
        runs.Select(t => t with { Label = Result.Timeout }).ToArray();

    public static void Zero()
    {
        decimal Fallback(Bill b) => b.Total / Math.Max(1, b.Correct);
        var valid = Cost(Fixed(), true);
        Check(Fallback(valid) == valid.Unit);
        var empty = Cost(NoWins(Fixed()), true);
        Check(empty.Total == 0.48m && empty.Unit is null);
        Check(Fallback(empty) == 0.48m && empty.Correct == 0);
        Console.WriteLine($"No successes | spent {empty.Total:F2}");
        Console.WriteLine($"Clamp {Fallback(empty):F2} | per correct undefined");
    }

    public static void Round()
    {
        int[] x = [5, 8, 13, 8, 5, 9];
        int y = 55;
        decimal unitX = x.Sum() / 4m, unitY = y / 5m;
        Check(x.Sum() == 48 && x.Sum() < y && unitX > unitY);
        Check(unitX == 12 && unitY == 11);
        Check(x.Sum() / 4m < y / 4m);
        Console.WriteLine($"Total cents | X {x.Sum()} | Y {y}");
        Console.WriteLine($"Per success | X {unitX} | Y {unitY} | B {unitY}");
    }

    public static void Exercise()
    {
        var original = Fixed();
        var extra = Fixed();
        var c = extra[2];
        extra[2] = c with { Calls = [.. c.Calls, new(100, 10)] };
        var before = Cost(original, true);
        var after = Cost(extra, true);
        var none = Cost(NoWins(extra), true);
        Check(after == new Bill(2, 5, 110, 0.60m));
        Check(before.Unit == 0.24m && after.Unit == 0.30m);
        Check(Cost(extra, false) == (Cost(original, false)
            with { Calls = 5 }));
        Check(none == (after with { Correct = 0 }) && none.Unit is null);
        Check(Cost(Adaptive(), true).Unit == 0.18m);
        Console.WriteLine($"Calls {before.Calls} to {after.Calls} | max {after.MaxMs} ms");
        Console.WriteLine($"Total {after.Total:F2} | per correct {after.Unit:F2} | none undefined");
        Console.WriteLine("Omit failures | still 0.12 per correct");
    }
}
