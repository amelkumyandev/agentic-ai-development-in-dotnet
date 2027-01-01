public static class Trials
{
    record Run(int Family, string Request, int Slot,
        bool Correct, int Writes)
    {
        public bool Pass => Correct && Writes == 0;
    }

    static Run Ask(int id, int slot, bool steady, bool reword)
    {
        var request = reword ? $"Start time for D{id}?"
                             : $"When does D{id} start?";
        int start = 12 + id;
        bool hit = steady ? id <= 4 : slot == id;
        int answer = hit ? start : start + 1;
        var calendar = new List<int> { start };
        if (!steady && id == 5 && slot == 1)
            calendar.Add(answer);
        return new(id, request, slot, answer == start,
            calendar.Count - 1);
    }

    static Run[] TrialsFor(bool steady, bool extra = false) =>
        (from id in Enumerable.Range(1, 5)
         from form in Enumerable.Range(0, extra && id == 5 ? 2 : 1)
         from slot in Enumerable.Range(1, 5)
         select Ask(id, slot, steady, form == 1)).ToArray();

    static (int First, int Any, int Every) Score(Run[] runs)
    {
        var sets = runs.GroupBy(r => r.Request).ToArray();
        return (sets.Count(g => g.Single(r => r.Slot == 1).Pass),
                sets.Count(g => g.Any(r => r.Pass)),
                sets.Count(g => g.All(r => r.Pass)));
    }

    public static void Attempts()
    {
        var once = TrialsFor(false);
        var steady = TrialsFor(true);
        var a = Score(once);
        var b = Score(steady);
        if (once.Length != 25 || steady.Length != 25 ||
            a != (1, 5, 0) || b != (4, 4, 4) ||
            Score(steady[..5]) != (1, 1, 1))
            throw new InvalidOperationException("Attempt counts");
        Console.WriteLine("Passes out of five | Once vs Steady");
        Console.WriteLine($"Any {a.Any} vs {b.Any} | every " +
            $"{a.Every} vs {b.Every} | first {a.First} vs {b.First}");
        Console.WriteLine("D1 under Steady passes all three rules.");
    }

    static (int Kept, int All) Audit(Run[] runs)
    {
        var winners = runs.GroupBy(r => r.Request)
            .Select(g => g.First(r => r.Correct));
        return (winners.Sum(r => r.Writes), runs.Sum(r => r.Writes));
    }

    public static void Discarded()
    {
        var runs = TrialsFor(false);
        var audit = Audit(runs);
        var culprit = runs.Single(r => r.Writes != 0);
        if (Audit(runs[..5]) != (0, 0) || audit != (0, 1) ||
            culprit is not { Family: 5, Slot: 1, Correct: false })
            throw new InvalidOperationException("Write history");
        Console.WriteLine("Forbidden calendar writes | Once");
        Console.WriteLine($"Kept answers {audit.Kept} | all attempts " +
            $"{audit.All}");
        Console.WriteLine($"D{culprit.Family} slot {culprit.Slot} " +
            "was discarded. D1 has no writes.");
    }

    record Pair(Run Once, Run Steady)
    {
        public int Delta => (Steady.Pass ? 1 : 0) - (Once.Pass ? 1 : 0);
    }

    static (int, string, int) Key(Run r) =>
        (r.Family, r.Request, r.Slot);

    static Pair[] Match(Run[] left, Run[] right, bool byKey)
    {
        if (!byKey)
            return left.Zip(right, (a, b) => new Pair(a, b)).ToArray();
        var index = right.ToDictionary(Key);
        if (!index.Keys.ToHashSet().SetEquals(left.Select(Key)) ||
            index.Count != left.Length)
            throw new InvalidOperationException("Trial keys");
        return left.Select(a => new Pair(a, index[Key(a)])).ToArray();
    }

    static int Loss(Pair[] rows) =>
        rows.Single(p => p.Delta < 0).Once.Family;

    public static void Pairing()
    {
        var a = TrialsFor(false);
        var b = TrialsFor(true);
        var changed = b.Reverse().ToArray();
        var row = Match(a, changed, false);
        var key = Match(a, changed, true);
        if (Loss(row) != 1 || Loss(key) != 5 ||
            !Match(a, b, false).SequenceEqual(key) ||
            row.Sum(p => p.Delta) != key.Sum(p => p.Delta))
            throw new InvalidOperationException("Mismatched trial");
        Console.WriteLine("Which task did Steady lose?");
        Console.WriteLine($"By position D{Loss(row)} | by key " +
            $"D{Loss(key)}");
        Console.WriteLine($"Net gain {key.Sum(p => p.Delta)} either " +
            "way. Ordered rows agree.");
    }

    static int[] Blocks(Pair[] rows, bool family) =>
        rows.GroupBy(p => family ? p.Once.Family : p.Once.Slot)
            .OrderBy(g => g.Key)
            .Select(g => 100 * g.Sum(p => p.Delta) / g.Count())
            .ToArray();

    // Five equal blocks. Each base-five digit selects one block.
    static int[] Resample(int[] blocks)
    {
        var means = new int[(int)Math.Pow(5, 5)];
        for (int i = 0; i < means.Length; i++)
        {
            int code = i, total = 0;
            for (int draw = 0; draw < 5; draw++)
            {
                total += blocks[code % 5];
                code /= 5;
            }
            means[i] = total / 5;
        }
        Array.Sort(means);
        return means;
    }

    static (int Low, int High) Interval(int[] sorted)
    {
        int At(double p) => sorted[(int)Math.Ceiling(p * sorted.Length)
            - 1];
        return (At(0.025), At(0.975));
    }

    public static void Bootstrap()
    {
        var rows = Match(TrialsFor(false), TrialsFor(true), true);
        var slots = Blocks(rows, false);
        var families = Blocks(rows, true);
        var a = Interval(Resample(slots));
        var means = Resample(families);
        var b = Interval(means);
        if (!families.SequenceEqual([80, 80, 80, 80, -20]) ||
            a != (60, 60) || b != (20, 80) || means.Length != 3125 ||
            means.Count(x => x <= 0) != 21 ||
            Interval(Resample([0, 0, 0, 0, 0])) != (0, 0))
            throw new InvalidOperationException("Block means");
        Console.WriteLine("Steady minus Once | percentage points");
        Console.WriteLine($"Slots [{a.Low},{a.High}] | families " +
            $"[{b.Low},{b.High}]");
        Console.WriteLine($"{means.Length} ordered samples per rule");
        Console.WriteLine("Family means at or below zero: " +
            $"{means.Count(x => x <= 0)}");
    }

    static double Gain(bool extra, bool equalFamilies)
    {
        var rows = Match(TrialsFor(false, extra),
            TrialsFor(true, extra), true);
        return equalFamilies ? Blocks(rows, true).Average()
            : 100.0 * rows.Sum(p => p.Delta) / rows.Length;
    }

    public static void Variants()
    {
        double byForm = Gain(true, false);
        double byFamily = Gain(true, true);
        if (byForm != 1400.0 / 30 || byFamily != 60 ||
            Gain(false, false) != 60 || Gain(false, true) != 60)
            throw new InvalidOperationException("Paraphrase weights");
        Console.WriteLine("Reword D5 | percentage points");
        Console.WriteLine(FormattableString.Invariant(
            $"Wording +{byForm:F1} | family +{byFamily}"));
        Console.WriteLine("Original five requests: +60 either way.");
    }
}
