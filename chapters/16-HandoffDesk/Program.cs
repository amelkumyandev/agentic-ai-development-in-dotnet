var request = new Goal(new TimeOnly(12, 0), new TimeOnly(15, 0));
var note = new Claim("minutes-23", "digital");
var inventory = new Claim("directory-31", "digital");
var same = new[] { note, inventory };
var conflict = new[] { note, inventory with { Board = "whiteboard" } };

// Both routes use scripted proposals, the same input facts and the same host limits.
foreach (bool split in new[] { false, true })
{
    Check(split, same, 2, "Birch at 13:00");
    Check(split, conflict, 2, "Review conflicting evidence");
    Check(split, [note, inventory with { Source = "" }], 2, "Review missing source");
}
Check(true, same, 1, "Stop at the call limit");

CompareEvidence();
CompareAllowances();

void CompareEvidence()
{
    // Change the specialist's answer while holding the original facts fixed.
    var rewritten = new Proposal(request, note,
        conflict[1] with { Board = "digital" }, "Birch", new TimeOnly(13, 0));
    var trustedReply = Review(rewritten.Window,
        [rewritten.Required, rewritten.Available], rewritten);
    var checkedReply = Review(request, conflict, rewritten);
    if (trustedReply != "Birch at 13:00" ||
        checkedReply != "Review altered evidence")
        throw new InvalidOperationException("Evidence comparison failed.");
    Console.WriteLine($"Reply alone={trustedReply} | originals={checkedReply}");

    var late = rewritten with { Start = request.Before };
    var changed = rewritten with
    {
        Window = request with { Before = request.Before.AddHours(1) }
    };
    if (Review(request, same, late) != "Review invalid start" ||
        Review(request, same, changed) != "Review altered evidence")
        throw new InvalidOperationException("The original window changed.");
}

static void CompareAllowances()
{
    // Two specialists each request one turn under a one-turn job limit.
    static int Dispatch(Budget first, Budget second)
    {
        int calls = first.TrySpend() ? 1 : 0;
        if (second.TrySpend()) calls++;
        return calls;
    }

    int separate = Dispatch(new Budget(1), new Budget(1));
    var shared = new Budget(1);
    int together = Dispatch(shared, shared);
    if (separate != 2 || together != 1 || shared.Used != 1)
        throw new InvalidOperationException("The call allowance drifted.");
    Console.WriteLine($"Separate budgets={separate} | shared={together}");
}

void Check(bool split, Claim[] claims, int limit, string expected)
{
    var budget = new Budget(limit);
    var outcome = Decide(request, claims, split, budget);
    int expectedCalls = split ? Math.Min(limit, 2) : 1;
    if (outcome != expected || budget.Used != expectedCalls)
        throw new InvalidOperationException($"Unexpected outcome {outcome}, calls {budget.Used}.");
    Console.WriteLine($"{(split ? "Pair" : "Solo")}  calls={budget.Used}/{limit}  {outcome}");
}

static string Decide(Goal goal, Claim[] claims, bool split, Budget budget)
{
    if (!budget.TrySpend()) return "Stop at the call limit";
    Handoff first = new(goal, claims[0]);
    if (split && !budget.TrySpend()) return "Stop at the call limit";

    // A second specialist receives only the first finding and the original constraints.
    Proposal result = split
        ? RoomSpecialist(first, claims[1])
        : new Proposal(goal, claims[0], claims[1], "Birch", new TimeOnly(13, 0));

    return Review(goal, claims, result);
}

static string Review(Goal goal, Claim[] claims, Proposal result)
{
    // The host keeps the originals. A delegated reply cannot amend them.
    if (result.Window != goal || result.Required != claims[0] || result.Available != claims[1])
        return "Review altered evidence";
    if (string.IsNullOrWhiteSpace(result.Required.Source) ||
        string.IsNullOrWhiteSpace(result.Available.Source))
        return "Review missing source";
    if (result.Required.Board != result.Available.Board)
        return "Review conflicting evidence";
    if (result.Start <= goal.After || result.Start >= goal.Before)
        return "Review invalid start";
    return FormattableString.Invariant($"{result.Room} at {result.Start:HH:mm}");
}

static Proposal RoomSpecialist(Handoff input, Claim inventory) =>
    new(input.Window, input.Required, inventory, "Birch", new TimeOnly(13, 0));

record Goal(TimeOnly After, TimeOnly Before);
record Claim(string Source, string Board);
record Handoff(Goal Window, Claim Required);
record Proposal(Goal Window, Claim Required, Claim Available, string Room, TimeOnly Start);

sealed class Budget(int limit)
{
    public int Used { get; private set; }

    public bool TrySpend()
    {
        if (Used >= limit) return false;
        Used++;
        return true;
    }
}
