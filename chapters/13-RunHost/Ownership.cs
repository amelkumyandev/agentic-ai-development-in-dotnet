static class Ownership
{
    static void Require(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Run check failed.");
    }

    static async Task<(bool Same, int Next)> Across(bool shared, bool overlap)
    {
        var services = new ServiceCollection();
        if (shared) services.AddSingleton<Run>();
        else services.AddScoped<Run>();
        using var provider = services.BuildServiceProvider();
        using var a = provider.CreateScope();
        using var b = provider.CreateScope();
        var first = a.ServiceProvider.GetRequiredService<Run>();
        first.Sequence++;
        await Task.Yield();
        var next = (overlap ? b : a).ServiceProvider.GetRequiredService<Run>();
        return (next.Id == first.Id, ++next.Sequence);
    }

    public static async Task Scope()
    {
        var global = await Across(true, true);
        var local = await Across(false, true);
        Require(global == (true, 2) && local == (false, 1));
        foreach (bool shared in new[] { false, true })
            Require(await Across(shared, false) == (true, 2));
        Console.WriteLine($"B | singleton {global.Next} | scoped {local.Next}");
        Console.WriteLine($"Same ID as A | {global.Same} / {local.Same}");
        Console.WriteLine("Within A after await | same ID, event 2 in both");
    }

    static string Judge(string[] lines, bool terminal)
    {
        if (lines.Length == 0) return "Unknown";
        if (!terminal) return lines[^1] == "Failed" ? "Failed" : "Done";
        return lines switch
        {
            ["Reading", "Found Birch", "Read complete"] => "Done",
            [.., "Failed"] => "Failed",
            _ => "Unknown"
        };
    }

    public static Task Stream()
    {
        string[] ok = ["Reading", "Found Birch", "Read complete"];
        foreach (var steps in new string[][] { ok[..1], ok[..2], ok,
            ["Reading", "Failed"] })
        {
            string early = Judge(steps, false), checkedEnd = Judge(steps, true);
            bool failed = steps[^1] == "Failed";
            Require(early == (failed ? "Failed" : "Done"));
            Require(checkedEnd == (failed ? "Failed" :
                steps.Length == 3 ? "Done" : "Unknown"));
            Console.WriteLine($"{steps[^1]} | any {early} | end {checkedEnd}");
        }
        Require(Judge([], false) == Judge([], true));
        Require(Judge(["Found Birch", "Read complete"], true) == "Unknown");
        return Task.CompletedTask;
    }

    static async Task<int> Read(bool forward, bool disconnect)
    {
        using var caller = new CancellationTokenSource();
        var gate = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        int reads = 0;
        async Task Tool(CancellationToken token)
        {
            await gate.Task;
            token.ThrowIfCancellationRequested();
            reads++;
        }
        Task running = Tool(forward ? caller.Token : CancellationToken.None);
        if (disconnect) caller.Cancel();
        gate.SetResult(true);
        try { await running; }
        catch (OperationCanceledException) when (caller.IsCancellationRequested) { }
        return reads;
    }

    public static async Task Abort()
    {
        foreach (bool close in new[] { true, false })
        {
            int omit = await Read(false, close), pass = await Read(true, close);
            Require(omit == 1 && pass == (close ? 0 : 1));
            Console.WriteLine($"Closed {close} | no token {omit} | passed {pass}");
        }
    }

    static bool Retry(bool protect, bool fail)
    {
        using var gate = new SemaphoreSlim(1, 1);
        Require(gate.Wait(0));
        try
        {
            if (fail) throw new IOException("Scripted directory failure");
            if (!protect) gate.Release();
        }
        catch (IOException) { /* Continue to the recovery probe. */ }
        finally { if (protect) gate.Release(); }
        if (!gate.Wait(0)) return false;
        gate.Release();
        return true;
    }

    public static Task Cleanup()
    {
        foreach (bool fault in new[] { true, false })
        {
            bool plain = Retry(false, fault), guarded = Retry(true, fault);
            Require(plain == !fault && guarded);
            Console.WriteLine($"Fault {fault} | tail {plain} | finally {guarded}");
        }
        return Task.CompletedTask;
    }

    sealed class DirectoryReader : IDisposable
    {
        public bool Closed { get; private set; }
        public void Dispose() => Closed = true;
        public string Read(string room) => Closed ? "Disposed" : room;
    }

    static async Task<string> HandOff(bool ownScope, bool delayed)
    {
        using var host = new ServiceCollection()
            .AddScoped(_ => new DirectoryReader()).BuildServiceProvider();
        using var request = host.CreateScope();
        var borrowed = request.ServiceProvider
            .GetRequiredService<DirectoryReader>();
        const string room = "Birch";
        if (delayed) request.Dispose();
        await Task.Yield();
        if (!ownScope) return borrowed.Read(room);
        using var job = host.CreateScope();
        var fresh = job.ServiceProvider.GetRequiredService<DirectoryReader>();
        return fresh.Read(room);
    }

    public static async Task Worker()
    {
        foreach (bool late in new[] { true, false })
        {
            var a = await HandOff(false, late);
            var b = await HandOff(true, late);
            Require(a == (late ? "Disposed" : "Birch") && b == "Birch");
            Console.WriteLine($"Late {late} | borrowed {a} | own scope {b}");
        }
    }

    static bool SeesLimit(bool overlap, int slots)
    {
        using var gate = new SemaphoreSlim(slots, slots);
        Require(gate.Wait(0));
        if (!overlap) gate.Release();
        bool refused = !gate.Wait(0);
        if (!refused) gate.Release();
        if (overlap) gate.Release();
        Require(gate.CurrentCount == slots);
        return refused;
    }

    public static Task Capacity()
    {
        foreach (int slots in new[] { 1, 2 })
        {
            bool after = SeesLimit(false, slots);
            bool during = SeesLimit(true, slots);
            Require(!after && during == (slots == 1));
            Console.WriteLine($"Slots {slots} | refused after {after} | during {during}");
        }
        return Task.CompletedTask;
    }

    static string Describe(bool caller, bool clock, bool keepBoth)
    {
        if (keepBoth && caller && clock) return "Both";
        if (caller) return "Caller";
        return clock ? "Deadline" : "Neither";
    }

    public static Task Signals()
    {
        foreach (var (caller, clock, expected) in new[]
        {
            (true, true, "Both"), (false, true, "Deadline"),
            (true, false, "Caller"), (false, false, "Neither")
        })
        {
            string first = Describe(caller, clock, false);
            string flags = Describe(caller, clock, true);
            Require(flags == expected && first == (caller ? "Caller" : expected));
            Console.WriteLine($"{caller}/{clock} | first {first} | flags {flags}");
        }
        return Task.CompletedTask;
    }

    static string Admit(bool early, bool overlap)
    {
        string accepted = "";
        var active = new Dictionary<char, string>();
        void Try(string id)
        {
            if (active.TryAdd(id[0], id)) accepted += id;
        }

        Try("A1");
        Try("B1");
        Try("A2");
        if (early) active.Remove('A');
        if (overlap) Try("A3");
        if (active.GetValueOrDefault('A') == "A1") active.Remove('A');
        Try("A4");
        return accepted;
    }

    public static Task Round()
    {
        var early = Admit(true, true);
        var joined = Admit(false, true);
        Require(early == "A1B1A3" && joined == "A1B1A4");
        Require(Admit(true, false) == joined && Admit(false, false) == joined);
        string answer = joined.Contains("A3", StringComparison.Ordinal) ? "A" : "B";
        Console.WriteLine($"A3 | release on close {early} | on completion {joined}");
        Console.WriteLine($"Round 13 | {answer} {joined.Length / 2}");
        Console.WriteLine("Without A3 | both A1B1A4");
        return Task.CompletedTask;
    }
}
