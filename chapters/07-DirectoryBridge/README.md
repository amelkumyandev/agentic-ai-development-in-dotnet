# Chapter 7. Connect a tool through the Model Context Protocol

[Open DirectoryBridge source](Program.cs)    [Project file](DirectoryBridge.csproj)

Call a local directory through the [Model Context Protocol](https://learn.microsoft.com/en-us/dotnet/ai/get-started-mcp). The host launches this executable as a child over standard input and output. The synthetic server advertises two tools. Only one may pass the name, description and input-schema checks.

[Compare the two approaches in code](Comparison.md)    Trace contract drift before and after dispatch.

## Run

From this directory, run

```shell
dotnet run -c Release
```

Both policies get the same dated Cedar inventory as the direct call from the first server. Each admits one of two tools and calls it once. The unapproved `list_all` tool remains unavailable.

## Failure check and reset

New child processes advertise a changed description and then a changed schema. The pinned route makes zero calls on both. The name-only experiment makes one synthetic call in each case. The executable is chosen locally. Checking the advertised name and version only checks compatibility. A failed assertion exits with a nonzero status.

Each check disposes its client and each server exits when its input closes. A 20-second deadline bounds each client operation sequence. Restart the program to recreate the local processes.

## Exercise

Change the room parameter from a string to an integer in the test server. Predict the discovery and dispatch counts for each policy. Explain why reverting only the name or description cannot restore compatibility.

[Check your solution](Solution.md)

[All chapter projects](../../README.md)    [Next chapter. Approval for one specific action](../08-ApprovalDesk/)
