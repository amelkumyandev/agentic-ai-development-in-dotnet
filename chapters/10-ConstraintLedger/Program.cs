// The host has already checked who supplied each turn. Only organizer
// instructions can change the deadline. The record is independent of summaries.
Turn[] history =
[
    new("U1", Speaker.Organizer, "Find a slot starting before three.", new(15, 0)),
    new("T1", Speaker.Directory, "Cedar is booked."),
    new("U2", Speaker.Organizer, "Try Birch."),
    new("T2", Speaker.Directory, "Birch has a digital board."),
    new("T3", Speaker.Directory, "Birch is open at 14:30 and 15:00."),
    new("U3", Speaker.Organizer, "Check Oak too."),
    new("T4", Speaker.Directory, "Oak is closed.")
];
var ledger = Recover(history);
Console.WriteLine($"Original deadline {ledger.Before:HH:mm} from {ledger.Source}");
if (ledger != new Deadline(new(15, 0), "U1"))
    throw new InvalidOperationException("Lost the original instruction.");

Summary[] drafts =
[
    new("S1", "Try Birch before three.", new(15, 0)),
    new("S2", "Try Birch.", null)
];
var tail = history.TakeLast(3);
if (tail.Any(turn => turn.Before.HasValue))
    throw new InvalidOperationException("Expected the short history to lose U1.");

TimeOnly[] available = [new(14, 30), new(15, 0)];
foreach (var draft in drafts)
{
    // First inspect the search we would have issued, without calling a tool.
    var proposed = available.Where(t => !draft.Before.HasValue || t < draft.Before).ToArray();
    var actual = available.Where(t => t < ledger.Before).ToArray();
    Console.WriteLine($"{draft.Id} {draft.Text} Candidate times {Show(proposed)}");
    Console.WriteLine($"  Search with {ledger.Source} -> {Show(actual)}");
    if (proposed.Length != (draft.Id == "S1" ? 1 : 2)
        || !actual.SequenceEqual([new TimeOnly(14, 30)]))
        throw new InvalidOperationException("Unexpected search window.");
}

Comparison.Run(history, available, Recover);

var firstLoss = drafts.First(draft => draft.Before != ledger.Before);
Console.WriteLine($"First mismatch at {firstLoss.Id}. Restored {ledger.Source}.");
if (firstLoss.Id != "S2")
    throw new InvalidOperationException("Wrong point of drift.");

static string Show(TimeOnly[] slots) => string.Join(", ", slots.Select(t => t.ToString("HH:mm")));

static Deadline Recover(IEnumerable<Turn> history)
{
    var instruction = history.LastOrDefault(t => t.Speaker == Speaker.Organizer && t.Before.HasValue);
    if (instruction?.Before is not TimeOnly limit)
        throw new InvalidOperationException("Ask the organizer for the deadline.");
    return new Deadline(limit, instruction.Id);
}

enum Speaker { Organizer, Directory }
record Turn(string Id, Speaker Speaker, string Text, TimeOnly? Before = null);
record Summary(string Id, string Text, TimeOnly? Before);
record Deadline(TimeOnly Before, string Source);
