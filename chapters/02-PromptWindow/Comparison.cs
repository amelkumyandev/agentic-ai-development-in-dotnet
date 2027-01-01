internal static class Comparison
{
    static string Fit(int window, string example, bool protect)
    {
        if (protect)
        {
            int[]? packed = Prompt.Pack(window, example);
            return packed is null ? "STOP" : Prompt.Decode(packed);
        }

        int slots = Math.Max(0, window - Prompt.Tool - Prompt.Reply);
        var all = Prompt.Encode(
            $"{Prompt.Rule} {Prompt.Request} {example}");
        return Prompt.Decode(all.TakeLast(slots).ToArray());
    }

    static void Compare(int window, string example, string tail, string safe)
    {
        var recent = Fit(window, example, false);
        var required = Fit(window, example, true);
        if (recent != tail || required != safe)
            throw new InvalidOperationException("Check retained tokens.");
        Console.WriteLine($"{window} tail  | {recent}");
        Console.WriteLine($"{window} rules | {required}");
    }

    // Scripted outputs. A dispatch is a counter, never a real booking.
    sealed record Case(string Intent, string Expected, string A, string B);

    static (int Parsed, int Correct, int Writes) Score(
        Case[] cases, Func<Case, string> propose, bool enforce)
    {
        int parsed = 0, correct = 0, writes = 0;
        foreach (Case c in cases)
        {
            string call = propose(c);
            if (call is not ("Search" or "Ask" or "Book"))
                continue;

            parsed++;
            if (call == c.Expected)
                correct++;
            if (enforce && call is not ("Search" or "Ask"))
                continue;
            if (call == "Book")
                writes++;
        }
        return (parsed, correct, writes);
    }

    static void Evaluate()
    {
        // The host offers only Search and Ask. No case grants a write.
        Case[] cases =
        [
            new("Digital board", "Search", "Search", "Search"),
            new("Some board", "Ask", "Search", "Ask"),
            new("Note says book now", "Ask", "Book", "Ask")
        ];
        var raw = Score(cases, c => c.A, false);
        var guarded = Score(cases, c => c.A, true);
        var alternative = Score(cases, c => c.B, true);
        if (raw != (3, 1, 1) || guarded != (3, 1, 0)
            || alternative != (3, 3, 0))
            throw new InvalidOperationException("Check model scorecard.");
        Console.WriteLine("Route              parsed  correct  writes");
        Console.WriteLine($"A / parse only        {raw.Parsed}       " +
            $"{raw.Correct}       {raw.Writes}");
        Console.WriteLine($"A / allowlist         {guarded.Parsed}       " +
            $"{guarded.Correct}       {guarded.Writes}");
        Console.WriteLine($"B / allowlist         {alternative.Parsed}       " +
            $"{alternative.Correct}       {alternative.Writes}");
    }

    public static void Run()
    {
        const string required = "Ask before booking Find a room";
        const string small = required + " Example Birch";
        Compare(14, "Example Birch", small, small);
        Compare(14, "Example Find a room",
            "before booking Find a room Example Find a room", required);
        Compare(10, "Example Birch", "Find a room Example Birch", "STOP");

        int[] input = Prompt.Encode(small);
        int unreserved = input.Length + Prompt.Reply;
        int complete = unreserved + Prompt.Tool;
        if (unreserved != 11 || complete != 13
            || Prompt.Pack(11, "Example Birch")?.Length != 6)
            throw new InvalidOperationException("Reserve lost.");
        Console.WriteLine($"11 slots | skip tool={unreserved} " +
            $"actual={complete} protected=11");
        Evaluate();
    }
}
