internal static class Replay
{
    record Event(int Id, string Text);

    sealed class Agent
    {
        public int Calls { get; private set; }

        public Event[] Start()
        {
            Calls++;
            return [new(1, "Reading"), new(2, "Found Birch"),
                new(3, "Read complete")];
        }
    }

    static string Ids(IEnumerable<Event> events) =>
        string.Join(" ", events.Select(e => e.Id));

    static (int Calls, string Seen) Watch(bool resume, bool reconnect)
    {
        var agent = new Agent();
        var saved = agent.Start();
        if (!reconnect) return (agent.Calls, Ids(saved));
        Event first = saved[0];
        var tail = resume
            ? saved.Where(e => e.Id > first.Id)
            : agent.Start();
        return (agent.Calls, Ids([first, .. tail]));
    }

    public static Task Resume()
    {
        var restart = Watch(false, true);
        var resume = Watch(true, true);
        if (Watch(false, false) != (1, "1 2 3")
            || Watch(true, false) != (1, "1 2 3")
            || restart != (2, "1 1 2 3") || resume != (1, "1 2 3"))
            throw new InvalidOperationException("Wrong replay");

        Console.WriteLine($"resume | restart calls {restart.Calls}" +
            $" | replay calls {resume.Calls}");
        Console.WriteLine("Connected | both 1 call, events 1 2 3");
        Console.WriteLine($"Restart   | {restart.Seen}");
        Console.WriteLine($"Replay    | {resume.Seen}");
        return Task.CompletedTask;
    }

    record Window(Event[] Kept, string Snapshot)
    {
        // The retained tail is nonempty, contiguous and in order.
        public string Read(int after, bool detectGap)
        {
            if (detectGap && after < Kept[0].Id - 1)
                return Snapshot;
            return Ids(Kept.Where(e => e.Id > after));
        }
    }

    public static Task Expiry()
    {
        var saved = new Agent().Start();
        string state = $"{saved[^1].Id} {saved[1].Text}, {saved[^1].Text}";
        var full = new Window(saved[1..], state);
        var last = new Window(saved[2..], state);
        string tail = last.Read(1, false);
        string reset = last.Read(1, true);
        if (full.Read(1, false) != "2 3" || full.Read(1, true) != "2 3"
            || tail != "3" || reset != "3 Found Birch, Read complete"
            || last.Read(2, true) != "3" || last.Read(3, true) != "")
            throw new InvalidOperationException("Wrong snapshot");

        Console.WriteLine($"expiry | suffix {tail} | snapshot {reset}");
        Console.WriteLine("Kept 2 3 | after 1 both return events 2 3");
        Console.WriteLine("Kept 3   | after 2 return 3, after 3 no events");
        return Task.CompletedTask;
    }

    record Stream(string Owner, string Run, Event[] Events)
    {
        public string Read(string viewer, string run, int id, bool bind)
        {
            if (bind && (viewer != Owner || run != Run))
                return "Denied";
            return Events.Single(e => e.Id == id).Text;
        }
    }

    public static Task Identity()
    {
        var saved = new Stream("Ann", "R1", new Agent().Start());
        string denied = saved.Read("Ben", "R1", 2, true);
        string open = saved.Read("Ben", "R1", 2, false);
        Console.WriteLine($"identity | ID only {open} | bound {denied}");
        foreach (bool bind in new[] { false, true })
        {
            string own = saved.Read("Ann", "R1", 2, bind);
            string other = saved.Read("Ben", "R1", 2, bind);
            string wrong = saved.Read("Ann", "R2", 2, bind);
            string expected = bind ? "Denied" : "Found Birch";
            if (own != "Found Birch" || other != expected ||
                wrong != expected)
                throw new InvalidOperationException("Wrong replay scope");
            string rule = bind ? "Bound" : "ID only";
            Console.WriteLine(
                $"{rule} | own {own} | Ben {other} | R2 {wrong}");
        }
        return Task.CompletedTask;
    }
}
