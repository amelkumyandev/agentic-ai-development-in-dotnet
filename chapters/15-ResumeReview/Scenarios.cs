using static Recovery;

static class Scenarios
{
    static void Check(bool ok, string test)
    {
        if (!ok) throw new InvalidOperationException(test);
    }

    static (Outcome, int) Restart(string cut, bool lookup, bool expired)
    {
        using var trial = new Trial();
        Crash.Run(trial, cut);
        var now = expired ? Intent.Until : Noon;
        var result = Resume(trial.Data, now, reconcile: lookup);
        var rows = trial.Data.Rows();
        Check(rows.All(row => row == M7), "Unexpected receipt");
        if (result != Outcome.Expired)
        {
            Check(trial.Data.Load().Stage == Phase.Complete, "Progress");
            Check(Resume(trial.Data, now) == Outcome.Complete, "Repeat");
            Check(trial.Data.Rows().SequenceEqual(rows), "Extra write");
        }
        return (result, rows.Length);
    }

    public static void Starter()
    {
        var blind = Restart("after", false, false);
        var read = Restart("after", true, false);
        var late = Restart("after", false, true);
        var found = Restart("after", true, true);
        Check(blind == (Outcome.Submitted, 2), "Blind retry");
        Check(read == (Outcome.Confirmed, 1), "Reconciliation");
        Check(late == (Outcome.Expired, 1), "Clock first");
        Check(found == (Outcome.Confirmed, 1), "Receipt first");
        Console.WriteLine("After commit | decision and receipt count");
        Console.WriteLine($"Blind {blind} | read {read}");
        Console.WriteLine($"Expiry | blind {late} | read {found}");
        Console.WriteLine("Each completed case resumed again without a write");
    }

    static (Outcome, int) Try(Checkpoint state, bool detailed = true,
        bool format = true, bool policy = true, bool allowed = true,
        bool definitive = true, bool receipt = false)
    {
        using var trial = new Trial();
        trial.Data.Save(state);
        if (receipt) trial.Data.Append(M7);
        var result = Resume(trial.Data, Noon, explicitState: detailed,
            checkSchema: format, checkPolicy: policy,
            authorized: allowed, definitive: definitive);
        int count = trial.Data.Rows().Length;
        bool done = result is Outcome.Submitted or Outcome.Confirmed;
        var expected = done ? state with { Stage = Phase.Complete } : state;
        Check(trial.Data.Load() == expected, "Unexpected transition");
        return (result, count);
    }

    public static void State()
    {
        var waiting = Intent with { Stage = Phase.Waiting };
        var flag = Try(waiting, false);
        var stage = Try(waiting);
        Check(flag == (Outcome.Submitted, 1), "Flag");
        Check(stage == (Outcome.Waiting, 0), "Wait");
        foreach (bool detailed in new[] { false, true })
        {
            var done = Intent with { Stage = Phase.Complete };
            Check(Try(done, detailed, receipt: true) ==
                (Outcome.Complete, 1), "Terminal");
        }
        Check(Try(Intent with { Stage = Phase.Review }) ==
            (Outcome.Review, 0), "Hold");
        Console.WriteLine("Waiting for approval | submissions");
        Console.WriteLine($"Flag {flag.Item2} | phase {stage.Item2}");
        Console.WriteLine("Complete | both skip | Review holds");
    }

    public static void Checkpoint()
    {
        var missing = Restart("before", true, false);
        var late = Restart("before", true, true);
        var normal = Restart("none", true, false);
        var after = Restart("after", true, false);
        Check(missing == (Outcome.Submitted, 1), "Before");
        Check(late == (Outcome.Expired, 0), "Before expiry guard");
        Check(normal == (Outcome.Complete, 1), "Clean exit");
        Check(after == (Outcome.Confirmed, 1), "After");
        Console.WriteLine("Receipt first | worker stopped on either side");
        Console.WriteLine($"Before {missing} | after {after}");
        Console.WriteLine($"Before at expiry {late} | clean {normal}");
    }

    public static void Receipts()
    {
        var blind = Try(Intent, definitive: true);
        var wait = Try(Intent, definitive: false);
        var known = Try(Intent, definitive: false, receipt: true);
        Check(blind == (Outcome.Submitted, 1), "Assume missing");
        Check(wait == (Outcome.Unknown, 0), "Weak read");
        Check(known == (Outcome.Confirmed, 1), "Positive receipt");
        Console.WriteLine("Same empty read | decision and receipt count");
        Console.WriteLine($"Assume final {blind} | weak {wait}");
        Console.WriteLine($"Matching receipt {known}");
    }

    public static void Conflict()
    {
        var other = M7 with { Room = "Oak" };
        Outcome id = Evidence(M7, [other], false)!.Value;
        Outcome full = Evidence(M7, [other], true)!.Value;
        Check(id == Outcome.Confirmed && full == Outcome.Conflict, "Room");
        Check(Evidence(M7, [M7, M7], true) == Outcome.Conflict, "Twice");
        Check(Evidence(M7, [M7], true) == Outcome.Confirmed, "Exact");
        Check(Evidence(M7, [M7], false) == Outcome.Confirmed, "Key");
        using var trial = new Trial();
        trial.Data.Save(Intent);
        trial.Data.Append(other);
        Check(Resume(trial.Data, Noon) == Outcome.Conflict, "Stop");
        Check(trial.Data.Load() == Intent &&
            trial.Data.Rows().SequenceEqual([other]), "Preserve conflict");
        Console.WriteLine("M7 names Oak | checkpoint asks for Birch");
        Console.WriteLine($"ID {id} | full {full}");
        Console.WriteLine("Two M7 rows Conflict | one exact row Confirmed");
    }

