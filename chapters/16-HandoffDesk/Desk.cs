using static Review;
using static Decision;

static class Desk
{
    static void Check(bool ok, string label)
    {
        if (!ok) throw new InvalidOperationException(label);
    }

    public static void Starter()
    {
        var forged = Suggest(Disputed) with { Room = Valid.Room };
        var echo = Judge(Disputed, forged, retain: false);
        var host = Judge(Disputed, forged);
        Check(echo == Birch && host == Altered, "Copied evidence");
        foreach (bool keep in new[] { false, true })
        {
            Check(Judge(Valid, Suggest(Valid), keep) == Birch, "Honest");
            Check(Judge(Disputed, Suggest(Disputed), keep) == Conflict,
                "Honest disagreement");
        }
        Console.WriteLine("directory-31 | stored whiteboard, returned digital");
        Console.WriteLine($"Reply {echo} | originals {host}");
        Console.WriteLine("Faithful report | both Conflict");
        Console.WriteLine("Matching records | both Birch at 13:00, no write");
    }

    public static void Routes()
    {
        var absent = Valid with { Need = Valid.Need with { Source = "" } };
        foreach (var path in Enum.GetValues<Route>())
        {
            int n = path switch { Route.Rule => 0, Route.Team => 2, _ => 1 };
            Check(Run(Valid, path, 2) == new Trace(Birch, n, 1), "Match");
            Check(Run(Disputed, path, 2) == new Trace(Conflict, n, 1),
                "Conflict");
            Check(Run(absent, path, 2) == new Trace(Missing, n, 1), "ID");
        }
        var solo = Run(Valid, Route.Solo, 1);
        var team = Run(Valid, Route.Team, 1);
        Check(solo == new Trace(Birch, 1, 1) &&
            team == new Trace(Stop, 1, 0), "One turn");
        Console.WriteLine("Birch / Conflict / Missing | one read each at cap 2");
        Console.WriteLine("Turns | rule 0, solo 1, pair 2, lookup 1");
        Console.WriteLine($"Cap 1 | solo {solo.Result}, pair {team.Result}");
    }

    static (Decision, int) Research(FileSet f, bool scoped)
    {
        if (scoped && string.IsNullOrWhiteSpace(f.Need.Source))
            return (Missing, 0);
        int reads = 0;
        Entry ReadRoom() { reads++; return f.Room; }
        var proposal = new Proposal(f.Goal, f.Need, ReadRoom(), One);
        return (Judge(f, proposal), reads);
    }

    public static void Plan()
    {
        var bad = Valid with { Need = Valid.Need with { Source = "" } };
        var eager = Research(bad, false);
        var scoped = Research(bad, true);
        Check(eager == (Missing, 1) && scoped == (Missing, 0), "Read");
        foreach (bool scope in new[] { false, true })
        {
            Check(Research(Valid, scope) == (Birch, 1), "Valid need");
            Check(Research(Disputed, scope) == (Conflict, 1), "Review");
        }
        Console.WriteLine("No source for need | decision and directory reads");
        Console.WriteLine($"Eager {eager} | planned {scoped}");
        Console.WriteLine("Sourced request | both read once and check boards");
    }

    static async Task<(Decision, int, int)> Gather(bool overlap, bool bad)
    {
        var gate = new TaskCompletionSource<Claim>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        int reads = 0;
        Task<Entry> ReadRoom()
        {
            reads++;
            return Task.FromResult(Valid.Room);
        }

        async Task<Decision> Collect()
        {
            Task<Entry>? pending = overlap ? ReadRoom() : null;
            Claim need = await gate.Task;
            if (string.IsNullOrWhiteSpace(need.Source)) return Missing;
            var room = await (pending ?? ReadRoom());
            var f = new FileSet(Valid.Goal, need, room);
            return Judge(f, Suggest(f));
        }

        var job = Collect();
        int early = reads;
        gate.SetResult(bad ? Valid.Need with { Source = "" } : Valid.Need);
        var answer = await job;
        return (answer, early, reads);
    }

    public static void Parallel()
    {
        var left = Gather(false, true).GetAwaiter().GetResult();
        var right = Gather(true, true).GetAwaiter().GetResult();
        Check(left == (Missing, 0, 0) && right == (Missing, 1, 1), "Gap");
        Check(Gather(false, false).Result == (Birch, 0, 1), "Serial");
        Check(Gather(true, false).Result == (Birch, 1, 1), "Overlap");
        Console.WriteLine("Result, reads before note, total reads");
        Console.WriteLine($"Serial {left} | overlap {right}");
        Console.WriteLine("Valid | both Birch, one read, early reads 0 vs 1");
    }

    public static void Handoff()
    {
        static Decision Receive(Claim note, bool typed)
        {
            var h = new Handoff(Valid.Goal, note, 1);
            var need = typed ? h.Need : new Claim("summary", note.Board);
            var received = new FileSet(h.Goal, need, Valid.Room);
            return Judge(received, Suggest(received));
        }
        var absent = Valid.Need with { Source = "" };
        var text = Receive(absent, false);
        var data = Receive(absent, true);
        Check(text == Birch && data == Missing, "Provenance");
        Check(Receive(Valid.Need, false) == Birch &&
            Receive(Valid.Need, true) == Birch, "Sourced");
        Console.WriteLine("Board name survives | original source missing");
        Console.WriteLine($"Summary label {text} | typed claim {data}");
        Console.WriteLine("With source | both Birch, no booking");
    }

