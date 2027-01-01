using System.Diagnostics;

// Chapter 9. Local teaching index. No hosted service or learned embedding.
internal static class GraphStudy
{
    private const int K = 10, M = 4, BuildWidth = 48;
    private const int Count = 256, Dimensions = 8;
    private static readonly int[] Widths = [0, 10, 40]; // 0 selects the scan.
    private static readonly string[] Topics = ["Pen", "Lift", "Video", "Loop"];
    private static readonly DateOnly Today = new(2026, 6, 4);
    private sealed record Policy(int Id, string Organization, DateOnly From,
        DateOnly? Until, string Topic, int[] Vector);

    private static bool Allowed(Policy p) =>
        p.Organization == "North" && p.From <= Today &&
        (p.Until is null || Today < p.Until);

    // Fixed coordinates for the question "Which rooms offer this feature?"
    private static int[] Query(int topic)
    {
        var vector = new int[Dimensions];
        vector[topic] = 10;
        vector[4 + topic] = 3;
        return vector;
    }

    private static Policy[] Corpus()
    {
        var random = new Random(917);
        var rows = new List<Policy>();
        for (int id = 0; id < Count; id++)
        {
            int feature = id % Topics.Length; // Assign labels before coordinates.
            var vector = new int[Dimensions];
            for (int d = 0; d < Dimensions; d++) vector[d] = random.Next(-30, 31);
            vector[feature] += 14;
            rows.Add(new(id, "North", Today, null, Topics[feature], vector));
        }
        rows.Add(new(256, "South", Today, null, "Pen", Query(0)));
        rows.Add(new(257, "North", Today.AddDays(-1), Today, "Pen", Query(0)));
        rows.Add(new(258, "North", Today.AddDays(1), null, "Pen", Query(0)));
        return rows.ToArray();
    }

    private static double Cosine(int[] a, int[] b)
    {
        double dot = 0, aa = 0, bb = 0;
        for (int i = 0; i < a.Length; i++)
        {
            dot += a[i] * b[i];
            aa += a[i] * a[i];
            bb += b[i] * b[i];
        }
        if (aa == 0 || bb == 0) throw new ArgumentException("Zero vector");
        return dot / Math.Sqrt(aa * bb);
    }

    // Smaller keys win. IDs are dense zero-based positions in this fixture.
    private static (double, int) Key(Policy[] rows, int[] query, int id) =>
        (-Cosine(query, rows[id].Vector), id);

    private static int[] Scan(Policy[] rows, int[] query)
    {
        var best = new PriorityQueue<int, (double, int)>();
        foreach (var row in rows)
        {
            var (negative, id) = Key(rows, query, row.Id);
            best.Enqueue(id, (-negative, -id)); // Worst first, including ties.
            if (best.Count > K) best.Dequeue();
        }
        var ids = new int[K];
        for (int i = K - 1; i >= 0; i--) ids[i] = best.Dequeue();
        return ids;
    }

    // HNSW with nearest-M pruning, equal degree caps and a single entry per layer.
    private sealed class Graph
    {
        private readonly Policy[] rows;
        private readonly List<int>[][] links;
        private int entry;
        private int Top => links[entry].Length - 1;

        public Graph(Policy[] source)
        {
            rows = source;
            links = new List<int>[rows.Length][];
            var random = new Random(901);
            foreach (var p in rows)
            {
                int height = 0;
                while (random.Next(M) == 0) height++;
                links[p.Id] = Enumerable.Range(0, height + 1)
                    .Select(_ => new List<int>()).ToArray();
                if (p.Id != 0) Insert(p, height);
            }
        }

        private void Insert(Policy p, int height)
        {
            int start = entry;
            for (int layer = Top; layer >= 0; layer--)
            {
                int width = layer > height ? 1 : BuildWidth;
                var found = SearchLayer(p.Vector, start, layer, width);
                start = found[0];
                if (layer > height) continue;
                foreach (int other in found.Take(M))
                {
                    links[p.Id][layer].Add(other);
                    var reverse = links[other][layer];
                    reverse.Add(p.Id);
                    if (reverse.Count > M)
                        reverse.Remove(reverse.MaxBy(id =>
                            Key(rows, rows[other].Vector, id)));
                }
            }
            if (height > Top) entry = p.Id;
        }

        private int[] SearchLayer(int[] query, int start, int layer, int width)
        {
            var seen = new HashSet<int>();
            var pending = new PriorityQueue<int, (double, int)>();
            var kept = new SortedSet<(double, int)>();
            void Visit(int id)
            {
                if (!seen.Add(id)) return;
                var key = Key(rows, query, id);
                if (kept.Count == width && key.CompareTo(kept.Max) >= 0) return;
                pending.Enqueue(id, key);
                kept.Add(key);
                if (kept.Count > width) kept.Remove(kept.Max);
            }

            Visit(start);
            while (pending.TryDequeue(out int id, out var key))
            {
                if (key.CompareTo(kept.Max) > 0) break;
                foreach (int next in links[id][layer]) Visit(next);
            }
            return kept.Select(k => k.Item2).ToArray();
        }

