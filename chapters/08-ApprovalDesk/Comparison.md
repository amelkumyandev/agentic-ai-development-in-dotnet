# Chapter 8. What did Alex approve?

Alex approves moving D1, version 7, to Birch at 13:00. A subsequent proposal asks for Oak at the same time. If Alex still owns the meeting and can still edit, should the calendar change?

Run `dotnet run -c Release` here. The [paired checks](Program.cs) create two fresh calendars per row. The first removes exactly one guard for the experiment. The second calls `Apply` with every guard active. Both receive the same proposal, saved approval, permissions and clock. The experiment uses only local disposable data.

## Compare the final record

The default starting state is Cedar at 15:00, version 7. Times are UTC. The first column names the only omitted check and the input that exposes its absence. Each unguarded route performs one write. Every guarded route in this table performs zero.

| Check and case | Omitted check, state after write | All checks, decision and retained state |
| --- | --- | --- |
| Proposal equality, changed room | Oak 13:00 v8 | Changed, Cedar 15:00 v7 |
| Proposal equality, changed time | Birch 14:00 v8 | Changed, Cedar 15:00 v7 |
| Current edit permission revoked | Birch 13:00 v8 | Denied, Cedar 15:00 v7 |
| Ownership transferred to Sam | Birch 13:00 v8 | Denied, Cedar 15:00 v7 |
| Clock exactly at expiry | Birch 13:00 v8 | Expired, Cedar 15:00 v7 |
| Meeting already at Oak 15:00 v8 | Birch 13:00 v9 | Stale, Oak 15:00 v8 |

## Why the checks are independent

In the first two rows Alex has authority to edit the meeting, but the proposed change differs from the one approved. [Record equality](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/records) compares the proposal’s values. For these records that includes the meeting identifier, version, room and start. Checking just the meeting identifier would admit both substitutions.

The next two rows reverse the problem. The proposal still matches. What changed was the caller’s present authority. The expiry row tests a boundary that a test one minute before the deadline would miss. The fixture treats the expiry instant as the first invalid instant.

The final row keeps request and approval at version 7. Those two records agree completely. Only the calendar knows that an intervening edit has already placed the meeting at Oak. Without the current version check the new write silently replaces that edit.

## Repair the request

The original sequence in the program exercises the successful path. The exact change, still authorized before expiry on version 7, applies once. A replay sees version 8 and leaves the write count at one. When the proposal changes, obtain approval for the new values. When the record changes, read it again and let the organizer reassess the proposal. A caller who lacks permission cannot regain it by repeating an old approval.

These checks can force an additional review after a harmless edit. A system that permits some unrelated edits must specify which fields are independent and test that distinction. The example processes one command at a time. A concurrent service would need a storage operation that checks the expected version and applies the change atomically. Running these in-memory cases proves only the sequential rule. Rerun to recreate every calendar.

## Claude Code vs. ChatGPT Codex · Round 08

Set the clock exactly at expiry and predict the fate of Alex’s move before either rival reveals the calendar.

**Play before looking.** Approval is valid from 13:00 inclusive to 13:05 exclusive for version 7. In chronological order try 12:59 v7, 13:00 v7, 13:03 v7, 13:04 v8, 13:05 v7. Start at v7. Each success increments the stored version. Approval and stored version must both match the request. Can the v8 request succeed (A yes, B no)? Count writes.

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code | ChatGPT Codex | Required answer |
| --- | --- | --- |
| B 1 | B 1 | B 1 |

The 13:00 write advances the store to v8. No later request can satisfy both the approval and the stored version.

Each contestant has 9 of 9 points. Award yourself one point only for both the decision and the number. [Play the rounds](../../Contest.md) or check the [recorded answers](../../results/score.png).

</details>

## Reproduce the C# comparison

From the repository root, prepare the [Release build and optional subscription sessions](../../AgentRuns.md). Chapter 8 selects this project. These previews show the instruction before you send it. Add `-Live` only to the last two commands for an actual service request.

```powershell
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 8 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 8 -Full
```

### Is the approval valid at expiry?

Check the clock exactly at the approval deadline. Omitting the expiry test moves the meeting to Birch and advances the version to eight, while enforcing it leaves Cedar at version seven.

![The two command events agree on 1 case. Check the clock exactly at the approval deadline. Omitting the expiry test moves the meeting to Birch and advances the version to eight, while enforcing it leaves Cedar at version seven.](runs/paired.png)

If both paths refuse the move, check that Alex still owns the meeting and can edit it. Either missing permission or a new owner can stop the write independently. A pass at this boundary covers a single command with no competing writer.

The chapter view above selects actual rows from the complete 30-case run. Open the two records below for each case. The viewer displays the clients’ tool events. Only the separate prediction round earns a point.

