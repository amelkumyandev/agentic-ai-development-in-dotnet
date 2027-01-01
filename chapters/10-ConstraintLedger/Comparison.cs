static class Comparison
{
    public static void Run(
        Turn[] history, TimeOnly[] slots, Func<IEnumerable<Turn>, Deadline> recover)
    {
        // The directory is authoritative for availability only.
        Turn[] revised = [.. history,
            new("T5", Speaker.Directory, "Open before four.", new(16, 0))];

        var latest = revised.Last(t => t.Before.HasValue);
        var anySource = slots.Where(t => t < latest.Before).ToArray();
        var confirmed = recover(revised);
        var organizer = slots.Where(t => t < confirmed.Before).ToArray();

        if (latest.Id != "T5" || confirmed != new Deadline(new(15, 0), "U1")
            || !anySource.SequenceEqual([new TimeOnly(14, 30), new(15, 0)])
            || !organizer.SequenceEqual([new TimeOnly(14, 30)]))
            throw new InvalidOperationException("Deadline provenance changed.");
        Console.WriteLine($"Latest time {latest.Id} -> {anySource.Length} slots" +
            $" | Organizer {confirmed.Source} -> {organizer.Length} slot");

        // If the trusted turn was discarded, the tail cannot restore it.
        try
        {
            recover(revised.TakeLast(3));
        }
        catch (InvalidOperationException ex)
            when (ex.Message == "Ask the organizer for the deadline.")
        {
            Console.WriteLine("Only the last three turns -> ask the organizer");
            return;
        }
        throw new InvalidOperationException("Accepted an unconfirmed deadline.");
    }
}
