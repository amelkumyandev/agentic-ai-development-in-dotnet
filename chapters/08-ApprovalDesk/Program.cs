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

// Each row gets a pair of calendars starting from the same snapshot.
Compare(Guard.Proposal, move with { Room = "Oak" }, Decision.Changed);
Compare(Guard.Proposal, move with { Start = move.Start.AddHours(1) }, Decision.Changed);
Compare(Guard.Permission, move, Decision.Denied, canEdit: false);
Compare(Guard.Owner, move, Decision.Denied, initial: meeting with { Owner = "Sam" });
Compare(Guard.Expiry, move, Decision.Expired, at: approval.Expires);
Compare(Guard.Version, move, Decision.Stale,
    initial: meeting with { Version = 8, Room = "Oak" });

void Compare(Guard guard, Move request, Decision guarded,
    bool canEdit = true, DateTimeOffset? at = null, Meeting? initial = null)
{
    var snapshot = initial ?? meeting;
    Trace(guard, Decision.Applied);
    Trace(Guard.None, guarded);

    void Trace(Guard omit, Decision expected)
    {
        var copy = new Calendar(snapshot);
        var decision = omit == Guard.None
            ? copy.Apply(request, approval, "Alex", canEdit, at ?? now)
            : copy.TryOmission(request, approval, canEdit, at ?? now, omit);
        bool applied = expected == Decision.Applied;
        var after = applied ? snapshot with
        {
            Room = request.Room, Start = request.Start, Version = snapshot.Version + 1
        } : snapshot;
        if (decision != expected || copy.Current != after || copy.Writes != (applied ? 1 : 0))
            throw new InvalidOperationException($"Unexpected calendar for {guard}.");
        string policy = omit == Guard.None ? "with" : "without";
        Console.WriteLine($"{policy} {guard} -> {decision} | {after.Room} " +
            $"{after.Start:HH:mm} v{after.Version} | writes {copy.Writes}");
    }
}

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
enum Guard { None, Proposal, Permission, Owner, Expiry, Version }
enum Decision { Denied, Changed, Expired, Stale, Applied }

sealed class Calendar(Meeting meeting)
{
    public Meeting Current { get; private set; } = meeting;
    public int Writes { get; private set; }

    // The host supplies the identity, permission, saved approval and clock.
    // This exercise processes one command at a time.
    public Decision Apply(Move request, Approval approval, string caller,
        bool canEdit, DateTimeOffset now) =>
        Decide(request, approval, caller, canEdit, now, Guard.None);

    // Only the experiment can remove a guard on a throwaway calendar.
    internal Decision TryOmission(Move request, Approval approval,
        bool canEdit, DateTimeOffset now, Guard omitted) =>
        Decide(request, approval, "Alex", canEdit, now, omitted);

    private Decision Decide(Move request, Approval approval, string caller,
        bool canEdit, DateTimeOffset now, Guard omitInTest)
    {
        if ((omitInTest != Guard.Permission && !canEdit) ||
            (omitInTest != Guard.Owner && caller != Current.Owner) ||
            caller != approval.Organizer)
            return Decision.Denied;
        if (omitInTest != Guard.Expiry && now >= approval.Expires)
            return Decision.Expired;
        if ((omitInTest != Guard.Proposal && request != approval.Proposal) ||
            request.MeetingId != Current.Id)
            return Decision.Changed;
        if (omitInTest != Guard.Version && request.Version != Current.Version)
            return Decision.Stale;

        Current = Current with
        {
            Room = request.Room, Start = request.Start, Version = checked(Current.Version + 1)
        };
        Writes++;
        return Decision.Applied;
    }
}
