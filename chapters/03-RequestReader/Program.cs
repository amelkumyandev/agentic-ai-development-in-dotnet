using static WindowReader;
using Microsoft.Extensions.AI;

const string request = "Find a digital board between 13:00 and 14:00.";
string mode = args.Length == 0 ? "default" : args[0];
if (args.Length > 1 || mode is not ("default" or "all" or
    "messages" or "fields" or "values" or "completion" or
    "replay" or "grammar" or "evidence" or "calibrate" or "dates" or
    "pipeline"))
{
    Console.Error.WriteLine("Unknown mode. See README.md.");
    return 2;
}
if (mode is "messages" or "all") await Exchange.MessagesAsync();
if (mode is "fields" or "all") BoundaryCases.Fields();
if (mode is "values" or "all") BoundaryCases.Values();
if (mode is "completion" or "all") await Exchange.CompletionAsync();
if (mode is "replay" or "all") await Exchange.ReplayAsync();
if (mode is "grammar" or "all") Decoding.Grammar();
if (mode is "evidence" or "all") Decoding.Evidence();
if (mode is "calibrate" or "all") Calibration.Run();
if (mode is "dates" or "all") BoundaryCases.Dates();
if (mode is "pipeline" or "all") await Exchange.PipelineAsync();
if (mode is not ("default" or "all")) return 0;

await Check("""{"start":"13:00","end":"14:00","board":"digital"}""", "Search");
await Check("""{"start":"13:00","end":"12:00","board":"digital"}""", "End must follow start");
await Check("""{"start":"13:00","board":"digital"}""", "Missing end");
await Check("""{"start":"13:00","end":null,"board":"digital"}""", "Clarify end");
await Check("""{"start":"13:00","end":"14:00","board":"both"}""", "Clarify board");
await Check("""{"start":"13:00","end":"14:00","board":"digital","date":"2026-12-30"}""", "Ask for zone");
await Check("incomplete", "Invalid JSON");

// Hold the reply constant and change only the checks before dispatch.
await Compare("matched", """{"start":"13:00","end":"14:00","board":"digital"}""",
    "Found", "Found", "Found");
await Compare("reversed", """{"start":"13:00","end":"12:00","board":"digital"}""",
    "No match", "End must follow start", "End must follow start");
await Compare("wrong board", """{"start":"13:00","end":"14:00","board":"whiteboard"}""",
    "No match", "No match", "Confirm request");
await Compare("unknown", """{"start":"13:00","end":"14:00","board":null}""",
    "Clarify board", "Clarify board", "Clarify board");

return 0;

static async Task Compare(string label, string fixture,
    string shape, string domain, string confirmed)
{
    string text = await Reply(fixture);
    var parsed = ParseFields(text);
    var checkedValue = Validate(parsed);
    var verified = Project(Confirm(checkedValue));
    Trace("fields", parsed, shape);
    Trace("domain", checkedValue, domain);
    Trace("confirmed", verified, confirmed);

    void Trace(string gate, (string Status, Window? Query) result, string expected)
    {
        int calls = 0;
        string answer = result.Status;
        if (result.Query is { } query)
        {
            calls++;
            answer = Search(query) ? "Found" : "No match";
        }
        int expectedCalls = expected is "Found" or "No match" ? 1 : 0;
        if (answer != expected || calls != expectedCalls)
            throw new InvalidOperationException($"{label} failed at {gate}.");
        Console.WriteLine($"{label} | {gate} -> {answer} | searches {calls}");
    }
}

static async Task<string> Reply(string fixture)
{
    using IChatClient client = new FixtureClient(fixture);
    var reply = await client.GetResponseAsync([
        new ChatMessage(ChatRole.System,
            "Return start, end and board as JSON. Use null for unknowns."),
        new ChatMessage(ChatRole.User, request)
    ], new ChatOptions { ResponseFormat = ChatResponseFormat.Json });

    return reply.Text;
}

static async Task Check(string fixture, string expected)
{
    var (status, proposal) = Project(Read(await Reply(fixture)));
    if (status != expected || (proposal is not null) != (expected == "Search"))
        throw new InvalidOperationException($"Unexpected decision for {fixture}.");
    if (proposal is { } value && !Search(value))
        throw new InvalidOperationException("The synthetic inventory has no matching room.");
    Console.WriteLine($"{fixture} -> {status}");
}

// This inventory contains exactly one matching slot.
static bool Search(Window query) =>
    query == new Window(new(13, 0), new(14, 0), "digital");

sealed class FixtureClient(string fixture) : IChatClient
{
    public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages,
        ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (messages.Last().Role != ChatRole.User || options?.ResponseFormat != ChatResponseFormat.Json)
            throw new InvalidOperationException("Expected a user request with JSON response format.");
        return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, fixture)));
    }

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages,
        ChatOptions? options = null, CancellationToken cancellationToken = default)
        => throw new NotSupportedException("This fixture uses complete responses.");

    public object? GetService(Type serviceType, object? serviceKey = null) => null;
    public void Dispose() { }
}
