using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
(string Name, Action<string> Run)[] cases =
[
    ("default", Comparison.Run), ("drift", Comparison.Run),
    ("window", Comparison.Run), ("source", Comparison.Run),
    ("exercise", Ledger.Run), ("revision", Ledger.Run),
    ("request", Ledger.Run), ("dispatch", Ledger.Run),
    ("pairs", Ledger.Run), ("round", Ledger.Run),
    ("hops", Lookup.Run), ("interval", Lookup.Run),
    ("budget", Lookup.Run), ("compress", Lookup.Run),
    ("reopen", Lookup.Run), ("position", Ledger.Run),
    ("replay", Claims.Run), ("support", Claims.Run),
    ("roots", Claims.Run), ("withdraw", Claims.Run)
];

string mode = args.Length == 0 ? "default" : args[0];
if (args.Length > 1 || mode != "all" && !cases.Any(c => c.Name == mode))
{
    Console.Error.WriteLine("Unknown mode. See README.md.");
    return 2;
}
foreach (var test in cases)
    if (test.Name == mode || mode == "all") test.Run(test.Name);
return 0;
