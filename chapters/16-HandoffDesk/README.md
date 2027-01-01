# Chapter 16. When a second agent helps

[Open HandoffDesk source](Program.cs)    [Project file](HandoffDesk.csproj)

Run `dotnet run -c Release` from this directory. The console compares one scripted proposal with two scripted specialists sharing a call allowance. There is no model or booking service. This exercise tests handoff rules, and makes no claim about model quality.

Both routes suggest Birch at 13:00 when the required and available equipment agree. The host checks the original evidence and the time window. Mismatched boards and missing sources require review. Reducing the allowance to one stops the second specialist before dispatch.

Every run starts fresh. **Exercise** Replace the room specialist with a deterministic lookup keyed by room and date. Keep the same checks and compare the number of model turns you would need.

[Compare the two approaches](Comparison.md)    [Check your solution](Solution.md)

[All chapter projects](../../README.md)    [Next chapter. Evaluate the whole task](../17-OutcomeLab/)
