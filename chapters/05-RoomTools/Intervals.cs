using System.Text.Json;

// One authorized, read-only calendar. All intervals are half open.
// The synthetic hour begins at 13:00 UTC. Cedar is busy from 13:15 to 13:20.
internal static class Intervals
{
    private const string Minutes = "check_cedar_v1";
    private const string Seconds = "check_cedar_v2";

    private const string Basic = """
        {"name":"check_cedar","description":"Check Cedar availability.",
         "parameters":{"type":"object","properties":{
           "start":{"type":"integer"},"duration":{"type":"integer"}},
           "required":["start","duration"],"additionalProperties":false}}
        """;

    private static string Describe(string name, string units, int max) => $$$"""
        {"name":"{{{name}}}",
         "description":"Read Cedar availability. End by 14:00 UTC. No reservation.",
         "parameters":{"type":"object","properties":{
           "start":{"type":"integer","minimum":0,"maximum":3599,
                    "description":"Seconds since 13:00 UTC on the fixture day."},
           "duration":{"type":"integer","minimum":1,"maximum":{{{max}}},
                       "description":"Length in {{{units}}}. End is exclusive."}},
           "required":["start","duration"],"additionalProperties":false}
        }
        """;

    private readonly record struct Request(int Start, int Duration);
    private readonly record struct Slot(int Start, int End);
    private readonly record struct Result(Slot? Read, bool? Free, int Calls)
    {
        public override string ToString() => Read is Slot s
            ? $"[{s.Start},{s.End}) {(Free == true ? "free" : "busy")} reads {Calls}"
            : $"reject reads {Calls}";
    }

    private sealed class Calendar
    {
        public Slot? Last { get; private set; }
        public int Reads { get; private set; }

        public bool IsFree(Slot slot)
        {
            Reads++;
            Last = slot;
            return slot.End <= 900 || slot.Start >= 1200;
        }
    }

