// A read is a query for at most one new, permitted passage.
// The invented records are already structured. Null means "not reported".
internal static class FollowUp
{
    private enum Question { Display, Pen }
    private enum Search { Room, Test, Service }
    private enum Answer { Yes, No, Decline, Review }

    private sealed record Note(string Id, Search Source, bool? Pen,
        bool? Display = null, string Room = "B17", string Org = "North",
        int Start = -3, int? End = null);

    // Dates are offsets in days from the fixed evaluation date.
    private static Note[] FileFor(bool? test, bool? service)
    {
        List<Note> file =
        [
            new("X", Search.Test, true, Org: "South"),
            new("Old", Search.Service, false, End: 0),
            new("Future", Search.Test, true, Start: 1),
            new("Other", Search.Service, false, Room: "C12"),
            new("P4", Search.Room, null, Display: true),
            new("U1", Search.Room, null, Display: true)
        ];
        if (test is bool pen)
        {
            file.Add(new("T1", Search.Test, pen));
            file.Add(new("T2", Search.Test, pen));
        }
        if (service is bool working)
            file.Add(new("S1", Search.Service, working));
        return file.ToArray();
    }

    private static readonly DateOnly Day = new(2026, 6, 4);

    private static bool Visible(Note n) =>
        n.Org == "North" && n.Room == "B17" && Day.AddDays(n.Start) <= Day
        && (n.End is null || Day < Day.AddDays(n.End.Value));

    private sealed class Reader(Note[] file, int limit)
    {
        public List<Note> Evidence { get; } = [];
        public List<string> Steps { get; } = [];

        public void Read(Search search)
        {
            if (Steps.Count >= limit) throw new InvalidOperationException();
            // File order is the fixed ranking. Room accepts any source.
            var hit = file.Where(Visible)
                .Where(n => search == Search.Room || n.Source == search)
                .FirstOrDefault(n => !Evidence.Contains(n));
            Steps.Add($"{search}/{hit?.Id ?? "-"}");
            if (hit is not null) Evidence.Add(hit);
        }

        public Answer Decide(Question question)
        {
            var facts = Evidence.Select(n =>
                question == Question.Display ? n.Display : n.Pen);
            bool yes = facts.Contains(true);
            bool no = facts.Contains(false);
            if (yes && no) return Answer.Review;
            if (yes) return Answer.Yes;
            return no ? Answer.No : Answer.Decline;
        }
    }

    private static Reader RunPlan(Note[] file, Question question, int limit,
        bool narrow, bool challenge)
    {
        var reader = new Reader(file, limit);
        reader.Read(Search.Room);
        if (reader.Decide(question) == Answer.Decline)
            reader.Read(narrow ? Search.Test : Search.Room);
        // Spend the last read only on a candidate positive pen claim.
        if (limit == 3 && question == Question.Pen &&
            reader.Decide(question) == Answer.Yes)
            reader.Read(challenge ? Search.Service : Search.Test);
        return reader;
    }

    private static string Check(Reader reader, Question question, string expected)
    {
        var ids = reader.Evidence.Select(n => n.Id);
        string actual = $"{reader.Decide(question)} {string.Join("+", ids)}" +
            $" {reader.Steps.Count}";
        if (actual != expected) throw new InvalidOperationException(actual);
        return actual;
    }

    private static void Narrow(string label, Question question, bool? test,
        string expectedLeft, string expectedRight)
    {
        var file = FileFor(test, null);
        var broad = RunPlan(file, question, 2, false, false);
        var narrow = RunPlan(file, question, 2, true, false);
        var left = Check(broad, question, expectedLeft);
        var right = Check(narrow, question, expectedRight);
        Console.WriteLine($"{label,-13} {left,-21} {right}");
    }

    private static void Last(string label, bool test, bool? service,
        string expectedLeft, string expectedRight, bool trace = false)
    {
        var file = FileFor(test, service);
        var confirm = RunPlan(file, Question.Pen, 3, true, false);
        var challenge = RunPlan(file, Question.Pen, 3, true, true);
        var left = Check(confirm, Question.Pen, expectedLeft);
        var right = Check(challenge, Question.Pen, expectedRight);
        if (trace)
        {
            for (int i = 0; i < confirm.Steps.Count; i++)
                Console.WriteLine($"{label,-7} {i + 1}  {confirm.Steps[i],-22} " +
                    challenge.Steps[i]);
            Console.WriteLine($"Result     {left,-22} {right}");
        }
        else Console.WriteLine($"{label,-13} {left,-21} {right}");
    }

    public static void Run(string mode)
    {
        switch (mode)
        {
            case "narrow":
                Console.WriteLine("Question      next room hit         target test");
                Narrow("Display", Question.Display, true, "Yes P4 1", "Yes P4 1");
                Narrow("Pen works", Question.Pen, true,
                    "Decline P4+U1 2", "Yes P4+T1 2");
                Narrow("Pen fails", Question.Pen, false,
                    "Decline P4+U1 2", "No P4+T1 2");
                Narrow("No test", Question.Pen, null,
                    "Decline P4+U1 2", "Decline P4 2");
                break;
            case "contradict":
                Console.WriteLine("Pen           repeat test           service check");
                Last("Working", true, true, "Yes P4+T1+T2 3", "Yes P4+T1+S1 3");
                Last("Outage", true, false, "Yes P4+T1+T2 3", "Review P4+T1+S1 3");
                Last("No bulletin", true, null, "Yes P4+T1+T2 3", "Yes P4+T1 3");
                Last("Failed test", false, true, "No P4+T1 2", "No P4+T1 2");
                break;
            case "trace":
                Console.WriteLine("Case/read  repeat test            service check");
                Last("Working", true, true, "Yes P4+T1+T2 3", "Yes P4+T1+S1 3", true);
                Last("Outage", true, false, "Yes P4+T1+T2 3", "Review P4+T1+S1 3", true);
                break;
            default: throw new ArgumentException(mode);
        }
    }
}
