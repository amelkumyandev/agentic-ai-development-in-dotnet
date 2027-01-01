using System.Collections.Concurrent;
using System.Diagnostics;

const string privateMarker = "SYNTHETIC-MEETING-TITLE";
using var source = new ActivitySource("Scheduling.RunTrace");
var spans = new ConcurrentQueue<SpanRecord>();
using var listener = new ActivityListener
{
    ShouldListenTo = candidate => candidate == source,
    Sample = (ref ActivityCreationOptions<ActivityContext> _) =>
        ActivitySamplingResult.AllDataAndRecorded,
    ActivityStopped = span =>
    {
        // Test the captured fields before writing anything to the console.
        EnsureSafe(span.OperationName);
        foreach (var tag in span.Tags)
        {
            EnsureSafe(tag.Key);
            EnsureSafe(tag.Value);
        }
        spans.Enqueue(new(span.TraceId, span.SpanId, span.ParentSpanId, span.OperationName,
            (string)span.GetTagItem("operation.id")!, (string)span.GetTagItem("result")!));
    }
};
ActivitySource.AddActivityListener(listener);

// Two requests have both sent a write before either can ask for its status.
var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
var first = RunAsync(new Request("M7", privateMarker), gate.Task);
var second = RunAsync(new Request("M8", privateMarker), gate.Task);
gate.SetResult();
await Task.WhenAll(first, second);

var snapshot = spans.ToArray();
if (snapshot.Length != 6 || snapshot.Select(s => s.Trace).Distinct().Count() != 2)
    throw new InvalidOperationException("Expected two independent traces.");
foreach (var op in new[] { "M7", "M8" })
{
    var root = snapshot.Single(s => s.Operation == op && s.Name == "run");
    var children = snapshot.Where(s => s.Trace == root.Trace && s.Parent == root.Id).ToArray();
    if (children.Length != 2 || children.Any(s => s.Operation != op) ||
        children[0].Name != "move" || children[0].Result != "reply-lost" ||
        children[1].Name != "lookup" || children[1].Result != "confirmed")
        throw new InvalidOperationException("Unexpected span sequence.");
    Console.WriteLine($"{op}  move={children[0].Result}  lookup={children[1].Result}");
}

// Reconstruct a partial view of the trace without the final observation.
var incomplete = snapshot.Where(s => s.Operation == "M7" && s.Name == "move");
if (Classify(incomplete) != "unknown" ||
    Classify(snapshot.Where(s => s.Operation == "M7")) != "confirmed")
    throw new InvalidOperationException("A missing observation was misclassified.");
Console.WriteLine("M7 without the lookup span = unknown");

try
{
    EnsureSafe(privateMarker);
    throw new InvalidOperationException("The marker check failed.");
}
catch (InvalidDataException)
{
    Console.WriteLine("Synthetic private marker rejected.");
}

CompareEvidence(snapshot);

static void CompareEvidence(SpanRecord[] captured)
{
    // Deliver the other request's lookup first, regardless of task order.
    var root = captured.Single(s => s.Name == "run" && s.Operation == "M7");
    var move = captured.Single(s => s.Name == "move" && s.Operation == "M7");
    var other = captured.Single(s => s.Name == "lookup" && s.Operation == "M8");
    var own = captured.Single(s => s.Name == "lookup" && s.Operation == "M7");

    string ForThisRun(IEnumerable<SpanRecord> rows) =>
        Classify(rows.Where(s => s.Operation == root.Operation &&
            s.Trace == root.Trace && s.Parent == root.Id));

    SpanRecord[] partial = [move, other];
    string unscoped = Classify(partial);
    string scoped = ForThisRun(partial);
    string settled = ForThisRun([.. partial, own]);
    if (unscoped != "confirmed" || scoped != "unknown" ||
        settled != "confirmed" ||
        ForThisRun([move, own with { Operation = "M8" }]) != "unknown" ||
        ForThisRun([move, own with { Trace = other.Trace }]) != "unknown" ||
        ForThisRun([move, own with { Parent = default }]) != "unknown")
        throw new InvalidOperationException("Wrong evidence attributed to M7.");

    Console.WriteLine($"M7 | any lookup={unscoped} | matching={scoped}" +
        $" | after M7 lookup={settled}");
}

async Task RunAsync(Request request, Task resume)
{
    using var run = Begin("run", request.Id, "finished");
    using (Begin("move", request.Id, "reply-lost")) { }
    await resume;
    using var lookup = Begin("lookup", request.Id, "confirmed");
}

Activity Begin(string name, string operation, string result)
{
    var span = source.StartActivity(name) ?? throw new InvalidOperationException("Listener missing.");
    span.SetTag("operation.id", operation);
    span.SetTag("result", result);
    return span;
}

static string Classify(IEnumerable<SpanRecord> records) =>
    records.SingleOrDefault(s => s.Name == "lookup")?.Result ?? "unknown";

static void EnsureSafe(string? field)
{
    if (field?.Contains(privateMarker, StringComparison.Ordinal) == true)
        throw new InvalidDataException("Sensitive fixture detected.");
}

record Request(string Id, string MeetingTitle);
record SpanRecord(ActivityTraceId Trace, ActivitySpanId Id, ActivitySpanId Parent,
    string Name, string Operation, string Result);