    static bool Wake(bool persist, bool leave)
    {
        using var trial = new Trial();
        var waiting = Intent with { Stage = Phase.Waiting };
        Checkpoint? memory = waiting;
        if (persist) trial.Data.Save(waiting);
        if (leave) memory = null;
        if (persist) memory = trial.Data.Load();
        if (memory is null) return false;
        trial.Data.Save(memory);
        var yes = new Reply("M7", 3, true);
        bool accepted = Accept(trial.Data, yes, true);
        Check(!Accept(trial.Data, yes, true), "Duplicate callback");
        Check(trial.Data.Rows().Length == 0, "Approval wrote a booking");
        return accepted && trial.Data.Load().Stage == Phase.Ready;
    }

    public static void Wait()
    {
        bool local = Wake(false, true), saved = Wake(true, true);
        Check(!local && saved && Wake(false, false) &&
            Wake(true, false), "Resume wait");
        Console.WriteLine("Reached Ready after losing the waiting object");
        Console.WriteLine($"Local {local} | checkpoint {saved}");
        Console.WriteLine("Object retained | both Ready | no calendar write");
    }

    public static void Consent()
    {
        using var trial = new Trial();
        trial.Data.Save(Intent with { Stage = Phase.Waiting });
        var old = new Reply("M7", 2, true);
        bool strict = Accept(trial.Data, old, true);
        bool loose = Accept(trial.Data, old, false);
        Check(!strict && loose, "Stale approval");
        Check(trial.Data.Load().Stage == Phase.Ready, "Wrong transition");
        trial.Data.Save(Intent with { Stage = Phase.Waiting });
        Check(Accept(trial.Data, new Reply("M7", 3, true), true), "Valid");
        var ready = trial.Data.Load();
        var cached = Try(ready);
        var live = Try(ready, allowed: false);
        Check(cached == (Outcome.Submitted, 1), "Old permission");
        Check(live == (Outcome.Denied, 0), "Withdrawn");
        Check(Try(ready, allowed: false, receipt: true) ==
            (Outcome.Confirmed, 1), "Historical read");
        Console.WriteLine("Revision 2 answers revision 3");
        Console.WriteLine($"Unchecked {loose} | correlated {strict}");
        Console.WriteLine($"Withdrawn | cached {cached} | live {live}");
        Console.WriteLine("Existing receipt Confirmed with read permission");
    }

    public static void Schema()
    {
        var future = Intent with { Schema = 3 };
        var guess = Try(future, format: false);
        var stop = Try(future);
        Check(guess == (Outcome.Submitted, 1), "Ignored version");
        Check(stop == (Outcome.Incompatible, 0), "Unsupported version");
        Check(Try(Intent) == (Outcome.Submitted, 1), "Supported");
        Check(Try(Intent, format: false) == (Outcome.Submitted, 1), "Old");
        Console.WriteLine("Future format with the same readable fields");
        Console.WriteLine($"Ignore {guess} | check {stop}");
        Console.WriteLine("Schema 2 | one write either way");
    }

    public static void Exercise()
    {
        var old = Intent with { Policy = 6 };
        var blind = Try(old, policy: false);
        var safe = Try(old);
        Check(blind == (Outcome.Submitted, 1), "Unchecked policy");
        Check(safe == (Outcome.Review, 0), "Policy changed");
        Check(Try(Intent with { Policy = null }) ==
            (Outcome.Review, 0), "Missing policy");
        Check(Try(Intent) == (Outcome.Submitted, 1), "Current policy");
        Check(Try(old, receipt: true) == (Outcome.Confirmed, 1), "Past");
        Console.WriteLine("Saved policy 6 | current policy 7");
        Console.WriteLine($"Skip {blind} | enforce {safe}");
        Console.WriteLine("Missing Review | current Submitted | past Confirmed");
    }

    static string Plan(bool reason, bool moved, bool failed, bool certain)
    {
        if (!failed) return "Done";
        if (!reason) return "Retry";
        if (!certain) return "Review";
        return moved ? "Compensate" : "Retry";
    }

    public static void Choice()
    {
        string Pick(bool reason) => string.Join("/", new[]
        {
            Plan(reason, false, true, true),
            Plan(reason, false, true, false),
            Plan(reason, true, true, true)
        });
        string blind = Pick(false), facts = Pick(true);
        Check(blind == "Retry/Retry/Retry", "Repeat");
        Check(facts == "Retry/Review/Compensate", "Recovery decision");
        Check(Plan(false, true, false, true) == "Done" &&
              Plan(true, true, false, true) == "Done", "Success");
        Console.WriteLine("No move / uncertain / moved but equipment required");
        Console.WriteLine($"Blind {blind} | {facts}");
        Console.WriteLine("Success | both Done | no plan executes a write");
    }
}
