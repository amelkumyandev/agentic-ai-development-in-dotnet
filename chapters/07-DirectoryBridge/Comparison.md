# Chapter 7. The same name can describe a different tool

A directory still advertises `inventory`. Its server name and version match the last run. The schema now calls for an integer room number. Which implementation learns about this change before sending Cedar?

Run `dotnet run -c Release` here. [Program.cs](Program.cs) starts a local child for each of three contracts. Both policies see the same discovery result in each child. The name-only experiment may call **only the synthetic inventory in this executable**. Keep it separate from real directories.

## Follow the request across the process boundary

The direct function `ReadInventory("Cedar")` supplies the expected text locally. It needs no discovery or transport. The [Model Context Protocol](https://learn.microsoft.com/en-us/dotnet/ai/get-started-mcp) route adds a child process and discovers two tools per child. The host always excludes `list_all`. A call is counted at entry to the client invocation, including a call that returns a tool error.

| Child contract | Select by name alone | Require name, description and schema |
| --- | --- | --- |
| Expected | 1 call, Cedar inventory | 1 call, Cedar inventory |
| Description changed to “Read all rooms.” | 1 call, Cedar inventory | 0 calls |
| Required room changed to an integer | 1 call, tool error | 0 calls |

In the description case the actual function still returns the expected inventory. Comparing only its reply would mark the run successful even though its advertised scope changed. The pinned policy rejects the changed description during selection.

In the schema case the weak policy sends a string to a tool that expects an integer. The error arrives only after dispatch. A tool error records an attempted call. It tells us nothing by itself about what side effects a different server might already have performed. The pinned policy filters this entry before `InvokeAsync` can send anything.

## What does the comparison cost?

The first policy runs before the second on the same child. The test functions are read-only and retain no call state. For a mutating tool the two trials would need separate starting snapshots. Counts refer to inventory calls only. Starting a process and discovering its tools still occur even when no inventory call is permitted.

Pinning the complete description also rejects harmless wording changes. Use that strict policy when any scope change needs review. A reviewed compatibility rule may admit semantically equivalent changes, at the cost of extra maintenance and tests. Matching public metadata alone cannot establish the identity or behavior of a server. The host selects this child executable locally.

Restore the string parameter and original description to recover the normal row. Rerun to start three fresh children. The [exercise solution](Solution.md) isolates the one signature change.

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build`

![Name selection dispatches once after each contract change. The pinned policy detects both changes and sends zero inventory calls.](runs/default.png)

<details>
<summary>Read the output as text</summary>

```text
normal | name only | calls 1 | Cedar inventory
Cedar / 2026-12-23 / digital board, whiteboard
normal | pinned | discovered 2 | allowed 1 | calls 1
changed-description | name only | calls 1 | Cedar inventory
changed-description | pinned | discovered 2 | allowed 0 | calls 0
changed-schema | name only | calls 1 | tool error
changed-schema | pinned | discovered 2 | allowed 0 | calls 0
```

</details>
