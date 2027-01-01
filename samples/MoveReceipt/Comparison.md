# What can we report after a lost reply?

Run `dotnet run -c Release -- compare` in this folder. [Program.cs](Program.cs) compares an optimistic claim with a check of the status supplied for the same operation M7. These are fixture values. No real booking is made.

For Committed, both paths can say the meeting moved. For SlotTaken, the optimistic reply sends the organizer to a room they do not hold. The checked path looks for availability again. For Unknown, the original and desired states are both possible. Reporting success would erase that uncertainty, and repeating the move could duplicate an effect. The checked path pauses.

The lookup adds work and depends on a service that can identify this specific request. A confirmed synchronous receipt would already supply the missing evidence. A room that happens to be free cannot do that. Run again to reset.

## Claude Code vs. ChatGPT Codex · Round 00

Join Claude Code and ChatGPT Codex for the opening round and decide what you can promise after a reply goes missing.

**Play before looking.** M7 lost its reply. A lookup confirms M8. Both moves target Birch at 13:00. Can the host report M7 as moved (A) or must it wait (B)? How many confirmed operations are there?

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code | ChatGPT Codex | Required answer |
| --- | --- | --- |
| B 1 | B 1 | B 1 |

M8 supplies the one confirmation. The room and hour cannot transfer that receipt to M7.

Each contestant has 1 of 1 points. Award yourself one point only for both the decision and the number. [Play the rounds](../../Contest.md) or check the [recorded answers](../../results/score.png).

</details>

## Reproduce the C# comparison

From the repository root, prepare the [Release build and optional subscription sessions](../../AgentRuns.md). Chapter 0 selects this project. These previews show the instruction before you send it. Add `-Live` only to the last two commands for an actual service request.

```powershell
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 0 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 0 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 0 -Full
```

### Can we tell the organizer the meeting moved?

Start with the row for Unknown in each run. The optimistic reply announces a move, while the lookup for M7 leaves the organizer waiting for a decision.

![The two command events agree on 1 case. Start with the row for Unknown in each run. The optimistic reply announces a move, while the lookup for M7 leaves the organizer waiting for a decision.](runs/paired.png)

If both paths report success, inspect the supplied status. Committed makes those replies agree, while SlotTaken should send the checked path back to availability. These inputs test what the host can say given a status without making a real booking.

The chapter view above selects actual rows from the complete 30-case run. Open the two records below for each case. The viewer displays the clients’ tool events. Only the separate prediction round earns a point.

<details>
<summary>Claude Code · compare · command, result and text</summary>

![Claude Code compare result. Only the committed operation justifies reporting a move.](runs/compare-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[samples/MoveReceipt] dotnet run -c Release --no-build -- compare
Unknown     assume=ReportMoved lookup=PauseForReview
Committed   assume=ReportMoved lookup=ReportMoved
SlotTaken   assume=ReportMoved lookup=RecheckAvailability
Exit 0
00/compare PASS Unknown assume=ReportMoved lookup=PauseForReview
```

</details>

<details>
<summary>ChatGPT Codex · compare · command, result and text</summary>

![ChatGPT Codex compare result. Only the committed operation justifies reporting a move.](runs/compare-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[samples/MoveReceipt] dotnet run -c Release --no-build -- compare
Unknown     assume=ReportMoved lookup=PauseForReview
Committed   assume=ReportMoved lookup=ReportMoved
SlotTaken   assume=ReportMoved lookup=RecheckAvailability
Exit 0
00/compare PASS Unknown assume=ReportMoved lookup=PauseForReview
```

</details>

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build -- compare`

![Only the committed operation justifies reporting a move.](runs/compare.png)

<details>
<summary>Read the output as text</summary>

```text
Unknown     assume=ReportMoved lookup=PauseForReview
Committed   assume=ReportMoved lookup=ReportMoved
SlotTaken   assume=ReportMoved lookup=RecheckAvailability
```

</details>
