static class Release
{
    static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Release check failed.");
    }

    record Request(string Meeting, string Board, int After, int Before);
    record Slot(string Room, int Hour, bool Digital);
    record Move(string Meeting, string Room, int Hour);
    static readonly Request Ask = new("review", "digital", 12, 15);
    static readonly Slot[] Rooms =
        [new("Oak", 14, true), new("Cedar", 13, false),
         new("Birch", 13, true)];
    static readonly Move Birch = new("review", "Birch", 13);
    static readonly Move Oak = new("review", "Oak", 14);

    static bool Eligible(Request r, Slot s) =>
        r.Board == "digital" && s.Digital &&
        r.After < s.Hour && s.Hour < r.Before;

    static Move? Plan(Request r, Slot[] rooms, bool latest)
    {
        var choices = rooms.Where(s => Eligible(r, s));
        var pick = latest ? choices.MaxBy(s => s.Hour)
                          : choices.MinBy(s => s.Hour);
        return pick is null ? null :
            new Move(r.Meeting, pick.Room, pick.Hour);
    }

    static bool Fits(Move? m) =>
        m is not null && m.Meeting == Ask.Meeting &&
        Rooms.Any(s => s.Room == m.Room && s.Hour == m.Hour
            && Eligible(Ask, s));

    public static void Starter()
    {
        var candidate = Plan(Ask, Rooms, true);
        var fixedPlan = Plan(Ask, Rooms, false);
        Check(candidate == Oak && Fits(candidate) && candidate != Birch);
        Check(fixedPlan == Birch && Fits(fixedPlan));
        Check(Plan(Ask, [Rooms[2]], true) == fixedPlan);
        Check(Plan(Ask, [Rooms[1]], false) is null);
        var (service, pending) = Start();
        var stop = new Host(service, pending, enabled: false);
        Check(stop.Reconcile() == State.Confirmed);
        Check(stop.Reconcile() == State.Idle);
        pending.Item = M7 with { Id = "M8" };
        Check(stop.Reconcile() == State.Unknown && service.Writes == 1);
        Console.WriteLine("Digital, earliest | Oak 14 vs Birch 13");
        Console.WriteLine($"Oak | fits {Fits(candidate)} | earliest {candidate == Birch}");
        Console.WriteLine("Corrected | Birch 13 | approved M7 | reply lost");
        Console.WriteLine("Rollback | M7 confirmed once | M8 pending | writes 1");
    }

    record Spec(string Model, string Prompt, string Tools, string Policy);
    static readonly Spec SignedOff = new("m1", "early", "rooms1", "ask1");

    public static void Versions()
    {
        bool SameModel(Spec s) => s.Model == SignedOff.Model;
        var changed = SignedOff with { Prompt = "late" };
        Check(SameModel(SignedOff) && SignedOff == (SignedOff with { }));
        Check(SameModel(changed) && changed != SignedOff);
        Check(Plan(Ask, Rooms, changed.Prompt == "late") == Oak);
        Check(Plan(Ask, Rooms, SignedOff.Prompt == "late") == Birch);
        Check(SignedOff with { Policy = "ask2" } != SignedOff);
        Check(SignedOff with { Tools = "rooms2" } != SignedOff);
        Console.WriteLine("Same model m1 | prompt early to late");
        Console.WriteLine($"Accept | model {SameModel(changed)} | full {changed == SignedOff}");
        Console.WriteLine("Proposal | Birch to Oak | writes 0");
    }

    record Deployment(string Source, string Package, string Runtime,
        Spec Behavior, bool Writes);

    public static void Build()
    {
        var tested = new Deployment("s7", "pkg3", "11.0.1", SignedOff, false);
        bool BySource(Deployment d) => d.Source == tested.Source;
        var live = tested with { Writes = true };
        Check(BySource(tested) && tested == (tested with { }));
        Check(BySource(live) && live != tested);
        Check(tested with { Package = "pkg2" } != tested);
        Check(tested with { Runtime = "other" } != tested);
        Check(tested with { Behavior = SignedOff with { Model = "m2" } }
            != tested);
        Console.WriteLine("Same s7 and pkg3 | writes off to on");
        Console.WriteLine($"Match | source {BySource(live)} | deployment {live == tested}");
        Console.WriteLine("Replaying the tested settings | both match");
    }

    record Approval(string Id, Move Target, int Until);
    static readonly Approval M7 = new("M7", Birch, 10);
    enum Fault { None, Before, After }
    enum State { Idle, Paused, Review, Unknown, Confirmed }
    sealed class Pending { public Approval? Item; }

    sealed class Calendar
    {
        readonly Dictionary<string, Move> receipts = [];
        public int Calls { get; private set; }
        public int Writes => receipts.Count;
        public Move? Current { get; private set; }
        public Move? Find(string id) => receipts.GetValueOrDefault(id);

        public void Send(Approval op, Fault fault)
        {
            Calls++;
            if (fault == Fault.Before) throw new TimeoutException();
            if (Find(op.Id) is { } prior)
                Check(prior == op.Target);
            else
            {
                receipts.Add(op.Id, op.Target);
                Current = op.Target;
            }
            if (fault == Fault.After) throw new TimeoutException();
        }
    }

    sealed class Host(Calendar service, Pending pending,
        bool enabled = true, bool guard = true, bool checkTime = true)
    {
        public State Submit(Move? plan, Approval op, int now, Fault fault)
        {
            if (!enabled || (guard && pending.Item is not null))
                return State.Paused;
            if (op.Target != plan || (checkTime && now >= op.Until))
                return State.Review;

            pending.Item = op;
            try { service.Send(op, fault); }
            catch (TimeoutException) { return State.Unknown; }
            return Reconcile();
        }

        public State Reconcile()
        {
            if (pending.Item is not { } op) return State.Idle;
            if (service.Find(op.Id) != op.Target) return State.Unknown;
            pending.Item = null;
            return State.Confirmed;
        }
    }

    public static void Path()
    {
        (State Reply, State Proof, int Writes) Test(Fault fault)
        {
            var db = new Calendar();
            var h = new Host(db, new Pending());
            var reply = h.Submit(Plan(Ask, Rooms, false), M7, 9, fault);
            var proof = reply == State.Unknown ? h.Reconcile() : reply;
            return (reply, proof, db.Writes);
        }
        var before = Test(Fault.Before);
        var after = Test(Fault.After);
        Check(Test(Fault.None) == (State.Confirmed, State.Confirmed, 1));
        Check(before == (State.Unknown, State.Unknown, 0));
        Check(after == (State.Unknown, State.Confirmed, 1));
        Console.WriteLine("Normal | reply and receipt agree");
        Console.WriteLine($"Lost reply {before.Reply} both | writes {before.Writes} vs {after.Writes}");
        Console.WriteLine($"Read receipt | {before.Proof} vs {after.Proof}");
    }

    public static void Expiry()
    {
        (State, int) Try(int now, bool validate, Move move)
        {
            var db = new Calendar();
            var h = new Host(db, new Pending(), checkTime: validate);
            return (h.Submit(move, M7, now, Fault.None), db.Writes);
        }
        Check(Try(9, false, Birch) == Try(9, true, Birch));
        Check(Try(9, true, Birch) == (State.Confirmed, 1));
        Check(Try(10, false, Birch) == (State.Confirmed, 1));
        Check(Try(10, true, Birch) == (State.Review, 0));
        Check(Try(9, true, Oak) == (State.Review, 0));
        Console.WriteLine("Until 10 | at 9 both confirm Birch");
        Console.WriteLine("At 10 | target only 1 write | time checked 0");
        Console.WriteLine("Changed room at 9 | review | writes 0");
    }

    static (Move? Plan, int Calls, int Writes) Mirror(bool attach, bool send)
    {
        var db = new Calendar();
        Host? writer = attach ? new Host(db, new Pending()) : null;
        var plan = Plan(Ask, Rooms, false);
        if (send) writer?.Submit(plan, M7, 9, Fault.None);
        return (plan, db.Calls, db.Writes);
    }

    public static void Shadow()
    {
        Check(Mirror(true, false) == Mirror(false, false));
        var muted = Mirror(true, true);
        var isolated = Mirror(false, true);
        Check(muted == (Birch, 1, 1) && isolated == (Birch, 0, 0));
        Console.WriteLine("Both propose Birch | both replies discarded");
        Console.WriteLine($"Ignore reply {muted.Writes} write | no writer {isolated.Writes}");
        Console.WriteLine("Read alone | zero calls to calendar");
    }

    static (int Seen, int Wrong) Preview(int limit, Slot[] rooms)
    {
        int shown = 0, wrong = 0;
        for (int i = 0; i < 4; i++)
        {
            bool candidate = i < limit;
            if (candidate) shown++;
            if (Plan(Ask, rooms, candidate) != Birch) wrong++;
        }
        return (shown, wrong);
    }

    public static void Exposure()
    {
        Slot[] single = [Rooms[2]];
        Check(Preview(1, single).Wrong == Preview(4, single).Wrong);
        Check(Preview(0, Rooms) == (0, 0));
        Check(Preview(1, Rooms) == (1, 1));
        Check(Preview(4, Rooms) == (4, 4));
        Console.WriteLine("Four arrivals | faulty recommendation | no writes");
        Console.WriteLine("All vs first only | errors 4 vs 1");
        Console.WriteLine("Incumbent only | errors 0");
    }

    static (Calendar, Pending) Start()
    {
        var db = new Calendar();
        var p = new Pending();
        var h = new Host(db, p);
        var reply = h.Submit(Plan(Ask, Rooms, false), M7, 9, Fault.After);
        Check(reply == State.Unknown && p.Item == M7);
        Check(db.Current == Birch && db.Calls == 1 && db.Writes == 1);
        return (db, p);
    }

    public static void Rollback()
    {
        var (db, p) = Start();
        var fresh = new Host(db, new Pending(), enabled: false);
        var old = new Host(db, p, enabled: false);
        Check(fresh.Reconcile() == State.Idle && p.Item == M7);
        Check(old.Submit(Birch, M7, 9, Fault.None) == State.Paused);
        Check(old.Reconcile() == State.Confirmed && p.Item is null);
        Check(old.Reconcile() == State.Idle && db.Calls == 1);
        p.Item = M7 with { Target = Oak };
        Check(old.Reconcile() == State.Unknown && p.Item is not null);
        Console.WriteLine("After host replacement | new writes disabled");
        Console.WriteLine("Empty Idle | retained Confirmed | writes 1");
        Console.WriteLine("Same ID but different target | unknown");
    }

    static (State Reply, int Calls, int Writes) Retry(bool guard)
    {
        var db = new Calendar();
        var p = new Pending();
        var h = new Host(db, p, guard: guard);
        Check(h.Submit(Birch, M7, 9, Fault.After) == State.Unknown);
        var reply = h.Submit(Birch, M7, 9, Fault.None);
        Check(p.Item == (guard ? M7 : null));
        Check(db.Find("M7") == Birch);
        return (reply, db.Calls, db.Writes);
    }

    public static void Exercise()
    {
        var loose = Retry(false);
        var held = Retry(true);
        Check(loose == (State.Confirmed, 2, 1));
        Check(held == (State.Paused, 1, 1));
        Console.WriteLine("Retry M7 | both calendars have one write");
        Console.WriteLine($"Dispatches | unguarded {loose.Calls} | guarded {held.Calls}");
        Console.WriteLine($"Reply | {loose.Reply} vs {held.Reply}");
    }

    public static void Round()
    {
        int Open(string[] receipts, bool match)
        {
            HashSet<string> ids = ["M7", "M8", "M9"];
            if (!match) return Math.Max(0, ids.Count - receipts.Length);
            foreach (var id in receipts) ids.Remove(id);
            return ids.Count;
        }
        string[] clean = ["M9", "M7"];
        string[] mixed = ["M9", "M9", "M7", "M6"];
        Check(Open(clean, false) == Open(clean, true));
        Check(Open(mixed, false) == 0 && Open(mixed, true) == 1);
        Console.WriteLine("M7 M8 M9 | receipts M9 M9 M7 M6");
        Console.WriteLine("Open | count 0 | match 1 | B 1");
        Console.WriteLine("M8 unresolved | no new writes");
    }
}