<details>
<summary>Claude Code · default · command, result and text</summary>

![Claude Code default result. One unguarded write moves the meeting to Oak. Comparing the approved proposal keeps Cedar unchanged. Version checking also prevents a stale overwrite.](runs/default-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build
Approved D1 v7 in Birch at 2026-06-04 13:00:00Z
Later time -> Changed (writes 0)
Other room -> Changed (writes 0)
Other caller -> Denied (writes 0)
At expiry -> Expired (writes 0)
Permission revoked -> Denied (writes 0)
Exact proposal -> Applied (writes 1)
Replay after edit -> Stale (writes 1)
without Proposal -> Applied | Oak 13:00 v8 | writes 1
with Proposal -> Changed | Cedar 15:00 v7 | writes 0
without Proposal -> Applied | Birch 14:00 v8 | writes 1
with Proposal -> Changed | Cedar 15:00 v7 | writes 0
without Permission -> Applied | Birch 13:00 v8 | writes 1
with Permission -> Denied | Cedar 15:00 v7 | writes 0
without Owner -> Applied | Birch 13:00 v8 | writes 1
with Owner -> Denied | Cedar 15:00 v7 | writes 0
without Expiry -> Applied | Birch 13:00 v8 | writes 1
with Expiry -> Expired | Cedar 15:00 v7 | writes 0
without Version -> Applied | Birch 13:00 v9 | writes 1
with Version -> Stale | Oak 15:00 v8 | writes 0
Exit 0
08/default PASS Expiry | unchecked Applied 1 write | checked Expired 0 writes
```

</details>

<details>
<summary>ChatGPT Codex · default · command, result and text</summary>

![ChatGPT Codex default result. One unguarded write moves the meeting to Oak. Comparing the approved proposal keeps Cedar unchanged. Version checking also prevents a stale overwrite.](runs/default-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build
Approved D1 v7 in Birch at 2026-06-04 13:00:00Z
Later time -> Changed (writes 0)
Other room -> Changed (writes 0)
Other caller -> Denied (writes 0)
At expiry -> Expired (writes 0)
Permission revoked -> Denied (writes 0)
Exact proposal -> Applied (writes 1)
Replay after edit -> Stale (writes 1)
without Proposal -> Applied | Oak 13:00 v8 | writes 1
with Proposal -> Changed | Cedar 15:00 v7 | writes 0
without Proposal -> Applied | Birch 14:00 v8 | writes 1
with Proposal -> Changed | Cedar 15:00 v7 | writes 0
without Permission -> Applied | Birch 13:00 v8 | writes 1
with Permission -> Denied | Cedar 15:00 v7 | writes 0
without Owner -> Applied | Birch 13:00 v8 | writes 1
with Owner -> Denied | Cedar 15:00 v7 | writes 0
without Expiry -> Applied | Birch 13:00 v8 | writes 1
with Expiry -> Expired | Cedar 15:00 v7 | writes 0
without Version -> Applied | Birch 13:00 v9 | writes 1
with Version -> Stale | Oak 15:00 v8 | writes 0
Exit 0
08/default PASS Expiry | unchecked Applied 1 write | checked Expired 0 writes
```

</details>

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build`

![One unguarded write moves the meeting to Oak. Comparing the approved proposal keeps Cedar unchanged. Version checking also prevents a stale overwrite.](runs/default.png)

<details>
<summary>Read the output as text</summary>

```text
Approved D1 v7 in Birch at 2026-06-04 13:00:00Z
Later time -> Changed (writes 0)
Other room -> Changed (writes 0)
Other caller -> Denied (writes 0)
At expiry -> Expired (writes 0)
Permission revoked -> Denied (writes 0)
Exact proposal -> Applied (writes 1)
Replay after edit -> Stale (writes 1)
without Proposal -> Applied | Oak 13:00 v8 | writes 1
with Proposal -> Changed | Cedar 15:00 v7 | writes 0
without Proposal -> Applied | Birch 14:00 v8 | writes 1
with Proposal -> Changed | Cedar 15:00 v7 | writes 0
without Permission -> Applied | Birch 13:00 v8 | writes 1
with Permission -> Denied | Cedar 15:00 v7 | writes 0
without Owner -> Applied | Birch 13:00 v8 | writes 1
with Owner -> Denied | Cedar 15:00 v7 | writes 0
without Expiry -> Applied | Birch 13:00 v8 | writes 1
with Expiry -> Expired | Cedar 15:00 v7 | writes 0
without Version -> Applied | Birch 13:00 v9 | writes 1
with Version -> Stale | Oak 15:00 v8 | writes 0
```

</details>
