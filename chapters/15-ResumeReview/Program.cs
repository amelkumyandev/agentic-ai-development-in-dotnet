using System.Text.Json;

var now = new DateTimeOffset(2026, 9, 10, 12, 0, 0, TimeSpan.Zero);
var move = new Move("M7", "Review", "Birch", new TimeOnly(13, 0));
var checkpoint = new Checkpoint(1, move, now.AddMinutes(10), Completed: false);
var folder = Directory.CreateTempSubdirectory("resume-review-");
string progress = Path.Combine(folder.FullName, "workflow.json");
string ledger = Path.Combine(folder.FullName, "bookings.json");

try
{
    // A crash here leaves the local checkpoint behind the booking service.
    Write(progress, checkpoint);
    Write(ledger, new[] { move });
    Console.WriteLine("Simulated crash after M7 committed, before the checkpoint advanced.");

    // Resume reads both files afresh. Even an expired approval cannot undo a past commit.
    Check(now.AddHours(1), Outcome.Confirmed, 1);
    Check(now.AddHours(1), Outcome.AlreadyComplete, 1);

    // A new test with authority to confirm that no write has occurred.
    Write(ledger, Array.Empty<Move>());
    Write(progress, checkpoint);
    Check(now.AddMinutes(10), Outcome.Expired, 0);
    Check(now, Outcome.Submitted, 1);
    Check(now, Outcome.AlreadyComplete, 1);

    Write(progress, checkpoint with { Version = 2 });
    Check(now, Outcome.Incompatible, 1);
    Write(progress, checkpoint with { Request = move with { Room = "Oak" } });
    Check(now, Outcome.Conflict, 1);
}
finally
{
    File.Delete(progress);
    File.Delete(ledger);
    folder.Delete();
}

void Check(DateTimeOffset clock, Outcome expected, int count)
{
    var actual = Resume(progress, ledger, clock);
    var stored = Read<Move[]>(ledger);
    if (actual != expected || stored.Length != count || stored.Any(m => m != move))
        throw new InvalidOperationException($"Unexpected result {actual}, receipts {stored.Length}.");
    Console.WriteLine($"{actual,-17} receipts={stored.Length}");
}

static Outcome Resume(string progress, string ledger, DateTimeOffset clock)
{
    var state = Read<Checkpoint>(progress);
    if (state.Version != 1) return Outcome.Incompatible;
    if (state.Completed) return Outcome.AlreadyComplete;

    var receipts = Read<Move[]>(ledger);
    var found = receipts.SingleOrDefault(x => x.Id == state.Request.Id);
    if (found is not null && found != state.Request) return Outcome.Conflict;

    if (found is null)
    {
        // Only this single-writer fixture provides a definitive absence of pending actions.
        if (clock >= state.ApprovedUntil) return Outcome.Expired;
        Write(ledger, receipts.Append(state.Request).ToArray());
    }
    Write(progress, state with { Completed = true });
    return found is null ? Outcome.Submitted : Outcome.Confirmed;
}

static void Write<T>(string path, T value) =>
    File.WriteAllText(path, JsonSerializer.Serialize(value));

static T Read<T>(string path) where T : class =>
    JsonSerializer.Deserialize<T>(File.ReadAllText(path)) ?? throw new InvalidDataException(path);

record Move(string Id, string Meeting, string Room, TimeOnly Start);
record Checkpoint(int Version, Move Request, DateTimeOffset ApprovedUntil, bool Completed);
enum Outcome { Confirmed, AlreadyComplete, Submitted, Expired, Incompatible, Conflict }
