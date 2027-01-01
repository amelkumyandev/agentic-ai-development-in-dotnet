using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

// The normal routes have a fresh session, client and budget for every run.
await Compare("explicit note", "We used the digital board in Cedar.", 2, false, new("Digital", 2, 1, 1));
await Compare("unclear note", "We used the board in Cedar.", 2, false, new("Ask", 3, 2, 2));
await Compare("extra read", "We used the board in Cedar.", 2, true, new("Limit", 3, 3, 2));
await Compare("one read", "We used the board in Cedar.", 1, false, new("Limit", 2, 2, 1));

await CompareScope(reuse: true);
await CompareScope(reuse: false);

static async Task CompareScope(bool reuse)
{
    const string note = "We used the digital board in Cedar.";
    var first = new DirectoryScope(note, limit: 1);
    var (a, firstCalls) = await RunAgentAsync(first, extra: false);
    var expectedFirst = new Outcome("Digital", 2, 1, 1);
    if (a != expectedFirst || firstCalls != 2)
        throw new InvalidOperationException("The first session must read the note.");

    // The second session always has a fresh client. Only the tool target changes.
    var second = reuse ? first : new DirectoryScope(note, limit: 1);
    var (b, secondCalls) = await RunAgentAsync(second, extra: false);
    var expectedSecond = reuse ? new Outcome("Limit", 1, 2, 1) : expectedFirst;
    if (b != expectedSecond || secondCalls != 2)
        throw new InvalidOperationException("The tool scope crossed the wrong boundary.");

    int priorReads = reuse ? a.Reads : 0;
    int priorAttempts = reuse ? a.Attempts : 0;
    string policy = reuse ? "shared tool" : "fresh tool";
    Console.WriteLine($"{policy} | session 2 -> {b.Answer} | " +
        $"attempts {b.Attempts - priorAttempts} | reads {b.Reads - priorReads} | " +
        $"chat calls {secondCalls}");
}

static async Task Compare(string label, string note, int limit, bool extra, Outcome expected)
{
    var direct = new DirectoryScope(note, limit);
    var hosted = new DirectoryScope(note, limit);
    Outcome plain = RunDirect(direct, extra);
    var (framework, calls) = await RunAgentAsync(hosted, extra);
    int expectedCalls = expected.Turns + (expected.Answer == "Limit" ? 1 : 0);
    if (plain != expected || framework != expected || calls != expectedCalls)
        throw new InvalidOperationException($"{label} | direct {plain} | agent {framework} | chat calls {calls}");
    Console.WriteLine($"{label} | direct {plain} | chat calls 0");
    Console.WriteLine($"{label} | agent {framework} | chat calls {calls}");
}

static Outcome RunDirect(DirectoryScope scope, bool extra)
{
    string? last = null;
    for (int turn = 1; turn <= 3; turn++)
    {
        string step = Script.Next(last, extra);
        if (step is "Digital" or "Ask")
            return scope.Finish(step, turn);
        last = scope.Read(step);
        if (last == "Limit")
            return scope.Finish("Limit", turn);
    }
    return scope.Finish("Limit", 3);
}

static async Task<(Outcome, int)> RunAgentAsync(DirectoryScope scope, bool extra)
{
    using var client = new ScriptedChat(extra);
    var agent = new ChatClientAgent(client, instructions: "Identify the board used by this series.",
        tools: [AIFunctionFactory.Create(scope.Read, name: "read")]);
    var session = await agent.CreateSessionAsync();
    var reply = await agent.RunAsync("Which board did we use?", session);
    return (scope.Finish(reply.Text, client.Turns), client.Calls);
}

record Outcome(string Answer, int Turns, int Attempts, int Reads);

// The tool is bound to one organizer, series and date. A denied request never reads a record.
sealed class DirectoryScope(string note, int limit)
{
    private readonly HashSet<string> records = [];
    private int attempts;
    private bool denied;

    public string Read(string source)
    {
        attempts++;
        if (denied || records.Count >= limit || source is not ("note" or "inventory")
            || !records.Add(source))
        {
            denied = true;
            return "Limit";
        }
        return source == "note" ? note : "Cedar had both boards.";
    }

    public Outcome Finish(string answer, int turns)
    {
        if (denied)
            answer = "Limit";
        if (answer == "Digital" && (!records.Contains("note") || note != "We used the digital board in Cedar."))
            throw new InvalidOperationException("Unsupported claim.");
        return new(answer, turns, attempts, records.Count);
    }
}

static class Script
{
    public static string Next(string? last, bool extra) => last switch
    {
        null => "note",
        "We used the digital board in Cedar." => "Digital",
        "We used the board in Cedar." => "inventory",
        "Cedar had both boards." => extra ? "inventory" : "Ask",
        _ => throw new InvalidOperationException($"Unexpected observation {last}")
    };
}

sealed class ScriptedChat(bool extra) : IChatClient
{
    public int Calls { get; private set; }
    public int Turns { get; private set; }

    public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages,
        ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Calls++;
        var last = messages.SelectMany(m => m.Contents).OfType<FunctionResultContent>().LastOrDefault();
        // The framework calls this client again after a denial. Count that call even though
        // the guard returns a fixed stop message before another scripted decision.
        string? observation = last?.Result?.ToString();
        if (observation == "Limit" || Turns >= 3)
            return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, "Limit")));

        Turns++;
        string step = Script.Next(observation, extra);
        ChatMessage message = step is "Digital" or "Ask"
            ? new(ChatRole.Assistant, step)
            : new(ChatRole.Assistant, [new FunctionCallContent($"call-{Turns}", "read",
                new Dictionary<string, object?> { ["source"] = step })]);
        return Task.FromResult(new ChatResponse(message));
    }

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages,
        ChatOptions? options = null, CancellationToken cancellationToken = default)
        => throw new NotSupportedException("This fixture uses complete responses.");

    public object? GetService(Type serviceType, object? serviceKey = null) => null;
    public void Dispose() { }
}
