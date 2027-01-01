using System.Threading.RateLimiting;

internal static class Fairness
{
    static ConcurrencyLimiter Pool(int slots, int queue) => new(new()
    {
        PermitLimit = slots,
        QueueLimit = queue,
        QueueProcessingOrder = QueueProcessingOrder.OldestFirst
    });

    static string Admit(bool split, string arrivals)
    {
        using var a = Pool(split ? 1 : 2, 0);
        using var b = split ? Pool(1, 0) : null;
        var leases = new List<RateLimitLease>();
        string done = "", refused = "";
        foreach (char id in arrivals)
        {
            var pool = id == 'B' && b != null ? b : a;
            var lease = pool.AttemptAcquire();
            leases.Add(lease);
            if (lease.IsAcquired) done += id;
            else refused += id;
        }
        foreach (var lease in leases)
            lease.Dispose();
        CheckFree(a, b);
        return done + "/" + refused;
    }

    static void CheckFree(ConcurrencyLimiter a, ConcurrencyLimiter? b)
    {
        var first = a.GetStatistics()!;
        var other = b?.GetStatistics();
        if (first.CurrentAvailablePermits +
            (other?.CurrentAvailablePermits ?? 0) != 2 ||
            first.CurrentQueuedCount + (other?.CurrentQueuedCount ?? 0)
            != 0)
            throw new InvalidOperationException("Pool accounting");
    }

    public static Task Tenants()
    {
        string shared = Admit(false, "AAB");
        string split = Admit(true, "AAB");
        if (shared != "AA/B" || split != "AB/A" ||
            Admit(false, "AB") != "AB/" || Admit(true, "AB") != "AB/" ||
            Admit(false, "AA") != "AA/" || Admit(true, "AA") != "A/A")
            throw new InvalidOperationException("Admission");
        Console.WriteLine($"AAB | shared {shared} | split {split}");
        Console.WriteLine("Admitted/refused | AB both AB/ | AA AA/ vs A/A");
        return Task.CompletedTask;
    }

    static async Task<string> Waits(bool split, string arrivals)
    {
        using var a = Pool(split ? 1 : 2, split ? 1 : 2);
        using var b = split ? Pool(1, 1) : null;
        var first = a.AttemptAcquire();
        var second = (b ?? a).AttemptAcquire();
        if (!first.IsAcquired || !second.IsAcquired)
            throw new InvalidOperationException("Initial A and B");
        var pending = new List<(char Id, Task<RateLimitLease> Call)>();
        foreach (char id in arrivals)
        {
            var pool = id == 'A' ? a : (b ?? a);
            pending.Add((id, pool.AcquireAsync().AsTask()));
        }

        // All arrived at tick 0. The first pair finishes at tick 3.
        int queued = pending.Count(p => !p.Call.IsCompleted);
        int waitTicks = 3 * queued;
        first.Dispose();
        second.Dispose();
        string done = "", refused = "";
        foreach (var (id, call) in pending)
        {
            using var lease = await call;
            if (lease.IsAcquired) done += id;
            else refused += id;
        }
        CheckFree(a, b);
        if (done.Length != queued)
            throw new InvalidOperationException("Queue");
        return $"{done}/{refused} {waitTicks}";
    }

    public static async Task Queue()
    {
        string shared = await Waits(false, "AAB");
        string split = await Waits(true, "AAB");
        if (shared != "AA/B 6" || split != "AB/A 6" ||
            await Waits(false, "AB") != "AB/ 6" ||
            await Waits(true, "AB") != "AB/ 6")
            throw new InvalidOperationException("Queue order");
        Console.WriteLine($"Queued | shared {shared} | split {split}");
        Console.WriteLine("Waited/refused and total ticks | AB both wait 3 each");
    }

    static bool Overlap(bool early, bool cleaning)
    {
        using var pool = Pool(1, 0);
        using var stop = new CancellationTokenSource();
        var owner = pool.AttemptAcquire();
        if (!owner.IsAcquired)
            throw new InvalidOperationException("Owner");
        stop.Cancel();
        if ((early && stop.IsCancellationRequested) || !cleaning)
            owner.Dispose();
        var next = pool.AttemptAcquire();
        if (!early && cleaning)
            owner.Dispose();
        bool admitted = next.IsAcquired;
        next.Dispose();
        using var probe = pool.AttemptAcquire();
        if (!probe.IsAcquired)
            throw new InvalidOperationException("Leaked permit");
        return admitted;
    }

    public static Task Cancellation()
    {
        bool early = Overlap(true, true);
        bool held = Overlap(false, true);
        if (!early || held || !Overlap(true, false) ||
            !Overlap(false, false))
            throw new InvalidOperationException("Cancellation");
        Console.WriteLine($"During cleanup | early {early} | held {held}");
        Console.WriteLine("After cleanup | both admit | probe succeeds");
        return Task.CompletedTask;
    }
}
