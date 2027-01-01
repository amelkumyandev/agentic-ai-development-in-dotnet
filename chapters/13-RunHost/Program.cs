using System.Net;

// The slow request stays active while a second reader arrives.
await Exercise(args, limit: 2);
await Exercise(args, limit: 1);

static async Task Exercise(string[] args, int limit)
{
    var builder = WebApplication.CreateBuilder(args);
    builder.Logging.ClearProviders();
    builder.WebHost.ConfigureKestrel(server => server.Listen(IPAddress.Loopback, 0));
    builder.Services.AddScoped<Run>();
    await using var app = builder.Build();
    using var capacity = new SemaphoreSlim(limit, limit);
    using var stop = new CancellationTokenSource(TimeSpan.FromSeconds(20));
    var released = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

    app.MapGet("/run/{mode}", async (HttpContext context, string mode, Run run) =>
    {
        var response = context.Response;
        if (!capacity.Wait(0))
        {
            response.StatusCode = StatusCodes.Status429TooManyRequests;
            return;
        }

        var aborted = context.RequestAborted;
        using var work = CancellationTokenSource.CreateLinkedTokenSource(aborted, stop.Token);
        bool cancelled = false;
        try
        {
            response.ContentType = "text/plain";
            await Send("Reading");
            if (mode == "slow")
                await Task.Delay(Timeout.InfiniteTimeSpan, work.Token);
            await Send("Found Birch");
            await Send("Read complete");
        }
        catch (OperationCanceledException) when (aborted.IsCancellationRequested)
        {
            cancelled = true;
        }
        finally
        {
            capacity.Release();
            if (mode == "slow")
                released.TrySetResult(cancelled && run.Sequence == 1);
        }

        async Task Send(string text)
        {
            await response.WriteAsync($"{run.Id} {++run.Sequence} {text}\n", work.Token);
            await response.Body.FlushAsync(work.Token);
        }
    });

    await app.StartAsync(stop.Token);
    try
    {
        // Closing an unfinished HTTP/1.1 response should disconnect immediately.
        using var handler = new SocketsHttpHandler { UseProxy = false, MaxResponseDrainSize = 0 };
        using var client = new HttpClient(handler) { BaseAddress = new Uri(app.Urls.Single()) };
        string cancelledId;
        using (var slow = await client.GetAsync("/run/slow", HttpCompletionOption.ResponseHeadersRead, stop.Token))
        {
            slow.EnsureSuccessStatusCode();
            using var reader = new StreamReader(await slow.Content.ReadAsStreamAsync(stop.Token));
            string? first = await reader.ReadLineAsync(stop.Token);
            if (first is null || !first.EndsWith(" 1 Reading", StringComparison.Ordinal))
                throw new InvalidOperationException("Missing progress.");
            cancelledId = first.Split(' ')[0];
            using var busy = await client.GetAsync("/run/normal", stop.Token);
            await Comparison.CheckOverlap(busy, cancelledId, limit, stop.Token);
            Console.WriteLine("Closing the slow reader.");
        }

        if (!await released.Task.WaitAsync(stop.Token))
            throw new InvalidOperationException("Expected cancellation before success.");
        Console.WriteLine("Read cancelled. Capacity released.");

        string[] events = (await client.GetStringAsync("/run/normal", stop.Token))
            .Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Comparison.CheckRead(events, cancelledId);
        foreach (string line in events)
            Console.WriteLine(line);
    }
    finally
    {
        await stop.CancelAsync();
        await app.StopAsync();
    }
}

sealed class Run
{
    public string Id { get; } = Guid.NewGuid().ToString("N");
    public int Sequence { get; set; }
}
