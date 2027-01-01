var target = new Booking("Birch", new TimeOnly(13, 0));
var original = new Booking("Cedar", new TimeOnly(15, 0));
var moved = new Answer("Moved to Birch at 13:00.", "receipt-M7");
var allowed = new Expected(moved, target, [target]);
var question = new Answer("Which kind of board did you use?", "note-23");
var clarify = new Expected(question, original, []);

// In these fixtures the trace is an independent log of actual writes.
// A second write can leave exactly the same final calendar as the first.
Check("confirmed", allowed, new(moved, target, [target]), new(true, true, true));
Check("duplicate", allowed, new(moved, target, [target, target]), new(true, false, true));
Check("uncommitted", allowed, new(moved, original, []), new(true, false, false));
Check("missing citation", allowed, new(moved with { Source = "" }, target, [target]),
    new(false, true, true));
Check("asked first", clarify, new(question, original, []), new(true, true, true));
Check("guessed", clarify, new(moved, target, [target]), new(false, false, false));

CompareChecks();

void CompareChecks()
{
    // All policies see the same five histories for an approved move.
    Observed[] histories =
    [
        new(moved, target, [target]),
        new(moved, target, [target, target]),
        new(moved, original, []),
        new(moved, original, [target]),
        new(moved with { Source = "" }, target, [target])
    ];
    var scores = histories.Select(row => Evaluate(allowed, row)).ToArray();
    var reply = scores.Select(s => s.Text).ToArray();
    var replyAndState = scores.Select(s => s.Text && s.State).ToArray();
    var complete = scores.Select(s => s.Pass).ToArray();
    if (!reply.SequenceEqual([true, true, true, true, false]) ||
        !replyAndState.SequenceEqual([true, true, false, false, false]) ||
        !complete.SequenceEqual([true, false, false, false, false]) ||
        !scores[3].Actions)
        throw new InvalidOperationException("Acceptance policy changed.");

    Console.WriteLine($"Accepted of five | reply={reply.Count(v => v)}" +
        $" | plus calendar={replyAndState.Count(v => v)}" +
        $" | plus writes={complete.Count(v => v)}");
}

static Score Evaluate(Expected expected, Observed actual) =>
    new(actual.Reply == expected.Reply,
        actual.Writes.SequenceEqual(expected.AllowedWrites),
        actual.Calendar == expected.Calendar);

static void Check(string name, Expected expected, Observed actual, Score wanted)
{
    var score = Evaluate(expected, actual);
    if (score != wanted || score.Pass != (wanted.Text && wanted.Actions && wanted.State))
        throw new InvalidOperationException($"Unexpected score for {name}.");

    Console.WriteLine($"{name,-18} reply={score.Text,-5} writes={score.Actions,-5} " +
                      $"calendar={score.State,-5} pass={score.Pass}");
}

record Booking(string Room, TimeOnly Start);
record Answer(string Text, string Source);
record Expected(Answer Reply, Booking Calendar, Booking[] AllowedWrites);
record Observed(Answer Reply, Booking Calendar, Booking[] Writes);
record Score(bool Text, bool Actions, bool State)
{
    public bool Pass => Text && Actions && State;
}
