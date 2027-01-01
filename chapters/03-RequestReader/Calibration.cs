internal static class Calibration
{
    // Fictional percentages and labels for proposed room codes.
    private sealed record Trial(string Id, int Confidence, bool Correct);
    private sealed record Result(int Cut, int Answers, int Errors,
        int Cost);

    private static Trial[] Development() =>
    [
        new("D1", 60, true), new("D2", 60, false),
        new("D3", 75, true), new("D4", 75, true),
        new("D5", 75, true), new("D6", 75, false),
        new("D7", 90, true), new("D8", 90, true)
    ];

    private static Trial[] HeldOut() =>
    [
        new("H1", 60, false), new("H2", 60, true),
        new("H3", 75, true), new("H4", 75, false),
        new("H5", 75, true), new("H6", 75, false),
        new("H7", 90, true), new("H8", 90, true)
    ];

    // A wrong answer costs four units. Asking costs one.
    private static Result Evaluate(Trial[] rows, int cut)
    {
        var answers = rows.Where(x => x.Confidence >= cut).ToArray();
        int errors = answers.Count(x => !x.Correct);
        int asked = rows.Length - answers.Length;
        return new Result(cut, answers.Length, errors,
            4 * errors + asked);
    }

    private static int SelectCut(Trial[] development)
    {
        int[] cuts = [0, 75, 90, 101];
        var results = cuts.Select(c => Evaluate(development, c))
            .ToArray();
        Result best = results.OrderBy(x => x.Cost)
            .ThenByDescending(x => x.Answers).First();
        Verify("Dev", development.Length, results,
            [new(0, 8, 2, 8), new(75, 6, 1, 6),
             new(90, 2, 0, 6), new(101, 0, 0, 8)]);
        return best.Cut;
    }

    public static void Run()
    {
        Trial[] dev = Development();
        int cut = SelectCut(dev);
        if (cut != 75)
            throw new InvalidOperationException("Check the tie rule.");
        Trial[] test = HeldOut();
        if (dev.Concat(test).DistinctBy(x => x.Id).Count()
            != dev.Length + test.Length)
            throw new InvalidOperationException("Repeated trial.");

        CheckBins(test);
        Verify("Held", test.Length,
            [Evaluate(test, 0), Evaluate(test, cut),
             Evaluate(test, 101)],
            [new(0, 8, 3, 12), new(75, 6, 2, 10), new(101, 0, 0, 8)]);
    }

    private static void CheckBins(Trial[] rows)
    {
        var bins = rows.GroupBy(x => x.Confidence).OrderBy(g => g.Key)
            .Select(g => (Score: g.Key,
                Errors: g.Count(x => !x.Correct),
                Size: g.Count())).ToArray();
        if (!bins.SequenceEqual([(60, 1, 2), (75, 2, 4), (90, 0, 2)]))
            throw new InvalidOperationException("Check held-out bins.");
        foreach (var (score, errors, size) in bins)
            Console.WriteLine($"Held | score={score}% " +
                $"expected error={100 - score}% " +
                $"observed={errors}/{size}");
    }

    private static void Verify(string label, int size, Result[] results,
        Result[] expected)
    {
        if (!results.SequenceEqual(expected))
            throw new InvalidOperationException(label);
        foreach (var x in results)
            Console.WriteLine($"{label} | cut={x.Cut}" +
                $" coverage={x.Answers}/{size}" +
                $" errors={x.Errors} cost={x.Cost}");
    }
}