    // Only the integer pair used here. This is not a general schema interpreter.
    private static Request? Bind(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json, new JsonDocumentOptions
            {
                AllowDuplicateProperties = false
            });
            var obj = doc.RootElement;
            if (obj.ValueKind != JsonValueKind.Object || obj.GetPropertyCount() != 2 ||
                !obj.TryGetProperty("start", out var start) ||
                !obj.TryGetProperty("duration", out var duration) ||
                start.ValueKind != JsonValueKind.Number || !start.TryGetInt32(out int s) ||
                duration.ValueKind != JsonValueKind.Number || !duration.TryGetInt32(out int d))
                return null;
            return new(s, d);
        }
        catch (JsonException) { return null; }
    }

    private static Slot? Adapt(string name, Request input)
    {
        try
        {
            int length = name switch
            {
                Minutes => checked(input.Duration * 60),
                Seconds => input.Duration,
                _ => 0
            };
            int end = checked(input.Start + length);
            if (input.Start < 0 || input.Duration <= 0 || end <= input.Start || end > 3600)
                return null;
            return new(input.Start, end);
        }
        catch (OverflowException) { return null; }
    }

    private static Result Read(Slot? slot)
    {
        var calendar = new Calendar();
        bool? free = slot.HasValue ? calendar.IsFree(slot.Value) : null;
        return new(calendar.Last, free, calendar.Reads);
    }

    private static void Expect(Result actual, Result expected)
    {
        if (actual != expected)
            throw new InvalidOperationException($"Expected {expected}, observed {actual}");
    }

    public static void Schema()
    {
        using var basic = JsonDocument.Parse(Basic);
        using var v1 = JsonDocument.Parse(Describe(Minutes, "minutes", 60));
        using var v2 = JsonDocument.Parse(Describe(Seconds, "seconds", 3600));
        var fields = v1.RootElement.GetProperty("parameters").GetProperty("properties");
        Console.WriteLine("check_cedar vs check_cedar_v1 | start s, duration min");
        Compare("""{"start":0,"duration":15}""", new(new(0, 900), true, 1),
            new(new(0, 900), true, 1));
        Compare("""{"start":0}""", default, default);
        Compare("""{"start":0,"duration":0}""", new(new(0, 0), true, 1), default);
        Compare("""{"start":0,"duration":61}""", new(new(0, 3660), false, 1), default);
        Compare("""{"start":3540,"duration":2}""", new(new(3540, 3660), true, 1), default);

        void Compare(string json, Result basicExpected, Result hostExpected)
        {
            var input = Bind(json);
            var shape = Read(input is Request a
                ? new(a.Start, checked(a.Start + a.Duration * 60)) : null);
            var strict = Read(input is Request b && InRange("start", b.Start) &&
                InRange("duration", b.Duration) ? Adapt(Minutes, b) : null);
            Expect(shape, basicExpected);
            Expect(strict, hostExpected);
            string label = input is Request q ? $"{q.Start}/{q.Duration}" : "0/missing";
            Console.WriteLine($"{label} | shape {shape} | host {strict}");
        }

        bool InRange(string field, int value)
        {
            var p = fields.GetProperty(field);
            return value >= p.GetProperty("minimum").GetInt32() &&
                   value <= p.GetProperty("maximum").GetInt32();
        }
    }

    public static void Versions()
    {
        const string json = """{"start":0,"duration":30}""";
        var input = Bind(json) ?? throw new InvalidOperationException();
        Console.WriteLine($"{json} | intervals in seconds");
        Compare(Minutes, new(new(0, 1800), false, 1));
        Compare(Seconds, new(new(0, 30), true, 1));
        Compare("check_cedar_v3", default);

        void Compare(string name, Result expected)
        {
            // A receiver that drops the version always uses today's units.
            var latest = Read(Adapt(Seconds, input));
            var routed = Read(Adapt(name, input));
            Expect(latest, new(new(0, 30), true, 1));
            Expect(routed, expected);
            Console.WriteLine($"{name} | latest {latest} | named {routed}");
        }
    }

    public static void Edges()
    {
        const int wrap = 71_582_789; // 60 * wrap == 2^32 + 44
        int[] starts = [int.MinValue, -1, 0, 1, 840, 900, 1200, 3540, 3599, 3600, int.MaxValue];
        Console.WriteLine("start s/duration | v1 minutes, v2 seconds");
        Verify(Minutes, 60, expectedErrors: 6);
        Verify(Seconds, 1, expectedErrors: 0);

        void Verify(string name, int scale, int expectedErrors)
        {
            int cases = 0, reads = 0, guardedReads = 0, errors = 0;
            foreach (int start in starts)
            {
                // Independent oracle: how many whole units fit before close?
                int limit = (int)Math.Clamp((3600L - start) / scale, 0, 3600);
                int[] values = [int.MinValue, -1, 0, 1, 60, 61, limit - 1, limit,
                    limit + 1, int.MaxValue / scale, wrap, int.MaxValue];
                foreach (int duration in values.Distinct())
                {
                    cases++;
                    var request = new Request(start, duration);
                    Result expected = default;
                    if (start >= 0 && duration > 0 && duration <= limit)
                    {
                        int end = (int)(start + (long)scale * duration);
                        bool overlaps = Math.Max(start, 900) < Math.Min(end, 1200);
                        expected = new(new(start, end), !overlaps, 1);
                    }
                    var ordinary = Read(Unchecked(request, scale));
                    var guarded = Read(Adapt(name, request));
                    reads += ordinary.Calls;
                    guardedReads += guarded.Calls;
                    Expect(guarded, expected);
                    if (ordinary != expected) errors++;
                    if (name == Minutes && start == 0 && duration is 60 or wrap)
                    {
                        Expect(ordinary, duration == 60 ? expected : new(new(0, 44), true, 1));
                        Console.WriteLine($"0/{duration} min | unchecked {ordinary} | checked {guarded}");
                    }
                }
            }
            Console.WriteLine($"{name[^2..]} {cases} pairs | unchecked {reads} reads {errors} errors" +
                $" | checked {guardedReads} reads 0 errors");
            if (errors != expectedErrors)
                throw new InvalidOperationException("Unexpected wraparound count.");
        }
    }

    private static Slot? Unchecked(Request input, int scale)
    {
        int length = unchecked(input.Duration * scale);
        int end = unchecked(input.Start + length);
        if (input.Start < 0 || input.Duration <= 0 || end <= input.Start || end > 3600)
            return null;
        return new(input.Start, end);
    }
}
