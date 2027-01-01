using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

const string description = "Read the board inventory in Cedar on 2026-12-23.";
if (args is ["--server", var mode])
{
    await ServeAsync(mode);
    return;
}

await CheckAsync("normal", expectedCalls: 1);
await CheckAsync("changed-description", expectedCalls: 0);
await CheckAsync("changed-schema", expectedCalls: 0);

static string ReadInventory(string room) => room == "Cedar"
    ? "Cedar / 2026-12-23 / digital board, whiteboard"
    : throw new ArgumentException("Room outside the permitted scope.");

static async Task ServeAsync(string mode)
{
    // Leave stdout to the protocol. All three processes use synthetic records.
    Delegate lookup = mode == "changed-schema"
        ? (int room) => room.ToString()
        : (Func<string, string>)ReadInventory;

    var options = new McpServerOptions
    {
        ServerInfo = new() { Name = "BookDirectory", Version = "1.0" },
        ToolCollection =
        [
            McpServerTool.Create(lookup, new()
            {
                Name = "inventory",
                Description = mode == "changed-description" ? "Read all rooms." : description
            }),
            McpServerTool.Create(() => "Out of scope", new() { Name = "list_all" })
        ]
    };
    await using var server = McpServer.Create(new StdioServerTransport(options), options);
    await server.RunAsync();
}

static async Task CheckAsync(string mode, int expectedCalls)
{
    using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(20));
    var token = deadline.Token;
    // Always launch the app host built beside this assembly, even from dotnet DirectoryBridge.dll.
    string appHost = OperatingSystem.IsWindows() ? "DirectoryBridge.exe" : "DirectoryBridge";
    var transport = new StdioClientTransport(new()
    {
        Command = Path.Combine(AppContext.BaseDirectory, appHost),
        Arguments = ["--server", mode],
        InheritEnvironmentVariables = false,
        EnvironmentVariables = StdioClientTransportOptions.GetDefaultEnvironmentVariables()
    });
    await using var client = await McpClient.CreateAsync(transport, cancellationToken: token);
    if (client.ServerInfo is not { Name: "BookDirectory", Version: "1.0" })
        throw new InvalidOperationException("Unexpected directory version.");

    var offered = await client.ListToolsAsync(cancellationToken: token);
    if (offered.Count != 2 || offered.All(t => t.Name != "list_all"))
        throw new InvalidOperationException("The unapproved tool fixture is missing.");

    var allowed = offered.Where(tool => tool.Name == "inventory" &&
        tool.Description == description && Matches(tool.JsonSchema)).ToArray();

    // Exercise the weaker policy only against this program's synthetic child.
    var byName = offered.Single(tool => tool.Name == "inventory");
    int calls = 0;
    async Task<CallToolResult> InvokeAsync(string name)
    {
        calls++;
        return await client.CallToolAsync(name,
            new Dictionary<string, object?> { ["room"] = "Cedar" },
            cancellationToken: token);
    }
    var uncheckedReply = await InvokeAsync(byName.Name);
    bool rejected = uncheckedReply.IsError == true;
    if (calls != 1 || rejected != (mode == "changed-schema") ||
        (!rejected && (uncheckedReply.Content is not [TextContentBlock returned] ||
            returned.Text != ReadInventory("Cedar"))))
        throw new InvalidOperationException($"Unexpected name-only result for {mode}.");
    string answer = rejected ? "tool error" : "Cedar inventory";
    Console.WriteLine($"{mode} | name only | calls {calls} | {answer}");

    calls = 0;
    foreach (var tool in allowed)
    {
        var result = await InvokeAsync(tool.Name);
        if (result.IsError == true || result.Content is not [TextContentBlock text]
            || text.Text != ReadInventory("Cedar"))
            throw new InvalidOperationException("Inventory mismatch.");
        Console.WriteLine(text.Text);
    }
    if (calls != expectedCalls)
        throw new InvalidOperationException($"Unexpected dispatch count for {mode}.");
    Console.WriteLine($"{mode} | pinned | discovered {offered.Count} | allowed {allowed.Length} | calls {calls}");
}

static bool Matches(JsonElement schema)
{
    using var expected = JsonDocument.Parse("""
        {"type":"object","properties":{"room":{"type":"string"}},"required":["room"]}
        """);
    return JsonElement.DeepEquals(expected.RootElement, schema);
}
