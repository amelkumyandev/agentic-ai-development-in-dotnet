using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var cases = new (string Name, Action Run)[]
{
    ("default", Billing.Starter),
    ("workload", Billing.Workload),
    ("usage", Billing.Usage),
    ("rates", Billing.Rates),
    ("latency", Billing.Latency),
    ("queue", Billing.Queue),
    ("retries", Billing.Retries),
    ("zero", Billing.Zero),
    ("round", Billing.Round),
    ("exercise", Billing.Exercise),
    ("signals", Cascade.Signals),
    ("coverage", Cascade.Coverage),
    ("threshold", Cascade.Threshold),
    ("curve", Cascade.Curve),
    ("charges", Cascade.Charges),
    ("holdout", Cascade.Holdout),
    ("guard", Cascade.Guard),
    ("weights", OffPolicy.Weights),
    ("variance", OffPolicy.Variance),
    ("support", OffPolicy.Support),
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
