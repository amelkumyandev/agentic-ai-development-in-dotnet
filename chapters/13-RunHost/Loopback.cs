using System.Net;

sealed class Run
{
    public string Id { get; } = Guid.NewGuid().ToString("N");
    public int Sequence { get; set; }
}

static class Loopback
{
    enum Reason { Unexpected, Disconnect, Deadline }

    public static async Task Starter()
    {
        await Check(2, false, true);
        await Check(1, false, true);
    }

    public static async Task Exercise()
    {
        foreach (int limit in new[] { 2, 1 })
        {
            var closed = await Check(limit, false, false);
            var timed = await Check(limit, true, false);
            Console.WriteLine($"Slots {limit} | linked Stop/Stop | " +
                $"sources {closed}/{timed}");
        }
        Console.WriteLine("All four | one slow event, fresh read 1 2 3");
    }

    static async Task<Reason> Check(int limit, bool expire, bool verbose)
    {
        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.ConfigureKestrel(k =>
            k.Listen(IPAddress.Loopback, 0));
        builder.Services.AddScoped<Run>();
        await using var app = builder.Build();
        using var capacity = new SemaphoreSlim(limit, limit);
        using var stop = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        using var deadline = new CancellationTokenSource();
        var released = new TaskCompletionSource<Reason>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        app.MapGet("/run/{mode}", async (HttpContext ctx, string mode, Run run) =>
        {
            var response = ctx.Response;
            if (!capacity.Wait(0))
            {
                response.StatusCode = StatusCodes.Status429TooManyRequests;
                return;
            }

            var aborted = ctx.RequestAborted;
            var clock = mode == "slow" ? deadline.Token : CancellationToken.None;
            var reason = Reason.Unexpected;
            CancellationToken linked = default;
            try
            {
                using var work = CancellationTokenSource
                    .CreateLinkedTokenSource(aborted, clock, stop.Token);
                linked = work.Token;
                response.ContentType = "text/plain";
                await Send("Reading");
                if (mode == "slow")
                    await Task.Delay(Timeout.InfiniteTimeSpan, work.Token);
                await Send("Found Birch");
                await Send("Read complete");

                async Task Send(string text)
                {
                    string line = $"{run.Id} {++run.Sequence} {text}\n";
                    await response.WriteAsync(line, work.Token);
                    await response.Body.FlushAsync(work.Token);
                }
            }
            catch (OperationCanceledException) when (aborted.IsCancellationRequested)
            {
                reason = Reason.Disconnect;
            }
            catch (OperationCanceledException) when (clock.IsCancellationRequested)
            {
                reason = Reason.Deadline;
            }
            finally
            {
                capacity.Release();
                if (mode == "slow")
                    released.TrySetResult(linked.IsCancellationRequested &&
                        run.Sequence == 1
                        ? reason : Reason.Unexpected);
            }
        });

        await app.StartAsync(stop.Token);
        try
        {
            using var handler = new SocketsHttpHandler
            {
                UseProxy = false, MaxResponseDrainSize = 0
            };
            using var client = new HttpClient(handler)
            {
                BaseAddress = new Uri(app.Urls.Single())
            };
            string cancelledId;
            using (var slow = await client.GetAsync("/run/slow",
                HttpCompletionOption.ResponseHeadersRead, stop.Token))
            {
                slow.EnsureSuccessStatusCode();
                using var reader = new StreamReader(
                    await slow.Content.ReadAsStreamAsync(stop.Token));
                string? first = await reader.ReadLineAsync(stop.Token);
                if (first is null || !first.EndsWith(" 1 Reading",
                    StringComparison.Ordinal))
                    throw new InvalidOperationException("Missing progress.");
                cancelledId = first.Split(' ')[0];
                using var busy = await client.GetAsync("/run/normal", stop.Token);
                await Comparison.CheckOverlap(busy, cancelledId, limit,
                    stop.Token, verbose);
                if (expire)
                {
                    deadline.CancelAfter(TimeSpan.Zero);
                    await released.Task.WaitAsync(stop.Token);
                }
                else if (verbose)
                    Console.WriteLine("Closing the slow reader.");
            }

            var observed = await released.Task.WaitAsync(stop.Token);
            if (observed != (expire ? Reason.Deadline : Reason.Disconnect))
                throw new InvalidOperationException("Wrong cancellation.");
            if (verbose)
                Console.WriteLine("Read cancelled. Capacity released.");

            string body = await client.GetStringAsync("/run/normal", stop.Token);
            string[] events = body.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            Comparison.CheckRead(events, cancelledId);
            if (verbose)
                foreach (string line in events)
                    Console.WriteLine(line);
            return observed;
        }
        finally
        {
            await stop.CancelAsync();
            await app.StopAsync();
        }
    }
}
