using System.Globalization;
using System.Text.Json;

internal sealed record Window(TimeOnly Start, TimeOnly End, string Board);
internal sealed record Ready(Window Query);
internal sealed record Stop(string Reason);
internal union Decision(Ready, Stop);

// The comparison relaxes only the named rule. Default is strict.
internal enum Variant
{
    Strict, LastWins, Extras, LooseClock, ExactOnly, UtcDate
}

internal static class WindowReader
{
    internal static (string Status, Window? Query) ParseFields(
        string text, Variant mode = Variant.Strict)
    {
        var options = new JsonDocumentOptions
        {
            AllowDuplicateProperties = mode == Variant.LastWins
        };
        try
        {
            using var json = Open(text, options);
            var root = json.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
                return ("Expected object", null);

            if (!ReadableStrings(root))
                return ("Invalid JSON", null);

            foreach (var member in root.EnumerateObject())
            {
                if (mode != Variant.Extras && member.Name is not
                    ("start" or "end" or "board" or "date" or "zone"))
                    return ("Unknown field", null);
            }
            if (CheckDate(root, mode) is { } problem)
                return (problem, null);

            foreach (string name in new[] { "start", "end", "board" })
            {
                if (!root.TryGetProperty(name, out var item))
                    return ($"Missing {name}", null);
                if (item.ValueKind == JsonValueKind.Null)
                    return ($"Clarify {name}", null);
                if (item.ValueKind != JsonValueKind.String)
                    return ($"Wrong type for {name}", null);
            }

            if (!Clock(root, "start", mode, out var start) ||
                !Clock(root, "end", mode, out var end))
                return ("Use HH:mm", null);
            string board = root.GetProperty("board").GetString()!;
            return ("Parsed", new Window(start, end, board));
        }
        catch (ArgumentException ex)
            when (ex.InnerException is System.Text.EncoderFallbackException)
        {
            return ("Invalid JSON", null);
        }
        catch (JsonException)
        {
            return ("Invalid JSON", null);
        }
    }

    // Duplicate detection can decode a malformed escaped property name.
    private static JsonDocument Open(string text, JsonDocumentOptions opts)
    {
        try { return JsonDocument.Parse(text, opts); }
        catch (InvalidOperationException ex)
        {
            throw new JsonException("Cannot decode a name.", ex);
        }
    }

    // Parse can defer decoding escaped strings. Call only on an object.
    internal static bool ReadableStrings(JsonElement root)
    {
        try
        {
            foreach (var field in root.EnumerateObject())
            {
                _ = field.Name;
                if (field.Value.ValueKind == JsonValueKind.String)
                    _ = field.Value.GetString();
            }
            return true;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }

    private static bool Clock(JsonElement root, string name,
        Variant mode, out TimeOnly value)
    {
        string? s = root.GetProperty(name).GetString();
        var culture = CultureInfo.InvariantCulture;
        if (mode == Variant.LooseClock)
            return TimeOnly.TryParse(s, culture, out value);
        if (!TimeOnly.TryParseExact(s, "HH:mm", culture,
                DateTimeStyles.None, out value))
            return false;
        return mode == Variant.ExactOnly ||
            value.ToString("HH:mm", culture) == s;
    }

    // The optional exercise adds exactly one date in one zone.
    private static string? CheckDate(JsonElement root, Variant mode)
    {
        bool dated = root.TryGetProperty("date", out var date);
        bool zoned = root.TryGetProperty("zone", out var zone);
        if (!dated)
            return zoned ? "Ask for date" : null;
        if (!zoned)
            return "Ask for zone";
        if (mode != Variant.UtcDate)
            return "Date unsupported";

        if (date.ValueKind != JsonValueKind.String ||
            date.GetString() != "2026-12-30")
            return "Date outside inventory";
        if (zone.ValueKind != JsonValueKind.String ||
            zone.GetString() != "UTC")
            return "Ask for zone";
        return null;
    }

    internal static (string Status, Window? Query) Validate(
        (string Status, Window? Query) input)
    {
        if (input.Query is not { } value)
            return input;
        if (value.Start >= value.End)
            return ("End must follow start", null);
        return value.Board is "digital" or "whiteboard"
            ? ("Validated", value)
            : ("Clarify board", null);
    }

    internal static Decision Confirm(
        (string Status, Window? Query) input)
    {
        if (input.Query is not { } value)
            return new Stop(input.Status);
        // The organizer independently confirmed these form entries.
        var form = new Window(new(13, 0), new(14, 0), "digital");
        if (value != form)
            return new Stop("Confirm request");
        return new Ready(value);
    }

    internal static (string Status, Window? Query) Project(
        Decision result) => result switch
    {
        Ready r => ("Search", r.Query),
        Stop s => (s.Reason, null),
        null => ("No decision", null)
    };

    internal static Decision Read(string text,
        Variant mode = Variant.Strict) =>
        Confirm(Validate(ParseFields(text, mode)));
}
