// All decisions and failures are scripted. The framework and its tools run locally.
(string Name, Func<Task> Run)[] cases =
[
    ("default", Routes.Lifetime), ("direct", Routes.Direct),
    ("messages", Routes.Messages), ("middleware", Routes.Middleware),
    ("exercise", Routes.Exercise), ("round", Routes.Round),
    ("order", Attempts.Order), ("repeat", Attempts.Repeat),
    ("capacity", Attempts.Capacity), ("deadline", Attempts.Deadline),
    ("keys", () => RunSync(Proposals.Keys)), ("recheck", () => RunSync(Proposals.Recheck)),
    ("critique", () => RunSync(Proposals.Critique)), ("repair", () => RunSync(Proposals.Repair))
];

string mode = args.Length == 0 ? "default" : args[0];
if (args.Length > 1 || mode != "all" && !cases.Any(c => c.Name == mode))
{
    Console.Error.WriteLine("Unknown mode. See README.md.");
    return 2;
}
foreach (var test in cases)
    if (mode == "all" || mode == test.Name)
        await test.Run();
return 0;

static Task RunSync(Action run)
{
    run();
    return Task.CompletedTask;
}
