internal static class Loop
{
    const string Clear = "We used the digital board in Cedar.";
    const string Vague = "We used the board in Cedar.";
    const string Corridor =
        "Cedar had a digital board. We used the whiteboard in the corridor.";
    const string Both = "Cedar had a digital board and a whiteboard.";

    // The host supplies the series and date. The caller cannot change them.
    const string Allowed = "S7";
    const string Day = "2026-12-23";
    sealed record Observation(string Key, string Text);
    abstract record Step;
    sealed record Read(string Series, string Source) : Step;
    sealed record Answer(string Board, string Citation) : Step;
    sealed record Ask : Step;
    sealed record Result(string Reason, int Turns, string Calls, int Keys);

    // Source N is the meeting note. I is the historical inventory.
    sealed class Store(string note)
    {
        public string Calls { get; private set; } = "";
        public Observation Get(Read read)
        {
            Calls += read.Source;
            string key = $"{read.Series}/{Day}/{read.Source}";
            string text = (read.Series, read.Source) switch
            {
                ("S7", "N") => note,
                ("S7", "I") => Both,
                ("S8", "N") => "Unrelated synthetic note",
                _ => throw new InvalidOperationException("Bad dispatch")
            };
            return new Observation(key, text);
        }
    }

    static string? Used(string? text) => text switch
    {
        Clear => "Digital",
        Corridor => "Whiteboard",
        _ => null
    };

    // This function receives only prior observations, never the store.
    static Step Choose(string script, int turn,
        IReadOnlyDictionary<string, Observation> seen)
    {
        if (script == "foreign") return new Read("S8", "N");
        if ((script == "typo" && turn == 1) || script == "twice")
            return new Read(Allowed, "notes");
        if (!seen.TryGetValue("N", out var note))
            return new Read(Allowed, "N");
        if (script == "repeat") return new Read(Allowed, "N");
        if (script == "guess") return new Answer("Digital", note.Key);
        if (script == "wrong") return new Answer("Digital", "S8/" + Day + "/N");
        if (note.Text == Clear) return new Answer("Digital", note.Key);
        if (note.Text == Corridor) return new Answer("Whiteboard", note.Key);
        if (!seen.ContainsKey("I") || script == "extra")
            return new Read(Allowed, "I");
        return new Ask();
    }

    enum Omit { None, Duplicate, Evidence, Budget, Scope, Cancellation, Citation }
    enum Signal { Never, Before, AtDispatch, AfterRead }

    static Result Run(string text, string script = "normal",
        int limit = 2, Omit skip = Omit.None, bool correct = false,
        Signal signal = Signal.Never, List<string>? trace = null)
    {
        var store = new Store(text);
        var seen = new Dictionary<string, Observation>(StringComparer.Ordinal);
        using var caller = new CancellationTokenSource();
        var token = skip == Omit.Cancellation ? CancellationToken.None : caller.Token;
        int turns = 0;
        Result Stop(string why) => new(why, turns, store.Calls, seen.Count);

        if (signal == Signal.Before) caller.Cancel();
        while (turns < 3)
        {
            if (token.IsCancellationRequested) return Stop("Cancelled");
            Step next = Choose(script, ++turns, seen);
            if (signal == Signal.AtDispatch) caller.Cancel();
            if (token.IsCancellationRequested) return Stop("Cancelled");
            switch (next)
            {
                case Ask:
                    return Stop("Ask");
                case Answer(var board, var citation):
                    if (!seen.TryGetValue("N", out var note) ||
                        skip != Omit.Citation && citation != note.Key ||
                        skip != Omit.Evidence && Used(note.Text) != board)
                        return Stop("Unsupported");
                    return Stop(board);
                case Read read:
                    if (skip != Omit.Scope && read.Series != Allowed)
                        return Stop("Denied");
                    if (read.Source is not ("N" or "I"))
                    {
                        if (correct && turns == 1) continue;
                        return Stop("Invalid argument");
                    }
                    if (skip != Omit.Budget && store.Calls.Length >= limit)
                        return Stop("Read limit");
                    if (skip != Omit.Duplicate && seen.ContainsKey(read.Source))
                        return Stop("Repeated read");
                    var item = store.Get(read);
                    seen[read.Source] = item;
                    trace?.Add($"T{turns} {item.Key} | {item.Text}");
                    if (signal == Signal.AfterRead) caller.Cancel();
                    if (token.IsCancellationRequested) return Stop("Cancelled");
                    break;
                default:
                    return Stop("Invalid step");
            }
        }
        return Stop("Turn limit");
    }

