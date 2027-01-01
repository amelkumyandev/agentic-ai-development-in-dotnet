using System.Diagnostics;
using Microsoft.Data.Sqlite;

static partial class Lab
{
    static Lab() => SQLitePCL.Batteries_V2.Init();

    enum Cut { None, Before, After }
    const int Interrupted = 37;
    const string Free = "SELECT Free FROM Job";
    const string Sent = "SELECT COUNT(*) FROM Calls";

    static SqliteConnection Open(string path)
    {
        var db = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(path, "job.db"),
            Pooling = false, DefaultTimeout = 10
        }.ToString());
        db.Open();
        return db;
    }

    static int Write(SqliteConnection db, string sql, string id = "",
        SqliteTransaction? tx = null)
    {
        using var cmd = db.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = sql;
        if (id.Length > 0) cmd.Parameters.AddWithValue("$id", id);
        return cmd.ExecuteNonQuery();
    }

    static int Read(SqliteConnection db, string sql)
    {
        using var cmd = db.CreateCommand();
        cmd.CommandText = sql;
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    static void Setup(SqliteConnection db)
    {
        Write(db, """
            CREATE TABLE Job(Free INTEGER NOT NULL);
            INSERT INTO Job VALUES(1);
            CREATE TABLE Ready(Id TEXT PRIMARY KEY);
            CREATE TABLE Grants(Id TEXT PRIMARY KEY);
            CREATE TABLE Calls(Id TEXT PRIMARY KEY);
            CREATE TABLE Replies(Id TEXT PRIMARY KEY);
            """);
    }

    static bool Reserve(SqliteConnection db, string id, bool shared)
    {
        int mine = 1;
        using var tx = db.BeginTransaction();
        bool won = shared
            ? Write(db, "UPDATE Job SET Free=0 WHERE Free=1", tx: tx) == 1
            : Interlocked.CompareExchange(ref mine, 0, 1) == 1;
        if (won) Write(db, "INSERT INTO Grants VALUES($id)", id, tx);
        tx.Commit();
        return won;
    }

    static void Join(SqliteConnection db, string id)
    {
        Check(Read(db, Free) == 1);
        Write(db, "INSERT INTO Ready VALUES($id)", id);
        var clock = Stopwatch.StartNew();
        while (Read(db, "SELECT COUNT(*) FROM Ready") < 2)
        {
            if (clock.Elapsed.TotalSeconds > 10)
                throw new InvalidOperationException("Missing peer");
            Thread.Sleep(10);
        }
    }

    public static void Worker(string[] args)
    {
        var dir = new DirectoryInfo(Environment.CurrentDirectory);
        if (args is not ["worker", var key, var id, var plan, var step]
            || dir.Parent?.FullName !=
                Path.TrimEndingDirectorySeparator(Path.GetTempPath())
            || !dir.Name.StartsWith("Handoff-", StringComparison.Ordinal)
            || dir.LinkTarget != null
            || !Guid.TryParseExact(key, "N", out _)
            || id is not ("A" or "B" or "R")
            || plan is not ("shared" or "private")
            || File.ReadAllText("trial.key") != key)
            throw new InvalidOperationException("Use a named lab case.");
        using var db = Open(dir.FullName);
        if (step == "pair") Join(db, id);
        var cut = step == "pair" ? Cut.None : Enum.Parse<Cut>(step);
        if (Reserve(db, id, plan == "shared")) Send(db, id, cut);
    }

    static void Send(SqliteConnection db, string id, Cut cut)
    {
        if (cut == Cut.Before) Environment.Exit(Interrupted);
        Write(db, "INSERT INTO Calls VALUES($id)", id);
        if (cut == Cut.After) Environment.Exit(Interrupted);
        Write(db, "INSERT INTO Replies VALUES($id)", id);
    }

    static Process Start(string path, string key, string id, bool shared,
        string step)
    {
        var start = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = path, UseShellExecute = false,
            ArgumentList = { typeof(Lab).Assembly.Location, "worker",
                key, id, shared ? "shared" : "private", step }
        };
        return Process.Start(start)
            ?? throw new InvalidOperationException("Worker start");
    }

    static void Wait(Process worker, int expected)
    {
        Check(worker.WaitForExit(25_000) && worker.ExitCode == expected);
    }

    sealed record Trace(int Grants, int Calls, int Replies, int Free);

    static Trace Inspect(SqliteConnection db)
    {
        Check(Read(db, """
            SELECT COUNT(*) FROM Calls
            WHERE Id NOT IN (SELECT Id FROM Grants)
            """) == 0);
        Check(Read(db, """
            SELECT COUNT(*) FROM Replies
            WHERE Id NOT IN (SELECT Id FROM Calls)
            """) == 0);
        return new(Read(db, "SELECT COUNT(*) FROM Grants"),
            Read(db, Sent), Read(db, "SELECT COUNT(*) FROM Replies"),
            Read(db, Free));
    }

    static Trace Run(bool shared, bool pair, Cut cut = Cut.None,
        bool verify = true)
    {
        var dir = Directory.CreateTempSubdirectory("Handoff-");
        string path = dir.FullName;
        try
        {
            string key = Guid.NewGuid().ToString("N");
            File.WriteAllText(Path.Combine(path, "trial.key"), key);
            using (var setup = Open(path)) Setup(setup);
            string step = pair ? "pair" : cut.ToString();
            using var a = Start(path, key, "A", shared, step);
            using var b = pair ? Start(path, key, "B", shared, step) : null;
            Wait(a, cut == Cut.None ? 0 : Interrupted);
            if (b != null) Wait(b, 0);
            using var db = Open(path);
            if (pair) Check(Read(db, "SELECT COUNT(*) FROM Ready") == 2);
            if (cut != Cut.None) Recover(db, path, key, verify);
            return Inspect(db);
        }
        finally { dir.Delete(recursive: true); }
    }

    static void Recover(SqliteConnection db, string path, string key,
        bool verify)
    {
        Check(Read(db, Free) == 0);
        Check(Read(db, "SELECT COUNT(*) FROM Replies") == 0);
        // This local log is complete once the only writer has exited.
        if (!verify || Read(db, Sent) == 0)
            Check(Write(db, "UPDATE Job SET Free=1 WHERE Free=0") == 1);
        using var retry = Start(path, key, "R", true, "None");
        Wait(retry, 0);
    }
}
