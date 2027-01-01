# Chapter 18. Investigate a failed run

[Open RunTrace source](Program.cs)    [Project file](RunTrace.csproj)

Run `dotnet run -c Release` here. The exercise creates two overlapping requests using [ActivitySource and ActivityListener](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/distributed-tracing-instrumentation-walkthroughs). Each span records a named operation. Parent identifiers connect each move and lookup to its own request.

Expect independent traces for M7 and M8, each with a lost reply and a confirmed status. Removing the lookup from the view leaves the outcome unknown. The program checks for a synthetic private marker in the labels and string tags it records and deliberately tests rejection. This regression check detects only that marker. Other sensitive values could pass undetected.

The service results are scripted. The listener collects spans in memory and exports nothing. Run again to reset. **Exercise** Pass the lookup span to the classifier after the partial trace and check that the outcome changes only when the observation arrives.

[Compare the two approaches](Comparison.md)    [Check your solution](Solution.md)

[All chapter projects](../../README.md)    [Next chapter. What a correct outcome costs](../19-AgentLoad/)