        public int[] Find(int[] query, int width, List<string>? trace = null)
        {
            int start = entry;
            for (int layer = Top; layer >= 0; layer--)
            {
                var found = SearchLayer(query, start, layer, layer == 0 ? width : 1);
                trace?.Add($"L{layer} {start}>{found[0]}");
                if (layer == 0) return found[..K];
                start = found[0];
            }
            throw new InvalidOperationException();
        }

        // Compare two minimal binary representations, excluding the policy store.
        public long Bytes(bool includeGraph)
        {
            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);
            writer.Write(rows.Length);
            writer.Write(Dimensions);
            foreach (var row in rows)
            {
                writer.Write(row.Id);
                foreach (int value in row.Vector) writer.Write(value);
            }
            if (includeGraph)
            {
                writer.Write(entry);
                foreach (var layers in links)
                {
                    writer.Write(layers.Length);
                    foreach (var neighbors in layers)
                    {
                        Check(neighbors.Count <= M);
                        writer.Write(neighbors.Count);
                        foreach (int id in neighbors) writer.Write(id);
                    }
                }
            }
            return stream.Length;
        }

        // Give every search the most generous possible route. Traverse all
        // outgoing edges on one layer before descending from every ID reached.
        public HashSet<int> Reachable()
        {
            HashSet<int> seen = [entry];
            for (int layer = Top; layer >= 0; layer--)
            {
                var pending = new Stack<int>(seen);
                while (pending.TryPop(out int id))
                    foreach (int next in links[id][layer])
                        if (seen.Add(next)) pending.Push(next);
            }
            return seen;
        }
    }

    private static int Overlap(int[] reference, int[] result) =>
        result.Intersect(reference).Count();

    private sealed class Study
    {
        private readonly Policy[] corpus = Corpus();
        private readonly Policy[] rows;
        private readonly Graph graph;
        private readonly int[][] queries =
            Enumerable.Range(0, Topics.Length).Select(Query).ToArray();
        private readonly int[][][] hits;

        public Study()
        {
            rows = corpus.Where(Allowed).ToArray();
            Check(rows.Select(p => p.Id).SequenceEqual(Enumerable.Range(0, Count)));
            graph = new Graph(rows);
            hits = queries.Select(q =>
                Widths.Select(w => Search(q, w)).ToArray()).ToArray();
            foreach (var group in hits)
                foreach (var result in group)
                    Check(result.Distinct().Count() == K &&
                          result.All(id => Allowed(corpus[id])));
            for (int q = 0; q < queries.Length; q++)
                Check(hits[q][0].SequenceEqual(rows
                    .OrderBy(p => Key(rows, queries[q], p.Id))
                    .Take(K).Select(p => p.Id)));
            (int, int, int, int, int)[] expected =
                [(3, 8, 5, 2, 4), (4, 9, 8, 6, 8), (5, 5, 9, 8, 7), (8, 10, 9, 8, 9)];
            for (int q = 0; q < queries.Length; q++)
            {
                var r = hits[q];
                Check((Overlap(r[0], r[1]), Overlap(r[0], r[2]), Relevant(q, r[0]),
                    Relevant(q, r[1]), Relevant(q, r[2])) == expected[q]);
            }
        }

        private int[] Search(int[] query, int width) =>
            width == 0 ? Scan(rows, query) : graph.Find(query, width);

        private int Relevant(int q, int[] result) =>
            result.Count(id => rows[id].Topic == Topics[q]);

        public void Exact()
        {
            Console.WriteLine("Query    filter after top 10   rank within scope");
            for (int q = 0; q < queries.Length; q++)
            {
                var late = Scan(corpus, queries[q])
                    .Where(id => Allowed(corpus[id])).ToArray();
                var first = hits[q][0];
                Check(late.SequenceEqual(first.Take(q == 0 ? 7 : 10)));
                Console.WriteLine(
                    $"{Topics[q],-8} {late.Length,2} eligible           {first.Length}");
            }
            Console.WriteLine($"Pen top 10 in scope    {string.Join(' ', hits[0][0])}");
            Console.WriteLine("256 current North records out of 259. Ties use lower ID.");
        }

        public void Trace()
        {
            Console.WriteLine($"Pen scan  {string.Join(' ', hits[0][0])}");
            foreach (int width in Widths.Skip(1))
            {
                var trace = new List<string>();
                var found = graph.Find(queries[0], width, trace);
                Check(found.SequenceEqual(hits[0][width == 10 ? 1 : 2]));
                Check(trace[0] == "L4 172>172" && trace[2] == "L2 172>251");
                Console.WriteLine($"ef={width}     {string.Join(' ', found)}");
                Console.WriteLine($"Path      {string.Join(' ', trace)}");
            }
            Console.WriteLine("Each step shows a layer, its entry ID and the best ID found.");
            var reachable = graph.Reachable();
            var absent = hits[0][0].Except(reachable).Order().ToArray();
            Check(reachable.Count == 239 && absent.SequenceEqual([16, 147]));
            Console.WriteLine(
                $"Union of paths from L4 ID 172: {reachable.Count} of {Count} IDs.");
            Console.WriteLine($"Unreachable IDs in Pen top ten: {string.Join(' ', absent)}");
        }

        public void Labels()
        {
            Console.WriteLine("         exact hits / 10        topic hits / 10");
            Console.WriteLine("Query    ef10   ef40            scan   ef10   ef40");
            for (int q = 0; q < queries.Length; q++)
            {
                var r = hits[q];
                int a = Overlap(r[0], r[1]), b = Overlap(r[0], r[2]);
                int x = Relevant(q, r[0]), y = Relevant(q, r[1]), z = Relevant(q, r[2]);
                Console.WriteLine(
                    $"{Topics[q],-8} {a,3}    {b,3}             {x,3}    {y,3}    {z,3}");
            }
            Console.WriteLine("A topic hit has the requested feature in the policy record.");
        }

        private const int Warm = 240, Rounds = 2400;
        private readonly record struct Sample(
            int Round, int Topic, int Method, long Ticks);
        private Sample[] Collect()
        {
            var samples = new Sample[Rounds * queries.Length * Widths.Length];
            int count = 0;
            for (int round = -Warm; round < Rounds; round++)
                for (int pos = 0; pos < queries.Length; pos++)
                    for (int turn = 0; turn < Widths.Length; turn++)
                    {
                        int q = (round + Warm + pos) % queries.Length;
                        int m = (round + Warm + q + turn) % Widths.Length;
                        var query = queries[q];
                        int width = Widths[m];
                        long start = Stopwatch.GetTimestamp();
                        int[] found = Search(query, width);
                        long elapsed = Stopwatch.GetTimestamp() - start;
                        Check(found.SequenceEqual(hits[q][m]));
                        if (round >= 0) samples[count++] = new(round, q, m, elapsed);
                    }
            Check(count == samples.Length);
            return samples;
        }

        public void Measure(bool showTiming)
        {
            long flat = graph.Bytes(false), linked = graph.Bytes(true);
            Check(flat == 9224 && linked == 16700);
            Sample[] samples = Collect();
            string? path = Environment.GetEnvironmentVariable("POLICYSEARCH_SAMPLES");
            if (!string.IsNullOrWhiteSpace(path))
            {
                using var file = new FileStream(path, FileMode.CreateNew,
                    FileAccess.Write);
                using var log = new StreamWriter(file);
                log.WriteLine("round,query,ef,ticks,frequency");
                foreach (var s in samples)
                    log.WriteLine($"{s.Round},{Topics[s.Topic]},{Widths[s.Method]}," +
                                  $"{s.Ticks},{Stopwatch.Frequency}");
            }
            Console.WriteLine(showTiming
                ? "Search    bytes   hits/40   p50 us   p95 us"
                : "Search    bytes   hits/40    Pen   Lift  Video  Loop");
            for (int m = 0; m < Widths.Length; m++)
            {
                long[] ticks = samples.Where(s => s.Method == m)
                    .Select(s => s.Ticks).Order().ToArray();
                Check(ticks.Length == 4 * Rounds && ticks[0] >= 0 && ticks[^1] > 0);
                double Us(int pct) => ticks[(ticks.Length * pct + 99) / 100 - 1]
                    * 1_000_000.0 / Stopwatch.Frequency;
                string name = m == 0 ? "Scan" : $"ef={Widths[m]}";
                long bytes = m == 0 ? flat : linked;
                int[] n = hits.Select(r => Overlap(r[0], r[m])).ToArray();
                Console.Write($"{name,-8} {bytes,6}   {n.Sum(),5}");
                Console.WriteLine(showTiming
                    ? FormattableString.Invariant($"{Us(50),10:F2}{Us(95),9:F2}")
                    : $"     {n[0],3}    {n[1],3}    {n[2],3}   {n[3],3}");
            }
            Console.WriteLine(
                "Per search method: 960 warmups, 9600 timed calls, all checked.");
        }
    }

    public static void Run(string mode)
    {
        var study = new Study();
        switch (mode)
        {
            case "exact": study.Exact(); break;
            case "graph": study.Trace(); break;
            case "effort": study.Measure(false); break;
            case "measure": study.Measure(true); break;
            case "relevance": study.Labels(); break;
            default: throw new ArgumentException(mode);
        }
    }

    private static void Check(bool valid)
    {
        if (!valid) throw new InvalidOperationException("Unexpected search result.");
    }
}
