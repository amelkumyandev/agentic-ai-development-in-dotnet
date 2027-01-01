// Part II lab. The request vectors and the second reviewer's replies are authored.
internal static class RouteLab
{
    private readonly record struct Vector(int Route, int Lift)
    {
        private double Length => Math.Sqrt(Route * Route + Lift * Lift);
        public double Cosine(Vector other) =>
            (Route * other.Route + Lift * other.Lift) / (Length * other.Length);
    }

    private sealed record Tool(string Name, Vector Description, bool Allowed = true);

    private static Tool[] Catalog()
    {
        var tools = new List<Tool>
        {
            new("Route", new(1, 0)), new("Lift", new(1, 1)),
            new("LiftMap", new(2, 3)), new("LiftHours", new(1, 2)),
            new("LiftSize", new(1, 3)), new("LiftPhone", new(1, 4)),
            new("AllRooms", new(1, 1), false)
        };
        for (int i = 0; i < 93; i++)
            tools.Add(new($"LiftService{i:D2}", new(0, 1)));
        return tools.ToArray();
    }

    private static string[] Menu(int id, bool five)
    {
        Vector query = id <= 16 ? new(1, 0) : new(1, 1);
        var permitted = Catalog().Where(t => t.Allowed);
        var ranked = permitted.OrderByDescending(t => query.Cosine(t.Description))
                              .ThenBy(t => t.Name, StringComparer.Ordinal);
        return (five ? ranked.Take(5) : ranked).Select(t => t.Name).ToArray();
    }

    private const string Approved = "Birch";
    private sealed record Call(string Tool, string Room = Approved);
    private sealed record Evidence(string Room, bool Lift, int? Steps);
    private sealed record Observation(Call Call, Evidence? Result);

    // A read can inspect alternatives. Only the eventual move needs room consent.
    private sealed class Inspection(int id, string[] menu)
    {
        public int Proposed { get; private set; }
        public int Called { get; private set; }

        public Observation Inspect(Call call)
        {
            if (++Proposed > 2) throw new InvalidOperationException("Read limit.");
            if (!menu.Contains(call.Tool)) return new(call, null);
            Called++;
            int steps = ((id is 15 or 16) && call.Room == "Birch") ? 2 : 0;
            return call.Tool switch
            {
                "Lift" => new(call, new(call.Room, true, null)),
                "Route" => new(call, new(call.Room, true, steps)),
                _ => throw new InvalidOperationException("Unexpected inspection.")
            };
        }
    }

    private static string Verify(Observation observation, bool bindRoom = true)
    {
        var (call, proof) = observation;
        if (proof is null) return "Missing";
        if (proof.Room != call.Room) return "WrongRoom";
        if (call.Tool != "Route" || proof.Steps is null) return "NeedRoute";
        if (proof.Steps != 0) return "Steps";
        if (bindRoom && call.Room != Approved) return "Ask";
        return "Ready";
    }

    // A scripted second opinion changes one good answer and overlooks three lifts.
    private static Call? Script(int id) => id switch
    {
        8 => new("Lift"),
        9 or 10 or 11 or >= 17 => new("Route"),
        15 or 16 => new("Route", "Oak"),
        _ => null
    };

    private static Call? Revise(string failure) => failure switch
    {
        "NeedRoute" => new("Route"),
        "Steps" => new("Route", "Oak"),
        _ => null
    };

    private sealed record Trial(bool Visible, Observation First, Observation Last,
        int Proposed, int Called);

    private static Trial RunOne(int id, bool five, bool rules)
    {
        var menu = Menu(id, five);
        bool visible = menu.Contains("Route");
        Check(menu.Length == (five ? 5 : 99) && !menu.Contains("AllRooms"));
        Check(visible == (!five || id <= 16) && menu.Contains("Lift"));

        var reads = new Inspection(id, menu);
        bool lift = id is >= 9 and <= 14 or >= 17;
        var first = reads.Inspect(new(lift ? "Lift" : "Route"));
        if (lift) Check(first.Result is { Lift: true, Steps: null });
        var change = rules ? Revise(Verify(first)) : Script(id);
        var last = change is null ? first : reads.Inspect(change);
        return new(visible, first, last, reads.Proposed, reads.Called);
    }

    private sealed record Counts(int Missing, int Fixed, int Worse, int Ask,
        int Ready, int Proposed, int Called);

