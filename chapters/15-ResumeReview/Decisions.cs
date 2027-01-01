using Microsoft.Data.Sqlite;

static class Decisions
{
    static Decisions() => SQLitePCL.Batteries_V2.Init();

    enum Plan { PriorRead, Conditional, WithIds }
    sealed record Signal(string Id, string Kind);
    sealed record Trace(string State, string Changes, int Seen,
        string Replies);

    static readonly Signal A = new("a1", "A"); // approve
    static readonly Signal W = new("w1", "W"); // withdraw
    static readonly Signal T = new("t1", "T"); // timeout

    static SqliteConnection Open(string path)
    {
        var db = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = path, Pooling = false
        }.ToString());
        db.Open();
        return db;
    }

    static void Create(string path)
    {
        using var db = Open(path);
        using var cmd = db.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE Decision (Op TEXT PRIMARY KEY, State TEXT);
            INSERT INTO Decision VALUES ('M7','Pending');
            CREATE TABLE Seen (Id TEXT PRIMARY KEY, Kind TEXT);
            CREATE TABLE Changes (Seq INTEGER PRIMARY KEY, Kind TEXT);
            """;
        cmd.ExecuteNonQuery();
    }

    static string Read(string path, string sql)
    {
        using var db = Open(path);
        using var cmd = db.CreateCommand();
        cmd.CommandText = sql;
        return Convert.ToString(cmd.ExecuteScalar()) ?? "";
    }

    const string State = "SELECT State FROM Decision WHERE Op='M7'";

    static string Apply(string path, Plan plan, Signal item, bool pending)
    {
        using var db = Open(path);
        using var tx = db.BeginTransaction();
        using var cmd = db.CreateCommand();
        cmd.Transaction = tx;
        cmd.Parameters.AddWithValue("$kind", item.Kind);
        cmd.Parameters.AddWithValue("$id", item.Id);
        string result = Decide(cmd, plan, pending);
        tx.Commit();
        return result;
    }

    static string Decide(SqliteCommand cmd, Plan plan, bool pending)
    {
        if (plan == Plan.WithIds)
        {
            cmd.CommandText = """
                INSERT INTO Seen VALUES ($id,$kind)
                ON CONFLICT(Id) DO NOTHING
                """;
            if (cmd.ExecuteNonQuery() == 0)
            {
                cmd.CommandText = "SELECT Kind FROM Seen WHERE Id=$id";
                return cmd.ExecuteScalar() as string ==
                    (string?)cmd.Parameters["$kind"].Value
                    ? "repeat" : "conflict";
            }
        }

        if (!pending) return "late";
        cmd.CommandText = plan == Plan.PriorRead
            ? "UPDATE Decision SET State=$kind WHERE Op='M7'"
            : """
              UPDATE Decision SET State=$kind
              WHERE Op='M7' AND State='Pending'
              """;
        if (cmd.ExecuteNonQuery() == 0) return "late";
        cmd.CommandText = "INSERT INTO Changes (Kind) VALUES ($kind)";
        cmd.ExecuteNonQuery();
        return "won";
    }

    static Trace Run(Plan plan, Signal[] events, bool overlap = true)
    {
        var dir = Directory.CreateTempSubdirectory("ResumeReview-");
        string path = Path.Combine(dir.FullName, "gate.db");
        try
        {
            Create(path);
            bool Pending() => Read(path, State) == "Pending";
            var ready = overlap ? events.Select(_ => Pending()).ToArray()
                : null;
            var replies = new List<string>();
            for (int i = 0; i < events.Length; i++)
            {
                bool pending = ready?[i] ?? Pending();
                replies.Add(Apply(path, plan, events[i], pending));
            }
            string changes = Read(path, """
                SELECT group_concat(Kind,'') FROM
                  (SELECT Kind FROM Changes ORDER BY Seq)
                """);
            int seen = int.Parse(Read(path, "SELECT count(*) FROM Seen"));
            return new(Read(path, State), changes, seen,
                string.Join(" ", replies));
        }
        finally { dir.Delete(recursive: true); }
    }

    static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Decision trace");
    }

    public static void Race()
    {
        Signal[] schedule = [W, A, T];
        var cached = Run(Plan.PriorRead, schedule);
        var guarded = Run(Plan.Conditional, schedule);
        var expected = new Trace("W", "W", 0, "won late late");
        Check(cached == new Trace("T", "WAT", 0, "won won won"));
        Check(guarded == expected);
        foreach (var plan in new[] { Plan.PriorRead, Plan.Conditional })
            Check(Run(plan, schedule, overlap: false) == expected);

        Console.WriteLine("W withdraw, A approve, T timeout | order WAT");
        Console.WriteLine($"All saw Pending | prior {cached.Changes}" +
            $" | conditional {guarded.Changes}");
        Console.WriteLine($"Reopen | {cached.State} | {guarded.State}");
        Console.WriteLine($"Prior {cached.Replies} | gate {guarded.Replies}");
        Console.WriteLine("Read in turn | both W, one change");
    }

    public static void Duplicate()
    {
        Signal[] schedule = [T, T, A, A, A with { Kind = "W" }];
        var gate = Run(Plan.Conditional, schedule);
        var ids = Run(Plan.WithIds, schedule);
        Check(gate == new Trace("T", "T", 0, "won late late late late"));
        Check(ids == new Trace("T", "T", 2,
            "won repeat late repeat conflict"));
        Check(Run(Plan.Conditional, [T, A]) ==
            new Trace("T", "T", 0, "won late"));
        Check(Run(Plan.WithIds, [T, A]) ==
            new Trace("T", "T", 2, "won late"));

        Console.WriteLine("T twice, A twice, then W reusing a1");
        Console.WriteLine($"With IDs {ids.Replies}");
        Console.WriteLine($"No IDs   {gate.Replies}");
        Console.WriteLine($"Changes {gate.Changes}/{ids.Changes}" +
            $" | saved IDs {gate.Seen}/{ids.Seen}");
        Console.WriteLine("T then A | both won late, timeout stands");
    }

    static IEnumerable<Signal[]> Permutations()
    {
        Signal[] items = [A, W, T];
        foreach (var first in items)
        foreach (var second in items)
        foreach (var third in items)
            if (first != second && first != third && second != third)
                yield return [first, second, third];
    }

    public static void Orders()
    {
        var orders = Permutations().ToArray();
        string[] keys = ["AWT", "ATW", "WAT", "WTA", "TAW", "TWA"];
        Check(orders.Select(o => string.Concat(o.Select(x => x.Kind)))
            .SequenceEqual(keys));
        const string winners = "AAWWTT";
        int prior = 0, guarded = 0;
        for (int i = 0; i < orders.Length; i++)
        {
            var order = orders[i];
            string winner = winners[i].ToString();
            var expected = new Trace(winner, winner, 0, "won late late");
            var cached = Run(Plan.PriorRead, order);
            Check(cached == new Trace(keys[i][2..], keys[i], 0,
                "won won won"));
            if (cached == expected) prior++;
            if (Run(Plan.Conditional, order) == expected) guarded++;
            Check(Run(Plan.PriorRead, order, false) == expected);
            Check(Run(Plan.Conditional, order, false) == expected);

            var twice = order.SelectMany(x => new[] { x, x }).ToArray();
            Check(Run(Plan.WithIds, twice) == new Trace(winner, winner,
                3, "won repeat late repeat late repeat"));
        }
        Check(prior == 0 && guarded == 6);
        Console.WriteLine("One change, first committed decision stands");
        Console.WriteLine($"Overlap prior {prior}/6 | gate {guarded}/6");
        Console.WriteLine($"Orders  | {string.Join(" ", keys)}");
        Console.WriteLine($"Winners | {winners} | read in turn both 6/6");
        Console.WriteLine("Repeat each ID | six orders, one change each");
    }
}
