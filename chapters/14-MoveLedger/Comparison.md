# Did a stale replay mean the original move failed?

The service moves meeting D1 from Cedar to Birch, then loses the reply. The host resends the identical approved move M7. Why might the service now say the request is stale?

[Chapter 14 project](README.md) · [Worked solution](Solution.md) · [Scoring rules](../../Contest.md)

## Claude Code vs. ChatGPT Codex · Round 14

A second attempt comes back stale, so what would you tell the organizer about the first?

**Play before looking.** The service deduplicates an operation ID while a receipt lives, for exactly ten minutes from the original commit. Replays never extend expiry. No version guard. M7 arrives at minutes 0, 9, 10 and 19. The interval excludes its end. Is minute 10 a new write (A yes, B no)? Count writes.

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| A 2 | A 2 | A 2 |

The receipt at zero covers minute nine. The write at ten starts another ten-minute interval covering minute nineteen.

Claude Code has 15 of 15 points. ChatGPT Codex has 15 of 15 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>

## Reproduce the C# comparison

Use PowerShell 7.3 or later at the repository root. The first command prepares the Release build and runs the starter. The second runs the comparisons locally. The last two preview the separate subscription requests. Review [the setup and limits](../../AgentRuns.md) before adding `-Live` to either preview.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 14
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 14 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 14 -Full
```


The [project guide](README.md) describes the starter, reset and full suite. Every scheduled action is local. The five outbox cases stop and restart local .NET processes with SQLite files. The partition and feed examples are local models of selected Azure Cosmos DB rules. The calendar and reminder data are synthetic. Each case tests both the useful result and the effect under examination. The application makes no model calls.

The [tested project](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/9cd98edda45f35a5e813cf3b1a940b764e10c11a/chapters/14-MoveLedger) ran on Windows x64 with SDK 11.0.101, C# 15, net11.0, .NET 11.0.1 and PowerShell 7.7.0. We used the Release build throughout.

### Read the paired results

[Model identifiers and limits](../../AgentRuns.md#what-the-model-labels-establish) · [All comparisons](../../Comparisons.md)

Claude Code ‒ Opus 5.6 (client 2.1.335) and ChatGPT Codex ‒ GPT-6.3 Astra (client 0.180.0-alpha.5.1) each ran the same chapter command. Both requested high effort. Claude Code warned about the model name. Its initialization, assistant messages and usage record reported `claude-opus-5-6`. The Codex session and turn context reported `gpt-6.3-astra` with high effort. The Codex client flagged its older effort option and recorded the requested value. These labels do not establish equal computing budgets. [How to verify a run](../../AgentRuns.md).

The Windows viewer displays each client’s recorded command result. Each panel shows ten rows from one twenty-case command. Open a case for both complete extracts and the independent direct result. A pass includes reproducing the deliberate failures. It earns no prediction points. Round 14 uses the original blind answers. Compare the bookings and reminders separately, then check attempts and receipts. If a summary disagrees, check the command and exit status, then locate the first different line in the full result.

![Both clients show the ten checks from the lost reply through the prediction replay.](runs/paired.png)

[Read the first ten paired checks](runs/paired.txt)

![Both clients show the ten checks on recovery, duplicate delivery and ordering.](runs/paired-advanced.png)

[Read the advanced checks](runs/paired-advanced.txt)

## Who moved D1?

If the replay is stale, can the host safely announce that M7 failed?

[Ledger.cs](Ledger.cs) · Each service starts at Cedar v7. The approved move reaches Birch v8, but the caller loses the reply. Without retention, the old precondition now fails. A stale retry protects the new version while leaving the cause of the first write unresolved. With the receipt, lookup and retry both return Committed. The second send is a diagnostic probe. A caller that has already confirmed the first operation can finish without sending again. A receipt costs space for a command and an outcome over the retry window.

`dotnet run -c Release --no-build`

![Both calendars reach Birch version 8 with one write. The replay is Stale without a receipt and Committed with one.](runs/default.png)

[Direct run as text](runs/default.txt)

```text
Receipts 0 | first Unknown | lookup Unknown | replay Stale
Birch v8 | writes 1
Receipts 1 | first Unknown | lookup Committed | replay Committed
Birch v8 | writes 1
```

<details>
<summary>Claude Code · Opus 5.6 · default · command and result</summary>

![Claude Code · Opus 5.6. Both calendars reach Birch version 8 with one write. The replay is Stale without a receipt and Committed with one.](runs/default-claude.png)

[Read this capture as text](runs/default-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build
Receipts 0 | first Unknown | lookup Unknown | replay Stale
Birch v8 | writes 1
Receipts 1 | first Unknown | lookup Committed | replay Committed
Birch v8 | writes 1
Exit 0
14/default PASS Replay | no receipt Stale | saved Committed | writes 1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · default · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Both calendars reach Birch version 8 with one write. The replay is Stale without a receipt and Committed with one.](runs/default-codex.png)

[Read this capture as text](runs/default-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build
Receipts 0 | first Unknown | lookup Unknown | replay Stale
Birch v8 | writes 1
Receipts 1 | first Unknown | lookup Committed | replay Committed
Birch v8 | writes 1
Exit 0
14/default PASS Replay | no receipt Stale | saved Committed | writes 1
```

</details>

## Can M7 overwrite Oak?

