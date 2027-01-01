using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.AI;

const string request = "Find a digital board between 13:00 and 14:00.";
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

static async Task Compare(string label, string fixture,
    string shape, string domain, string confirmed)
{
    string text = await Reply(fixture);
    var parsed = ParseFields(text);
    var checkedValue = Validate(parsed);
    var verified = Confirm(checkedValue);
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
        new ChatMessage(ChatRole.System, "Return start, end and board as JSON. Use null for unknowns."),
        new ChatMessage(ChatRole.User, request)
    ], new ChatOptions { ResponseFormat = ChatResponseFormat.Json });

    return reply.Text;
}

static async Task Check(string fixture, string expected)
{
    var (status, proposal) = Confirm(Validate(ParseFields(await Reply(fixture))));
    if (status != expected || (proposal is not null) != (expected == "Search"))
        throw new InvalidOperationException($"Unexpected decision for {fixture}.");
    if (proposal is { } value && !Search(value))
        throw new InvalidOperationException("The synthetic inventory has no matching room.");
    Console.WriteLine($"{fixture} -> {status}");
}

static (string Status, Window? Query) ParseFields(string text)
{
    try
    {
        using var json = JsonDocument.Parse(text, new() { AllowDuplicateProperties = false });
        var root = json.RootElement;
        if (root.ValueKind != JsonValueKind.Object)
            return ("Expected object", null);

        // This search accepts times on the office's current day only.
        if (root.TryGetProperty("date", out _))
            return ("Ask for zone", null);
        foreach (string field in new[] { "start", "end", "board" })
        {
            if (!root.TryGetProperty(field, out var item))
                return ($"Missing {field}", null);
            if (item.ValueKind != JsonValueKind.String)
                return ($"Clarify {field}", null);
        }
        if (!TimeOnly.TryParseExact(root.GetProperty("start").GetString(), "HH:mm",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var start) ||
            !TimeOnly.TryParseExact(root.GetProperty("end").GetString(), "HH:mm",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var end))
            return ("Use HH:mm", null);
        var board = root.GetProperty("board").GetString()!;
        return ("Parsed", new Window(start, end, board));
    }
    catch (JsonException)
    {
        return ("Invalid JSON", null);
    }
}

static (string Status, Window? Query) Validate((string Status, Window? Query) input)
{
    if (input.Query is not { } value)
        return input;
    if (value.Start >= value.End)
        return ("End must follow start", null);
    return value.Board is "digital" or "whiteboard"
        ? ("Validated", value)
        : ("Clarify board", null);
}

static (string Status, Window? Query) Confirm((string Status, Window? Query) input)
{
    if (input.Query is not { } value)
        return input;
    // The organizer supplied these fields independently on a form.
    var confirmed = new Window(new(13, 0), new(14, 0), "digital");
    return value == confirmed ? ("Search", value) : ("Confirm request", null);
}

// This inventory contains exactly one matching slot.
static bool Search(Window query) =>
    query == new Window(new(13, 0), new(14, 0), "digital");

record Window(TimeOnly Start, TimeOnly End, string Board);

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
