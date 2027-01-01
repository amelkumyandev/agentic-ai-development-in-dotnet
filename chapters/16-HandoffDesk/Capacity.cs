static class Capacity
{
    static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Call accounting");
    }

    static (int Calls, int Left) TryBoth(bool atomic, bool overlap)
    {
        int left = 1, calls = 0;
        using var ready = new Barrier(2);

        void Ask()
        {
            int seen = Volatile.Read(ref left);
            if (overlap && !ready.SignalAndWait(10_000))
                throw new InvalidOperationException("Missing worker");
            if (seen != 1) return;
            if (atomic)
            {
                if (Interlocked.CompareExchange(ref left, 0, 1) != 1)
                    return;
            }
            else
                Interlocked.Decrement(ref left);
            Interlocked.Increment(ref calls); // Scripted dispatch
        }

        Task Start() => Task.Factory.StartNew(Ask, CancellationToken.None,
            TaskCreationOptions.LongRunning, TaskScheduler.Default);
        if (overlap)
            Task.WhenAll(Start(), Start()).GetAwaiter().GetResult();
        else
        {
            Ask();
            Ask();
        }
        return (calls, left);
    }

    public static void Race()
    {
        var split = TryBoth(false, true);
        var joint = TryBoth(true, true);
        Check(split == (2, -1) && joint == (1, 0));
        Check(TryBoth(false, false) == (1, 0));
        Check(TryBoth(true, false) == (1, 0));
        Console.WriteLine("Two workers | one remaining call");
        Console.WriteLine($"Calls | check then debit {split.Calls} " +
            $"| reserve {joint.Calls}");
        Console.WriteLine($"Left | {split.Left} vs {joint.Left}");
        Console.WriteLine("In turn | both send 1 and finish at 0");
    }

    enum Proof { NotSent, Unknown, Sent }
    enum Status { Held, Released, Uncertain, Spent }

    sealed class Ticket
    {
        public Status State { get; private set; } = Status.Held;
        public int Left { get; private set; }

        public bool TrySpend()
        {
            if (Left == 0) return false;
            Left--;
            return true;
        }

        public void Settle(Proof proof, bool verify)
        {
            if (State is Status.Released or Status.Spent) return;
            State = proof switch
            {
                Proof.Sent => Status.Spent,
                Proof.Unknown when verify => Status.Uncertain,
                Proof.Unknown or Proof.NotSent => Status.Released,
                _ => throw new InvalidOperationException("Invalid proof")
            };
            if (State == Status.Released) Left++;
        }
    }

    static (int Calls, Status End) Finish(bool verify, bool sent)
    {
        var ticket = new Ticket(); // Last slot already reserved
        int calls = sent ? 1 : 0;
        ticket.Settle(Proof.Unknown, verify);
        Check(ticket.State == (verify ? Status.Uncertain :
            Status.Released));
        if (ticket.TrySpend()) calls++; // Another caller tries once
        var proof = sent ? Proof.Sent : Proof.NotSent;
        ticket.Settle(proof, verify);
        ticket.Settle(proof, verify);
        Check(ticket.Left == (verify && !sent ? 1 : 0));
        return (calls, ticket.State);
    }

    public static void Settle()
    {
        var early = Finish(false, true);
        var wait = Finish(true, true);
        Check(early == (2, Status.Released) && wait == (1, Status.Spent));
        Check(Finish(false, false) == (1, Status.Released));
        Check(Finish(true, false) == (0, Status.Released));
        foreach (bool verify in new[] { false, true })
        {
            var ticket = new Ticket();
            ticket.Settle(Proof.NotSent, verify);
            ticket.Settle(Proof.NotSent, verify);
            Check(ticket.State == Status.Released && ticket.Left == 1);
        }
        Console.WriteLine("One reservation | no reply at first");
        Console.WriteLine($"Sent | refund now {early.Calls} calls " +
            $"| hold {wait.Calls}");
        Console.WriteLine($"Late proof | {early.End} vs {wait.End}");
        Console.WriteLine("Not sent | hold misses turn, then releases");
        Console.WriteLine("Known unused | both refund once on two reports");
    }
}