Both callers saw version 7. M8 gets there first. Which action owns version 8?

[Comparison.cs](Comparison.cs) · A lone M7 works under both policies. After M8 commits, accepting M7 on its own merits overwrites Oak, advancing the row twice. Guarding on the expected version rejects M7 as Stale. The guarded ledger has two receipts and only one write. A rejection can also be a final decision for a command. The policy serializes evaluation locally. Comparing a value at a client followed by an unconditional remote update would leave a race.

`dotnet run -c Release --no-build -- version`

![Without a guard M7 overwrites Oak with Birch. With the guard M7 is stale and Oak remains.](runs/version.png)

[Direct run as text](runs/version.txt)

```text
Guard False | M7 Committed | Birch | writes 2
Guard True | M7 Stale | Oak | writes 1
```

<details>
<summary>Claude Code · Opus 5.6 · version · command and result</summary>

![Claude Code · Opus 5.6. Without a guard M7 overwrites Oak with Birch. With the guard M7 is stale and Oak remains.](runs/version-claude.png)

[Read this capture as text](runs/version-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- version
Guard False | M7 Committed | Birch | writes 2
Guard True | M7 Stale | Oak | writes 1
Exit 0
14/version PASS M7 | no guard Committed Birch | guard Stale Oak
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · version · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Without a guard M7 overwrites Oak with Birch. With the guard M7 is stale and Oak remains.](runs/version-codex.png)

