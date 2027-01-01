static partial class Remote
{
    static (Job? Job, Desk Desk) Begin(string url, bool pin)
    {
        var desk = new Desk(url);
        using var client = new Caller(desk);
        var job = client.Start(pin).GetAwaiter().GetResult();
        return (job, desk);
    }

    public static void Card()
    {
        static int Posts(string url, bool pin)
        {
            var (job, desk) = Begin(url, pin);
            int count = desk.Calls.Count(m => m == "SendMessage");
            Require(count == 0
                ? desk.Calls is ["card"] && job is null &&
                    desk.Recipient is null
                : desk.Calls is ["card", "SendMessage"] &&
                    desk.Recipient == url && job?.Status.State == Working);
            return count;
        }

        int open = Posts(Other, false), pinned = Posts(Other, true);
        int a = Posts(Endpoint, false), b = Posts(Endpoint, true);
        Require((open, pinned, a, b) == (1, 0, 1, 1));
        Console.WriteLine("Agent Card | research messages delivered");
        Console.WriteLine($"Other URL: use card {open} | pinned {pinned}");
        Console.WriteLine($"Known URL: use card {a} | pinned {b}");
    }

    static async Task<string> Inspect(bool immediate, bool track)
    {
        var desk = new Desk(immediate: immediate);
        using var client = new Caller(desk);
        var job = await client.Start()
            ?? throw new InvalidOperationException();
        Require(job.Status.State == (immediate ? Complete : Working));
        Require(await client.Start() is null);
        if (track && job.Status.State == Working)
        {
            var next = await client.Read(job);
            Require(next?.Id == job.Id && next?.ContextId == job.ContextId);
            job = next!;
        }
        Require(desk.Calls is ["card", "SendMessage"] &&
            (immediate || !track) ||
            desk.Calls is ["card", "SendMessage", "GetTask"] &&
            !immediate && track);
        return job is { Status.State: Complete,
            Artifacts: [{ ArtifactId: "A1" }] } ? "A1" : "pending";
    }

    public static void Submit()
    {
        static string Run(bool fast, bool track) =>
            Inspect(fast, track).GetAwaiter().GetResult();

        string a = Run(false, false), b = Run(false, true);
        string c = Run(true, false), d = Run(true, true);
        Require((a, b, c, d) == ("pending", "A1", "A1", "A1"));
        Console.WriteLine("SendMessage | one submission per trial");
        Console.WriteLine($"Working: first reply {a} | track T7 {b}");
        Console.WriteLine($"Complete: first reply {c} | track T7 {d}");
    }

    static async Task<string> Withdraw(bool notify, bool race)
    {
        var desk = new Desk(winsRace: race);
        using var client = new Caller(desk);
        var job = await client.Start()
            ?? throw new InvalidOperationException();
        Require(job.Status.State == Working);
        Job? observed = null;
        if (notify)
        {
            observed = await client.Stop(job) ?? await client.Read(job);
            Require(observed?.Id == job.Id &&
                observed?.ContextId == job.ContextId);
        }
        desk.Finish();
        Require(desk.Calls.Count == (notify ? race ? 4 : 3 : 2));
        var final = desk.Current!;
        Require(!notify ||
            observed?.Status.State == final.Status.State);
        if (final is { Status.State: Canceled, Artifacts: null })
            return "canceled";
        Require(final is { Status.State: Complete,
            Artifacts: [{ ArtifactId: "A1" }] });
        return "A1";
    }

    public static void Cancel()
    {
        static string Run(bool notify, bool race) =>
            Withdraw(notify, race).GetAwaiter().GetResult();

        string a = Run(false, false), b = Run(true, false);
        string c = Run(false, true), d = Run(true, true);
        Require((a, b, c, d) == ("A1", "canceled", "A1", "A1"));
        Console.WriteLine("Withdraw T7 | final state at specialist");
        Console.WriteLine($"Before finish: leave {a} | CancelTask {b}");
        Console.WriteLine($"Race: leave {c} | CancelTask + GetTask {d}");
    }

    static (Job Open, Job Done) Retrieve()
    {
        var desk = new Desk();
        using var client = new Caller(desk);
        var open = client.Start().GetAwaiter().GetResult()!;
        var done = client.Read(open).GetAwaiter().GetResult()!;
        Require(open.Status.State == Working &&
            done.Status.State == Complete
            && done.Id == open.Id && done.ContextId == open.ContextId);
        return (open, done);
    }

    static int Accept(Job open, bool guard, params (Job Job, int At)[] rows)
    {
        int kept = 0;
        foreach (var (job, at) in rows)
        {
            if (job.Status.State != Complete ||
                job.Artifacts is not [{ Parts.Length: > 0 }]) continue;
            if (guard && (job.ContextId != open.ContextId ||
                job.Id != open.Id || at >= 10 || kept != 0)) continue;
            kept++;
        }
        return kept;
    }

    public static void Match()
    {
        var (open, good) = Retrieve();
        var wrong = good with { Id = "T8" };
        var other = good with { ContextId = "C2" };
        string Count(bool guard) => string.Join('/',
            Accept(open, guard, (wrong, 1)),
            Accept(open, guard, (good, 1), (good, 2)),
            Accept(open, guard, (good, 10)),
            Accept(open, guard, (other, 1)));
        string a = Count(false), b = Count(true);
        Require(a == "1/2/1/1" && b == "0/1/0/0");
        foreach (bool guard in new[] { false, true })
            Require(Accept(open, guard, (good, 9)) == 1);
        Console.WriteLine("Kept | T8 / repeat / late / C2");
        Console.WriteLine($"Completed {a} | matched once in time {b}");
        Console.WriteLine("T7 in C1 at tick 9: both keep 1. Close at 10.");
    }

    sealed record Fact(string Room, string Start, string Board);
    static readonly Fact Need =
        new("Birch", "2026-09-10T13:00:00Z", "Digital");

    static string Review(Job job, Fact? directory, bool verify)
    {
        var originals = new Dictionary<string, Fact?>
        {
            ["minutes-23"] = Need, ["directory-31"] = directory
        };
        if (job.Artifacts is not [{ Parts: var parts }] ||
            parts is not [{ Text: "minutes-23" },
                          { Text: "directory-31" }]) return "review";
        bool Supported(Part part) =>
            originals.TryGetValue(part.Text, out var row) && row == Need;
        return !verify || parts.All(Supported) ? "fits" : "review";
    }

    public static void Cite()
    {
        var (open, done) = Retrieve();
        Require(Accept(open, true, (done, 9)) == 1);
        string Compare(Fact? row) => Review(done, row, false) +
            "/" + Review(done, row, true);
        var changed = Compare(Need with { Board = "Whiteboard" });
        var same = Compare(Need);
        var absent = Compare(null);
        var later = Compare(Need with { Start = "2026-09-10T14:00:00Z" });
        Require(same == "fits/fits" && changed == "fits/review" &&
            absent == changed && later == changed);
        Console.WriteLine("D1 | citation IDs / original records");
        Console.WriteLine($"Whiteboard: {changed} | Digital: {same}");
        Console.WriteLine($"Absent: {absent} | wrong time: {later}");
    }
}
