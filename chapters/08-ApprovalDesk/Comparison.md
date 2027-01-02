# Chapter 8. What did Alex approve?

Alex approves moving D1, version 7, to Birch at 13:00. A subsequent proposal asks for Oak at the same time. If Alex still owns the meeting and can still edit, should the calendar change?

[Chapter 8 project](README.md) · [Worked solution](Solution.md) · [Scoring rules](../../Contest.md)

## Claude Code vs. ChatGPT Codex · Round 08

Set the clock exactly at expiry and predict the fate of Alex’s move before either rival reveals the calendar.

**Play before looking.** Approval is valid from 13:00 inclusive to 13:05 exclusive for version 7. In chronological order try 12:59 v7, 13:00 v7, 13:03 v7, 13:04 v8, 13:05 v7. Start at v7. Each success increments the stored version. Approval and stored version must both match the request. Can the v8 request succeed (A yes, B no)? Count writes.

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| B 1 | B 1 | B 1 |

The 13:00 write advances the store to v8. No later request can satisfy both the approval and the stored version.

Claude Code has 9 of 9 points. ChatGPT Codex has 9 of 9 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>

## Reproduce the C# comparison

For Round 08, fold a sheet into two columns. Keep the approved version on the left and update the stored version on the right only when a write succeeds. Try [the time sequence](runs/round.txt) after recording your choice. The separate `window` fixture uses a different schedule.

Use PowerShell 7.3 or later at the repository root. The first command prepares the Release build and runs the starter. The second runs the comparisons locally. The last two preview the separate subscription requests. Review [the setup and limits](../../AgentRuns.md) before adding `-Live` to either preview.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 8
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 8 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 8 -Full
```

The [tested project](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/d5d04c0f9747ceef63d06aef2acead2dfcf3d993/chapters/08-ApprovalDesk) ran on Windows x64 with SDK 11.0.101, net11.0, .NET 11.0.1 and C# 15. Run individual commands in this project folder. Start a new process to reset the fixture.

The full suite includes the sql case and requires SQL Server Express LocalDB on Windows. For the eighteen other cases, run `dotnet run -c Release -- portable` in this folder. See [setup, code and reset instructions](README.md). Each run creates new local state. Each case checks the decisions and effects it claims. Compare the saved state and the reply even when the final room agrees.

### What the two clients ran

[Model identifiers and limits](../../AgentRuns.md#what-the-model-labels-establish) · [All comparisons](../../Comparisons.md)

Claude Code ‒ Opus 5.6 (client 2.1.335) and ChatGPT Codex ‒ GPT-6.3 Astra (client 0.180.0-alpha.5.1) each ran the same chapter command. We explicitly selected `high` effort in both clients. The shared label cannot establish equal reasoning budgets. The application uses local test data. A successful run earns no prediction points.

The Windows viewer shows recorded command events. Paired views select one result per case. The direct and client captures below include the full case output. A pass means the program reproduced the expected behavior, including deliberate failures. If a result differs, compare the command and exit status first, then find the first output line that diverges.

![Both clients ran the nine starter, exercise and prediction checks.](runs/paired.png)

*Both clients · first group* · [Read both client results as text](runs/paired.txt)

![Both clients ran the ten storage, delegation and Part II lab checks.](runs/paired-advanced.png)

*Both clients · advanced cases* · [Read both client results as text](runs/paired-advanced.txt)

## What did Alex approve?

[Consent.cs](Consent.cs) compares identical fresh meetings in each pair. The first row ties. Change just the room, time or guest. The short trace prints the saved room and version. The assertion also checks the saved start and guest. An authorized organizer can still be presented with a move they never approved. Matching the complete record protects these fields. It adds a new review when even one covered detail changes.

`dotnet run -c Release --no-build`

![Omitting proposal equality writes Oak once. Binding the proposal keeps Cedar at version 7 with zero writes.](runs/default.png)

*Direct run · default · exit 0* · [Command and result](runs/default.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Input            omit one guard        all guards
                 outcome / room / version / writes
unchanged        Applied/Birch/v8/1    Applied/Birch/v8/1
room Oak         Applied/Oak/v8/1      Changed/Cedar/v7/0
start 14:00      Applied/Birch/v8/1    Changed/Cedar/v7/0
guest Lee        Applied/Birch/v8/1    Changed/Cedar/v7/0
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · default · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Omitting proposal equality writes Oak once. Binding the proposal keeps Cedar at version 7 with zero writes.](runs/default-claude.png)

*Claude Code ‒ Opus 5.6 · default · exit 0* · [Command and result](runs/default-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build
Input            omit one guard        all guards
                 outcome / room / version / writes
unchanged        Applied/Birch/v8/1    Applied/Birch/v8/1
room Oak         Applied/Oak/v8/1      Changed/Cedar/v7/0
start 14:00      Applied/Birch/v8/1    Changed/Cedar/v7/0
guest Lee        Applied/Birch/v8/1    Changed/Cedar/v7/0
Exit 0
08/default PASS Oak Applied/Oak/v8/1 vs Changed/Cedar/v7/0
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · default · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Omitting proposal equality writes Oak once. Binding the proposal keeps Cedar at version 7 with zero writes.](runs/default-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · default · exit 0* · [Command and result](runs/default-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build
Input            omit one guard        all guards
                 outcome / room / version / writes
unchanged        Applied/Birch/v8/1    Applied/Birch/v8/1
room Oak         Applied/Oak/v8/1      Changed/Cedar/v7/0
start 14:00      Applied/Birch/v8/1    Changed/Cedar/v7/0
guest Lee        Applied/Birch/v8/1    Changed/Cedar/v7/0
Exit 0
08/default PASS Oak Applied/Oak/v8/1 vs Changed/Cedar/v7/0
```

</details>

