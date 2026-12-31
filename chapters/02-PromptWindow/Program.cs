// A tiny reversible vocabulary for this exercise only. Whitespace separates tokens.
string[] vocabulary = ["Find", "a", "room", "Ask", "before", "booking", "Example", "Birch"];
const string rule = "Ask before booking";
const string request = "Find a room";
const int reply = 3, toolResult = 2;

Check(14, "Example Birch", "Keep example");
Check(14, "Example Find a room", "Drop example");
Check(10, "Example Birch", "Stop");

void Check(int window, string example, string expected)
{
    var required = Encode($"{rule} {request}");
    var optional = Encode(example);
    int space = window - reply - toolResult;
    if (required.Length > space)
    {
        if (expected != "Stop")
            throw new InvalidOperationException("Incorrect refusal.");
        Console.WriteLine($"Stop | {space} input slots for {required.Length} required tokens");
        return;
    }

    bool fits = required.Length + optional.Length <= space;
    int[] sent = fits ? [.. required, .. optional] : required;
    string choice = fits ? "Keep example" : "Drop example";
    string decoded = string.Join(' ', sent.Select(id => vocabulary[id]));
    if (expected != choice || sent.Length > space ||
        !decoded.StartsWith($"{rule} {request}", StringComparison.Ordinal))
        throw new InvalidOperationException("Prompt contract failed.");

    Console.WriteLine($"{choice} | [{string.Join(", ", sent)}] | {decoded}");
    Console.WriteLine($"Input {sent.Length} + tool {toolResult} + reply {reply} <= {window}");
}

int[] Encode(string text) => text.Split(' ', StringSplitOptions.RemoveEmptyEntries)
    .Select(word => Array.IndexOf(vocabulary, word) is >= 0 and var id
        ? id : throw new ArgumentException($"Unknown word {word}."))
    .ToArray();
