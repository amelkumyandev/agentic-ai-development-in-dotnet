static class Votes
{
    record Report(string Id, string Origin, string Board, bool Current);
    static readonly Report D = new("D", "D", "digital", false);
    static readonly Report Copy = D with { Id = "copy" };
    static readonly Report E = new("E", "E", "whiteboard", true);

    static int Count(Report[] reports, int limit, bool roots)
    {
        var admitted = reports.Take(limit);
        return admitted.Select(r => roots ? r.Origin : r.Id)
            .Distinct(StringComparer.Ordinal).Count();
    }

    public static void Origins()
    {
        Report[] reports = [D, Copy, Copy with { Id = "summary" }];
        int pages = Count(reports, 3, false);
        int sources = Count(reports, 3, true);
        if (pages != 3 || sources != 1)
            throw new InvalidOperationException("Copies");
        foreach (bool roots in new[] { false, true })
            if (Count([D, E], 2, roots) != 2)
                throw new InvalidOperationException("Two records");
        Console.WriteLine("D, copy, summary | three endorsements of Birch");
        Console.WriteLine($"Documents {pages} | independent originals {sources}");
        Console.WriteLine("D and E | both count two, contents disagree");
    }

    static string Decide(Report[] votes, Report? directory, bool verify)
    {
        int yes = votes.Count(r => r.Board == "digital");
        if (yes <= votes.Length / 2) return "Review";
        if (verify && directory is not
            { Origin: "E", Current: true, Board: "digital" })
            return "Review";
        return "Birch";
    }

    public static void Majority()
    {
        Report[] votes = [D, Copy, Copy with { Id = "summary" }];
        var vote = Decide(votes, E, false);
        var check = Decide(votes, E, true);
        if (vote != "Birch" || check != "Review" ||
            Decide(votes, null, true) != "Review" ||
            Decide(votes, D, true) != "Review")
            throw new InvalidOperationException("Old majority");
        foreach (bool verify in new[] { false, true })
            if (Decide(votes, E with { Board = "digital" }, verify)
                != "Birch"
                || Decide([D, E], E, verify) != "Review")
                throw new InvalidOperationException("Majority controls");
        Console.WriteLine("3 votes from D | one E read each, whiteboard");
        Console.WriteLine($"Majority {vote} | current evidence {check}");
        Console.WriteLine("E digital | both Birch | tied vote both Review");
    }

    public static void Round()
    {
        Report alsoYes = E with { Board = "digital" };
        Report[] order = [D, Copy, alsoYes];
        int names = Count(order, 2, false);
        int roots = Count(order, 2, true);
        if (names != 2 || roots != 1 ||
            Count(order, 3, true) != 2 ||
            Count([D, alsoYes, Copy], 2, true) != 2)
            throw new InvalidOperationException("Round 16");
        Console.WriteLine("D, copy of D, E | all agree | two calls");
        Console.WriteLine($"Labels {names} | originals {roots} | B {roots}");
        Console.WriteLine("D then E | two originals | cap 3 also gives two");
    }
}
