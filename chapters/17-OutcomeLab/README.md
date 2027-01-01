# Chapter 17. Evaluate the whole task

[Open OutcomeLab source](Program.cs)    [Project file](OutcomeLab.csproj)

Run `dotnet run -c Release` here. Each labeled example includes an answer, an ordered sequence of actual writes and a final calendar snapshot. Before running, predict which scores change if the service writes the right booking twice.

The duplicate case passes the reply and calendar checks but fails the action check. The uncommitted case matches the expected wording and source label while failing both independent checks. A clarification is correct when the equipment is unknown. A row with `pass=False` is a deliberately rejected assistant outcome. The program exits unsuccessfully only if the evaluator misses an expected result.

The replies are fixed templates. Exact equality here tests those templates and cannot grade arbitrary prose. All inputs are in memory. Run again to reset. **Exercise** Add a second accepted phrasing of the clarification and verify it still requires an unchanged calendar and no writes.

[Compare the two approaches](Comparison.md)    [Check your solution](Solution.md)

[All chapter projects](../../README.md)    [Next chapter. Investigate a failed run](../18-RunTrace/)
