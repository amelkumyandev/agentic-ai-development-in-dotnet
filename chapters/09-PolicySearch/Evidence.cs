using static Comparison;

internal static class Evidence
{
    private sealed record Part(string Key, Passage Source, string Sentence);
    private static Part[] Split(Passage policy) =>
        policy.Text.Split(". ", StringSplitOptions.RemoveEmptyEntries)
            .Select((line, i) => new Part($"{policy.Id}.{i + 1}", policy,
                line.TrimEnd('.') + ".")).ToArray();

    private static void Chunk()
    {
        Console.WriteLine("Note       first sentence   with exception    source IDs");
        Inspect(P4, false);
        Inspect(P4 with { Id = "P6", Text = P4.Text + " Pen input is unavailable." }, true);

        static void Inspect(Passage policy, bool exception)
        {
            Part[] parts = Split(policy);
            Check(parts.All(p => p.Source == policy && Current(p.Source)));
            string Pen(IEnumerable<Part> input) => input.Any(p =>
                p.Sentence == "Pen input is unavailable.") ? "No" : "Unknown";
            string a = Pen(parts.Take(1)), b = Pen(parts);
            string keys = string.Join(',', parts.Select(p => p.Key));
            Check(a == "Unknown" && b == (exception ? "No" : "Unknown"));
            Check(keys == (exception ? "P6.1,P6.2" : "P4.1"));
            Console.WriteLine($"{policy.Id,-10} {a,-16} {b,-17} {keys}");
        }
    }

    private sealed class Receiver
    {
        public List<string> Seen { get; } = [];
        public string Draft(Passage[] context)
        {
            var first = context.FirstOrDefault();
            Seen.AddRange(context.Select(p => p.Id));
            return first?.Id ?? "none";
        }
    }

    private static (string Seen, string Reply) Send(Passage[] rows, bool before)
    {
        var model = new Receiver();
        var context = before ? rows.Where(Current).ToArray() : rows;
        string id = model.Draft(context);
        var cited = rows.SingleOrDefault(p => p.Id == id && Current(p));
        return (string.Join(',', model.Seen), cited?.Id ?? "none");
    }

    private static void Deliver()
    {
        Console.WriteLine("Ranked     send then check    check then send");
        Console.WriteLine("           received / reply   received / reply");
        Trial([P4], ("P4", "P4"));
        Trial([P4, X], ("P4,X", "P4"));
        Trial([X, P4], ("X,P4", "none"));

        static void Trial(Passage[] rows, (string, string) expected)
        {
            var a = Send(rows, false);
            var b = Send(rows, true);
            Check(a == expected && b == ("P4", "P4"));
            Console.WriteLine($"{a.Seen,-10} {a.Seen + "/" + a.Reply,-18} " +
                $"{b.Seen}/{b.Reply}");
        }
    }

    private sealed record Claim(string Id, string Words);
    private const string Display = "B17 has an electronic display.";
    private const string Pen = "B17 supports pen input.";

    private static string Answer(Passage[] supplied, Claim draft, bool strict)
    {
        var source = supplied.SingleOrDefault(p => p.Id == draft.Id && Current(p));
        if (source is null) return "decline";
        if (strict && source.Text != draft.Words) return "decline";
        return $"[{source.Id}] {draft.Words}";
    }

    private static void Cite()
    {
        Console.WriteLine("Draft       check ID           require exact quote");
        Test("display", new("P4", Display), "accept", "accept");
        Test("pen", new("P4", Pen), "accept", "decline");
        Test("other room", new("P8", Display), "accept", "decline");
        Test("paraphrase", new("P4", "B17 has a display."), "accept", "decline");
        Test("absent", new("P9", Display), "decline", "decline");

        static void Test(string key, Claim draft, string a, string b)
        {
            string Verify(bool strict, string expected)
            {
                string value = Answer([P4, P8], draft, strict);
                Check(value == (expected == "accept" ?
                    $"[{draft.Id}] {draft.Words}" : "decline"));
                return value == "decline" ? value : "accept";
            }
            Console.WriteLine($"{key,-11} {Verify(false, a),-18} {Verify(true, b)}");
        }
    }

    private static void Judge()
    {
        Console.WriteLine("Evidence    proposed   hit P4   ID reply   quote reply   supported");
        Trial(P4, Display, "display", true, true, true);
        Trial(P4, Pen, "pen", true, false, false);
        Trial(P8, Display, "display", false, false, false);
        Trial(null, Display, "display", false, false, false);

        static void Trial(Passage? p, string words, string label,
            bool wantHit, bool wantQuote, bool labelSupports)
        {
            Passage[] context = p is null ? [] : [p];
            var claim = new Claim(p?.Id ?? "P4", words);
            var a = Answer(context, claim, false);
            var b = Answer(context, claim, true);
            bool hit = context.Any(item => item.Id == "P4");
            Check(hit == wantHit && (a != "decline") == (p is not null));
            Check((b != "decline") == wantQuote && wantQuote == labelSupports);
            string Status(string s) => s == "decline" ? s : "accept";
            Console.WriteLine($"{p?.Id ?? "none",-11} {label,-10} {hit,-8} " +
                $"{Status(a),-10} {Status(b),-13} {labelSupports}");
        }
    }

    public static void Run(string mode)
    {
        switch (mode)
        {
            case "chunk": Chunk(); break;
            case "deliver": Deliver(); break;
            case "cite": Cite(); break;
            case "judge": Judge(); break;
            default: throw new ArgumentException(mode);
        }
    }
}
