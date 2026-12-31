enum Need { Unresolved, NotRequired, Digital, Whiteboard, Previous }

sealed record Window(TimeOnly Start, TimeOnly End);
abstract record Decision;
sealed record Suggest(string Id, TimeOnly Start) : Decision;
sealed record Ask : Decision;
sealed record NoMatch : Decision;
sealed record Refuse : Decision;

static class Schedule
{
    public static Decision Choose(Room[] rooms, int people, Need need,
        Window free, TimeSpan duration)
    {
        if (people <= 0 || duration <= TimeSpan.Zero ||
            free.Start >= free.End)
            return new Refuse();

        if (need is Need.Unresolved or Need.Previous)
            return new Ask();

        if (need is not (Need.NotRequired or Need.Digital
            or Need.Whiteboard))
            return new Refuse();

        var first = rooms
            .Where(r => r.Seats >= people && Suitable(r, need))
            .Select(r => new
            {
                Room = r, Start = Overlap(r, free, duration)
            })
            .Where(x => x.Start.HasValue)
            .OrderBy(x => x.Start)
            .FirstOrDefault();

        if (first?.Start is not TimeOnly start)
            return new NoMatch();

        return new Suggest(first.Room.Id, start);
    }

    static bool Suitable(Room room, Need need) => need switch
    {
        Need.NotRequired => true,
        Need.Digital => room.Board == Board.Digital,
        Need.Whiteboard => room.Board == Board.Whiteboard,
        _ => false
    };

    static TimeOnly? Overlap(Room room, Window free, TimeSpan duration)
    {
        var start = room.Start > free.Start ? room.Start : free.Start;
        var end = room.End < free.End ? room.End : free.End;
        if (end <= start || end - start < duration)
            return null;

        return start;
    }
}
