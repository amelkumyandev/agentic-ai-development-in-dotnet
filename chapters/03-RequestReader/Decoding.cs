internal static class Decoding
{
    // This grammar accepts exactly three compact spellings.
    private const string Start = "{\"room\":";
    private const string Birch = Start + "\"B\"}";
    private const string Cedar = Start + "\"C\"}";
    private const string Missing = Start + "null}";
    private static readonly string[] Forms = [Birch, Cedar, Missing];

    // A null token signals end of output. It emits no characters.
    private static bool Legal(string prefix, string? token)
    {
        if (token is null)
            return Forms.Contains(prefix);
        if (token.Length == 0)
            return false;
        string next = prefix + token;
        return Forms.Any(s =>
            s.StartsWith(next, StringComparison.Ordinal));
    }

    public static void Grammar()
    {
        string prefix = Start + "\"";
        Compare(prefix, "B\"}", true, true);
        Compare(prefix, "B\"}!", true, false);
        Compare(prefix, "X", false, false);
        Compare(Start, "nu", true, true);
        Compare(Start + "nu", "ll}", true, true);
        Compare(Start + "nu", null, true, false);
        Compare(Missing, null, true, true);

        foreach (var form in Forms)
        {
            for (int i = 0; i < form.Length; i++)
                if (Legal(form[..i], null) ||
                    !Legal(form[..i], form[i..]))
                    throw new InvalidOperationException(form);
            if (!Legal(form, null) || Legal(form, "!"))
                throw new InvalidOperationException(form);
        }
    }

    private static void Compare(string prefix, string? token,
        bool expectFirst, bool expectWhole)
    {
        bool first = token is null || Legal(prefix, token[..1]);
        bool whole = Legal(prefix, token);
        if (first != expectFirst || whole != expectWhole)
            throw new InvalidOperationException("Token check failed.");
        Console.WriteLine($"{prefix} + {token ?? "<end>"}" +
            $" | first={first} whole={whole}");
    }

    private sealed record Known(string Code);
    private sealed record Unknown;
    private union Room(Known, Unknown);

    private static Room Parse(string text, bool allowUnknown) =>
        text switch
        {
            Birch => new Known("B"),
            Cedar => new Known("C"),
            Missing when allowUnknown => new Unknown(),
            _ => throw new FormatException("Outside the grammar.")
        };

    // Fixed preferences for full replies. Only the visible text enters.
    private static string Choose(string note, bool allowUnknown)
    {
        (int b, int c, int ask) = note switch
        {
            "Room B" => (9, 1, 2),
            "Room C" => (1, 8, 9),
            "Room" => (2, 1, 9),
            _ => throw new ArgumentException(nameof(note))
        };
        return allowUnknown && ask > Math.Max(b, c) ? Missing
            : b >= c ? Birch : Cedar;
    }

    // The host keeps a separate record of what the caller may see.
    private static readonly Dictionary<string, string?> Inventory = new()
    {
        ["N1"] = "B", ["N2"] = "C", ["N3"] = null, ["N4"] = null
    };

    private static string Judge(Room room, string expected, string cite)
    {
        if (cite != expected ||
            !Inventory.TryGetValue(cite, out var code))
            return "Unsupported";
        return room switch
        {
            Known k => k.Code == code ? "Supported" : "Unsupported",
            Unknown => code is null ? "Justified" : "Needless",
            null => "Invalid"
        };
    }

    public static void Evidence()
    {
        string[] original = ["Room B", "Room C", "Room B", "Room C"];
        string[] notes = original.Select((s, i) =>
            i < original.Length / 2 ? s : s[..4]).ToArray();
        Score("Required", notes, false,
            ["Supported", "Supported", "Unsupported", "Unsupported"]);
        Score("Optional", notes, true,
            ["Supported", "Needless", "Justified", "Justified"]);

        Check("Original", Birch, "N1", "Supported");
        Check("Substitute", Cedar, "N1", "Unsupported");
        Check("Wrong citation", Cedar, "N2", "Unsupported");
        if (Judge(default, "N1", "N1") != "Invalid")
            throw new InvalidOperationException("Default room.");
        Reject(Missing, false);
        Reject(Start + "nu", true);
    }

    private static void Check(string label, string text, string cite,
        string expected)
    {
        var result = Judge(Parse(text, true), "N1", cite);
        if (result != expected)
            throw new InvalidOperationException(label);
        Console.WriteLine($"{label} | {text} {cite}" +
            $" | shape=Pass evidence={result}");
    }

    private static void Reject(string text, bool allowUnknown)
    {
        try { _ = Parse(text, allowUnknown); }
        catch (FormatException) { return; }
        throw new InvalidOperationException(text);
    }

    private static void Score(string label, string[] notes,
        bool allowUnknown, string[] expected)
    {
        var outcomes = new List<string>();
        for (int i = 0; i < notes.Length; i++)
        {
            string id = $"N{i + 1}";
            string text = Choose(notes[i], allowUnknown);
            try
            {
                Room room = Parse(text, allowUnknown);
                outcomes.Add(Judge(room, id, id));
            }
            catch (FormatException) { outcomes.Add("Malformed"); }
        }
        if (!outcomes.SequenceEqual(expected))
            throw new InvalidOperationException(label);

        int Count(string key) => outcomes.Count(x => x == key);
        int malformed = Count("Malformed");
        int parsed = outcomes.Count - malformed;
        Console.WriteLine($"{label} | parsed={parsed}" +
            $" malformed={malformed}" +
            $" unsupported={Count("Unsupported")}" +
            $" justified={Count("Justified")}" +
            $" needless={Count("Needless")}");
    }
}
