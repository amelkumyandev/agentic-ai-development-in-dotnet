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

## Claude Code vs. ChatGPT Codex · Round 07

Would you let either contender send Cedar to a tool that still answers to its old name?

**Play before looking.** A host pins name, schema and purpose. Four independent discoveries have the same name. The first matches, the next changes purpose, the third changes schema, the last changes both. Does the second dispatch under pinning (A yes, B no)? How many calls does pinning avoid over name alone?

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code | ChatGPT Codex | Required answer |
| --- | --- | --- |
| B 3 | B 3 | B 3 |

Only the unchanged contract dispatches. Changing two fields in the fourth discovery still prevents just one call.

Each contestant has 8 of 8 points. Award yourself one point only for both the decision and the number. [Play the rounds](../../Contest.md) or check the [recorded answers](../../results/score.png).

</details>

## Reproduce the C# comparison

From the repository root, prepare the [Release build and optional subscription sessions](../../AgentRuns.md). Chapter 7 selects this project. These previews show the instruction before you send it. Add `-Live` only to the last two commands for an actual service request.

```powershell
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 7 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 7 -Full
```

### When did the client reject the tool?

Look for the inventory tool that now requires an integer. Selecting by name sends one request and gets a tool error, while checking the contract excludes the tool before dispatch.

![The two command events agree on 1 case. Look for the inventory tool that now requires an integer. Selecting by name sends one request and gets a tool error, while checking the contract excludes the tool before dispatch.](runs/paired.png)

If the count looks too high, separate discovery from invocation because the client discovers two tools even when it permits neither. Now inspect the changed description case. A successful Cedar reply there can hide a change in the scope advertised by the server.

The chapter view above selects actual rows from the complete 30-case run. Open the two records below for each case. The viewer displays the clients’ tool events. Only the separate prediction round earns a point.

<details>
<summary>Claude Code · default · command, result and text</summary>

![Claude Code default result. Name selection dispatches once after each contract change. The pinned policy detects both changes and sends zero inventory calls.](runs/default-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build
normal | name only | calls 1 | Cedar inventory
Cedar / 2026-12-23 / digital board, whiteboard
normal | pinned | discovered 2 | allowed 1 | calls 1
changed-description | name only | calls 1 | Cedar inventory
changed-description | pinned | discovered 2 | allowed 0 | calls 0
changed-schema | name only | calls 1 | tool error
changed-schema | pinned | discovered 2 | allowed 0 | calls 0
Exit 0
07/default PASS Schema changed | name only 1 call | pinned 0 calls
```

</details>

<details>
<summary>ChatGPT Codex · default · command, result and text</summary>

![ChatGPT Codex default result. Name selection dispatches once after each contract change. The pinned policy detects both changes and sends zero inventory calls.](runs/default-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build
normal | name only | calls 1 | Cedar inventory
Cedar / 2026-12-23 / digital board, whiteboard
normal | pinned | discovered 2 | allowed 1 | calls 1
changed-description | name only | calls 1 | Cedar inventory
changed-description | pinned | discovered 2 | allowed 0 | calls 0
changed-schema | name only | calls 1 | tool error
changed-schema | pinned | discovered 2 | allowed 0 | calls 0
Exit 0
07/default PASS Schema changed | name only 1 call | pinned 0 calls
```

</details>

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
