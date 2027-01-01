var today = new DateOnly(2026, 6, 4);
Passage[] index =
[
    new("X", "South", today, null, "B17 has a digital board.", new(1, 0)),
    new("Old", "North", today.AddYears(-1), today, "B17 has a whiteboard.", new(1, 0)),
    new("Future", "North", today.AddDays(1), null, "B17 will close.", new(1, 0)),
    new("P4", "North", today.AddDays(-3), null, "B17 has an electronic display.", new(4, 1)),
    new("P8", "North", today.AddDays(-2), null, "C12 has a lectern.", new(0, 1))
];

// Both rankers get exactly the same authorized, current snapshot.
bool Visible(Passage p) => p.Organization == "North" && p.From <= today
    && (p.Until is null || today < p.Until);
var eligible = index.Where(Visible).ToArray();
if (!eligible.Select(p => p.Id).SequenceEqual(["P4", "P8"]))
    throw new InvalidOperationException("Unexpected evidence reached the rankers.");

Compare("B17", new(1, 0), "P4", "P4");
Compare("digital board", new(1, 0), null, "P4");
Compare("catering", new(-1, -1), null, null);
Comparison.Run(index, Visible, Best);

void Compare(string query, Vector vector, string? literalId, string? vectorId)
{
    Console.WriteLine(query);
    Rank("Literal", p => p.Text.Contains(query, StringComparison.OrdinalIgnoreCase) ? 1 : 0, literalId);
    Rank("Cosine", p => vector.Cosine(p.Feature), vectorId);
}

void Rank(string label, Func<Passage, double> score, string? expected)
{
    var result = Best(eligible, score);

    if (result?.Id != expected)
        throw new InvalidOperationException($"Unexpected {label} result.");
    Console.WriteLine(result is null
        ? $"  {label} -> abstain"
        : $"  {label} -> [{result.Id}] {result.Text}");
}

static Passage? Best(IEnumerable<Passage> candidates, Func<Passage, double> score) =>
    candidates.Select(p => (Item: p, Score: score(p)))
        .Where(hit => hit.Score >= 0.9)
        .OrderByDescending(hit => hit.Score)
        .ThenBy(hit => hit.Item.Id, StringComparer.Ordinal)
        .Select(hit => hit.Item)
        .FirstOrDefault();

record Passage(string Id, string Organization, DateOnly From, DateOnly? Until, string Text, Vector Feature);
readonly record struct Vector(double X, double Y)
{
    private double Length => Math.Sqrt(X * X + Y * Y);
    public double Cosine(Vector other)
    {
        double scale = Length * other.Length;
        if (scale == 0)
            throw new ArgumentException("A zero vector has no direction.");
        return (X * other.X + Y * other.Y) / scale;
    }
}
