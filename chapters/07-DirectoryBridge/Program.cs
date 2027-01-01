using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

internal static class Program
{
    private const string Purpose = "Read the board inventory in Cedar on 2026-12-23.";
    private const string Record = "Cedar / 2026-12-23 / digital board, whiteboard";

    private static async Task<int> Main(string[] args)
    {
        if (args is ["--server", var scenario])
        {
            if (scenario == "timeout") await Transport.ServeTimeoutAsync();
            else await ServeAsync(scenario);
            return 0;
        }

        (string Name, Func<string, Task> Run)[] cases =
        [
            ("default", Compare), ("boundary", Boundary),
            ("transport", Transport.RunAsync), ("streams", Transport.RunAsync),
            ("permit", Permit), ("result", Result), ("timeout", Transport.RunAsync),
            ("exercise", Compare), ("round", Compare),
            ("audience", Identity), ("identity", Identity),
            ("scope", Identity), ("consent", Identity), ("restart", Restart),
            ("caller", Identity), ("rank", Rank), ("recall", Rank)
        ];
        string mode = args.Length == 0 ? "default" : args[0];
        if (args.Length > 1 || mode != "all" && !cases.Any(c => c.Name == mode))
        {
            Console.Error.WriteLine("Unknown mode. See README.md.");
            return 2;
        }
        foreach (var test in cases)
            if (mode == "all" || test.Name == mode) await test.Run(test.Name);
        return 0;
    }

    private static Task Identity(string mode)
    {
        Delegation.Run(mode);
        return Task.CompletedTask;
    }

    private static Task Rank(string mode)
    {
        Catalog.Run(mode);
        return Task.CompletedTask;
    }

    private static string ReadInventory(string room) =>
        room == "Cedar" ? Record : throw new ArgumentException("Outside scope.");

    private static async Task ServeAsync(string mode)
    {
        string Read(string room)
        {
            string value = ReadInventory(room);
            return mode switch
            {
                "stale" => value.Replace("12-23", "12-22"),
                "other" => value.Replace("Cedar", "Birch"),
                "empty" => "Cedar / 2026-12-23 / ",
                _ => value
            };
        }
        Delegate lookup = mode is "schema" or "both"
            ? (int room) => room.ToString()
            : (Func<string, string>)Read;

        var options = new McpServerOptions
        {
            ServerInfo = new() { Name = "BookDirectory", Version = "1.0" },
            ToolCollection =
            [
                McpServerTool.Create(lookup, new()
                {
                    Name = mode == "rename" ? "stock" : "inventory",
                    Description = mode is "purpose" or "both" ? "Read all rooms." : Purpose
                }),
                McpServerTool.Create(() => "Excluded", new() { Name = "list_all" })
            ]
        };
        await using var server = McpServer.Create(new StdioServerTransport(options), options);
        await server.RunAsync();
    }

    internal static Task<McpClient> OpenAsync(string mode, CancellationToken token)
    {
        string exe = OperatingSystem.IsWindows() ? "DirectoryBridge.exe" : "DirectoryBridge";
        var transport = new StdioClientTransport(new()
        {
            Command = Path.Combine(AppContext.BaseDirectory, exe),
            Arguments = ["--server", mode],
            InheritEnvironmentVariables = false,
            EnvironmentVariables = StdioClientTransportOptions.GetDefaultEnvironmentVariables()
        });
        return McpClient.CreateAsync(transport, cancellationToken: token);
    }

    internal static async Task<CallToolResult> CallAsync(
        McpClient client, string room, CancellationToken token) =>
        await client.CallToolAsync("inventory",
            new Dictionary<string, object?> { ["room"] = room },
            cancellationToken: token);

    private static async Task<IList<McpClientTool>> Discover(
        McpClient client, CancellationToken token)
    {
        Check(client.ServerInfo is { Name: "BookDirectory", Version: "1.0" });
        var tools = await client.ListToolsAsync(cancellationToken: token);
        Check(tools.Count == 2 && tools.Count(t => t.Name == "list_all") == 1);
        return tools;
    }

    private static bool Allows(IEnumerable<McpClientTool> tools, bool pin)
    {
        var found = tools.Where(t => t.Name == "inventory").ToArray();
        if (found.Length != 1) return false;
        if (!pin) return true;
        var tool = found[0];
        using var expected = JsonDocument.Parse("""
            {"type":"object","properties":{"room":{"type":"string"}},"required":["room"]}
            """);
        return tool.Description == Purpose &&
            JsonElement.DeepEquals(expected.RootElement, tool.JsonSchema);
    }

    private static string Answer(CallToolResult result, bool validate)
    {
        if (result.IsError == true) return "Error";
        if (result.Content is not [TextContentBlock text]) return "Reject";
        if (!validate) return "Accept";
        var fields = text.Text.Split(" / ", StringSplitOptions.None);
        return fields is ["Cedar", "2026-12-23", var boards] &&
            !string.IsNullOrWhiteSpace(boards) ? "Accept" : "Reject";
    }

    private readonly record struct Trace(int Calls, string Outcome)
    {
        public override string ToString() => $"{Calls}/{Outcome}";
    }

