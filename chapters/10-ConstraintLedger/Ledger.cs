using static Comparison;

internal static class Ledger
{
    private static readonly Turn Edit =
        new(8, "U4", Speaker.Organizer, "Before two.", new(14, 0));
    private static readonly Turn Note =
        new(9, "T5", Speaker.Directory, "Open until four.", new(16, 0));

    public static void Run(string mode)
    {
        var log = History();
        switch (mode)
        {
            case "exercise":
                Latest(log, ("U1", 1, "U1", 1));
                Latest([.. log, Note], ("T5", 2, "U1", 1));
                Latest([.. log, Edit], ("U4", 0, "U4", 0));
                Latest([.. log, Edit, Note], ("T5", 2, "U4", 0));
                break;
            case "revision":
                Deliver([log[0], Edit], "U4", "U4");
                Deliver([Edit, log[0]], "U1", "U4");
                Deliver([log[0], Edit, log[0]], "U1", "U4");
                Deliver([Edit, Edit], "U4", "U4");
                break;
            case "request":
                Rebuild(log, new(15, 0), (1, 1, 1));
                Rebuild(log, null, (2, 1, 1));
                Rebuild([.. log, Edit], new(15, 0), (1, 0, 1));
                Rebuild(log[1..], new(15, 0), (1, 0, 0));
                break;
            case "dispatch":
                Send(log, (1, 1));
                Send([.. log, Note], (1, 1));
                Send([.. log, Edit], (1, 0));
                Send(log[1..], (1, 0));
                break;
            case "pairs": Pairs(); break;
            case "round": Round(); break;
            case "position": Position(log); break;
        }
    }

    private static void Latest(Turn[] log, (string, int, string, int) expected)
    {
        var last = log.Last(t => t.Before.HasValue);
        var rule = Recover(log)!;
        int any = Starts(last.Before).Length, user = Starts(rule.Before).Length;
        Console.Write($"Latest {last.Id} -> {any}");
        Console.WriteLine($"   organizer {rule.Source} -> {user}");
        Check((last.Id, any, rule.Source, user) == expected);
    }

    private static void Deliver(Turn[] rows, string arrival, string revision)
    {
        var last = rows.Last().Id;
        var current = Recover(rows)!;
        Console.WriteLine($"{string.Join(",", rows.Select(t => t.Id)),-11}" +
            $"arrival {last}   revision {current.Source}");
        Check(last == arrival && current.Source == revision);
    }

    private sealed record Request(string Room, TimeOnly? Before, string? Source);

    private static Request? Build(Turn[] log) => Recover(log) is { } rule
        ? new("Birch", rule.Before, rule.Source) : null;

    private sealed class Directory
    {
        public List<Request> Received { get; } = [];

        public TimeOnly[] Search(Request query)
        {
            Received.Add(query);
            return Starts(query.Before);
        }
    }

    private static void Rebuild(Turn[] log, TimeOnly? draft, (int, int, int) expected)
    {
        var loose = new Directory();
        var strict = new Directory();
        int proposed = loose.Search(new("Birch", draft, null)).Length;
        var query = Build(log);
        int kept = query is null ? 0 : strict.Search(query).Length;
        int calls = strict.Received.Count;
        var id = strict.Received.SingleOrDefault()?.Source ?? "ask";
        Console.WriteLine($"Draft {draft?.ToString("HH:mm") ?? "none",-6}" +
            $"hits {proposed}   rebuilt {id,-4}hits {kept}   calls {calls}");
        Check((proposed, kept, calls) == expected);
        Check(loose.Received.Count == 1 && strict.Received.SingleOrDefault() == query);
    }

    private static void Send(Turn[] now, (int, int) expected)
    {
        var prepared = Build(History())!;
        var latest = Build(now);
        var once = new Directory();
        var checkedAgain = new Directory();
        once.Search(prepared);
        if (prepared == latest) checkedAgain.Search(prepared);
        int a = once.Received.Count, b = checkedAgain.Received.Count;
        Console.Write($"Last {now[^1].Id}   use {latest?.Source ?? "ask",-4}");
        Console.WriteLine($" once {a}   recheck {b}");
        Check((a, b) == expected && checkedAgain.Received.All(q => q == latest));
    }

    private static void Pairs()
    {
        foreach (int minute in new[] { -1, 0, 1 })
        {
            var log = History();
            var time = new TimeOnly(15, 0).AddMinutes(minute);
            log[0] = log[0] with { Before = time, Text = $"Start before {time:HH:mm}." };
            bool frozen = Starts(new(15, 0)).Contains(new TimeOnly(15, 0));
            bool rebuilt = Starts(Build(log)!.Before).Contains(new TimeOnly(15, 0));
            Console.Write($"Before {time:HH:mm}  15:00? frozen {frozen}");
            Console.WriteLine($"  rebuilt {rebuilt}");
            Check(!frozen && rebuilt == (minute == 1));
        }
    }

    private static void Round()
    {
        TimeOnly limit = new(15, 0);
        var times = Enumerable.Range(0, 8)
            .Select(i => new TimeOnly(13, 45).AddMinutes(15 * i)).ToArray();
        var start = times.Where(t => t < limit).ToArray();
        var finish = times.Where(t => t.AddMinutes(45, out int days) <= limit
            && days == 0).ToArray();
        foreach (var (rule, slots) in new[] { ("start", start), ("finish", finish) })
            Console.WriteLine($"{rule,-8}{slots.Length}   " +
                string.Join(" ", slots.Select(t => t.ToString("HH:mm"))));
        Check(start.SequenceEqual(times[..5]) && finish.SequenceEqual(times[..3]));
        Check(!finish.Contains(new TimeOnly(14, 30)));
    }

    private static void Position(Turn[] log)
    {
        foreach (int index in new[] { 0, 4, 8 })
        {
            var rows = new List<Turn>(log) { Note };
            rows.Insert(index, Edit);
            var tail = Recover(rows.TakeLast(3));
            var full = Recover(rows)!;
            Console.WriteLine($"U4 at {index + 1}   tail {tail?.Source ?? "ask",-4}" +
                $" by revision {full.Source}");
            Check(tail?.Source == (index == 8 ? "U4" : null));
            Check(full == new Deadline(new(14, 0), "U4"));
        }
    }
}
