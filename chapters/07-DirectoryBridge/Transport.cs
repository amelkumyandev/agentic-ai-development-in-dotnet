using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

internal static class Transport
{
    private const string Inventory = "Cedar / 2026-12-23 / digital board, whiteboard";

    public static async Task RunAsync(string mode)
    {
        switch (mode)
        {
            case "transport": await CompareAsync(); break;
            case "streams": Frames(); break;
            case "timeout": await DeadlinesAsync(); break;
            default: throw new ArgumentOutOfRangeException(nameof(mode));
        }
    }

    private static string Text(CallToolResult result) =>
        result.IsError != true && result.Content is [TextContentBlock text]
            ? text.Text : throw new InvalidOperationException("Expected one reply.");

    // The SDK sends real request messages. This handler never opens a socket.
    private sealed class Endpoint(bool deny) : HttpMessageHandler
    {
        public int Calls { get; private set; }
        public int Reads { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken token)
        {
            if (request.Method != HttpMethod.Post || request.Content is null)
                throw new InvalidOperationException("Expected a POST.");
            var body = await request.Content.ReadFromJsonAsync<JsonElement>(token);
            var id = body.GetProperty("id");
            var method = body.GetProperty("method").GetString();
            if (method == "server/discover")
                return Reply(id, new
                {
                    supportedVersions = new[] { "2026-07-28" },
                    capabilities = new { tools = new { } }
                });

            var args = body.GetProperty("params");
            var room = args.GetProperty("arguments").GetProperty("room");
            if (method != "tools/call" || room.GetString() != "Cedar"
                || args.GetProperty("name").GetString() != "inventory")
                throw new InvalidOperationException("Unexpected request.");
            Calls++;
            if (deny) return new(HttpStatusCode.Forbidden);
            Reads++;
            var block = new { type = "text", text = Inventory };
            return Reply(id, new { content = new[] { block } });
        }

        private static HttpResponseMessage Reply(JsonElement id, object result) =>
            new(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(new { jsonrpc = "2.0", id, result })
            };
    }

    private static async Task CompareAsync()
    {
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        var token = limit.Token;
        int sent = 0;
        await using (var child = await Program.OpenAsync("normal", token))
        {
            sent++;
            if (Text(await Program.CallAsync(child, "Cedar", token)) != Inventory)
                throw new InvalidOperationException("Unexpected child reply.");
        }
        Console.WriteLine("inventory(Cedar)             calls   result");
        Console.WriteLine($"stdio child                    {sent}     Cedar");
        foreach (bool deny in new[] { false, true })
        {
            var endpoint = new Endpoint(deny);
            using var http = new HttpClient(endpoint);
            await using var transport = new HttpClientTransport(new()
            {
                Endpoint = new Uri("https://directory.invalid/mcp"),
                TransportMode = HttpTransportMode.StreamableHttp
            }, http);
            await using var client = await McpClient.CreateAsync(transport,
                cancellationToken: token);
            string reply;
            try { reply = Text(await Program.CallAsync(client, "Cedar", token)); }
            catch (HttpRequestException ex)
                when (ex.StatusCode == HttpStatusCode.Forbidden)
            {
                reply = "403";
            }
            if (endpoint.Calls != 1 || endpoint.Reads != (deny ? 0 : 1)
                || reply != (deny ? "403" : Inventory))
                throw new InvalidOperationException("Check the HTTP trace.");
            string outcome = deny ? reply : "Cedar";
            string label = deny ? "HTTP deny" : "HTTP allow";
            Console.WriteLine($"{label,-30} {endpoint.Calls}     {outcome}  " +
                $"reads {endpoint.Reads}");
        }
        Console.WriteLine("HTTP endpoint simulated. No sockets.");
    }

    // This strict line reader is a teaching fixture, not the SDK parser.
    private static (string Result, int Logs) Inspect(bool split, bool noisy)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        if (noisy) (split ? error : output).WriteLine("opening Cedar");
        output.WriteLine("""{"jsonrpc":"2.0","id":7,"result":{}}""");

