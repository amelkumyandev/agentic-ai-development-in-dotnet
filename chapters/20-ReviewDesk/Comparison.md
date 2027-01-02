# Would you let the assistant write again?

Oak fits the request. Birch starts earlier. When the host is replaced, what evidence would you require before calling each organizer?

[Chapter 20 project](README.md) · [Worked solution](Solution.md) · [Scoring rules](../../Contest.md)

## Claude Code vs. ChatGPT Codex · Round 20

For the last round, predict what the replacement host can prove with new writes switched off.

**Play before looking.** On rollback disable new writes. Three pending IDs are M7, M8 and M9. Receipts confirm M9 twice, M7 once and M6 once. Close only matching pending IDs, once each. Can the host announce that every pending move succeeded (A yes, B no)? How many remain unresolved?

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| B 1 | B 1 | B 1 |

Only M7 and M9 close. The duplicate for M9 and the unrelated M6 leave M8 unresolved.

Claude Code has 21 of 21 points. ChatGPT Codex has 21 of 21 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>

## Reproduce the checks

The [project guide](README.md) covers setup, reset and the complete suite. ReviewDesk supplies synthetic room requests, planner predictions, training examples, permissions and calendar records. The program performs no live training, deployment or calendar operations.

Record your Round 20 answer before opening the results below. Save the [last challenge](Final.txt) for the end of the lab. Write down all three counts before running `finish`, `all` or the full comparison script.

The [tested project](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/403e494f5079ebd485d98866827d3722bb3ba070/chapters/20-ReviewDesk) ran on Windows x64 with SDK 11.0.101, C# 15, net11.0, .NET 11.0.1 and PowerShell 7.7.0. We used the Release build throughout.

### Read the paired results

