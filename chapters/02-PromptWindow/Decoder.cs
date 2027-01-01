internal static class Decoder
{
    internal readonly record struct V(double X, double Y);
    readonly record struct Pair(V Key, V Value);
    const double Tolerance = 1e-12;
    const int Width = 2;
    const int BytesPerPair = 2 * Width * sizeof(double);

    static V Input(string token, int i)
    {
        V word = token switch
        {
            "Find" => new(1, 0),
            "room" => new(0, 0.75),
            "Birch" => new(3, 0),
            "Cedar" => new(0, 3),
            "now" => new(0, 0.25),
            _ => throw new ArgumentException("Unknown token.")
        };
        return new V(word.X, word.Y + i / 4.0);
    }

    static V Query(V x) => new(x.X + x.Y, x.Y);
    static Pair Project(V x) =>
        new(x, new V(x.X + x.Y, x.X - x.Y));

    static V Read(V q, Pair[] pairs, int visible)
    {
        var scores = new double[visible];
        for (int j = 0; j < visible; j++)
        {
            V k = pairs[j].Key;
            scores[j] = (q.X * k.X + q.Y * k.Y) / Math.Sqrt(Width);
        }

        double[] weights = Sampling.Softmax(scores, 1);
        double a = 0, b = 0;
        for (int j = 0; j < visible; j++)
        {
            a += weights[j] * pairs[j].Value.X;
            b += weights[j] * pairs[j].Value.Y;
        }
        return new V(a + b, a - b); // Birch, Cedar
    }

    // Rebuild every visible pair on every call.
    static V Full(string[] words, int i)
    {
        var pairs = new Pair[i + 1];
        for (int j = 0; j <= i; j++)
            pairs[j] = Project(Input(words[j], j));
        return Read(Query(Input(words[i], i)), pairs, i + 1);
    }

    sealed class Cache(int capacity)
    {
        readonly Pair[] pairs = new Pair[capacity];
        readonly string[] labels = new string[capacity];
        public int Count { get; private set; }

        public V Append(string word)
        {
            int i = Count;
            if (i == pairs.Length)
                throw new InvalidOperationException("Full cache.");
            V x = Input(word, i);
            labels[i] = word;
            pairs[i] = Project(x);
            Count++;
            return Read(Query(x), pairs, Count);
        }

        public void RetainPrefix(string[] next)
        {
            int keep = 0;
            while (keep < Count && keep < next.Length
                && labels[keep] == next[keep])
                keep++;
            Count = keep;
        }

        // Deliberately wrong when pairs contain later or edited tokens.
        public V ReadAll(string[] words, int i) =>
            Read(Query(Input(words[i], i)), pairs, Count);
    }

    static double Error(V left, V right) =>
        Math.Max(Math.Abs(left.X - right.X), Math.Abs(left.Y - right.Y));

    static double Verify(string[] words, Cache cache)
    {
        double worst = 0;
        while (cache.Count < words.Length)
        {
            int i = cache.Count;
            V expected = Full(words, i);
            V actual = cache.Append(words[i]);
            double error = Error(expected, actual);
            if (!double.IsFinite(error) || error > Tolerance)
                throw new InvalidOperationException($"Mismatch at {i}.");
            worst = Math.Max(worst, error);
        }
        return worst;
    }

    static string Show(V x) => $"({x.X:F4}, {x.Y:F4})";

    public static void Run()
    {
        string[] first = ["Find", "room", "Birch", "now"];
        string[] edit = ["Find", "room", "Cedar", "now"];
        var cache = new Cache(first.Length);
        double before = Verify(first, cache);
        V hand = Full(first, 1);
        V leak = cache.ReadAll(first, 1);
        if (Error(hand, new V(1, 1)) > Tolerance
            || Error(hand, Full(edit, 1)) > Tolerance
            || Error(hand, leak) < 0.1)
            throw new InvalidOperationException("Mask check failed.");
        Console.WriteLine($"At room | full row={Show(leak)} " +
            $"causal={Show(hand)}");

        cache.RetainPrefix(first);
        if (cache.Count != 4)
            throw new InvalidOperationException("Lost matching prefix.");
        V stale = cache.ReadAll(edit, 3);
        V fresh = Full(edit, 3);
        if (!(stale.X > stale.Y && fresh.X < fresh.Y))
            throw new InvalidOperationException("Expected a rank flip.");
        Console.WriteLine($"At now | stale={Show(stale)} " +
            $"fresh={Show(fresh)}");
        cache.RetainPrefix(edit);
        int keep = cache.Count;
        if (keep != 2)
            throw new InvalidOperationException("Wrong reuse boundary.");
        int valid = keep * BytesPerPair;
        int capacity = first.Length * BytesPerPair;
        Console.WriteLine($"Keep={keep} | payload={valid}/{capacity} bytes");

        double after = Verify(edit, cache);
        Console.WriteLine($"Full={Show(fresh)} " +
            $"repaired={Show(cache.ReadAll(edit, 3))}");
        Console.WriteLine($"Max error | original={before:G} " +
            $"corrected suffix={after:G}");
        cache.RetainPrefix(["Find"]);
        if (cache.Count != 1)
            throw new InvalidOperationException("Shorter prefix.");
        cache.RetainPrefix(["room"]);
        if (cache.Count != 0)
            throw new InvalidOperationException("First token changed.");
    }
}
