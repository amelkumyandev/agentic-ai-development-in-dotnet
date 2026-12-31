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

static async Task Check(string fixture, string expected)
{
    using IChatClient client = new FixtureClient(fixture);
    var reply = await client.GetResponseAsync([
        new ChatMessage(ChatRole.System, "Return start, end and board as JSON. Use null for unknowns."),
        new ChatMessage(ChatRole.User, request)
    ], new ChatOptions { ResponseFormat = ChatResponseFormat.Json });

    var (status, proposal) = Parse(reply.Text);
    if (status != expected || (proposal is not null) != (expected == "Search"))
        throw new InvalidOperationException($"Unexpected decision for {fixture}.");
    if (proposal is { } value && !Search(value))
        throw new InvalidOperationException("The synthetic inventory has no matching room.");
    Console.WriteLine($"{fixture} -> {status}");
}

static (string Status, Window? Query) Parse(string text)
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
        if (start >= end)
            return ("End must follow start", null);
        var board = root.GetProperty("board").GetString();
        return board is "digital" or "whiteboard"
            ? ("Search", new Window(start, end, board))
            : ("Clarify board", null);
    }
    catch (JsonException)
    {
        return ("Invalid JSON", null);
    }
}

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