    public static void Window()
    {
        var p = Suggest(Valid);
        var late = p with { Start = Valid.Goal.Before };
        var edited = late with
        {
            Goal = p.Goal with { Before = new(16, 0) }
        };
        var delegated = Judge(Valid, edited, keepWindow: false);
        var fixedGoal = Judge(Valid, edited);
        Check(delegated == Birch && fixedGoal == Altered, "Window");
        foreach (bool keep in new[] { false, true })
        {
            Check(Judge(Valid, late, true, keep) == Outside, "End");
            Check(Judge(Valid, p, true, keep) == Birch, "Inside");
        }
        Console.WriteLine("15:00 start | reply extends deadline to 16:00");
        Console.WriteLine($"Returned goal {delegated} | original {fixedGoal}");
        Console.WriteLine("Unchanged window | both reject 15:00, accept 13:00");
    }

    static int Follow(bool detect, params (string, int)[] path)
    {
        HashSet<(string, int)> seen = [];
        int calls = 0;
        foreach (var next in path)
        {
            if (calls == 4 || detect && !seen.Add(next)) break;
            calls++;
        }
        return calls;
    }

    public static void Cycle()
    {
        (string, int)[] loop = [("A", 1), ("B", 1), ("A", 1), ("B", 1)];
        int cap = Follow(false, loop), seen = Follow(true, loop);
        Check(cap == 4 && seen == 2, "Cycle");
        foreach (bool detect in new[] { false, true })
            Check(Follow(detect, ("A", 1), ("B", 1), ("A", 2)) == 3,
                "New facts");
        Console.WriteLine("A1 B1 A1 B1 | turns before stopping unresolved");
        Console.WriteLine($"Cap {cap} | agent and evidence version {seen}");
        Console.WriteLine("A1 B1 A2 | both allow 3 turns");
    }

    public static void Allowance()
    {
        static int Send(int left, bool common)
        {
            var job = new Purse(left);
            var first = new Handoff(Valid.Goal, Valid.Need, job.Left);
            var copy = first with { };
            int calls = 0;
            foreach (var packet in new[] { first, copy })
            {
                var budget = common ? job : new Purse(packet.TurnsLeft);
                if (budget.Take()) calls++;
            }
            return calls;
        }
        int each = Send(1, false), shared = Send(1, true);
        Check(each == 2 && shared == 1, "Allowance");
        foreach (bool common in new[] { false, true })
            Check(Send(2, common) == 2 && Send(0, common) == 0, "Limits");
        Console.WriteLine("One remaining turn in two copied packets");
        Console.WriteLine($"Local {each} | shared {shared}");
        Console.WriteLine("Cap 2 | both send twice | cap 0 neither sends");
    }

    static (Decision, int) Book(FileSet file, bool single, bool approved)
    {
        List<string> writes = [];
        var answer = Judge(file, Suggest(file));
        if (approved && answer == Birch)
        {
            if (!single) writes.Add("specialist M7");
            writes.Add("coordinator M7");
        }
        return (answer, writes.Count);
    }

    public static void Owner()
    {
        var both = Book(Valid, false, true);
        var host = Book(Valid, true, true);
        Check(both == (Birch, 2) && host == (Birch, 1), "Two owners");
        foreach (bool single in new[] { false, true })
        {
            Check(Book(Valid, single, false) == (Birch, 0), "No approval");
            Check(Book(Disputed, single, true) == (Conflict, 0), "Proof");
        }
        Console.WriteLine("Approved M7 | proposal, accepted writes");
        Console.WriteLine($"Both writers {both} | host only {host}");
        Console.WriteLine("No approval or a conflict | both zero writes");
    }

    public static void Exercise()
    {
        var team = Run(Valid, Route.Team, 1);
        var local = Run(Valid, Route.Lookup, 1);
        Check(team == new Trace(Stop, 1, 0) &&
            local == new Trace(Birch, 1, 1), "One call left");
        Dictionary<(string, DateOnly), Entry> wrong = new()
        {
            [("Birch", Day.AddDays(1))] = Valid.Room,
            [("Oak", Day)] = Valid.Room
        };
        foreach (var path in new[] { Route.Team, Route.Lookup })
        {
            Check(Run(Valid, path, 2, wrong).Result == Unknown, "Key");
            Check(Run(Valid, path, 0) == new Trace(Stop, 0, 0), "No turn");
            Check(Run(Disputed, path, 2).Result == Conflict, "Mismatch");
        }
        Console.WriteLine("One turn offered | result, turns, reads");
        Console.WriteLine("Team Stop 1 0 | local lookup Birch 1 1");
        Console.WriteLine("Wrong day or room | both Unknown with two turns");
        Console.WriteLine("Conflict preserved | zero turns stop both");
    }
}
