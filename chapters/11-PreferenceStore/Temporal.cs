using Microsoft.EntityFrameworkCore;
using static History;

internal static class Temporal
{
    private sealed class Fact
    {
        public int Id { get; set; }
        public string Owner { get; set; } = "Alex";
        public string Board { get; set; } = "Digital";
        public DateOnly From { get; set; } = June(1);
        public DateOnly Until { get; set; } = June(10);
    }

    private sealed class Archive(string name) : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder options) =>
            options.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;" +
                $"Database={name};Pooling=false;Connect Timeout=30");

        protected override void OnModelCreating(ModelBuilder model) =>
            model.Entity<Fact>().ToTable("Facts", b => b.IsTemporal());
    }

    public static void Run()
    {
        if (!OperatingSystem.IsWindows())
            throw new PlatformNotSupportedException("Requires SQL Server LocalDB.");
        using var db = new Archive($"PreferenceStudy_{Guid.NewGuid():N}");
        Check(db.Database.EnsureCreated());
        try
        {
            Compare(db);
        }
        finally
        {
            Check(db.Database.EnsureDeleted());
        }
        Console.WriteLine("LocalDB study database removed.");
    }

    private static void Compare(Archive db)
    {
        var rows = db.Set<Fact>();
        var fact = new Fact();
        rows.Add(fact);
        Check(db.SaveChanges() == 1);
        DateTime first = Stamp();
        WaitForClock(db, first);
        fact.Until = June(4);
        Check(db.SaveChanges() == 1);
        DateTime second = Stamp();
        Check(first < second && rows.TemporalAll().Count() == 2);

        Console.WriteLine("June   snapshot   latest   as of   as of + day");
        Test(3, "R1", first, "Digital", "Digital");
        Test(4, "R1", first, "none", "Digital");
        Test(4, "R2", second, "none", "none");

        DateTime Stamp() => DateTime.SpecifyKind(
            rows.Select(r => EF.Property<DateTime>(r, "PeriodStart")).Single(),
            DateTimeKind.Utc);

        void Test(int d, string id, DateTime at, string a, string b)
        {
            var day = June(d);
            var current = rows.AsNoTracking().Where(r => r.Owner == "Alex");
            var past = rows.TemporalAsOf(at).Where(r => r.Owner == "Alex");
            string latest = Read(current), eligible = Read(past);
            string stored = past.Select(r => r.Board).Single();
            Check(past.Select(r => r.Until).Single() == June(id == "R1" ? 10 : 4));
            Check(latest == a && stored == "Digital" && eligible == b);
            Console.WriteLine($"{d,-7}{id,-11}{latest,-9}{stored,-8}{eligible}");

            string Read(IQueryable<Fact> query) =>
                query.Where(r => r.From <= day && day < r.Until)
                    .Select(r => r.Board).SingleOrDefault() ?? "none";
        }
    }

    private static void WaitForClock(Archive db, DateTime first)
    {
        // Separate the two database transactions even on a coarse clock.
        for (int i = 0; i < 50; i++)
        {
            DateTime now = db.Database.SqlQueryRaw<DateTime>(
                "SELECT SYSUTCDATETIME() AS [Value]").Single();
            if (now > first.AddMilliseconds(10)) return;
            Thread.Sleep(10);
        }
        throw new TimeoutException("SQL clock did not advance.");
    }
}
