using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
(string Name, Action<string> Run)[] cases =
[
    ("default", Comparison.Run), ("dates", Comparison.Run),
    ("chunk", Evidence.Run), ("literal", Comparison.Run),
    ("cutoff", Comparison.Run), ("exercise", Comparison.Run),
    ("deliver", Evidence.Run), ("cite", Evidence.Run),
    ("judge", Evidence.Run), ("round", Comparison.Run),
    ("exact", GraphStudy.Run), ("graph", GraphStudy.Run),
    ("effort", GraphStudy.Run), ("relevance", GraphStudy.Run),
    ("fusion", Fusion.Run), ("duplicate", Fusion.Run),
    ("rerank", Fusion.Run), ("narrow", FollowUp.Run),
    ("contradict", FollowUp.Run), ("trace", FollowUp.Run)
];

string mode = args.Length == 0 ? "default" : args[0];
if (args.Length > 1 || mode is not ("all" or "measure") && !cases.Any(c => c.Name == mode))
{
    Console.Error.WriteLine("Unknown mode. See README.md.");
    return 2;
}

if (mode == "measure") GraphStudy.Run(mode);
else foreach (var test in cases)
    if (test.Name == mode || mode == "all") test.Run(test.Name);
return 0;
