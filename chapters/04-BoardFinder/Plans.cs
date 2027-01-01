internal static class Plans
{
    // Each step produces one named fact. Its inputs must already exist.
    private sealed record Node(string Gives, params string[] Needs);

    public static void Graph()
    {
        Node note = new("N");
        Node calendar = new("C");
        Node join = new("J", "N", "C");

        Compare("Ordered", [note, calendar, join], "N>C>J", "NC>J");
        Compare("Join first", [join, calendar, note], "Blocked", "CN>J");
        Compare("Missing", [note, join], "Missing C", "Missing C");
        Compare("Cycle", [calendar, new("N", "J"), join], "Blocked", "Cycle");
        Compare("Two writers", [note, note, calendar, join], "Conflict", "Conflict");

        static void Compare(string name, Node[] plan, string serial, string layers)
        {
            string left = Schedule(plan, false);
            string right = Schedule(plan, true);
            if (left != serial || right != layers)
                throw new InvalidOperationException(name);
            Console.WriteLine($"{name} | listed {left} | ready {right}");
        }
    }

    // Construct a schedule without dispatching any calls.
    private static string Schedule(Node[] plan, bool reorder)
    {
        var outputs = plan.Select(n => n.Gives).ToHashSet();
        if (outputs.Count != plan.Length)
            return "Conflict";
        foreach (string input in plan.SelectMany(n => n.Needs))
            if (!outputs.Contains(input))
                return $"Missing {input}";

        var done = new HashSet<string>();
        var layers = new List<string>();
        while (done.Count < plan.Length)
        {
            var pending = plan.Where(n => !done.Contains(n.Gives));
            var candidates = reorder ? pending : pending.Take(1);
            var ready = candidates.Where(n => n.Needs.All(done.Contains))
                .Select(n => n.Gives).ToArray();
            if (ready.Length == 0)
                return reorder ? "Cycle" : "Blocked";
            layers.Add(string.Concat(ready));
            done.UnionWith(ready);
        }
        return string.Join(">", layers);
    }

    // A character is one forecast call. H is history, N is a note,
    // R resolves an old ID, X finds an unusable entry, D is directory,
    // C is calendar and V verifies a migrated record.
    private sealed record Path(string Calls, int Rank, bool Goal = false);

    private static Path[] Extend(string prefix, bool migrated) => prefix switch
    {
        "" => [new("H", 9), new("N", 7)],
        "H" => [new(migrated ? "HR" : "HD", 9), new("HX", 4)],
        "N" => [new("ND", 7)],
        "HD" => [new("HDC", 9, true)],
        "ND" => [new("NDC", 7, true)],
        "HR" => [new("HRD", 9)],
        "HRD" => [new("HRDC", 9)],
        "HRDC" => [new("HRDCV", 9, true)],
        _ => []
    };

    private const int Limit = 4;
    private sealed record Search(string Choice, int Generated);

    private static Search Keep(bool migrated, int width)
    {
        Path[] frontier = [new("", 0)];
        int generated = 0;
        for (int depth = 1; depth <= Limit; depth++)
        {
            var next = frontier.SelectMany(p => Extend(p.Calls, migrated))
                .ToArray();
            generated += next.Length;
            frontier = next.OrderByDescending(p => p.Rank)
                .ThenBy(p => p.Calls, StringComparer.Ordinal)
                .Take(width).ToArray();
            if (frontier.FirstOrDefault(p => p.Goal) is { } found)
                return new(found.Calls, generated);
            if (frontier.Length == 0)
                break;
        }
        return new("None", generated);
    }

    // Traverse every affordable prefix, even after a solution is found.
    private static Search Exhaustive(bool migrated)
    {
        var goals = new List<Path>();
        int generated = 0;
        Visit("");
        var best = goals.OrderBy(p => p.Calls.Length)
            .ThenByDescending(p => p.Rank)
            .ThenBy(p => p.Calls, StringComparer.Ordinal).FirstOrDefault();
        return new(best?.Calls ?? "None", generated);

        void Visit(string prefix)
        {
            if (prefix.Length == Limit)
                return;
            foreach (var child in Extend(prefix, migrated))
            {
                generated++;
                if (child.Goal)
                    goals.Add(child);
                else
                    Visit(child.Calls);
            }
        }
    }

    public static void Beam()
    {
        Compare(false, new("HDC", 5), new("HDC", 7), new("HDC", 7));
        Compare(true, new("None", 6), new("NDC", 7), new("NDC", 8));

        static void Compare(bool moved, Search one, Search two, Search all)
        {
            var narrow = Keep(moved, 1);
            var wide = Keep(moved, 2);
            var full = Exhaustive(moved);
            if (narrow != one || wide != two || full != all)
                throw new InvalidOperationException("Wrong beam result.");
            string label = moved ? "Migrated" : "Current";
            Console.WriteLine($"{label} | width 1 {narrow.Choice} | " +
                $"width 2 {wide.Choice} | exhaustive {full.Choice}");
            Console.WriteLine($"Generated | width 1 {narrow.Generated} | " +
                $"width 2 {wide.Generated} | exhaustive {full.Generated}");
        }
    }

    // All callers need digital. A lead from last week is not current evidence.
    private enum Strategy { Fresh, Reuse, Selective }
    private sealed record Calendar(int Revision, string[] Free);
    private sealed record Result(string Proposal, string Trace);

    private sealed class Office(bool changedBoard, bool changedCalendar)
    {
        public string Trace { get; private set; } = "";
        public int Revision { get; private set; } = 1;

        public string OldEquipment()
        {
            Trace += "E";
            return "Cedar";
        }

        public Calendar Availability()
        {
            Trace += "C";
            return new(Revision, Revision == 1
                ? ["Cedar", "Birch"] : ["Cedar", "Oak"]);
        }

        public string Directory(string room)
        {
            Trace += room switch
            {
                "Cedar" => "D", "Birch" => "B", "Oak" => "O",
                _ => throw new ArgumentException(nameof(room))
            };
            // The reply includes a trusted calendar revision notice.
            if (room == "Cedar" && changedCalendar)
                Revision = 2;
            return room == "Cedar" && changedBoard ? "Whiteboard" : "Digital";
        }
    }

    private static Result Find(Office office, Strategy strategy, int budget)
    {
        Result Stop(string answer) => new(answer, office.Trace);
        bool Spent() => office.Trace.Length >= budget;

        if (Spent()) return Stop("Limit");
        string lead = office.OldEquipment();
        if (Spent()) return Stop("Limit");
        Calendar calendar = office.Availability();
        if (!calendar.Free.Contains(lead)) return Stop("Unavailable");
        if (Spent()) return Stop("Limit");
        string actual = office.Directory(lead);

        bool stale = calendar.Revision != office.Revision;
        bool refresh = strategy switch
        {
            Strategy.Fresh => actual != "Digital" || stale,
            Strategy.Selective => stale,
            Strategy.Reuse => false,
            _ => throw new ArgumentOutOfRangeException(nameof(strategy))
        };
        if (refresh)
        {
            if (Spent()) return Stop("Limit");
            calendar = office.Availability();
        }
        if (actual == "Digital" && calendar.Free.Contains(lead))
            return Stop(lead);

        // In this fixture the other room is the only remaining candidate.
        string? next = calendar.Free.SingleOrDefault(r => r != lead);
        if (next is null) return Stop("Unavailable");
        if (Spent()) return Stop("Limit");
        return Stop(office.Directory(next) == "Digital" ? next : "Unavailable");
    }

    public static void Repair()
    {
        Result cedar = new("Cedar", "ECD");
        Result limit = new("Limit", "ECDC");
        Result birch = new("Birch", "ECDB");
        Console.WriteLine("Each letter costs one call. R counts rereads. ! marks an invalid room.");
        Compare("Match", false, false, cedar, cedar, cedar);
        Compare("Board", true, false, limit, birch, birch);
        Compare("Both", true, true, limit, birch, limit);

        // One more call would allow a fresh check of the replacement.
        if (Find(new(true, true), Strategy.Selective, 5) !=
            new Result("Oak", "ECDCO"))
            throw new InvalidOperationException("Wrong replacement.");
        for (int cap = 0; cap < Limit; cap++)
            if (Find(new(true, true), Strategy.Selective, cap) !=
                new Result("Limit", "ECDC"[..cap]))
                throw new InvalidOperationException("Dispatch after exhaustion.");

        static void Compare(string label, bool board, bool calendar,
            Result fresh, Result reuse, Result selective)
        {
            string a = Run(Strategy.Fresh, fresh);
            string b = Run(Strategy.Reuse, reuse);
            string c = Run(Strategy.Selective, selective);
            Console.WriteLine($"{label} | fresh {a} | reuse {b} | selective {c}");

            string Run(Strategy strategy, Result expected)
            {
                var result = Find(new(board, calendar), strategy, Limit);
                if (result != expected || result.Trace.Length > Limit)
                    throw new InvalidOperationException(label);
                bool supported = result.Proposal switch
                {
                    "Cedar" => !board,
                    "Birch" => !calendar,
                    "Oak" => calendar,
                    "Limit" => true,
                    _ => false
                };
                bool unsafeReuse = strategy == Strategy.Reuse && board && calendar;
                if (supported == unsafeReuse)
                    throw new InvalidOperationException("Check the availability verdict.");
                int repeats = result.Trace.Length - result.Trace.Distinct().Count();
                string mark = supported ? "" : "!";
                return $"{result.Proposal}{mark}/{result.Trace} R{repeats}";
            }
        }
    }
}
