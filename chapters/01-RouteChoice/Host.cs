enum Step { Ask, Search, ReadNote, Move }

sealed record Trace(Decision Result, int Turns, int Reads);

static class Host
{
    // A known transition table. No model is needed to run this policy.
    public static Step Fixed(Need need) => need switch
    {
        Need.Previous => Step.ReadNote,
        Need.Unresolved => Step.Ask,
        _ => Step.Search
    };

    public static Trace Run(Need need, Func<Need, Step> next,
        bool mayRead, Func<Board?> readNote)
    {
        int reads = 0;
        for (int turn = 1; turn <= 2; turn++)
        {
            Step step = next(need);
            switch (step)
            {
                case Step.ReadNote when need == Need.Previous
                    && mayRead && reads == 0:
                    reads++;
                    need = readNote() switch
                    {
                        Board.Digital => Need.Digital,
                        Board.Whiteboard => Need.Whiteboard,
                        _ => Need.Unresolved
                    };
                    break;

                case Step.Search:
                    var result = Schedule.Choose(Sample.Rooms, 6, need,
                        Sample.Common, TimeSpan.FromMinutes(30));
                    return new Trace(result, turn, reads);

                case Step.Ask:
                    return new Trace(new Ask(), turn, reads);

                default:
                    return new Trace(new Refuse(), turn, reads);
            }
        }

        return new Trace(new Refuse(), 2, reads);
    }
}
