using System.Data.Common;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

internal static class Store
{
    private sealed class Meeting
    {
        public int Id { get; set; } = 1;
        public string Room { get; set; } = "Cedar";
        public int Version { get; set; } = 6;
        public bool CanEdit { get; set; } = true;
    }

    private sealed class Desk(SqliteConnection db) : DbContext
    {
        public DbSet<Meeting> Meetings => Set<Meeting>();
        protected override void OnConfiguring(DbContextOptionsBuilder options) =>
            options.UseSqlite(db);

        protected override void OnModelCreating(ModelBuilder model) =>
            model.Entity<Meeting>().Property(m => m.Version).IsConcurrencyToken();
    }

    // The first organizer reviewed Cedar v6 and authorized only this move.
    private sealed record Approval(int Id, int Version, string Room);
    private static readonly Approval Yes = new(1, 6, "Birch");

    private static void Intervene(SqliteConnection db, string change)
    {
        if (change == "none") return;
        using var other = new Desk(db);
        var meeting = other.Meetings.Single();
        switch (change)
        {
            case "edit": meeting.Room = "Oak"; break;
            case "revoke": meeting.CanEdit = false; break;
            case "delete": other.Remove(meeting); break;
            default: throw new ArgumentOutOfRangeException(nameof(change));
        }
        meeting.Version++;
        Check(other.SaveChanges() == 1);
    }

    private static string Direct(Desk desk, bool compareVersion)
    {
        var target = desk.Meetings.Where(m => m.Id == Yes.Id);
        if (compareVersion)
            target = target.Where(m => m.Version == Yes.Version);

        int rows = target.ExecuteUpdate(set => set
            .SetProperty(m => m.Room, Yes.Room)
            .SetProperty(m => m.Version, m => m.Version + 1));
        Check(rows is 0 or 1);
        return rows == 1 ? "Saved" : "Zero";
    }

    private static void Save(Desk desk, Meeting meeting)
    {
        meeting.Room = Yes.Room;
        meeting.Version++;
        Check(desk.SaveChanges() == 1);
    }

    private static string Tracked(Desk desk, Meeting meeting, string policy)
    {
        try
        {
            Save(desk, meeting);
            return "Saved";
        }
        catch (DbUpdateConcurrencyException ex) when (ex.Entries.Count == 1)
        {
            Check(ex.Entries[0].Entity == meeting);
            if (policy == "catch") return "Conflict";
        }

        // Reload only after the conflict. The tracked object holds our failed edit.
        desk.Entry(meeting).Reload();
        if (desk.Entry(meeting).State == EntityState.Detached) return "Gone";
        if (!meeting.CanEdit) return "Denied";
        if (policy == "review") return "Review";

        Check(policy == "retry");
        // Deliberately wrong. No one approved moving Oak v7 to Birch.
        Save(desk, meeting);
        return "Retried";
    }

    private static string Trial(string change, string policy)
    {
        using var db = new SqliteConnection("Data Source=:memory:");
        db.Open();
        using var actor = new Desk(db);
        actor.Database.EnsureCreated();
        actor.Add(new Meeting());
        Check(actor.SaveChanges() == 1);
        actor.ChangeTracker.Clear();

        var row = actor.Meetings.Single(m => m.Id == Yes.Id);
        Check(row.CanEdit && row.Version == Yes.Version && row.Room == "Cedar");
        Intervene(db, change);
        string reply = policy switch
        {
            "key" => Direct(actor, false),
            "compare" => Direct(actor, true),
            _ => Tracked(actor, row, policy)
        };

        using var reader = new Desk(db);
        var stored = reader.Meetings.AsNoTracking().SingleOrDefault();
        if (stored is not null) Check(stored.CanEdit == (change != "revoke"));
        string state = stored is null ? "Missing" : $"{stored.Room}{stored.Version}";
        return $"{reply}/{state}";
    }

    private static void Pair(string change, string first, string second,
        string expectedLeft, string expectedRight)
    {
        string left = Trial(change, first), right = Trial(change, second);
        if (left != expectedLeft || right != expectedRight)
            throw new InvalidOperationException($"{change} {left} {right}");
        Console.WriteLine($"{change,-11} {left,-20} {right}");
    }

    public static void Run(string mode)
    {
        switch (mode)
        {
            case "race":
                Console.WriteLine("Before save key only             key + version");
                Pair("none", "key", "compare", "Saved/Birch7", "Saved/Birch7");
                Pair("edit", "key", "compare", "Saved/Birch8", "Zero/Oak7");
                Pair("delete", "key", "compare", "Zero/Missing", "Zero/Missing");
                break;
            case "token":
                Console.WriteLine("Before save ExecuteUpdate        tracked token");
                Pair("none", "compare", "catch", "Saved/Birch7", "Saved/Birch7");
                Pair("edit", "compare", "catch", "Zero/Oak7", "Conflict/Oak7");
                Pair("revoke", "compare", "catch", "Zero/Cedar7", "Conflict/Cedar7");
                Pair("delete", "compare", "catch", "Zero/Missing", "Conflict/Missing");
                break;
            case "conflict":
                Console.WriteLine("Before save catch only           reload and inspect");
                Pair("none", "catch", "review", "Saved/Birch7", "Saved/Birch7");
                Pair("edit", "catch", "review", "Conflict/Oak7", "Review/Oak7");
                Pair("revoke", "catch", "review", "Conflict/Cedar7", "Denied/Cedar7");
                Pair("delete", "catch", "review", "Conflict/Missing", "Gone/Missing");
                break;
            case "recovery":
                Console.WriteLine("Before save silent retry         renew approval");
                Pair("none", "retry", "review", "Saved/Birch7", "Saved/Birch7");
                Pair("edit", "retry", "review", "Retried/Birch8", "Review/Oak7");
                Pair("revoke", "retry", "review", "Denied/Cedar7", "Denied/Cedar7");
                Pair("delete", "retry", "review", "Gone/Missing", "Gone/Missing");
                break;
            case "sql": LocalDb(); break;
            default: throw new ArgumentOutOfRangeException(nameof(mode));
        }
        if (mode != "sql")
            Console.WriteLine("Reply/stored room and version. Zero = 0 rows updated.");
    }

