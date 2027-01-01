using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;
using static Comparison;

internal sealed record Preference(string Owner, string Board, DateTimeOffset Until);

internal sealed class Preferences(string folder)
{
    public string PathFor(string account) => Path.Combine(folder, account switch
    {
        "Alex" => "alex.json",
        "Sam" => "sam.json",
        _ => throw new ArgumentException("Unknown account.")
    });

    public void Save(string who, string board, DateTimeOffset until, bool consent)
    {
        if (!consent) return;
        var row = new Preference(who, board, until);
        File.WriteAllText(PathFor(who), JsonSerializer.Serialize(row));
    }

    public Preference? Read(string who)
    {
        var path = PathFor(who);
        if (!File.Exists(path)) return null;
        var data = File.ReadAllBytes(path);
        return JsonSerializer.Deserialize<Preference>(data);
    }

    public string? Load(string who, DateTimeOffset at)
    {
        var row = Read(who);
        return row?.Owner == who && at < row.Until ? row.Board : null;
    }

    public void Delete(string who) => File.Delete(PathFor(who));
}

internal static class Sessions
{
    private static readonly DateTimeOffset Now =
        new(2026, 6, 4, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset End = Now.AddDays(1);

    public static void Run(string mode)
    {
        if (mode == "round") { Round(); return; }
        var work = Directory.CreateTempSubdirectory("PreferenceStore-");
        try
        {
            var store = new Preferences(work.FullName);
            store.Save("Alex", "Digital", End, true);
            store.Save("Sam", "Whiteboard", End.AddDays(1), true);
            store.Save("Alex", "Chalk", End, false);
            Check(store.Load("Alex", Now) == "Digital");
            switch (mode)
            {
                case "restart": Restart(work.FullName, store); break;
                case "isolate": Isolate(store); break;
                case "expiry": Expiry(store); break;
                case "exercise": Exercise(store); break;
                case "payload": Payload(store); break;
                default: throw new ArgumentException(mode);
            }
        }
        finally { work.Delete(recursive: true); }
    }

    private static readonly Dictionary<string, string> Memory = [];

    private static void Restart(string folder, Preferences store)
    {
        Memory["Alex"] = "Digital";
        var disk = store.Load("Alex", Now);
        Check(Memory["Alex"] == disk);
        Console.WriteLine("Reader    memory    file");
        Console.WriteLine($"Parent    {Memory["Alex"],-10}{disk}");
        var start = new ProcessStartInfo("dotnet") { UseShellExecute = false };
        start.ArgumentList.Add(typeof(Sessions).Assembly.Location);
        start.ArgumentList.Add("--resume");
        start.ArgumentList.Add(folder);
        using var child = Process.Start(start) ?? throw new InvalidOperationException();
        if (!child.WaitForExit(15000))
        {
            child.Kill();
            throw new TimeoutException("Reader did not exit.");
        }
        Check(child.ExitCode == 0);
    }

    public static void Resume(string folder)
    {
        var store = new Preferences(folder);
        string local = Memory.GetValueOrDefault("Alex", "none");
        var alex = store.Load("Alex", Now);
        var sam = store.Load("Sam", Now);
        Check(local == "none" && alex == "Digital" && sam == "Whiteboard");
        Check(store.Load("Alex", End) is null);
        Console.WriteLine($"Child     {local,-10}{alex}");
        Console.WriteLine($"Sam {sam} | Alex at expiry none");
    }

    private static void Isolate(Preferences store)
    {
        string path = store.PathFor("Alex");
        byte[] original = File.ReadAllBytes(path);
        Console.WriteLine("Source     file only    checked");
        Test("Alex", "Digital", "Digital");
        try
        {
            File.Copy(store.PathFor("Sam"), path, overwrite: true);
            Test("Sam", "Whiteboard", null);
        }
        finally { File.WriteAllBytes(path, original); }
        Test("Restored", "Digital", "Digital");

        void Test(string source, string first, string? second)
        {
            var blind = store.Read("Alex")?.Board;
            var safe = store.Load("Alex", Now);
            Check(blind == first && safe == second);
            Console.WriteLine($"{source,-11}{blind,-13}{safe ?? "none"}");
        }
    }

    private static void Expiry(Preferences store)
    {
        var bytes = File.ReadAllBytes(store.PathFor("Alex"));
        Console.WriteLine("Time          file only    checked");
        Test("One tick left", End.AddTicks(-1), "Digital");
        Test("At end", End, null);
        Test("Same instant", End.ToOffset(TimeSpan.FromHours(4)), null);
        Test("One tick late", End.AddTicks(1), null);

        void Test(string when, DateTimeOffset time, string? expected)
        {
            var blind = store.Read("Alex")?.Board;
            var safe = store.Load("Alex", time);
            Check(blind == "Digital" && safe == expected);
            Check(bytes.SequenceEqual(File.ReadAllBytes(store.PathFor("Alex"))));
            Console.WriteLine($"{when,-14}{blind,-13}{safe ?? "none"}");
        }
    }

    private static void Exercise(Preferences store)
    {
        Console.WriteLine("Step      cached     invalidate    Sam");
        var cached = new Dictionary<string, string?>();
        var evicted = new Dictionary<string, string?>();
        Test("Before", "Digital");
        store.Save("Alex", "Paper", End, true);
        evicted.Remove("Alex");
        Test("Edit", "Paper");
        store.Delete("Alex");
        evicted.Remove("Alex");
        Test("Delete", null);

        string? Get(Dictionary<string, string?> cache, string who)
        {
            if (cache.TryGetValue(who, out var hit)) return hit;
            return cache[who] = store.Load(who, Now);
        }

        void Test(string step, string? expected)
        {
            var stale = Get(cached, "Alex");
            var current = Get(evicted, "Alex");
            var sam = Get(evicted, "Sam");
            Check(stale == "Digital" && current == expected);
            Check(sam == "Whiteboard" && store.Load("Sam", Now) == sam);
            Console.WriteLine($"{step,-10}{stale,-11}{current ?? "none",-14}{sam}");
        }
    }

    private sealed record Input(string? Board);

    private static void Payload(Preferences store)
    {
        var options = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };
        string Send(string? board) => JsonSerializer.Serialize(new Input(board), options);
        Console.WriteLine("Step      reuse                  reload");
        var saved = store.Load("Alex", Now);
        Test("Current", Now, "Digital");
        Test("Expiry", End, null);
        store.Delete("Alex");
        Test("Deleted", Now, null);

        void Test(string name, DateTimeOffset time, string? expected)
        {
            string old = Send(saved);
            string fresh = Send(store.Load("Alex", time));
            Check(old == """{"Board":"Digital"}""");
            Check(fresh == (expected is null ? "{}" : old));
            Console.WriteLine($"{name,-10}{old,-23}{fresh}");
        }
    }

    private static void Round()
    {
        (int From, int Until, int Recorded)[] log = [(2, 9, 4), (2, 6, 8)];
        foreach (int asOf in new[] { 7, 8 })
        {
            var row = log.Last(r => r.Recorded <= asOf);
            var days = Enumerable.Range(1, 9)
                .Where(d => row.From <= d && d < row.Until).ToArray();
            bool valid = days.Contains(7);
            Check(valid == (asOf == 7) && days.Length == (asOf == 7 ? 7 : 4));
            Console.WriteLine($"Known {asOf}   day 7 {valid,-6}" +
                $"count {days.Length}   days {string.Join(",", days)}");
        }
    }
}
