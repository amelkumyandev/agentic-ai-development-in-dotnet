if (args is ["finish"])
{
    Finish.Run();
    return;
}

var directory = new[]
{
    new Slot("Birch", new TimeOnly(13, 0), ["digital"]),
    new Slot("Oak", new TimeOnly(14, 0), ["digital", "whiteboard"])
};
var request = new Request("review", "digital", new TimeOnly(12, 0), new TimeOnly(15, 0));
var expected = new Move("review", "Birch", new TimeOnly(13, 0));
var approval = new Approval("M7", expected);
var calendar = new BookingService();
var queue = new PendingWork();

// A shadow run can read the directory but has no reference to the booking service.
var baseline = Plan(request, directory);
var candidate = Plan(request, directory, preferLatest: true);
Require(baseline == expected && candidate != expected && calendar.Writes == 0);
Console.WriteLine($"Shadow selected {candidate?.Room}. Release blocked. No writes.");
CompareSelection();

var corrected = Plan(request, directory, preferLatest: false);
Require(corrected == expected);
var host = new Host(calendar, queue);
Require(host.Submit(candidate, approval) == Result.NeedsApproval);
Require(calendar.Writes == 0);

// Admit one operation. The service commits but loses the reply.
var reply = host.Submit(corrected, approval);
Require(reply == Result.Unknown && queue.Current == approval && calendar.Writes == 1);
Console.WriteLine("M7 pending. Reply lost after commit.");

// Roll back the host while leaving the service and pending work intact.
var emptyQueue = new PendingWork();
var reset = new Host(calendar, emptyQueue) { WritesEnabled = false };
var lost = reset.Reconcile();
Require(lost == Result.Idle && calendar.Receipt(approval.Id) == expected);
Require(calendar.Writes == 1 && queue.Current == approval);

var previous = new Host(calendar, queue) { WritesEnabled = false };
Require(previous.Submit(corrected, approval) == Result.Paused);
var retained = previous.Reconcile();
Require(retained == Result.Confirmed);
Console.WriteLine($"New queue={lost} | retained queue={retained}" +
    $" | writes={calendar.Writes}");
Require(previous.Reconcile() == Result.Idle);
Require(queue.Current is null && calendar.Writes == 1 && calendar.Current == expected);
Console.WriteLine("M7 confirmed after rollback. Birch at 13:00. One receipt.");

// A missing receipt leaves uncertainty. It does not authorize a replacement.
queue.Current = new Approval("M8", expected);
Require(previous.Reconcile() == Result.Unknown && queue.Current?.Id == "M8");
Require(calendar.Writes == 1);
Console.WriteLine("M8 remains pending for review.");

void CompareSelection()
{
    bool feasible = candidate is not null &&
        candidate.Meeting == request.Meeting &&
        directory.Any(slot => slot.Room == candidate.Room &&
            slot.Start == candidate.Start &&
            slot.Start > request.After && slot.Start < request.Before &&
            slot.Equipment.Contains(request.Board));
    bool earliest = candidate == expected;
    Require(feasible && !earliest && calendar.Writes == 0);
    Console.WriteLine($"Oak | fits={feasible} | earliest={earliest}");
}

static Move? Plan(Request request, IEnumerable<Slot> directory, bool preferLatest = false)
{
    var eligible = directory.Where(s => s.Start > request.After && s.Start < request.Before &&
                                        s.Equipment.Contains(request.Board));
    Slot? slot = preferLatest ? eligible.MaxBy(s => s.Start) : eligible.MinBy(s => s.Start);
    return slot is null ? null : new Move(request.Meeting, slot.Room, slot.Start);
}

static void Require(bool condition)
{
    if (!condition) throw new InvalidOperationException("Release check failed.");
}

record Request(string Meeting, string Board, TimeOnly After, TimeOnly Before);
record Slot(string Room, TimeOnly Start, string[] Equipment);
record Move(string Meeting, string Room, TimeOnly Start);
record Approval(string Id, Move Target);
enum Result { Unknown, Confirmed, Idle, NeedsApproval, Paused }

sealed class PendingWork
{
    public Approval? Current { get; set; }
}

sealed class Host(BookingService service, PendingWork pending)
{
    public bool WritesEnabled { get; init; } = true;

    public Result Submit(Move? proposal, Approval approval)
    {
        if (!WritesEnabled || pending.Current is not null) return Result.Paused;
        if (proposal is null || proposal != approval.Target) return Result.NeedsApproval;
        pending.Current = approval;
        try
        {
            service.Commit(approval);
            return Reconcile();
        }
        catch (TimeoutException)
        {
            return Result.Unknown;
        }
    }

    public Result Reconcile()
    {
        if (pending.Current is not { } operation) return Result.Idle;
        if (service.Receipt(operation.Id) != operation.Target) return Result.Unknown;
        pending.Current = null;
        return Result.Confirmed;
    }
}

// This fixture owns a single meeting and serializes all calls.
sealed class BookingService
{
    private readonly Dictionary<string, Move> receipts = [];
    public int Writes { get; private set; }
    public Move Current { get; private set; } = new("review", "Cedar", new TimeOnly(15, 0));

    public Move? Receipt(string id) => receipts.GetValueOrDefault(id);

    public void Commit(Approval command)
    {
        if (Receipt(command.Id) is { } recorded)
        {
            if (recorded != command.Target) throw new InvalidOperationException("Reused operation ID.");
            return;
        }
        if (command.Target.Meeting != Current.Meeting)
            throw new InvalidOperationException("Wrong meeting.");

        receipts.Add(command.Id, command.Target);
        Current = command.Target;
        Writes++;
        throw new TimeoutException("Simulated lost reply.");
    }
}
