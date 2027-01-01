if (args is ["worker", ..])
{
    Lab.Worker(args);
    return;
}

var cases = new Dictionary<string, Action>(StringComparer.Ordinal)
{
    ["default"] = Desk.Starter,
    ["routes"] = Desk.Routes,
    ["plan"] = Desk.Plan,
    ["parallel"] = Desk.Parallel,
    ["handoff"] = Desk.Handoff,
    ["window"] = Desk.Window,
    ["cycle"] = Desk.Cycle,
    ["allowance"] = Desk.Allowance,
    ["owner"] = Desk.Owner,
    ["exercise"] = Desk.Exercise,
    ["card"] = Remote.Card,
    ["submit"] = Remote.Submit,
    ["cancel"] = Remote.Cancel,
    ["match"] = Remote.Match,
    ["cite"] = Remote.Cite,
    ["origins"] = Votes.Origins,
    ["majority"] = Votes.Majority,
    ["round"] = Votes.Round,
    ["race"] = Capacity.Race,
    ["settle"] = Capacity.Settle,
    ["processes"] = Lab.Processes,
    ["resolve"] = Lab.Resolve,
    ["withdraw"] = Lab.Withdraw,
    ["crash"] = Lab.Crash,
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
