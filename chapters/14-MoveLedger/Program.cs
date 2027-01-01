if (args is ["child", ..])
{
    Outbox.Child(args);
    return;
}

var cases = new Dictionary<string, Action>(StringComparer.Ordinal)
{
    ["default"] = Comparison.Starter,
    ["version"] = Comparison.Version,
    ["room"] = Comparison.Room,
    ["key"] = Comparison.Key,
    ["exercise"] = Comparison.Exercise,
    ["loss"] = Comparison.Loss,
    ["pending"] = Comparison.Pending,
    ["consent"] = Comparison.Consent,
    ["report"] = Comparison.Report,
    ["round"] = Comparison.Round,
    ["publish"] = Outbox.Publish,
    ["rollback"] = Outbox.Rollback,
    ["relay"] = Outbox.Relay,
    ["inbox"] = Outbox.Inbox,
    ["duplicate"] = Outbox.Duplicate,
    ["batch"] = Partition.Batch,
    ["identity"] = Partition.Identity,
    ["reverse"] = Ordering.Reverse,
    ["gap"] = Ordering.Gap,
    ["history"] = Ordering.History,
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