[Read this capture as text](runs/version-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- version
Guard False | M7 Committed | Birch | writes 2
Guard True | M7 Stale | Oak | writes 1
Exit 0
14/version PASS M7 | no guard Committed Birch | guard Stale Oak
```

</details>

## Two valid versions, one seat

D1 and D2 ask for the same room at 13:00. Can checking each meeting separately keep them apart?

[Comparison.cs](Comparison.cs) · Both meetings are unchanged since the initial reads. Their versions can both pass. Ignoring the failed insertion admits both to the same slot. Enforcing the return value accepts only D1. With different hours both fit. This models a single serialized decision on fixed one-hour slots. Variable durations would need overlap checks. A room without exclusive use would have a different constraint.

`dotnet run -c Release --no-build -- room`

![One room at one hour admits D1 and D2 after the initial reads. Enforcing reservation admits only D1. Separate slots admit both.](runs/room.png)

[Direct run as text](runs/room.txt)

```text
Same slot | read D1,D2 | reserve D1
Separate slots | both admit D1,D2
```

<details>
<summary>Claude Code · Opus 5.6 · room · command and result</summary>

![Claude Code · Opus 5.6. One room at one hour admits D1 and D2 after the initial reads. Enforcing reservation admits only D1. Separate slots admit both.](runs/room-claude.png)

[Read this capture as text](runs/room-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- room
Same slot | read D1,D2 | reserve D1
Separate slots | both admit D1,D2
Exit 0
14/room PASS Same slot | read D1,D2 | reserve D1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · room · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. One room at one hour admits D1 and D2 after the initial reads. Enforcing reservation admits only D1. Separate slots admit both.](runs/room-codex.png)

[Read this capture as text](runs/room-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- room
Same slot | read D1,D2 | reserve D1
Separate slots | both admit D1,D2
Exit 0
14/room PASS Same slot | read D1,D2 | reserve D1
```

</details>

## A retry with a new name

Keep the room and time fixed but mint a new operation ID for a second send. Does the write count stay at one?

[Comparison.cs](Comparison.cs) · Turn off version checking on both paths to isolate identity. A fresh operation looks like new work, so the same visible room hides a second write. Reuse M7 for the retry and the service finds its decision. Both paths write once if there is no retry. A genuinely new action needs its own key even when it requests the same value. The service must scope keys to the right caller and retain them for the supported interval.

`dotnet run -c Release --no-build -- key`

![Two sends with new keys cause two writes. Reusing M7 gives one write. A single send writes once.](runs/key.png)

[Direct run as text](runs/key.txt)

```text
Retry | fresh ID 2 writes | same ID 1
One send | one write either way | version guard off
```

<details>
<summary>Claude Code · Opus 5.6 · key · command and result</summary>

![Claude Code · Opus 5.6. Two sends with new keys cause two writes. Reusing M7 gives one write. A single send writes once.](runs/key-claude.png)

[Read this capture as text](runs/key-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- key
Retry | fresh ID 2 writes | same ID 1
One send | one write either way | version guard off
Exit 0
14/key PASS Retry | fresh ID 2 writes | same ID 1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · key · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Two sends with new keys cause two writes. Reusing M7 gives one write. A single send writes once.](runs/key-codex.png)

[Read this capture as text](runs/key-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- key
Retry | fresh ID 2 writes | same ID 1
One send | one write either way | version guard off
Exit 0
14/key PASS Retry | fresh ID 2 writes | same ID 1
```

</details>

## Exercise. M7 returns for Oak

An earlier M7 booked Birch. Which field changes when M7 returns for Oak?

[Comparison.cs](Comparison.cs) · The first and third calls both request Birch. Both paths return `Committed` for those calls and leave one receipt, one write and Birch at version 8. Compare the reply to the **second** call. The key alone gives Oak the saved success for Birch. Checking the complete command returns `Conflict`. Replay Birch to catch a repair that accidentally replaces the original receipt with that conflict. [Trace the three replies](Solution.md).

`dotnet run -c Release --no-build -- exercise`

![ID alone reports Committed for Oak. Binding the command reports Conflict. Birch remains the only write.](runs/exercise.png)

[Direct run as text](runs/exercise.txt)

```text
Bound False | M7 Oak Committed | actual Birch | writes 1
Bound True | M7 Oak Conflict | actual Birch | writes 1
```

<details>
<summary>Claude Code · Opus 5.6 · exercise · command and result</summary>

![Claude Code · Opus 5.6. ID alone reports Committed for Oak. Binding the command reports Conflict. Birch remains the only write.](runs/exercise-claude.png)

[Read this capture as text](runs/exercise-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- exercise
Bound False | M7 Oak Committed | actual Birch | writes 1
Bound True | M7 Oak Conflict | actual Birch | writes 1
Exit 0
14/exercise PASS Oak | ID only Committed | bound Conflict | actual Birch
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · exercise · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. ID alone reports Committed for Oak. Binding the command reports Conflict. Birch remains the only write.](runs/exercise-codex.png)

[Read this capture as text](runs/exercise-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- exercise
Bound False | M7 Oak Committed | actual Birch | writes 1
Bound True | M7 Oak Conflict | actual Birch | writes 1
Exit 0
14/exercise PASS Oak | ID only Committed | bound Conflict | actual Birch
```

</details>

## Move the interruption

What does a lost reply have in common with a request that never reached the service?

[Comparison.cs](Comparison.cs) · Both start Unknown. Before delivery there is no write or receipt and the authorized retry makes the first change. After commit the host finds the saved result and sends nothing more. The uninterrupted path gives the same one-write end state. A missing record is inconclusive in a live system with requests still in flight. This fixture controls the precise cut.

`dotnet run -c Release --no-build -- loss`

![Before delivery gives Unknown and zero writes. After commit gives Unknown then Committed and one write. Recovery ends at Birch once.](runs/loss.png)

[Direct run as text](runs/loss.txt)

```text
None | Committed -> Committed | writes 1
BeforeDelivery | Unknown -> Unknown | writes 0
AfterCommit | Unknown -> Committed | writes 1
After recovery | all Birch at 13:00 | one write
```

<details>
<summary>Claude Code · Opus 5.6 · loss · command and result</summary>

![Claude Code · Opus 5.6. Before delivery gives Unknown and zero writes. After commit gives Unknown then Committed and one write. Recovery ends at Birch once.](runs/loss-claude.png)

[Read this capture as text](runs/loss-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- loss
None | Committed -> Committed | writes 1
BeforeDelivery | Unknown -> Unknown | writes 0
AfterCommit | Unknown -> Committed | writes 1
After recovery | all Birch at 13:00 | one write
Exit 0
14/loss PASS Lookup | before Unknown | after Committed
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · loss · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Before delivery gives Unknown and zero writes. After commit gives Unknown then Committed and one write. Recovery ends at Birch once.](runs/loss-codex.png)

[Read this capture as text](runs/loss-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- loss
None | Committed -> Committed | writes 1
BeforeDelivery | Unknown -> Unknown | writes 0
AfterCommit | Unknown -> Committed | writes 1
After recovery | all Birch at 13:00 | one write
Exit 0
14/loss PASS Lookup | before Unknown | after Committed
```

</details>

## What if the missing request arrives late?

After an empty lookup for M7, let the host send M8. Deliver M7 last.

[Comparison.cs](Comparison.cs) · Sending M8 immediately lets Oak win while the earlier request becomes stale. Pausing a different request leaves room for the delayed M7 to commit Birch. Each result has one write, so testing only the count misses the change. The gate is local, assumes one outstanding intent, and can block indefinitely. An operator needs a way to investigate a permanently missing operation.

`dotnet run -c Release --no-build -- pending`

![M8 first leaves Oak and a stale M7. Pausing M8 leaves Birch after M7 arrives. Each path writes once.](runs/pending.png)

[Direct run as text](runs/pending.txt)

```text
M8 Committed | late M7 Stale | Oak | writes 1
M8 Paused | late M7 Committed | Birch | writes 1
```

<details>
<summary>Claude Code · Opus 5.6 · pending · command and result</summary>

![Claude Code · Opus 5.6. M8 first leaves Oak and a stale M7. Pausing M8 leaves Birch after M7 arrives. Each path writes once.](runs/pending-claude.png)

[Read this capture as text](runs/pending-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- pending
M8 Committed | late M7 Stale | Oak | writes 1
M8 Paused | late M7 Committed | Birch | writes 1
Exit 0
14/pending PASS M8 Committed Oak | M8 Paused Birch
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · pending · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. M8 first leaves Oak and a stale M7. Pausing M8 leaves Birch after M7 arrives. Each path writes once.](runs/pending-codex.png)

[Read this capture as text](runs/pending-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- pending
M8 Committed | late M7 Stale | Oak | writes 1
M8 Paused | late M7 Committed | Birch | writes 1
Exit 0
14/pending PASS M8 Committed Oak | M8 Paused Birch
```

</details>

## When permission runs out

The original permission has expired. Does the right to inspect a receipt allow a new write?

[Comparison.cs](Comparison.cs) · The cached decision lets a previously undelivered M7 change the calendar after expiry. Checking the current grant blocks that write. A separate saved receipt can still confirm a prior move for an authorized reader. This is a test of dispatch policy using two supplied decisions. A real service must enforce its own authority when it accepts work.

`dotnet run -c Release --no-build -- consent`

![Reusing the old approval commits once. Enforcing expiry denies the attempt. An existing receipt remains readable with separate permission.](runs/consent.png)

[Direct run as text](runs/consent.txt)

```text
Check expiry False | Committed | writes 1
Check expiry True | Denied | writes 0
Read permission retained | existing M7 Committed
```

<details>
<summary>Claude Code · Opus 5.6 · consent · command and result</summary>

![Claude Code · Opus 5.6. Reusing the old approval commits once. Enforcing expiry denies the attempt. An existing receipt remains readable with separate permission.](runs/consent-claude.png)

[Read this capture as text](runs/consent-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- consent
Check expiry False | Committed | writes 1
Check expiry True | Denied | writes 0
Read permission retained | existing M7 Committed
Exit 0
14/consent PASS Expired | cached Committed | recheck Denied
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · consent · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Reusing the old approval commits once. Enforcing expiry denies the attempt. An existing receipt remains readable with separate permission.](runs/consent-codex.png)

[Read this capture as text](runs/consent-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- consent
Check expiry False | Committed | writes 1
Check expiry True | Denied | writes 0
Read permission retained | existing M7 Committed
Exit 0
14/consent PASS Expired | cached Committed | recheck Denied
```

</details>

## An identical room, a different writer

If D1 is in Birch at 13:00 and even the version agrees, whose move was accepted?

[Comparison.cs](Comparison.cs) · M9 and M7 produce the exact same record in separate trials. Reading it suffices for a current-room question. Only the receipt distinguishes the claim that M7 committed. When M9 wrote the row the lookup for M7 remains Unknown. A view of the latest calendar and a record of command history answer different questions.

`dotnet run -c Release --no-build -- report`

![Both rows say Birch. M7 is Unknown after M9 wrote the row and Committed after M7 wrote it.](runs/report.png)

[Direct run as text](runs/report.txt)

```text
M9 wrote | room says Committed | M7 receipt Unknown
M7 wrote | room says Committed | M7 receipt Committed
```

<details>
<summary>Claude Code · Opus 5.6 · report · command and result</summary>

![Claude Code · Opus 5.6. Both rows say Birch. M7 is Unknown after M9 wrote the row and Committed after M7 wrote it.](runs/report-claude.png)

[Read this capture as text](runs/report-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- report
M9 wrote | room says Committed | M7 receipt Unknown
M7 wrote | room says Committed | M7 receipt Committed
Exit 0
14/report PASS M7 lookup | M9 wrote Unknown | M7 wrote Committed
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · report · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Both rows say Birch. M7 is Unknown after M9 wrote the row and Committed after M7 wrote it.](runs/report-codex.png)

[Read this capture as text](runs/report-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- report
M9 wrote | room says Committed | M7 receipt Unknown
M7 wrote | room says Committed | M7 receipt Committed
Exit 0
14/report PASS M7 lookup | M9 wrote Unknown | M7 wrote Committed
```

</details>

## Round 14. What happens at minute ten?

One receipt lives ten minutes. Does reading it at minute nine buy another ten?

[Comparison.cs](Comparison.cs) · The fixed window runs from zero up to but excluding ten. Minute nine reuses the receipt. At ten a new write starts another window and covers nineteen. A sliding policy extends the deadline on each arrival and writes only at zero for this schedule. With just zero and ten both write twice. Sliding expiry can retain a frequently retried key indefinitely. Neither policy makes an unlimited promise.

`dotnet run -c Release --no-build -- round`

![The fixed policy writes at 0 and 10. Sliding expiry writes only at 0. Without the intermediate replay both write at 0 and 10.](runs/round.png)

[Direct run as text](runs/round.txt)

```text
Write minutes | fixed 0,10 | sliding 0
No intervening replay | both write at 0 and 10
```

<details>
<summary>Claude Code · Opus 5.6 · round · command and result</summary>

![Claude Code · Opus 5.6. The fixed policy writes at 0 and 10. Sliding expiry writes only at 0. Without the intermediate replay both write at 0 and 10.](runs/round-claude.png)

[Read this capture as text](runs/round-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- round
Write minutes | fixed 0,10 | sliding 0
No intervening replay | both write at 0 and 10
Exit 0
14/round PASS Write minutes | fixed 0,10 | sliding 0
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · round · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The fixed policy writes at 0 and 10. Sliding expiry writes only at 0. Without the intermediate replay both write at 0 and 10.](runs/round-codex.png)

[Read this capture as text](runs/round-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- round
Write minutes | fixed 0,10 | sliding 0
No intervening replay | both write at 0 and 10
Exit 0
14/round PASS Write minutes | fixed 0,10 | sliding 0
```

</details>

## Which write can the next process find?

The calendar commits a move and the process exits. What tells another process to send a reminder for Birch?

[Outbox.cs](Outbox.cs) · All three uninterrupted paths leave version 8 and one reminder. Stop after the first commit instead. Saving the move first leaves a receipt with no record of work to send. Publishing first leaves a reminder for Birch while D1 still says Cedar. With a transactional outbox the same commit saves the move, its receipt and pending event M7:8. A fresh process reads that row, delivers it and marks it sent. This costs storage, a relay and some delay. Direct publication is adequate when the notification is explicitly optional. The two local SQLite files stand in for separate stores. A reminder is a row, with no mail sent.

`dotnet run -c Release --no-build -- publish`

![After restart, booking first gives version 8 and no reminders. Sending first gives version 7 and one reminder. An outbox gives version 8 and one reminder. Without a stop all three give 8 and one.](runs/publish.png)

[Direct run as text](runs/publish.txt)

```text
Restart | version/reminders | no stop all 8/1
Book first 8/0 | send first 7/1 | outbox 8/1
Attempts 0 1 1 | outbox ack 1
```

<details>
<summary>Claude Code · Opus 5.6 · publish · command and result</summary>

![Claude Code · Opus 5.6. After restart, booking first gives version 8 and no reminders. Sending first gives version 7 and one reminder. An outbox gives version 8 and one reminder. Without a stop all three give 8 and one.](runs/publish-claude.png)

[Read this capture as text](runs/publish-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- publish
Restart | version/reminders | no stop all 8/1
Book first 8/0 | send first 7/1 | outbox 8/1
Attempts 0 1 1 | outbox ack 1
Exit 0
14/publish PASS Book first 8/0 | send first 7/1 | outbox 8/1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · publish · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. After restart, booking first gives version 8 and no reminders. Sending first gives version 7 and one reminder. An outbox gives version 8 and one reminder. Without a stop all three give 8 and one.](runs/publish-codex.png)

[Read this capture as text](runs/publish-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- publish
Restart | version/reminders | no stop all 8/1
Book first 8/0 | send first 7/1 | outbox 8/1
Attempts 0 1 1 | outbox ack 1
Exit 0
14/publish PASS Book first 8/0 | send first 7/1 | outbox 8/1
```

</details>

## Can a pending insert rescue a committed move?

Stop after the database accepts the event insert but before its transaction commits. Which booking and receipt survive?

[Outbox.cs](Outbox.cs) · With no fault, both paths leave version 8 and a receipt. In the split path the move and receipt commit first. When the child exits, the event in the open transaction disappears. A restart sees version 8 and no event to forward. In the joined path the move, receipt and event share the open transaction. The reopened ledger still shows Cedar at version 7 with no receipt. No reminder belongs to this uncommitted move. A wider transaction extends the interval in which other writers may wait. Separate transactions are sufficient when either outcome is allowed to survive independently. This test covers application exit with local storage still available.

`dotnet run -c Release --no-build -- rollback`

![After exit before event commit the split path retains version 8 and one receipt, the joined path version 7 and no receipt. Both have zero events and reminders. Without exit both reach version 8 and one receipt.](runs/rollback.png)

[Direct run as text](runs/rollback.txt)

```text
Stop before event commit | version/receipts
Split 8/1 | joined 7/0
Both 0 events, 0 reminders | no stop both 8/1
```

<details>
<summary>Claude Code · Opus 5.6 · rollback · command and result</summary>

![Claude Code · Opus 5.6. After exit before event commit the split path retains version 8 and one receipt, the joined path version 7 and no receipt. Both have zero events and reminders. Without exit both reach version 8 and one receipt.](runs/rollback-claude.png)

[Read this capture as text](runs/rollback-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- rollback
Stop before event commit | version/receipts
Split 8/1 | joined 7/0
Both 0 events, 0 reminders | no stop both 8/1
Exit 0
14/rollback PASS Split 8/1 | joined 7/0
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · rollback · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. After exit before event commit the split path retains version 8 and one receipt, the joined path version 7 and no receipt. Both have zero events and reminders. Without exit both reach version 8 and one receipt.](runs/rollback-codex.png)

[Read this capture as text](runs/rollback-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- rollback
Stop before event commit | version/receipts
Split 8/1 | joined 7/0
Both 0 events, 0 reminders | no stop both 8/1
Exit 0
14/rollback PASS Split 8/1 | joined 7/0
```

</details>

## Which identity crosses a restart?

The consumer already has its reminder when the relay exits. Should the inbox key identify the delivery attempt or the booking event?

[Outbox.cs](Outbox.cs) · The relay reads M7:8 and delivers it. The first consumer transaction commits, then the child exits before the relay updates Sent. The next child finds M7:8 pending again. With the attempt number included in the inbox key, the consumer records M7:8/1 and M7:8/2 and writes two reminders. With the event key alone the second insertion changes zero rows and the reminder count stays at one. Both relays finish with one acknowledgment. Attempt identifiers are useful for diagnostics. Remembering completed effects needs a stable identity and retention across possible replays. The test assumes one immutable payload per event.

`dotnet run -c Release --no-build -- relay`

![A stop before acknowledgment gives two attempts. Attempt keys produce two reminders and one event key produces one reminder. With no stop both give one attempt and one reminder.](runs/relay.png)

[Direct run as text](runs/relay.txt)

```text
Inbox key | attempts/reminders | no stop 1/1
Attempt 2/2 | event 2/1
Each stop 1 reminder, ack 0 | restart ack 1
```

<details>
<summary>Claude Code · Opus 5.6 · relay · command and result</summary>

![Claude Code · Opus 5.6. A stop before acknowledgment gives two attempts. Attempt keys produce two reminders and one event key produces one reminder. With no stop both give one attempt and one reminder.](runs/relay-claude.png)

[Read this capture as text](runs/relay-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- relay
Inbox key | attempts/reminders | no stop 1/1
Attempt 2/2 | event 2/1
Each stop 1 reminder, ack 0 | restart ack 1
Exit 0
14/relay PASS Attempt 2/2 | event 2/1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · relay · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. A stop before acknowledgment gives two attempts. Attempt keys produce two reminders and one event key produces one reminder. With no stop both give one attempt and one reminder.](runs/relay-codex.png)

[Read this capture as text](runs/relay-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- relay
Inbox key | attempts/reminders | no stop 1/1
Attempt 2/2 | event 2/1
Each stop 1 reminder, ack 0 | restart ack 1
Exit 0
14/relay PASS Attempt 2/2 | event 2/1
```

</details>

## Can a consumer suppress the only useful attempt?

Stop immediately after the inbox insert. What does the second process conclude from a row that survived without its reminder?

[Outbox.cs](Outbox.cs) · Look for a successful acknowledgment with **zero reminders**. Both uninterrupted runs leave one reminder. After a stop, an inbox entry committed on its own can survive without the reminder. The next process sees the entry and skips the only delivery that could still help. With a shared consumer transaction, the tentative entry disappears on exit. A retry can then save both the entry and the Birch reminder.

Both paths show two attempts because the driver records arrivals outside that transaction. An inbox can track receipt separately if readers know what the mark means. These SQLite transactions cover local rows only. They cannot include an independent mail service.

`dotnet run -c Release --no-build -- inbox`

![Stopping after the inbox insert and replaying gives two attempts and zero reminders with separate commits, two attempts and one reminder with one consumer transaction. Both relays acknowledge. Uninterrupted, both write one reminder.](runs/inbox.png)

[Direct run as text](runs/inbox.txt)

```text
Stop after inbox insert | attempts/reminders
Split 2/0 | joined 2/1
Both ack 1 on restart | no stop both 1/1
```

<details>
<summary>Claude Code · Opus 5.6 · inbox · command and result</summary>

![Claude Code · Opus 5.6. Stopping after the inbox insert and replaying gives two attempts and zero reminders with separate commits, two attempts and one reminder with one consumer transaction. Both relays acknowledge. Uninterrupted, both write one reminder.](runs/inbox-claude.png)

[Read this capture as text](runs/inbox-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- inbox
Stop after inbox insert | attempts/reminders
Split 2/0 | joined 2/1
Both ack 1 on restart | no stop both 1/1
Exit 0
14/inbox PASS Split 2/0 | joined 2/1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · inbox · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Stopping after the inbox insert and replaying gives two attempts and zero reminders with separate commits, two attempts and one reminder with one consumer transaction. Both relays acknowledge. Uninterrupted, both write one reminder.](runs/inbox-codex.png)

[Read this capture as text](runs/inbox-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- inbox
Stop after inbox insert | attempts/reminders
Split 2/0 | joined 2/1
Both ack 1 on restart | no stop both 1/1
Exit 0
14/inbox PASS Split 2/0 | joined 2/1
```

</details>

## Which count tells the organizer what happened?

The relay presents M7:8 twice. Is one booking receipt enough to conclude that there is one reminder?

[Outbox.cs](Outbox.cs) · Keep the event ID fixed and stop after delivering the reminder but before recording acknowledgment. Both versions record two attempts and one calendar receipt. An unconditional insert makes two reminders. With the inbox, only the first delivery changes the local reminder table. Without a stop, one delivery gives one reminder either way. If repeated notifications are acceptable, unconditional appends avoid retaining processed identifiers. Here the organizer requires one reminder per move. Storage and a retention policy are part of that promise. Neither a receipt nor an acknowledgment alone measures the visible effect.

`dotnet run -c Release --no-build -- duplicate`

![One booking receipt accompanies two deliveries. There are two reminder rows without the inbox and one with it. A single delivery produces one in both cases.](runs/duplicate.png)

[Direct run as text](runs/duplicate.txt)

```text
Same M7:8 twice | attempts/reminders
No inbox 2/2 | inbox 2/1
One booking receipt each | no stop both 1/1
```

<details>
<summary>Claude Code · Opus 5.6 · duplicate · command and result</summary>

![Claude Code · Opus 5.6. One booking receipt accompanies two deliveries. There are two reminder rows without the inbox and one with it. A single delivery produces one in both cases.](runs/duplicate-claude.png)

[Read this capture as text](runs/duplicate-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- duplicate
Same M7:8 twice | attempts/reminders
No inbox 2/2 | inbox 2/1
One booking receipt each | no stop both 1/1
Exit 0
14/duplicate PASS No inbox 2/2 | inbox 2/1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · duplicate · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. One booking receipt accompanies two deliveries. There are two reminder rows without the inbox and one with it. A single delivery produces one in both cases.](runs/duplicate-codex.png)

[Read this capture as text](runs/duplicate-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- duplicate
Same M7:8 twice | attempts/reminders
No inbox 2/2 | inbox 2/1
One booking receipt each | no stop both 1/1
Exit 0
14/duplicate PASS No inbox 2/2 | inbox 2/1
```

</details>

## Where can the event commit?

The booking is in Moves under key D1. The pending event goes to Queue. What survives if its write fails?

[Partition.cs](Partition.cs) · This local model applies the ordinary Azure Cosmos DB for NoSQL transactional batch rule. The project makes no Azure calls. Give the two items different keys and our fixture uses two independent saves. If the second fails, Birch survives without an event. With the same container and key we choose one batch and that failure leaves Cedar with zero events. Putting D1 in another container also forces the split in this model. Without the fault both layouts yield Birch and one event. Grouping by meeting puts the associated writes together, but cannot put two different meeting partitions in that same batch. Separate saves suit data that can be reconstructed independently.

`dotnet run -c Release --no-build -- batch`

![A failed second save leaves Birch and zero events. The modeled batch leaves Cedar and zero. Both produce Birch with one event when healthy.](runs/batch.png)

[Direct run as text](runs/batch.txt)

```text
batch | local model | event write fails
split (Birch, 0) | one batch (Cedar, 0)
Healthy | Birch and 1 event in both
Same D1 in another container | Birch and 0
```

<details>
<summary>Claude Code · Opus 5.6 · batch · command and result</summary>

![Claude Code · Opus 5.6. A failed second save leaves Birch and zero events. The modeled batch leaves Cedar and zero. Both produce Birch with one event when healthy.](runs/batch-claude.png)

[Read this capture as text](runs/batch-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- batch
batch | local model | event write fails
split (Birch, 0) | one batch (Cedar, 0)
Healthy | Birch and 1 event in both
Same D1 in another container | Birch and 0
Exit 0
14/batch PASS split (Birch, 0) | one batch (Cedar, 0)
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · batch · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. A failed second save leaves Birch and zero events. The modeled batch leaves Cedar and zero. Both produce Birch with one event when healthy.](runs/batch-codex.png)

[Read this capture as text](runs/batch-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- batch
batch | local model | event write fails
split (Birch, 0) | one batch (Cedar, 0)
Healthy | Birch and 1 event in both
Same D1 in another container | Birch and 0
Exit 0
14/batch PASS split (Birch, 0) | one batch (Cedar, 0)
```

</details>

## Can a relay replay the same event?

The receiver saw M7, but the relay missed its acknowledgment. How many distinct keys will the receiver see by the end of M8?

[Partition.cs](Partition.cs) · The sender advances its cursor only after acknowledgment. With no loss, two calls carry two different keys. Lose the first acknowledgment and both schedules send M7 twice, then M8. Appending the call number makes all three keys distinct. Retaining the original event ID gives the receiver two keys for the same three calls. A per-attempt ID can help diagnose retries. It cannot by itself identify two attempts at the same event. This local set assumes unique IDs and stable payloads. It costs one entry per remembered key and disappears on exit. Distinct key counts alone say nothing about how many reminders were stored.

`dotnet run -c Release --no-build -- identity`

![Both relays make three calls and finish at position two. Attempt IDs give three keys and event IDs give two. With no loss both give two.](runs/identity.png)

[Direct run as text](runs/identity.txt)

```text
identity | first acknowledgment lost
Attempt keys 3 | stable keys 2 | calls 3
Next position 2 in both
Healthy | 2 calls and 2 keys in both
```

<details>
<summary>Claude Code · Opus 5.6 · identity · command and result</summary>

![Claude Code · Opus 5.6. Both relays make three calls and finish at position two. Attempt IDs give three keys and event IDs give two. With no loss both give two.](runs/identity-claude.png)

[Read this capture as text](runs/identity-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- identity
identity | first acknowledgment lost
Attempt keys 3 | stable keys 2 | calls 3
Next position 2 in both
Healthy | 2 calls and 2 keys in both
Exit 0
14/identity PASS Attempt keys 3 | stable keys 2 | calls 3
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · identity · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Both relays make three calls and finish at position two. Attempt IDs give three keys and event IDs give two. With no loss both give two.](runs/identity-codex.png)

[Read this capture as text](runs/identity-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- identity
identity | first acknowledgment lost
Attempt keys 3 | stable keys 2 | calls 3
Next position 2 in both
Healthy | 2 calls and 2 keys in both
Exit 0
14/identity PASS Attempt keys 3 | stable keys 2 | calls 3
```

</details>

## Which room should the assistant show?

Oak at version 9 arrives before Birch at version 8. Each operation ID occurs only once. Will duplicate detection protect the display?

[Ordering.cs](Ordering.cs) · Start at Cedar, version 7. With versions 8 and 9 in order both readers show Oak. Reverse them and the last distinct arrival overwrites Oak with Birch. A version check keeps Oak. Both records are genuine. The late one still proves that M7 happened. The display needs only the highest version because each receipt contains the complete room for the same meeting. Relative edits or separate meetings would require different rules. A source that guarantees ordered delivery through the final update can use the simpler overwrite.

`dotnet run -c Release --no-build -- reverse`

![Both readers show Oak in order. In reverse, the last distinct arrival leaves Birch v8 while the version check keeps Oak v9.](runs/reverse.png)

[Direct run as text](runs/reverse.txt)

```text
reverse | v9 then v8
Arrival Birch v8 | version Oak v9
v8 then v9 | Oak v9 in both
```

<details>
<summary>Claude Code · Opus 5.6 · reverse · command and result</summary>

![Claude Code · Opus 5.6. Both readers show Oak in order. In reverse, the last distinct arrival leaves Birch v8 while the version check keeps Oak v9.](runs/reverse-claude.png)

[Read this capture as text](runs/reverse-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- reverse
reverse | v9 then v8
Arrival Birch v8 | version Oak v9
v8 then v9 | Oak v9 in both
Exit 0
14/reverse PASS Arrival Birch v8 | version Oak v9
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · reverse · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Both readers show Oak in order. In reverse, the last distinct arrival leaves Birch v8 while the version check keeps Oak v9.](runs/reverse-codex.png)

[Read this capture as text](runs/reverse-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- reverse
reverse | v9 then v8
Arrival Birch v8 | version Oak v9
v8 then v9 | Oak v9 in both
Exit 0
14/reverse PASS Arrival Birch v8 | version Oak v9
```

</details>

## Can Oak confirm the earlier move?

The view starts at version 7 and receives only 9. What evidence shows that M7 supplied version 8?

[Ordering.cs](Ordering.cs) · With both receipts, the exact M7 record supplies the answer and neither reader consults the ledger. With only M8, a guess based on the version reports Confirmed. A different operation could have occupied version 8. The second path spends one lookup on that gap. A missing entry or the M8 receipt leaves M7 unknown. Only the matching Birch receipt confirms it. The scripted ledger stands for a read authorized for D1. This question concerns the history of M7. Asking for the latest room alone would not justify the extra lookup.

`dotnet run -c Release --no-build -- gap`

![Only v9 arrives. Inference says Confirmed and a missing receipt leaves Unknown after one lookup. The matching receipt confirms M7. In order both need no lookup.](runs/gap.png)

[Direct run as text](runs/gap.txt)

```text
gap | v9 only | did M7 commit?
Infer Confirmed | verify Unknown
M7 receipt | Confirmed after 1 read
v8 then v9 | Confirmed without lookup in both
```

<details>
<summary>Claude Code · Opus 5.6 · gap · command and result</summary>

![Claude Code · Opus 5.6. Only v9 arrives. Inference says Confirmed and a missing receipt leaves Unknown after one lookup. The matching receipt confirms M7. In order both need no lookup.](runs/gap-claude.png)

[Read this capture as text](runs/gap-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- gap
gap | v9 only | did M7 commit?
Infer Confirmed | verify Unknown
M7 receipt | Confirmed after 1 read
v8 then v9 | Confirmed without lookup in both
Exit 0
14/gap PASS Infer Confirmed | verify Unknown
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · gap · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Only v9 arrives. Inference says Confirmed and a missing receipt leaves Unknown after one lookup. The matching receipt confirms M7. In order both need no lookup.](runs/gap-codex.png)

[Read this capture as text](runs/gap-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- gap
gap | v9 only | did M7 commit?
Infer Confirmed | verify Unknown
M7 receipt | Confirmed after 1 read
v8 then v9 | Confirmed without lookup in both
Exit 0
14/gap PASS Infer Confirmed | verify Unknown
```

</details>

## Can the successful schedules hide the error?

Each receipt arrives twice. How many distinct orders leave Oak on screen after both duplicates have been discarded?

[Ordering.cs](Ordering.cs) · In `9889`, the first 9 puts Oak on the display and the first 8 arrives late. Both rules ignore the last two deliveries because their operation IDs have already appeared. The arrival rule finishes at Birch. Keeping the highest version preserves Oak. Try `98` on paper. The error survives even with no duplicates.

Choose two positions for Birch. The first 8 leaves three, two or one choices for the next, giving `3 + 2 + 1 = 6` distinct orders. Arrival succeeds exactly when 8 appears first, in three orders. The version rule succeeds in all six. Both policies inspect the same saved arrays. The counts cover these schedules and give no production frequencies. Check the totals in [Claude Code](runs/history-claude.txt) and [ChatGPT Codex](runs/history-codex.txt).

`dotnet run -c Release --no-build -- history`

![Each operation arrives twice. The last distinct arrival gives Oak in three of six orders. Retaining the highest version gives Oak in all six.](runs/history.png)

[Direct run as text](runs/history.txt)

```text
history | v8 twice and v9 twice
Oak by arrival 3/6 | by version 6/6
Both suppress repeated operation IDs
```

<details>
<summary>Claude Code · Opus 5.6 · history · command and result</summary>

![Claude Code · Opus 5.6. Each operation arrives twice. The last distinct arrival gives Oak in three of six orders. Retaining the highest version gives Oak in all six.](runs/history-claude.png)

[Read this capture as text](runs/history-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- history
history | v8 twice and v9 twice
Oak by arrival 3/6 | by version 6/6
Both suppress repeated operation IDs
Exit 0
14/history PASS Oak by arrival 3/6 | by version 6/6
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · history · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Each operation arrives twice. The last distinct arrival gives Oak in three of six orders. Retaining the highest version gives Oak in all six.](runs/history-codex.png)

[Read this capture as text](runs/history-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
[chapters/14-MoveLedger] dotnet run -c Release --no-build -- history
history | v8 twice and v9 twice
Oak by arrival 3/6 | by version 6/6
Both suppress repeated operation IDs
Exit 0
14/history PASS Oak by arrival 3/6 | by version 6/6
```

</details>

[Worked exercise](Solution.md) · [Chapter index](../../Comparisons.md)

[Play Round 15](../15-ResumeReview/Comparison.md) · [Back to the project](README.md)
