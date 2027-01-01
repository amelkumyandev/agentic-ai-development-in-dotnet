using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var cases = new (string Name, Action Run)[]
{
    ("default", Release.Starter),
    ("versions", Release.Versions),
    ("build", Release.Build),
    ("path", Release.Path),
    ("expiry", Release.Expiry),
    ("shadow", Release.Shadow),
    ("exposure", Release.Exposure),
    ("rollback", Release.Rollback),
    ("exercise", Release.Exercise),
    ("round", Release.Round),
    ("diagnose", Studies.Diagnose),
    ("facts", Studies.Facts),
    ("tuning", Studies.Tuning),
    ("leakage", Studies.Leakage),
    ("bundle", Studies.Bundle),
    ("canary", Studies.Canary),
    ("stop", Studies.Stop),
    ("recheck", Studies.Recheck),
    ("probes", Studies.Probes),
    ("resume", Studies.Resume),
    ("order", Lab.Order),
    ("mix", Lab.Mix),
    ("router", Lab.Router),
    ("finish", Finish.Run),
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
        item.Run();
