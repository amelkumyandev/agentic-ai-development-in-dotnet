static class Saga
{
    sealed record Slot(string Room, TimeOnly Start);
    sealed record Receipt(string Id, string Meeting, Slot From, Slot To,
        int Version, string? Corrects = null);

    static readonly Slot Old = new("Cedar", new(15, 0));
    static readonly Slot New = new("Birch", new(13, 0));
    static readonly Receipt Move = new("M7", "D1", Old, New, 8);
    static readonly Receipt Back = new("C7", "D1", New, Old, 9, "M7");

    enum Policy { CachedSlot, CurrentSlot, CheckNotice }
    enum Outcome { Complete, Restored, Review }

    sealed class Calendar
    {
        public List<Receipt> History { get; } = [];
        public Slot Current { get; private set; } = Old;
        public int Version { get; private set; } = 7;
        public Slot? Other { get; set; }

        public bool Free(Slot slot) => Other != slot && Current != slot;

        // One uninterrupted service operation in this scripted calendar.
        public bool Apply(Receipt change, bool checkSlot)
        {
            if (Version + 1 != change.Version || Current != change.From)
                return false;
            if (checkSlot && !Free(change.To)) return false;
            Current = change.To;
            Version = change.Version;
            History.Add(change);
            return true;
        }
    }

    sealed record Result(Outcome Reply, string Room, int Version,
        string Receipts, int Claims, int Notices, int Reviews);

    static Result Run(Policy policy, bool taken = false,
        bool notified = false, bool equipmentFailed = true)
    {
        var calendar = new Calendar();
        var delivered = new List<Slot>();
        var reviews = new List<Receipt>();
        Check(calendar.Apply(Move, true));
        if (notified) delivered.Add(calendar.Current);

        bool wasFree = calendar.Free(Old);
        if (taken) calendar.Other = Old; // D2 books the released slot.
        var reply = Outcome.Complete;
        if (equipmentFailed)
        {
            bool blocked = policy == Policy.CheckNotice && delivered.Any();
            if (!blocked && wasFree &&
                calendar.Apply(Back, policy != Policy.CachedSlot))
                reply = Outcome.Restored;
            else
            {
                reviews.Add(Move);
                reply = Outcome.Review;
            }
        }

        Check(calendar.Other == (taken ? Old : null));
        Check(calendar.History[0] == Move);
        Check(calendar.Current == calendar.History[^1].To);
        if (calendar.History.Count == 2) Check(calendar.History[1] == Back);
        Check(delivered.All(s => s == New) && reviews.All(r => r == Move));
        int claims = (calendar.Current == Old ? 1 : 0)
            + (calendar.Other == Old ? 1 : 0);
        return new(reply, calendar.Current.Room, calendar.Version,
            string.Join("+", calendar.History.Select(r => r.Id)),
            claims, delivered.Count, reviews.Count);
    }

    static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Saga result");
    }

    static readonly Result Returned =
        new(Outcome.Restored, "Cedar", 9, "M7+C7", 1, 0, 0);

    public static void Restore()
    {
        var early = Run(Policy.CachedSlot, taken: true);
        var current = Run(Policy.CurrentSlot, taken: true);
        Check(early == (Returned with { Claims = 2 }));
        Check(current == new Result(Outcome.Review, "Birch", 8,
            "M7", 1, 0, 1));
        Policy[] plans = [Policy.CachedSlot, Policy.CurrentSlot];
        foreach (var plan in plans)
        {
            Check(Run(plan) == Returned);
            Check(Run(plan, equipmentFailed: false) ==
                new Result(Outcome.Complete, "Birch", 8, "M7", 0, 0, 0));
        }

        Console.WriteLine("Cedar 15:00 after equipment failure");
        Console.WriteLine($"D2 booked | cached claims {early.Claims}" +
            $" | current {current.Claims} {current.Reply}");
        Console.WriteLine($"D1 now    | {early.Room} v{early.Version}" +
            $" {early.Receipts} | {current.Room} v{current.Version} M7");
        Console.WriteLine("Free      | both Cedar v9 M7+C7, one claim");
        Console.WriteLine("No failure | both Birch v8 M7");
    }

    public static void Compensate()
    {
        var room = Run(Policy.CurrentSlot, notified: true);
        var notice = Run(Policy.CheckNotice, notified: true);
        Check(room == (Returned with { Notices = 1 }));
        Check(notice == new Result(Outcome.Review, "Birch", 8,
            "M7", 0, 1, 1));
        Check(Run(Policy.CurrentSlot) == Returned);
        Check(Run(Policy.CheckNotice) == Returned);
        Check(Run(Policy.CheckNotice, taken: true) ==
            new Result(Outcome.Review, "Birch", 8, "M7", 1, 0, 1));

        Console.WriteLine("Birch notice already delivered, Cedar free");
        Console.WriteLine($"Room only {room.Room} | notice {notice.Room}" +
            $" {notice.Reply}");
        Console.WriteLine($"Receipts  {room.Receipts} | {notice.Receipts}");
        Console.WriteLine($"Birch notices {room.Notices}/{notice.Notices}" +
            $" | reviews {room.Reviews}/{notice.Reviews}");
        Console.WriteLine("No notice | both restore Cedar v9 M7+C7");
    }
}
