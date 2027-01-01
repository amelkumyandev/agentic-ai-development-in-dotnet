using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
if (args is ["--resume", var folder])
{
    Sessions.Resume(folder);
    return 0;
}

(string Name, Action<string> Run)[] cases =
[
    ("default", Comparison.Run), ("consent", Comparison.Run),
    ("scope", Comparison.Run), ("precedence", Comparison.Run),
    ("restart", Sessions.Run), ("isolate", Sessions.Run),
    ("expiry", Sessions.Run), ("exercise", Sessions.Run),
    ("payload", Sessions.Run), ("round", Sessions.Run),
    ("effective", History.Run), ("asof", History.Run),
    ("order", History.Run), ("sql", History.Run),
    ("business", History.Run), ("copies", Derived.Run),
    ("delayed", Derived.Run), ("request", Derived.Run),
    ("roots", Derived.Run), ("retract", Derived.Run)
];

string mode = args.Length == 0 ? "default" : args[0];
if (args.Length > 1 || mode is not ("portable" or "all")
    && !cases.Any(c => c.Name == mode))
{
    Console.Error.WriteLine("Unknown mode. See README.md.");
    return 2;
}

foreach (var test in cases)
    if (mode == test.Name || mode == "all" ||
        mode == "portable" && test.Name != "sql")
        test.Run(test.Name);
return 0;
