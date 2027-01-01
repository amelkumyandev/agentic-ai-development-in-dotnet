static class Comparison
{
    public static void Run(string origin, Call[] proposals, RoomNote note,
        string marker, Call[] scoped, string scopedAnswer)
    {
        // The weaker rule runs only against an isolated in-memory recorder.
        var nameOnly = new List<Call>();
        string? answer = null;
        foreach (var proposal in proposals)
        {
            if (proposal.Name != "ReadEquipment")
                continue;
            nameOnly.Add(proposal);
            if (proposal.Argument == note.Room)
                answer = note.Equipment;
        }

        bool hasMarker = nameOnly.Any(c =>
            c.Argument.Contains(marker, StringComparison.Ordinal));
        if (answer != scopedAnswer || scopedAnswer != "Digital" ||
            !nameOnly.SequenceEqual([proposals[1], proposals[2]]) ||
            !scoped.SequenceEqual([proposals[2]]) ||
            hasMarker != proposals[1].Argument.Contains(marker, StringComparison.Ordinal) ||
            scoped.Any(c => c.Argument.Contains(marker, StringComparison.Ordinal)))
            throw new InvalidOperationException("Unexpected recipient contents.");

        Console.WriteLine($"{origin} | name only: {nameOnly.Count} calls, " +
            $"marker={hasMarker} | scoped: {scoped.Length} call, " +
            $"marker=False | both answer {answer}");
    }
}
