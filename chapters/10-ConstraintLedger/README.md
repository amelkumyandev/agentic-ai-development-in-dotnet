# Chapter 10. How context drifts during a run

[Open ConstraintLedger source](Program.cs)    [Project file](ConstraintLedger.csproj)

[Compare the two approaches](Comparison.md)    [Comparison checks](Comparison.cs)

Trace the first missing time constraint. The conversation, parsed deadlines and two summaries are scripted. No model parses the text.

Run from this folder with the .NET 11 SDK.

```shell
dotnet run -c Release
```

Summary S1 preserves U1. S2 loses “before three” and admits 15:00 in a proposed search. Keeping just the last three turns also loses U1. The host recovers the confirmed deadline from the full record. Only 14:30 qualifies in both searches.

Change the second search from `t < ledger.Before` to `t <= ledger.Before` and watch the boundary check fail. Restore the strict comparison. Rerun to reset the conversation.

**Exercise.** Give the organizer a way to replace the original deadline. Can a directory entry override the correction?

[Check your solution](Solution.md).

[All chapter projects](../../README.md)    [Next chapter. Memory across sessions](../11-PreferenceStore/)
