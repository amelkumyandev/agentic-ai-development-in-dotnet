using System.Threading.Channels;
using Mode = System.Threading.Channels.BoundedChannelFullMode;

internal static class Pressure
{
    static async Task<(int Pulled, string Seen)> Pump(Mode mode, int count)
    {
        var pipe = Channel.CreateBounded<int>(
            new BoundedChannelOptions(1) { FullMode = mode });
        int pulled = 0;
        async Task Produce()
        {
            for (int i = 1; i <= count; i++)
            {
                pulled++;
                await pipe.Writer.WriteAsync(i);
            }
            pipe.Writer.Complete();
        }

        // Leave the reader idle until the writer yields or finishes.
        Task writer = Produce();
        int beforeRead = pulled;
        string seen = "";
        await foreach (int item in pipe.Reader.ReadAllAsync())
            seen += item;
        await writer;
        if (pulled != count)
            throw new InvalidOperationException("Missing input");
        return (beforeRead, seen);
    }

    public static async Task Buffer()
    {
        var loss = await Pump(Mode.DropOldest, 3);
        var wait = await Pump(Mode.Wait, 3);
        if (loss != (3, "3") || wait != (2, "123") ||
            await Pump(Mode.DropOldest, 1) != (1, "1") ||
            await Pump(Mode.Wait, 1) != (1, "1"))
            throw new InvalidOperationException("Progress");
        Console.WriteLine($"Before read | DropOldest {loss.Pulled} " +
            $"| Wait {wait.Pulled} pulls");
        Console.WriteLine($"Seen | {loss.Seen} vs {wait.Seen}");
        Console.WriteLine("Single update | both see 1");
    }

    static async Task<string> Finish(bool separate, bool busy)
    {
        var pipe = Channel.CreateBounded<string>(
            new BoundedChannelOptions(1) { FullMode = Mode.DropWrite });
        async Task<string?> Produce()
        {
            if (busy)
                await pipe.Writer.WriteAsync("Reading");
            if (!separate)
                await pipe.Writer.WriteAsync("Birch");
            pipe.Writer.Complete();
            return separate ? "Birch" : null;
        }

        string? result = await Produce();
        await foreach (string text in pipe.Reader.ReadAllAsync())
            if (text != "Reading")
                result = text;
        return result ?? "Unknown";
    }

    public static async Task Receipt()
    {
        string same = await Finish(false, true);
        string own = await Finish(true, true);
        if (same != "Unknown" || own != "Birch" ||
            await Finish(false, false) != "Birch" ||
            await Finish(true, false) != "Birch")
            throw new InvalidOperationException("Receipt");
        Console.WriteLine($"Full | stream {same} | task {own}");
        Console.WriteLine("Empty | both Birch");
    }
}
