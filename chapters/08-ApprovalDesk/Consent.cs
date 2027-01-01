// Single-command policy for synthetic records. Store.cs tests concurrent writes.
internal static class Consent
{
    private sealed record Meeting(string Id, string Owner, int Version,
        string Room, DateTimeOffset Start, string Guest);
    private sealed record Move(string Id, int Version, string Room,
        DateTimeOffset Start, string Guest);
    private enum Reply { Pending, Yes, No, Canceled }
    private sealed record Approval(string Organizer, Move Proposal, Reply Answer,
        DateTimeOffset From, DateTimeOffset Until);
    private sealed record Context(string Caller, bool CanEdit, DateTimeOffset Now);
    private enum Outcome
    {
        Pending, Rejected, Canceled, Early, Expired, Denied, Changed, Stale, Applied
    }

    private static readonly DateTimeOffset Nine =
        new(2026, 6, 4, 9, 0, 0, TimeSpan.Zero);
    private static readonly Meeting Cedar = new("D1", "Alex", 7, "Cedar",
        Nine.AddHours(6), "Kim");
    private static readonly Move Birch = new("D1", 7, "Birch", Nine.AddHours(4), "Kim");
    private static readonly Approval Yes = new("Alex", Birch, Reply.Yes,
        Nine, Nine.AddMinutes(10));
    private static readonly Context Alex = new("Alex", true, Nine);

    // Only paired tests can omit a check on a fresh in-memory calendar.
    private enum Skip { None, Terms, Permission, Owner, Actor, Window, Version }
    private sealed class Calendar(Meeting initial)
    {
        public Meeting Current { get; private set; } = initial;
        public int Writes { get; private set; }

        public Outcome Apply(Move move, Approval grant, Context host,
            Skip omit = Skip.None)
        {
            if (omit != Skip.Actor && host.Caller != grant.Organizer)
                return Outcome.Denied;
            if (omit != Skip.Owner && Current.Owner != grant.Organizer)
                return Outcome.Denied;
            if (omit != Skip.Permission && !host.CanEdit)
                return Outcome.Denied;

            if (grant.Answer != Reply.Yes)
                return grant.Answer switch
                {
                    Reply.No => Outcome.Rejected,
                    Reply.Canceled => Outcome.Canceled,
                    _ => Outcome.Pending
                };
            if (omit != Skip.Window)
            {
                if (host.Now < grant.From) return Outcome.Early;
                if (host.Now >= grant.Until) return Outcome.Expired;
            }
            if (move.Id != Current.Id || omit != Skip.Terms && move != grant.Proposal)
                return Outcome.Changed;
            if (omit != Skip.Version && Current.Version != move.Version)
                return Outcome.Stale;

            Current = Current with
            {
                Room = move.Room, Start = move.Start, Guest = move.Guest,
                Version = checked(Current.Version + 1)
            };
            Writes++;
            return Outcome.Applied;
        }
    }

    private static string Observe(Calendar calendar, Move move, Approval grant,
        Context host, Skip omit, Outcome expected)
    {
        var before = calendar.Current;
        int writes = calendar.Writes;
        var actual = calendar.Apply(move, grant, host, omit);
        bool success = expected == Outcome.Applied;
        var after = success ? before with
        {
            Room = move.Room, Start = move.Start, Guest = move.Guest,
            Version = before.Version + 1
        } : before;
        Check(actual == expected && calendar.Current == after &&
              calendar.Writes == writes + (success ? 1 : 0));
        return $"{actual}/{calendar.Current.Room}/v{calendar.Current.Version}" +
               $"/{calendar.Writes}";
    }

    private static void Pair(string label, Skip omit, Outcome expected,
        Move? move = null, Context? host = null, Meeting? initial = null)
    {
        string Run(Skip skip, Outcome want) =>
            Observe(new Calendar(initial ?? Cedar), move ?? Birch, Yes,
                host ?? Alex, skip, want);
        string left = Run(omit, Outcome.Applied);
        string right = Run(Skip.None, expected);
        Console.WriteLine($"{label,-16} {left,-21} {right}");
    }

