# Chapter 14. A write whose reply was lost

[Open MoveLedger source](Program.cs)    [Project file](MoveLedger.csproj)

[Compare the two approaches](Comparison.md)    [Comparison checks](Comparison.cs)

Follow one approved operation, M7, through three synthetic delivery schedules. Predict what a missing reply tells the host.

Run from this folder with the .NET 11 SDK.

```shell
dotnet run -c Release
```

The uninterrupted move commits. Loss before delivery and loss after commit both initially look unknown. A missing receipt blocks M8. Only an identical, still-authorized M7 can be replayed under this service contract. After a lost reply to a completed change, the lookup confirms the existing move. Every schedule ends with one change to Birch at 13:00 and one receipt. A separate competing edit prevents stale M7 from overwriting Oak.

Rerun for fresh state. The service is a serialized, in-memory simulation. It assumes one indivisible operation and retained receipts. It cannot recover from process failure. A real service needs its own matching guarantees.

**Exercise.** Remove the payload check from `Lookup` and observe the result of reusing M7 for Oak. Restore the protection.

[Check your solution](Solution.md).

[All chapter projects](../../README.md)    [Next chapter. Resume a long-running workflow](../15-ResumeReview/)
