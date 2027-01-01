using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

// A2A 1.0 JSON-RPC subset. Only the scripted task branch is exercised.
// No network, authentication, streaming or production protocol adapter.
static partial class Remote
{
    const string Discovery =
        "https://research.invalid/.well-known/agent-card.json";
    const string Endpoint = "https://research.invalid/a2a";
    const string Other = "https://elsewhere.invalid/a2a";
    const string Question =
        "D1 Birch 2026-09-10T13:00:00Z. Check Digital. Cite records.";
    const string Working = "TASK_STATE_WORKING";
    const string Complete = "TASK_STATE_COMPLETED";
    const string Canceled = "TASK_STATE_CANCELED";

    sealed record Interface(string Url, string ProtocolBinding,
        string ProtocolVersion);
    sealed record AgentCard(Interface[] SupportedInterfaces);
    sealed record Part(string Text);
    sealed record Artifact(string ArtifactId, Part[] Parts);
    sealed record Status(string State);
    sealed record Job(string Id, string ContextId, Status Status,
        Artifact[]? Artifacts = null);

    static readonly JsonSerializerOptions Json =
        new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = false,
        AllowDuplicateProperties = false
    };

    static void Require(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Remote failure");
    }

    sealed class Caller(Desk desk) : IDisposable
    {
        readonly HttpClient http = new(desk)
        {
            MaxResponseContentBufferSize = 4096,
            Timeout = TimeSpan.FromSeconds(5)
        };
        int requests;
        bool sent;
        public void Dispose() => http.Dispose();

        async Task<JsonElement> Exchange(string url, object? body)
        {
            if (++requests > 4)
                throw new InvalidOperationException("HTTP budget spent.");
            var method = body is null ? HttpMethod.Get : HttpMethod.Post;
            using var request = new HttpRequestMessage(method, url);
            request.Headers.Add("A2A-Version", "1.0");
            if (body is not null)
                request.Content = JsonContent.Create(body);
            using var reply = await http.SendAsync(request);
            reply.EnsureSuccessStatusCode();
            byte[] bytes = await reply.Content.ReadAsByteArrayAsync();
            return JsonSerializer.Deserialize<JsonElement>(bytes, Json);
        }

        public async Task<string?> Resolve(bool pin)
        {
            var raw = await Exchange(Discovery, null);
            var card = raw.Deserialize<AgentCard>(Json);
            if (card?.SupportedInterfaces is not [var route] ||
                route is not { ProtocolBinding: "JSONRPC",
                               ProtocolVersion: "1.0" }) return null;
            return !pin || route.Url == Endpoint ? route.Url : null;
        }

        async Task<Job?> Call(string url, string method, object args)
        {
            string id = $"R{requests + 1}";
            var rpc = new { jsonrpc = "2.0", id, method, @params = args };
            var reply = await Exchange(url, rpc);
            Require(reply.GetProperty("jsonrpc").GetString() == "2.0" &&
                    reply.GetProperty("id").GetString() == id);
            if (reply.TryGetProperty("error", out _)) return null;
            var result = reply.GetProperty("result");
            if (method == "SendMessage")
                result = result.GetProperty("task");
            return result.Deserialize<Job>(Json);
        }

        public async Task<Job?> Start(bool pin = true)
        {
            if (sent) return null;
            var url = await Resolve(pin);
            if (url is null) return null;
            sent = true;
            var message = new
            {
                role = "ROLE_USER", messageId = "Q1",
                parts = new[] { new Part(Question) }
            };
            var configuration = new { returnImmediately = true };
            return await Call(url, "SendMessage",
                new { message, configuration });
        }

        public Task<Job?> Read(Job job) =>
            Call(Endpoint, "GetTask", new { job.Id });

        public Task<Job?> Stop(Job job) =>
            Call(Endpoint, "CancelTask", new { job.Id });
    }

    // This handler is the entire transport. Calls are serialized.
    sealed class Desk(string route = Endpoint, bool immediate = false,
        bool winsRace = false) : HttpMessageHandler
    {
        public List<string> Calls { get; } = [];
        public string? Recipient { get; private set; }
        public Job? Current { get; private set; }

        static HttpResponseMessage Reply(object body) =>
            new(HttpStatusCode.OK) { Content = JsonContent.Create(body) };

        HttpResponseMessage Describe()
        {
            Calls.Add("card");
            return Reply(new
            {
                name = "Room research", description = "Check equipment",
                version = "3", capabilities = new { },
                supportedInterfaces = new[]
                {
                    new Interface(route, "JSONRPC", "1.0")
                },
                defaultInputModes = new[] { "text/plain" },
                defaultOutputModes = new[] { "text/plain" },
                skills = new[] { new { id = "board", name = "Board",
                    description = "Look up a board", tags = new[] { "room" }
                } }
            });
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            var url = request.RequestUri?.AbsoluteUri;
            Require(request.Headers.GetValues("A2A-Version").Single()
                == "1.0");
            if (request.Method == HttpMethod.Get && url == Discovery)
                return Describe();
            Require(request.Method == HttpMethod.Post && url == route);
            var bytes = await request.Content!.ReadAsByteArrayAsync(token);
            var rpc = JsonSerializer.Deserialize<JsonElement>(bytes, Json);
            Require(rpc.GetProperty("jsonrpc").GetString() == "2.0");
            string id = rpc.GetProperty("id").GetString()!;
            Require(id == $"R{Calls.Count + 1}");
            string method = rpc.GetProperty("method").GetString()!;
            var args = rpc.GetProperty("params");
            Calls.Add(method);
            object result;
            if (method == "SendMessage")
            {
                var message = args.GetProperty("message");
                Require(message.GetProperty("role").GetString() ==
                    "ROLE_USER");
                Require(message.GetProperty("messageId").GetString()
                    == "Q1");
                Require(message.GetProperty("parts").Deserialize<Part[]>(
                    Json) is [{ Text: Question }]);
                Require(args.GetProperty("configuration")
                    .GetProperty("returnImmediately").GetBoolean());
                Recipient = url;
                Current = new("T7", "C1", new(Working));
                if (immediate) Finish();
                result = new { task = Current };
            }
            else
            {
                Require(Current != null && Current.Id ==
                    args.GetProperty("id").GetString());
                if (method == "CancelTask" && winsRace)
                {
                    Finish();
                    var error = new { code = -32002,
                        message = "Task cannot be canceled" };
                    return Reply(new { jsonrpc = "2.0", id, error });
                }
                if (method == "CancelTask")
                    Current = Current! with { Status = new(Canceled) };
                else if (method == "GetTask") Finish();
                else throw new InvalidOperationException("Unknown method");
                result = Current!;
            }
            return Reply(new { jsonrpc = "2.0", id, result });
        }

        public void Finish()
        {
            if (Current is not { Status.State: Working } job) return;
            Artifact note = new("A1", [new("minutes-23"),
                new("directory-31")]);
            Current = job with
            {
                Status = new(Complete), Artifacts = [note]
            };
        }
    }
}
