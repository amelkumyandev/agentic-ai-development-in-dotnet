# Chapter 20. Release the scheduling assistant

[Open ReviewDesk source](Program.cs)    [Project file](ReviewDesk.csproj)

Run `dotnet run -c Release` from this folder. The console acts as the client. Follow an approved move from a local directory to a booking service and inspect its receipt after a simulated rollback.

1. A read-only shadow plan picks the latest room. The expected result is the earliest one. The check blocks that release before any write.
2. The corrected plan proposes Birch at 13:00. The host rejects a changed room under the same approval. It records M7 before submitting the approved move.
3. A lost reply leaves M7 pending. A replacement host disables new writes and checks the receipt. It confirms one move. A second reconciliation finds nothing left to do.
4. M8 has no receipt. The host keeps it pending for review.

A single process owns these synthetic fixtures. The booking service and pending queue outlive the host object. Restarting the entire process resets both. This example isolates rollout decisions and does not exercise a network, model, durable queue or production deployment.

**Exercise** Retry the corrected plan while M7 is pending. Assert that the host returns `Paused` and the service still has one write.

[Compare the two approaches](Comparison.md)    [Check your solution](Solution.md)

[All chapter projects](../../README.md)
