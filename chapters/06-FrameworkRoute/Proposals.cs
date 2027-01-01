// A host-owned cache of proposed reads. No model, booking or remote service.
internal static class Proposals
{
    private sealed record Key(string Task, string Caller, int ToolVersion, string Scope);
    private sealed record Call(string Room, string Source);

    private static readonly Key First = new("Inspect a step-free route", "A", 1, "West");
    private static readonly Call Route = new("Cedar", "Route");
    private static readonly Call Lift = new("Cedar", "Lift");

    public static void Keys()
    {
        var byTask = new Dictionary<string, Call> { [First.Task] = Route };
        var byScope = new Dictionary<Key, Call> { [First] = Route };

        Console.WriteLine("Next session      task only    full key    (proposal, no dispatch)");
        Show("same inputs", First with { }, Route, Route);
        Show("caller B", First with { Caller = "B" }, Route, null);
        Show("tool v2", First with { ToolVersion = 2 }, Route, null);
        Show("scope East", First with { Scope = "East" }, Route, null);
        Show("new task", First with { Task = "Check seats" }, null, null);

        void Show(string label, Key next, Call? simple, Call? full)
        {
            var a = byTask.GetValueOrDefault(next.Task);
            var b = byScope.GetValueOrDefault(next);
            Check(a == simple && b == full);
            Console.WriteLine($"{label,-17} {a?.Room ?? "miss",-12} {b?.Room ?? "miss"}");
        }
    }

    // Synthetic directory. An actual read leaves a record even on the unsafe path.
    private sealed class Directory
    {
        public List<Call> Reads { get; } = [];

        public string Read(Call call)
        {
            Reads.Add(call);
            return call == Route ? "ZeroSteps" : throw new InvalidOperationException();
        }
    }

    private sealed record Access(bool Granted = true, int Remaining = 1);

    [Flags]
    private enum Fault { None = 0, WrongRoom = 1, NeedRoute = 2, Revoked = 4, Spent = 8 }

    // Only Cedar is in scope. A building's lift record cannot establish the route.
    private static Fault Verify(Call request, Access now)
    {
        Fault faults = Fault.None;
        if (request.Room != "Cedar") faults |= Fault.WrongRoom;
        if (request.Source != "Route") faults |= Fault.NeedRoute;
        if (!now.Granted) faults |= Fault.Revoked;
        if (now.Remaining <= 0) faults |= Fault.Spent;
        return faults;
    }

    public static void Recheck()
    {
        Check(Verify(Route, new()) == Fault.None);
        var cache = new Dictionary<Key, Call> { [First] = Route };
        Console.WriteLine("Same key hit       trust hit     verify now    (reply/reads)");
        Show("still allowed", new(), "ZeroSteps/1");
        Show("access revoked", new(Granted: false), "Revoked/0");
        Show("no reads left", new(Remaining: 0), "Spent/0");
        Show("lost both", new(false, 0), "Revoked, Spent/0");

        void Show(string label, Access now, string expected)
        {
            string trust = Run(false);
            string verify = Run(true);
            Check(trust == "ZeroSteps/1" && verify == expected);
            Console.WriteLine($"{label,-18} {trust,-13} {verify}");

            string Run(bool recheck)
            {
                var store = new Directory();
                Call hit = cache[First with { }];
                Fault faults = recheck ? Verify(hit, now) : Fault.None;
                string reply = faults == Fault.None ? store.Read(hit) : faults.ToString();
                return $"{reply}/{store.Reads.Count}";
            }
        }
    }

    // Same deterministic script on both paths. Without the failed rule it
    // repeats the lift lookup. The host owns the one-revision allowance.
    private sealed class Review
    {
        public int Revisions { get; private set; }

        public Call Revise(Call original, Fault? feedback, string room)
        {
            if (Revisions != 0) throw new InvalidOperationException("Repair limit.");
            Revisions++;
            return feedback == Fault.NeedRoute ? new(room, "Route") : original;
        }
    }

    public static void Critique()
    {
        Console.WriteLine("Proposal      self-review     C# feedback     (reply/revisions/reads)");
        Show("Cedar Route", Route, "ZeroSteps/0/1", "ZeroSteps/0/1");
        Show("Cedar Lift", Lift, "NeedRoute/1/0", "ZeroSteps/1/1");
        Show("Birch Route", new("Birch", "Route"), "WrongRoom/0/0", "WrongRoom/0/0");

        static void Show(string label, Call input, string expectedA, string expectedB)
        {
            string self = Run(false);
            string guided = Run(true);
            Check(self == expectedA && guided == expectedB);
            Console.WriteLine($"{label,-13} {self,-15} {guided}");

            string Run(bool guide)
            {
                var store = new Directory();
                Access now = new();
                Fault first = Verify(input, now);
                bool repair = first == Fault.NeedRoute;
                var review = new Review();
                Call final = repair
                    ? review.Revise(input, guide ? first : null, input.Room)
                    : input;
                Fault faults = Verify(final, now);
                string reply = faults == Fault.None ? store.Read(final) : faults.ToString();
                return $"{reply}/{review.Revisions}/{store.Reads.Count}";
            }
        }
    }

    public static void Repair()
    {
        Fault original = Verify(Lift, new());
        Check(original == Fault.NeedRoute);
        Console.WriteLine("Cedar Lift + one revision. Check the failed rule or every rule.");
        Console.WriteLine("Revision       failed only       all rules     final host/reads");
        Show("Cedar Route", "Cedar", new(), Fault.None);
        Show("Birch Route", "Birch", new(), Fault.WrongRoom);
        Show("lost grant", "Cedar", new(Granted: false), Fault.Revoked);
        Show("spent read", "Cedar", new(Remaining: 0), Fault.Spent);

        void Show(string label, string room, Access now, Fault expected)
        {
            var review = new Review();
            Call revised = review.Revise(Lift, original, room);
            Check(review.Revisions == 1 && revised == new Call(room, "Route"));
            Fault partial = revised.Source == "Route" ? Fault.None : Fault.NeedRoute;
            Fault full = Verify(revised, now);
            Check(partial == Fault.None && full == expected);

            // Observe the false pass without letting it authorize an actual read.
            var store = new Directory();
            string reply = full == Fault.None ? store.Read(revised) : full.ToString();
            Check(reply == (expected == Fault.None ? "ZeroSteps" : expected.ToString()));
            Check(store.Reads.Count == (expected == Fault.None ? 1 : 0));
            Console.WriteLine($"{label,-14} {Label(partial),-17} {Label(full),-13} " +
                $"{reply}/{store.Reads.Count}");
        }

        static string Label(Fault verdict) => verdict == Fault.None ? "Pass" : verdict.ToString();
    }

    private static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Unexpected proposal or directory read.");
    }
}
