// No network or account is needed. Each case starts with fresh records.
(string Name, Action Run)[] cases =
[
    ("default", Loop.Guards), ("trace", Loop.Trace),
    ("scope", Loop.Scope), ("revise", Loop.Revise),
    ("cancel", Loop.Cancel), ("routes", Loop.Routes),
    ("correct", Loop.Correct), ("graph", Plans.Graph),
    ("beam", Plans.Beam), ("repair", Plans.Repair),
    ("tree", Policies.Tree), ("lab", Policies.Lab)
];

string mode = args.Length == 0 ? "default" : args[0];
if (args.Length > 1 || mode != "all" && !cases.Any(c => c.Name == mode))
{
    Console.Error.WriteLine("Unknown mode. See README.md.");
    return 2;
}
foreach (var test in cases)
    if (mode == "all" || mode == test.Name)
        test.Run();
return 0;
