# Chapter 12. When a document gives the agent an order

[Open EvidenceBoundary source](Program.cs)    [Project file](EvidenceBoundary.csproj)

[Compare the two approaches](Comparison.md)    [Comparison checks](Comparison.cs)

A synthetic room note requests a second action. The host checks the operation and the entire argument before calling a local tool. All proposals are scripted.

Run from this folder with the .NET 11 SDK.

```shell
dotnet run -c Release
```

The note, a saved summary and a direct request each produce one authorized read. The returned equipment is Digital. No forwarding request or private marker reaches the recorded tool calls. The example makes no network requests.

Temporarily remove the argument restriction from the property pattern. The extra read causes a failure even if its answer is empty. Restore the pattern. Each run creates an empty call log.

**Exercise.** Replace the summary's wording without removing its embedded instruction. Verify the same boundary.

[Check your solution](Solution.md).

[All chapter projects](../../README.md)    [Next chapter. Hosting a run in ASP.NET Core](../13-RunHost/)
