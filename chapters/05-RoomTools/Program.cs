(string Name, Action Run)[] cases = [];
cases =
[
    ("default", Host.Binding), ("surface", Host.Surface),
    ("schema", Intervals.Schema), ("scope", Host.Scope),
    ("result", Host.Result), ("floor", Host.Floor),
    ("splits", Frames.Splits), ("boundaries", Frames.Boundaries),
    ("limits", Frames.Limits), ("publish", Publish),
    ("versions", Intervals.Versions), ("edges", Intervals.Edges)
];

string mode = args.Length == 0 ? "default" : args[0];
if (args.Length == 1 && mode == "probe")
{
    Host.Check(!System.Text.Json.JsonSerializer.IsReflectionEnabledByDefault);
    Replay();
    return 0;
}
if (args.Length > 1 || mode != "all" && !cases.Any(c => c.Name == mode))
{
    Console.Error.WriteLine("Unknown mode. See README.md.");
    return 2;
}
foreach (var test in cases)
    if (mode == "all" || mode == test.Name)
        test.Run();
return 0;

void Publish() => Contracts.Publish(Replay);

void Replay()
{
    foreach (var test in cases)
        if (test.Name != "publish") test.Run();
    Contracts.Metadata();
}