        using var reader = new StringReader(output.ToString());
        int logs = error.ToString().Length == 0 ? 0 : 1;
        try
        {
            using var frame = JsonDocument.Parse(reader.ReadLine()!);
            int id = frame.RootElement.GetProperty("id").GetInt32();
            return ($"id={id}", logs);
        }
        catch (JsonException) { return ("Invalid", logs); }
    }

    private static void Frames()
    {
        Console.WriteLine("First output line    mixed/logs    split/logs");
        foreach (bool noisy in new[] { false, true })
        {
            var mixed = Inspect(false, noisy);
            var split = Inspect(true, noisy);
            if (mixed != (noisy ? "Invalid" : "id=7", 0)
                || split != ("id=7", noisy ? 1 : 0))
                throw new InvalidOperationException("Unexpected stream contents.");
            string label = noisy ? "log before reply" : "quiet";
            string left = $"{mixed.Result}/{mixed.Logs}";
            Console.WriteLine($"{label,-20} {left,-13} {split.Result}/{split.Logs}");
        }
        Console.WriteLine("Logs count diagnostics on the error stream only.");
    }

    // Only the timeout child exposes these test controls. No sleeps or polling.
    public static async Task ServeTimeoutAsync()
    {
        const TaskCreationOptions policy =
            TaskCreationOptions.RunContinuationsAsynchronously;
        var entered = new TaskCompletionSource(policy);
        var release = new TaskCompletionSource(policy);
        var done = new TaskCompletionSource<int>(policy);

        async Task<string> Read(string room, CancellationToken token)
        {
            if (room != "Cedar") throw new ArgumentOutOfRangeException(nameof(room));
            entered.SetResult();
            int reads = 0;
            try
            {
                await release.Task.WaitAsync(token);
                reads++;
                return Inventory;
            }
            finally { done.SetResult(reads); }
        }

        async Task<string> Probe(string step, CancellationToken token)
        {
            await entered.Task.WaitAsync(token);
            if (step == "entered") return "Ready";
            if (step == "release") release.SetResult();
            return (await done.Task.WaitAsync(token)).ToString();
        }

        var options = new McpServerOptions
        {
            ServerInfo = new() { Name = "BookDirectory", Version = "1.0" },
            ToolCollection =
            [
                McpServerTool.Create(Read, new() { Name = "inventory" }),
                McpServerTool.Create(Probe, new() { Name = "probe" })
            ]
        };
        await using var server = McpServer.Create(new StdioServerTransport(options),
            options);
        await server.RunAsync();
    }

    private static async Task<(string, string)> TrialAsync(bool late, bool pass)
    {
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        var stop = limit.Token;
        await using var client = await Program.OpenAsync("timeout", stop);
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(stop);
        async Task<string> Probe(string step) => Text(await client.CallToolAsync(
            "probe", new Dictionary<string, object?> { ["step"] = step },
            cancellationToken: stop));

        var call = Program.CallAsync(client, "Cedar", pass ? deadline.Token : stop);
        if (await Probe("entered") != "Ready") throw new InvalidOperationException();
        var wait = call.WaitAsync(deadline.Token);
        if (late) deadline.Cancel();
        else await Probe("release");
        string reply;
        try { reply = Text(await wait); }
        catch (OperationCanceledException)
            when (late && !stop.IsCancellationRequested)
        {
            reply = "Late";
        }

        // Confirm remote cancellation before allowing the paused read to resume.
        if (late && pass) await Probe("done");
        string reads = await Probe(late ? "release" : "done");
        if (late)
        {
            try
            {
                var discarded = await call;
                if (pass || Text(discarded) != Inventory)
                    throw new InvalidOperationException("Unexpected late reply.");
            }
            catch (OperationCanceledException)
                when (pass && !stop.IsCancellationRequested)
            {
                // The original call was canceled as well as the local wait.
            }
        }
        if (reply != (late ? "Late" : Inventory)
            || reads != (late && pass ? "0" : "1"))
            throw new InvalidOperationException("Unexpected reply or read count.");
        return (late ? reply : "Cedar", reads);
    }

    private static async Task DeadlinesAsync()
    {
        Console.WriteLine("Deadline        wait only       pass token   reply/reads");
        foreach (bool late in new[] { false, true })
        {
            var (first, a) = await TrialAsync(late, false);
            var (second, b) = await TrialAsync(late, true);
            string when = late ? "while paused" : "none";
            string left = $"{first}/{a}";
            Console.WriteLine($"{when,-15} {left,-15} {second}/{b}");
        }
        Console.WriteLine("One child per trial. Read counts come from the child.");
    }
}
