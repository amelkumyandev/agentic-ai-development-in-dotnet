using System.Text.Json;
using static WindowReader;

internal static class BoundaryCases
{
    private const string Good =
        """{"start":"13:00","end":"14:00","board":"digital"}""";

    internal static void Fields()
    {
        Pair("canonical", Good, Variant.LastWins, "Search");
        const string repeated = """
            {"start":"13:00","end":"12:00","board":"digital",
             "end":"14:00"}
            """;
        Pair("duplicate", repeated, Variant.LastWins, "Invalid JSON");
        Pair("canonical", Good, Variant.Extras, "Search");
        Pair("extra", Add("reserve", "yes"),
            Variant.Extras, "Unknown field");
        Pair("canonical", Good, Variant.LooseClock, "Search");
        Pair("12-hour", Good.Replace("13:00", "1:00 PM"),
            Variant.LooseClock, "Use HH:mm");

        Expect(Good.Replace("14:00", "13:00"), "End must follow start");
        CheckSpelling("00:00", "00:00", "Parsed");
        CheckSpelling("24:00", "00:00", "Use HH:mm");
        Expect(Good.Replace("board", "Board"), "Unknown field");
        Expect(Good.Replace("digital", "Digital"), "Clarify board");
        Expect(Good.Replace("digital", @"\uD800"), "Invalid JSON");
        Expect(Good.Replace("board", @"\uD800"), "Invalid JSON");
        Expect(Good.Replace("14:00", "\\uD800"), "Invalid JSON");
        Expect(Good.Replace("digital", "\uD800"), "Invalid JSON");
        Expect("[]", "Expected object");
        Expect(Good + Good, "Invalid JSON");
    }

    private static void CheckSpelling(string spelling, string exact,
        string strict)
    {
        string text = Good.Replace("13:00", spelling);
        var parsed = ParseFields(text, Variant.ExactOnly);
        var canonical = ParseFields(text);
        string? clock = parsed.Query?.Start.ToString("HH:mm",
            System.Globalization.CultureInfo.InvariantCulture);
        if (clock != exact || canonical.Status != strict)
            throw new InvalidOperationException(spelling);
        Console.WriteLine($"{spelling} | exact {clock}" +
            $" | canonical {canonical.Status}");
    }

    private static void Pair(string label, string input,
        Variant relaxed, string expected)
    {
        var left = Project(Read(input, relaxed));
        var right = Project(Read(input));
        if (left.Status != "Search" || right.Status != expected)
            throw new InvalidOperationException(label);
        Console.WriteLine($"{label} | {relaxed} {left.Status}" +
            $" | strict {right.Status}");
    }

    private sealed record Wire(string? end);

    internal static void Values()
    {
        Compare("present", Good, "14:00", "Search");
        Compare("absent", Good.Replace("\"end\":\"14:00\",", ""),
            null, "Missing end");
        Compare("null", Good.Replace("\"14:00\"", "null"),
            null, "Clarify end");
        Expect(Good.Replace("\"14:00\"", "14"), "Wrong type for end");
        var proposal = Project(Read(Good)).Query!;
        var copy = proposal with { };
        if (ReferenceEquals(proposal, copy) || proposal != copy)
            throw new InvalidOperationException();
        Console.WriteLine($"Copy | same reference " +
            $"{ReferenceEquals(proposal, copy)} | record equal " +
            $"{proposal == copy}");
        var absent = Project(default);
        if (absent != ("No decision", null))
            throw new InvalidOperationException();
        Console.WriteLine($"Default union | {absent.Status} | no query");
    }

    private static void Compare(string label, string json,
        string? expectedEnd, string expectedStatus)
    {
        string? end = JsonSerializer.Deserialize<Wire>(json)!.end;
        string status = Expect(json, expectedStatus);
        if (end != expectedEnd)
            throw new InvalidOperationException(label);
        Console.WriteLine($"{label} | nullable {end ?? "null"}" +
            $" | decision {status}");
    }

    private static string Add(string name, string value) =>
        Good[..^1] + $",\"{name}\":\"{value}\"}}";

    internal static void Dates()
    {
        string dated = Add("date", "2026-12-30");
        string utc = dated[..^1] + ""","zone":"UTC"}""";
        Dated("today", Good, "Search", "Search");
        Dated("date only", dated, "Ask for zone", "Ask for zone");
        Dated("zone only", Add("zone", "UTC"),
            "Ask for date", "Ask for date");
        Dated("matched", utc, "Date unsupported", "Search");
        Dated("next day", utc.Replace("-30", "-31"),
            "Date unsupported", "Date outside inventory");
        Dated("other zone", utc.Replace("UTC", "PST"),
            "Date unsupported", "Ask for zone");
    }

    private static void Dated(string label, string json,
        string original, string extended)
    {
        string left = Expect(json, original);
        string right = Expect(json, extended, Variant.UtcDate);
        Console.WriteLine($"{label} | original {left} | UTC {right}");
    }

    private static string Expect(string input, string expected,
        Variant mode = Variant.Strict)
    {
        var (status, query) = Project(Read(input, mode));
        if (status != expected || (query != null) != (status == "Search"))
            throw new InvalidOperationException(input);
        return status;
    }
}
