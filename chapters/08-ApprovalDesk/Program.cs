var now = new DateTimeOffset(2026, 6, 4, 9, 0, 0, TimeSpan.Zero);
var meeting = new Meeting("D1", "Alex", 7, "Cedar", now.AddHours(6));
var move = new Move("D1", 7, "Birch", now.AddHours(4));
var approval = new Approval("Alex", move, now.AddMinutes(10));
var calendar = new Calendar(meeting);
Console.WriteLine($"Approved {move.MeetingId} v{move.Version} in {move.Room} at {move.Start:u}");

Check("Later time", move with { Start = move.Start.AddHours(1) }, Decision.Changed);
Check("Other room", move with { Room = "Oak" }, Decision.Changed);
Check("Other caller", move, Decision.Denied, caller: "Sam");
Check("At expiry", move, Decision.Expired, at: approval.Expires);
Check("Permission revoked", move, Decision.Denied, canEdit: false);
Check("Exact proposal", move, Decision.Applied);
Check("Replay after edit", move, Decision.Stale);
if (calendar.Writes != 1 || calendar.Current != meeting with { Version = 8, Room = "Birch", Start = move.Start })
    throw new InvalidOperationException("Expected exactly one matching change.");

void Check(string label, Move request, Decision expected,
    string caller = "Alex", bool canEdit = true, DateTimeOffset? at = null)
{
    var before = calendar.Current;
    var actual = calendar.Apply(request, approval, caller, canEdit, at ?? now);
    if (actual != expected || (actual != Decision.Applied && before != calendar.Current))
        throw new InvalidOperationException($"Unexpected effect for {label}.");
    Console.WriteLine($"{label} -> {actual} (writes {calendar.Writes})");
}

record Meeting(string Id, string Owner, int Version, string Room, DateTimeOffset Start);
record Move(string MeetingId, int Version, string Room, DateTimeOffset Start);
record Approval(string Organizer, Move Proposal, DateTimeOffset Expires);
enum Decision { Denied, Changed, Expired, Stale, Applied }

sealed class Calendar(Meeting meeting)
{
    public Meeting Current { get; private set; } = meeting;
    public int Writes { get; private set; }

    // The host supplies the identity, permission, saved approval and clock.
    // This exercise processes one command at a time.
    public Decision Apply(Move request, Approval approval, string caller,
        bool canEdit, DateTimeOffset now)
    {
        if (!canEdit || caller != Current.Owner || caller != approval.Organizer)
            return Decision.Denied;
        if (now >= approval.Expires)
            return Decision.Expired;
        if (request != approval.Proposal || request.MeetingId != Current.Id)
            return Decision.Changed;
        if (request.Version != Current.Version)
            return Decision.Stale;

        Current = Current with
        {
            Room = request.Room, Start = request.Start, Version = checked(Current.Version + 1)
        };
        Writes++;
        return Decision.Applied;
    }
}