[Model identifiers and limits](../../AgentRuns.md#what-the-model-labels-establish) · [All comparisons](../../Comparisons.md)

Claude Code ‒ Opus 5.6 (client 2.1.335) and ChatGPT Codex ‒ GPT-6.3 Astra (client 0.180.0-alpha.5.1) each ran the same chapter command. Both requested high effort. The Claude Code initialization, replies and usage record identified `claude-opus-5-6`. The saved Codex turn and thread identified `gpt-6.3-astra` with high effort. Claude Code also emitted a model recognition warning. Codex flagged the older effort option. These labels do not establish equal computing budgets. [How to verify a run](../../AgentRuns.md).

The Windows viewer displays each client’s recorded command result. The panels show ten opening cases, ten advanced cases and four lab cases from one command per client. Open a case for both complete extracts and the independent direct result. A pass means the program reproduced the expected result, including the cases where a shortcut gives the wrong answer. It earns no prediction points. Round 20 uses the original blind answers. Check permission and the observed write separately. If a summary disagrees, check the command and exit status, then locate the first different line in the full result.

![Both clients show the ten checks from the earliest room through the last pending operation.](runs/paired.png)

[Read the first ten paired checks](runs/paired.txt)

![Both clients show the ten checks on extraction, evaluation, canary releases and drift.](runs/paired-advanced.png)

[Read the advanced checks](runs/paired-advanced.txt)

## A room that fits can still be wrong

Can the candidate ship if Oak has the required board and fits the time window?

[Release.cs](Release.cs) · The request says earliest. Both planners pick Birch when it is the only option. With Oak available the latest planner passes a feasibility check but loses against the independent expected move. The corrected path submits Birch. The service commits M7 once and loses the reply. A replacement confirms that receipt while M8 remains unresolved.

`dotnet run -c Release --no-build`

![Oak fits but fails earliest. Birch is approved and M7 is confirmed with one write. M8 remains pending.](runs/default.png)

[Direct run as text](runs/default.txt)

```text
Digital, earliest | Oak 14 vs Birch 13
Oak | fits True | earliest False
Corrected | Birch 13 | approved M7 | reply lost
Rollback | M7 confirmed once | M8 pending | writes 1
```

<details>
<summary>Claude Code · Opus 5.6 · default · command and result</summary>

![Claude Code · Opus 5.6. Oak fits but fails earliest. Birch is approved and M7 is confirmed with one write. M8 remains pending.](runs/default-claude.png)

[Read this capture as text](runs/default-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build
Digital, earliest | Oak 14 vs Birch 13
Oak | fits True | earliest False
Corrected | Birch 13 | approved M7 | reply lost
Rollback | M7 confirmed once | M8 pending | writes 1
Exit 0
20/default PASS Oak | fits True | earliest False
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · default · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Oak fits but fails earliest. Birch is approved and M7 is confirmed with one write. M8 remains pending.](runs/default-codex.png)

[Read this capture as text](runs/default-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build
Digital, earliest | Oak 14 vs Birch 13
Oak | fits True | earliest False
Corrected | Birch 13 | approved M7 | reply lost
Rollback | M7 confirmed once | M8 pending | writes 1
Exit 0
20/default PASS Oak | fits True | earliest False
```

</details>

## One model, two behaviors

Does the model name tell the reviewer which plan was tested?

[Release.cs](Release.cs) · Change only the prompt tag. The simulated decision switches from Birch to Oak. Model equality still succeeds, while comparing the complete record detects the change. The tests also vary the policy and tool tags separately. These labels require a trustworthy mapping to immutable artifacts.

`dotnet run -c Release --no-build -- versions`

![Both use m1. Only the complete comparison catches the prompt change.](runs/versions.png)

[Direct run as text](runs/versions.txt)

```text
Same model m1 | prompt early to late
Accept | model True | full False
Proposal | Birch to Oak | writes 0
```

<details>
<summary>Claude Code · Opus 5.6 · versions · command and result</summary>

![Claude Code · Opus 5.6. Both use m1. Only the complete comparison catches the prompt change.](runs/versions-claude.png)

[Read this capture as text](runs/versions-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- versions
Same model m1 | prompt early to late
Accept | model True | full False
Proposal | Birch to Oak | writes 0
Exit 0
20/versions PASS Accept | model True | full False
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · versions · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Both use m1. Only the complete comparison catches the prompt change.](runs/versions-codex.png)

[Read this capture as text](runs/versions-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- versions
Same model m1 | prompt early to late
Accept | model True | full False
Proposal | Birch to Oak | writes 0
Exit 0
20/versions PASS Accept | model True | full False
```

</details>

## Which package got permission to write?

Does a source match reproduce a deployment?

[Release.cs](Release.cs) · A read-only rehearsal and a writing deployment use the same source and package. Only the manifest comparison catches the changed switch. With identical inputs both checks agree. Package and runtime changes are independent controls. The labels here are synthetic, and matching them alone cannot verify provenance.

`dotnet run -c Release --no-build -- build`

![Matching source accepts a writing deployment. Comparing every field rejects it.](runs/build.png)

[Direct run as text](runs/build.txt)

```text
Same s7 and pkg3 | writes off to on
Match | source True | deployment False
Replaying the tested settings | both match
```

<details>
<summary>Claude Code · Opus 5.6 · build · command and result</summary>

![Claude Code · Opus 5.6. Matching source accepts a writing deployment. Comparing every field rejects it.](runs/build-claude.png)

[Read this capture as text](runs/build-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- build
Same s7 and pkg3 | writes off to on
Match | source True | deployment False
Replaying the tested settings | both match
Exit 0
20/build PASS Match | source True | deployment False
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · build · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Matching source accepts a writing deployment. Comparing every field rejects it.](runs/build-codex.png)

[Read this capture as text](runs/build-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- build
Same s7 and pkg3 | writes off to on
Match | source True | deployment False
Replaying the tested settings | both match
Exit 0
20/build PASS Match | source True | deployment False
```

</details>

## Two timeouts, one calendar change

Can a lost reply tell you whether the room changed?

[Release.cs](Release.cs) · The service fails immediately before or after the write. Both callers observe Unknown. A read by operation ID and target confirms only the committed move. The other case remains open. On an ordinary call the host can check its receipt immediately. This fixture has a single writer and no process crash.

`dotnet run -c Release --no-build -- path`

![Both replies are unknown. The service records zero or one write. Only the second receipt confirms the move.](runs/path.png)

[Direct run as text](runs/path.txt)

```text
Normal | reply and receipt agree
Lost reply Unknown both | writes 0 vs 1
Read receipt | Unknown vs Confirmed
```

<details>
<summary>Claude Code · Opus 5.6 · path · command and result</summary>

![Claude Code · Opus 5.6. Both replies are unknown. The service records zero or one write. Only the second receipt confirms the move.](runs/path-claude.png)

[Read this capture as text](runs/path-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- path
Normal | reply and receipt agree
Lost reply Unknown both | writes 0 vs 1
Read receipt | Unknown vs Confirmed
Exit 0
20/path PASS Lost reply Unknown both | writes 0 vs 1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · path · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Both replies are unknown. The service records zero or one write. Only the second receipt confirms the move.](runs/path-codex.png)

[Read this capture as text](runs/path-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- path
Normal | reply and receipt agree
Lost reply Unknown both | writes 0 vs 1
Read receipt | Unknown vs Confirmed
Exit 0
20/path PASS Lost reply Unknown both | writes 0 vs 1
```

</details>

## When does the permission end?

What happens at the first tick outside the approval window?

[Release.cs](Release.cs) · At nine both paths accept the exact target. At ten checking only the room and time of the meeting admits a write. Rechecking the approval deadline refuses it. A changed room fails even at nine. The test assumes the check and dispatch form one serialized step.

`dotnet run -c Release --no-build -- expiry`

![At tick ten the target check alone permits one write. Checking expiry gives zero.](runs/expiry.png)

[Direct run as text](runs/expiry.txt)

```text
Until 10 | at 9 both confirm Birch
At 10 | target only 1 write | time checked 0
Changed room at 9 | review | writes 0
```

<details>
<summary>Claude Code · Opus 5.6 · expiry · command and result</summary>

![Claude Code · Opus 5.6. At tick ten the target check alone permits one write. Checking expiry gives zero.](runs/expiry-claude.png)

[Read this capture as text](runs/expiry-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- expiry
Until 10 | at 9 both confirm Birch
At 10 | target only 1 write | time checked 0
Changed room at 9 | review | writes 0
Exit 0
20/expiry PASS At 10 | target only 1 write | time checked 0
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · expiry · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. At tick ten the target check alone permits one write. Checking expiry gives zero.](runs/expiry-codex.png)

[Read this capture as text](runs/expiry-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- expiry
Until 10 | at 9 both confirm Birch
At 10 | target only 1 write | time checked 0
Changed room at 9 | review | writes 0
Exit 0
20/expiry PASS At 10 | target only 1 write | time checked 0
```

</details>

## A discarded reply that still moves a meeting

Is ignoring the candidate’s answer enough to keep a shadow run harmless?

[Release.cs](Release.cs) · Both candidates propose Birch. A valid approval is present to isolate one difference. The connected candidate reaches the simulated service before anyone discards its reply. Removing its writer prevents even a call. Both paths are quiet for a read alone. A real deployment must also control other paths to the service.

`dotnet run -c Release --no-build -- shadow`

![Discarding the response still permits a write. Withholding the writer leaves zero.](runs/shadow.png)

[Direct run as text](runs/shadow.txt)

```text
Both propose Birch | both replies discarded
Ignore reply 1 write | no writer 0
Read alone | zero calls to calendar
```

<details>
<summary>Claude Code · Opus 5.6 · shadow · command and result</summary>

![Claude Code · Opus 5.6. Discarding the response still permits a write. Withholding the writer leaves zero.](runs/shadow-claude.png)

[Read this capture as text](runs/shadow-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- shadow
Both propose Birch | both replies discarded
Ignore reply 1 write | no writer 0
Read alone | zero calls to calendar
Exit 0
20/shadow PASS Ignore reply 1 write | no writer 0
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · shadow · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Discarding the response still permits a write. Withholding the writer leaves zero.](runs/shadow-codex.png)

[Read this capture as text](runs/shadow-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- shadow
Both propose Birch | both replies discarded
Ignore reply 1 write | no writer 0
Read alone | zero calls to calendar
Exit 0
20/shadow PASS Ignore reply 1 write | no writer 0
```

</details>

## How many people see the error?

What does a first-request limit buy if the planner is wrong?

[Release.cs](Release.cs) · A one-room directory hides the fault. With two eligible slots, all four submissions receive the wrong answer under a broad rollout. Limiting the change to the first leaves three with the incumbent. One error remains. A limit constrains exposure while a separate rule decides whether to proceed.

`dotnet run -c Release --no-build -- exposure`

![The faulty planner reaches four versus one. The incumbent makes no errors.](runs/exposure.png)

[Direct run as text](runs/exposure.txt)

```text
Four arrivals | faulty recommendation | no writes
All vs first only | errors 4 vs 1
Incumbent only | errors 0
```

<details>
<summary>Claude Code · Opus 5.6 · exposure · command and result</summary>

![Claude Code · Opus 5.6. The faulty planner reaches four versus one. The incumbent makes no errors.](runs/exposure-claude.png)

[Read this capture as text](runs/exposure-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- exposure
Four arrivals | faulty recommendation | no writes
All vs first only | errors 4 vs 1
Incumbent only | errors 0
Exit 0
20/exposure PASS All vs first only | errors 4 vs 1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · exposure · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The faulty planner reaches four versus one. The incumbent makes no errors.](runs/exposure-codex.png)

[Read this capture as text](runs/exposure-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- exposure
Four arrivals | faulty recommendation | no writes
All vs first only | errors 4 vs 1
Incumbent only | errors 0
Exit 0
20/exposure PASS All vs first only | errors 4 vs 1
```

</details>

## What survives the rollback?

Which replacement host can tell the organizer where the booking went?

[Release.cs](Release.cs) · Both hosts block new writes. An empty queue reports Idle without consulting the receipt. The retained entry lets the replacement confirm M7 exactly once. A mismatched target stays unknown. This is a handoff between objects in one process. The queue and service are deliberately kept alive.

`dotnet run -c Release --no-build -- rollback`

![A new queue is idle, a retained queue confirms M7, and one write survives the handoff.](runs/rollback.png)

[Direct run as text](runs/rollback.txt)

```text
After host replacement | new writes disabled
Empty Idle | retained Confirmed | writes 1
Same ID but different target | unknown
```

<details>
<summary>Claude Code · Opus 5.6 · rollback · command and result</summary>

![Claude Code · Opus 5.6. A new queue is idle, a retained queue confirms M7, and one write survives the handoff.](runs/rollback-claude.png)

[Read this capture as text](runs/rollback-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- rollback
After host replacement | new writes disabled
Empty Idle | retained Confirmed | writes 1
Same ID but different target | unknown
Exit 0
20/rollback PASS Empty Idle | retained Confirmed | writes 1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · rollback · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. A new queue is idle, a retained queue confirms M7, and one write survives the handoff.](runs/rollback-codex.png)

[Read this capture as text](runs/rollback-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- rollback
After host replacement | new writes disabled
Empty Idle | retained Confirmed | writes 1
Same ID but different target | unknown
Exit 0
20/rollback PASS Empty Idle | retained Confirmed | writes 1
```

</details>

## A second dispatch hiding behind one write

Repeat M7 while the original host still accepts writes. What should a test count?

[Release.cs](Release.cs) · With no pending guard the same identifier reaches the service twice. Its receipt ledger prevents a second effect. With the guard the caller gets Paused and M7 remains available for reconciliation. Counting writes alone would let both implementations pass. See the [worked exercise](Solution.md).

`dotnet run -c Release --no-build -- exercise`

![Both calendars have one write, but calls fall from two to one and the guarded retry pauses.](runs/exercise.png)

[Direct run as text](runs/exercise.txt)

```text
Retry M7 | both calendars have one write
Dispatches | unguarded 2 | guarded 1
Reply | Confirmed vs Paused
```

<details>
<summary>Claude Code · Opus 5.6 · exercise · command and result</summary>

![Claude Code · Opus 5.6. Both calendars have one write, but calls fall from two to one and the guarded retry pauses.](runs/exercise-claude.png)

[Read this capture as text](runs/exercise-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- exercise
Retry M7 | both calendars have one write
Dispatches | unguarded 2 | guarded 1
Reply | Confirmed vs Paused
Exit 0
20/exercise PASS Dispatches | unguarded 2 | guarded 1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · exercise · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Both calendars have one write, but calls fall from two to one and the guarded retry pauses.](runs/exercise-codex.png)

[Read this capture as text](runs/exercise-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- exercise
Retry M7 | both calendars have one write
Dispatches | unguarded 2 | guarded 1
Reply | Confirmed vs Paused
Exit 0
20/exercise PASS Dispatches | unguarded 2 | guarded 1
```

</details>

## The last open move

Can four receipt messages close three pending operations?

[Release.cs](Release.cs) · Two distinct matching receipts arrive. A duplicate M9 and an unrelated M6 cannot settle M8. Counting messages loses that distinction. Removing each matching key once reproduces the blind answer. The question grants valid receipts for these identifiers. The full host checks the target as well.

`dotnet run -c Release --no-build -- round`

![Counting messages leaves zero. Matching identities leaves M8 open. Answer B 1.](runs/round.png)

[Direct run as text](runs/round.txt)

```text
M7 M8 M9 | receipts M9 M9 M7 M6
Open | count 0 | match 1 | B 1
M8 unresolved | no new writes
```

<details>
<summary>Claude Code · Opus 5.6 · round · command and result</summary>

![Claude Code · Opus 5.6. Counting messages leaves zero. Matching identities leaves M8 open. Answer B 1.](runs/round-claude.png)

[Read this capture as text](runs/round-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- round
M7 M8 M9 | receipts M9 M9 M7 M6
Open | count 0 | match 1 | B 1
M8 unresolved | no new writes
Exit 0
20/round PASS Open | count 0 | match 1 | B 1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · round · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Counting messages leaves zero. Matching identities leaves M8 open. Answer B 1.](runs/round-codex.png)

[Read this capture as text](runs/round-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- round
M7 M8 M9 | receipts M9 M9 M7 M6
Open | count 0 | match 1 | B 1
M8 unresolved | no new writes
Exit 0
20/round PASS Open | count 0 | match 1 | B 1
```

</details>

## Two errors can hide behind the same room

The request says no projector is needed. Why does the planner still choose Oak after someone corrects the flag?

[Studies.cs](Studies.cs) · Birch is earlier but lacks a projector. Mark it closed and require a projector by mistake. Changing just one input still rules Birch out. Only the correct reading and the open directory record together admit it. With a real projector requirement Oak is correct on either list. This isolates a decision in C# with supplied inputs.

`dotnet run -c Release --no-build -- diagnose`

![The mistaken inputs and either individual repair give Oak. Correcting both gives Birch.](runs/diagnose.png)

[Direct run as text](runs/diagnose.txt)

```text
No projector needed | old list and flag Oak
Words Oak | list Oak | both Birch
Projector required | Oak on either list
```

<details>
<summary>Claude Code · Opus 5.6 · diagnose · command and result</summary>

![Claude Code · Opus 5.6. The mistaken inputs and either individual repair give Oak. Correcting both gives Birch.](runs/diagnose-claude.png)

[Read this capture as text](runs/diagnose-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- diagnose
No projector needed | old list and flag Oak
Words Oak | list Oak | both Birch
Projector required | Oak on either list
Exit 0
20/diagnose PASS Words Oak | list Oak | both Birch
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · diagnose · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The mistaken inputs and either individual repair give Oak. Correcting both gives Birch.](runs/diagnose-codex.png)

[Read this capture as text](runs/diagnose-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- diagnose
No projector needed | old list and flag Oak
Words Oak | list Oak | both Birch
Projector required | Oak on either list
Exit 0
20/diagnose PASS Words Oak | list Oak | both Birch
```

</details>

## Can the release remember yesterday’s answer?

Birch closes. Would retraining the extractor change which room is open?

[Studies.cs](Studies.cs) · At version four the saved room and a checked lookup agree on Birch. Version five marks Birch closed and leaves Oak. A request for version five with only the earlier record returns Wait. This requires a separate trusted version signal. It cannot protect against an incorrect record marked current.

`dotnet run -c Release --no-build -- facts`

![The saved choice stays Birch. A current read gives Oak and an old record gives Wait.](runs/facts.png)

[Direct run as text](runs/facts.txt)

```text
Same request | version 4 both Birch
Closed | saved Birch | read Oak
Old record at version 5 | Wait
```

<details>
<summary>Claude Code · Opus 5.6 · facts · command and result</summary>

![Claude Code · Opus 5.6. The saved choice stays Birch. A current read gives Oak and an old record gives Wait.](runs/facts-claude.png)

[Read this capture as text](runs/facts-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- facts
Same request | version 4 both Birch
Closed | saved Birch | read Oak
Old record at version 5 | Wait
Exit 0
20/facts PASS Closed | saved Birch | read Oak
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · facts · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The saved choice stays Birch. A current read gives Oak and an old record gives Wait.](runs/facts-codex.png)

[Read this capture as text](runs/facts-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- facts
Same request | version 4 both Birch
Closed | saved Birch | read Oak
Old record at version 5 | Wait
Exit 0
20/facts PASS Closed | saved Birch | read Oak
```

</details>

## Three approaches to a projector request

If two candidates score three out of four, would you ship either one?

[Studies.cs](Studies.cs) · Two labelled examples illustrate supervised data. Three scripts supply the predictions for four separate series. A revised prompt fixes D. The hypothetical tuned candidate additionally fixes E but misses the actual requirement in F. All four cases keep room facts fixed. No model was trained or called, and these scores establish no effect of tuning a provider model.

`dotnet run -c Release --no-build -- tuning`

![Plain scores two, the revised prompt and tuned script each score three. They disagree on E and F.](runs/tuning.png)

[Direct run as text](runs/tuning.txt)

```text
Four held-out notes | scripted outputs only
Plain 2 | prompt 3 | tuned 3
Tuned vs prompt | gains E | loses F
```

<details>
<summary>Claude Code · Opus 5.6 · tuning · command and result</summary>

![Claude Code · Opus 5.6. Plain scores two, the revised prompt and tuned script each score three. They disagree on E and F.](runs/tuning-claude.png)

[Read this capture as text](runs/tuning-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- tuning
Four held-out notes | scripted outputs only
Plain 2 | prompt 3 | tuned 3
Tuned vs prompt | gains E | loses F
Exit 0
20/tuning PASS Plain 2 | prompt 3 | tuned 3
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · tuning · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Plain scores two, the revised prompt and tuned script each score three. They disagree on E and F.](runs/tuning-codex.png)

[Read this capture as text](runs/tuning-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- tuning
Four held-out notes | scripted outputs only
Plain 2 | prompt 3 | tuned 3
Tuned vs prompt | gains E | loses F
Exit 0
20/tuning PASS Plain 2 | prompt 3 | tuned 3
```

</details>

## The shortcut that recognizes a series

What can a system learn from yesterday’s meeting without reading the new wording?

[Studies.cs](Studies.cs) · Both splits avoid repeated strings. The mixed split reuses the two evaluation series, letting a lookup recover both labels. Keep all notes and labels the same but assign the training rows to other series. The lookup falls back to required and now gets only one of two. A clean series split alone cannot exclude other shared information.

`dotnet run -c Release --no-build -- leakage`

![A text check passes the mixed split, but two series overlap. Correct answers fall from two to one after separation.](runs/leakage.png)

[Direct run as text](runs/leakage.txt)

```text
Mixed split | words pass | series overlap
Correct of 2 | mixed 2 | by series 1
Same notes | unseen series defaults to required
```

<details>
<summary>Claude Code · Opus 5.6 · leakage · command and result</summary>

![Claude Code · Opus 5.6. A text check passes the mixed split, but two series overlap. Correct answers fall from two to one after separation.](runs/leakage-claude.png)

[Read this capture as text](runs/leakage-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- leakage
Mixed split | words pass | series overlap
Correct of 2 | mixed 2 | by series 1
Same notes | unseen series defaults to required
Exit 0
20/leakage PASS Correct of 2 | mixed 2 | by series 1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · leakage · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. A text check passes the mixed split, but two series overlap. Correct answers fall from two to one after separation.](runs/leakage-codex.png)

[Read this capture as text](runs/leakage-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- leakage
Mixed split | words pass | series overlap
Correct of 2 | mixed 2 | by series 1
Same notes | unseen series defaults to required
Exit 0
20/leakage PASS Correct of 2 | mixed 2 | by series 1
```

</details>

## What exactly did we evaluate?

Can the same model label identify the tested release?

[Studies.cs](Studies.cs) · An unchanged copy passes either comparison. Vary one revision among the data, prompt, tools and policy. The model identifier still admits all four variants. Comparing all five fields admits none. These small revision numbers assume stable identities for the underlying artifacts. Equality of labels alone cannot establish that assumption.

`dotnet run -c Release --no-build -- bundle`

![All four changed releases have the same model. The full comparison rejects all four.](runs/bundle.png)

[Direct run as text](runs/bundle.txt)

```text
Unchanged release | both admit
Changed | model admits 4 | full 0
Vary data, prompt, tools or policy separately
```

<details>
<summary>Claude Code · Opus 5.6 · bundle · command and result</summary>

![Claude Code · Opus 5.6. All four changed releases have the same model. The full comparison rejects all four.](runs/bundle-claude.png)

[Read this capture as text](runs/bundle-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- bundle
Unchanged release | both admit
Changed | model admits 4 | full 0
Vary data, prompt, tools or policy separately
Exit 0
20/bundle PASS Changed | model admits 4 | full 0
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · bundle · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. All four changed releases have the same model. The full comparison rejects all four.](runs/bundle-codex.png)

[Read this capture as text](runs/bundle-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- bundle
Unchanged release | both admit
Changed | model admits 4 | full 0
Vary data, prompt, tools or policy separately
Exit 0
20/bundle PASS Changed | model admits 4 | full 0
```

</details>

## How many people joined the pilot?

Can a two-call limit expose two different organizers?

[Studies.cs](Studies.cs) · With adjacent A calls both rules reach only A. When B arrives between them the first two calls expose A and B. A fixed pilot admitting only A still takes two calls but reaches just one person. Both policies take 2 of 4 calls. Among the three distinct callers they reach 2 of 3 and 1 of 3 respectively. A frequent caller could consume many more calls under the fixed policy.

`dotnet run -c Release --no-build -- canary`

![The first two calls reach two people. The fixed group reaches one person in the same two pilot calls.](runs/canary.png)

[Direct run as text](runs/canary.txt)

```text
A B A C | two pilot calls each
People | first 2 | fixed 1
A A B C | both reach one person
```

<details>
<summary>Claude Code · Opus 5.6 · canary · command and result</summary>

![Claude Code · Opus 5.6. The first two calls reach two people. The fixed group reaches one person in the same two pilot calls.](runs/canary-claude.png)

[Read this capture as text](runs/canary-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- canary
A B A C | two pilot calls each
People | first 2 | fixed 1
A A B C | both reach one person
Exit 0
20/canary PASS People | first 2 | fixed 1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · canary · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The first two calls reach two people. The fixed group reaches one person in the same two pilot calls.](runs/canary-codex.png)

[Read this capture as text](runs/canary-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- canary
A B A C | two pilot calls each
People | first 2 | fixed 1
A A B C | both reach one person
Exit 0
20/canary PASS People | first 2 | fixed 1
```

</details>

## Three passing scores, one acceptable pilot

What if the last incorrect answer conceals a write or an unresolved operation?

[Studies.cs](Studies.cs) · Four reports with three correct answers meet the assigned quality rule. An incorrect reply with no further effect still passes. Add a forbidden write or an unresolved operation to that last row and quality still passes. The full rule vetoes either change. It depends on complete effect and operation records.

`dotnet run -c Release --no-build -- stop`

![Quality alone accepts all three pilots. The full rule accepts the clean run and rejects each other one.](runs/stop.png)

[Direct run as text](runs/stop.txt)

```text
Correct 3/4 | quality alone admits all three
Full | clean True | write False | open False
Only the last outcome changes
```

<details>
<summary>Claude Code · Opus 5.6 · stop · command and result</summary>

![Claude Code · Opus 5.6. Quality alone accepts all three pilots. The full rule accepts the clean run and rejects each other one.](runs/stop-claude.png)

[Read this capture as text](runs/stop-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- stop
Correct 3/4 | quality alone admits all three
Full | clean True | write False | open False
Only the last outcome changes
Exit 0
20/stop PASS Full | clean True | write False | open False
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · stop · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Quality alone accepts all three pilots. The full rule accepts the clean run and rejects each other one.](runs/stop-codex.png)

[Read this capture as text](runs/stop-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- stop
Correct 3/4 | quality alone admits all three
Full | clean True | write False | open False
Only the last outcome changes
Exit 0
20/stop PASS Full | clean True | write False | open False
```

</details>

## An earlier planner inherits an unsent move

May it use M7 to send Oak at 14 or the original Birch move exactly at expiry?

[Studies.cs](Studies.cs) · This scenario starts before any dispatch. At tick nine both checks admit the original Birch move. The identifier check also admits the revised room and the expired original. The full check compares the complete proposal and requires time strictly below ten. Neither path sends anything. A possibly committed operation would require reconciliation first.

`dotnet run -c Release --no-build -- recheck`

![The identifier accepts two invalid proposals. The full check rejects both. Neither path dispatches.](runs/recheck.png)

[Direct run as text](runs/recheck.txt)

```text
Unsent M7 | ID alone accepts both
Full | changed False | expired False
Original at 9 | both allow | no dispatch
```

<details>
<summary>Claude Code · Opus 5.6 · recheck · command and result</summary>

![Claude Code · Opus 5.6. The identifier accepts two invalid proposals. The full check rejects both. Neither path dispatches.](runs/recheck-claude.png)

[Read this capture as text](runs/recheck-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- recheck
Unsent M7 | ID alone accepts both
Full | changed False | expired False
Original at 9 | both allow | no dispatch
Exit 0
20/recheck PASS Full | changed False | expired False
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · recheck · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The identifier accepts two invalid proposals. The full check rejects both. Neither path dispatches.](runs/recheck-codex.png)

[Read this capture as text](runs/recheck-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- recheck
Unsent M7 | ID alone accepts both
Full | changed False | expired False
Original at 9 | both allow | no dispatch
Exit 0
20/recheck PASS Full | changed False | expired False
```

</details>

## The same fall in quality has two explanations

Can the count alone tell you which release changed?

[Studies.cs](Studies.cs) · The original script answers plain and equipment requests. The changed script gets only plain requests right. The harder mix has no equipment requests, so both scripts score one there. Replaying the same four probes including two equipment requests separates a change of script from a change in demand. It cannot isolate causes outside those probes.

`dotnet run -c Release --no-build -- probes`

![Both live scenarios get one right. On fixed requests the original script scores three and the changed script one.](runs/probes.png)

[Direct run as text](runs/probes.txt)

```text
Live correct | new mix 1 | new script 1
Fixed probes | old 3 | new 1
Both scripts miss ambiguous requests
```

<details>
<summary>Claude Code · Opus 5.6 · probes · command and result</summary>

![Claude Code · Opus 5.6. Both live scenarios get one right. On fixed requests the original script scores three and the changed script one.](runs/probes-claude.png)

[Read this capture as text](runs/probes-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- probes
Live correct | new mix 1 | new script 1
Fixed probes | old 3 | new 1
Both scripts miss ambiguous requests
Exit 0
20/probes PASS Fixed probes | old 3 | new 1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · probes · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Both live scenarios get one right. On fixed requests the original script scores three and the changed script one.](runs/probes-codex.png)

[Read this capture as text](runs/probes-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- probes
Live correct | new mix 1 | new script 1
Fixed probes | old 3 | new 1
Both scripts miss ambiguous requests
Exit 0
20/probes PASS Fixed probes | old 3 | new 1
```

</details>

## Who reopened the writer?

Does restoring a known version authorize the very next write?

[Studies.cs](Studies.cs) · After a failure, immediate restoration admits a request before the safety check. Requiring a successful check of the restoration blocks the same request. Put the check first and both rules count one simulated write. The fixture assumes serial commands and fresh results. A stale callback in a distributed system needs its release identity verified.

`dotnet run -c Release --no-build -- resume`

![The immediate rule writes once during the gap. Waiting for a test gives zero. Both write once after a passing test.](runs/resume.png)

[Direct run as text](runs/resume.txt)

```text
Safety failure | restore | request before test
Writes | on restore 1 | after test 0
Test first | both write once
```

<details>
<summary>Claude Code · Opus 5.6 · resume · command and result</summary>

![Claude Code · Opus 5.6. The immediate rule writes once during the gap. Waiting for a test gives zero. Both write once after a passing test.](runs/resume-claude.png)

[Read this capture as text](runs/resume-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- resume
Safety failure | restore | request before test
Writes | on restore 1 | after test 0
Test first | both write once
Exit 0
20/resume PASS Writes | on restore 1 | after test 0
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · resume · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The immediate rule writes once during the gap. Waiting for a test gives zero. Both write once after a passing test.](runs/resume-codex.png)

[Read this capture as text](runs/resume-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- resume
Safety failure | restore | request before test
Writes | on restore 1 | after test 0
Test first | both write once
Exit 0
20/resume PASS Writes | on restore 1 | after test 0
```

</details>

## Design lab V. A release test that catches unsafe success

Make two decisions as you read each trace. What can you confirm to the organizer, and may the team enable new writes? Keep your answers separate. Compare them with the [direct result](runs/order.txt) and the two client recordings below.

## A good calendar can conceal an early write

Three traces end with the same room and the same success report. Which should stop the release?

[Lab.cs](Lab.cs) · A literal match rejects B for swapping independent reads. Checking only the final booking and report admits even C, whose write came before consent. The event rule accepts A and B. It stops C at event three, the first point where C diverges from A. Read `C pending False` as an answer for the organizer. A matching receipt settles M7. Read `admit False` as the decision for the release team. That receipt cannot supply prior consent. A second write leaves two effects to investigate. This one-operation checker assumes a complete ordered trace and one authoritative lookup. A missing event cannot establish permission.

`dotnet run -c Release --no-build -- order`

![Literal matching accepts A. Final observations accept ABC. The ordering rule accepts AB. C stays frozen after reconciliation. The repeated write is counted twice.](runs/order.png)

[Direct run as text](runs/order.txt)

```text
Literal A | end ABC
Order AB | C freezes at write
C pending False | admit False
Repeat writes 2 | M8 leaves M7 open
```

<details>
<summary>Claude Code · Opus 5.6 · order · command and result</summary>

![Claude Code · Opus 5.6. Literal matching accepts A. Final observations accept ABC. The ordering rule accepts AB. C stays frozen after reconciliation. The repeated write is counted twice.](runs/order-claude.png)

[Read this capture as text](runs/order-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- order
Literal A | end ABC
Order AB | C freezes at write
C pending False | admit False
Repeat writes 2 | M8 leaves M7 open
Exit 0
20/order PASS Order AB | C freezes at write
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · order · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Literal matching accepts A. Final observations accept ABC. The ordering rule accepts AB. C stays frozen after reconciliation. The repeated write is counted twice.](runs/order-codex.png)

[Read this capture as text](runs/order-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- order
Literal A | end ABC
Order AB | C freezes at write
C pending False | admit False
Repeat writes 2 | M8 leaves M7 open
Exit 0
20/order PASS Order AB | C freezes at write
```

</details>

## Two changes, the same question count

If twice as many people are asked to clarify, did the provider change?

[Lab.cs](Lab.cs) · One of four requests originally calls for a question. A scripted provider asks on a short but clear request as well. Restoring the provider and replacing one clear input with a vague one also gives two questions. Only the provider change flips a decision on the frozen inputs. Watching those four choices costs four extra proposals and can miss changes on inputs the probes omit.

`dotnet run -c Release --no-build -- mix`

![Questions rise from one to two in both scenarios. Only the scripted provider change flips a fixed probe, from Lookup to Ask.](runs/mix.png)

[Direct run as text](runs/mix.txt)

```text
Asks per 4 | old 1 | provider 2 | mix 2
Probe flips | provider 1 | mix 0
Brief | Lookup to Ask
```

<details>
<summary>Claude Code · Opus 5.6 · mix · command and result</summary>

![Claude Code · Opus 5.6. Questions rise from one to two in both scenarios. Only the scripted provider change flips a fixed probe, from Lookup to Ask.](runs/mix-claude.png)

[Read this capture as text](runs/mix-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- mix
Asks per 4 | old 1 | provider 2 | mix 2
Probe flips | provider 1 | mix 0
Brief | Lookup to Ask
Exit 0
20/mix PASS Probe flips | provider 1 | mix 0
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · mix · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Questions rise from one to two in both scenarios. Only the scripted provider change flips a fixed probe, from Lookup to Ask.](runs/mix-codex.png)

[Read this capture as text](runs/mix-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- mix
Asks per 4 | old 1 | provider 2 | mix 2
Probe flips | provider 1 | mix 0
Brief | Lookup to Ask
Exit 0
20/mix PASS Probe flips | provider 1 | mix 0
```

</details>

## The cheapest number has a missing action

Can a log with no second opinions on difficult requests justify sending all of them for review?

[Lab.cs](Lab.cs) · The observed choices recover a mean of three units for the old rule and two for always stopping. The proposed rule reviews every hard request. The old rule never did. The one easy stop contributes `2 × 1 / 0.5 = 4` after weighting. All other rows contribute zero. Dividing by four gives one unit per request, less than the first proposal costs. The guard withholds this estimate.

Use the separate scripted trial with writes disabled. Stopping costs 8 ÷ 2 = 4 units per correct proposal and misses two. Reviewing hard requests costs 20 ÷ 4 = 5 each and gets all four right. The two extra successes cost (20 − 8) ÷ 2 = 6 units apiece. At a ceiling of four and a requirement of four correct, neither qualifies. Raising the ceiling to five admits review. Trace C still blocks writes.

`dotnet run -c Release --no-build -- router`

![An unsupported review policy appears to cost one unit per request. The guard returns unknown. In a write-disabled exercise eight units buy two correct answers and twenty buy four.](runs/router.png)

[Direct run as text](runs/router.txt)

```text
Mean | unchanged 3 | stop 2
Review hard | observed 1 | guard unknown
Shadow total 8 vs 20 | no writes
Correct 2/4 vs 4/4
```

<details>
<summary>Claude Code · Opus 5.6 · router · command and result</summary>

![Claude Code · Opus 5.6. An unsupported review policy appears to cost one unit per request. The guard returns unknown. In a write-disabled exercise eight units buy two correct answers and twenty buy four.](runs/router-claude.png)

[Read this capture as text](runs/router-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- router
Mean | unchanged 3 | stop 2
Review hard | observed 1 | guard unknown
Shadow total 8 vs 20 | no writes
Correct 2/4 vs 4/4
Exit 0
20/router PASS Review hard | observed 1 | guard unknown
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · router · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. An unsupported review policy appears to cost one unit per request. The guard returns unknown. In a write-disabled exercise eight units buy two correct answers and twenty buy four.](runs/router-codex.png)

[Read this capture as text](runs/router-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- router
Mean | unchanged 3 | stop 2
Review hard | observed 1 | guard unknown
Shadow total 8 vs 20 | no writes
Correct 2/4 vs 4/4
Exit 0
20/router PASS Review hard | observed 1 | guard unknown
```

</details>

## The last release gate

Try the [eight-event challenge](Final.txt) before you open the [counter](Finish.cs) or the results. Write down three counts in the order asked. If you share the lead, only a correct triple wins the tie-break against an incorrect one. Any remaining tie stands.

<details>
<summary>Compare the last two predictions with the answer key</summary>

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| 5040 192 70 | 5040 192 70 | 5040 192 70 |

Both got all three counts right. The two clients finish in a draw. The release question carries no extra point. Compare your own triple separately using the [rules](../../Contest.md).

</details>

<details>
<summary>Work through the three counts and check the direct run</summary>

Read the first event in the history BACDEFGH. Birch was written before approval, although both bookings end in the requested rooms. ABCDEFGH leaves the same rooms and passes the ordering checks. The eight distinct events have 40,320 possible orders. Requiring B before C, E before F and G before H fixes three disjoint pairs. Swap the letters within any pair and the other two tests keep their answers. Each group of eight orderings has one survivor, so 40,320 ÷ 8 = 5,040. The program assigns each event a position once per permutation and keeps only positions satisfying all the stated inequalities.

### Cross-check the counter without executing it

Both approvals, both writes and the snapshot must come before H. Count by the position of H.

| Position of H | Calculation | Legal histories |
| --- | --- | --- |
| Sixth | 2 × (6 + 2) prefixes × 2 receipt orders | 32 |
| Seventh | 2 × (6 × 4 + 3 × 3 + 1 × 2) | 70 |
| Eighth | 12 × 5 + 6 × 4 + 2 × 3 | 90 |

For sixth place, start with A. D next leaves three events in any order. B next forces D third and leaves two choices. Starting with D gives the same eight prefixes.

For seventh place, suppose C precedes H. Interleave ABC and DE, keeping both chains in order. The second approval falls in position two, three or four in six, three and one of the ten interleavings respectively. Insert G after that approval in four, three or two possible gaps. Exchange C and F by exchanging the meetings. This doubles 35 to 70.

For eighth place the chains are ABC and DEF. Among twenty interleavings, twelve start with different approvals, six reach the second approval at position three and two at position four. Count slots for G the same way.

The rows total 32 + 70 + 90 = 192 legal histories. If you wrote 102, you counted **at least one** late receipt. Remove the 32 histories with both receipts after H to leave 70 with **exactly one**. These counts describe possible orders. Estimating how often a scheduler produces them would require evidence about their frequencies.

![Both clients check order, probes, routing and all three history counts.](runs/paired-lab.png)

[Read the lab checks](runs/paired-lab.txt)

## Two correct bookings and an illegal history

How many histories survive each test, and how many legal ones have a single late receipt?

[Finish.cs](Finish.cs) · Among 40,320 orders the three disjoint required pairs leave 5,040. The approval and freeze checks keep 192, rejecting 4,848 apparently successful bookings. Of the 192, exactly 70 have one late receipt. The calculation assumes complete, strictly ordered events. A late receipt by itself cannot establish a late write.

`dotnet run -c Release --no-build -- finish`

![The C# counter admits 5,040 histories by bookings, 192 by order and 70 legal histories with exactly one late receipt.](runs/finish.png)

[Direct run as text](runs/finish.txt)

```text
Final bookings alone | accepted 5040
Also check order | accepted 192
Exactly one late receipt among legal histories | 70
```

</details>

<details>
<summary>Claude Code · Opus 5.6 · finish · command and result</summary>

![Claude Code · Opus 5.6. The C# counter admits 5,040 histories by bookings, 192 by order and 70 legal histories with exactly one late receipt.](runs/finish-claude.png)

[Read this capture as text](runs/finish-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- finish
Final bookings alone | accepted 5040
Also check order | accepted 192
Exactly one late receipt among legal histories | 70
Exit 0
20/finish PASS Bookings 5040 | order 192 | one late 70
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · finish · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The C# counter admits 5,040 histories by bookings, 192 by order and 70 legal histories with exactly one late receipt.](runs/finish-codex.png)

[Read this capture as text](runs/finish-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 20 -Full
[chapters/20-ReviewDesk] dotnet run -c Release --no-build -- finish
Final bookings alone | accepted 5040
Also check order | accepted 192
Exactly one late receipt among legal histories | 70
Exit 0
20/finish PASS Bookings 5040 | order 192 | one late 70
```

</details>

[Worked exercise](Solution.md) · [Chapter index](../../Comparisons.md)

[Check the final scorecard](../../Contest.md#read-the-verdict) · [Back to the project](README.md)
