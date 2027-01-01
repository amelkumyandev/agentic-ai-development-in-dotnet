internal static class Sampling
{
    private static readonly string[] Labels = ["Find", "Ask", "Other"];

    public static double[] Softmax(double[] scores, double temperature)
    {
        if (scores.Length == 0 || !scores.All(double.IsFinite)
            || !double.IsFinite(temperature) || temperature <= 0)
            throw new ArgumentException("Invalid scores or temperature.");

        double max = scores.Max();
        var weights = scores.Select(s =>
            Math.Exp((s - max) / temperature)).ToArray();
        double total = weights.Sum();
        return weights.Select(w => w / total).ToArray();
    }

    // Sort by mass. Keep the shortest prefix that reaches the cutoff.
    static int Draw(double[] p, double cutoff, double u)
    {
        if (!(cutoff > 0 && cutoff <= 1 && u >= 0 && u < 1))
            throw new ArgumentOutOfRangeException();

        int[] order = Enumerable.Range(0, p.Length)
            .OrderByDescending(i => p[i]).ToArray();
        double mass = 0;
        int count = 0;
        while (count < order.Length && mass < cutoff)
            mass += p[order[count++]];

        double target = u * mass;
        double end = 0;
        for (int j = 0; j < count; j++)
        {
            end += p[order[j]];
            if (target < end)
                return order[j];
        }
        return order[count - 1]; // Rounding at the last endpoint.
    }

    public static void Run()
    {
        double[] scores = [Math.Log(6), Math.Log(3), Math.Log(1)];
        var warm = Softmax(scores, 1);
        var cool = Softmax(scores, 0.5);
        int greedy = Array.IndexOf(scores, scores.Max());
        int full = Draw(warm, 1, 0.95);
        int limited = Draw(warm, 0.7, 0.95);
        int colder = Draw(cool, 0.7, 0.95);
        if (greedy != 0 || full != 2 || limited != 1 || colder != 0
            || Draw([0.5, 0.5], 0.5, 0.99) != 0
            || Draw([0.5, 0.5], 1, 0.5) != 1
            || Draw([0.2, 0.8], 0.7, 0.1) != 1
            || Math.Abs(warm[1] - 0.3) > 1e-12
            || Math.Abs(cool[0] - 36.0 / 46) > 1e-12)
            throw new InvalidOperationException("Sampling changed.");

        Console.WriteLine($"Greedy -> {Labels[greedy]}");
        Console.WriteLine($"T=1   p=1.0 u=0.95 -> {Labels[full]}");
        Console.WriteLine($"T=1   p=0.7 u=0.95 -> {Labels[limited]}");
        Console.WriteLine($"T=0.5 p=0.7 u=0.95 -> {Labels[colder]}");

        double direct = Math.Exp(1000) / (Math.Exp(1000) + Math.Exp(999));
        double stable = Softmax([1000, 999], 1)[0];
        if (!double.IsNaN(direct) || Math.Abs(stable - 0.73105858) > 1e-8)
            throw new InvalidOperationException("Check the exponentials.");
        Console.WriteLine($"Direct={direct} shifted={stable:F6}");
        Reject(() => Softmax(scores, 0));
        Reject(() => Softmax([double.NaN], 1));
        Reject(() => Draw(warm, 0, 0.5));
        Reject(() => Draw(warm, 1, 1));
    }

    static void Reject(Action action)
    {
        try { action(); }
        catch (ArgumentException) { return; }
        throw new InvalidOperationException("Invalid input accepted.");
    }
}
