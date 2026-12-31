using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
// All times, prices and token counts are invented inputs. Nothing is timed or billed.
var offered = new[] { new Arrival("A", 0), new Arrival("B", 10), new Arrival("C", 20) };
var price = new Price(InputPerThousand: 1m, OutputPerThousand: 2m);
var fixedRoute = new[]
{
    new Trial("A", 50, Outcome.Correct, [new(100, 10)]),
    new Trial("B", 80, Outcome.Correct, [new(100, 10)]),
    new Trial("C", 130, Outcome.Timeout, [new(100, 10), new(100, 10)])
};
var adaptive = new[]
{
    new Trial("A", 40, Outcome.Correct, [new(50, 10)]),
    new Trial("B", 100, Outcome.Correct, [new(50, 10), new(80, 10)]),
    new Trial("C", 90, Outcome.Abandoned, [new(100, 10)])
};

Console.WriteLine("Synthetic accounting exercise. Prices in fictional credits.");
Check("Fixed", fixedRoute, new(3, 4, 2, 110, 0.48m, 0.24m));
Check("Adaptive", adaptive, new(3, 4, 2, 90, 0.36m, 0.18m));
Check("No successes", fixedRoute.Select(t => t with { Result = Outcome.Timeout }).ToArray(),
    new(3, 4, 0, 110, 0.48m, null));

void Check(string route, Trial[] trials, Summary expected)
{
    var result = Summarize(offered, trials, price);
    if (result != expected)
        throw new InvalidOperationException($"{route} produced an unexpected total.");
    string unit = result.PerCorrect?.ToString("0.00") ?? "undefined";
    Console.WriteLine($"{route,-13} correct={result.Correct}/{result.Submitted} " +
        $"calls={result.Calls} max={result.MaxElapsedMs}ms total={result.Total:0.00} per correct={unit}");
}

static Summary Summarize(Arrival[] offered, Trial[] trials, Price price)
{
    var byId = trials.ToDictionary(t => t.Id);
    if (offered.Length == 0 || !offered.Select(a => a.Id).ToHashSet().SetEquals(byId.Keys) ||
        offered.Length != trials.Length)
        throw new ArgumentException("Supply one result for each scheduled request.");

    decimal total = 0;
    int correct = 0, calls = 0, maximum = 0;
    foreach (var arrival in offered)
    {
        var trial = byId[arrival.Id];
        int elapsed = trial.EndMs - arrival.StartMs;
        if (elapsed < 0) throw new ArgumentException("End precedes arrival.");
        maximum = Math.Max(maximum, elapsed);
        if (trial.Result == Outcome.Correct) correct++;
        foreach (var call in trial.Calls)
        {
            calls++;
            total += (call.Input * price.InputPerThousand + call.Output * price.OutputPerThousand) / 1000m;
        }
    }
    return new(offered.Length, calls, correct, maximum, total, correct == 0 ? null : total / correct);
}

record Arrival(string Id, int StartMs);
record Price(decimal InputPerThousand, decimal OutputPerThousand);
record Usage(int Input, int Output);
record Trial(string Id, int EndMs, Outcome Result, Usage[] Calls);
record Summary(int Submitted, int Calls, int Correct, int MaxElapsedMs, decimal Total, decimal? PerCorrect);
enum Outcome { Timeout, Abandoned, Correct }
