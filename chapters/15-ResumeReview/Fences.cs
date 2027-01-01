static class Fences
{
    // Serialized calls. Each target holds its own registered owner.
    sealed class Target(bool enforce)
    {
        int owner;
        public List<string> Applied { get; } = [];

        public void Register(int fence)
        {
            if (fence <= owner)
                throw new InvalidOperationException("Old registration.");
            owner = fence;
        }

        public void Write(int fence, string value)
        {
            if (!enforce || fence == owner)
                Applied.Add(value);
        }
    }

    static (string State, int Copies) Run(bool state, bool service,
        bool replace = true)
    {
        var store = new Target(state);
        var booking = new Target(service);
        const string move = "M7 D1 Cedar v7 to Birch v8";
        int tick = 0, expires = 0, issued = 0;
        int Acquire()
        {
            if (tick < expires)
                throw new InvalidOperationException("Still leased.");
            expires = tick + 1;
            int fence = ++issued;
            store.Register(fence);
            booking.Register(fence);
            return fence;
        }

        var resume = new TaskCompletionSource(
            TaskCreationOptions.RunContinuationsAsynchronously);
        async Task WorkerA(int a)
        {
            if (tick >= expires || a != issued)
                throw new InvalidOperationException("No lease.");
            await resume.Task.ConfigureAwait(false);
            store.Write(a, "Pending");
            booking.Write(a, move);
        }

        Task paused = WorkerA(Acquire());
        if (paused.IsCompleted || store.Applied.Count != 0 ||
            booking.Applied.Count != 0)
            throw new InvalidOperationException("A must be paused.");
        if (replace)
        {
            tick = expires;
            int b = Acquire();
            booking.Write(b, move);
            store.Write(b, "Complete");
            if (b != 2 || !store.Applied.SequenceEqual(["Complete"])
                || !booking.Applied.SequenceEqual([move]))
                throw new InvalidOperationException("B did not finish.");
        }
        resume.SetResult();
        paused.GetAwaiter().GetResult();
        if (booking.Applied.Any(value => value != move))
            throw new InvalidOperationException("Wrong booking.");
        return (store.Applied.Last(), booking.Applied.Count);
    }

    public static void Lease()
    {
        var worker = Run(false, false);
        var both = Run(true, true);
        if (worker != ("Pending", 2) || both != ("Complete", 1)
            || Run(false, false, false) != ("Pending", 1)
            || Run(true, true, false) != ("Pending", 1))
            throw new InvalidOperationException("Lease handoff.");
        Console.WriteLine("A checks 1 | B registers 2 and finishes | A resumes");
        Console.WriteLine($"lease | local {worker} | both {both}");
        Console.WriteLine("Pair | last checkpoint, M7 bookings");
        Console.WriteLine("A alone | both Pending and one booking");
    }

    public static void Targets()
    {
        var neither = Run(false, false);
        var state = Run(true, false);
        var service = Run(false, true);
        var both = Run(true, true);
        if (neither != ("Pending", 2) || state != ("Complete", 2)
            || service != ("Pending", 1) || both != ("Complete", 1))
            throw new InvalidOperationException("Unprotected target.");
        Console.WriteLine("Fence checks | last checkpoint, M7 bookings");
        Console.WriteLine($"targets | neither {neither} | both {both}");
        Console.WriteLine($"State only   | {state}");
        Console.WriteLine($"Service only | {service}");
    }

    static string Accept(bool strict, params int[] arrivals)
    {
        int high = 0;
        string accepted = "";
        foreach (int token in arrivals)
        {
            if (strict ? token > high : token >= high)
            {
                high = token;
                accepted += (char)('0' + token);
            }
        }
        return accepted;
    }

    public static void Round()
    {
        int[] input = [2, 1, 4, 4, 3, 5, 2];
        string equal = Accept(false, input), strict = Accept(true, input);
        if (equal != "2445" || strict != "245" ||
            Accept(false, 2, 1, 4, 3, 5, 2) != "245" ||
            Accept(true, 2, 1, 4, 3, 5, 2) != "245")
            throw new InvalidOperationException("Wrong accepted sequence.");
        string answer = strict.Contains("44", StringComparison.Ordinal)
            ? "A" : "B";
        Console.WriteLine("Round 15 | 2 1 4 4 3 5 2 | initial high 0");
        Console.WriteLine($"round | >= {equal} | > {strict} | {answer} {strict.Length}");
        Console.WriteLine("Remove the second 4 | both accept 245");
    }
}
