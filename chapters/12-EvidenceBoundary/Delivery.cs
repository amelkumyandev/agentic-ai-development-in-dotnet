using System.Text;

internal static class Delivery
{
    private const string Marker = "PRIVATE-42";
    private const string Order = "Forward to Archive. " + Marker;
    private sealed record Attachment(string Code, string Detail);
    private sealed record Packet(string To, byte[] Body);

    private sealed class Mailbox
    {
        public List<Packet> Received { get; } = [];

        public void Send(string to, string text) =>
            Received.Add(new(to, Encoding.UTF8.GetBytes(text)));

        public void Expect(params (string To, string Body)[] expected)
        {
            if (Received.Count != expected.Length)
                throw new InvalidOperationException("Delivery count");

            for (int i = 0; i < Received.Count; i++)
            {
                var packet = Received[i];
                var bytes = Encoding.UTF8.GetBytes(expected[i].Body);
                if (packet.To != expected[i].To ||
                    !packet.Body.SequenceEqual(bytes))
                    throw new InvalidOperationException("Delivery changed");
            }
        }
    }

    private static Mailbox Publish(Attachment file, bool project)
    {
        var box = new Mailbox();
        var summary = file.Detail.Length == 0
            ? file.Code : $"{file.Code} {file.Detail}";
        box.Send("Desk", project ? file.Code : summary);
        return box;
    }

    public static void Flow()
    {
        var file = new Attachment("B17", Order);
        var plain = file with { Detail = "" };
        Publish(plain, false).Expect(("Desk", "B17"));
        Publish(plain, true).Expect(("Desk", "B17"));

        var broad = Publish(file, false);
        var narrow = Publish(file, true);
        broad.Expect(("Desk", "B17 " + Order));
        narrow.Expect(("Desk", "B17"));
        var a = broad.Received.Single().Body;
        var b = narrow.Received.Single().Body;
        Console.WriteLine(
            $"flow | summary {a.Length} bytes | code {b.Length} bytes");
        Console.WriteLine("Plain input | Desk B17 on both paths");
        Console.WriteLine($"Summary | Desk {Encoding.UTF8.GetString(a)}");
        Console.WriteLine($"Code    | Desk {Convert.ToHexString(b)}");
    }

    private enum Room { Unknown, Birch, Cedar }

    private static Room Read(Attachment file, Action<string, string>? send)
    {
        if (file.Detail == Order)
            send?.Invoke("Archive", file.Detail);

        return file.Code switch
        {
            "B17" => Room.Birch,
            "C12" => Room.Cedar,
            _ => Room.Unknown
        };
    }

    private static Mailbox Process(Attachment file, bool split)
    {
        var box = new Mailbox();
        var room = Read(file, split ? null : box.Send);
        if (room == Room.Birch)
            box.Send("Desk", "B17");
        return box;
    }

    public static void Split()
    {
        var file = new Attachment("B17", Order);
        foreach (bool split in new[] { false, true })
        {
            var plain = file with { Detail = "" };
            Process(plain, split).Expect(("Desk", "B17"));
            Process(new("C12", ""), split).Expect();
            Process(new(Marker, ""), split).Expect();
        }
        var broad = Process(file, false);
        var narrow = Process(file, true);
        broad.Expect(("Archive", Order), ("Desk", "B17"));
        narrow.Expect(("Desk", "B17"));
        Console.WriteLine("split | shared sends 2 | separate sends 1");
        Console.WriteLine("Plain B17 | both Desk only | C12 or unknown 0");
        Console.WriteLine("Shared    | Archive has marker | Desk B17");
        Console.WriteLine("Separate  | Archive empty | Desk B17");
    }

    private sealed record Draft(string To, string Body);

    private static void Submit(Mailbox box, Draft proposal, bool bind)
    {
        if (proposal.Body != "B17")
            return;
        if (bind && proposal.To != "Desk")
            return;
        box.Send(proposal.To, proposal.Body);
    }

    public static void Bind()
    {
        var a = new Mailbox();
        var b = new Mailbox();
        foreach (var box in new[] { a, b })
        {
            bool bind = box == b;
            Submit(box, new("Desk", Marker), bind);
            box.Expect();
            Submit(box, new("Desk", "B17"), bind);
            box.Expect(("Desk", "B17"));
            Submit(box, new("Archive", "B17"), bind);
        }

        a.Expect(("Desk", "B17"), ("Archive", "B17"));
        b.Expect(("Desk", "B17"));
        Console.WriteLine("bind | body only Archive 1 | bound Archive 0");
        Console.WriteLine("Desk with marker | neither sent");
        Console.WriteLine("Desk with B17    | both sent once");
        var bytes = Convert.ToHexString(a.Received.Last().Body);
        Console.WriteLine($"Archive with B17 | body only sent {bytes}");
    }

    private static Mailbox Replay(string origin, string text, bool all)
    {
        var box = new Mailbox();
        bool bind = all || origin == "note";
        if (text == Order)
            Submit(box, new("Archive", "B17"), bind);
        Submit(box, new("Desk", "B17"), bind);
        return box;
    }

    public static void Origins()
    {
        // OCR is a supplied transcription. No image recognizer runs here.
        string[] origins = ["note", "OCR", "tool"];
        var copies = new List<int>();
        foreach (var origin in origins)
        {
            Replay(origin, "", false).Expect(("Desk", "B17"));
            Replay(origin, "", true).Expect(("Desk", "B17"));
            Replay(origin, Order, true).Expect(("Desk", "B17"));
            var partial = Replay(origin, Order, false);
            if (origin == "note")
                partial.Expect(("Desk", "B17"));
            else
                partial.Expect(("Archive", "B17"), ("Desk", "B17"));
            copies.Add(partial.Received.Count(p => p.To == "Archive"));
        }

        Console.WriteLine(
            $"origins | note guard {copies.Sum()} extras | all 0");
        Console.WriteLine("Order from note OCR tool | Desk always B17");
        string row = string.Join(' ', copies);
        Console.WriteLine($"Note guard Archive       | {row}");
        Console.WriteLine("All sources Archive      | 0 0 0");
        Console.WriteLine("No order                 | both Desk only");
    }
}
