using static System.FormattableString;

internal static class Information
{
    public static void Run()
    {
        const int cases = 6;
        const int question = 5;
        const int lookup = 1;
        int? firstSaving = null;

        Console.WriteLine("Batch minutes for six requests");
        Console.WriteLine("Resolved   Ask now   Read first");
        for (int resolved = 0; resolved <= cases; resolved++)
        {
            int askNow = 0, readFirst = 0;
            for (int i = 0; i < cases; i++)
            {
                // Explicit notes and organizer replies are correct.
                Board needed = i % 2 == 0
                    ? Board.Digital : Board.Whiteboard;
                Board? note = i < resolved ? needed : null;
                askNow += question;
                readFirst += lookup;
                if (note is null)
                    readFirst += question;

                CheckRoutes(needed, note);
            }

            int expected = cases * lookup + (cases - resolved) * question;
            if (askNow != cases * question || readFirst != expected)
                throw new InvalidOperationException("Wrong batch cost.");
            if (readFirst < askNow)
                firstSaving ??= resolved;

            Console.WriteLine(
                Invariant($"{resolved,8}{askNow,10}{readFirst,13}"));
        }

        if (firstSaving != 2)
            throw new InvalidOperationException("Wrong crossover.");
        Console.WriteLine(Invariant($"First saving at {firstSaving}/6."));
        UpdateBelief();
    }

    private static void UpdateBelief()
    {
        // A whiteboard photo also counts as a saved image.
        (Board Used, bool SavedImage)[] histories =
        [
            (Board.Digital, true),
            (Board.Digital, true),
            (Board.Digital, true),
            (Board.Whiteboard, true),
            (Board.Whiteboard, false),
            (Board.Whiteboard, false)
        ];

        var matches = histories.Where(h => h.SavedImage).ToArray();
        int digital = matches.Count(h => h.Used == Board.Digital);
        int total = matches.Length;
        if (digital != 3 || total != 4)
            throw new InvalidOperationException("Wrong evidence count.");

        Console.WriteLine(
            Invariant($"P(digital | saved image) = {digital}/{total}"));
        var decision = Choose(Need.Unresolved);
        if (decision is not Ask)
            throw new InvalidOperationException("Guessed a board.");
        Console.WriteLine("Board still unconfirmed. Ask the organizer.");
    }

    private static Decision Choose(Need need) =>
        Schedule.Choose(Sample.Rooms, 6, need, Sample.Common,
            TimeSpan.FromMinutes(30));

    private static void CheckRoutes(Board needed, Board? note)
    {
        // An answer to a question supplies the confirmed type.
        Need answer = needed == Board.Digital
            ? Need.Digital : Need.Whiteboard;
        Decision askNow = Choose(answer);
        Trace trace = Host.Run(Need.Previous, Host.Fixed, true, () => note);
        Decision initial = note is null ? new Ask() : askNow;
        if (askNow is not Suggest || trace != new Trace(initial, 2, 1))
            throw new InvalidOperationException("Routes disagree.");
    }
}
