# Chapter 15. Resume a long-running workflow

[Open ResumeReview source](Program.cs)    [Project file](ResumeReview.csproj)

Run `dotnet run -c Release` in this directory. Predict the receipt count after a crash between a booking and the next saved workflow step.

The console writes two temporary JSON files, then reloads them to simulate a restart. The first recovery reports `Confirmed` with one receipt even though approval has since expired. Run the same recovery again and look for `AlreadyComplete`. When the ledger is empty, an expired approval blocks the move. A different room under M7 triggers `Conflict`.

This example assumes one writer and complete file writes. Its crash occurs between those writes. With a remote service, an absent record may still mean an operation is in flight. Pause until its status can be established.

The program cleans up the files on exit. Run again to reset. **Exercise** Add a supported version 2 checkpoint with a policy revision and verify that a mismatched revision cannot submit a move.

[Compare the two approaches](Comparison.md)    [Check your solution](Solution.md)

[All chapter projects](../../README.md)    [Next chapter. When a second agent helps](../16-HandoffDesk/)
