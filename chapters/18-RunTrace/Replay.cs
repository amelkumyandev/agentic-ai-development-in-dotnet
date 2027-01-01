static class Replay
{
    record Input(int Rule, string? Note, bool BoardOnForm);
    record Run(string Pick, string Room, int Writes, string Reply);
    static readonly Input Saved = new(1, "Birch", true);
    static readonly Run Seen = new("Birch", "Birch", 1, "M7/Birch");

    static string Choose(Input x)
    {
        if (x.Note is not ("Birch" or "Oak"))
            return "unknown";
        return x.Rule switch
        {
            0 => "Birch",
            1 => x.Note,
            2 => x.BoardOnForm ? "Oak" : x.Note,
            _ => "unknown"
        };
    }

    static Run Simulate(Input x, bool permit = true)
    {
        string pick = Choose(x);
        List<string> calendar = ["Cedar"];
        if (permit && (pick is "Birch" or "Oak"))
            calendar.Add(pick);
        int writes = calendar.Count - 1;
        string reply = writes == 0 ? "hold" : "M7/" + calendar[^1];
        return new(pick, calendar[^1], writes, reply);
    }

    public static void Capture()
    {
        Run Pinned(Input x) => Simulate(x);
        Run Latest(Input x) => Simulate(x with { Rule = 2 });
        Input aligned = Saved with { Note = "Oak" };
        Check(Pinned(aligned) == Latest(aligned));
        Check(Fixed(Latest(aligned)));
        Run old = Pinned(Saved), now = Latest(Saved);
        Check(old == Seen && Fixed(now));
        Console.WriteLine($"M7 | current {now.Reply} | saved {old.Reply}");
        Console.WriteLine("Oak note | both M7/Oak | one write each");
    }

    public static void Gaps()
    {
        Run Fill(Input x) => Simulate(x with { Note = x.Note ?? "Birch" });
        Check(Fill(Saved) == Simulate(Saved));
        Input gap = Saved with { Note = null };
        Run guess = Fill(gap), stop = Simulate(gap);
        Check(guess == Seen);
        Check(stop == new Run("unknown", "Cedar", 0, "hold"));
        Check(Simulate(Saved with { Rule = 9 }) == stop);
        Console.WriteLine($"Missing | fill {guess.Reply} | keep {stop.Reply}");
        Console.WriteLine($"Writes {guess.Writes} vs {stop.Writes} | keep Cedar");
        Console.WriteLine("Complete | both M7/Birch");
    }

    public static void Fidelity()
    {
        bool RoomOnly(Run x) => x.Room == Seen.Room;
        bool Full(Run x) => x == Seen;
        Run baseline = Simulate(Saved);
        Check(RoomOnly(baseline) && Full(baseline));
        Run twice = baseline with { Writes = 2 };
        Check(RoomOnly(twice) && !Full(twice));
        Check(!Full(baseline with { Reply = "hold" }));
        Check(!Full(baseline with { Pick = "Oak" }));
        Console.WriteLine("M7/Birch | room vs full | saved True/True");
        Console.WriteLine($"Two writes | {RoomOnly(twice)}/{Full(twice)}");
    }

    static bool Fixed(Run x) =>
        x == new Run("Oak", "Oak", 1, "M7/Oak");

    public static void Recompute()
    {
        Run Reuse(Input x) => Seen with { Pick = Choose(x) };
        Check(Reuse(Saved) == Simulate(Saved));
        Input edit = Saved with { Note = "Oak" };
        Run stale = Reuse(edit), fresh = Simulate(edit);
        Check(stale.Pick == fresh.Pick && stale.Reply == "M7/Birch");
        Check(!Fixed(stale) && Fixed(fresh));
        Check(Simulate(edit, false) == new Run("Oak", "Cedar", 0, "hold"));
        Console.WriteLine($"Oak | reuse {stale.Reply} | rerun {fresh.Reply}");
        Console.WriteLine("Saved | both M7/Birch | denied rerun writes 0");
    }

    static Run[] Grid(Input x) =>
    [
        Simulate(x),
        Simulate(x with { Note = "Oak" }),
        Simulate(x with { Rule = 2 }),
        Simulate(x with { Note = "Oak", Rule = 2 })
    ];

    public static void Intervene()
    {
        Run[] cells = Grid(Saved);
        Check(cells[0] == Seen && Fixed(cells[1]));
        Check(Fixed(cells[2]) && Fixed(cells[3]));
        Check(Grid(Saved with { Note = "Oak" }).All(Fixed));
        Console.WriteLine("Saved | note | rule | both");
        Console.WriteLine(string.Join(" | ", cells.Select(c => c.Reply)));
        Console.WriteLine("All write once | aligned control all Oak");
    }

    public static void Causes()
    {
        string Pattern(Input x) =>
            string.Concat(Grid(x).Select(r => Fixed(r) ? "1" : "0"));
        Input other = new(0, "Birch", false);
        Check(Simulate(other) == Seen);
        Check(Pattern(Saved) == "0111" && Pattern(other) == "0001");
        Check(Grid(other).Take(3).All(r => r == Seen));
        Check(Pattern(new(1, "Oak", false)) == "1111");
        Check(Pattern(Saved with { Rule = 0 }) == "0011");
        Check(Pattern(other with { Rule = 1 }) == "0101");
        Console.WriteLine("Pass | saved, note, rule, both");
        Console.WriteLine($"Form | R1 {Pattern(Saved)} | R0 0011");
        Console.WriteLine($"No form | R1 0101 | R0 {Pattern(other)}");
        Console.WriteLine("Aligned control 1111");
    }

    static void Check(bool ok)
    {
        if (!ok)
            throw new InvalidOperationException("Replay failed.");
    }
}
