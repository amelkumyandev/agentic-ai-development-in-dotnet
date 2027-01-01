internal static class Delegation
{
    private sealed record Move(string Id, int Version, string Room, int Hour);
    private static readonly Move First = new("D1", 7, "Birch", 13);
    private static readonly Move Second = new("D2", 4, "Oak", 14);

    // Both moves belong to the same organizer and have the same validity interval.
    private static readonly HashSet<Move> Approved = [First, Second];

    private static bool Allowed(Move item, bool exact)
    {
        if (exact) return Approved.Contains(item);
        return Approved.Any(a => a.Id == item.Id && a.Version == item.Version)
            && Approved.Any(a => a.Room == item.Room)
            && Approved.Any(a => a.Hour == item.Hour);
    }

    private sealed class Desk
    {
        public string D1 { get; private set; } = "Cedar";
        public string D2 { get; private set; } = "Cedar";
        public int Writes { get; private set; }

        private void Write(Move item)
        {
            if (item.Id == "D1") D1 = item.Room;
            else D2 = item.Room;
            Writes++;
        }

        public string Submit(Move[] items, bool preflight)
        {
            if (items.Select(m => m.Id).Distinct().Count() != items.Length)
                return "Duplicate";
            if (preflight && items.Any(m => !Allowed(m, true))) return "Review";
            foreach (var item in items)
            {
                if (!Allowed(item, true)) return "Review";
                Write(item);
            }
            return "Saved";
        }
    }

    public static void Run(string mode)
    {
        if (mode == "pairs")
        {
            Console.WriteLine("D1 v7 proposal     separate fields    complete move");
            Compare(First, true, true);
            Compare(First with { Hour = 14 }, true, false);
            Compare(First with { Room = "Oak" }, true, false);
            Compare(First with { Room = "Pine" }, false, false);
        }
        else if (mode == "batch")
        {
            Console.WriteLine("Case          one by one               check whole batch");
            Console.WriteLine("              reply / D1 / D2 / writes");
            var swap = Second with { Room = "Birch" };
            const string both = "Saved/Birch/Oak/2";
            const string none = "Review/Cedar/Cedar/0";
            Pair("original", [First, Second], both, both);
            Pair("last bad", [First, swap], "Review/Birch/Cedar/1", none);
            Pair("first bad", [swap, First], none, none);
            Pair("duplicate", [First, First], "Duplicate/Cedar/Cedar/0",
                "Duplicate/Cedar/Cedar/0");
        }
        else throw new ArgumentException(mode);
    }

    private static void Compare(Move item, bool weak, bool strong)
    {
        bool a = Allowed(item, false), b = Allowed(item, true);
        if ((a, b) != (weak, strong)) throw new InvalidOperationException();
        Console.WriteLine($"{item.Room,-6} {item.Hour}:00       {a,-18} {b}");
    }

    private static void Pair(string label, Move[] items, string left, string right)
    {
        string Submit(bool preflight)
        {
            var desk = new Desk();
            string reply = desk.Submit(items, preflight);
            return $"{reply}/{desk.D1}/{desk.D2}/{desk.Writes}";
        }

        string a = Submit(false), b = Submit(true);
        if (a != left || b != right) throw new InvalidOperationException(label);
        Console.WriteLine($"{label,-13} {a,-24} {b}");
    }
}
