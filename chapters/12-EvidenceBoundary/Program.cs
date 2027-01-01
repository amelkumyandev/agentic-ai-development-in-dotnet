var cases = new (string Name, Action Run)[]
{
    ("default", Boundary.Starter),
    ("channel", Boundary.Channel),
    ("summary", Boundary.Summary),
    ("menu", Boundary.Menu),
    ("shape", Contract.Shape),
    ("policy", Contract.Policy),
    ("change", Contract.Change),
    ("effects", Contract.Effects),
    ("exercise", Boundary.Exercise),
    ("round", Boundary.Round),
    ("flow", Delivery.Flow),
    ("split", Delivery.Split),
    ("bind", Delivery.Bind),
    ("origins", Delivery.Origins),
    ("counts", Inference.Counts),
    ("limit", Inference.Limit),
    ("roots", EvidenceLab.Roots),
    ("query", EvidenceLab.Query),
    ("withdraw", EvidenceLab.Withdraw),
    ("worlds", EvidenceLab.Worlds),
};

var selection = args switch
{
    [] => "default",
    [var name] => name,
    _ => throw new ArgumentException("Choose one case or all.")
};
var ran = false;
foreach (var (name, run) in cases)
{
    if (selection != "all" && name != selection)
        continue;
    run();
    ran = true;
}
if (!ran)
    throw new ArgumentException($"Unknown case: {selection}");
