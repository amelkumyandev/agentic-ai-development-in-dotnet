static partial class Lab
{
    static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Lab history");
    }

    public static void Processes()
    {
        var separate = Run(false, true);
        var shared = Run(true, true);
        Check(separate == new Trace(2, 2, 2, 1));
        Check(shared == new Trace(1, 1, 1, 0));
        Check(Run(false, false) == new Trace(1, 1, 1, 1));
        Check(Run(true, false) == shared);
        Console.WriteLine("Two processes | one job");
        Console.WriteLine($"Calls | private {separate.Calls} " +
            $"| shared {shared.Calls}");
        Console.WriteLine($"Grants | private {separate.Grants} " +
            $"| shared {shared.Grants}");
        Console.WriteLine("One worker | both send 1");
    }

    enum Board { Digital, Whiteboard }
    sealed record Source(string Name, string Root, Board Board);
    static readonly Source D = new("D", "D", Board.Digital);
    static readonly Source Copy = D with { Name = "Copy" };
    static readonly Source E = new("E", "E", Board.Whiteboard);

    static (string Result, string Calls) Review(bool byRoot,
        Source[] offers, int left = 1, Action? inFlight = null)
    {
        // Both summaries cite D. They disagree about its content.
        var first = (Source: D, Says: Board.Digital);
        var other = (Source: D, Says: Board.Whiteboard);
        Check(first.Says != other.Says && first.Source == other.Source);
        var request = offers.FirstOrDefault(s => byRoot
            ? s.Root != first.Source.Root : s.Name != first.Source.Name);
        if (request == null || left == 0) return ("Stop", "");
        --left;
        inFlight?.Invoke(); // The call has left, with no answer yet
        Check(left == 0);
        var answer = request; // Scripted reply for this record
        if (answer.Root != E.Root) return ("Stop", request.Name);
        return (answer.Board == Board.Digital ? "Fits" : "Reject",
            request.Name);
    }

    public static void Resolve()
    {
        Source[] offered = [Copy, E];
        var name = Review(false, offered);
        var root = Review(true, offered);
        Check(name == ("Stop", "Copy") && root == ("Reject", "E"));
        foreach (bool byRoot in new[] { false, true })
        {
            Check(Review(byRoot, [E]) == root);
            Check(Review(byRoot, offered, 0) == ("Stop", ""));
            Check(Review(byRoot, [E with { Board = Board.Digital }])
                == ("Fits", "E"));
        }
        Check(Review(true, [Copy]) == ("Stop", ""));
        Check(Review(false, [Copy]) == name);
        Console.WriteLine("Digital required | two summaries of D disagree");
        Console.WriteLine($"Name asks {name.Calls} {name.Result} " +
            $"| root asks {root.Calls} {root.Result}");
        Console.WriteLine("E alone | reject Whiteboard, accept Digital");
        Console.WriteLine("Copy only | both stop, root spends 0");
        Console.WriteLine("No calls left | both stop");
    }

    enum Order { InReview, InTransit, Never }
    sealed record Move(string Id, string Meeting, int Version,
        string Room, DateTimeOffset Start);
    static readonly Move M7 = new("M7", "D1", 7, "Birch",
        new(2026, 9, 10, 13, 0, 0, TimeSpan.Zero));

    static (string Events, int Writes, string Report) Timeline(
        bool current, Order order, bool visible = true)
    {
        var calendar = new List<Move>();
        bool allowed = true;
        bool saved = allowed;
        var log = new List<string> { "hold" };
        void Revoke()
        {
            allowed = false;
            log.Add("withdraw");
        }
        var answer = Review(true, [E with { Board = Board.Digital }],
            inFlight: () =>
            {
                log.Add("send");
                if (order == Order.InReview) Revoke();
            });
        Check(answer == ("Fits", "E"));
        log.Add("fits");
        if (!(current ? allowed : saved))
            return (string.Join(" ", log) + " block", calendar.Count,
                "Blocked");
        log.Add("write");
        if (order == Order.InTransit) Revoke();
        // The calendar honors a request already released by the host.
        calendar.Add(M7);
        log.Add("lost");
        Move? receipt = visible ? calendar.SingleOrDefault() : null;
        log.Add("read");
        return (string.Join(" ", log), calendar.Count,
            receipt == M7 ? "Committed" : "Unknown");
    }

    public static void Withdraw()
    {
        var cached = Timeline(false, Order.InReview);
        var gate = Timeline(true, Order.InReview);
        const string early = "hold send withdraw fits ";
        Check(cached == (early + "write lost read", 1, "Committed"));
        Check(gate == (early + "block", 0, "Blocked"));
        const string late = "hold send fits write withdraw lost read";
        foreach (bool current in new[] { false, true })
        {
            Check(Timeline(current, Order.Never) ==
                ("hold send fits write lost read", 1, "Committed"));
            Check(Timeline(current, Order.InTransit) ==
                (late, 1, "Committed"));
            Check(Timeline(current, Order.InTransit, false) ==
                (late, 1, "Unknown"));
        }
        Console.WriteLine("M7 | one favorable review, one call spent");
        Console.WriteLine($"Writes after withdrawal | cached " +
            $"{cached.Writes} | gate {gate.Writes}");
        Console.WriteLine(gate.Events);
        Console.WriteLine(late);
        Console.WriteLine("In transit | 1 write, no proof = Unknown");
    }

    public static void Crash()
    {
        var early = Run(true, false, Cut.After, false);
        var check = Run(true, false, Cut.After, true);
        Check(early == new Trace(2, 2, 1, 0));
        Check(check == new Trace(1, 1, 0, 0));
        foreach (bool verify in new[] { false, true })
        {
            Check(Run(true, false, Cut.Before, verify)
                == new Trace(2, 1, 1, 0));
            Check(Run(true, false, Cut.None, verify)
                == new Trace(1, 1, 1, 0));
        }
        Console.WriteLine("Worker exit | same missing reply");
        Console.WriteLine($"After send | refund {early.Calls} calls " +
            $"| reconcile {check.Calls}");
        Console.WriteLine("After send | proved spent, 0 replies");
        Console.WriteLine("Before send | both grant twice, send once");
        Console.WriteLine("No exit | both grant once, send once, 1 reply");
    }
}