    private static void Compare(string mode)
    {
        Console.WriteLine("Input            omit one guard        all guards");
        Console.WriteLine("                 outcome / room / version / writes");
        switch (mode)
        {
            case "default":
                Pair("unchanged", Skip.Terms, Outcome.Applied);
                Pair("room Oak", Skip.Terms, Outcome.Changed, Birch with { Room = "Oak" });
                Pair("start 14:00", Skip.Terms, Outcome.Changed,
                    Birch with { Start = Birch.Start.AddHours(1) });
                Pair("guest Lee", Skip.Terms, Outcome.Changed, Birch with { Guest = "Lee" });
                break;
            case "authority":
                Pair("Alex may edit", Skip.Permission, Outcome.Applied);
                Pair("revoked", Skip.Permission, Outcome.Denied,
                    host: Alex with { CanEdit = false });
                Pair("caller Sam", Skip.Actor, Outcome.Denied,
                    host: Alex with { Caller = "Sam" });
                break;
            case "exercise":
                Pair("owner Alex", Skip.Owner, Outcome.Applied);
                Pair("owner Sam", Skip.Owner, Outcome.Denied,
                    initial: Cedar with { Owner = "Sam" });
                break;
            case "window":
                foreach (int minutes in new[] { -1, 0, 9, 10, 11 })
                {
                    var at = Nine.AddMinutes(minutes);
                    var result = minutes switch
                    {
                        -1 => Outcome.Early, 0 or 9 => Outcome.Applied, _ => Outcome.Expired
                    };
                    Pair($"{at:HH:mm}", Skip.Window, result, host: Alex with { Now = at });
                }
                break;
            default: throw new ArgumentException(mode);
        }
    }

    private static string Display(Meeting old, Move next, bool detailed)
    {
        string destination = $"{next.Room} {next.Start:HH:mm}";
        if (!detailed) return destination;
        return $"{old.Id} v{old.Version} {old.Room} {old.Start:HH:mm} -> " +
               $"{destination} | {old.Guest} -> {next.Guest}";
    }

    private static void Preview()
    {
        Console.WriteLine("UTC   destination   inspected move and affected guest");
        foreach (var move in new[] { Birch, Birch with { Guest = "Lee" },
                                     Birch with { Room = "Oak" } })
        {
            string shortText = Display(Cedar, move, false);
            string full = Display(Cedar, move, true);
            Check((shortText == Display(Cedar, Birch, false)) == (move.Room == "Birch"));
            Check((full == Display(Cedar, Birch, true)) == (move == Birch));
            Console.WriteLine($"D1    {shortText,-13} {full}");
        }
    }

    private static void Outcomes()
    {
        Console.WriteLine("Answer     Boolean   reason      writes");
        foreach (var (answer, expected) in new[]
        {
            (Reply.Pending, Outcome.Pending), (Reply.No, Outcome.Rejected),
            (Reply.Canceled, Outcome.Canceled), (Reply.Yes, Outcome.Applied)
        })
        {
            var calendar = new Calendar(Cedar);
            var grant = Yes with { Answer = answer };
            var reason = calendar.Apply(Birch, grant, Alex);
            bool applied = reason == Outcome.Applied;
            Check(reason == expected && applied == (answer == Reply.Yes));
            Check(calendar.Writes == (applied ? 1 : 0));
            Check(calendar.Current == (applied
                ? Cedar with { Version = 8, Room = "Birch", Start = Birch.Start }
                : Cedar));
            Console.WriteLine($"{answer,-10} {applied,-9} {reason,-11} {calendar.Writes}");
        }
    }

