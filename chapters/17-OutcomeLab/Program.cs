using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var cases = new (string Name, Action Run)[]
{
    ("default", Scoring.Starter),
    ("coverage", Scoring.Coverage),
    ("questions", Scoring.Questions),
    ("tools", Scoring.Tools),
    ("missing", Scoring.Missing),
    ("metric", Grading.Metric),
    ("calibrate", Grading.Calibrate),
    ("round", Grading.Round),
    ("release", Grading.Release),
    ("exercise", Scoring.Exercise),
    ("attempts", Trials.Attempts),
    ("discarded", Trials.Discarded),
    ("pairing", Trials.Pairing),
    ("bootstrap", Trials.Bootstrap),
    ("variants", Trials.Variants),
    ("audit", Audit.Inspect),
    ("order", Audit.Order),
    ("zero", Audit.Zero),
    ("paths", Audit.Paths),
    ("consent", Audit.Consent),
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
