using System.Text.Json;

internal static class Derived
{
    // Dates are days in June 2026. A version identifies one immutable record
    // within one owner's board history. Until is the first excluded day.
    private sealed record Fact(string Owner, int Version, string Board, int Until);
    private sealed record Entry(string Text, int Board, int Room);

    private sealed class CopiesOf(Fact source)
    {
        private readonly string summary = $"Prefers {source.Board}";
        private readonly string cached = $"Choose {source.Board}";
        private readonly Entry[] index =
            [new("Birch", 0, 1), new(source.Board, 1, 0)];

        public string Read(Fact? current, int day, bool validate)
        {
            if (validate && (current is null || current.Owner != source.Owner ||
                current.Version != source.Version || day >= current.Until))
                return "-/-/-";

            // Dot product with a query weighting board 2 and room 1.
            var hit = index.MaxBy(e => 2 * e.Board + e.Room)!;
            Check(summary == $"Prefers {hit.Text}" &&
                cached == $"Choose {hit.Text}");
            return $"{summary["Prefers ".Length]}/{cached["Choose ".Length]}" +
                $"/{hit.Text[0]}";
        }
    }

    private static void Copies()
    {
        Fact first = new("Alex", 1, "Digital", 8);
        Fact corrected = new("Alex", 2, "Whiteboard", 8);
        Fact sam = new("Sam", 1, "Whiteboard", 9);
        var old = new CopiesOf(first);
        Console.WriteLine("Event       retained S/C/V   checked S/C/V");
        Trial("Current", old, first, 7, "D/D/D", true);
        Trial("Corrected", old, corrected, 7, "D/D/D", false);
        Trial("Expired", old, first, 8, "D/D/D", false);
        Trial("Deleted", old, null, 7, "D/D/D", false);
        Trial("Rebuilt", new(corrected), corrected, 7, "W/W/W", true);
        Trial("Sam", new(sam), sam, 8, "W/W/W", true);

        static void Trial(string label, CopiesOf copy, Fact? now, int day,
            string triple, bool live)
        {
            string a = copy.Read(now, day, false);
            string b = copy.Read(now, day, true);
            Check(a == triple && b == (live ? triple : "-/-/-"));
            Console.WriteLine($"{label,-12}{a,-17}{b}");
        }
    }

    // The host has already authorized each event for Alex's board setting.
    // A null value is a deletion. Only a new grant can set a later value.
    private sealed record Change(int Version, string? Board);

    private static void Deliver(bool inspect)
    {
        Change save = new(1, "Digital"), delete = new(2, null);
        Change grant = new(3, "Whiteboard");
        Change? latest = null;
        Console.WriteLine(inspect ? "Event   arrival JSON            versioned JSON"
            : "Event   arrival       versioned    retained version");
        Apply("Save", save, save);
        Apply("Delete", delete, delete);
        Apply("Replay", save, delete);
        Apply("Grant", grant, grant);
        Apply("Late", delete, grant);

        void Apply(string label, Change incoming, Change expected)
        {
            var arrival = incoming;
            if (latest is null || incoming.Version > latest.Version)
                latest = incoming;
            Check(latest == expected);
            Check(label switch
            {
                "Replay" => arrival == save,
                "Late" => arrival == delete,
                _ => arrival == expected
            });
            if (inspect)
                Receive(label, Body(arrival), Body(latest), expected.Board);
            else
                Console.WriteLine($"{label,-8}{arrival.Board ?? "-",-14}" +
                    $"{latest.Board ?? "-",-13}{latest.Version}");
        }
    }

    private static string Body(Change row) =>
        JsonSerializer.Serialize(new { row.Board });

    private static void Receive(string label, string first, string second,
        string? want)
    {
        using var parsed = JsonDocument.Parse(second);
        Check(parsed.RootElement.GetProperty("Board").GetString() == want);
        Check(label switch
        {
            "Replay" => first.Contains("Digital") && !second.Contains("Digital"),
            "Late" => first.Contains("null") && second.Contains("Whiteboard"),
            _ => first == second
        });
        Console.WriteLine($"{label,-8}{first,-24}{second}");
    }

    // All episodes concern Alex choosing Digital. E1 and E2 are separate
    // user observations. S1 is the assistant's summary of E1.
    private sealed record Episode(string Id, string Origin, int Until);
    private static readonly Episode E1 = new("E1", "E1", 8);
    private static readonly Episode E2 = new("E2", "E2", 10);
    private static readonly Episode S1 = new("S1", "E1", 10);

    private static int Count(Episode[] rows, int day, bool originals) =>
        rows.Where(e => day < e.Until && (!originals || e.Id == e.Origin))
            .Select(e => e.Id).Distinct().Count();

    private static bool Save(int support, bool consent) => support >= 2 && consent;

    private static void Roots()
    {
        Console.WriteLine("Inputs     consent   rows save   roots save   auto");
        Test([E1], true, 1, 1);
        Test([E1, S1], true, 2, 1);
        Test([E1, E2], true, 2, 2);
        Test([E1, E2], false, 2, 2);

        static void Test(Episode[] rows, bool consent, int a, int b)
        {
            int all = Count(rows, 7, false), sources = Count(rows, 7, true);
            bool loose = Save(all, consent), strict = Save(sources, consent);
            Check(all == a && sources == b);
            Check(loose == (a == 2 && consent) && strict == (b == 2 && consent));
            bool automatic = sources >= 2;
            Check(automatic == (b == 2));
            string ids = string.Join("+", rows.Select(e => e.Id));
            Console.WriteLine($"{ids,-11}{consent,-10}{all,-5}{loose,-7}" +
                $"{sources,-6}{strict,-7}{automatic}");
        }
    }

    private static void Retract()
    {
        Episode[] file = [E1, E2, S1];
        bool frozen = Save(Count(file, 7, true), true);
        string? retained = frozen ? "Digital" : null;
        string? derived = retained;

        Console.WriteLine("Day   live originals   retained   rechecked");
        foreach (int day in new[] { 7, 8, 10 })
        {
            int support = Count(file, day, true);
            if (!Save(support, true)) derived = null;
            Check(support == (day == 7 ? 2 : day == 8 ? 1 : 0));
            Check(retained == "Digital" && (derived == "Digital") == (day == 7));
            Console.WriteLine($"{day,-6}{support,-17}{retained,-11}" +
                $"{derived ?? "-"}");
        }
    }

    private static void Check(bool condition)
    {
        if (!condition) throw new InvalidOperationException("Memory mismatch.");
    }

    public static void Run(string mode)
    {
        switch (mode)
        {
            case "copies": Copies(); break;
            case "delayed": Deliver(false); break;
            case "request": Deliver(true); break;
            case "roots": Roots(); break;
            case "retract": Retract(); break;
            default: throw new ArgumentOutOfRangeException(nameof(mode));
        }
    }
}
