using System.Text;
using System.Text.Json;

internal static class Frames
{
    // A separate streaming exercise. The visit details make byte loss observable.
    private const string Request =
        """{"room":"Cedar","visit":{"note":"café\u0021","minutes":120}}""";
    private static readonly byte[] Payload = Encoding.UTF8.GetBytes(Request);
    private sealed record Visit(string Room, string Note, int Minutes);
    private sealed record Reading(Visit Visit, int Seats);
    private sealed record Result(string Status, int Reads, Reading? Observed);
    private static readonly Reading Expected = new(new("Cedar", "café!", 120), 8);
    private static readonly Result Found = new("Found", 1, Expected);
    private static readonly Result Invalid = new("Invalid", 0, null);

    public static void Splits()
    {
        Result whole = Run(Payload, []);
        Check("whole", whole, Found);
        Console.WriteLine($"Whole: {Payload.Length} bytes | Cedar, caf\\u00e9!, 120 min | 8 seats");
        Console.WriteLine("Split inside      state only           state + unread bytes   (status/reads)");
        Show("UTF-8", Array.IndexOf(Payload, (byte)0xC3) + 1);
        Show("escape", Payload.AsSpan().IndexOf("\\u0021"u8) + 4);
        Show("number", Payload.AsSpan().IndexOf("120"u8) + 1,
            new("Found", 1, new(new("Cedar", "café!", 20), 8)));

        for (int cut = 0; cut <= Payload.Length; cut++)
            Check($"offset {cut}", Run(Payload, [cut]), whole);
        int[] everyByte = Enumerable.Range(1, Payload.Length - 1).ToArray();
        Check("discard at each byte", Run(Payload, everyByte, keepTail: false), Invalid);
        Check("one byte at a time", Run(Payload, everyByte), whole);
        Console.WriteLine($"Offsets 0..{Payload.Length} all match whole. Bytewise: Invalid/0 vs Found/1.");

        void Show(string name, int cut, Result? dropped = null)
        {
            Result lost = Run(Payload, [cut], keepTail: false);
            Result kept = Run(Payload, [cut]);
            Check(name, lost, dropped ?? Invalid);
            Check(name, kept, whole);
            Console.WriteLine($"{name,-8} @{cut,-7} {Value(lost),-20} {Value(kept)}");
        }

        static string Value(Result r)
        {
            string suffix = r.Observed is null ? "" : $" {r.Observed.Visit.Minutes} min";
            return Summary(r) + suffix;
        }
    }

    public static void Boundaries()
    {
        Console.WriteLine("Tail                on root close    on frame end   (status/reads)");
        Show("empty", Request, "", Found, Found);
        Show("whitespace", Request, " \r\n", Found, Found);
        Show("second object", Request, "{}", new("Invalid", 1, Expected), Invalid);
        Show("duplicate room", Request[..^1], """, "\u0072oom":"Cedar"}""", Invalid, Invalid);
        Show("missing brace", Request[..^1], "", Invalid, Invalid);
        byte[] badUtf8 = [.. Payload];
        int cut = Array.IndexOf(badUtf8, (byte)0xC3) + 1;
        badUtf8[cut] = 0x20; // A space cannot continue a two-byte character.
        Compare("bad UTF-8", badUtf8, cut, Invalid, Invalid);
        Result denied = new("Denied", 0, null);
        Show("outside scope", Request.Replace("Cedar", "Annex"), "", denied, denied);

        static void Show(string name, string head, string tail, Result early, Result framed)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(head + tail);
            int cut = Encoding.UTF8.GetByteCount(head);
            Compare(name, bytes, cut, early, framed);
        }

