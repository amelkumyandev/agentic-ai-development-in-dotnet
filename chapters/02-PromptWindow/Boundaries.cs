internal static class Boundaries
{
    private static int CommonPrefix(string[] left, string[] right) =>
        left.Zip(right).TakeWhile(pair => pair.First == pair.Second).Count();

    public static void Run()
    {
        string[] from = ["Move", "Cedar", "to", "Birch"];
        string[] to = ["Move", "Birch", "to", "Cedar"];
        bool bag = from.Order(StringComparer.Ordinal)
            .SequenceEqual(to.Order(StringComparer.Ordinal));
        bool ordered = from.SequenceEqual(to);
        if (!bag || ordered)
            throw new InvalidOperationException("Direction lost.");
        Console.WriteLine($"Same request? counts={bag} ordered={ordered}");

        string[] rule = Prompt.Rule.Split(' ');
        int early = CommonPrefix(["M7", .. rule], ["M8", .. rule]);
        int late = CommonPrefix([.. rule, "M7"], [.. rule, "M8"]);
        if (early != 0 || late != 3)
            throw new InvalidOperationException("Check shared positions.");
        Console.WriteLine($"Shared words | ID first={early} rule first={late}");

        const string example = "Example Birch";
        int required = Prompt.Encode($"{Prompt.Rule} {Prompt.Request}").Length;
        int optional = Prompt.Encode(example).Length;
        Console.WriteLine("Slots   Strict fit   Inclusive fit");
        for (int window = 10; window <= 13; window++)
        {
            int free = window - Prompt.Reply - Prompt.Tool - required;
            string strict = free < 0 ? "Stop"
                : optional < free ? "Keep" : "Drop";
            var ids = Prompt.Pack(window, example);
            string inclusive = ids is null ? "Stop"
                : ids.Length == required ? "Drop" : "Keep";
            string expected = window switch
            {
                10 => "Stop",
                13 => "Keep",
                _ => "Drop"
            };
            if (inclusive != expected ||
                strict != (window == 10 ? "Stop" : "Drop"))
                throw new InvalidOperationException("Exact fit changed.");
            Console.WriteLine($"{window,5}   {strict,-12} {inclusive}");
        }
    }
}