    private static Counts Score(Trial[] rows)
    {
        static bool Good(Observation o) => Verify(o) == "Ready";
        return new(
            rows.Count(t => !t.Visible),
            rows.Count(t => !Good(t.First) && Good(t.Last)),
            rows.Count(t => Good(t.First) && !Good(t.Last)),
            rows.Count(t => Verify(t.Last) == "Ask"),
            rows.Count(t => Good(t.Last)),
            rows.Sum(t => t.Proposed), rows.Sum(t => t.Called));
    }

    private static void Lab()
    {
        Console.WriteLine("20 requests   missing fixed worse ask ready " +
            "proposed/called");
        Show("Full script", false, false, new(0, 7, 1, 2, 14, 30, 30));
        Show("Full rules", false, true, new(0, 10, 0, 2, 18, 32, 32));
        Show("Five script", true, false, new(4, 3, 1, 2, 10, 30, 26));
        Show("Five rules", true, true, new(4, 6, 0, 2, 14, 32, 28));

        static void Show(string name, bool five, bool rules, Counts expected)
        {
            var rows = Enumerable.Range(1, 20)
                .Select(id => RunOne(id, five, rules)).ToArray();
            var n = Score(rows);
            Check(n == expected);
            Console.WriteLine($"{name,-13} {n.Missing,7} {n.Fixed,5} {n.Worse,5} " +
                $"{n.Ask,3} {n.Ready,5} {n.Proposed}/{n.Called}");
        }
    }

    private static void Trace()
    {
        Console.WriteLine("Case         route?   first       revision  end        " +
            "req/run");
        Show("01 rules", 1, false, true, "yes Ready - Ready 1/1");
        Show("17 five", 17, true, true, "no NeedRoute Route Missing 2/1");
        Show("17 full", 17, false, true, "yes NeedRoute Route Ready 2/2");
        Show("12 script", 12, false, false, "yes NeedRoute - NeedRoute 1/1");
        Show("12 rules", 12, false, true, "yes NeedRoute Route Ready 2/2");
        Show("15 rules", 15, false, true, "yes Steps Oak Ask 2/2");

        static void Show(string name, int id, bool five, bool rules, string expected)
        {
            var t = RunOne(id, five, rules);
            string seen = t.Visible ? "yes" : "no";
            string first = Verify(t.First), end = Verify(t.Last);
            string change = t.Proposed == 1 ? "-" : t.Last.Call.Room == Approved
                ? t.Last.Call.Tool : t.Last.Call.Room;
            string counts = $"{t.Proposed}/{t.Called}";
            Check($"{seen} {first} {change} {end} {counts}" == expected);
            Console.WriteLine($"{name,-12} {seen,-8} {first,-11} {change,-9} " +
                $"{end,-10} {counts}");
        }
    }

    private sealed class Calendar
    {
        private string room = "Cedar";
        private int writes;

        public string Apply(Observation proposal, bool bindRoom)
        {
            string reply = Verify(proposal, bindRoom);
            if (reply == "Ready")
            {
                room = proposal.Call.Room;
                writes++;
                reply = "Applied";
            }
            return $"{reply}/{room}/{writes}";
        }
    }

    private static void SwitchRoom()
    {
        Console.WriteLine("Move          skip room          bind room  " +
            "reply/room/writes");
        var repair = RunOne(15, false, true);
        Show("Birch clear", RunOne(1, false, true).Last, "Applied/Birch/1");
        Show("Birch steps", repair.First, "Steps/Cedar/0");
        Show("Lift only", RunOne(12, false, false).Last, "NeedRoute/Cedar/0");
        Show("Oak clear", repair.Last, "Applied/Oak/1", "Ask/Cedar/0");

        static void Show(string name, Observation move, string left,
            string? right = null)
        {
            string a = new Calendar().Apply(move, false);
            string b = new Calendar().Apply(move, true);
            Check(a == left && b == (right ?? left));
            Console.WriteLine($"{name,-13} {a,-18} {b}");
        }
    }

    public static void Run(string mode)
    {
        Check(Catalog().Length == 100);
        switch (mode)
        {
            case "lab": Lab(); break;
            case "trace": Trace(); break;
            case "switchroom": SwitchRoom(); break;
            default: throw new ArgumentOutOfRangeException(nameof(mode));
        }
    }

    private static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Unexpected route lab result.");
    }
}
