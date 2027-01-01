// This local model checks the proposed item layout. No Azure calls.
static class Partition
{
    record Item(string Container, string Key, string Id);

    static (string Room, int Events) Save(Item pending, bool fail)
    {
        var booking = new Item("Moves", "D1", "booking");
        bool together = pending.Container == booking.Container &&
                        pending.Key == booking.Key;
        if (fail)
            return (together ? "Cedar" : "Birch", 0);

        return ("Birch", 1);
    }

    public static void Batch()
    {
        var local = new Item("Moves", "D1", "event-M7");
        var split = local with { Key = "Queue" };
        var other = local with { Container = "Events" };
        var separate = Save(split, true);
        var grouped = Save(local, true);
        if (Save(local, false) != ("Birch", 1) ||
            Save(split, false) != ("Birch", 1) ||
            separate != ("Birch", 0) || grouped != ("Cedar", 0) ||
            Save(other, true) != separate)
            throw new InvalidOperationException("Wrong batch boundary");

        Console.WriteLine("batch | local model | event write fails");
        Console.WriteLine($"split {separate} | one batch {grouped}");
        Console.WriteLine("Healthy | Birch and 1 event in both");
        Console.WriteLine("Same D1 in another container | Birch and 0");
    }

    static (int Calls, int Keys, int Cursor) Send(bool stable, bool lost)
    {
        string[] events = ["D1-M7", "D1-M8"];
        var seen = new HashSet<string>();
        int calls = 0, cursor = 0;
        while (cursor < events.Length)
        {
            string id = events[cursor];
            calls++;
            seen.Add(stable ? id : $"{id}-{calls}");
            if (lost && calls == 1)
                continue;

            cursor++;
        }
        return (calls, seen.Count, cursor);
    }

    public static void Identity()
    {
        var attempt = Send(false, true);
        var stable = Send(true, true);
        if (Send(false, false) != (2, 2, 2) ||
            Send(true, false) != (2, 2, 2) ||
            attempt != (3, 3, 2) || stable != (3, 2, 2))
            throw new InvalidOperationException("Wrong relay keys");

        Console.WriteLine("identity | first acknowledgment lost");
        Console.WriteLine($"Attempt keys {attempt.Keys} | " +
            $"stable keys {stable.Keys} | calls {stable.Calls}");
        Console.WriteLine($"Next position {stable.Cursor} in both");
        Console.WriteLine("Healthy | 2 calls and 2 keys in both");
    }
}