    private static void Replay()
    {
        var a = new Calendar(Cedar);
        var b = new Calendar(Cedar);
        Console.WriteLine("Attempt    omit version          check version");
        Console.WriteLine("           outcome / room / version / total writes");
        for (int i = 1; i <= 2; i++)
        {
            var first = Observe(a, Birch, Yes, Alex, Skip.Version, Outcome.Applied);
            var second = Observe(b, Birch, Yes, Alex, Skip.None,
                i == 1 ? Outcome.Applied : Outcome.Stale);
            Console.WriteLine($"{i,-10} {first,-21} {second}");
        }
        var oak = Cedar with { Room = "Oak", Version = 8 };
        string weak = Observe(new Calendar(oak), Birch, Yes, Alex, Skip.Version,
            Outcome.Applied);
        string strong = Observe(new Calendar(oak), Birch, Yes, Alex, Skip.None,
            Outcome.Stale);
        Console.WriteLine($"Fresh Oak  {weak,-21} {strong}");
    }

    private sealed record Entry(string MeetingId, int Before, int After,
        string Actor, Outcome Reason, int Writes);
    private sealed record Verbose(Entry Decision, string Conversation);

    private static void Audit()
    {
        const string privateText = "Private fixture text";
        Console.WriteLine("Full log       decision only          writes   text full/lean");
        foreach (bool permitted in new[] { true, false })
        {
            var calendar = new Calendar(Cedar);
            var context = Alex with { CanEdit = permitted };
            var result = calendar.Apply(Birch, Yes, context);
            var row = new Entry(Cedar.Id, Cedar.Version, calendar.Current.Version,
                context.Caller, result, calendar.Writes);
            var full = new Verbose(row, privateText);
            string rich = System.Text.Json.JsonSerializer.Serialize(full);
            string lean = System.Text.Json.JsonSerializer.Serialize(row);
            Check(rich.Contains(privateText) && !lean.Contains(privateText));
            Check(System.Text.Json.JsonSerializer.Deserialize<Entry>(lean) == full.Decision);
            Check(row == (permitted ? new Entry("D1", 7, 8, "Alex", Outcome.Applied, 1)
                                    : new Entry("D1", 7, 7, "Alex", Outcome.Denied, 0)));
            Console.WriteLine($"{full.Decision.Reason,-14} {row.MeetingId} {row.Actor} " +
                $"{row.Before}->{row.After} {row.Reason,-9} {row.Writes,-8} yes/no");
        }
    }

    private static void Round()
    {
        var from = Nine.AddHours(4);
        var grant = Yes with { From = from, Until = from.AddMinutes(5) };
        var calendar = new Calendar(Cedar);
        var uncheckedTerms = new Calendar(Cedar);
        Console.WriteLine("UTC    ask  stored version only     stored + approved");
        Console.WriteLine("            outcome / room / version / total writes");
        foreach (var (offset, version, expected) in new[]
        {
            (-1, 7, Outcome.Early), (0, 7, Outcome.Applied),
            (3, 7, Outcome.Stale), (4, 8, Outcome.Changed), (5, 7, Outcome.Expired)
        })
        {
            var at = from.AddMinutes(offset);
            var host = Alex with { Now = at };
            var move = Birch with { Version = version };
            var left = Observe(uncheckedTerms, move, grant, host, Skip.Terms,
                version == 8 ? Outcome.Applied : expected);
            var right = Observe(calendar, move, grant, host, Skip.None, expected);
            Console.WriteLine($"{at:HH:mm}  v{version}   {left,-23} {right}");
        }
        Check(uncheckedTerms.Writes == 2 && calendar.Writes == 1);
    }

    public static void Run(string mode)
    {
        switch (mode)
        {
            case "preview": Preview(); break;
            case "outcomes": Outcomes(); break;
            case "audit": Audit(); break;
            case "replay": Replay(); break;
            case "round": Round(); break;
            default: Compare(mode); break;
        }
    }

    private static void Check(bool value)
    {
        if (!value) throw new InvalidOperationException("Unexpected approval trace.");
    }
}
