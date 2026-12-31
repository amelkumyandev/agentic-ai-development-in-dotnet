# Chapter 8. Approval for one specific action

[Open ApprovalDesk source](Program.cs)    [Project file](ApprovalDesk.csproj)

An organizer approves a particular room, time and meeting version. Predict what happens if the organizer loses edit permission before dispatch.

Run from this folder with the .NET 11 SDK.

```shell
dotnet run -c Release
```

The synthetic calendar starts at 15:00 UTC. The 14:00 request, a changed room, a different caller, expiry and revoked permission all leave the write count at zero. Restoring permission admits the original 13:00 request. A replay sees version 8 and leaves the count at one.

Rerun to reset the in-memory calendar. The host supplies trusted approval and identity fixtures. This sequential exercise omits authentication and concurrent writes.

**Exercise.** Remove the permission check temporarily. Which case exposes the mistake? Restore it and test a transfer of ownership.

[Check your solution](Solution.md).

[All chapter projects](../../README.md)    [Next chapter. Retrieve evidence the user may see](../09-PolicySearch/)
