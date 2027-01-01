internal static class Prompt
{
    private static readonly string[] Vocabulary =
        ["Find", "a", "room", "Ask", "before", "booking", "Example", "Birch"];

    public const string Rule = "Ask before booking";
    public const string Request = "Find a room";
    public const int Reply = 3, Tool = 2;

    public static int[] Encode(string text) =>
        text.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(word => Array.IndexOf(Vocabulary, word) is >= 0 and var id
                ? id : throw new ArgumentException($"Unknown word {word}."))
            .ToArray();

    public static string Decode(int[] ids) =>
        string.Join(' ', ids.Select(id => Vocabulary[id]));

    public static int[]? Pack(int window, string example)
    {
        if (window < 0)
            throw new ArgumentOutOfRangeException(nameof(window));

        int space = window - Tool - Reply;
        int[] required = Encode($"{Rule} {Request}");
        if (space < required.Length)
            return null;

        int[] extra = Encode(example);
        return extra.Length <= space - required.Length
            ? [.. required, .. extra] : required;
    }

    public static void Run()
    {
        Check(14, "Example Birch", "Keep example");
        Check(14, "Example Find a room", "Drop example");
        Check(10, "Example Birch", "Stop");

        try { Encode("Find Cedar"); }
        catch (ArgumentException) { return; }
        throw new InvalidOperationException("Unknown word accepted.");
    }

    public static void Check(int window, string example, string expected)
    {
        int[]? ids = Pack(window, example);
        string required = $"{Rule} {Request}";
        string? text = ids is null ? null : Decode(ids);
        string choice = text is null ? "Stop"
            : text == required ? "Drop example" : "Keep example";

        if (choice != expected || (text is not null &&
            text != required && text != $"{required} {example}"))
            throw new InvalidOperationException("Prompt contract failed.");

        if (ids is null)
        {
            int slots = window - Reply - Tool;
            Console.WriteLine($"Stop | {slots} input slots for 6 required");
            return;
        }
        if (ids.Length + Tool + Reply > window)
            throw new InvalidOperationException("Window exceeded.");

        Console.WriteLine($"{choice} | [{string.Join(", ", ids)}]");
        Console.WriteLine($"Input {ids.Length} + tool {Tool} " +
            $"+ reply {Reply} <= {window}");
    }
}