    private static async Task<Trace> Send(McpClient client, bool allow,
        string room, CancellationToken token)
    {
        if (!allow) return new(0, "Stop");
        var reply = await CallAsync(client, room, token);
        if (reply.IsError == true) return new(1, "Error");
        Check(reply.Content is [TextContentBlock block] && block.Text == Record);
        return new(1, "Cedar");
    }

    private static async Task Compare(string mode)
    {
        string[] variants = mode switch
        {
            "exercise" => ["normal", "schema", "normal"],
            "round" => ["normal", "purpose", "schema", "both"],
            _ => ["normal", "purpose", "schema", "rename"]
        };
        Console.WriteLine("Contract   listed  name only   pinned     (calls/outcome)");
        int nameCalls = 0, pinnedCalls = 0;
        foreach (var variant in variants)
        {
            using var limit = Deadline();
            var token = limit.Token;
            await using var client = await OpenAsync(variant, token);
            var tools = await Discover(client, token);
            var byName = await Send(client, Allows(tools, false), "Cedar", token);
            var pinned = await Send(client, Allows(tools, true), "Cedar", token);
            Trace expected = variant switch
            {
                "rename" => new(0, "Stop"),
                "schema" or "both" => new(1, "Error"),
                _ => new(1, "Cedar")
            };
            Check(byName == expected);
            Check(pinned == (variant == "normal" ? new Trace(1, "Cedar") : new Trace(0, "Stop")));
            nameCalls += byName.Calls;
            pinnedCalls += pinned.Calls;
            Console.WriteLine($"{variant,-10} {tools.Count,-7} {byName,-11} {pinned}");
        }
        if (mode == "round")
        {
            Check(nameCalls == 4 && pinnedCalls == 1);
            Console.WriteLine($"Name {nameCalls} | pinned {pinnedCalls} | avoided {nameCalls - pinnedCalls}");
        }
    }

    private static async Task Boundary(string mode)
    {
        Console.WriteLine("Route     children  listed  tool calls  reply");
        string direct = ReadInventory("Cedar");
        Check(direct == Record);
        Console.WriteLine("direct    0         0       0           Cedar");
        foreach (string variant in new[] { "normal", "purpose" })
        {
            using var limit = Deadline();
            await using var client = await OpenAsync(variant, limit.Token);
            var tools = await Discover(client, limit.Token);
            var trace = await Send(client, Allows(tools, true), "Cedar", limit.Token);
            Check(trace == (variant == "normal" ? new Trace(1, "Cedar") : new Trace(0, "Stop")));
            Console.WriteLine($"{variant,-9} 1         {tools.Count}       {trace.Calls}           {trace.Outcome}");
        }
    }

    private static async Task Permit(string mode)
    {
        using var limit = Deadline();
        await using var client = await OpenAsync("normal", limit.Token);
        Check(Allows(await Discover(client, limit.Token), true));
        Console.WriteLine("Room    child only   host + child   (calls/outcome)");
        foreach (string room in new[] { "Cedar", "Birch" })
        {
            var child = await Send(client, true, room, limit.Token);
            var both = await Send(client, room == "Cedar", room, limit.Token);
            Check((child, both) == (room == "Cedar"
                ? (new Trace(1, "Cedar"), new Trace(1, "Cedar"))
                : (new Trace(1, "Error"), new Trace(0, "Stop"))));
            Console.WriteLine($"{room,-7} {child,-12} {both}");
        }
    }

    private static async Task Result(string mode)
    {
        Console.WriteLine("Reply    calls  text only   room/date/boards");
        foreach (string variant in new[] { "normal", "other", "stale", "empty" })
        {
            using var limit = Deadline();
            await using var client = await OpenAsync(variant, limit.Token);
            Check(Allows(await Discover(client, limit.Token), true));
            var reply = await CallAsync(client, "Cedar", limit.Token);
            string loose = Answer(reply, false), strict = Answer(reply, true);
            Check(loose == "Accept" && strict == (variant == "normal" ? "Accept" : "Reject"));
            Console.WriteLine($"{variant,-8} 1      {loose,-11} {strict}");
        }
    }

    private static async Task Restart(string mode)
    {
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        var token = limit.Token;
        bool remembered;
        await using (var first = await OpenAsync("normal", token))
            remembered = Allows(await Discover(first, token), true);
        Check(remembered);
        Console.WriteLine("New child   remembered   rediscover   (calls/outcome)");
        foreach (var version in new[] { "normal", "purpose", "schema" })
        {
            await using var next = await OpenAsync(version, token);
            var stale = await Send(next, remembered, "Cedar", token);
            var current = Allows(await Discover(next, token), true);
            var fresh = await Send(next, current, "Cedar", token);
            Check(stale == (version == "schema" ? new Trace(1, "Error") : new Trace(1, "Cedar")));
            Check(fresh == (version == "normal" ? new Trace(1, "Cedar") : new Trace(0, "Stop")));
            Console.WriteLine($"{version,-11} {stale,-12} {fresh}");
        }
    }

    private static CancellationTokenSource Deadline() => new(TimeSpan.FromSeconds(20));

    private static void Check(bool passed)
    {
        if (!passed) throw new InvalidOperationException("Unexpected directory trace.");
    }
}
