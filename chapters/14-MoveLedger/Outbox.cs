using Microsoft.Data.Sqlite;
using System.Diagnostics;

static class Outbox
{
    enum Plan { Direct, First, Split, Joined, NewId, SplitInbox, Bare }
    enum Cut { None, Gap, Pending, Delivered, Marked, Restart }
    const int Stopped = 37;

    static Outbox() => SQLitePCL.Batteries_V2.Init();

    static void Stop(Cut actual, Cut target)
    {
        if (actual == target) Environment.Exit(Stopped);
    }

    static void Book(SqliteConnection db, SqliteTransaction tx)
    {
        int changed = db.Write("""
            UPDATE Booking SET Room='Birch', V=8
            WHERE Meeting='D1' AND V=7
            """, tx);
        if (changed != 1) throw new InvalidOperationException("Version");
        db.Write("INSERT INTO Receipt VALUES ('M7','D1',8,'Birch')", tx);
    }

    static void Save(SqliteConnection db, Plan plan, Cut cut)
    {
        using var move = db.BeginTransaction();
        Book(db, move);
        if (plan is Plan.Direct or Plan.First or Plan.Split)
            move.Commit();
        if (plan is Plan.First or Plan.Direct) return;

        using var later = plan == Plan.Split ? db.BeginTransaction() : null;
        db.Write("INSERT INTO Pending VALUES ('M7:8','Birch',0)",
            later ?? move);
        Stop(cut, Cut.Pending);
        (later ?? move).Commit();
    }

    static void Work(string path, Plan plan, Cut cut)
    {
        using var db = Store.Open(path, "ledger");
        using var client = Store.Open(path, "client");
        if (cut != Cut.Restart)
        {
            if (plan == Plan.First)
            {
                Deliver(client, plan, cut, "M7:8", "Birch");
                Stop(cut, Cut.Gap);
            }
            Save(db, plan, cut);
            if (plan != Plan.First) Stop(cut, Cut.Gap);
            if (plan == Plan.Direct)
                Deliver(client, plan, cut, "M7:8", "Birch");
        }
        RelayPending(db, client, plan, cut);
    }

    static void RelayPending(SqliteConnection db,
        SqliteConnection client, Plan plan, Cut cut)
    {
        using var find = db.CreateCommand();
        find.CommandText = "SELECT Id, Room FROM Pending WHERE Sent=0";
        using var row = find.ExecuteReader();
        if (!row.Read()) return;
        string id = row.GetString(0);
        string room = row.GetString(1);
        row.Close();

        Deliver(client, plan, cut, id, room);
        Stop(cut, Cut.Delivered);
        db.Write("UPDATE Pending SET Sent=1 WHERE Id=$id", id: id);
    }

    static void Deliver(SqliteConnection client, Plan plan, Cut cut,
        string id, string room)
    {
        client.Write("INSERT INTO Attempt VALUES ($id)", id: id);
        if (plan == Plan.NewId)
            id += "/" + client.Number("SELECT count(*) FROM Attempt");

        using var tx = client.BeginTransaction();
        bool fresh = plan == Plan.Bare || client.Write("""
            INSERT INTO Inbox VALUES ($id) ON CONFLICT(Id) DO NOTHING
            """, tx, id) == 1;
        if (plan == Plan.SplitInbox) tx.Commit();
        Stop(cut, Cut.Marked);

        if (fresh)
            client.Write("INSERT INTO Reminder VALUES ($id,$room)",
                plan == Plan.SplitInbox ? null : tx, id, room);
        if (plan != Plan.SplitInbox) tx.Commit();
    }

    public static void Child(string[] args)
    {
        var dir = new DirectoryInfo(Environment.CurrentDirectory);
        string root = Path.TrimEndingDirectorySeparator(Path.GetTempPath());
        if (args is not ["child", var key, var mode, var step]
            || dir.Parent?.FullName != root
            || !dir.Name.StartsWith("MoveLedger-", StringComparison.Ordinal)
            || dir.LinkTarget != null ||
               !Guid.TryParseExact(key, "N", out _)
            || File.ReadAllText("trial.key") != key)
            throw new InvalidOperationException("Use a named comparison.");
        Work(dir.FullName, Enum.Parse<Plan>(mode), Enum.Parse<Cut>(step));
    }

