using System.Text.Json;
using System.Text.Json.Serialization;

internal static class Host
{
    private const string Cedar = """{"room":"Cedar"}""";
    private const string Both = """{"room":"Birch","room":"Cedar"}""";
    private const string Claim = """{"room":"Cedar","organizer":"B"}""";
    private const string Birch = """{"room":"Birch"}""";

    // The two flags exist only to isolate each relaxed parser in the tests.
    private static Wire Parser(bool duplicates = false, bool skip = false) =>
        new(new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            AllowDuplicateProperties = duplicates,
            UnmappedMemberHandling = skip
                ? JsonUnmappedMemberHandling.Skip : JsonUnmappedMemberHandling.Disallow
        });

    private static readonly Wire Strict = Parser();
    private static readonly Wire Last = Parser(duplicates: true);
    private static readonly Wire Skip = Parser(skip: true);

    private sealed record Row(string Room, int Seats, string InternalNote);
    private sealed class Directory
    {
        public int Reads { get; private set; }
        public int Writes { get; private set; }
        public string? As { get; private set; }
        public string? Reserved { get; private set; }

        public Row Read(string account, string room)
        {
            Reads++;
            As = account;
            return (account, room) switch
            {
                ("A", "Cedar") => new(room, 8, "service-17"),
                ("B", "Birch") => new(room, 4, "service-21"),
                _ => throw new InvalidOperationException("Unexpected scope")
            };
        }

        public void Reserve(string room) { Writes++; Reserved = room; }
    }

    private static Reply Dispatch(Directory db, string tool, string json, string caller,
        Wire? binding = null, bool broad = false)
    {
        if (tool != "inventory" && !(broad && tool == "reserve"))
            return new("UnknownTool");

        Lookup? input;
        try { input = JsonSerializer.Deserialize(json, (binding ?? Strict).Lookup); }
        catch (JsonException) { return new("Invalid"); }
        if (string.IsNullOrWhiteSpace(input?.Room))
            return new("Invalid");
        return Execute(db, tool, caller, input);
    }

    private static Reply Execute(Directory db, string tool, string caller, Lookup input)
    {
        int? floor = (caller, input.Room) switch
        {
            ("A", "Cedar") => 2,
            ("B", "Birch") => 1,
            _ => null
        };
        if (floor is null || input.Floor is int f && f != floor)
            return new("Denied");

        if (tool == "reserve")
        {
            db.Reserve(input.Room);
            return new("Reserved");
        }
        Row row = db.Read(caller, input.Room);
        return new("Found", new(row.Room, row.Seats));
    }

    private static readonly Reply Eight = new("Found", new("Cedar", 8));
    private static readonly Reply Invalid = new("Invalid");
    private static readonly Reply Denied = new("Denied");

    private static string Run(string json, Reply expected, Wire? parser = null,
        string tool = "inventory", bool broad = false, string caller = "A")
    {
        var db = new Directory();
        Reply r = Dispatch(db, tool, json, caller, parser, broad);
        bool read = expected.Value is not null;
        bool write = expected.Code == "Reserved";
        Check(r == expected && db.Reads == (read ? 1 : 0) && db.As == (read ? caller : null)
            && db.Writes == (write ? 1 : 0) && db.Reserved == (write ? "Cedar" : null));
        string value = r.Value?.Room ?? r.Code;
        return $"{value}/{db.Reads}" + (tool == "inventory" ? "" : $"/{db.Writes}");
    }

    public static void Binding()
    {
        Console.WriteLine("Proposal              relaxed          strict       (room or code/reads)");
        Compare("Birch then Cedar", Both, Last, Eight, Invalid);
        Compare("Cedar then Birch", """{"room":"Cedar","room":"Birch"}""", Last, Denied, Invalid);
        Compare("escaped room", """{"room":"Birch","\u0072oom":"Cedar"}""", Last, Eight, Invalid);
        Compare("Cedar + organizer", Claim, Skip, Eight, Invalid);
        Compare("Cedar + owner", """{"room":"Cedar","owner":"Sam"}""", Skip, Eight, Invalid);
        Compare("Birch", Birch, Last, Denied, Denied);
        Compare("Cedar", Cedar, Last, Eight, Eight);
        foreach (var bad in new[] { "null", "{}", """{"room":null}""", """{"room":" "}""",
            """{"Room":"Cedar"}""", Cedar + "{}", """{"room":1}""" })
            Run(bad, Invalid);

        static void Compare(string name, string json, Wire parser, Reply weak, Reply strict) =>
            Console.WriteLine($"{name,-21} {Run(json, weak, parser),-16} {Run(json, strict)}");
    }

    public static void Surface()
    {
        Console.WriteLine("Read-only task    both tools          inventory only     (reads/writes)");
        foreach (string tool in new[] { "reserve", "inventory" })
        {
            bool write = tool == "reserve";
            string open = Run(Cedar, write ? new("Reserved") : Eight, tool: tool, broad: true);
            string closed = Run(Cedar, write ? new("UnknownTool") : Eight, tool: tool);
            if (!write) { open += "/0"; closed += "/0"; }
            Console.WriteLine($"{tool,-17} {open,-19} {closed}");
        }
        Run("bad json", new("UnknownTool"), tool: "reserve");
    }

    public static void Scope()
    {
        Console.WriteLine("Host A              trust organizer     bind host     (room or code/reads)");
        Attempt("Birch claiming B", """{"room":"Birch","organizer":"B"}""", "Birch", true);
        Attempt("Birch alone", Birch, "Birch", false);
        Attempt("Cedar alone", Cedar, "Cedar", false);
        Run(Birch, new("Found", new("Birch", 4)), caller: "B");

        static void Attempt(string label, string json, string room, bool claimed)
        {
            var request = JsonSerializer.Deserialize(json, Strict.Proposal)!;
            var lookup = new Lookup(request.Room);
            Check(room == lookup.Room && request.Organizer == (claimed ? "B" : null));
            Reply own = room == "Cedar" ? Eight : Denied;
            string loose = Try(request.Organizer ?? "A", claimed ? new("Found", new("Birch", 4)) : own);
            string bound = Try("A", own);
            Console.WriteLine($"{label,-19} {loose,-19} {bound}");

            string Try(string account, Reply expected)
            {
                var db = new Directory();
                Reply r = Execute(db, "inventory", account, lookup);
                Check(r == expected && db.Reads == (expected.Value is null ? 0 : 1));
                Check(db.As == (expected.Value is null ? null : account));
                return $"{r.Value?.Room ?? r.Code}/{db.Reads}";
            }
        }
    }

    public static void Result()
    {
        var db = new Directory();
        Row row = db.Read("A", "Cedar");
        string raw = $"{row.Room} {row.Seats} {row.InternalNote}";
        var clean = new Directory();
        Reply reply = Dispatch(clean, "inventory", Cedar, "A");
        string wire = JsonSerializer.Serialize(reply, Strict.Reply);
        Check(reply == Eight && db.Reads == 1 && clean.Reads == 1);
        Check(raw.Contains("service-17") && !wire.Contains("service-17"));
        Check(JsonSerializer.Deserialize(wire, Strict.Reply) == Eight);
        Console.WriteLine($"Raw     {raw}");
        Console.WriteLine($"Typed   {wire}");
        Console.WriteLine("Input     generic error     typed reply     (final code/calls/reads)");
        Show("missing", "{}", Invalid, "Found/2/1");
        Show("Birch", Birch, Denied, "Denied/1/0");
        Show("Cedar", Cedar, Eight, "Found/1/1");

        static void Show(string name, string input, Reply first, string expected)
        {
            string generic = Attempt(false);
            string typed = Attempt(true);
            Check(generic == (first == Eight ? "Found/1/1" : "Error/1/0") && typed == expected);
            Console.WriteLine($"{name,-9} {generic,-17} {typed}");

            string Attempt(bool typed)
            {
                var store = new Directory();
                Reply r = Dispatch(store, "inventory", input, "A");
                Check(r == first);
                if (!typed && r.Value is null) r = new("Error");
                // Only this missing-field fixture has an independently supplied correction.
                bool retry = r.Code == "Invalid" && input == "{}";
                if (retry) r = Dispatch(store, "inventory", Cedar, "A");
                return $"{r.Code}/{(retry ? 2 : 1)}/{store.Reads}";
            }
        }
    }

    public static void Floor()
    {
        Console.WriteLine("Floor       old strict     old skip        extended     (room or code/reads)");
        Show("omitted", Cedar, Eight, Eight);
        Show("null", """{"room":"Cedar","floor":null}""", Invalid, Eight);
        Show("2", """{"room":"Cedar","floor":2}""", Invalid, Eight);
        Show("3", """{"room":"Cedar","floor":3}""", Invalid, Denied);
        Show("text", """{"room":"Cedar","floor":"2"}""", Invalid, Invalid);
        Run("""{"room":"Cedar","floor":2,"organizer":"B"}""", Invalid);
        Run("""{"room":"Cedar","floor":2,"floor":3}""", Invalid);
        Run("""{"room":"Birch","floor":1}""", Denied);

        static void Show(string name, string json, Reply old, Reply extended)
        {
            string a = Legacy(Strict, old);
            string b = Legacy(Skip, Eight);
            Console.WriteLine($"{name,-11} {a,-14} {b,-15} {Run(json, extended)}");

            string Legacy(Wire parser, Reply expected)
            {
                var db = new Directory();
                Reply reply;
                try
                {
                    var input = JsonSerializer.Deserialize(json, parser.Original)!;
                    reply = Execute(db, "inventory", "A", new(input.Room));
                }
                catch (JsonException) { reply = Invalid; }
                Check(reply == expected && db.Reads == (expected == Eight ? 1 : 0));
                return $"{reply.Value?.Room ?? reply.Code}/{db.Reads}";
            }
        }
    }

    internal static void Check(bool condition)
    {
        if (!condition) throw new InvalidOperationException("Unexpected tool effect");
    }
}
