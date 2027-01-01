internal static class Paths
{
    private sealed record Path(string Text, string Action,
        decimal First, decimal GivenFirst)
    {
        public decimal Mass => First * GivenFirst;
    }

    public static void Run()
    {
        Path[] paths =
        [
            new("Find Room",  "Search",     0.60m, 0.50m),
            new("Find Space", "Search",     0.60m, 0.40m),
            new("Find A",     "Incomplete", 0.60m, 0.10m),
            new("Ask Board",  "Clarify",    0.40m, 1.00m)
        ];

        Path best = paths.OrderByDescending(x => x.Mass).First();
        var totals = paths.GroupBy(x => x.Action)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Mass));
        if (paths.Sum(x => x.Mass) != 1 || best.Text != "Ask Board"
            || totals["Search"] != 0.54m || totals["Clarify"] != 0.40m
            || totals["Incomplete"] != 0.06m)
            throw new InvalidOperationException("Missing probability.");

        foreach (Path path in paths)
            Console.WriteLine($"{path.Text,-10} {path.Mass:F2}");
        Console.WriteLine($"Best spelling -> {best.Action}");
        Console.WriteLine($"Combined search -> {totals["Search"]:F2}");
    }
}
