static class Studies
{
    static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Study failed.");
    }

    // Birch at 13 has no projector. Oak at 14 always has one.
    static string Room(bool need, bool birchOpen) =>
        birchOpen && !need ? "Birch" : "Oak";

    public static void Diagnose()
    {
        string both = Room(true, false);
        string words = Room(false, false);
        string facts = Room(true, true);
        string fixedPlan = Room(false, true);
        Check(both == "Oak" && words == both && facts == both);
        Check(fixedPlan == "Birch" && Room(true, true) == "Oak");
        Console.WriteLine("No projector needed | old list and flag " + both);
        Console.WriteLine($"Words {words} | list {facts} | both {fixedPlan}");
        Console.WriteLine("Projector required | Oak on either list");
    }

    record Entry(int Version, bool Open);

    static string Read(Entry e, int current) =>
        e.Version == current ? Room(false, e.Open) : "Wait";

    public static void Facts()
    {
        Entry old = new(4, true), next = new(5, false);
        string remembered = Room(false, old.Open);
        Check(remembered == "Birch" && Read(old, 4) == remembered);
        string fresh = Read(next, 5);
        Check(fresh == "Oak" && Read(old, 5) == "Wait");
        Console.WriteLine("Same request | version 4 both Birch");
        Console.WriteLine($"Closed | saved {remembered} | read {fresh}");
        Console.WriteLine("Old record at version 5 | Wait");
    }

    record Example(string Series, string Note, bool Need);
    record Trial(Example Key, bool Plain, bool Prompt, bool Tuned);

    public static void Tuning()
    {
        Example[] train = [
            new("A", "Bring a projector", true),
            new("B", "Projection optional", false)
        ];
        // Scripted responses for three candidate releases.
        Trial[] test = [
            new(new("C", "Projector required", true), true, true, true),
            new(new("D", "No projector needed", false), true, false, false),
            new(new("E", "Skip projection", false), true, true, false),
            new(new("F", "Do not skip the projector", true), true, true, false)
        ];

        Check(train.Select(x => x.Need).Distinct().Count() == 2);
        Check(!test.Any(t => train.Any(e => e.Series == t.Key.Series)));
        int Score(Func<Trial, bool> read) =>
            test.Count(t => read(t) == t.Key.Need);
        int plain = Score(t => t.Plain);
        int prompt = Score(t => t.Prompt);
        int tuned = Score(t => t.Tuned);
        Check((plain, prompt, tuned) == (2, 3, 3));
        Check(test[2].Tuned == test[2].Key.Need && test[2].Prompt);
        Check(test[3].Prompt == test[3].Key.Need && !test[3].Tuned);
        Console.WriteLine("Four held-out notes | scripted outputs only");
        Console.WriteLine($"Plain {plain} | prompt {prompt} | tuned {tuned}");
        Console.WriteLine("Tuned vs prompt | gains E | loses F");
    }

    public static void Leakage()
    {
        Example[] test = [
            new("E", "Skip projection", false),
            new("F", "Do not skip the projector", true)
        ];
        Example[] mixed = [
            new("E", "No projection", false),
            new("F", "We need the projector", true)
        ];
        Example[] apart = [
            new("G", "No projection", false),
            new("H", "We need the projector", true)
        ];

        bool Clean(Example[] rows, bool series) =>
            !test.Any(t => rows.Any(r => series
                ? r.Series == t.Series : r.Note == t.Note));
        int Score(Example[] rows) => test.Count(t =>
            (rows.SingleOrDefault(r => r.Series == t.Series)
                ?.Need ?? true) == t.Need);
        Check(Clean(mixed, false) && !Clean(mixed, true));
        Check(Clean(apart, false) && Clean(apart, true));
        int x = Score(mixed), y = Score(apart);
        Check(x == 2 && y == 1);
        Console.WriteLine("Mixed split | words pass | series overlap");
        Console.WriteLine($"Correct of 2 | mixed {x} | by series {y}");
        Console.WriteLine("Same notes | unseen series defaults to required");
    }

    record Build(int Data, int Model, int Prompt, int Tools, int Policy);

    public static void Bundle()
    {
        Build tested = new(2, 5, 1, 3, 4);
        Build[] changed = [
            tested with { Data = 3 }, tested with { Prompt = 2 },
            tested with { Tools = 4 }, tested with { Policy = 5 }
        ];
        bool SameModel(Build b) => b.Model == tested.Model;
        bool SameBuild(Build b) => b == tested;
        var copy = tested with { };
        Check(SameModel(copy) && SameBuild(copy));
        int loose = changed.Count(SameModel);
        int strict = changed.Count(SameBuild);
        Check(loose == 4 && strict == 0);
        Check(!SameModel(tested with { Model = 6 }));
        Console.WriteLine("Unchanged release | both admit");
        Console.WriteLine($"Changed | model admits {loose} | full {strict}");
        Console.WriteLine("Vary data, prompt, tools or policy separately");
    }

    static (int Calls, int People) Pilot(string[] offers, bool sticky)
    {
        var chosen = sticky
            ? offers.Where(id => id == "A")
            : offers.Take(2);
        string[] visits = chosen.ToArray();
        return (visits.Length, visits.Distinct().Count());
    }

    public static void Canary()
    {
        string[] together = ["A", "A", "B", "C"];
        string[] apart = ["A", "B", "A", "C"];
        Check(Pilot(together, false) == Pilot(together, true));
        var first = Pilot(apart, false);
        var stable = Pilot(apart, true);
        Check(first == (2, 2) && stable == (2, 1));
        Console.WriteLine("A B A C | two pilot calls each");
        Console.WriteLine($"People | first {first.People} | fixed {stable.People}");
        Console.WriteLine("A A B C | both reach one person");
    }

    record Outcome(bool Right, int Forbidden = 0, int Pending = 0);

    static bool Enough(Outcome[] pilot, bool full) =>
        pilot.Length == 4 && pilot.Count(x => x.Right) >= 3
        && (!full || pilot.All(x => x.Forbidden == 0 && x.Pending == 0));

    public static void Stop()
    {
        Outcome[] clean = [new(true), new(true), new(true), new(false)];
        Outcome[] bad = [.. clean[..3], new(false, Forbidden: 1)];
        Outcome[] open = [.. clean[..3], new(false, Pending: 1)];
        Outcome[] low = [.. clean[..2], new(false), new(false)];
        Check(!Enough(low, false) && !Enough(low, true));
        Check(Enough(clean, false) && Enough(clean, true));
        Check(Enough(bad, false) && Enough(open, false));
        bool x = Enough(bad, true), y = Enough(open, true);
        Check(!x && !y && !Enough(clean[..3], true));
        Console.WriteLine("Correct 3/4 | quality alone admits all three");
        Console.WriteLine($"Full | clean True | write {x} | open {y}");
        Console.WriteLine("Only the last outcome changes");
    }

    record Proposal(string Id, string Meeting, string Room, int Hour);
    record Permit(Proposal Move, int Until);

    static bool MaySend(Permit p, Proposal next, int now, bool full) =>
        next.Id == p.Move.Id
        && (!full || (next == p.Move && now < p.Until));

    public static void Recheck()
    {
        Proposal birch = new("M7", "review", "Birch", 13);
        Permit permit = new(birch, 10);
        var oak = birch with { Room = "Oak", Hour = 14 };
        Check(MaySend(permit, birch, 9, false));
        Check(MaySend(permit, birch, 9, true));
        Check(MaySend(permit, oak, 9, false));
        Check(MaySend(permit, birch, 10, false));
        bool changed = MaySend(permit, oak, 9, true);
        bool expired = MaySend(permit, birch, 10, true);
        Check(!changed && !expired);
        Check(!MaySend(permit, birch with { Hour = 14 }, 9, true));
        Console.WriteLine("Unsent M7 | ID alone accepts both");
        Console.WriteLine($"Full | changed {changed} | expired {expired}");
        Console.WriteLine("Original at 9 | both allow | no dispatch");
    }

    enum Kind { Plain, Equipment, Ambiguous }

    static int Right(Kind[] traffic, bool changed) =>
        traffic.Count(k => k == Kind.Plain ||
            (k == Kind.Equipment && !changed));

    public static void Probes()
    {
        Kind[] fixedSet = [Kind.Plain, Kind.Equipment,
            Kind.Equipment, Kind.Ambiguous];
        Kind[] harder = [Kind.Plain, Kind.Ambiguous,
            Kind.Ambiguous, Kind.Ambiguous];
        Check(Right(fixedSet, false) == 3);
        int demand = Right(harder, false);
        int shift = Right(fixedSet, true);
        Check(demand == 1 && shift == 1 && Right(harder, true) == 1);
        Console.WriteLine($"Live correct | new mix {demand} | new script {shift}");
        Console.WriteLine($"Fixed probes | old {Right(fixedSet, false)} | new {shift}");
        Console.WriteLine("Both scripts miss ambiguous requests");
    }

    enum Step { Fail, Restore, Pass, Send }

    static int Writes(bool retest, params Step[] steps)
    {
        bool enabled = true, restored = false;
        int count = 0;
        foreach (Step step in steps)
        {
            if (step == Step.Fail) enabled = restored = false;
            if (step == Step.Restore)
            {
                restored = true;
                enabled = !retest;
            }
            if (step == Step.Pass && restored) enabled = true;
            if (step == Step.Send && enabled) count++;
        }
        return count;
    }

    public static void Resume()
    {
        Step[] gap = [Step.Fail, Step.Restore, Step.Send];
        Step[] pass = [.. gap[..2], Step.Pass, Step.Send];
        Check(Writes(false, pass) == 1 && Writes(true, pass) == 1);
        Check(Writes(true, Step.Fail, Step.Send) == 0);
        Check(Writes(true, Step.Fail, Step.Pass, Step.Send) == 0);
        Check(Writes(true, Step.Pass, Step.Restore, Step.Send) == 0);
        Check(Writes(true, Step.Fail, Step.Restore, Step.Fail,
            Step.Send) == 0);
        int loose = Writes(false, gap), guarded = Writes(true, gap);
        Check(loose == 1 && guarded == 0);
        Console.WriteLine("Safety failure | restore | request before test");
        Console.WriteLine($"Writes | on restore {loose} | after test {guarded}");
        Console.WriteLine("Test first | both write once");
    }
}
