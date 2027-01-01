using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var cases = new (string Name, Func<Task> Run)[]
{
    ("default", Investigation.Starter),
    ("identity", Investigation.Identity),
    ("listener", Investigation.Listener),
    ("telemetry", Investigation.Telemetry),
    ("privacy", () => Sync(Investigation.Privacy)),
    ("metrics", Investigation.Metrics),
    ("retries", () => Sync(Investigation.Retries)),
    ("rerun", () => Sync(Investigation.Rerun)),
    ("diagnosis", () => Sync(Investigation.Diagnosis)),
    ("exercise", Investigation.Exercise),
    ("capture", () => Sync(Replay.Capture)),
    ("gaps", () => Sync(Replay.Gaps)),
    ("fidelity", () => Sync(Replay.Fidelity)),
    ("recompute", () => Sync(Replay.Recompute)),
    ("intervene", () => Sync(Replay.Intervene)),
    ("causes", () => Sync(Replay.Causes)),
    ("links", () => Sync(Timing.Links)),
    ("waits", () => Sync(Timing.Waits)),
    ("overlap", () => Sync(Timing.Overlap)),
    ("round", () => Sync(Timing.Round)),
};
string mode = args.Length switch
{
    0 => "default",
    1 => args[0],
    _ => throw new ArgumentException("Choose one case or all.")
};
if (mode != "all" && !cases.Any(x => x.Name == mode))
    throw new ArgumentException("Unknown case: " + mode);
foreach (var item in cases)
    if (mode == "all" || item.Name == mode)
        await item.Run();

static Task Sync(Action run)
{
    run();
    return Task.CompletedTask;
}
