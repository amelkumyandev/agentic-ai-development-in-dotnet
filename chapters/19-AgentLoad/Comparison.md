# Which calls paid for a correct answer?

Run `dotnet run -c Release` in this folder. Start with the two correct requests on each route. Would you choose a different route if the timed-out and abandoned requests appeared on the bill?

## Reconstruct the bill

Each call costs one fictional credit per thousand input tokens and two per thousand output tokens. In [Program.cs](Program.cs), `CompareAccounting` keeps all three arrivals, their outcomes and their completion times fixed. One calculation removes only the charges attached to failed trials. The other counts every attempt. Both divide total charges by the number of correct tasks.

| Route | Correct A | Correct B | Failed C | Total | Per correct task |
| --- | --- | --- | --- | --- | --- |
| Fixed | 0.12 | 0.12 | 0.12 + 0.12 | 0.48 | 0.24 |
| Adaptive | 0.07 | 0.07 + 0.10 | 0.12 | 0.36 | 0.18 |

The two successful tasks cost 0.24 on either route. Charging only those tasks makes the routes tie at 0.12 each. The fixed route spends two calls on C. The adaptive route spends one. Spread the difference of 0.12 over two successes and the unit cost differs by 0.06.

```text
Fixed | success charges only=0.12 | all charges=0.24 | omitted=0.24
Adaptive | success charges only=0.12 | all charges=0.18 | omitted=0.12
No successes | success charges only=undefined | all charges=undefined | omitted=0.48
```

## Keep the denominator visible

Dividing 0.48 by three answers a different question, the cost per submitted request. You could drive that number down by abandoning expensive work. Dividing by completed, correct tasks exposes the cost of the failures that remain. With zero correct tasks, report total spend and an undefined ratio.

A complete bill requires usage for every attempt, a consistent price schedule and a way to associate retries with the original request. The program also checks that removing charges leaves the maximum elapsed time unchanged. It keeps timeouts in the workload.

All inputs here are invented. These calculations establish the effect of an accounting choice. Choosing a production route would also require representative traffic, verified quality, latency and safety outcomes. Try the [third attempt exercise](Solution.md). A fresh run restores the original schedule in memory.

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build`

![Counting only successful trials gives 0.12 credits on both routes. Including all attempts gives 0.24 for fixed and 0.18 for adaptive.](runs/default.png)

<details>
<summary>Read the output as text</summary>

```text
Synthetic accounting exercise. Prices in fictional credits.
Fixed         correct=2/3 calls=4 max=110ms total=0.48 per correct=0.24
Fixed | success charges only=0.12 | all charges=0.24 | omitted=0.24
Adaptive      correct=2/3 calls=4 max=90ms total=0.36 per correct=0.18
Adaptive | success charges only=0.12 | all charges=0.18 | omitted=0.12
No successes  correct=0/3 calls=4 max=110ms total=0.48 per correct=undefined
No successes | success charges only=undefined | all charges=undefined | omitted=0.48
```

</details>
