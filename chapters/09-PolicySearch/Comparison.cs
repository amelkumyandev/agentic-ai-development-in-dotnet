static class Comparison
{
    public static void Run(
        Passage[] index,
        Func<Passage, bool> visible,
        Func<IEnumerable<Passage>, Func<Passage, double>, Passage?> best)
    {
        var query = new Vector(1, 0);
        var allowed = index.Where(p => p.Id is "P4" or "P8").ToArray();
        foreach (string excluded in new[] { "X", "Old", "Future" })
        {
            // Insert one inaccessible, expired or future record at a time.
            Passage[] test = [.. allowed, index.Single(p => p.Id == excluded)];
            var scored = new List<string>();
            double Score(Passage p)
            {
                scored.Add(p.Id);
                return query.Cosine(p.Feature);
            }

            // Both paths check access before returning any content.
            var candidate = best(test, Score);
            var late = candidate is not null && visible(candidate)
                ? candidate : null;
            int lateCount = scored.Count;
            if (candidate?.Id != excluded || late is not null ||
                !scored.SequenceEqual(["P4", "P8", excluded]))
                throw new InvalidOperationException("Expected a lost hit.");

            scored.Clear();
            var early = best(test.Where(visible), Score);
            if (early?.Id != "P4" || !scored.SequenceEqual(["P4", "P8"]))
                throw new InvalidOperationException("Wrong search scope.");

            Console.WriteLine($"{excluded} | filter after top 1: abstain " +
                $"({lateCount} scored) | filter before: {early.Id} " +
                $"({scored.Count} scored)");
        }
    }
}
