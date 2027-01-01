internal static class Catalog
{
    private sealed record Tool(string Id, string Words, bool Allowed = true);
    private sealed record Question(string Words, string Needed);

    private static Tool[] Snapshot(bool changed)
    {
        var tools = new List<Tool>
        {
            new("map", "cedar floor route"),
            new("board", "cedar board inventory"),
            new("aisle", "desk inventory chair"),
            new("note", "meeting note board"),
            new("all", "cedar board inventory now", false)
        };
        for (int i = 0; i < 123; i++)
            tools.Add(new($"room{i:D3}", $"supply zone{i:D3}"));
        if (changed) tools.Add(new("ad", "cedar board inventory brochure"));
        return tools.ToArray();
    }

    private static string[] Shortlist(Tool[] tools, string question, int k,
        bool filterFirst, bool score)
    {
        var words = question.Split(' ').ToHashSet(StringComparer.Ordinal);
        IEnumerable<Tool> pool = tools;
        if (filterFirst) pool = pool.Where(t => t.Allowed);
        if (score)
            pool = pool.OrderByDescending(t => t.Words.Split(' ').Count(words.Contains))
                       .ThenBy(t => t.Id, StringComparer.Ordinal);
        return pool.Take(k).Where(t => t.Allowed).Select(t => t.Id).ToArray();
    }

    public static void Run(string mode)
    {
        if (mode == "rank") Rank();
        else Recall();
    }

    private static void Rank()
    {
        var tools = Snapshot(false);
        Console.WriteLine("Question          first allowed   rank then filter   filter then rank");
        Compare("floor route", "map", "map", "map");
        Compare("board inventory", "map", "None", "board");
        Compare("meeting note", "map", "note", "note");

        void Compare(string q, string first, string late, string early)
        {
            string Pick(bool before, bool score) =>
                Shortlist(tools, q, 1, before, score).SingleOrDefault() ?? "None";
            string a = Pick(true, false), b = Pick(false, true), c = Pick(true, true);
            if (tools.Length != 128 || (a, b, c) != (first, late, early))
                throw new InvalidOperationException(q);
            Console.WriteLine($"{q,-17} {a,-15} {b,-18} {c}");
        }
    }

    private static void Recall()
    {
        Question[] questions =
        [
            new("floor route", "map"), new("board inventory", "board"),
            new("meeting note", "note"), new("desk chair", "aisle"),
            new("whiteboard", "board")
        ];
        Console.WriteLine("Tools  k   hits   misses   missed questions in order");
        Evaluate(false, 1, "whiteboard");
        Evaluate(false, 2, "");
        Evaluate(true, 1, "board inventory, whiteboard");
        Evaluate(true, 2, "whiteboard");

        void Evaluate(bool changed, int k, string expected)
        {
            var tools = Snapshot(changed);
            var misses = questions.Where(q =>
                !Shortlist(tools, q.Words, k, true, true).Contains(q.Needed)).ToArray();
            string lost = string.Join(", ", misses.Select(q => q.Words));
            if (tools.Length != (changed ? 129 : 128) || lost != expected)
                throw new InvalidOperationException("Unexpected omissions.");
            int hits = questions.Length - misses.Length;
            Console.WriteLine($"{tools.Length,-6} {k,-3} {hits}/5    {misses.Length}/5      {lost}".TrimEnd());
        }
    }
}
