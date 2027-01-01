if (args is ["worker", ..])
{
    Crash.Worker(args);
    return;
}

var cases = new Dictionary<string, Action>(StringComparer.Ordinal)
{
    ["default"] = Scenarios.Starter,
    ["state"] = Scenarios.State,
    ["checkpoint"] = Scenarios.Checkpoint,
    ["receipts"] = Scenarios.Receipts,
    ["conflict"] = Scenarios.Conflict,
    ["wait"] = Scenarios.Wait,
    ["consent"] = Scenarios.Consent,
    ["schema"] = Scenarios.Schema,
    ["exercise"] = Scenarios.Exercise,
    ["choice"] = Scenarios.Choice,
    ["clock"] = Replay.Clock,
    ["activity"] = Replay.Activity,
    ["lease"] = Fences.Lease,
    ["targets"] = Fences.Targets,
    ["round"] = Fences.Round,
    ["restore"] = Saga.Restore,
    ["compensate"] = Saga.Compensate,
    ["race"] = Decisions.Race,
    ["duplicate"] = Decisions.Duplicate,
    ["orders"] = Decisions.Orders,
};

string mode = args.Length == 0 ? "default" : args.Single();
if (mode == "all")
{
    foreach (var run in cases.Values) run();
}
else if (cases.TryGetValue(mode, out var selected))
    selected();
else
    throw new ArgumentException("Unknown case. See README.md.");