## What the organizer sees

Each formatter receives the same two records. A changed room is visible either way. Changing just the guest produces an identical destination string. The longer format includes the original room, time and version and compares the affected guest. It takes more space and reveals a name to the reviewer. It cannot establish that the person read it.

`dotnet run -c Release --no-build -- preview`

![The short preview says Birch 13:00 for both Kim and Lee. The expanded preview shows the guest change.](runs/preview.png)

*Direct run · preview · exit 0* · [Command and result](runs/preview.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
UTC   destination   inspected move and affected guest
D1    Birch 13:00   D1 v7 Cedar 15:00 -> Birch 13:00 | Kim -> Kim
D1    Birch 13:00   D1 v7 Cedar 15:00 -> Birch 13:00 | Kim -> Lee
D1    Oak 13:00     D1 v7 Cedar 15:00 -> Oak 13:00 | Kim -> Kim
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · preview · command, result and text</summary>

![Claude Code ‒ Opus 5.6. The short preview says Birch 13:00 for both Kim and Lee. The expanded preview shows the guest change.](runs/preview-claude.png)

*Claude Code ‒ Opus 5.6 · preview · exit 0* · [Command and result](runs/preview-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- preview
UTC   destination   inspected move and affected guest
D1    Birch 13:00   D1 v7 Cedar 15:00 -> Birch 13:00 | Kim -> Kim
D1    Birch 13:00   D1 v7 Cedar 15:00 -> Birch 13:00 | Kim -> Lee
D1    Oak 13:00     D1 v7 Cedar 15:00 -> Oak 13:00 | Kim -> Kim
Exit 0
08/preview PASS Both show Birch 13:00 | guest Kim vs Lee
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · preview · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. The short preview says Birch 13:00 for both Kim and Lee. The expanded preview shows the guest change.](runs/preview-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · preview · exit 0* · [Command and result](runs/preview-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- preview
UTC   destination   inspected move and affected guest
D1    Birch 13:00   D1 v7 Cedar 15:00 -> Birch 13:00 | Kim -> Kim
D1    Birch 13:00   D1 v7 Cedar 15:00 -> Birch 13:00 | Kim -> Lee
D1    Oak 13:00     D1 v7 Cedar 15:00 -> Oak 13:00 | Kim -> Kim
Exit 0
08/preview PASS Both show Birch 13:00 | guest Kim vs Lee
```

</details>

## Who can still execute the move?

The actor comes from the trusted host fixture. The grant and room stay fixed. Omitting permission admits Alex after revocation. Omitting the actor comparison admits Sam while Alex still owns D1. A successful identity check alone settles neither question. The control leaves every condition true.

`dotnet run -c Release --no-build -- authority`

![A fresh permission check blocks a revoked caller. Identifying Sam separately also blocks reuse of Alex’s approval.](runs/authority.png)

*Direct run · authority · exit 0* · [Command and result](runs/authority.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Input            omit one guard        all guards
                 outcome / room / version / writes
Alex may edit    Applied/Birch/v8/1    Applied/Birch/v8/1
revoked          Applied/Birch/v8/1    Denied/Cedar/v7/0
caller Sam       Applied/Birch/v8/1    Denied/Cedar/v7/0
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · authority · command, result and text</summary>

![Claude Code ‒ Opus 5.6. A fresh permission check blocks a revoked caller. Identifying Sam separately also blocks reuse of Alex’s approval.](runs/authority-claude.png)

*Claude Code ‒ Opus 5.6 · authority · exit 0* · [Command and result](runs/authority-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- authority
Input            omit one guard        all guards
                 outcome / room / version / writes
Alex may edit    Applied/Birch/v8/1    Applied/Birch/v8/1
revoked          Applied/Birch/v8/1    Denied/Cedar/v7/0
caller Sam       Applied/Birch/v8/1    Denied/Cedar/v7/0
Exit 0
08/authority PASS revoked Applied/Birch/v8/1 Denied/Cedar/v7/0
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · authority · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. A fresh permission check blocks a revoked caller. Identifying Sam separately also blocks reuse of Alex’s approval.](runs/authority-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · authority · exit 0* · [Command and result](runs/authority-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- authority
Input            omit one guard        all guards
                 outcome / room / version / writes
Alex may edit    Applied/Birch/v8/1    Applied/Birch/v8/1
revoked          Applied/Birch/v8/1    Denied/Cedar/v7/0
caller Sam       Applied/Birch/v8/1    Denied/Cedar/v7/0
Exit 0
08/authority PASS revoked Applied/Birch/v8/1 Denied/Cedar/v7/0
```

</details>

## Which side owns the last instant?

The approval begins at 09:00 inclusive and ends at 09:10 exclusive. All five rows begin from version 7, so an earlier success cannot hide an expiry bug. The first minute fails as Early, the start succeeds, the minute before expiry succeeds and the final two fail. A single clock sample makes this sequential policy reproducible. The database study considers a later change.

`dotnet run -c Release --no-build -- window`

![At 09:10 UTC the unchecked path writes Birch. The guarded one returns Expired with no write.](runs/window.png)

*Direct run · window · exit 0* · [Command and result](runs/window.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Input            omit one guard        all guards
                 outcome / room / version / writes
08:59            Applied/Birch/v8/1    Early/Cedar/v7/0
09:00            Applied/Birch/v8/1    Applied/Birch/v8/1
09:09            Applied/Birch/v8/1    Applied/Birch/v8/1
09:10            Applied/Birch/v8/1    Expired/Cedar/v7/0
09:11            Applied/Birch/v8/1    Expired/Cedar/v7/0
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · window · command, result and text</summary>

![Claude Code ‒ Opus 5.6. At 09:10 UTC the unchecked path writes Birch. The guarded one returns Expired with no write.](runs/window-claude.png)

*Claude Code ‒ Opus 5.6 · window · exit 0* · [Command and result](runs/window-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- window
Input            omit one guard        all guards
                 outcome / room / version / writes
08:59            Applied/Birch/v8/1    Early/Cedar/v7/0
09:00            Applied/Birch/v8/1    Applied/Birch/v8/1
09:09            Applied/Birch/v8/1    Applied/Birch/v8/1
09:10            Applied/Birch/v8/1    Expired/Cedar/v7/0
09:11            Applied/Birch/v8/1    Expired/Cedar/v7/0
Exit 0
08/window PASS 09:10 Applied/Birch/v8/1 Expired/Cedar/v7/0
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · window · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. At 09:10 UTC the unchecked path writes Birch. The guarded one returns Expired with no write.](runs/window-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · window · exit 0* · [Command and result](runs/window-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- window
Input            omit one guard        all guards
                 outcome / room / version / writes
08:59            Applied/Birch/v8/1    Early/Cedar/v7/0
09:00            Applied/Birch/v8/1    Applied/Birch/v8/1
09:09            Applied/Birch/v8/1    Applied/Birch/v8/1
09:10            Applied/Birch/v8/1    Expired/Cedar/v7/0
09:11            Applied/Birch/v8/1    Expired/Cedar/v7/0
Exit 0
08/window PASS 09:10 Applied/Birch/v8/1 Expired/Cedar/v7/0
```

</details>

## Three ways a move can remain unapplied

One decision produces two projections. A Boolean answers whether the meeting moved. A caller deciding whether to wait, stop or close a canceled request needs the reason. The fixture asserts the unmodified calendar in every refusal and the changed record on acceptance. Canceling an unexecuted proposal does not undo an existing write.

`dotnet run -c Release --no-build -- outcomes`

![Pending, rejected and canceled all produce false and zero writes. The richer result preserves the reason.](runs/outcomes.png)

*Direct run · outcomes · exit 0* · [Command and result](runs/outcomes.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Answer     Boolean   reason      writes
Pending    False     Pending     0
No         False     Rejected    0
Canceled   False     Canceled    0
Yes        True      Applied     1
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · outcomes · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Pending, rejected and canceled all produce false and zero writes. The richer result preserves the reason.](runs/outcomes-claude.png)

*Claude Code ‒ Opus 5.6 · outcomes · exit 0* · [Command and result](runs/outcomes-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- outcomes
Answer     Boolean   reason      writes
Pending    False     Pending     0
No         False     Rejected    0
Canceled   False     Canceled    0
Yes        True      Applied     1
Exit 0
08/outcomes PASS False | Pending / Rejected / Canceled | writes 0
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · outcomes · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Pending, rejected and canceled all produce false and zero writes. The richer result preserves the reason.](runs/outcomes-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · outcomes · exit 0* · [Command and result](runs/outcomes-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- outcomes
Answer     Boolean   reason      writes
Pending    False     Pending     0
No         False     Rejected    0
Canceled   False     Canceled    0
Yes        True      Applied     1
Exit 0
08/outcomes PASS False | Pending / Rejected / Canceled | writes 0
```

</details>

## The room agrees but the write counts differ

The first two rows reuse their own calendars. Only the first request starts at version 7. The last row starts a separate pair at Oak version 8. Omitting the check there silently replaces a competing edit. A version guard can force review of an unrelated edit. A stale reply alone does not identify the writer or confirm the original outcome.

`dotnet run -c Release --no-build -- replay`

![A replay without the stored version check writes twice. With the check the second attempt is stale.](runs/replay.png)

*Direct run · replay · exit 0* · [Command and result](runs/replay.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Attempt    omit version          check version
           outcome / room / version / total writes
1          Applied/Birch/v8/1    Applied/Birch/v8/1
2          Applied/Birch/v9/2    Stale/Birch/v8/1
Fresh Oak  Applied/Birch/v9/1    Stale/Oak/v8/0
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · replay · command, result and text</summary>

![Claude Code ‒ Opus 5.6. A replay without the stored version check writes twice. With the check the second attempt is stale.](runs/replay-claude.png)

*Claude Code ‒ Opus 5.6 · replay · exit 0* · [Command and result](runs/replay-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- replay
Attempt    omit version          check version
           outcome / room / version / total writes
1          Applied/Birch/v8/1    Applied/Birch/v8/1
2          Applied/Birch/v9/2    Stale/Birch/v8/1
Fresh Oak  Applied/Birch/v9/1    Stale/Oak/v8/0
Exit 0
08/replay PASS attempt 2 Applied/Birch/v9/2 vs Stale/Birch/v8/1
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · replay · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. A replay without the stored version check writes twice. With the check the second attempt is stale.](runs/replay-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · replay · exit 0* · [Command and result](runs/replay-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- replay
Attempt    omit version          check version
           outcome / room / version / total writes
1          Applied/Birch/v8/1    Applied/Birch/v8/1
2          Applied/Birch/v9/2    Stale/Birch/v8/1
Fresh Oak  Applied/Birch/v9/1    Stale/Oak/v8/0
Exit 0
08/replay PASS attempt 2 Applied/Birch/v9/2 vs Stale/Birch/v8/1
```

</details>

## How much of the conversation did the audit retain?

The same entry is serialized alone and inside a wrapper. Both preserve the decision. The write counts compare the applied and denied operations. The full and reduced records differ only in retained text. The program deserializes the small form and compares all fields. A full transcript may help a separate investigation but carries text unrelated to this audit. Removing the message does not anonymize the remaining identifiers or prove that no other component logged it.

`dotnet run -c Release --no-build -- audit`

![Both records preserve Alex’s decision and version change. Only the full record retains the synthetic conversation.](runs/audit.png)

*Direct run · audit · exit 0* · [Command and result](runs/audit.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Full log       decision only          writes   text full/lean
Applied        D1 Alex 7->8 Applied   1        yes/no
Denied         D1 Alex 7->7 Denied    0        yes/no
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · audit · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Both records preserve Alex’s decision and version change. Only the full record retains the synthetic conversation.](runs/audit-claude.png)

*Claude Code ‒ Opus 5.6 · audit · exit 0* · [Command and result](runs/audit-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- audit
Full log       decision only          writes   text full/lean
Applied        D1 Alex 7->8 Applied   1        yes/no
Denied         D1 Alex 7->7 Denied    0        yes/no
Exit 0
08/audit PASS kept full/lean yes/no | writes 1 vs 0
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · audit · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Both records preserve Alex’s decision and version change. Only the full record retains the synthetic conversation.](runs/audit-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · audit · exit 0* · [Command and result](runs/audit-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- audit
Full log       decision only          writes   text full/lean
Applied        D1 Alex 7->8 Applied   1        yes/no
Denied         D1 Alex 7->7 Denied    0        yes/no
Exit 0
08/audit PASS kept full/lean yes/no | writes 1 vs 0
```

</details>

## Ownership changes while edit access survives

The permissive route lets the former organizer spend an approval. Edit access and caller identity both still pass. The controlled test holds the meeting version fixed to isolate ownership. In a store that versions transfers, the version guard could hide this omission. The [worked solution](Solution.md) tests the test itself.

`dotnet run -c Release --no-build -- exercise`

![Only the owner changes to Sam. The guarded host refuses the old organizer and records zero writes.](runs/exercise.png)

*Direct run · exercise · exit 0* · [Command and result](runs/exercise.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Input            omit one guard        all guards
                 outcome / room / version / writes
owner Alex       Applied/Birch/v8/1    Applied/Birch/v8/1
owner Sam        Applied/Birch/v8/1    Denied/Cedar/v7/0
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · exercise · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Only the owner changes to Sam. The guarded host refuses the old organizer and records zero writes.](runs/exercise-claude.png)

*Claude Code ‒ Opus 5.6 · exercise · exit 0* · [Command and result](runs/exercise-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- exercise
Input            omit one guard        all guards
                 outcome / room / version / writes
owner Alex       Applied/Birch/v8/1    Applied/Birch/v8/1
owner Sam        Applied/Birch/v8/1    Denied/Cedar/v7/0
Exit 0
08/exercise PASS owner Sam Applied/Birch/v8/1 Denied/Cedar/v7/0
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · exercise · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Only the owner changes to Sam. The guarded host refuses the old organizer and records zero writes.](runs/exercise-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · exercise · exit 0* · [Command and result](runs/exercise-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- exercise
Input            omit one guard        all guards
                 outcome / room / version / writes
owner Alex       Applied/Birch/v8/1    Applied/Birch/v8/1
owner Sam        Applied/Birch/v8/1    Denied/Cedar/v7/0
Exit 0
08/exercise PASS owner Sam Applied/Birch/v8/1 Denied/Cedar/v7/0
```

</details>

## Round 08. Two versions must agree

Start at version 7. The interval here is 13:00 through just before 13:05. All five attempts share a calendar within each route. The request at 13:04 changes only the version on the proposal. The simpler branch makes a second write. The scored rule binds the approved version as well. At expiry both branches stop. Reproduction earns no prediction points.

`dotnet run -c Release --no-build -- round`

![At 13:04 the request matches the stored version but differs from the approval. The complete policy has made one write.](runs/round.png)

*Direct run · round · exit 0* · [Command and result](runs/round.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
UTC    ask  stored version only     stored + approved
            outcome / room / version / total writes
12:59  v7   Early/Cedar/v7/0        Early/Cedar/v7/0
13:00  v7   Applied/Birch/v8/1      Applied/Birch/v8/1
13:03  v7   Stale/Birch/v8/1        Stale/Birch/v8/1
13:04  v8   Applied/Birch/v9/2      Changed/Birch/v8/1
13:05  v7   Expired/Birch/v9/2      Expired/Birch/v8/1
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · round · command, result and text</summary>

![Claude Code ‒ Opus 5.6. At 13:04 the request matches the stored version but differs from the approval. The complete policy has made one write.](runs/round-claude.png)

*Claude Code ‒ Opus 5.6 · round · exit 0* · [Command and result](runs/round-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- round
UTC    ask  stored version only     stored + approved
            outcome / room / version / total writes
12:59  v7   Early/Cedar/v7/0        Early/Cedar/v7/0
13:00  v7   Applied/Birch/v8/1      Applied/Birch/v8/1
13:03  v7   Stale/Birch/v8/1        Stale/Birch/v8/1
13:04  v8   Applied/Birch/v9/2      Changed/Birch/v8/1
13:05  v7   Expired/Birch/v9/2      Expired/Birch/v8/1
Exit 0
08/round PASS 13:04 v8 Applied/Birch/v9/2 Changed/Birch/v8/1
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · round · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. At 13:04 the request matches the stored version but differs from the approval. The complete policy has made one write.](runs/round-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · round · exit 0* · [Command and result](runs/round-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- round
UTC    ask  stored version only     stored + approved
            outcome / room / version / total writes
12:59  v7   Early/Cedar/v7/0        Early/Cedar/v7/0
13:00  v7   Applied/Birch/v8/1      Applied/Birch/v8/1
13:03  v7   Stale/Birch/v8/1        Stale/Birch/v8/1
13:04  v8   Applied/Birch/v9/2      Changed/Birch/v8/1
13:05  v7   Expired/Birch/v9/2      Expired/Birch/v8/1
Exit 0
08/round PASS 13:04 v8 Applied/Birch/v9/2 Changed/Birch/v8/1
```

</details>

## The competing editor wins the gap

[Store.cs](Store.cs) loads Cedar 6 before a second context edits the same row. Both branches use ExecuteUpdate and compute the next version in the database. Only one predicates the update on the original version. Without a competing edit both write Birch 7. A deletion also yields zero rows. No parallel timing assumptions enter the test.

`dotnet run -c Release --no-build -- race`

![A key-only update overwrites Oak. The version predicate updates zero rows and preserves Oak 7.](runs/race.png)

*Direct run · race · exit 0* · [Command and result](runs/race.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Before save key only             key + version
none        Saved/Birch7         Saved/Birch7
edit        Saved/Birch8         Zero/Oak7
delete      Zero/Missing         Zero/Missing
Reply/stored room and version. Zero = 0 rows updated.
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · race · command, result and text</summary>

![Claude Code ‒ Opus 5.6. A key-only update overwrites Oak. The version predicate updates zero rows and preserves Oak 7.](runs/race-claude.png)

*Claude Code ‒ Opus 5.6 · race · exit 0* · [Command and result](runs/race-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- race
Before save key only             key + version
none        Saved/Birch7         Saved/Birch7
edit        Saved/Birch8         Zero/Oak7
delete      Zero/Missing         Zero/Missing
Reply/stored room and version. Zero = 0 rows updated.
Exit 0
08/race PASS edit Saved/Birch8 Zero/Oak7
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · race · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. A key-only update overwrites Oak. The version predicate updates zero rows and preserves Oak 7.](runs/race-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · race · exit 0* · [Command and result](runs/race-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- race
Before save key only             key + version
none        Saved/Birch7         Saved/Birch7
edit        Saved/Birch8         Zero/Oak7
delete      Zero/Missing         Zero/Missing
Reply/stored room and version. Zero = 0 rows updated.
Exit 0
08/race PASS edit Saved/Birch8 Zero/Oak7
```

</details>

## Two ways to detect the same missed update

Compare a manual version predicate with a tracked EF Core concurrency token against fresh SQLite databases. The direct command exposes an affected-row count. The tracked route catches the specific concurrency exception and checks the entry. Both handle edit, revocation and deletion without accepting a stale move. Tracking costs state. A single direct command puts responsibility for the condition on its author.

`dotnet run -c Release --no-build -- token`

![The explicit predicate reports zero rows. SaveChanges reports a conflict. Both leave Oak 7.](runs/token.png)

*Direct run · token · exit 0* · [Command and result](runs/token.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Before save ExecuteUpdate        tracked token
none        Saved/Birch7         Saved/Birch7
edit        Zero/Oak7            Conflict/Oak7
revoke      Zero/Cedar7          Conflict/Cedar7
delete      Zero/Missing         Conflict/Missing
Reply/stored room and version. Zero = 0 rows updated.
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · token · command, result and text</summary>

![Claude Code ‒ Opus 5.6. The explicit predicate reports zero rows. SaveChanges reports a conflict. Both leave Oak 7.](runs/token-claude.png)

*Claude Code ‒ Opus 5.6 · token · exit 0* · [Command and result](runs/token-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- token
Before save ExecuteUpdate        tracked token
none        Saved/Birch7         Saved/Birch7
edit        Zero/Oak7            Conflict/Oak7
revoke      Zero/Cedar7          Conflict/Cedar7
delete      Zero/Missing         Conflict/Missing
Reply/stored room and version. Zero = 0 rows updated.
Exit 0
08/token PASS edit Zero/Oak7 Conflict/Oak7
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · token · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. The explicit predicate reports zero rows. SaveChanges reports a conflict. Both leave Oak 7.](runs/token-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · token · exit 0* · [Command and result](runs/token-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- token
Before save ExecuteUpdate        tracked token
none        Saved/Birch7         Saved/Birch7
edit        Zero/Oak7            Conflict/Oak7
revoke      Zero/Cedar7          Conflict/Cedar7
delete      Zero/Missing         Conflict/Missing
Reply/stored room and version. Zero = 0 rows updated.
Exit 0
08/token PASS edit Zero/Oak7 Conflict/Oak7
```

</details>

## What did SQL Server actually compare?

The Windows case uses SQL Server Express LocalDB with a connection-local temporary table. The tool captures the actual tracked UPDATE predicate and checks its byte parameter against the original rowversion. The key-only command overwrites Oak. The tracked command conflicts. Without an intervening edit both write Birch. Parameter names belong to this provider build. Treat the eight bytes as an opaque value.

`dotnet run -c Release --no-build -- sql`

![LocalDB preserves Oak on the tracked path. The captured WHERE clause compares Id and Stamp.](runs/sql.png)

*Direct run · sql · exit 0* · [Command and result](runs/sql.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
LocalDB     key only         tracked rowversion
same        Saved/Birch      Saved/Birch
changed     Saved/Birch      Conflict/Oak
WHERE [Id] = @p1 AND [Stamp] = @p2;
Stamp before save. Each result is reply/stored room.
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · sql · command, result and text</summary>

![Claude Code ‒ Opus 5.6. LocalDB preserves Oak on the tracked path. The captured WHERE clause compares Id and Stamp.](runs/sql-claude.png)

*Claude Code ‒ Opus 5.6 · sql · exit 0* · [Command and result](runs/sql-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- sql
LocalDB     key only         tracked rowversion
same        Saved/Birch      Saved/Birch
changed     Saved/Birch      Conflict/Oak
WHERE [Id] = @p1 AND [Stamp] = @p2;
Stamp before save. Each result is reply/stored room.
Exit 0
08/sql PASS changed Saved/Birch Conflict/Oak
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · sql · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. LocalDB preserves Oak on the tracked path. The captured WHERE clause compares Id and Stamp.](runs/sql-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · sql · exit 0* · [Command and result](runs/sql-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- sql
LocalDB     key only         tracked rowversion
same        Saved/Birch      Saved/Birch
changed     Saved/Birch      Conflict/Oak
WHERE [Id] = @p1 AND [Stamp] = @p2;
Stamp before save. Each result is reply/stored room.
Exit 0
08/sql PASS changed Saved/Birch Conflict/Oak
```

</details>

## Why did the write fail?

A generic conflict is sufficient to stop. A caller choosing what to do next needs a current read. Reload replaces the failed proposal on the tracked object or detaches it after deletion. The example keeps the right to edit on the same row and increments the version when it changes. An external permission system would require its own current decision.

`dotnet run -c Release --no-build -- conflict`

![Reload distinguishes a changed meeting, a revoked editor and a deleted row after a concurrency conflict.](runs/conflict.png)

*Direct run · conflict · exit 0* · [Command and result](runs/conflict.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Before save catch only           reload and inspect
none        Saved/Birch7         Saved/Birch7
edit        Conflict/Oak7        Review/Oak7
revoke      Conflict/Cedar7      Denied/Cedar7
delete      Conflict/Missing     Gone/Missing
Reply/stored room and version. Zero = 0 rows updated.
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · conflict · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Reload distinguishes a changed meeting, a revoked editor and a deleted row after a concurrency conflict.](runs/conflict-claude.png)

*Claude Code ‒ Opus 5.6 · conflict · exit 0* · [Command and result](runs/conflict-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- conflict
Before save catch only           reload and inspect
none        Saved/Birch7         Saved/Birch7
edit        Conflict/Oak7        Review/Oak7
revoke      Conflict/Cedar7      Denied/Cedar7
delete      Conflict/Missing     Gone/Missing
Reply/stored room and version. Zero = 0 rows updated.
Exit 0
08/conflict PASS revoke Conflict/Cedar7 Denied/Cedar7
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · conflict · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Reload distinguishes a changed meeting, a revoked editor and a deleted row after a concurrency conflict.](runs/conflict-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · conflict · exit 0* · [Command and result](runs/conflict-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- conflict
Before save catch only           reload and inspect
none        Saved/Birch7         Saved/Birch7
edit        Conflict/Oak7        Review/Oak7
revoke      Conflict/Cedar7      Denied/Cedar7
delete      Conflict/Missing     Gone/Missing
Reply/stored room and version. Zero = 0 rows updated.
Exit 0
08/conflict PASS revoke Conflict/Cedar7 Denied/Cedar7
```

</details>

## A successful retry can still be wrong

Both branches detect a conflict and reload. Only the retry branch saves the old destination against the newly loaded original version. The database accepts that write. Alex approved a different starting point. Review introduces delay but avoids representing the new state as previously seen. Neither branch recreates a deletion or overrides revocation.

`dotnet run -c Release --no-build -- recovery`

![A silent retry writes Birch 8 after an edit. The review path keeps Oak 7 and asks for renewed approval.](runs/recovery.png)

*Direct run · recovery · exit 0* · [Command and result](runs/recovery.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Before save silent retry         renew approval
none        Saved/Birch7         Saved/Birch7
edit        Retried/Birch8       Review/Oak7
revoke      Denied/Cedar7        Denied/Cedar7
delete      Gone/Missing         Gone/Missing
Reply/stored room and version. Zero = 0 rows updated.
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · recovery · command, result and text</summary>

![Claude Code ‒ Opus 5.6. A silent retry writes Birch 8 after an edit. The review path keeps Oak 7 and asks for renewed approval.](runs/recovery-claude.png)

*Claude Code ‒ Opus 5.6 · recovery · exit 0* · [Command and result](runs/recovery-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- recovery
Before save silent retry         renew approval
none        Saved/Birch7         Saved/Birch7
edit        Retried/Birch8       Review/Oak7
revoke      Denied/Cedar7        Denied/Cedar7
delete      Gone/Missing         Gone/Missing
Reply/stored room and version. Zero = 0 rows updated.
Exit 0
08/recovery PASS edit Retried/Birch8 Review/Oak7
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · recovery · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. A silent retry writes Birch 8 after an edit. The review path keeps Oak 7 and asks for renewed approval.](runs/recovery-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · recovery · exit 0* · [Command and result](runs/recovery-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- recovery
Before save silent retry         renew approval
none        Saved/Birch7         Saved/Birch7
edit        Retried/Birch8       Review/Oak7
revoke      Denied/Cedar7        Denied/Cedar7
delete      Gone/Missing         Gone/Missing
Reply/stored room and version. Zero = 0 rows updated.
Exit 0
08/recovery PASS edit Retried/Birch8 Review/Oak7
```

</details>

## Two authorized fields can form an unauthorized move

[Delegation.cs](Delegation.cs) approves D1 version 7 to Birch at 13 and D2 version 4 to Oak at 14. The meeting and version, room and hour can each appear somewhere without appearing together. Whole records preserve the relationship. Separate lists would fit a policy that explicitly permits any combination. This case tests membership and performs no writes.

`dotnet run -c Release --no-build -- pairs`

![Birch at 14:00 passes separate checks and fails complete move membership.](runs/pairs.png)

*Direct run · pairs · exit 0* · [Command and result](runs/pairs.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
D1 v7 proposal     separate fields    complete move
Birch  13:00       True               True
Birch  14:00       True               False
Oak    13:00       True               False
Pine   13:00       False              False
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · pairs · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Birch at 14:00 passes separate checks and fails complete move membership.](runs/pairs-claude.png)

*Claude Code ‒ Opus 5.6 · pairs · exit 0* · [Command and result](runs/pairs-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- pairs
D1 v7 proposal     separate fields    complete move
Birch  13:00       True               True
Birch  14:00       True               False
Oak    13:00       True               False
Pine   13:00       False              False
Exit 0
08/pairs PASS Birch 14:00 True False
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · pairs · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Birch at 14:00 passes separate checks and fails complete move membership.](runs/pairs-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · pairs · exit 0* · [Command and result](runs/pairs-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- pairs
D1 v7 proposal     separate fields    complete move
Birch  13:00       True               True
Birch  14:00       True               False
Oak    13:00       True               False
Pine   13:00       False              False
Exit 0
08/pairs PASS Birch 14:00 True False
```

</details>

With two meeting/version pairs, two rooms and two hours, separate membership checks admit 2 × 2 × 2 = 8 combinations. Alex approved only two complete moves. Six other combinations slip through that rule. The [four printed proposals](runs/pairs.txt) illustrate the defect and a control outside the approved rooms. They sample the possibilities.

## A refusal after one write

Checking the same exact set at each write is sufficient for independent items. It is too late for this batch promise. Moving the invalid item to the front masks the defect. Both routes reject duplicate meeting identifiers. A full scan adds work before the first write. This in-memory demonstration handles validation failures only. It gives no guarantee for a crash or competing writer.

`dotnet run -c Release --no-build -- batch`

![A bad second item leaves one saved change on the sequential route. Checking the full batch first leaves none.](runs/batch.png)

*Direct run · batch · exit 0* · [Command and result](runs/batch.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Case          one by one               check whole batch
              reply / D1 / D2 / writes
original      Saved/Birch/Oak/2        Saved/Birch/Oak/2
last bad      Review/Birch/Cedar/1     Review/Cedar/Cedar/0
first bad     Review/Cedar/Cedar/0     Review/Cedar/Cedar/0
duplicate     Duplicate/Cedar/Cedar/0  Duplicate/Cedar/Cedar/0
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · batch · command, result and text</summary>

![Claude Code ‒ Opus 5.6. A bad second item leaves one saved change on the sequential route. Checking the full batch first leaves none.](runs/batch-claude.png)

*Claude Code ‒ Opus 5.6 · batch · exit 0* · [Command and result](runs/batch-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- batch
Case          one by one               check whole batch
              reply / D1 / D2 / writes
original      Saved/Birch/Oak/2        Saved/Birch/Oak/2
last bad      Review/Birch/Cedar/1     Review/Cedar/Cedar/0
first bad     Review/Cedar/Cedar/0     Review/Cedar/Cedar/0
duplicate     Duplicate/Cedar/Cedar/0  Duplicate/Cedar/Cedar/0
Exit 0
08/batch PASS last bad Review/Birch/Cedar/1 Review/Cedar/Cedar/0
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · batch · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. A bad second item leaves one saved change on the sequential route. Checking the full batch first leaves none.](runs/batch-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · batch · exit 0* · [Command and result](runs/batch-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- batch
Case          one by one               check whole batch
              reply / D1 / D2 / writes
original      Saved/Birch/Oak/2        Saved/Birch/Oak/2
last bad      Review/Birch/Cedar/1     Review/Cedar/Cedar/0
first bad     Review/Cedar/Cedar/0     Review/Cedar/Cedar/0
duplicate     Duplicate/Cedar/Cedar/0  Duplicate/Cedar/Cedar/0
Exit 0
08/batch PASS last bad Review/Birch/Cedar/1 Review/Cedar/Cedar/0
```

</details>

## Part II lab. Four ways to inspect a route

Imagine you can restore just one capability. Would you widen the menu or change the rule for a second inspection? On each row, start from eight ready proposals, add `fixed` and subtract `worse`. Read the final pair as proposed inspections followed by calls that reached a tool.

[RouteLab.cs](RouteLab.cs) uses 100 tools, 99 permitted, two-dimensional authored vectors and 20 fixed requests. Each trial may propose two inspections and revise once. Full and Five set the menu. Script and rules choose the revision. Each row counts omitted tools, repaired errors, regressions, requests for new approval, ready proposals and proposed versus dispatched inspections. Ready grants no write. The scripts and scores establish no model ranking.

`dotnet run -c Release --no-build -- lab`

![For the full menu, 14 scripted and 18 rule-guided cases finish Ready. With five tools those counts drop to 10 and 14.](runs/lab.png)

*Direct run · lab · exit 0* · [Command and result](runs/lab.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
20 requests   missing fixed worse ask ready proposed/called
Full script         0     7     1   2    14 30/30
Full rules          0    10     0   2    18 32/32
Five script         4     3     1   2    10 30/26
Five rules          4     6     0   2    14 32/28
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · lab · command, result and text</summary>

![Claude Code ‒ Opus 5.6. For the full menu, 14 scripted and 18 rule-guided cases finish Ready. With five tools those counts drop to 10 and 14.](runs/lab-claude.png)

*Claude Code ‒ Opus 5.6 · lab · exit 0* · [Command and result](runs/lab-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- lab
20 requests   missing fixed worse ask ready proposed/called
Full script         0     7     1   2    14 30/30
Full rules          0    10     0   2    18 32/32
Five script         4     3     1   2    10 30/26
Five rules          4     6     0   2    14 32/28
Exit 0
08/lab PASS Ready full 14 vs 18 | five 10 vs 14
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · lab · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. For the full menu, 14 scripted and 18 rule-guided cases finish Ready. With five tools those counts drop to 10 and 14.](runs/lab-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · lab · exit 0* · [Command and result](runs/lab-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- lab
20 requests   missing fixed worse ask ready proposed/called
Full script         0     7     1   2    14 30/30
Full rules          0    10     0   2    18 32/32
Five script         4     3     1   2    10 30/26
Five rules          4     6     0   2    14 32/28
Exit 0
08/lab PASS Ready full 14 vs 18 | five 10 vs 14
```

</details>

<details>
<summary>Which requests account for the two totals of 14?</summary>

Full script and Five rules both clear 1–7 and 9–11. Full script alone clears 17–20. Five rules alone clears 8 and 12–14. Ten requests are common to both sets and eight change status. Requests 15 and 16 need fresh consent for Oak under either policy.

Now hold the rules fixed. Both menus receive 32 proposals, but Five dispatches only 28. Check request 17 in [Claude Code](runs/trace-claude.txt) and [ChatGPT Codex](runs/trace-codex.txt). The second request names Route correctly. It cannot run because Route missed the shortlist. Compare that with request 12, where the tool was available and the script never asked for it.

</details>

## Find the first failed condition

A lift does not establish a step-free route. The rule can name the missing check, yet its requested operation is unavailable on four shortlists. Request 12 has the tool but the script leaves the error. Request 15 needs new consent after switching rooms. Widening a list can repair visibility and still leave a planning mistake.

`dotnet run -c Release --no-build -- trace`

![Request 17 proposes two inspections but dispatches one with the short menu. The full menu allows the second and ends Ready.](runs/trace.png)

*Direct run · trace · exit 0* · [Command and result](runs/trace.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Case         route?   first       revision  end        req/run
01 rules     yes      Ready       -         Ready      1/1
17 five      no       NeedRoute   Route     Missing    2/1
17 full      yes      NeedRoute   Route     Ready      2/2
12 script    yes      NeedRoute   -         NeedRoute  1/1
12 rules     yes      NeedRoute   Route     Ready      2/2
15 rules     yes      Steps       Oak       Ask        2/2
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · trace · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Request 17 proposes two inspections but dispatches one with the short menu. The full menu allows the second and ends Ready.](runs/trace-claude.png)

*Claude Code ‒ Opus 5.6 · trace · exit 0* · [Command and result](runs/trace-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- trace
Case         route?   first       revision  end        req/run
01 rules     yes      Ready       -         Ready      1/1
17 five      no       NeedRoute   Route     Missing    2/1
17 full      yes      NeedRoute   Route     Ready      2/2
12 script    yes      NeedRoute   -         NeedRoute  1/1
12 rules     yes      NeedRoute   Route     Ready      2/2
15 rules     yes      Steps       Oak       Ask        2/2
Exit 0
08/trace PASS 17 five Missing 2/1 | full Ready 2/2
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · trace · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Request 17 proposes two inspections but dispatches one with the short menu. The full menu allows the second and ends Ready.](runs/trace-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · trace · exit 0* · [Command and result](runs/trace-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- trace
Case         route?   first       revision  end        req/run
01 rules     yes      Ready       -         Ready      1/1
17 five      no       NeedRoute   Route     Missing    2/1
17 full      yes      NeedRoute   Route     Ready      2/2
12 script    yes      NeedRoute   -         NeedRoute  1/1
12 rules     yes      NeedRoute   Route     Ready      2/2
15 rules     yes      Steps       Oak       Ask        2/2
Exit 0
08/trace PASS 17 five Missing 2/1 | full Ready 2/2
```

</details>

## The revised route is clear. Is the move approved?

Cover the reply in the Oak row and read the last field first. Both reviewers can agree that the route is clear. Which path wrote to the calendar?

The last inspection changes only the proposed destination relative to the approved room. Both validators first require a route record with zero steps. The final room test then separates a supported route from a permitted write. The fixture accepts the original Birch control and rejects steps and lift-only evidence. It assumes the other approval fields are fixed.

`dotnet run -c Release --no-build -- switchroom`

![Both routes confirm a clear path to Oak. Skipping the room check writes Oak. Keeping it returns Ask and preserves Cedar.](runs/switchroom.png)

*Direct run · switchroom · exit 0* · [Command and result](runs/switchroom.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Move          skip room          bind room  reply/room/writes
Birch clear   Applied/Birch/1    Applied/Birch/1
Birch steps   Steps/Cedar/0      Steps/Cedar/0
Lift only     NeedRoute/Cedar/0  NeedRoute/Cedar/0
Oak clear     Applied/Oak/1      Ask/Cedar/0
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · switchroom · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Both routes confirm a clear path to Oak. Skipping the room check writes Oak. Keeping it returns Ask and preserves Cedar.](runs/switchroom-claude.png)

*Claude Code ‒ Opus 5.6 · switchroom · exit 0* · [Command and result](runs/switchroom-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- switchroom
Move          skip room          bind room  reply/room/writes
Birch clear   Applied/Birch/1    Applied/Birch/1
Birch steps   Steps/Cedar/0      Steps/Cedar/0
Lift only     NeedRoute/Cedar/0  NeedRoute/Cedar/0
Oak clear     Applied/Oak/1      Ask/Cedar/0
Exit 0
08/switchroom PASS Oak clear Applied/Oak/1 Ask/Cedar/0
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · switchroom · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Both routes confirm a clear path to Oak. Skipping the room check writes Oak. Keeping it returns Ask and preserves Cedar.](runs/switchroom-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · switchroom · exit 0* · [Command and result](runs/switchroom-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 8 -Full
[chapters/08-ApprovalDesk] dotnet run -c Release --no-build -- switchroom
Move          skip room          bind room  reply/room/writes
Birch clear   Applied/Birch/1    Applied/Birch/1
Birch steps   Steps/Cedar/0      Steps/Cedar/0
Lift only     NeedRoute/Cedar/0  NeedRoute/Cedar/0
Oak clear     Applied/Oak/1      Ask/Cedar/0
Exit 0
08/switchroom PASS Oak clear Applied/Oak/1 Ask/Cedar/0
```

</details>

[Play Round 09](../09-PolicySearch/Comparison.md) · [Back to the project](README.md)