    static string Check(Result got, Result expected)
    {
        if (got != expected)
            throw new InvalidOperationException($"Expected {expected}, got {got}");
        return $"{got.Reason}/{got.Turns}/{got.Calls.Length}/{got.Keys}";
    }

    static void Pair(string name, Omit skip, string note, string script,
        Result left, Result right, int limit = 2, Signal signal = Signal.Never)
    {
        string a = Check(Run(note, script, limit, skip, signal: signal), left);
        string b = Check(Run(note, script, limit, signal: signal), right);
        Console.WriteLine($"{name} | without {a} | with {b}");
    }

    static readonly Result Digital = new("Digital", 2, "N", 1);
    static readonly Result AskBoth = new("Ask", 3, "NI", 2);
    static readonly Result Unsupported = new("Unsupported", 2, "N", 1);
    const string Legend = "Each result gives decision / turns / reads / distinct keys.";

    public static void Guards()
    {
        Console.WriteLine(Legend);
        Pair("Once", Omit.Duplicate, Clear, "normal", Digital, Digital);
        Pair("Repeat", Omit.Duplicate, Vague, "repeat",
            new("Read limit", 3, "NN", 1), new("Repeated read", 2, "N", 1));
        Pair("Clear", Omit.Evidence, Clear, "normal", Digital, Digital);
        Pair("Guess", Omit.Evidence, Vague, "guess", Digital, Unsupported);
        Pair("Allow two", Omit.Budget, Vague, "normal", AskBoth, AskBoth);
        Pair("Allow one", Omit.Budget, Vague, "normal",
            AskBoth, new("Read limit", 2, "N", 1), 1);
        Check(Run(Vague, "extra"), new("Read limit", 3, "NI", 2));
        Check(Run(Clear, limit: 0), new("Read limit", 1, "", 0));
    }

    public static void Trace()
    {
        foreach (string text in new[] { Clear, Vague, Corridor })
        {
            List<string> log = [];
            var result = Run(text, trace: log);
            Result expected = text == Vague ? AskBoth :
                text == Clear ? Digital : new("Whiteboard", 2, "N", 1);
            Check(result, expected);
            if (log[0] != $"T1 S7/2026-12-23/N | {text}" ||
                log.Count != result.Calls.Length ||
                text == Vague && log[1] != $"T2 S7/2026-12-23/I | {Both}")
                throw new InvalidOperationException("Wrong observation");
            foreach (string line in log) Console.WriteLine(line);
            string first = text.Split(' ', '.').FirstOrDefault(
                word => word is "digital" or "whiteboard") switch
            {
                "digital" => "Digital", "whiteboard" => "Whiteboard", _ => "Ask"
            };
            string baseline = text == Corridor ? "Digital" : expected.Reason;
            if (first != baseline) throw new InvalidOperationException();
            Console.WriteLine($"T{result.Turns} first mention {first} | " +
                $"checked use {result.Reason} | loop reads {result.Calls.Length}");
        }
    }

    public static void Scope()
    {
        Console.WriteLine(Legend);
        Pair("S7", Omit.Scope, Clear, "normal", Digital, Digital);
        Pair("S8", Omit.Scope, Clear, "foreign",
            new("Repeated read", 2, "N", 1), new("Denied", 1, "", 0));
        Pair("Right source", Omit.Citation, Clear, "normal", Digital, Digital);
        Pair("Wrong source", Omit.Citation, Clear, "wrong", Digital, Unsupported);
        List<string> audit = [];
        Run(Clear, "foreign", skip: Omit.Scope, trace: audit);
        if (audit is not ["T1 S8/2026-12-23/N | Unrelated synthetic note"])
            throw new InvalidOperationException("Wrong series trace");
        Check(Run(Clear, "foreign", correct: true), new("Denied", 1, "", 0));
    }

