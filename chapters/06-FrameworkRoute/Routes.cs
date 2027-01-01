using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

internal static class Routes
{
    private const string Question = "Which board did we use?";
    private const string Clear = "We used the digital board in Cedar.";
    private const string Vague = "We used the board in Cedar.";
    private const string Both = "Cedar had both boards.";

    private sealed record Outcome(string Answer, int Decisions, string Attempts,
        int Reads, int Chats)
    {
        public string Row => $"{Answer,-8} {Decisions}    {Attempts,-5} {Reads}     {Chats}";
    }

    // One fixture, one organizer and one series. A scope is used serially.
    private sealed class DirectoryScope(string note, int limit)
    {
        private readonly HashSet<string> opened = [];
        public string Trail { get; private set; } = "";
        public int Reads => opened.Count;
        public bool Stopped { get; private set; }

        public string Read(string source)
        {
            Trail += source switch { "note" => "N", "inventory" => "I", _ => "?" };
            if (Stopped || Reads >= limit || source is not ("note" or "inventory")
                || !opened.Add(source))
            {
                Stopped = true;
                return "Limit";
            }
            return source == "note" ? note : Both;
        }

        public string Finish(string answer)
        {
            if (Stopped) return "Limit";
            if (answer == "Digital") Check(note == Clear && opened.Contains("note"));
            if (answer == "Ask") Check(note == Vague && opened.SetEquals(["note", "inventory"]));
            return answer;
        }
    }

    private static string Next(string? last, bool extra) => last switch
    {
        null => "note",
        Clear => "Digital",
        Vague => "inventory",
        Both => extra ? "inventory" : "Ask",
        _ => throw new InvalidOperationException($"Unexpected observation {last}")
    };

    private static Outcome Plain(DirectoryScope scope, bool extra)
    {
        string? last = null;
        for (int turn = 1; turn <= 3; turn++)
        {
            string step = Next(last, extra);
            if (step is "Digital" or "Ask")
                return new(scope.Finish(step), turn, scope.Trail, scope.Reads, 0);
            last = scope.Read(step);
            if (scope.Stopped) return new("Limit", turn, scope.Trail, scope.Reads, 0);
        }
        return new("Limit", 3, scope.Trail, scope.Reads, 0);
    }

    private static async Task<Outcome> Hosted(DirectoryScope scope, bool extra = false)
    {
        int reads = scope.Reads, attempts = scope.Trail.Length;
        using var client = new BoardChat(extra);
        var agent = new ChatClientAgent(client, instructions: "Identify the board used.",
            tools: [AIFunctionFactory.Create(scope.Read, name: "read")]);
        var session = await agent.CreateSessionAsync();
        var response = await agent.RunAsync(Question, session);
        Check(client.Results == scope.Trail.Length - attempts);
        return new(scope.Finish(response.Text), client.Decisions,
            scope.Trail[attempts..], scope.Reads - reads, client.Calls);
    }

    private sealed class BoardChat(bool extra) : LocalChat
    {
        public int Decisions { get; private set; }
        public int Results { get; private set; }

        protected override ChatMessage Respond(ChatMessage[] messages)
        {
            var result = messages.SelectMany(m => m.Contents)
                .OfType<FunctionResultContent>().LastOrDefault();
            if (result is not null)
            {
                Results++;
                Check(result.CallId == $"r{Results}");
            }
            string? last = result?.Result?.ToString();
            if (last == "Limit" || Decisions >= 3) return Text("Limit");
            Decisions++;
            string step = Next(last, extra);
            return step is "Digital" or "Ask" ? Text(step) : Request(Decisions, step);
        }
    }

    private static ChatMessage Request(int number, string source) =>
        new(ChatRole.Assistant, [new FunctionCallContent($"r{number}", "read",
            new Dictionary<string, object?> { ["source"] = source })]);

    private static ChatMessage Text(string value) => new(ChatRole.Assistant, value);

    private abstract class LocalChat : IChatClient
    {
        public int Calls { get; private set; }
        protected abstract ChatMessage Respond(ChatMessage[] messages);

