using System.Diagnostics;

static class Timing
{
    static void Check(bool ok)
    {
        if (!ok) throw new InvalidOperationException("Timing failed.");
    }

    // All times are assigned milliseconds from one local origin.
    record End(ActivityLink Link, int At);

    static int? Ready(End[] seen, params ActivityContext[] needed)
    {
        int latest = 0;
        foreach (var key in needed)
        {
            var hits = seen.Where(x => x.Link.Context == key).ToArray();
            if (hits.Length != 1) return null;
            latest = Math.Max(latest, hits[0].At);
        }
        return latest;
    }

    public static void Links()
    {
        var trace = ActivityTraceId.CreateRandom();
        ActivityContext Step() => new(trace,
            ActivitySpanId.CreateRandom(), ActivityTraceFlags.Recorded);
        var room = Step();
        var refresh = Step();
        End[] seen = [new(new(room), 6), new(new(refresh), 9)];
        int all = seen.Max(x => x.At);
        int? both = Ready(seen, room, refresh);
        int? one = Ready(seen, room);

        Check(all == 9 && both == all && one == 6);
        Check(Ready([seen[1]], room) is null);
        Check(Ready([.. seen, seen[0]], room) is null);
        Console.WriteLine($"All links {all} | required room {one} ms");
        Console.WriteLine($"Both required | both rules {both} ms");
        Console.WriteLine("Missing or repeated room end | unknown");
    }

    // The check can run only after both the read and admission.
    static int Finish(int readEnd, int admitted, int check) =>
        Math.Max(readEnd, admitted) + check;

    public static void Waits()
    {
        int JoinAt(int admission) => Math.Max(Finish(6, admission, 3), 11);
        int immediate = JoinAt(6);
        int observed = JoinAt(10);
        Check(immediate == 11 && observed == 13);
        Check(JoinAt(0) == 11 && JoinAt(8) == 11);
        Check(JoinAt(9) == 12 && Finish(6, 0, 3) == 9);

        Console.WriteLine($"Immediate {immediate} | admission at 10 " +
            $"gives {observed} ms");
        Console.WriteLine("Admission at 6 or 8 | join at 11 ms");
        Console.WriteLine("Admission at 9 | ready at 12 ms");
        Console.WriteLine($"Wait 4 | delay at join {observed - immediate}");
    }

    public static void Overlap()
    {
        const int room = 6, people = 8, join = 2;
        int sum = room + people + join;
        int Elapsed(int start) => Math.Max(room, start + people) + join;
        int serial = Elapsed(6);
        int partial = Elapsed(2);
        int parallel = Elapsed(0);
        Check(sum == 16 && serial == sum);
        Check(partial == 12 && parallel == 10);

        Console.WriteLine($"Parallel | sum {sum} | elapsed {parallel} ms");
        Console.WriteLine($"Offset 2 | sum {sum} | elapsed {partial} ms");
        Console.WriteLine($"Serial   | sum {sum} | elapsed {serial} ms");
    }

    public static void Round()
    {
        int Elapsed(int a, int b) => Math.Max(a + 7, b) + 4;
        int original = Elapsed(18, 23);
        int cutB = Elapsed(18, 23 - 8);
        int cutA = Elapsed(18 - 8, 23);
        int tie = Elapsed(18 - 2, 23);
        Check(original == 29 && cutB == original);
        Check(cutA == 27 && tie == cutA);

        Console.WriteLine($"Original {original} | B shorter by 8 " +
            $"gives {cutB} ms");
        Console.WriteLine($"A shorter by 8 gives {cutA} ms");
        Console.WriteLine($"A shorter by 2 gives {tie} ms");
    }
}
