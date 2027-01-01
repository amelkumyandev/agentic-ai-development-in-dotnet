# Did M7 already happen?

Run `dotnet run -c Release` here. In [Program.cs](Program.cs), `CompareRecovery` restores the same two files before each policy runs. The workflow checkpoint, a saved description of local progress, says the move is unfinished. The booking ledger already contains one receipt for moving the review to Birch at 13:00.

Predict what changes if the organizer’s approval expires between the crash and the restart.

## Follow the two recovery attempts

The number after each outcome counts receipts in the file after recovery.

```text
before expiry | checkpoint=Submitted/2 | receipt check=Confirmed/1
at expiry | checkpoint=Expired/1 | receipt check=Confirmed/1
```

Both paths check the saved format, completion flag and expiration before allowing a new submission. Both use the same append operation. In this exercise every submission creates a receipt, even if its identifier repeats.

- `ReplayFromCheckpoint` treats an unfinished step as work to do again. Before expiry it submits M7 a second time. At expiry it declines to submit, but leaves the workflow unfinished despite the existing receipt.
- `Resume` asks a different question first. Does the service already have a receipt for this operation **and** the exact approved move? If so, it marks local progress complete. Expiration prevents a new submission and still permits recognition of the earlier one.

## Decide what evidence is enough

A receipt for Birch cannot settle an altered request for Oak. The conflict case keeps the ledger at one. With an empty ledger, the same clock boundary blocks a fresh move. An unsupported checkpoint version stops recovery before its fields can direct an action. Repeating completed work takes the local fast path.

The receipt check adds a ledger read and requires a stable identifier across restarts. It buys a way to distinguish a lost reply from an absent move. A lookup followed by an append is safe here only because one writer owns these temporary files, file writes complete and absence is definitive. Two workers could both observe absence. A real service would need to enforce a single effect for a given identifier and payload or expose another conditional write guarantee. If the service cannot rule out a pending move, defer another submission.

Run again to rebuild the files. The [policy revision exercise](Solution.md) changes the rules for new work. Predict which old receipt the host can still recognize.

## Claude Code vs. ChatGPT Codex · Round 15

Give both contenders an unfinished checkpoint at the instant approval expires, then predict the number of receipts.

**Play before looking.** A lease issues increasing fences. The store accepts a command only if its fence exceeds the largest previously accepted fence. Starting at zero, arrivals are 2, 1, 4, 4, 3, 5, 2. Does the second 4 commit (A yes, B no)? Count accepted commands.

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| B 3 | B 3 | B 3 |

Only new highs 2, 4 and 5 pass. A duplicate fence four fails the strict comparison.

Claude Code has 16 of 16 points. ChatGPT Codex has 16 of 16 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>

## Reproduce the C# comparison

Use PowerShell 7.3 or later at the repository root. The first command prepares the Release build and runs the starter. The second runs the comparisons locally. The last two preview the separate subscription requests. Review [the setup and limits](../../AgentRuns.md) before adding `-Live` to either preview.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 15
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 15 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 15 -Full
```

The [tested project](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/d5d04c0f9747ceef63d06aef2acead2dfcf3d993/chapters/15-ResumeReview) ran on Windows x64 with SDK 11.0.101, net11.0, .NET 11.0.1 and C# 15. Run individual commands in this project folder. Start a new process to reset the fixture.

### What the two clients ran

Claude Code ‒ Opus 5.6 (client 2.1.335) and ChatGPT Codex ‒ GPT-6.3 Astra (client 0.180.0-alpha.5.1) each ran the same chapter command. We explicitly selected `high` effort in both clients. The shared label cannot establish equal reasoning budgets. The application uses local test data. A successful run earns no prediction points.

The Windows viewer shows recorded command events. Paired views select one result per case. The direct and client captures below include the full case output. A pass means the program reproduced the expected behavior, including deliberate failures. If a result differs, compare the command and exit status first, then find the first output line that diverges.

### Can an expired move be confirmed?

At expiry, the checkpoint alone yields Expired and the receipt check yields Confirmed. Each recovery path leaves one receipt in the ledger because the service finished the move before the crash.

![At expiry, the checkpoint alone yields Expired and the receipt check yields Confirmed. Each recovery path leaves one receipt in the ledger because the service finished the move before the crash.](runs/paired.png)

*Both clients · comparison results* · [Read both client results as text](runs/paired.txt)

If the receipt count rises to two, inspect the clock and the order of recovery steps. Before expiry, replaying the unfinished step submits M7 again. Even a successful lookup before submission would leave a race if two workers could both see an empty ledger.

## Captured runs

`dotnet run -c Release --no-build`

![Replaying M7 before expiry produces two receipts. Checking the ledger confirms the original move with one receipt before and at expiry.](runs/default.png)

*Direct run · default · exit 0* · [Command and result](runs/default.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
before expiry | checkpoint=Submitted/2 | receipt check=Confirmed/1
at expiry | checkpoint=Expired/1 | receipt check=Confirmed/1
Simulated crash after M7 committed, before the checkpoint advanced.
Confirmed         receipts=1
AlreadyComplete   receipts=1
Expired           receipts=0
Submitted         receipts=1
AlreadyComplete   receipts=1
Incompatible      receipts=1
Conflict          receipts=1
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · default · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Replaying M7 before expiry produces two receipts. Checking the ledger confirms the original move with one receipt before and at expiry.](runs/default-claude.png)

*Claude Code ‒ Opus 5.6 · default · exit 0* · [Command and result](runs/default-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build
before expiry | checkpoint=Submitted/2 | receipt check=Confirmed/1
at expiry | checkpoint=Expired/1 | receipt check=Confirmed/1
Simulated crash after M7 committed, before the checkpoint advanced.
Confirmed         receipts=1
AlreadyComplete   receipts=1
Expired           receipts=0
Submitted         receipts=1
AlreadyComplete   receipts=1
Incompatible      receipts=1
Conflict          receipts=1
Exit 0
15/default PASS at expiry | checkpoint=Expired/1 | receipt check=Confirmed/1
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · default · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Replaying M7 before expiry produces two receipts. Checking the ledger confirms the original move with one receipt before and at expiry.](runs/default-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · default · exit 0* · [Command and result](runs/default-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build
before expiry | checkpoint=Submitted/2 | receipt check=Confirmed/1
at expiry | checkpoint=Expired/1 | receipt check=Confirmed/1
Simulated crash after M7 committed, before the checkpoint advanced.
Confirmed         receipts=1
AlreadyComplete   receipts=1
Expired           receipts=0
Submitted         receipts=1
AlreadyComplete   receipts=1
Incompatible      receipts=1
Conflict          receipts=1
Exit 0
15/default PASS at expiry | checkpoint=Expired/1 | receipt check=Confirmed/1
```

</details>
