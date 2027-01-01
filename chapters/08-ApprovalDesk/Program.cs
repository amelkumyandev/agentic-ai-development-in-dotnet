using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
(string Name, Action<string> Run)[] cases =
[
    ("default", Consent.Run), ("preview", Consent.Run),
    ("authority", Consent.Run), ("window", Consent.Run),
    ("outcomes", Consent.Run), ("replay", Consent.Run),
    ("audit", Consent.Run), ("exercise", Consent.Run), ("round", Consent.Run),
    ("race", Store.Run), ("token", Store.Run), ("sql", Store.Run),
    ("conflict", Store.Run), ("recovery", Store.Run),
    ("pairs", Delegation.Run), ("batch", Delegation.Run),
    ("lab", RouteLab.Run), ("trace", RouteLab.Run), ("switchroom", RouteLab.Run)
];

string mode = args.Length == 0 ? "default" : args[0];
if (args.Length > 1 || mode is not ("all" or "portable") && !cases.Any(c => c.Name == mode))
{
    Console.Error.WriteLine("Unknown mode. See README.md.");
    return 2;
}

foreach (var test in cases)
    if (test.Name == mode || mode == "all" || mode == "portable" && test.Name != "sql")
        test.Run(test.Name);
return 0;