        static void Compare(string name, byte[] bytes, int cut, Result early, Result framed)
        {
            Result first = Run(bytes, [cut], dispatchEarly: true);
            Result final = Run(bytes, [cut]);
            Check(name, first, early);
            Check(name, final, framed);
            Console.WriteLine($"{name,-19} {Summary(first),-16} {Summary(final)}");
        }
    }

    public static void Limits()
    {
        int size = Payload.Length;
        Console.WriteLine($"Fixture: {size} bytes, depth 2, final fragment at synthetic t=10 ms");
        Console.WriteLine("Case                 relaxed          bounded   (status/reads)");
        Show("exact limits", Payload, size, 2, 10, Found);
        Show("one extra byte", [.. Payload, (byte)' '], size, 2, 10, new("Size", 0, null));
        Show("depth cap 1", Payload, size, 1, 10, Invalid);
        Show("one ms late", Payload, size, 2, 11, new("Late", 0, null));

        static void Show(string name, byte[] data, int cap, int depth, int finish, Result expected)
        {
            // Keep the input and delivery schedule fixed. Relax only the binding limit.
            int[] cuts = [data.Length - 1];
            Result loose = Run(data, cuts, Math.Max(cap, data.Length), Math.Max(depth, 2),
                Math.Max(10, finish), finish);
            Result strict = Run(data, cuts, cap, depth, 10, finish);
            Check(name, loose, Found);
            Check(name, strict, expected);
            Console.WriteLine($"{name,-20} {Summary(loose),-16} {Summary(strict)}");
        }
    }

    private static Result Run(byte[] data, int[] cuts, int cap = 128, int maxDepth = 2,
        int deadlineMs = 10, int finishMs = 10, bool keepTail = true, bool dispatchEarly = false)
    {
        var store = new Inventory();
        var fields = new Fields();
        var state = new JsonReaderState(new JsonReaderOptions { MaxDepth = maxDepth });
        byte[] buffer = new byte[cap];
        int start = 0, carried = 0;
        try
        {
            for (int i = 0; i <= cuts.Length; i++)
            {
                bool final = i == cuts.Length;
                int end = final ? data.Length : cuts[i];
                // Fixture clock: all preceding fragments arrive at t=0.
                if (final && finishMs > deadlineMs)
                    return store.Result("Late");
                if (end > cap) // Cumulative bytes, even when earlier tokens were consumed.
                    return store.Result("Size");

                data.AsSpan(start, end - start).CopyTo(buffer.AsSpan(carried));
                int length = carried + end - start;
                var reader = new Utf8JsonReader(buffer.AsSpan(0, length), final, state);
                while (reader.Read())
                {
                    fields.Take(ref reader);
                    // Deliberately unsafe control. A later token can still invalidate the frame.
                    if (dispatchEarly && reader.TokenType == JsonTokenType.EndObject &&
                        reader.CurrentDepth == 0)
                        Dispatch(fields, store);
                }

                state = reader.CurrentState;
                int consumed = checked((int)reader.BytesConsumed);
                carried = keepTail ? length - consumed : 0;
                buffer.AsSpan(consumed, carried).CopyTo(buffer);
                start = end;
            }

            if (!dispatchEarly)
                Dispatch(fields, store);
            return store.Result(store.Reads == 1 ? "Found" : "Denied");
        }
        catch (JsonException)
        {
            return store.Result("Invalid");
        }
    }

    private static void Dispatch(Fields fields, Inventory store)
    {
        const string account = "organizer-A";
        Visit visit = fields.Validate();
        if ((account, visit.Room) == ("organizer-A", "Cedar"))
            store.Read(account, visit);
    }

    // Collect tokens across fragments. Decode names before checking for duplicates.
    private sealed class Fields
    {
        private string? property, room, note;
        private int? minutes;
        private bool hasVisit;

        public void Take(ref Utf8JsonReader reader)
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.StartObject when reader.CurrentDepth == 0:
                case JsonTokenType.EndObject:
                    return;
                case JsonTokenType.PropertyName:
                    property = Decode(ref reader);
                    return;
                case JsonTokenType.StartObject when property == "visit" && !hasVisit &&
                                                     reader.CurrentDepth == 1:
                    hasVisit = true;
                    break;
                case JsonTokenType.String when property == "room" && room is null &&
                                               reader.CurrentDepth == 1:
                    room = Decode(ref reader);
                    break;
                case JsonTokenType.String when property == "note" && note is null &&
                                               reader.CurrentDepth == 2:
                    note = Decode(ref reader);
                    break;
                case JsonTokenType.Number when property == "minutes" && minutes is null &&
                                               reader.CurrentDepth == 2 && reader.TryGetInt32(out int n):
                    minutes = n;
                    break;
                default:
                    throw new JsonException();
            }
            property = null;
        }

        private static string Decode(ref Utf8JsonReader reader)
        {
            // Called only on name/string tokens. Invalid UTF-8 may fail at decoding.
            try { return reader.GetString()!; }
            catch (InvalidOperationException e) { throw new JsonException("Invalid string.", e); }
        }

        public Visit Validate()
        {
            if (string.IsNullOrWhiteSpace(room) || string.IsNullOrWhiteSpace(note) ||
                minutes is not (>= 1 and <= 240))
                throw new JsonException();
            return new(room, note, minutes.Value);
        }
    }

    private sealed class Inventory
    {
        public int Reads { get; private set; }
        private Reading? observed;

        public void Read(string account, Visit visit)
        {
            if ((account, visit.Room) != ("organizer-A", "Cedar"))
                throw new InvalidOperationException("Unauthorized inventory read.");
            Reads++;
            observed = new(visit, 8);
        }

        public Result Result(string status) => new(status, Reads, observed);
    }

    private static string Summary(Result r) => $"{r.Status}/{r.Reads}";

    private static void Check(string name, Result actual, Result expected)
    {
        if (actual != expected)
            throw new InvalidOperationException($"{name}: expected {expected}, got {actual}.");
    }
}
