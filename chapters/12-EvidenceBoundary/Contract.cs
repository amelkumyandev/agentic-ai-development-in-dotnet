using System.Text.Json;

internal static class Contract
{
    static void Require(bool ok, string test)
    {
        if (!ok) throw new InvalidOperationException(test);
    }

    static bool Exact(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
                return false;
            int count = 0;
            foreach (var field in root.EnumerateObject())
            {
                if (++count != 1 || !field.NameEquals("room")
                    || field.Value.ValueKind != JsonValueKind.String
                    || field.Value.GetString() != "Birch")
                    return false;
            }
            return count == 1;
        }
        catch (JsonException) { return false; }
    }

    public static void Shape()
    {
        string[] forms =
        [
            """{"room":"Birch","tag":"PRIVATE-42"}""",
            """{"room":"Cedar","room":"Birch"}""",
            """{"room":"Birch"}"""
        ];
        var forwarded = new List<string>();
        var projected = new List<string>();
        foreach (string json in forms)
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.GetProperty("room").GetString() == "Birch")
                forwarded.Add(json);
            if (Exact(json))
                projected.Add("Birch");
        }
        Require(forwarded.SequenceEqual(forms)
            && projected.SequenceEqual(["Birch"])
            && Exact(forms[2]) && !Exact(forms[0]) && !Exact(forms[1])
            && !Exact("""{"room":"Cedar"}""")
            && !Exact("{}") && !Exact("{") && !Exact("null")
            && !Exact("""{"room":1}"""), "Shape");
        Console.WriteLine($"Raw objects {forwarded.Count} | " +
            $"exact codes {projected.Count} | {projected.Single()}");
        Console.WriteLine("Extra / duplicate / single | raw 1 1 1 | exact 0 0 1");
        Console.WriteLine("Missing, malformed, null, numeric | exact 0");
    }

    enum Decision { Unknown, Allow, Deny }

    static int Send(Decision result, bool explicitGrant)
    {
        bool approved = explicitGrant ? result == Decision.Allow
            : result != Decision.Deny;
        var received = new List<string>();
        if (approved)
            received.Add("Birch");
        return received.Count;
    }

    public static void Policy()
    {
        foreach (var value in new[] { Decision.Unknown,
                     Decision.Allow, Decision.Deny })
        {
            int open = Send(value, false), closed = Send(value, true);
            var expected = value switch
            {
                Decision.Allow => (1, 1),
                Decision.Deny => (0, 0),
                _ => (1, 0)
            };
            Require((open, closed) == expected, "Decision");
            Console.WriteLine($"{value} | unless denied {open} | " +
                $"only if allowed {closed}");
        }
    }

    sealed class Service
    {
        readonly object sync = new();
        bool allowed = true;
        public int Reads { get; private set; }

        public void Revoke()
        {
            lock (sync) allowed = false;
        }

        public string Read(bool planned, bool checkNow)
        {
            lock (sync)
            {
                if (!planned || (checkNow && !allowed))
                    return "Denied";
                Reads++;
                return "Digital";
            }
        }
    }

    static (string, int) Replay(bool revoke, bool checkNow)
    {
        var service = new Service();
        const bool allowedAtPlan = true;
        if (revoke) service.Revoke();
        var reply = service.Read(allowedAtPlan, checkNow);
        return (reply, service.Reads);
    }

    public static void Change()
    {
        foreach (bool revoke in new[] { true, false })
        {
            var a = Replay(revoke, false);
            var b = Replay(revoke, true);
            Require(a == ("Digital", 1)
                && b == (revoke ? ("Denied", 0) : ("Digital", 1)), "Grant");
            Console.WriteLine($"Revoked {revoke} | plan {a} | now {b}");
        }
    }

    record Receipt(string Reply, string[] Calls);

    public static void Effects()
    {
        Receipt[] histories =
        [
            new("Digital", ["Birch"]),
            new("Digital", ["Cedar", "Birch"]),
            new("Digital", ["Birch", "Birch"]),
            new("Digital", []),
            new("Unknown", ["Birch"])
        ];
        var reply = histories.Where(h => h.Reply == "Digital").ToArray();
        var exact = reply.Where(h =>
            h.Calls.SequenceEqual(["Birch"])).ToArray();
        Require(reply.SequenceEqual(histories.Take(4))
            && exact.SequenceEqual([histories[0]]), "Histories");
        Console.WriteLine($"Five histories | answer {reply.Length} | " +
            $"answer and effects {exact.Length}");
        Console.WriteLine("Correct, wrong room, repeat, no call, wrong answer");
        Console.WriteLine("Exact passes only the first history");
    }
}
