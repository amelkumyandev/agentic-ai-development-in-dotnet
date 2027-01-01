record Move(string Id, string Meeting, int Version, string Room,
            TimeOnly Start);
enum Phase { Waiting, Ready, Pending, Complete, Review }
record Checkpoint(int Schema, int? Policy, Move Request, Phase Stage,
                  DateTimeOffset Until, int Revision);
record Reply(string Id, int Revision, bool Approved);
enum Outcome { Waiting, Held, Review, Complete, Confirmed, Submitted,
               Conflict, Unknown, Expired, Denied, Incompatible }

static class Recovery
{
    public static readonly DateTimeOffset Noon =
        new(2026, 9, 10, 12, 0, 0, TimeSpan.Zero);
    public static readonly Move M7 =
        new("M7", "D1", 7, "Birch", new(13, 0));
    public static readonly Checkpoint Intent =
        new(2, 7, M7, Phase.Pending, Noon.AddMinutes(10), 3);

    public static Outcome? Gate(Phase stage, bool explicitState)
    {
        if (stage == Phase.Complete) return Outcome.Complete;
        if (!explicitState) return null;
        return stage switch
        {
            Phase.Pending or Phase.Ready => null,
            Phase.Waiting => Outcome.Waiting,
            _ => Outcome.Review
        };
    }

    public static Outcome? Evidence(Move move, Move[] rows, bool bind)
    {
        var matches = rows.Where(r => r.Id == move.Id).ToArray();
        if (matches.Length == 0) return null;
        if (!bind) return Outcome.Confirmed;
        if (matches.Length != 1 || matches[0] != move)
            return Outcome.Conflict;
        return Outcome.Confirmed;
    }

    public static Outcome Resume(Journal data, DateTimeOffset now,
        bool reconcile = true, bool bind = true, bool explicitState = true,
        bool checkSchema = true, bool checkPolicy = true,
        bool authorized = true, bool definitive = true)
    {
        var saved = data.Load();
        if (checkSchema && saved.Schema != 2)
            return Outcome.Incompatible;
        if (Gate(saved.Stage, explicitState) is Outcome stop)
            return stop;

        if (reconcile)
        {
            var result = Evidence(saved.Request, data.Rows(), bind);
            if (result == Outcome.Conflict) return Outcome.Conflict;
            if (result == Outcome.Confirmed)
            {
                data.Save(saved with { Stage = Phase.Complete });
                return Outcome.Confirmed;
            }
            if (!definitive) return Outcome.Unknown;
        }

        if (now >= saved.Until) return Outcome.Expired;
        if (!authorized) return Outcome.Denied;
        if (checkPolicy && saved.Policy != 7) return Outcome.Review;
        data.Save(saved with { Stage = Phase.Pending });
        data.Append(saved.Request);
        data.Save(saved with { Stage = Phase.Complete });
        return Outcome.Submitted;
    }

    public static bool Accept(Journal data, Reply reply, bool correlate)
    {
        var saved = data.Load();
        if (saved.Stage != Phase.Waiting) return false;
        if (correlate && (reply.Id != saved.Request.Id ||
                          reply.Revision != saved.Revision))
            return false;
        var next = reply.Approved ? Phase.Ready : Phase.Review;
        data.Save(saved with { Stage = next });
        return true;
    }
}
