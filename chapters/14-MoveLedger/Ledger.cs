record Move(string Id, string MeetingId, int Version,
            string Room, TimeOnly Start);
record Meeting(string Id, int Version, string Room, TimeOnly Start);
enum Fault { None, BeforeDelivery, AfterCommit }
enum Status { Unknown, Paused, Committed, Conflict, Stale, Denied }

sealed class BookingService(bool retain = true, bool guard = true,
                           bool bind = true)
{
    readonly Dictionary<string, (Move Command, Status Result)> receipts = [];
    public Meeting Current { get; private set; } =
        new("D1", 7, "Cedar", new(15, 0));
    public int Writes { get; private set; }
    public int Receipts => receipts.Count;

    public Status Lookup(Move move)
    {
        if (!receipts.TryGetValue(move.Id, out var saved))
            return Status.Unknown;
        if (bind && saved.Command != move) return Status.Conflict;
        return saved.Result;
    }

    // Serialized calls. The later database trial tests the commit boundary.
    public Status Apply(Move move)
    {
        var prior = Lookup(move);
        if (prior != Status.Unknown) return prior;
        var result = Status.Stale;
        if (move.MeetingId == Current.Id &&
            (!guard || move.Version == Current.Version))
        {
            Current = new(Current.Id, checked(Current.Version + 1),
                          move.Room, move.Start);
            Writes++;
            result = Status.Committed;
        }
        if (retain) receipts.Add(move.Id, (move, result));
        return result;
    }
}

sealed class Host(BookingService service, bool pause = true)
{
    Move? pending;
    public Status Send(Move move, Fault fault, bool allowed = true)
    {
        if (!allowed) return Status.Denied;
        if (pause && pending != null && pending != move)
            return Status.Paused;
        pending = move;
        if (fault == Fault.BeforeDelivery) return Status.Unknown;
        var response = service.Apply(move);
        if (fault == Fault.AfterCommit) return Status.Unknown;
        pending = null;
        return response;
    }

    public Status Reconcile(Move move)
    {
        var result = service.Lookup(move);
        if (move == pending && result is Status.Committed or Status.Stale)
            pending = null;
        return result;
    }
}
