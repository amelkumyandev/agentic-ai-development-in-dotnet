internal static class Scale
{
    // Two gates stand in for two independent host instances.
    static int Peak(bool shared, bool overlap)
    {
        using var a = new SemaphoreSlim(1, 1);
        using var b = new SemaphoreSlim(1, 1);
        var next = shared ? a : b;
        a.Wait();
        if (!overlap) a.Release();
        int active = overlap ? 1 : 0;
        if (next.Wait(0))
        {
            active++;
            next.Release();
        }
        if (overlap) a.Release();
        if (a.CurrentCount != 1 || b.CurrentCount != 1)
            throw new InvalidOperationException("Lost permit");
        return active;
    }

    public static Task Quota()
    {
        int local = Peak(false, true);
        int shared = Peak(true, true);
        if (Peak(false, false) != 1 || Peak(true, false) != 1
            || local != 2 || shared != 1)
            throw new InvalidOperationException("Wrong overlap");

        Console.WriteLine(
            $"quota | local peak {local} | shared peak {shared}");
        Console.WriteLine("Sequential | peak 1 in both");
        Console.WriteLine("Overlap    | provider allows 1 active call");
        return Task.CompletedTask;
    }

    // A arrives once per turn. B arrives just after the first A.
    static (string Done, string Pending) Serve(bool fifo, bool hasB)
    {
        var waiting = new List<char>();
        string done = "";
        for (int turn = 1; turn <= 4; turn++)
        {
            waiting.Add('A');
            if (hasB && turn == 1) waiting.Add('B');
            int pick = fifo ? 0 : waiting.IndexOf('A');
            done += waiting[pick];
            waiting.RemoveAt(pick);
        }
        return (done, new string(waiting.ToArray()));
    }

    public static Task Starvation()
    {
        var priority = Serve(false, true);
        var ordered = Serve(true, true);
        if (Serve(false, false) != ("AAAA", "")
            || Serve(true, false) != ("AAAA", "")
            || priority != ("AAAA", "B") || ordered != ("ABAA", "A"))
            throw new InvalidOperationException("Wrong waiting tenant");

        Console.WriteLine($"starvation | priority {priority.Done}" +
            $" | FIFO {ordered.Done}");
        Console.WriteLine("A alone    | both AAAA, nobody waiting");
        Console.WriteLine($"A priority | left {priority.Pending}");
        Console.WriteLine($"In order   | left {ordered.Pending}");
        return Task.CompletedTask;
    }
}
