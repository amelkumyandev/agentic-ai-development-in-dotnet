internal enum Speaker { Organizer, Directory }
internal sealed record Turn(int Seq, string Id, Speaker Who, string Text,
    TimeOnly? Before = null);
internal sealed record Deadline(TimeOnly Before, string Source);
internal sealed record Summary(string Id, TimeOnly? Before, string? Source,
    bool Required = true);

internal static class Comparison
{
    internal static Turn[] History() =>
    [
        new(1, "U1", Speaker.Organizer, "Start before three.", new(15, 0)),
        new(2, "T1", Speaker.Directory, "Cedar is booked."),
        new(3, "U2", Speaker.Organizer, "Try Birch."),
        new(4, "T2", Speaker.Directory, "Birch has a board."),
        new(5, "T3", Speaker.Directory, "Open at 14:30 and 15:00."),
        new(6, "U3", Speaker.Organizer, "Check Oak too."),
        new(7, "T4", Speaker.Directory, "Oak is closed.")
    ];

    internal static Deadline? Recover(IEnumerable<Turn> turns)
    {
        var row = turns.Where(t => t.Who == Speaker.Organizer &&
            t.Before.HasValue).MaxBy(t => t.Seq);
        return row?.Before is TimeOnly time ? new(time, row.Id) : null;
    }

    internal static TimeOnly[] Starts(TimeOnly? before) =>
        new TimeOnly[] { new(14, 30), new(15, 0) }
            .Where(t => before is null || t < before).ToArray();

    internal static string Show(TimeOnly? before) =>
        string.Join(",", Starts(before).Select(t => t.ToString("HH:mm")));

    internal static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Unexpected result.");
    }

    public static void Run(string mode)
    {
        var history = History();
        var rule = Recover(history)!;
        Check(rule == new Deadline(new(15, 0), "U1"));
        Summary good = new("S1", new(15, 0), "U1");
        Summary lost = new("S2", null, null);
        switch (mode)
        {
            case "default":
                Console.WriteLine("Draft   proposed       restored from U1");
                foreach (var s in new[] { good, lost })
                {
                    string proposal = Show(s.Before);
                    Console.WriteLine($"{s.Id,-8}{proposal,-15}{Show(rule.Before)}");
                    Check(proposal == (s == good ? "14:30" : "14:30,15:00"));
                }
                Check(Show(rule.Before) == "14:30");
                var first = new[] { good, lost }.First(s => s.Before != rule.Before);
                Console.WriteLine($"First mismatch {first.Id}. Restored {rule.Source}.");
                Check(first == lost);
                break;
            case "drift":
                Console.WriteLine("Change    proposed      test     restored");
                Explain("same", good, "ok");
                Explain("omitted", lost, "missing");
                Explain("replaced", good with { Before = new(16, 0) }, "time");
                Explain("softened", good with { Required = false }, "force");
                break;
            case "window":
                Window(history[..3], good, ("U1", "U1", "U1"));
                Window(history, good, ("ask", "U1", "U1"));
                Window(history, lost, ("ask", "ask", "U1"));
                Window(history[1..], lost, ("ask", "ask", "ask"));
                break;
            case "source":
                Trace(good, history, true);
                Trace(good with { Source = "U2" }, history, false);
                Trace(good with { Before = new(16, 0) }, history, false);
                Trace(good, history[1..], false);
                var t6 = new Turn(10, "T6", Speaker.Directory, "Open.", new(15, 0));
                Trace(good with { Source = "T6" }, [.. history, t6], false);
                break;
        }

        void Explain(string name, Summary draft, string expected)
        {
            var test = draft.Before is null ? "missing" :
                draft.Before != rule.Before ? "time" : !draft.Required ? "force" : "ok";
            string slots = Show(draft.Required ? draft.Before : null);
            Console.WriteLine($"{name,-10}{slots,-14}{test,-9}{Show(rule.Before)}");
            Check(test == expected && slots ==
                (test == "ok" ? "14:30" : "14:30,15:00"));
        }
    }

    private static void Window(Turn[] turns, Summary draft,
        (string, string, string) expected)
    {
        var tail = Recover(turns.TakeLast(3))?.Source ?? "ask";
        var text = draft.Source ?? "ask";
        var selected = Recover(turns)?.Source ?? "ask";
        Console.WriteLine($"{turns[0].Id}..{turns[^1].Id} {draft.Id}" +
            $"  tail {tail,-4} summary {text,-4} select {selected}");
        Check((tail, text, selected) == expected);
    }

    private static void Trace(Summary draft, Turn[] file, bool expected)
    {
        var hit = file.SingleOrDefault(t => t.Id == draft.Source);
        bool verified = hit?.Who == Speaker.Organizer && draft.Required &&
            draft.Before.HasValue && hit.Before == draft.Before;
        Console.WriteLine($"{draft.Source} {draft.Before:HH:mm}  " +
            $"found {hit is not null,-6} supported {verified}");
        Check(verified == expected);
    }
}
