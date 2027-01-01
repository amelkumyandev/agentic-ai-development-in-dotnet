using Microsoft.ML.Tokenizers;

internal static class Tokens
{
    public static void Run()
    {
        var codec = TiktokenTokenizer.CreateForEncoding("cl100k_base");

        void Inspect(string text, params int[] expected)
        {
            var ids = codec.EncodeToIds(text);
            if (!ids.SequenceEqual(expected) || codec.Decode(ids) != text)
                throw new InvalidOperationException("Encoding changed.");

            int words = text.Split(' ',
                StringSplitOptions.RemoveEmptyEntries).Length;
            Console.WriteLine($"'{text}' words={words} tokens={ids.Count}" +
                $" [{string.Join(", ", ids)}]");
        }

        Inspect("Find a room", 10086, 264, 3130);
        Inspect("Birch", 33, 404, 331);
        Inspect(" Birch", 88088);
        Inspect("Find Birch at 13:00.", 10086, 88088, 520, 220,
            1032, 25, 410, 13);

        const string input = "Find Birch at 13:00.";
        const int slots = 6;
        bool byWords = input.Split(' ').Length <= slots;
        bool byTokens = codec.CountTokens(input) <= slots;
        if (!byWords || byTokens)
            throw new InvalidOperationException("Expected a false fit.");
        Console.WriteLine($"Six slots | words={byWords} tokens={byTokens}");

        int apart = codec.CountTokens("book") + codec.CountTokens("ing");
        int together = codec.CountTokens("booking");
        if (apart != 2 || together != 1)
            throw new InvalidOperationException("Unexpected boundary.");
        Console.WriteLine($"book + ing | apart={apart} joined={together}");
    }
}
