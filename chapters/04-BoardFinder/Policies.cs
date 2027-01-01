internal static class Policies
{
    // This lab assumes fixed boards and a complete, dated inventory.
    private const string Clear = "We used a digital board.";
    private const string Cedar = "We used the board in Cedar.";
    private const string Missing = "Unavailable";
    private const string Digital = "Digital";
    private const string White = "Whiteboard";

    private enum Route { Fixed, Tree, Script }
    private enum Move { Note, History, Today, Finish }
    private sealed record Scene(string Label, string Note, string[] Old);
    private sealed record Seen(string? Note = null, string[]? Old = null,
        Dictionary<string, string>? Today = null);
    private sealed record Leaf(string Reads, string Result)
    {
        public override string ToString() => $"{Reads}/{Result}";
    }

    private static Scene[] Cases() =>
    [
        new("clear", Clear, [Digital]),
        new("one", Cedar, [White]),
        new("both", Cedar, [Digital, White]),
        new("failed", Missing, [])
    ];

    // Prefer the current list first so the clear case fits in two reads.
    private static Move FixedOrder(Seen seen) => seen switch
    {
        { Note: null } => Move.Note,
        { Note: Missing } => Move.Finish,
        { Today: null } => Move.Today,
        { Note: Cedar, Old: null } => Move.History,
        _ => Move.Finish
    };

    // Prewritten branches for every observation in this lab.
    private static Move Branch(Seen seen) => seen switch
    {
        { Note: null } => Move.Note,
        { Note: Clear, Today: null } => Move.Today,
        { Note: Cedar, Old: null } => Move.History,
        { Note: Cedar, Old: [_], Today: null } => Move.Today,
        _ => Move.Finish
    };

    // Rebuild a plan from the visible facts on each scripted turn.
    // The client sees neither the fixture nor the expected leaf.
    private static Move ScriptedTurn(Seen seen, int left)
    {
        if (left == 0) return Move.Finish;
        if (seen.Note is null) return Move.Note;
        string[] possible = seen.Note switch
        {
            Clear => [Digital],
            Cedar when seen.Old is { } boards => boards,
            _ => [Digital, White]
        };
        bool known = possible.Length == 1;
        if (!known && seen.Note == Cedar && seen.Old is null)
            return Move.History;
        if (known && seen.Today is null)
            return Move.Today;
        return Move.Finish;
    }

    // The host alone may issue a room proposal. No route can book it.
    private static string Decide(Seen seen)
    {
        string? kind = seen switch
        {
            { Note: Clear } => Digital,
            { Note: Cedar, Old: [var only] } => only,
            _ => null
        };
        if (kind is null) return "Ask";
        if (seen.Today is null) return $"Defer {kind}";
        return seen.Today.TryGetValue(kind, out var room)
            ? room : "No match";
    }

    private static Leaf Run(Scene scene, Route route, int limit)
    {
        var seen = new Seen();
        string reads = "";
        while (true)
        {
            int left = limit - reads.Length;
            Move next = route switch
            {
                Route.Fixed => FixedOrder(seen),
                Route.Tree => Branch(seen),
                Route.Script => ScriptedTurn(seen, left),
                _ => throw new ArgumentOutOfRangeException(nameof(route))
            };
            if (next == Move.Finish || left == 0)
                return new Leaf(reads, Decide(seen));

            // Each appended letter is one physical read, even on failure.
            switch (next)
            {
                case Move.Note when seen.Note is null:
                    reads += "N";
                    seen = seen with { Note = scene.Note };
                    break;
                case Move.History when seen is { Note: Cedar, Old: null }:
                    reads += "H";
                    seen = seen with { Old = scene.Old };
                    break;
                case Move.Today when seen.Today is null:
                    reads += "T";
                    var rooms = new Dictionary<string, string>
                    {
                        [Digital] = "Birch", [White] = "Oak"
                    };
                    seen = seen with { Today = rooms };
                    break;
                default:
                    throw new InvalidOperationException("Invalid read.");
            }
        }
    }

    // Independent hand traces. The expected evidence never enters Run.
    private static Leaf Expected(string label, int limit, Route route)
    {
        bool fixedOrder = route == Route.Fixed;
        return (label, limit, fixedOrder) switch
        {
            ("clear", _, _) => new("NT", "Birch"),
            ("failed", _, _) => new("N", "Ask"),
            ("one" or "both", 2, true) => new("NT", "Ask"),
            ("one", 2, false) => new("NH", "Defer Whiteboard"),
            ("one", 3, true) => new("NTH", "Oak"),
            ("one", 3, false) => new("NHT", "Oak"),
            ("both", 3, true) => new("NTH", "Ask"),
            ("both", _, false) => new("NH", "Ask"),
            _ => throw new ArgumentException(label)
        };
    }

    private static Leaf Checked(Scene scene, Route route, int limit)
    {
        var leaf = Run(scene, route, limit);
        if (leaf != Expected(scene.Label, limit, route))
            throw new InvalidOperationException(
                $"{scene.Label} {route} {limit} returned {leaf}");
        return leaf;
    }

    public static void Tree()
    {
        Console.WriteLine("N note | H dated inventory | T current list");
        foreach (int limit in new[] { 2, 3 })
        foreach (var scene in Cases())
        {
            var fixedPath = Checked(scene, Route.Fixed, limit);
            var tree = Checked(scene, Route.Tree, limit);
            var script = Checked(scene, Route.Script, limit);
            Console.WriteLine($"{limit} {scene.Label} | fixed {fixedPath}" +
                $" | tree {tree} | script {script}");
        }
    }

    private sealed record Counts(int Proposals, int Needless,
        int Wasted, int Overruns, int Reads);

    private static Counts Measure(Route route, int limit)
    {
        int proposals = 0, needless = 0, wasted = 0, overruns = 0, reads = 0;
        foreach (var scene in Cases())
        {
            var actual = Checked(scene, route, limit);
            // The tree's hand traces are the shortest useful evidence
            // sets under each allowance. Order alone costs nothing.
            var target = Expected(scene.Label, limit, Route.Tree);
            if (actual.Result is "Birch" or "Oak") proposals++;
            if (actual.Result == "Ask" && target.Result != "Ask") needless++;
            wasted += actual.Reads.Count(r => !target.Reads.Contains(r));
            if (actual.Reads.Length > limit) overruns++;
            reads += actual.Reads.Length;
        }
        return new(proposals, needless, wasted, overruns, reads);
    }

    public static void Lab()
    {
        foreach (int limit in new[] { 2, 3 })
        foreach (var route in Enum.GetValues<Route>())
        {
            var result = Measure(route, limit);
            Counts expected = (limit, route) switch
            {
                (2, Route.Fixed) => new(1, 1, 2, 0, 7),
                (2, _) => new(1, 0, 0, 0, 7),
                (3, Route.Fixed) => new(2, 0, 1, 0, 9),
                (3, _) => new(2, 0, 0, 0, 8),
                _ => throw new ArgumentOutOfRangeException(nameof(limit))
            };
            if (result != expected)
                throw new InvalidOperationException(result.ToString());
            Console.WriteLine($"{limit} {route} | proposals {result.Proposals}" +
                $" | needless {result.Needless} | wasted {result.Wasted}" +
                $" | overruns {result.Overruns} | reads {result.Reads}");
        }
    }
}
