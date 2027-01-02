# A third attempt for C

Use a fresh copy of the fixed route. Add one 100-input, 10-output call to C. Leave its timeout, arrival and end time unchanged. Compute the total and cost per correct task. Repeat after changing all three outcomes to timeouts. Treat these two modified histories as consecutive days and quote a single cost per correct task. What happens if the second day drops out of your report?

```powershell
dotnet run -c Release -- exercise
```

## Work it out

At the invented rates each new call costs (100 × 1 + 10 × 2) / 1,000 = 0.12 credits. The new call consumes resources without adding a correct outcome. The denominator stays at two.

| History | Calls | Correct | Spent | Per correct | Counting only charges for successes |
| --- | ---: | ---: | ---: | ---: | ---: |
| Fixed | 4 | 2 | 0.48 | 0.24 | 0.12 |
| Fixed with an extra attempt | 5 | 2 | 0.60 | 0.30 | 0.12 |
| Extra attempt and all timeouts | 5 | 0 | 0.60 | undefined | undefined |
| Adaptive unchanged | 4 | 2 | 0.36 | 0.18 | 0.12 |

C arrives at 20 ms and ends at 130 ms. Its 110 ms duration stays the maximum on Fixed because this exercise holds both timestamps constant. In a real system adding a retry could change queueing and finish times. Here the experiment isolates accounting.

## Pool the two days

Keep both bills. Across the modified histories the price per correct task is `(0.60 + 0.60) / (2 + 0) = 0.60` credits. Omitting the day with no successes would halve the quoted price. Averaging the two daily ratios is impossible because the second has zero successes in its denominator.

This is a paper calculation from the two histories. In the [direct run](runs/exercise.txt), [Claude Code](runs/exercise-claude.txt) and [ChatGPT Codex](runs/exercise-codex.txt), divide 0.60 by 0.30. Both original successes are still there. The fifth call added no new one.

## Check the change

[Billing.cs, lines 257–275](Billing.cs#L257-L275) builds a new array for C. A record copy initially shares the array. Overwriting an element through that reference could also change the baseline. The spread copies the old calls into the new array before appending the retry.

```csharp
public static void Exercise()
{
    var original = Fixed();
    var extra = Fixed();
    var c = extra[2];
    extra[2] = c with { Calls = [.. c.Calls, new(100, 10)] };
    var before = Cost(original, true);
    var after = Cost(extra, true);
    var none = Cost(NoWins(extra), true);
    Check(after == new Bill(2, 5, 110, 0.60m));
    Check(before.Unit == 0.24m && after.Unit == 0.30m);
    Check(Cost(extra, false) == (Cost(original, false)
        with { Calls = 5 }));
    Check(none == (after with { Correct = 0 }) && none.Unit is null);
    Check(Cost(Adaptive(), true).Unit == 0.18m);
    Console.WriteLine($"Calls {before.Calls} to {after.Calls} | max {after.MaxMs} ms");
    Console.WriteLine($"Total {after.Total:F2} | per correct {after.Unit:F2} | none undefined");
    Console.WriteLine("Omit failures | still 0.12 per correct");
}
```

A missing ratio still has a bill. Treating that run as free would make a policy that fails everyone appear attractive. Run the starter again to return to the original four calls. [Compare all the cases](Comparison.md).

[Chapter 19 project](README.md) · [Recorded comparisons](Comparison.md) · [All projects](../../README.md)