    static void Launch(string path, string key, Plan plan, Cut cut)
    {
        var start = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = path, UseShellExecute = false,
            ArgumentList = { typeof(Outbox).Assembly.Location,
                "child", key, plan.ToString(), cut.ToString() }
        };
        using var child = Process.Start(start)
            ?? throw new InvalidOperationException("Child start");
        int expected = cut == Cut.Restart ? 0 : Stopped;
        if (!child.WaitForExit(20_000) || child.ExitCode != expected)
            throw new InvalidOperationException("Child exit");
    }

    static Counts Run(Plan plan, Cut cut, Counts stop, Counts end)
    {
        var dir = Directory.CreateTempSubdirectory("MoveLedger-");
        string path = dir.FullName;
        try
        {
            string key = Guid.NewGuid().ToString("N");
            File.WriteAllText(Path.Combine(path, "trial.key"), key);
            Store.Create(path);
            Launch(path, key, plan, cut);
            if (Store.Read(path) != stop)
                throw new InvalidOperationException($"Stop {plan} {cut}");
            Launch(path, key, plan, Cut.Restart);
            var result = Store.Read(path);
            if (result != end)
                throw new InvalidOperationException($"End {plan} {cut}");
            return result;
        }
        finally { dir.Delete(recursive: true); }
    }

    static readonly Counts Saved = new(8, 1, 0, 0, 0, 0, 0);
    static readonly Counts Queued = new(8, 1, 1, 0, 0, 0, 0);
    static readonly Counts Done = new(8, 1, 1, 1, 1, 1, 1);

    static void Control(Plan plan)
    {
        var dir = Directory.CreateTempSubdirectory("MoveLedger-");
        try
        {
            string path = dir.FullName;
            Store.Create(path);
            Work(path, plan, Cut.None);
            var expected = plan switch
            {
                Plan.First or Plan.Direct =>
                    Done with { Rows = 0, Ack = 0 },
                Plan.Bare => Done with { Seen = 0 },
                _ => Done
            };
            if (Store.Read(path) != expected)
                throw new InvalidOperationException($"Control {plan}");
        }
        finally { dir.Delete(recursive: true); }
    }

    public static void Publish()
    {
        Control(Plan.First);
        Control(Plan.Direct);
        Control(Plan.Joined);
        var ghost = new Counts(7, 0, 0, 0, 1, 1, 1);
        var first = Run(Plan.First, Cut.Gap, ghost, ghost);
        var direct = Run(Plan.Direct, Cut.Gap, Saved, Saved);
        var joined = Run(Plan.Joined, Cut.Gap, Queued, Done);
        Console.WriteLine("Restart | version/reminders | no stop all 8/1");
        Console.WriteLine($"Book first {direct.Pair} | send first " +
            $"{first.Pair} | outbox {joined.Pair}");
        Console.WriteLine($"Attempts {direct.Tries} {first.Tries} " +
            $"{joined.Tries} | outbox ack {joined.Ack}");
    }

    public static void Rollback()
    {
        Control(Plan.Split);
        Control(Plan.Joined);
        var empty = new Counts(7, 0, 0, 0, 0, 0, 0);
        var split = Run(Plan.Split, Cut.Pending, Saved, Saved);
        var joined = Run(Plan.Joined, Cut.Pending, empty, empty);
        Console.WriteLine("Stop before event commit | version/receipts");
        Console.WriteLine($"Split {split.V}/{split.Receipts} | " +
            $"joined {joined.V}/{joined.Receipts}");
        Console.WriteLine("Both 0 events, 0 reminders | no stop both 8/1");
    }

    public static void Relay()
    {
        Control(Plan.NewId);
        Control(Plan.Joined);
        var stop = Done with { Ack = 0 };
        var again = Done with { Tries = 2 };
        var fresh = Run(Plan.NewId, Cut.Delivered, stop,
            again with { Seen = 2, Notes = 2 });
        var same = Run(Plan.Joined, Cut.Delivered, stop, again);
        Console.WriteLine("Inbox key | attempts/reminders | no stop 1/1");
        Console.WriteLine($"Attempt {fresh.Ratio} | event {same.Ratio}");
        Console.WriteLine("Each stop 1 reminder, ack 0 | restart ack 1");
    }

    public static void Inbox()
    {
        Control(Plan.SplitInbox);
        Control(Plan.Joined);
        var stop = Queued with { Tries = 1 };
        var again = Done with { Tries = 2 };
        var split = Run(Plan.SplitInbox, Cut.Marked,
            stop with { Seen = 1 }, again with { Notes = 0 });
        var joined = Run(Plan.Joined, Cut.Marked, stop, again);
        Console.WriteLine("Stop after inbox insert | attempts/reminders");
        Console.WriteLine($"Split {split.Ratio} | joined {joined.Ratio}");
        Console.WriteLine("Both ack 1 on restart | no stop both 1/1");
    }

    public static void Duplicate()
    {
        Control(Plan.Bare);
        Control(Plan.Joined);
        var stop = Done with { Ack = 0 };
        var again = Done with { Tries = 2 };
        var bare = Run(Plan.Bare, Cut.Delivered, stop with { Seen = 0 },
            again with { Seen = 0, Notes = 2 });
        var once = Run(Plan.Joined, Cut.Delivered, stop, again);
        Console.WriteLine("Same M7:8 twice | attempts/reminders");
        Console.WriteLine($"No inbox {bare.Ratio} | inbox {once.Ratio}");
        Console.WriteLine("One booking receipt each | no stop both 1/1");
    }
}
