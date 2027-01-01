using System.Collections.Concurrent;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using OpenTelemetry;
using OpenTelemetry.Trace;

static class Investigation
{
    static void Check(bool passes)
    {
        if (!passes) throw new InvalidOperationException("Trace check failed.");
    }

    record Row(ActivityTraceId Trace, ActivitySpanId Id,
        ActivitySpanId Parent, string Name, string Op, string Result);

    static Row Read(Activity a) =>
        new(a.TraceId, a.SpanId, a.ParentSpanId, a.OperationName,
            (string)a.GetTagItem("operation.id")!,
            (string)a.GetTagItem("result")!);

    static ActivityListener Listen(ActivitySource src,
        ConcurrentQueue<Row> rows)
    {
        var listener = new ActivityListener
        {
            ShouldListenTo = s => s == src,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) =>
                ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = a => rows.Enqueue(Read(a))
        };
        ActivitySource.AddActivityListener(listener);
        return listener;
    }

    static Activity? Begin(ActivitySource src, string name,
        string op, string result)
    {
        var span = src.StartActivity(name);
        if (span?.IsAllDataRequested == true)
        {
            span.SetTag("operation.id", op);
            span.SetTag("result", result);
        }
        return span;
    }

    static async Task<string> Run(ActivitySource src, string op,
        Task resume)
    {
        using var root = Begin(src, "run", op, "started");
        using (Begin(src, "move", op, "reply-lost")) { }
        await resume;
        using var lookup = Begin(src, "lookup", op, "confirmed");
        if (root?.IsAllDataRequested == true)
            root.SetTag("result", "finished");
        return "confirmed";
    }

    static async Task<Row[]> Capture()
    {
        using var src = new ActivitySource("Schedule.Booking");
        var rows = new ConcurrentQueue<Row>();
        using var listener = Listen(src, rows);
        var gate = new TaskCompletionSource(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var a = Run(src, "M7", gate.Task);
        var b = Run(src, "M8", gate.Task);
        Check(rows.Count == 2 && rows.All(x => x.Name == "move"));
        gate.SetResult();
        await Task.WhenAll(a, b);
        return rows.ToArray();
    }

    static string Status(IEnumerable<Row> rows) =>
        rows.SingleOrDefault(r => r.Name == "lookup")?.Result
            ?? "unknown";

    static bool Own(Row root, Row r) =>
        r.Op == root.Op && r.Trace == root.Trace && r.Parent == root.Id;

    static string Match(Row root, params Row[] rows) =>
        Status(rows.Where(r => Own(root, r)));

    public static async Task Starter()
    {
        var rows = await Capture();
        Row Find(string op, string name) =>
            rows.Single(x => x.Op == op && x.Name == name);
        var root = Find("M7", "run");
        var move = Find("M7", "move");
        var other = Find("M8", "lookup");
        var own = Find("M7", "lookup");
        var any = Status([move, other]);
        var scoped = Match(root, move, other);
        var late = Match(root, move, other, own);

        Check(rows.Length == 6 && rows.Select(r => r.Id)
            .Distinct().Count() == 6);
        Check(root.Trace != other.Trace && move.Result == "reply-lost");
        Check(any == "confirmed" && scoped == "unknown" && late == any);
        Check(Match(root, own) == Status([own]));
        foreach (var op in new[] { "M7", "M8" })
        {
            var run = Find(op, "run");
            Check(run.Parent == default && run.Result == "finished");
            Check(Own(run, Find(op, "move")) && Own(run, Find(op, "lookup")));
            Check(Find(op, "move").Result == "reply-lost");
            Check(Find(op, "lookup").Result == "confirmed");
        }
        Console.WriteLine("M7 move lost | M8 lookup arrives first");
        Console.WriteLine($"Any {any} | scoped {scoped} | late {late}");
        Console.WriteLine($"Two runs | {rows.Length} spans | one lookup per run");
    }

    public static async Task Identity()
    {
        var rows = await Capture();
        var root = rows.Single(r => r.Op == "M7" && r.Name == "run");
        var own = rows.Single(r => r.Op == "M7" && r.Name == "lookup");
        var next = rows.Single(r => r.Op == "M8" && r.Name == "run");
        Row[] altered = [own with { Op = "M8" },
            own with { Trace = next.Trace },
            own with { Parent = next.Id }];
        int loose = altered.Count(r => r.Op == root.Op);
        int strict = altered.Count(r => Own(root, r));
        Check(loose == 2 && strict == 0 && Own(root, own));
        Console.WriteLine("One valid lookup | three single-field changes");
        Console.WriteLine($"False matches | operation {loose} | full {strict}");
        Console.WriteLine("Valid lookup | both accept");
    }

    public static async Task Listener()
    {
        using var src = new ActivitySource("Schedule.Optional");
        var rows = new ConcurrentQueue<Row>();
        var off = await Run(src, "M7", Task.CompletedTask);
        Check(rows.IsEmpty && !src.HasListeners());
        using (Listen(src, rows))
        {
            var on = await Run(src, "M7", Task.CompletedTask);
            Check(on == off && on == "confirmed" && rows.Count == 3);
        }
        Check(!src.HasListeners());
        Console.WriteLine($"M7 result {off} with or without collection");
        Console.WriteLine($"Stopped spans | off 0 | on {rows.Count}");
    }

    sealed class Collector(ConcurrentQueue<Row> rows)
        : BaseProcessor<Activity>
    {
        public override void OnEnd(Activity data) =>
            rows.Enqueue(Read(data));
    }

    static string[] Facts(IEnumerable<Row> rows) =>
        rows.Select(r => $"{r.Op}/{r.Name}/{r.Result}").ToArray();

    public static async Task Telemetry()
    {
        using var src = new ActivitySource("Schedule.Local");
        var direct = new ConcurrentQueue<Row>();
        using (Listen(src, direct))
            await Run(src, "M7", Task.CompletedTask);

        var via = new ConcurrentQueue<Row>();
        using (Sdk.CreateTracerProviderBuilder().AddSource(src.Name)
            .AddProcessor(new Collector(via)).Build())
            await Run(src, "M7", Task.CompletedTask);

        var missed = new ConcurrentQueue<Row>();
        using (Sdk.CreateTracerProviderBuilder().AddSource("Other")
            .AddProcessor(new Collector(missed)).Build())
            Check(await Run(src, "M7", Task.CompletedTask) == "confirmed");
        Check(direct.Count == 3 && Facts(direct).SequenceEqual(Facts(via)));
        Check(missed.Count == 0);
        foreach (var set in new[] { direct, via })
            Check(Match(set.Single(r => r.Name == "run"),
                set.ToArray()) == "confirmed");
        Console.WriteLine("M7 | compare operation, name and result");
        Console.WriteLine($"Direct {direct.Count} | SDK {via.Count} | wrong source {missed.Count}");
        Console.WriteLine("No exporter | service still confirmed");
    }

    enum Outcome { Lost, Confirmed }
    record Request(int Number, Outcome State, string Title);
    record Safe(int Number, Outcome State);

    static string Project(Request r, bool copy)
    {
        var allowed = new Safe(r.Number, r.State);
        return copy ? r.ToString() : allowed.ToString();
    }

    public static void Privacy()
    {
        string[] titles = ["SYNTHETIC-TITLE", "OTHER-PRIVATE-TEXT"];
        var rows = titles.Select(t => new Request(7, Outcome.Lost, t));
        int Leaks(bool copy) => rows.Count(r =>
            Project(r, copy).Contains(r.Title, StringComparison.Ordinal));
        int hits = rows.Count(r => Project(r, true)
            .Contains(titles[0], StringComparison.Ordinal));
        Check(Leaks(true) == 2 && hits == 1 && Leaks(false) == 0);
        Check(rows.Select(r => Project(r, false)).Distinct().Count() == 1);
        Check(Project(rows.First(), false).Contains("Lost"));
        VerifyBoundary(titles);
        Console.WriteLine("Two private titles | no raw values printed");
        Console.WriteLine($"Leaks | copy {Leaks(true)} | selected {Leaks(false)} | marker hits {hits}");
    }

    static void VerifyBoundary(string[] titles)
    {
        using var src = new ActivitySource("Schedule.Private");
        var observed = new ConcurrentQueue<Row>();
        using var listener = Listen(src, observed);
        foreach (var t in titles)
        {
            var request = new Request(7, Outcome.Lost, t);
            using var a = Begin(src, "move", $"M{request.Number}",
                request.State.ToString());
        }
        Check(observed.Count == 2 && observed.All(r => r.Op == "M7"
            && r.Result == "Lost" && r.Name == "move"));
        Check(observed.All(r => !titles.Any(t => r.ToString().Contains(t))));
    }

    public static async Task Metrics()
    {
        using var meter = new Meter("Schedule.Calls");
        var lost = meter.CreateCounter<int>("reply.lost");
        int count = 0;
        using var reader = new MeterListener();
        reader.InstrumentPublished = (i, l) =>
        {
            if (i == lost) l.EnableMeasurementEvents(i);
        };
        reader.SetMeasurementEventCallback<int>(
            (_, value, _, _) => count += value);
        reader.Start();

        var rows = await Capture();
        var log = new List<(ActivityTraceId Trace, ActivitySpanId Call)>();
        foreach (var r in rows.Where(x => x.Result == "reply-lost"))
        {
            lost.Add(1);
            log.Add((r.Trace, r.Id));
        }
        var run = rows.Single(x => x.Op == "M7" && x.Name == "run");
        var joined = log.Where(e => e.Trace == run.Trace).ToArray();
        Check(count == 2 && count == log.Count && joined.Length == 1);
        Check(rows.Single(x => x.Trace == run.Trace &&
            x.Id == joined[0].Call).Op == "M7");
        Console.WriteLine("Lost replies | counter and full log agree");
        Console.WriteLine($"All {count} | M7 by trace {joined.Length} | no ID on counter");
    }

    record Attempt(int Call, string Op, string Reply);

    public static void Retries()
    {
        Attempt[] calls = [new(1, "M7", "lost"), new(2, "M7", "ok")];
        string[] commits = ["M7"];
        int Accepted(Attempt[] sent) =>
            commits.Count(id => sent.Any(a => a.Op == id));
        Check(Accepted(calls[..1]) == 1 && calls[0].Reply == "lost");
        Check(calls.Select(x => x.Call).Distinct().Count() == 2);
        Check(calls.Length == 2 && Accepted(calls) == 1);
        Console.WriteLine("Same M7 | receipt lost, then returned");
        Console.WriteLine($"Calls {calls.Length} | service writes {Accepted(calls)}");
        Console.WriteLine("First call alone | one call, one write");
    }

    public static void Rerun()
    {
        int writes = 0;
        string Submit() { writes++; return "confirmed"; }
        string Recorded() => "confirmed";
        static string Replay(Func<string> step) => step();
        var first = Replay(Submit);
        int before = writes;
        var other = Replay(Recorded);
        Check(first == other && first == "confirmed");
        Check(before == 1 && writes - before == 0);
        Console.WriteLine($"Replay M7 | both say {other}");
        Console.WriteLine($"Extra writes | submit {before} | record {writes - before}");
    }

    record Event(string Op, string Kind);

    static int FirstFault(Event[] events)
    {
        var known = new HashSet<string>();
        foreach (var (i, e) in events.Index())
        {
            if (e.Kind == "receipt") known.Add(e.Op);
            if (e.Kind == "confirmed" && !known.Contains(e.Op))
                return i + 1;
        }
        return 0;
    }

    public static void Diagnosis()
    {
        Event other = new("M8", "receipt");
        Event own = new("M7", "receipt");
        Event claim = new("M7", "confirmed");
        Event[] early = [other, claim, own];
        Event[] valid = [other, own, claim];
        bool Final(Event[] log) => log.Contains(own) && log.Contains(claim);
        Check(Final(early) && Final(valid));
        Check(FirstFault(early) == 2 && FirstFault(valid) == 0);
        Console.WriteLine("Same three events | final checks both pass");
        Console.WriteLine($"First unsupported claim | early {FirstFault(early)} | valid none");
    }

    static string Verdict(Row root, IEnumerable<Row> delivered)
    {
        var seen = delivered.Where(r => Own(root, r)
            && r.Name == "lookup").Select(r => r.Result).Distinct();
        return seen.ToArray() switch
        {
            [] => "unknown",
            [var only] when only is "confirmed" or "rejected" => only,
            _ => "review"
        };
    }

    public static async Task Exercise()
    {
        var rows = await Capture();
        Row Find(string op, string name) =>
            rows.Single(r => r.Op == op && r.Name == name);
        var root = Find("M7", "run");
        var own = Find("M7", "lookup");
        Row[] input = [Find("M7", "move"), Find("M8", "lookup"), own,
            own, own with { Result = "rejected" }];
        var answers = Enumerable.Range(1, input.Length)
            .Select(n => Verdict(root, input.Take(n))).ToArray();
        Check(answers.SequenceEqual(
            ["unknown", "unknown", "confirmed", "confirmed", "review"]));
        Check(Verdict(root, [own]) == Match(root, own));
        Check(Verdict(root, input.Reverse()) == "review");
        Console.WriteLine("M7 | move, M8, own, copy, conflict");
        Console.WriteLine(string.Join(" ", answers));
        Console.WriteLine($"First lookup unscoped | {Status(input[..2])}");
    }
}