    private sealed class Slot
    {
        public int Id { get; set; }
        public string Room { get; set; } = "";
        public byte[] Stamp { get; set; } = [];
    }

    private sealed class Capture : DbCommandInterceptor
    {
        public string? Predicate { get; private set; }
        public byte[]? Original { get; private set; }

        public override InterceptionResult<DbDataReader> ReaderExecuting(
            DbCommand command, CommandEventData data,
            InterceptionResult<DbDataReader> result)
        {
            string sql = command.CommandText;
            if (!sql.Contains("UPDATE [#ApprovalDesk]")) return result;
            int start = sql.IndexOf("WHERE ", StringComparison.Ordinal);
            Predicate = sql[start..].Trim();
            Original = command.Parameters.Cast<DbParameter>()
                .Select(p => p.Value).OfType<byte[]>().Single();
            return result;
        }
    }

    private sealed class ServerDesk(SqlConnection db) : DbContext
    {
        public Capture Log { get; } = new();
        protected override void OnConfiguring(DbContextOptionsBuilder options) =>
            options.UseSqlServer(db).AddInterceptors(Log);

        protected override void OnModelCreating(ModelBuilder model)
        {
            var slot = model.Entity<Slot>().ToTable("#ApprovalDesk");
            slot.Property(m => m.Stamp).IsRowVersion();
        }
    }

    private static (string Outcome, string? Predicate) SqlTrial(bool intervene, bool guard)
    {
        using var db = new SqlConnection(
            @"Server=(localdb)\MSSQLLocalDB;Database=tempdb;Integrated Security=true;" +
            "Pooling=false;Connect Timeout=60");
        db.Open();
        using var actor = new ServerDesk(db);
        actor.Database.ExecuteSqlRaw("""
            CREATE TABLE #ApprovalDesk
              (Id int PRIMARY KEY, Room nvarchar(32) NOT NULL, Stamp rowversion);
            INSERT #ApprovalDesk (Id, Room) VALUES (1, N'Cedar');
            """);

        var slot = actor.Set<Slot>().Single();
        byte[] approved = slot.Stamp;
        Check(slot.Room == "Cedar" && approved.Length == 8);
        using var other = new ServerDesk(db);
        if (intervene)
            Check(other.Set<Slot>().ExecuteUpdate(s =>
                s.SetProperty(m => m.Room, "Oak")) == 1);

        byte[] before = other.Set<Slot>().AsNoTracking().Single().Stamp;
        bool changed = !approved.SequenceEqual(before);
        Check(changed == intervene);
        string reply;
        if (!guard)
        {
            int rows = actor.Set<Slot>().Where(m => m.Id == slot.Id)
                .ExecuteUpdate(s => s.SetProperty(m => m.Room, "Birch"));
            Check(rows == 1);
            reply = "Saved";
        }
        else
        {
            slot.Room = "Birch";
            try
            {
                Check(actor.SaveChanges() == 1);
                reply = "Saved";
            }
            catch (DbUpdateConcurrencyException ex) when (ex.Entries.Count == 1)
            {
                Check(ex.Entries[0].Entity == slot);
                reply = "Conflict";
            }
            Check(approved.SequenceEqual(actor.Log.Original!));
            Check(actor.Log.Predicate == "WHERE [Id] = @p1 AND [Stamp] = @p2;");
        }

        var stored = other.Set<Slot>().AsNoTracking().Single();
        Check(stored.Stamp.SequenceEqual(before) == (reply == "Conflict"));
        if (guard && reply == "Saved") Check(stored.Stamp.SequenceEqual(slot.Stamp));
        return ($"{reply}/{stored.Room}", actor.Log.Predicate);
    }

    private static void LocalDb()
    {
        Console.WriteLine("LocalDB     key only         tracked rowversion");
        foreach (bool changed in new[] { false, true })
        {
            var (first, _) = SqlTrial(changed, false);
            var (second, predicate) = SqlTrial(changed, true);
            Check(first == "Saved/Birch");
            Check(second == (changed ? "Conflict/Oak" : "Saved/Birch"));
            string stamp = changed ? "changed" : "same";
            Console.WriteLine($"{stamp,-11} {first,-16} {second}");
            if (changed) Console.WriteLine(predicate);
        }
        Console.WriteLine("Stamp before save. Each result is reply/stored room.");
    }

    private static void Check(bool passed)
    {
        if (!passed) throw new InvalidOperationException("Unexpected meeting state.");
    }
}
