static class Comparison
{
    static readonly Move M7 = new("M7", "D1", 7, "Birch", new(13, 0));
    static readonly Move M8 = new("M8", "D1", 7, "Oak", new(14, 0));
    static readonly Meeting Birch = new("D1", 8, "Birch", new(13, 0));

    static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Unexpected outcome");
    }

    public static void Starter()
    {
        foreach (bool keep in new[] { false, true })
        {
            var book = new BookingService(retain: keep);
            var host = new Host(book);
            var first = host.Send(M7, Fault.AfterCommit);
            var lookup = host.Reconcile(M7);
            var retry = host.Send(M7, Fault.None);
            Check(first == Status.Unknown && book.Current == Birch);
            Check(book.Writes == 1 && book.Receipts == (keep ? 1 : 0));
            Check(lookup == (keep ? Status.Committed : Status.Unknown));
            Check(retry == (keep ? Status.Committed : Status.Stale));
            Console.WriteLine($"Receipts {book.Receipts} | first {first}" +
                $" | lookup {lookup} | replay {retry}");
            Console.WriteLine($"{book.Current.Room} v{book.Current.Version}" +
                $" | writes {book.Writes}");
        }
    }

    public static void Version()
    {
        foreach (bool guard in new[] { false, true })
        {
            Check(new BookingService(guard: guard).Apply(M7)
                == Status.Committed);
            var book = new BookingService(guard: guard);
            Check(book.Apply(M8) == Status.Committed);
            var result = book.Apply(M7);
            Check(result == (guard ? Status.Stale : Status.Committed));
            Check(book.Lookup(M7) == result && book.Receipts == 2);
            var oak = new Meeting("D1", 8, "Oak", new(14, 0));
            Check(book.Current == (guard ? oak : Birch with { Version = 9 }));
            Check(book.Writes == (guard ? 1 : 2));
            Console.WriteLine($"Guard {guard} | M7 {result}" +
                $" | {book.Current.Room} | writes {book.Writes}");
        }
    }

    static string Occupants(bool reserve, bool overlap)
    {
        var slots = new HashSet<(string, TimeOnly)>();
        var admitted = new List<string>();
        var second = M7 with { Id = "M9", MeetingId = "D2" };
        if (!overlap) second = second with { Start = new(14, 0) };
        // Both requests see their own version 7 and an empty calendar.
        foreach (var move in new[] { M7, second })
        {
            bool fresh = slots.Add((move.Room, move.Start));
            if (reserve && !fresh) continue;
            admitted.Add(move.MeetingId);
        }
        return string.Join(",", admitted);
    }

    public static void Room()
    {
        string check = Occupants(false, true);
        string reserve = Occupants(true, true);
        Check(check == "D1,D2" && reserve == "D1");
        Check(Occupants(true, false) == "D1,D2");
        Check(Occupants(false, false) == "D1,D2");
        Console.WriteLine($"Same slot | read {check} | reserve {reserve}");
        Console.WriteLine("Separate slots | both admit D1,D2");
    }

    static int Attempts(bool stable, bool retry)
    {
        var book = new BookingService(guard: false);
        Check(book.Apply(M7) == Status.Committed);
        var again = stable ? M7 : M7 with { Id = "retry" };
        if (retry) Check(book.Apply(again) == Status.Committed);
        Check(book.Current.Room == "Birch" && book.Receipts == book.Writes);
        return book.Writes;
    }

    public static void Key()
    {
        int fresh = Attempts(false, true);
        int same = Attempts(true, true);
        Check(fresh == 2 && same == 1);
        Check(Attempts(false, false) == 1 && Attempts(true, false) == 1);
        Console.WriteLine($"Retry | fresh ID {fresh} writes | same ID {same}");
        Console.WriteLine("One send | one write either way | version guard off");
    }

    public static void Exercise()
    {
        foreach (bool bind in new[] { false, true })
        {
            var book = new BookingService(bind: bind);
            Check(book.Apply(M7) == Status.Committed);
            var other = M7 with { Room = "Oak" };
            var answer = book.Apply(other);
            Check(answer == (bind ? Status.Conflict : Status.Committed));
            Check(book.Lookup(other) == answer);
            Check(book.Apply(M7) == Status.Committed);
            Check(book.Current == Birch && book.Writes == 1);
            Check(book.Receipts == 1);
            Console.WriteLine($"Bound {bind} | M7 Oak {answer}" +
                $" | actual {book.Current.Room} | writes {book.Writes}");
        }
    }

    public static void Loss()
    {
        foreach (var fault in Enum.GetValues<Fault>())
        {
            var book = new BookingService();
            var host = new Host(book);
            var first = host.Send(M7, fault);
            var seen = host.Reconcile(M7);
            bool missing = fault == Fault.BeforeDelivery;
            Check(first == (fault == Fault.None
                ? Status.Committed : Status.Unknown));
            Check(seen == (missing ? Status.Unknown : Status.Committed));
            Check(book.Writes == (missing ? 0 : 1));
            Console.WriteLine($"{fault} | {first} -> {seen}" +
                $" | writes {book.Writes}");
            if (seen == Status.Unknown)
                Check(host.Send(M7, Fault.None) == Status.Committed);
            Check(book.Current == Birch && book.Writes == 1);
            Check(book.Receipts == 1);
        }
        Console.WriteLine("After recovery | all Birch at 13:00 | one write");
    }

    public static void Pending()
    {
        foreach (bool pause in new[] { false, true })
        {
            var book = new BookingService();
            var host = new Host(book, pause);
            Check(host.Send(M7, Fault.BeforeDelivery) == Status.Unknown);
            Check(host.Reconcile(M7) == Status.Unknown);
            Check(book.Writes == 0 && book.Receipts == 0);
            var next = host.Send(M8, Fault.None);
            var late = book.Apply(M7);
            Check(next == (pause ? Status.Paused : Status.Committed));
            Check(late == (pause ? Status.Committed : Status.Stale));
            Check(host.Reconcile(M7) == late && book.Writes == 1);
            Check(book.Current.Room == (pause ? "Birch" : "Oak"));
            Console.WriteLine($"M8 {next} | late M7 {late}" +
                $" | {book.Current.Room} | writes {book.Writes}");
        }
    }

    public static void Consent()
    {
        foreach (bool recheck in new[] { false, true })
        {
            var book = new BookingService();
            var host = new Host(book);
            Check(host.Send(M7, Fault.BeforeDelivery) == Status.Unknown);
            bool original = true, current = false;
            bool allowed = recheck ? current : original;
            var answer = host.Send(M7, Fault.None, allowed);
            Check(answer == (recheck ? Status.Denied : Status.Committed));
            Check(book.Writes == (recheck ? 0 : 1));
            Console.WriteLine($"Check expiry {recheck} | {answer}" +
                $" | writes {book.Writes}");
        }
        var saved = new Host(new BookingService());
        Check(saved.Send(M7, Fault.AfterCommit) == Status.Unknown);
        Check(saved.Reconcile(M7) == Status.Committed);
        Console.WriteLine("Read permission retained | existing M7 Committed");
    }

    public static void Report()
    {
        foreach (bool ours in new[] { false, true })
        {
            var book = new BookingService();
            var winner = ours ? M7 : M7 with { Id = "M9" };
            Check(book.Apply(winner) == Status.Committed);
            Check(book.Current == Birch && book.Writes == 1);
            var inferred = book.Current == Birch
                ? Status.Committed : Status.Unknown;
            var verified = book.Lookup(M7);
            Check(inferred == Status.Committed);
            Check(verified == (ours ? Status.Committed : Status.Unknown));
            Console.WriteLine($"{winner.Id} wrote | room says {inferred}" +
                $" | M7 receipt {verified}");
        }
    }

    static string WriteTimes(bool sliding, int[] arrivals)
    {
        int expires = 0;
        var writes = new List<int>();
        foreach (int minute in arrivals)
        {
            bool fresh = minute >= expires;
            if (fresh) writes.Add(minute);
            if (fresh || sliding) expires = minute + 10;
        }
        return string.Join(",", writes);
    }

    public static void Round()
    {
        int[] arrivals = [0, 9, 10, 19];
        string fixedWindow = WriteTimes(false, arrivals);
        string sliding = WriteTimes(true, arrivals);
        Check(fixedWindow == "0,10" && sliding == "0");
        Check(WriteTimes(false, [0, 10]) == "0,10");
        Check(WriteTimes(true, [0, 10]) == "0,10");
        Console.WriteLine($"Write minutes | fixed {fixedWindow} | sliding {sliding}");
        Console.WriteLine("No intervening replay | both write at 0 and 10");
    }
}
