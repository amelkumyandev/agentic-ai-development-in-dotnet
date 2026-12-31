static class Examples
{
    public static void Rooms()
    {
        Room[] rooms = Sample.Rooms;
        Window free = Sample.Common;
        TimeSpan length = TimeSpan.FromMinutes(30);

        Decision Pick(Need need, int people = 6) =>
            Schedule.Choose(rooms, people, need, free, length);

        Show("Digital", Pick(Need.Digital), Birch);
        Show("Nine", Pick(Need.Digital, 9), new NoMatch());
        Show("Unresolved", Pick(Need.Unresolved), new Ask());
        Show("Previous", Pick(Need.Previous), new Ask());
        Show("No requirement", Pick(Need.NotRequired), Cedar);
        Show("Whiteboard", Pick(Need.Whiteboard), Cedar);

        free = new Window(new(12, 45), new(14, 0));
        Show("Only 15 min in Cedar", Pick(Need.Whiteboard), new NoMatch());
        free = new Window(new(13, 15), new(13, 45));
        Show("Later start", Pick(Need.Digital),
            new Suggest("Birch", new(13, 15)));

        CheckBoundaries();
        Console.WriteLine("Boundary checks passed.");
    }

    static Suggest Birch => new("Birch", new(13, 0));
    static Suggest Cedar => new("Cedar", new(12, 30));

    static void Show(string label, Decision actual, Decision expected)
    {
        if (actual != expected)
            throw new InvalidOperationException(
                $"{label} expected {expected}, got {actual}.");
        Console.WriteLine($"{label} -> {Describe(actual)}");
    }

    static string Describe(Decision result) => result switch
    {
        Suggest s => $"{s.Id} at {s.Start:HH:mm}",
        Ask => "Which kind of board?",
        NoMatch => "No matching room",
        Refuse => "Refused",
        _ => throw new InvalidOperationException()
    };

    static void CheckBoundaries()
    {
        var length = TimeSpan.FromMinutes(30);
        var free = Sample.Common;
        Room[] rooms = Sample.Rooms;
        Room plain = new("Pine", 6, Board.None,
            new(12, 30), new(13, 0), 10);

        void Expect(Decision actual, Decision expected)
        {
            if (actual != expected)
                throw new InvalidOperationException(
                    $"Expected {expected}, got {actual}.");
        }

        Expect(Schedule.Choose([plain], 6, Need.NotRequired, free, length),
            new Suggest("Pine", new(12, 30)));
        Expect(Schedule.Choose([plain], 6, Need.Digital, free, length),
            new NoMatch());
        Expect(Schedule.Choose([], 6, Need.Digital, free, length),
            new NoMatch());
        Expect(Schedule.Choose(rooms, 0, Need.Digital, free, length),
            new Refuse());
        Expect(Schedule.Choose(rooms, 6, (Need)99, free, length),
            new Refuse());
        Expect(Schedule.Choose(rooms, 6, Need.Digital, free, TimeSpan.Zero),
            new Refuse());
        Expect(Schedule.Choose(rooms, 6, Need.Digital,
            new Window(new(14, 0), new(13, 0)), length), new Refuse());
        Expect(Schedule.Choose([plain], 6, Need.NotRequired,
            new Window(new(13, 0), new(14, 0)), length), new NoMatch());
        Expect(Schedule.Choose([plain], 6, Need.NotRequired,
            new Window(new(13, 1), new(14, 0)), length), new NoMatch());
        Expect(Schedule.Choose([plain], 6, Need.NotRequired, free,
            length + TimeSpan.FromTicks(1)), new NoMatch());
        Array.Reverse(rooms);
        Expect(Schedule.Choose(rooms, 6, Need.Digital, free, length), Birch);
    }

    // A fixture for a single extraction. No provider is contacted.
    static Need Extract(string words) => words switch
    {
        "the board we used" => Need.Previous,
        "a digital board" => Need.Digital,
        _ => Need.Unresolved
    };

    static Need Confirm(Need proposed, Need confirmed) =>
        proposed == confirmed ? proposed : Need.Unresolved;

    public static void Routes()
    {
        const string words = "the board we used";
        var confirmed = Need.Previous;
        var checkedNeed = Confirm(Extract(words), confirmed);

        Step Script(Need seen) => seen switch
        {
            Need.Previous => Step.ReadNote,
            Need.Digital or Need.Whiteboard or Need.NotRequired =>
                Step.Search,
            _ => Step.Ask
        };

        Test("Form", Need.Digital, Host.Fixed, false, null, Birch, 1, 0);
        Test("Fixed", confirmed, Host.Fixed, true, Board.Digital,
            Birch, 2, 1);
        Test("Extract once", checkedNeed, Host.Fixed, true, Board.Digital,
            Birch, 2, 1);
        Test("Choose per turn", confirmed, Script, true, Board.Digital,
            Birch, 2, 1);
        Test("Ambiguous", confirmed, Script, true, null, new Ask(), 2, 1);
        Test("No access", confirmed, Script, false, Board.Digital,
            new Refuse(), 1, 0);
        Test("Repeat read", confirmed, _ => Step.ReadNote, true, null,
            new Refuse(), 2, 1);
        Test("Early search", confirmed, _ => Step.Search, true, null,
            new Ask(), 1, 0);
        Test("Disputed label", Confirm(Extract("a digital board"), confirmed),
            Host.Fixed, true, Board.Digital, new Ask(), 1, 0);
        Test("A board", Extract("a board"), Host.Fixed, true, null,
            new Ask(), 1, 0);
        Test("Optional", Need.NotRequired, Script, true, null, Cedar, 1, 0);
        Test("Whiteboard note", confirmed, Script, true, Board.Whiteboard,
            Cedar, 2, 1);
        Test("Move", confirmed, _ => Step.Move, true, null,
            new Refuse(), 1, 0);
    }

    static void Test(string name, Need need, Func<Need, Step> next,
        bool mayRead, Board? note, Decision result, int turns, int reads)
    {
        int calls = 0;
        Board? Read()
        {
            calls++;
            return note;
        }

        Trace actual = Host.Run(need, next, mayRead, Read);
        if (actual != new Trace(result, turns, reads) || calls != reads)
            throw new InvalidOperationException($"{name} failed: {actual}");

        Console.WriteLine($"{name} | turns={actual.Turns} reads={calls}" +
            $" -> {Describe(actual.Result)}");
    }
}
