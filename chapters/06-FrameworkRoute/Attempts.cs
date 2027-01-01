using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

internal static class Attempts
{
    // Only the proposal needs an outbound call. The final answer is local.
    private sealed class Turn(IChatClient next, bool repeat) : DelegatingChatClient(next)
    {
        public int Turns { get; private set; }
        public int Finishes { get; private set; }

        public override Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages,
            ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var batch = messages.ToArray();
            var results = batch.SelectMany(m => m.Contents).OfType<FunctionResultContent>();
            if (results.LastOrDefault() is { } last && (!repeat || Turns == 2))
            {
                Finishes++;
                string text = last.Result?.ToString() ?? throw new InvalidOperationException();
                var answer = new ChatMessage(ChatRole.Assistant, text);
                return Task.FromResult(new ChatResponse(answer));
            }
            Turns++;
            return base.GetResponseAsync(batch, options, cancellationToken);
        }
    }

    private sealed class RetryOnce(IChatClient next) : DelegatingChatClient(next)
    {
        public override async Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var batch = messages.ToArray();
            try { return await base.GetResponseAsync(batch, options, cancellationToken); }
            catch (TimeoutException)
            {
                cancellationToken.ThrowIfCancellationRequested();
                return await base.GetResponseAsync(batch, options, cancellationToken);
            }
        }
    }

    private sealed class Spent : Exception;

    // Simulated time advances only while a model attempt is in flight.
    private sealed class Clock(bool reset)
    {
        public int Now { get; private set; }
        public int Remaining => reset ? 10 : 10 - Now;

        public void Spend(int needed)
        {
            int available = Remaining;
            Now += Math.Min(needed, available);
            if (needed > available) throw new TimeoutException();
        }
    }

    // This allowance belongs to a single, sequential run. A failed send still costs one.
    private sealed class Quota(IChatClient next, int limit, Clock clock)
        : DelegatingChatClient(next)
    {
        public int Charged { get; private set; }

        public override Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages,
            ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (clock.Remaining <= 0) throw new TimeoutException();
            if (Charged >= limit) throw new Spent();
            Charged++;
            return base.GetResponseAsync(messages, options, cancellationToken);
        }
    }

    // Every visit here represents one model attempt.
    private sealed class Endpoint(int timeoutAt, int work, Clock clock) : IChatClient
    {
        public int Sends { get; private set; }

        public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages,
            ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Sends++;
            bool transient = Sends == 1 && timeoutAt > 0;
            clock.Spend(transient ? timeoutAt : work);
            if (transient) throw new TimeoutException();

            var call = new FunctionCallContent($"send-{Sends}", "read_note",
                new Dictionary<string, object?> { ["series"] = "S7" });
            var proposal = new ChatMessage(ChatRole.Assistant, [call]);
            return Task.FromResult(new ChatResponse(proposal));
        }

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public object? GetService(Type serviceType, object? serviceKey = null) => null;
        public void Dispose() { }
    }

    private sealed record Trace(string Answer, int Turns, int Charged, int Sends,
        int Tools, int Reads, int Milliseconds);

    private static async Task<Trace> Run(int limit = 4, bool outside = false,
        int timeoutAt = 0, int work = 1, bool reset = false,
        bool repeat = false, bool guard = true)
    {
        var clock = new Clock(reset);
        var endpoint = new Endpoint(timeoutAt, work, clock);
        IChatClient next = outside ? new RetryOnce(endpoint) : endpoint;
        var quota = new Quota(next, limit, clock);
        using var client = new Turn(outside ? quota : new RetryOnce(quota), repeat);
        int tools = 0, reads = 0;
        string Read(string series)
        {
            tools++;
            if (series != "S7") throw new InvalidOperationException("Wrong series");
            if (guard && reads != 0) return "Duplicate";
            reads++;
            return "Digital";
        }

        var agent = new ChatClientAgent(client, instructions: "Read the board note for S7.",
            tools: [AIFunctionFactory.Create(Read, name: "read_note")]);
        var session = await agent.CreateSessionAsync();
        string answer;
        try { answer = (await agent.RunAsync("Which board?", session)).Text; }
        catch (Spent) { answer = "Limit"; }
        catch (TimeoutException) { answer = "Late"; }
        Check(client.Finishes == (tools > 0 ? 1 : 0));
        return new(answer, client.Turns, quota.Charged, endpoint.Sends,
            tools, reads, clock.Now);
    }

    public static async Task Order()
    {
        Console.WriteLine("Counter position | answer turns/charged/sends/tools/reads");
        Console.WriteLine("Case             outside retry           inside retry");
        await Compare("normal cap 1", 0, 1, new("Digital", 1, 1, 1, 1, 1, 1),
            new("Digital", 1, 1, 1, 1, 1, 1));
        await Compare("timeout cap 1", 6, 1, new("Digital", 1, 1, 2, 1, 1, 7),
            new("Limit", 1, 1, 1, 0, 0, 6));
        await Compare("timeout cap 2", 6, 2, new("Digital", 1, 1, 2, 1, 1, 7),
            new("Digital", 1, 2, 2, 1, 1, 7));

        static async Task Compare(string name, int failAt, int limit, Trace a, Trace b)
        {
            var outer = await Run(limit, outside: true, timeoutAt: failAt);
            var inner = await Run(limit, outside: false, timeoutAt: failAt);
            Expect(outer, a);
            Expect(inner, b);
            Console.WriteLine($"{name,-16} {Show(outer),-23} {Show(inner)}");
        }

        static string Show(Trace t) =>
            $"{t.Answer} {t.Turns}/{t.Charged}/{t.Sends}/{t.Tools}/{t.Reads}";
    }

    public static async Task Repeat()
    {
        Console.WriteLine("Same S7 note   turns/sends   allow repeat       guard    (tools/reads)");
        await Compare("normal", 0, false);
        await Compare("model retry", 6, false);
        await Compare("repeat tool", 0, true);
        await Compare("both", 6, true);

        static async Task Compare(string name, int failAt, bool repeat)
        {
            var open = await Run(timeoutAt: failAt, repeat: repeat, guard: false);
            var guarded = await Run(timeoutAt: failAt, repeat: repeat, guard: true);
            int turns = repeat ? 2 : 1;
            int sends = turns + (failAt == 0 ? 0 : 1);
            var expected = new Trace("Digital", turns, sends, sends,
                turns, turns, failAt + turns);
            Expect(open, expected);
            Expect(guarded, expected with { Reads = 1,
                Answer = repeat ? "Duplicate" : "Digital" });
            string count = $"{open.Turns}/{open.Sends}";
            Console.WriteLine($"{name,-14} {count,-13} {Show(open),-18} {Show(guarded)}");
        }

        static string Show(Trace t) => $"{t.Answer} {t.Tools}/{t.Reads}";
    }

    public static async Task Capacity()
    {
        Console.WriteLine("First exit    no gate          one permit       (second/peak/probe)");
        await Compare("serial", overlap: false);
        await Compare("success");
        await Compare("fault");
        await Compare("cancel");

        static async Task Compare(string exit, bool overlap = true)
        {
            string loose = await Race(exit, overlap, reserve: false);
            string bounded = await Race(exit, overlap, reserve: true);
            Check(loose == (overlap ? "Sent/2/Sent" : "Sent/1/Sent"));
            Check(bounded == (overlap ? "Busy/1/Sent" : "Sent/1/Sent"));
            Console.WriteLine($"{exit,-13} {loose,-16} {bounded}");
        }
    }

    private static async Task<string> Race(string exit, bool overlap, bool reserve)
    {
        using var gate = new SemaphoreSlim(1, 1);
        using var stop = new CancellationTokenSource();
        const TaskCreationOptions flags = TaskCreationOptions.RunContinuationsAsynchronously;
        var entered = new TaskCompletionSource(flags);
        var resume = new TaskCompletionSource(flags);
        int active = 0, peak = 0;

        async Task<string> Send(bool hold, CancellationToken token = default)
        {
            if (reserve && !await gate.WaitAsync(0, token)) return "Busy";
            try
            {
                active++;
                peak = Math.Max(peak, active);
                if (hold)
                {
                    entered.SetResult();
                    await resume.Task.WaitAsync(token);
                    if (exit == "fault") throw new TimeoutException();
                }
                return "Sent";
            }
            finally
            {
                active--;
                if (reserve) gate.Release();
            }
        }

        var first = Send(true, stop.Token);
        await entered.Task;
        string second = overlap ? await Send(false) : "";
        if (exit == "cancel") stop.Cancel();
        else resume.SetResult();

        string actual;
        try { actual = await first; }
        catch (TimeoutException) { actual = "fault"; }
        catch (OperationCanceledException) when (stop.IsCancellationRequested)
        {
            actual = "cancel";
        }
        Check(actual == (exit is "serial" or "success" ? "Sent" : exit));
        if (!overlap) second = await Send(false);
        string probe = await Send(false);
        Check(active == 0 && gate.CurrentCount == 1);
        return $"{second}/{peak}/{probe}";
    }

    public static async Task Deadline()
    {
        Console.WriteLine("Synthetic ms    reset per send        one deadline    (ms/sends/reads)");
        await Compare("0 + 5", 0, 5, new("Digital", 1, 1, 1, 1, 1, 5));
        await Compare("6 + 4", 6, 4, new("Digital", 1, 2, 2, 1, 1, 10));
        await Compare("6 + 5", 6, 5, new("Late", 1, 2, 2, 0, 0, 10));
        await Compare("10 + 1", 10, 1, new("Late", 1, 1, 1, 0, 0, 10));

        static async Task Compare(string name, int failAt, int work, Trace expected)
        {
            Trace fresh = await Run(timeoutAt: failAt, work: work, reset: true);
            Trace shared = await Run(timeoutAt: failAt, work: work);
            int sends = failAt == 0 ? 1 : 2;
            Expect(fresh, new("Digital", 1, sends, sends, 1, 1, failAt + work));
            Expect(shared, expected);
            Console.WriteLine($"{name,-15} {Show(fresh),-21} {Show(shared)}");
        }

        static string Show(Trace t) => $"{t.Answer} {t.Milliseconds}/{t.Sends}/{t.Reads}";
    }

    private static void Expect(Trace actual, Trace expected)
    {
        if (actual != expected)
            throw new InvalidOperationException($"Expected {expected}, got {actual}");
    }

    private static void Check(bool condition)
    {
        if (!condition) throw new InvalidOperationException("Unexpected attempt trace");
    }
}
