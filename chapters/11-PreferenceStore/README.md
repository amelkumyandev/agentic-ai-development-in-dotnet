# Chapter 11. Memory across sessions

[Open PreferenceStore source](Program.cs)    [Project file](PreferenceStore.csproj)

[Compare the two approaches](Comparison.md)    [Comparison checks](Comparison.cs)

Distinguish a saved room preference from an instruction for one meeting. The two profiles, permissions and dates are synthetic.

Run from this folder with the .NET 11 SDK.

```shell
dotnet run -c Release
```

A second .NET process reads the saved files. Alex gets Digital after a one-meeting Whiteboard request. Sam gets Whiteboard. A replacement without consent leaves the old preference intact. At the exact expiry instant Alex has no active preference. Deleting Alex's file preserves Sam's preference.

The program uses a fresh temporary directory and removes it on exit. Rerun to reset. This single-writer exercise stores plain test data. It assumes trusted account identities and omits real account authentication.

**Exercise.** Cache a preference, delete its backing file and demonstrate how to avoid a stale cache hit.

[Check your solution](Solution.md).

[All chapter projects](../../README.md)    [Next chapter. When a document gives the agent an order](../12-EvidenceBoundary/)