        public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages,
            ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Calls++;
            return Task.FromResult(new ChatResponse(Respond(messages.ToArray())));
        }

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null,
            CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Complete responses only.");

        public object? GetService(Type serviceType, object? serviceKey = null) => null;
        public void Dispose() { }
    }

    public static async Task Lifetime()
    {
        Console.WriteLine("Tool target    session    answer   attempts   new reads   chats");
        foreach (bool reuse in new[] { true, false })
        {
            var first = new DirectoryScope(Clear, 1);
            Outcome a = await Hosted(first);
            var second = reuse ? first : new DirectoryScope(Clear, 1);
            Outcome b = await Hosted(second);
            var ok = new Outcome("Digital", 2, "N", 1, 2);
            Check(a == ok && b == (reuse ? new Outcome("Limit", 1, "N", 0, 2) : ok));
            Show(1, a);
            Show(2, b);

            void Show(int i, Outcome o)
            {
                string target = reuse ? "shared" : "fresh";
                Console.WriteLine($"{target,-14} {i,-10} {o.Answer,-8} {o.Attempts.Length,-10}" +
                    $" {o.Reads,-11} {o.Chats}");
            }
        }
    }

    private const string Header = "Case       route   answer   dec  tools reads chats   (N note, I inventory)";

    public static async Task Direct()
    {
        Console.WriteLine(Header);
        await Compare("explicit", Clear, 2, false, new("Digital", 2, "N", 1, 2));
        await Compare("unclear", Vague, 2, false, new("Ask", 3, "NI", 2, 3));
        await Compare("extra", Vague, 2, true, new("Limit", 3, "NII", 2, 4));
    }

    public static async Task Exercise()
    {
        Console.WriteLine(Header);
        await Compare("one read", Vague, 1, false, new("Limit", 2, "NI", 1, 3));
        await Compare("two reads", Vague, 2, false, new("Ask", 3, "NI", 2, 3));
        await Compare("one clear", Clear, 1, false, new("Digital", 2, "N", 1, 2));
    }

    private static async Task Compare(string label, string note, int limit, bool extra,
        Outcome expected)
    {
        Outcome plain = Plain(new(note, limit), extra);
        Outcome agent = await Hosted(new(note, limit), extra);
        Check(plain == (expected with { Chats = 0 }) && agent == expected);
        Console.WriteLine($"{label,-10} direct  {plain.Row}");
        Console.WriteLine($"{label,-10} agent   {agent.Row}");
    }

    private sealed class Recall : LocalChat
    {
        public string Seen { get; private set; } = "";
        protected override ChatMessage Respond(ChatMessage[] messages)
        {
            string[] users = messages.Where(m => m.Role == ChatRole.User)
                .Select(m => m.Text).ToArray();
            Seen = string.Join(" + ", users);
            if (users[^1] == "Cedar") return Text("Saved");
            return Text(users.Contains("Cedar") ? "Cedar" : "Ask");
        }
    }

    public static async Task Messages()
    {
        Console.WriteLine("Second prompt   session  user messages at client   reply   chats");
        foreach (string prompt in new[] { "Room?", "Cedar" })
        foreach (bool reuse in new[] { true, false })
        {
            using var client = new Recall();
            var agent = new ChatClientAgent(client);
            var first = await agent.CreateSessionAsync();
            Check((await agent.RunAsync("Cedar", first)).Text == "Saved");
            var next = reuse ? first : await agent.CreateSessionAsync();
            string answer = (await agent.RunAsync(prompt, next)).Text;
            Check(client.Seen == (reuse ? "Cedar + " : "") + prompt && client.Calls == 2);
            Check(answer == (prompt == "Cedar" ? "Saved" : reuse ? "Cedar" : "Ask"));
            string mode = reuse ? "same" : "fresh";
            Console.WriteLine($"{prompt,-15} {mode,-8} {client.Seen,-25} {answer,-7} {client.Calls}");
        }
    }

    public static async Task Middleware()
    {
        Console.WriteLine("Rule    outer   observed   tool reads   trace              reply");
        foreach (bool allow in new[] { true, false })
        foreach (bool auditOutside in new[] { true, false })
        {
            var scope = new DirectoryScope(Clear, 1);
            using var client = new BoardChat(false);
            var agent = new ChatClientAgent(client,
                tools: [AIFunctionFactory.Create(scope.Read, name: "read")]);
            var log = new List<string>();
            var builder = agent.AsBuilder();
            // Verify nesting on this package version using the entry and exit events.
            var pipeline = auditOutside ? builder.Use(Gate).Use(Audit).Build()
                                      : builder.Use(Audit).Use(Gate).Build();
            var session = await pipeline.CreateSessionAsync();
            string answer = (await pipeline.RunAsync(Question, session)).Text;
            int observed = log.Count(x => x == "A+");
            string trail = string.Join(" ", log);
            string want = (allow, auditOutside) switch
            {
                (true, true) => "A+ G+ G- A-",
                (true, false) => "G+ A+ A- G-",
                (false, true) => "A+ stop A-",
                _ => "stop"
            };
            if (trail != want) throw new InvalidOperationException($"Trace: {trail}, want {want}");
            Check(observed == (allow || auditOutside ? 1 : 0));
            Check(client.Calls == 2 && scope.Reads == (allow ? 1 : 0));
            Check(answer == (allow ? "Digital" : "Limit"));
            string rule = allow ? "allow" : "deny";
            string outer = auditOutside ? "audit" : "gate";
            Console.WriteLine($"{rule,-7} {outer,-7} {observed,-10} {scope.Reads,-12} " +
                $"{trail,-18} {answer}");

            async ValueTask<object?> Audit(AIAgent _, FunctionInvocationContext ctx,
                Func<FunctionInvocationContext, CancellationToken, ValueTask<object?>> next,
                CancellationToken token)
            {
                log.Add("A+");
                try { return await next(ctx, token); }
                finally { log.Add("A-"); }
            }

            async ValueTask<object?> Gate(AIAgent _, FunctionInvocationContext ctx,
                Func<FunctionInvocationContext, CancellationToken, ValueTask<object?>> next,
                CancellationToken token)
            {
                if (!allow) { log.Add("stop"); return "Limit"; }
                log.Add("G+");
                try { return await next(ctx, token); }
                finally { log.Add("G-"); }
            }
        }
    }

    // Round 06 uses its own rule. A denial does not cancel the second attempt.
    private sealed class Allowance
    {
        public int Attempts { get; private set; }
        public int Reads { get; private set; }
        public string Read(string source)
        {
            Attempts++;
            if (Reads >= 3) return "Limit";
            Reads++;
            return source == "note" ? Clear : Both;
        }
    }

    private sealed class TwoRequests : LocalChat
    {
        protected override ChatMessage Respond(ChatMessage[] messages) => Calls switch
        {
            1 => Request(1, "note"),
            2 => Request(2, "inventory"),
            3 => Text("Done"),
            _ => throw new InvalidOperationException("Unexpected call")
        };
    }

    public static async Task Round()
    {
        Console.WriteLine("Session     shared reads    fresh reads    attempts each");
        var shared = new Allowance();
        int total = 0;
        for (int i = 1; i <= 3; i++)
        {
            int a = await Pair(shared), b = await Pair(new Allowance());
            Check(a == 3 - i && b == 2);
            total += b;
            Console.WriteLine($"{i,-11} {a,-15} {b,-14} 2");
        }
        Check(total == 6 && shared.Reads == 3 && shared.Attempts == 6);
        Console.WriteLine($"Shared {shared.Reads} | fresh {total} | extra {total - shared.Reads}");

        static async Task<int> Pair(Allowance target)
        {
            int reads = target.Reads, attempts = target.Attempts;
            using var client = new TwoRequests();
            var agent = new ChatClientAgent(client,
                tools: [AIFunctionFactory.Create(target.Read, name: "read")]);
            var session = await agent.CreateSessionAsync();
            var answer = await agent.RunAsync(Question, session);
            Check(answer.Text == "Done" && client.Calls == 3 && target.Attempts - attempts == 2);
            return target.Reads - reads;
        }
    }

    private static void Check(bool success)
    {
        if (!success) throw new InvalidOperationException("Unexpected reply or effect.");
    }
}
