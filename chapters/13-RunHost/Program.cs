var cases = new Dictionary<string, Func<Task>>(StringComparer.Ordinal)
{
    ["default"] = Loopback.Starter,
    ["scope"] = Ownership.Scope,
    ["stream"] = Ownership.Stream,
    ["abort"] = Ownership.Abort,
    ["cleanup"] = Ownership.Cleanup,
    ["worker"] = Ownership.Worker,
    ["capacity"] = Ownership.Capacity,
    ["exercise"] = Loopback.Exercise,
    ["signals"] = Ownership.Signals,
    ["round"] = Ownership.Round,
    ["buffer"] = Pressure.Buffer,
    ["receipt"] = Pressure.Receipt,
    ["tenants"] = Fairness.Tenants,
    ["queue"] = Fairness.Queue,
    ["cancellation"] = Fairness.Cancellation,
    ["quota"] = Scale.Quota,
    ["starvation"] = Scale.Starvation,
    ["resume"] = Replay.Resume,
    ["expiry"] = Replay.Expiry,
    ["identity"] = Replay.Identity,
};

string mode = args.Length == 0 ? "default" : args.Single();
if (mode == "all")
{
    foreach (var run in cases.Values)
        await run();
}
else if (cases.TryGetValue(mode, out var selected))
    await selected();
else
    throw new ArgumentException("Unknown case. See README.md.");
