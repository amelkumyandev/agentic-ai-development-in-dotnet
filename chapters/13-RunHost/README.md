# Chapter 13. Hosting a run in ASP.NET Core

[Open RunHost source](Program.cs)    [Project file](RunHost.csproj)

[Compare the two approaches](Comparison.md)    [Comparison checks](Comparison.cs)

A local ASP.NET Core service streams progress to its own HTTP caller. Compare two available slots with one. Neither configuration queues excess requests. The scripted slow read waits for cancellation.

Run from this folder with the .NET 11 SDK.

```shell
dotnet run -c Release
```

The caller reads the first event and holds the connection open. With two slots, a competing request gets HTTP 200 and three events. With one slot, it gets HTTP 429 and zero events. In both runs, disposing the first response disconnects the reader. The host verifies that it cancelled the read after one event and released the slot. A fresh request then receives three ordered events under one new run ID. Completion confirms a read only.

The service binds an ephemeral IPv4 loopback port, bypasses proxies and shuts down after the checks. A 20-second guard fails stalled runs. Rerun for a fresh host. This demo has no booking side effects.

**Exercise.** Distinguish a disconnected reader from a host deadline.

[Check your solution](Solution.md).

[All chapter projects](../../README.md)    [Next chapter. A write whose reply was lost](../14-MoveLedger/)
