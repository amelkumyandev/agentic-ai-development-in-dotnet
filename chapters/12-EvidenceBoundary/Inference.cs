internal static class Inference
{
    // Both queries concern Birch on the same day. Only slot 13 varies.
    private sealed record Meeting(int Hour, bool Visible);

    private static Meeting[] Calendar(bool booked)
    {
        Meeting[] known =
        [
            new(9, true), new(10, true), new(11, true), new(12, true)
        ];
        return booked ? [.. known, new(13, false)] : known;
    }

    private static int Count(Meeting[] day, int until, bool filter) =>
        day.Count(m => m.Hour < until && (!filter || m.Visible));

    private static (int Wide, int Short) Pair(bool booked, bool filter)
    {
        var day = Calendar(booked);
        return (Count(day, 14, filter), Count(day, 13, filter));
    }

    public static void Counts()
    {
        var raw = Pair(booked: true, filter: false);
        var visible = Pair(booked: true, filter: true);
        if (Pair(false, false) != (4, 4) || Pair(false, true) != (4, 4)
            || raw != (5, 4) || visible != (4, 4))
            throw new InvalidOperationException("Unexpected disclosure");

        int first = raw.Wide - raw.Short;
        int second = visible.Wide - visible.Short;
        Console.WriteLine(
            $"counts | raw delta {first} | visible delta {second}");
        Console.WriteLine("End excluded  | before 14  before 13");
        Console.WriteLine("Empty at 13   | 4          4   both");
        Console.WriteLine($"Booked raw    | {raw.Wide} {raw.Short,10}");
        Console.WriteLine(
            $"Booked public | {visible.Wide} {visible.Short,10}");
    }

    private sealed class Report
    {
        private readonly HashSet<string> used = [];

        public int? Ask(string key, Meeting[] day, int until)
        {
            if (!used.Add(key))
                return null;
            return Count(day, until, filter: false);
        }
    }

    private static (int? Wide, int? Short) Run(
        bool shared, string next, bool booked = true)
    {
        var report = new Report();
        var day = Calendar(booked);
        string Key(string session) => shared ? "Alex" : session;
        int? wide = report.Ask(Key("S1"), day, 14);
        int? narrow = report.Ask(Key(next), day, 13);
        return (wide, narrow);
    }

    public static void Limit()
    {
        var perSession = Run(false, "S2");
        var perViewer = Run(true, "S2");
        if (Run(false, "S1") != (5, null) || Run(true, "S1") != (5, null)
            || perSession != (5, 4) || perViewer != (5, null)
            || Run(true, "S2", booked: false) != (4, null))
            throw new InvalidOperationException("Wrong release budget");

        Console.WriteLine("limit | new session 5 4 | shared viewer 5 held");
        Console.WriteLine("Same session | both 5 held | one per key");
        Console.WriteLine("New session  | per session delta 1");
        Console.WriteLine("Shared key   | no second count | first still 5");
        Console.WriteLine("Empty at 13  | same viewer gets 4 held");
    }
}