    public static void Cancel()
    {
        Console.WriteLine(Legend);
        Pair("None", Omit.Cancellation, Clear, "normal", Digital, Digital);
        Pair("Before", Omit.Cancellation, Clear, "normal",
            Digital, new("Cancelled", 0, "", 0), signal: Signal.Before);
        Pair("At dispatch", Omit.Cancellation, Clear, "normal",
            Digital, new("Cancelled", 1, "", 0), signal: Signal.AtDispatch);
        Pair("After read", Omit.Cancellation, Clear, "normal",
            Digital, new("Cancelled", 1, "N", 1), signal: Signal.AfterRead);
    }

    public static void Correct()
    {
        Console.WriteLine(Legend);
        Compare("Valid", Clear, "normal", Digital, Digital);
        var invalid = new Result("Invalid argument", 1, "", 0);
        Compare("Clear typo", Clear, "typo", invalid, new("Digital", 3, "N", 1));
        Compare("Vague typo", Vague, "typo", invalid, new("Turn limit", 3, "NI", 2));
        Compare("Two typos", Clear, "twice", invalid, new("Invalid argument", 2, "", 0));
        var denied = new Result("Denied", 1, "", 0);
        Compare("Wrong series", Clear, "foreign", denied, denied);

        static void Compare(string name, string text, string script,
            Result left, Result right)
        {
            string a = Check(Run(text, script), left);
            string b = Check(Run(text, script, correct: true), right);
            Console.WriteLine($"{name} | reject {a} | correct {b}");
        }
    }

    public static void Routes()
    {
        Compare("Explicit", Clear, Digital);
        Compare("Ambiguous", Vague, AskBoth);
        Compare("Corridor", Corridor, new("Whiteboard", 2, "N", 1));

        static void Compare(string name, string note, Result expected)
        {
            string Fixed(bool eager)
            {
                var store = new Store(note);
                var use = Used(store.Get(new Read(Allowed, "N")).Text);
                if (eager || use is null) store.Get(new Read(Allowed, "I"));
                if (store.Calls != (eager ? "NI" : expected.Calls) ||
                    (use ?? "Ask") != expected.Reason)
                    throw new InvalidOperationException("Fixed route");
                return $"{use ?? "Ask"}/{store.Calls.Length}";
            }
            var loop = Run(note);
            Check(loop, expected);
            Console.WriteLine($"{name} | both {Fixed(true)} | branch {Fixed(false)}" +
                $" | loop {loop.Reason}/{loop.Calls.Length} reads, {loop.Turns} turns");
        }
    }

    public static void Revise()
    {
        // New task. Find the same kind today. A room name is only a lead.
        Compare("Matches", "Digital", "Cedar", "Cedar");
        Compare("Changed", "Whiteboard", "Cedar", "Find digital elsewhere");
        Compare("Missing", null, "Cedar", "Verify directory");

        static void Compare(string name, string? current, string stale, string safe)
        {
            var store = new Store(Clear);
            var note = store.Get(new Read(Allowed, "N"));
            string required = Used(note.Text)!;
            string original = note.Text.EndsWith("in Cedar.", StringComparison.Ordinal)
                ? "Cedar" : "Unknown";
            // Both paths get the same second observation, a current directory row.
            var directory = new Dictionary<string, string?> { ["Cedar"] = current };
            var today = directory[original];
            string revised = today is null ? "Verify directory" :
                today == required ? original : "Find digital elsewhere";
            if (original != stale || revised != safe || required != "Digital" ||
                store.Calls != "N")
                throw new InvalidOperationException("Wrong plan");
            Console.WriteLine($"{name} | keep {original} | revise {revised}" +
                $" | still need {required}");
        }
    }
}
