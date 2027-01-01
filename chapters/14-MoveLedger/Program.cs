var approved = new Move("M7", "D1", 7, "Birch", new TimeOnly(13, 0));
var different = new Move("M8", "D1", 7, "Oak", new TimeOnly(14, 0));
foreach (var fault in new[] { Fault.None, Fault.BeforeDelivery, Fault.AfterCommit })
{
    var service = new BookingService();
    var host = new Host(service);
    var first = host.Send(approved, fault);
    var observed = host.Reconcile(approved);

    if (first != (fault == Fault.None ? Status.Committed : Status.Unknown))
        throw new InvalidOperationException("Reported a move without confirmation.");
    if (fault == Fault.BeforeDelivery)
    {
        // A missing record cannot prove that the request will never arrive.
        if (observed != Status.Unknown || host.Send(different, Fault.None) != Status.Paused
            || service.Writes != 0 || service.Receipts != 0)
            throw new InvalidOperationException("Unresolved M7 failed to block M8.");

        // The same approval is still valid. This service supports a replay of M7.
        if (host.Send(approved, Fault.None) != Status.Committed)
            throw new InvalidOperationException("Same-command recovery failed.");
    }
    else if (observed != Status.Committed)
        throw new InvalidOperationException("Expected a receipt.");

    if (service.Apply(approved) != Status.Committed
        || service.Apply(approved with { Room = "Oak" }) != Status.Conflict
        || service.Writes != 1 || service.Receipts != 1
        || service.Current != new Meeting("D1", 8, "Birch", new TimeOnly(13, 0)))
        throw new InvalidOperationException("Expected one matching change and receipt.");
    Console.WriteLine($"{fault} -> initial {first}, lookup {observed}, final Birch 13:00, writes {service.Writes}");
}

Comparison.Run(approved);

var edited = new BookingService();
if (edited.Apply(different) != Status.Committed || edited.Apply(approved) != Status.Stale
    || edited.Current.Room != "Oak" || edited.Writes != 1)
    throw new InvalidOperationException("A newer edit was overwritten.");
Console.WriteLine("Competing edit -> stale M7 rejected.");

record Move(string Id, string MeetingId, int Version, string Room, TimeOnly Start);
record Meeting(string Id, int Version, string Room, TimeOnly Start);
enum Fault { None, BeforeDelivery, AfterCommit }
enum Status { Unknown, Paused, Committed, Conflict, Stale }

sealed class Host(BookingService service)
{
    private Move? pending;

    // Inputs here are already authorized. The host processes one command at a time.
    public Status Send(Move move, Fault fault)
    {
        if (pending is not null && pending != move)
            return Status.Paused;
        pending = move;
        if (fault == Fault.BeforeDelivery)
            return Status.Unknown;
        var response = service.Apply(move);
        if (fault == Fault.AfterCommit)
            return Status.Unknown;
        pending = null;
        return response;
    }

    public Status Reconcile(Move move)
    {
        var status = service.Lookup(move);
        if (pending == move && status is Status.Committed or Status.Stale)
            pending = null;
        return status;
    }
}

sealed class BookingService(bool retainReceipts = true)
{
    private readonly Dictionary<string, (Move Command, Status Result)> receipts = [];
    public Meeting Current { get; private set; } = new("D1", 7, "Cedar", new(15, 0));
    public int Writes { get; private set; }
    public int Receipts => receipts.Count;

    public Status Lookup(Move move)
    {
        if (!receipts.TryGetValue(move.Id, out var saved))
            return Status.Unknown;
        return saved.Command == move ? saved.Result : Status.Conflict;
    }

    // One synchronous, serialized operation in this in-memory simulation.
    public Status Apply(Move move)
    {
        var prior = Lookup(move);
        if (prior != Status.Unknown)
            return prior;
        var result = Status.Stale;
        if (move.MeetingId == Current.Id && move.Version == Current.Version)
        {
            Current = new(Current.Id, Current.Version + 1, move.Room, move.Start);
            Writes++;
            result = Status.Committed;
        }
        if (retainReceipts)
            receipts.Add(move.Id, (move, result));
        return result;
    }
}
