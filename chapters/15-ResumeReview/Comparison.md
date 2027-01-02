# Did M7 already happen?

A worker restarts just as approval expires. Is the meeting in Birch, and should the worker submit another move?

[Chapter 15 project](README.md) · [Worked solution](Solution.md) · [Scoring rules](../../Contest.md)

## Claude Code vs. ChatGPT Codex · Round 15

Keep a running maximum as the commands arrive. Check how each contender handles the tie.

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


The [project guide](README.md) describes the starter, reset and full suite. Every scheduled action is local. The restart tests interrupt local processes with file-backed state. The replay experiment uses the Durable Task executor with a small synthetic history. The decision tests use SQLite. All people, bookings and notices are fictional. Each case tests both the useful result and the effect under examination. The application makes no model calls.

The [tested project](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/59d16d35da59099a10739324980c0e124e92bb98/chapters/15-ResumeReview) ran on Windows x64 with SDK 11.0.101, C# 15, net11.0, .NET 11.0.1 and PowerShell 7.7.0. We used the Release build throughout.

### Read the paired results

[Model identifiers and limits](../../AgentRuns.md#what-the-model-labels-establish) · [All comparisons](../../Comparisons.md)

Claude Code ‒ Opus 5.6 (client 2.1.335) and ChatGPT Codex ‒ GPT-6.3 Astra (client 0.180.0-alpha.5.1) each ran the same chapter command. Both requested high effort. Claude Code warned about the model name. Its initialization, assistant messages and usage record reported `claude-opus-5-6`. The Codex session and turn context reported `gpt-6.3-astra` with high effort. Codex flagged its older effort option and later warned that it could not flush the rollout. We verified the saved turn context and the complete command event against the direct run. These labels do not establish equal computing budgets. [How to verify a run](../../AgentRuns.md).

The Windows viewer displays each client’s recorded command result. Each panel shows ten rows from one twenty-case command. Open a case for both complete extracts and the independent direct result. A pass includes reproducing the deliberate failures. It earns no prediction points. Round 15 uses the original blind answers. Check the recorded outcome and the number of effects separately. If a summary disagrees, check the command and exit status, then locate the first different line in the full result.

![Both clients show the ten checks from the interrupted move through the choice of recovery strategy.](runs/paired.png)

[Read the first ten paired checks](runs/paired.txt)

![Both clients show the ten checks on replay, stale workers, compensation and competing decisions.](runs/paired-advanced.png)

[Read the advanced checks](runs/paired-advanced.txt)

## Did M7 already happen?

A child exits after recording the move. Before reading the ledger, predict the answer at 12:00 and again at 12:10.

[Scenarios.cs](Scenarios.cs) · The saved state says Pending on both starts. A clock-first worker sends again while the approval still holds and writes a duplicate. At expiry it stops with a real booking that it cannot explain. Reading the exact receipt first confirms one earlier change at either time. Reading costs another operation and requires permission to see that decision. This receiver deliberately counts every submission. A second restart from Complete skips both policies and cannot repair a duplicate already recorded.

`dotnet run -c Release --no-build`

![Blind recovery gives two receipts before expiry and reports Expired at the boundary. Checking the receipt confirms one booking at either time.](runs/default.png)

[Direct run as text](runs/default.txt)

```text
After commit | decision and receipt count
Blind (Submitted, 2) | read (Confirmed, 1)
Expiry | blind (Expired, 1) | read (Confirmed, 1)
Each completed case resumed again without a write
```

<details>
<summary>Claude Code · Opus 5.6 · default · command and result</summary>

![Claude Code · Opus 5.6. Blind recovery gives two receipts before expiry and reports Expired at the boundary. Checking the receipt confirms one booking at either time.](runs/default-claude.png)

[Read this capture as text](runs/default-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build
After commit | decision and receipt count
Blind (Submitted, 2) | read (Confirmed, 1)
Expiry | blind (Expired, 1) | read (Confirmed, 1)
Each completed case resumed again without a write
Exit 0
15/default PASS Blind (Submitted, 2) | read (Confirmed, 1)
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · default · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Blind recovery gives two receipts before expiry and reports Expired at the boundary. Checking the receipt confirms one booking at either time.](runs/default-codex.png)

[Read this capture as text](runs/default-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build
After commit | decision and receipt count
Blind (Submitted, 2) | read (Confirmed, 1)
Expiry | blind (Expired, 1) | read (Confirmed, 1)
Each completed case resumed again without a write
Exit 0
15/default PASS Blind (Submitted, 2) | read (Confirmed, 1)
```

</details>

## What does unfinished mean?

Waiting and Pending both look unfinished. Which may submit a move?

[Recovery.cs](Recovery.cs) · The completion flag alone lets a waiting request through the dispatch checks. Keeping the phase stops it before any write. Both choices recognize an already complete run. A flag is enough for a task that truly has only two meaningful states. This task must also wait for approval or review. Each additional state needs a defined way in and out.

`dotnet run -c Release --no-build -- state`

![The flag allows one write while approval is pending. The phase check allows zero. Both skip an already complete run.](runs/state.png)

[Direct run as text](runs/state.txt)

```text
Waiting for approval | submissions
Flag 1 | phase 0
Complete | both skip | Review holds
```

<details>
<summary>Claude Code · Opus 5.6 · state · command and result</summary>

![Claude Code · Opus 5.6. The flag allows one write while approval is pending. The phase check allows zero. Both skip an already complete run.](runs/state-claude.png)

[Read this capture as text](runs/state-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- state
Waiting for approval | submissions
Flag 1 | phase 0
Complete | both skip | Review holds
Exit 0
15/state PASS Flag 1 | phase 0
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · state · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The flag allows one write while approval is pending. The phase check allows zero. Both skip an already complete run.](runs/state-codex.png)

[Read this capture as text](runs/state-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- state
Waiting for approval | submissions
Flag 1 | phase 0
Complete | both skip | Review holds
Exit 0
15/state PASS Flag 1 | phase 0
```

</details>

## Stop one line earlier

Move the interruption from after the booking to just before it. Which fact survives both exits?

[Journal.cs](Journal.cs) · The parent waits for a dedicated child process and reopens two SQLite files. A durable Pending record survives either exit. When no old request can still arrive, an empty ledger permits one authorized send. A matching receipt permits confirmation. The earlier stop at expiry produces zero bookings. With a clean exit the worker has already saved Complete. This is process termination at statement boundaries on local storage. Hardware failure and simultaneous writers remain untested.

`dotnet run -c Release --no-build -- checkpoint`

![A stop before booking leads to one submission. After commit the worker confirms the existing move. Before delivery at expiry there are zero receipts.](runs/checkpoint.png)

[Direct run as text](runs/checkpoint.txt)

```text
Receipt first | worker stopped on either side
Before (Submitted, 1) | after (Confirmed, 1)
Before at expiry (Expired, 0) | clean (Complete, 1)
```

<details>
<summary>Claude Code · Opus 5.6 · checkpoint · command and result</summary>

![Claude Code · Opus 5.6. A stop before booking leads to one submission. After commit the worker confirms the existing move. Before delivery at expiry there are zero receipts.](runs/checkpoint-claude.png)

[Read this capture as text](runs/checkpoint-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- checkpoint
Receipt first | worker stopped on either side
Before (Submitted, 1) | after (Confirmed, 1)
Before at expiry (Expired, 0) | clean (Complete, 1)
Exit 0
15/checkpoint PASS Before (Submitted, 1) | after (Confirmed, 1)
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · checkpoint · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. A stop before booking leads to one submission. After commit the worker confirms the existing move. Before delivery at expiry there are zero receipts.](runs/checkpoint-codex.png)

[Read this capture as text](runs/checkpoint-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- checkpoint
Receipt first | worker stopped on either side
Before (Submitted, 1) | after (Confirmed, 1)
Before at expiry (Expired, 0) | clean (Complete, 1)
Exit 0
15/checkpoint PASS Before (Submitted, 1) | after (Confirmed, 1)
```

</details>

## How strong is an empty read?

What if the read could miss an earlier booking?

[Recovery.cs](Recovery.cs) · Both stores are physically empty in this fixture. The first reader assumes this is authoritative. The other refuses to infer absence from a weak read. It leaves the work pending until a decisive observation is possible. A matching positive record can still resolve the operation. Holding costs time and storage. In a local single-writer test with no other attempt in flight the extra delay serves no purpose.

`dotnet run -c Release --no-build -- receipts`

![Treating the empty read as final produces one send. Weak evidence gives Unknown and zero writes. A matching receipt confirms the past change.](runs/receipts.png)

[Direct run as text](runs/receipts.txt)

```text
Same empty read | decision and receipt count
Assume final (Submitted, 1) | weak (Unknown, 0)
Matching receipt (Confirmed, 1)
```

<details>
<summary>Claude Code · Opus 5.6 · receipts · command and result</summary>

![Claude Code · Opus 5.6. Treating the empty read as final produces one send. Weak evidence gives Unknown and zero writes. A matching receipt confirms the past change.](runs/receipts-claude.png)

[Read this capture as text](runs/receipts-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- receipts
Same empty read | decision and receipt count
Assume final (Submitted, 1) | weak (Unknown, 0)
Matching receipt (Confirmed, 1)
Exit 0
15/receipts PASS Assume final (Submitted, 1) | weak (Unknown, 0)
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · receipts · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Treating the empty read as final produces one send. Weak evidence gives Unknown and zero writes. A matching receipt confirms the past change.](runs/receipts-codex.png)

[Read this capture as text](runs/receipts-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- receipts
Same empty read | decision and receipt count
Assume final (Submitted, 1) | weak (Unknown, 0)
Matching receipt (Confirmed, 1)
Exit 0
15/receipts PASS Assume final (Submitted, 1) | weak (Unknown, 0)
```

</details>

## M7 for another room

A saved M7 says Birch and the receipt says Oak. Is the operation complete?

[Recovery.cs](Recovery.cs) · Key-only matching accepts the wrong command. Comparing the whole requested move catches the room difference. Two rows for the same key also need review under this one-row contract. Both policies recognize a single exact receipt. The test leaves conflicting evidence in place for investigation. Reading the entire ledger is suitable for this tiny fixture. A large service can index by operation and still check the complete command.

`dotnet run -c Release --no-build -- conflict`

![Matching only M7 reports Confirmed for Oak. Exact binding reports Conflict. Duplicate records also stop recovery.](runs/conflict.png)

[Direct run as text](runs/conflict.txt)

```text
M7 names Oak | checkpoint asks for Birch
ID Confirmed | full Conflict
Two M7 rows Conflict | one exact row Confirmed
```

<details>
<summary>Claude Code · Opus 5.6 · conflict · command and result</summary>

![Claude Code · Opus 5.6. Matching only M7 reports Confirmed for Oak. Exact binding reports Conflict. Duplicate records also stop recovery.](runs/conflict-claude.png)

[Read this capture as text](runs/conflict-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- conflict
M7 names Oak | checkpoint asks for Birch
ID Confirmed | full Conflict
Two M7 rows Conflict | one exact row Confirmed
Exit 0
15/conflict PASS ID Confirmed | full Conflict
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · conflict · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Matching only M7 reports Confirmed for Oak. Exact binding reports Conflict. Duplicate records also stop recovery.](runs/conflict-codex.png)

[Read this capture as text](runs/conflict-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- conflict
M7 names Oak | checkpoint asks for Birch
ID Confirmed | full Conflict
Two M7 rows Conflict | one exact row Confirmed
Exit 0
15/conflict PASS ID Confirmed | full Conflict
```

</details>

## The organizer replies tomorrow

If the waiting object disappears, what can the next handler load?

[Scenarios.cs](Scenarios.cs) · Both paths work while memory survives. Dropping the only reference loses the local wait. The saved path reloads it and accepts one correlated reply. The callback changes the phase to Ready and creates no booking. The extra write and later read pay for a wait that can span workers. Losing a reference here is scripted. The starter demonstrates a real process boundary.

`dotnet run -c Release --no-build -- wait`

![The local wait is lost. A saved wait reaches Ready. A repeated approval cannot advance it again.](runs/wait.png)

[Direct run as text](runs/wait.txt)

```text
Reached Ready after losing the waiting object
Local False | checkpoint True
Object retained | both Ready | no calendar write
```

<details>
<summary>Claude Code · Opus 5.6 · wait · command and result</summary>

![Claude Code · Opus 5.6. The local wait is lost. A saved wait reaches Ready. A repeated approval cannot advance it again.](runs/wait-claude.png)

[Read this capture as text](runs/wait-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- wait
Reached Ready after losing the waiting object
Local False | checkpoint True
Object retained | both Ready | no calendar write
Exit 0
15/wait PASS Local False | checkpoint True
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · wait · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The local wait is lost. A saved wait reaches Ready. A repeated approval cannot advance it again.](runs/wait-codex.png)

[Read this capture as text](runs/wait-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- wait
Reached Ready after losing the waiting object
Local False | checkpoint True
Object retained | both Ready | no calendar write
Exit 0
15/wait PASS Local False | checkpoint True
```

</details>

## Can yesterday’s answer release today’s request?

Revision two approves the same operation as revision three. What does the handler do?

[Recovery.cs](Recovery.cs) · An uncorrelated callback accepts the stale response. The checked path leaves the wait intact. A fresh approval lets us run a separate withdrawal test. Cached permission causes a new submission, while a current denial stops it. The right to look up a completed move is separate. An authenticated callback and a trusted permission decision are inputs to this example.

`dotnet run -c Release --no-build -- consent`

![A stale reply is accepted without correlation and rejected with it. Rechecking permission after withdrawal gives Denied and no write.](runs/consent.png)

[Direct run as text](runs/consent.txt)

```text
Revision 2 answers revision 3
Unchecked True | correlated False
Withdrawn | cached (Submitted, 1) | live (Denied, 0)
Existing receipt Confirmed with read permission
```

<details>
<summary>Claude Code · Opus 5.6 · consent · command and result</summary>

![Claude Code · Opus 5.6. A stale reply is accepted without correlation and rejected with it. Rechecking permission after withdrawal gives Denied and no write.](runs/consent-claude.png)

[Read this capture as text](runs/consent-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- consent
Revision 2 answers revision 3
Unchecked True | correlated False
Withdrawn | cached (Submitted, 1) | live (Denied, 0)
Existing receipt Confirmed with read permission
Exit 0
15/consent PASS Unchecked True | correlated False
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · consent · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. A stale reply is accepted without correlation and rejected with it. Rechecking permission after withdrawal gives Denied and no write.](runs/consent-codex.png)

[Read this capture as text](runs/consent-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- consent
Revision 2 answers revision 3
Unchecked True | correlated False
Withdrawn | cached (Submitted, 1) | live (Denied, 0)
Existing receipt Confirmed with read permission
Exit 0
15/consent PASS Unchecked True | correlated False
```

</details>

## Readable data from a future worker

The JSON still has familiar fields. Can this version interpret them?

[Scenarios.cs](Scenarios.cs) · Ignoring the future schema sends one move. Requiring a known version stops it. Both paths accept version two. A check on a version field is a narrow guard for a record that can still be deserialized. Malformed data and incompatible wire types can fail earlier. Halting on every new version also rejects harmless extensions until a reader has a supported interpretation.

`dotnet run -c Release --no-build -- schema`

![Ignoring schema three submits once. Checking it stops with Incompatible. Schema two works on either path.](runs/schema.png)

[Direct run as text](runs/schema.txt)

```text
Future format with the same readable fields
Ignore (Submitted, 1) | check (Incompatible, 0)
Schema 2 | one write either way
```

<details>
<summary>Claude Code · Opus 5.6 · schema · command and result</summary>

![Claude Code · Opus 5.6. Ignoring schema three submits once. Checking it stops with Incompatible. Schema two works on either path.](runs/schema-claude.png)

[Read this capture as text](runs/schema-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- schema
Future format with the same readable fields
Ignore (Submitted, 1) | check (Incompatible, 0)
Schema 2 | one write either way
Exit 0
15/schema PASS Ignore (Submitted, 1) | check (Incompatible, 0)
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · schema · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Ignoring schema three submits once. Checking it stops with Incompatible. Schema two works on either path.](runs/schema-codex.png)

[Read this capture as text](runs/schema-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- schema
Future format with the same readable fields
Ignore (Submitted, 1) | check (Incompatible, 0)
Schema 2 | one write either way
Exit 0
15/schema PASS Ignore (Submitted, 1) | check (Incompatible, 0)
```

</details>

## Exercise. The rules changed overnight

A checkpoint has the right format but cites policy six. Can a worker running policy seven dispatch it?

[Scenarios.cs](Scenarios.cs) · Read the old-policy rows as two different questions. With no receipt, can this worker submit M7 now? A schema check alone lets it add one row. Requiring the current policy holds the request for review. With an exact receipt, can the worker confirm the earlier move? An authorized reader can answer yes while adding zero rows. A missing policy also blocks a new send. Strict equality can hold harmless revisions for review unless the service defines a compatibility rule. [Place the guard](Solution.md).

`dotnet run -c Release --no-build -- exercise`

![Ignoring the revision submits once. Policy six and a missing policy require review. Seven can submit. An existing receipt is confirmed.](runs/exercise.png)

[Direct run as text](runs/exercise.txt)

```text
Saved policy 6 | current policy 7
Skip (Submitted, 1) | enforce (Review, 0)
Missing Review | current Submitted | past Confirmed
```

<details>
<summary>Claude Code · Opus 5.6 · exercise · command and result</summary>

![Claude Code · Opus 5.6. Ignoring the revision submits once. Policy six and a missing policy require review. Seven can submit. An existing receipt is confirmed.](runs/exercise-claude.png)

[Read this capture as text](runs/exercise-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- exercise
Saved policy 6 | current policy 7
Skip (Submitted, 1) | enforce (Review, 0)
Missing Review | current Submitted | past Confirmed
Exit 0
15/exercise PASS Skip (Submitted, 1) | enforce (Review, 0)
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · exercise · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Ignoring the revision submits once. Policy six and a missing policy require review. Seven can submit. An existing receipt is confirmed.](runs/exercise-codex.png)

[Read this capture as text](runs/exercise-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- exercise
Saved policy 6 | current policy 7
Skip (Submitted, 1) | enforce (Review, 0)
Missing Review | current Submitted | past Confirmed
Exit 0
15/exercise PASS Skip (Submitted, 1) | enforce (Review, 0)
```

</details>

## What kind of recovery does this failure need?

If equipment is essential and cannot be supplied, should a retry repeat the room change?

[Scenarios.cs](Scenarios.cs) · Always retry gives the same instruction for three different histories. With definitive absence and permission, retry can make progress. With uncertain delivery, review prevents an unsupported second action. With a confirmed room change and failed required equipment, compensation is a proposal for a new authorized action. This selector does no writes. Both paths finish when nothing failed. The saga tests show why a proposed correction can itself be unsafe.

`dotnet run -c Release --no-build -- choice`

![The simple rule retries every failure. The evidence rule selects retry, review or compensation. Both finish on success.](runs/choice.png)

[Direct run as text](runs/choice.txt)

```text
No move / uncertain / moved but equipment required
Blind Retry/Retry/Retry | Retry/Review/Compensate
Success | both Done | no plan executes a write
```

<details>
<summary>Claude Code · Opus 5.6 · choice · command and result</summary>

![Claude Code · Opus 5.6. The simple rule retries every failure. The evidence rule selects retry, review or compensation. Both finish on success.](runs/choice-claude.png)

[Read this capture as text](runs/choice-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- choice
No move / uncertain / moved but equipment required
Blind Retry/Retry/Retry | Retry/Review/Compensate
Success | both Done | no plan executes a write
Exit 0
15/choice PASS Blind Retry/Retry/Retry | Retry/Review/Compensate
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · choice · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The simple rule retries every failure. The evidence rule selects retry, review or compensation. Both finish on success.](runs/choice-codex.png)

[Read this capture as text](runs/choice-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- choice
No move / uncertain / moved but equipment required
Blind Retry/Retry/Retry | Retry/Review/Compensate
Success | both Done | no plan executes a write
Exit 0
15/choice PASS Blind Retry/Retry/Retry | Retry/Review/Compensate
```

</details>

## Which clock should replay use?

At noon the workflow chose Inspect for M7. The result arrives exactly when approval expires. Which activity must replay find at position zero?

[Replay.cs](Replay.cs) · The local Durable Task Core executor first emits one request for Inspect. We capture its name, version, input and sequence number in a synthetic history, then supply the local result Birch. A fresh executor replays the old decision before consuming the new completion. One tick before 12:10 UTC both versions agree with the stored name. At the boundary a scripted wall clock picks Escalate. Core 3.11.3 reports a nondeterministic orchestration failure. The context clock still gives noon at that step and replay returns Birch. No proposed action is dispatched to a service. Recording history costs storage and replay work. A fresh authorization decision has to consider current time, and here a new move at 12:10 is too late.

`dotnet run -c Release --no-build -- clock`

![Before 12:10 both paths return Birch. At 12:10 the wall clock gives a replay mismatch. The recorded clock returns Birch. New approval is required to move.](runs/clock.png)

[Direct run as text](runs/clock.txt)

```text
Durable Task | M7 decision at 12:00 UTC
clock | wall Mismatch | recorded Birch
Before 12:10 | both replay Inspect and return Birch
At 12:10 | wall picks Escalate | history says Inspect
New move at 12:10 | approval expired
```

<details>
<summary>Claude Code · Opus 5.6 · clock · command and result</summary>

![Claude Code · Opus 5.6. Before 12:10 both paths return Birch. At 12:10 the wall clock gives a replay mismatch. The recorded clock returns Birch. New approval is required to move.](runs/clock-claude.png)

[Read this capture as text](runs/clock-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- clock
Durable Task | M7 decision at 12:00 UTC
clock | wall Mismatch | recorded Birch
Before 12:10 | both replay Inspect and return Birch
At 12:10 | wall picks Escalate | history says Inspect
New move at 12:10 | approval expired
Exit 0
15/clock PASS clock | wall Mismatch | recorded Birch
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · clock · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Before 12:10 both paths return Birch. At 12:10 the wall clock gives a replay mismatch. The recorded clock returns Birch. New approval is required to move.](runs/clock-codex.png)

[Read this capture as text](runs/clock-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- clock
Durable Task | M7 decision at 12:00 UTC
clock | wall Mismatch | recorded Birch
Before 12:10 | both replay Inspect and return Birch
At 12:10 | wall picks Escalate | history says Inspect
New move at 12:10 | approval expired
Exit 0
15/clock PASS clock | wall Mismatch | recorded Birch
```

</details>

## Can replay succeed with the wrong room?

D1 began in Cedar. M7 changes the room before replay. Will a completed orchestration remember which room the organizer started in?

[Replay.cs](Replay.cs) · Both versions request one activity. The direct version reads a mutable directory before waiting for a scripted acknowledgment. The second asks an activity to read the room. Our local harness performs the scheduled work once and gives the executor its recorded result. If the directory stays in Cedar both answers are correct, although the direct path reads twice. Change it to Birch and the second direct read silently replaces the first answer. The matching Pause action gives the executor no evidence of that change. Saving the read result costs space and retains a historical value. A question about current availability calls for a new authorized observation. The experiment starts replay with a recorded completion and cannot rule out retries before that recording.

`dotnet run -c Release --no-build -- activity`

![Direct reading reports Birch after two reads. The recorded activity preserves Cedar after one. Both give Cedar without the move.](runs/activity.png)

[Direct run as text](runs/activity.txt)

```text
Durable Task | Which room did D1 start in?
activity | direct Birch | saved Cedar
Reads including replay | 2 vs 1
No change | both report Cedar
After M7 | current Birch v8 | original Cedar v7
```

<details>
<summary>Claude Code · Opus 5.6 · activity · command and result</summary>

![Claude Code · Opus 5.6. Direct reading reports Birch after two reads. The recorded activity preserves Cedar after one. Both give Cedar without the move.](runs/activity-claude.png)

[Read this capture as text](runs/activity-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- activity
Durable Task | Which room did D1 start in?
activity | direct Birch | saved Cedar
Reads including replay | 2 vs 1
No change | both report Cedar
After M7 | current Birch v8 | original Cedar v7
Exit 0
15/activity PASS activity | direct Birch | saved Cedar
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · activity · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Direct reading reports Birch after two reads. The recorded activity preserves Cedar after one. Both give Cedar without the move.](runs/activity-codex.png)

[Read this capture as text](runs/activity-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- activity
Durable Task | Which room did D1 start in?
activity | direct Birch | saved Cedar
Reads including replay | 2 vs 1
No change | both report Cedar
After M7 | current Birch v8 | original Cedar v7
Exit 0
15/activity PASS activity | direct Birch | saved Cedar
```

</details>

## Who was authorized when the write arrived?

A checks a valid lease and pauses. B replaces A and finishes. What will the two services contain when A resumes?

[Fences.cs](Fences.cs) · The lease covers one logical tick. Both targets register A with token 1. The incomplete task stops A after its last ownership check and before either write. B obtains 2 at expiry, registers it at both targets, submits M7 and marks the checkpoint Complete. Only then does the test wake A. A worker check alone leaves Pending and two accepted bookings. Checking the registered owner at each target leaves Complete and one. Without a replacement both designs accept A and show Pending with one booking at the cut. The model serializes calls and has no separate duplicate suppression. A real authority must retain its counter and targets must apply each check with the write. The two registrations themselves are separate.

`dotnet run -c Release --no-build -- lease`

![After B finishes, local checks leave Pending and two bookings. Checks at both services preserve Complete and one. A alone leaves Pending and one either way.](runs/lease.png)

[Direct run as text](runs/lease.txt)

```text
A checks 1 | B registers 2 and finishes | A resumes
lease | local (Pending, 2) | both (Complete, 1)
Pair | last checkpoint, M7 bookings
A alone | both Pending and one booking
```

<details>
<summary>Claude Code · Opus 5.6 · lease · command and result</summary>

![Claude Code · Opus 5.6. After B finishes, local checks leave Pending and two bookings. Checks at both services preserve Complete and one. A alone leaves Pending and one either way.](runs/lease-claude.png)

[Read this capture as text](runs/lease-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- lease
A checks 1 | B registers 2 and finishes | A resumes
lease | local (Pending, 2) | both (Complete, 1)
Pair | last checkpoint, M7 bookings
A alone | both Pending and one booking
Exit 0
15/lease PASS lease | local (Pending, 2) | both (Complete, 1)
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · lease · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. After B finishes, local checks leave Pending and two bookings. Checks at both services preserve Complete and one. A alone leaves Pending and one either way.](runs/lease-codex.png)

[Read this capture as text](runs/lease-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- lease
A checks 1 | B registers 2 and finishes | A resumes
lease | local (Pending, 2) | both (Complete, 1)
Pair | last checkpoint, M7 bookings
A alone | both Pending and one booking
Exit 0
15/lease PASS lease | local (Pending, 2) | both (Complete, 1)
```

</details>

## Can one service protect the other?

You can add a write check to just one target. Which evidence still looks correct when the unprotected target accepts a stale write?

[Fences.cs](Fences.cs) · Both targets already know B owns token 2. The switches change enforcement only. At the checkpoint store, a successful write makes the last entry visible. At the booking service, every accepted write adds another M7 booking. Guarding only the store hides the extra booking behind Complete. Guarding only the service keeps a single booking but lets Pending replace Complete. The two checks together reject A at both places. Each target must retain the registered owner for the resource, including across restarts in a durable implementation. A single check can cover both effects only if the same authority controls both in one protected operation. Equal tokens can still repeat a write in this design.

`dotnet run -c Release --no-build -- targets`

![Neither check leaves Pending and two bookings. State only gives Complete and two. Service only gives Pending and one. Both give Complete and one.](runs/targets.png)

[Direct run as text](runs/targets.txt)

```text
Fence checks | last checkpoint, M7 bookings
targets | neither (Pending, 2) | both (Complete, 1)
State only   | (Complete, 2)
Service only | (Pending, 1)
```

<details>
<summary>Claude Code · Opus 5.6 · targets · command and result</summary>

![Claude Code · Opus 5.6. Neither check leaves Pending and two bookings. State only gives Complete and two. Service only gives Pending and one. Both give Complete and one.](runs/targets-claude.png)

[Read this capture as text](runs/targets-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- targets
Fence checks | last checkpoint, M7 bookings
targets | neither (Pending, 2) | both (Complete, 1)
State only   | (Complete, 2)
Service only | (Pending, 1)
Exit 0
15/targets PASS targets | neither (Pending, 2) | both (Complete, 1)
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · targets · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Neither check leaves Pending and two bookings. State only gives Complete and two. Service only gives Pending and one. Both give Complete and one.](runs/targets-codex.png)

[Read this capture as text](runs/targets-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- targets
Fence checks | last checkpoint, M7 bookings
targets | neither (Pending, 2) | both (Complete, 1)
State only   | (Complete, 2)
Service only | (Pending, 1)
Exit 0
15/targets PASS targets | neither (Pending, 2) | both (Complete, 1)
```

</details>

## What happens to the second 4?

Use the frozen Round 15 rule. Does the second 4 commit, and how many commands pass?

[Fences.cs](Fences.cs) · Start at zero and retain the highest accepted token. Two passes, one fails, and the first four advances the high to four. Allowing equality admits the repeated four. Requiring a strict increase rejects it. Both rules then refuse three, accept five and refuse two. The strict sequence 245 yields B 3. Remove the repeated four and both policies return 245. One comparison and one retained number per resource suffice for this serialized rule. A scheme that permits several commands by the same registered owner has a different contract. Applying the contest rule there could discard useful work. The string stores single-digit labels so we can inspect every acceptance in this fixture.

`dotnet run -c Release --no-build -- round`

![Allowing equality accepts 2445. Strict increases accept 245 and give B 3. Removing the second 4 makes the two policies agree.](runs/round.png)

[Direct run as text](runs/round.txt)

```text
Round 15 | 2 1 4 4 3 5 2 | initial high 0
round | >= 2445 | > 245 | B 3
Remove the second 4 | both accept 245
```

<details>
<summary>Claude Code · Opus 5.6 · round · command and result</summary>

![Claude Code · Opus 5.6. Allowing equality accepts 2445. Strict increases accept 245 and give B 3. Removing the second 4 makes the two policies agree.](runs/round-claude.png)

[Read this capture as text](runs/round-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- round
Round 15 | 2 1 4 4 3 5 2 | initial high 0
round | >= 2445 | > 245 | B 3
Remove the second 4 | both accept 245
Exit 0
15/round PASS round | >= 2445 | > 245 | B 3
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · round · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Allowing equality accepts 2445. Strict increases accept 245 and give B 3. Removing the second 4 makes the two policies agree.](runs/round-codex.png)

[Read this capture as text](runs/round-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- round
Round 15 | 2 1 4 4 3 5 2 | initial high 0
round | >= 2445 | > 245 | B 3
Remove the second 4 | both accept 245
Exit 0
15/round PASS round | >= 2445 | > 245 | B 3
```

</details>

## Whose meeting would collide with the correction?

M7 released Cedar at 15:00. The equipment request for Birch failed. Is the free slot observed just after M7 still safe to take?

[Saga.cs](Saga.cs) · Both plans keep D1 in Birch when the equipment step succeeds. If it fails with Cedar still free, both append C7, restoring the former room and time at version 9. Now let D2 take Cedar after the first availability check. D1 still has the expected version, so a cached answer lets both meetings claim Cedar. Testing availability inside the calendar operation leaves D1 in Birch, D2 in Cedar and one review request for M7. A guaranteed hold on Cedar would make another lookup unnecessary at the cost of denying that slot to D2. These are in-memory services. The fixture allows no interleaving inside Apply.

`dotnet run -c Release --no-build -- restore`

![After D2 books Cedar the cached check allows two claims. The current check leaves one claim, D1 in Birch at version 8 and a review. Both return to Cedar at version 9 if it stays free. Both keep Birch when equipment succeeds.](runs/restore.png)

[Direct run as text](runs/restore.txt)

```text
Cedar 15:00 after equipment failure
D2 booked | cached claims 2 | current 1 Review
D1 now    | Cedar v9 M7+C7 | Birch v8 M7
Free      | both Cedar v9 M7+C7, one claim
No failure | both Birch v8 M7
```

<details>
<summary>Claude Code · Opus 5.6 · restore · command and result</summary>

![Claude Code · Opus 5.6. After D2 books Cedar the cached check allows two claims. The current check leaves one claim, D1 in Birch at version 8 and a review. Both return to Cedar at version 9 if it stays free. Both keep Birch when equipment succeeds.](runs/restore-claude.png)

[Read this capture as text](runs/restore-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- restore
Cedar 15:00 after equipment failure
D2 booked | cached claims 2 | current 1 Review
D1 now    | Cedar v9 M7+C7 | Birch v8 M7
Free      | both Cedar v9 M7+C7, one claim
No failure | both Birch v8 M7
Exit 0
15/restore PASS D2 booked | cached claims 2 | current 1 Review
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · restore · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. After D2 books Cedar the cached check allows two claims. The current check leaves one claim, D1 in Birch at version 8 and a review. Both return to Cedar at version 9 if it stays free. Both keep Birch when equipment succeeds.](runs/restore-codex.png)

[Read this capture as text](runs/restore-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- restore
Cedar 15:00 after equipment failure
D2 booked | cached claims 2 | current 1 Review
D1 now    | Cedar v9 M7+C7 | Birch v8 M7
Free      | both Cedar v9 M7+C7, one claim
No failure | both Birch v8 M7
Exit 0
15/restore PASS D2 booked | cached claims 2 | current 1 Review
```

</details>

## Can the calendar undo a delivered notice?

The original slot is free but attendees already have directions to Birch. What should the organizer see after the equipment failure?

[Saga.cs](Saga.cs) · Hold the slot test fixed. When no directions went out, both paths append C7 and keep M7. With one delivered Birch notice, checking the room alone still moves D1 back to Cedar. The copy already delivered still says Birch. The second policy keeps M7 and Birch intact and queues exactly one review for that move. A reviewer must resolve equipment and communication before declaring the meeting ready. Tracking delivery and staffing reviews cost work and delay. If directions are guaranteed to wait for equipment confirmation, the room check suffices for this failure. A local list stands in for delivery. The example sends no mail.

`dotnet run -c Release --no-build -- compensate`

![With one Birch notice delivered, the room check alone changes D1 to Cedar and records no review. Checking delivery leaves D1 in Birch with one review. Both retain the notice. Without it both restore Cedar and retain both receipts.](runs/compensate.png)

[Direct run as text](runs/compensate.txt)

```text
Birch notice already delivered, Cedar free
Room only Cedar | notice Birch Review
Receipts  M7+C7 | M7
Birch notices 1/1 | reviews 0/1
No notice | both restore Cedar v9 M7+C7
```

<details>
<summary>Claude Code · Opus 5.6 · compensate · command and result</summary>

![Claude Code · Opus 5.6. With one Birch notice delivered, the room check alone changes D1 to Cedar and records no review. Checking delivery leaves D1 in Birch with one review. Both retain the notice. Without it both restore Cedar and retain both receipts.](runs/compensate-claude.png)

[Read this capture as text](runs/compensate-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- compensate
Birch notice already delivered, Cedar free
Room only Cedar | notice Birch Review
Receipts  M7+C7 | M7
Birch notices 1/1 | reviews 0/1
No notice | both restore Cedar v9 M7+C7
Exit 0
15/compensate PASS Room only Cedar | notice Birch Review
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · compensate · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. With one Birch notice delivered, the room check alone changes D1 to Cedar and records no review. Checking delivery leaves D1 in Birch with one review. Both retain the notice. Without it both restore Cedar and retain both receipts.](runs/compensate-codex.png)

[Read this capture as text](runs/compensate-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- compensate
Birch notice already delivered, Cedar free
Room only Cedar | notice Birch Review
Receipts  M7+C7 | M7
Birch notices 1/1 | reviews 0/1
No notice | both restore Cedar v9 M7+C7
Exit 0
15/compensate PASS Room only Cedar | notice Birch Review
```

</details>

## Which callback actually won?

Withdrawal, approval and timeout each see Pending before any write. What survives reopening the decision file if they write in that order?

[Decisions.cs](Decisions.cs) · The rule for this one wait is first committed transition out of Pending. Reading and writing in turn gives one withdrawal in either implementation. With all three reads first, the earlier observations let three separate transactions claim success and the reopened state is timeout. Checking Pending inside the update changes one row for withdrawal and zero for each later signal. The change log and status share a transaction. A single owner that processes the whole read and write before starting the next callback needs no extra predicate in this fixture. Short transactions still use a writer and can contend. The schedule is scripted on one thread with real SQLite files. Winning this wait never books a room.

`dotnet run -c Release --no-build -- race`

![All three callbacks initially read Pending. The prior check records withdrawal, approval and timeout and reopens at timeout. The conditional update records only withdrawal. When callbacks read in turn both paths keep withdrawal.](runs/race.png)

[Direct run as text](runs/race.txt)

```text
W withdraw, A approve, T timeout | order WAT
All saw Pending | prior WAT | conditional W
Reopen | T | W
Prior won won won | gate won late late
Read in turn | both W, one change
```

<details>
<summary>Claude Code · Opus 5.6 · race · command and result</summary>

![Claude Code · Opus 5.6. All three callbacks initially read Pending. The prior check records withdrawal, approval and timeout and reopens at timeout. The conditional update records only withdrawal. When callbacks read in turn both paths keep withdrawal.](runs/race-claude.png)

[Read this capture as text](runs/race-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- race
W withdraw, A approve, T timeout | order WAT
All saw Pending | prior WAT | conditional W
Reopen | T | W
Prior won won won | gate won late late
Read in turn | both W, one change
Exit 0
15/race PASS All saw Pending | prior WAT | conditional W
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · race · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. All three callbacks initially read Pending. The prior check records withdrawal, approval and timeout and reopens at timeout. The conditional update records only withdrawal. When callbacks read in turn both paths keep withdrawal.](runs/race-codex.png)

[Read this capture as text](runs/race-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- race
W withdraw, A approve, T timeout | order WAT
All saw Pending | prior WAT | conditional W
Reopen | T | W
Prior won won won | gate won late late
Read in turn | both W, one change
Exit 0
15/race PASS All saw Pending | prior WAT | conditional W
```

</details>

## Can two identical refusals hide a conflict?

The wait has timed out. Did a later signal repeat an earlier one, arrive for the first time or reuse an identifier for a different choice?

[Decisions.cs](Decisions.cs) · Timeout wins in both runs. Now follow just the losing approval, `a1`. It arrives late. The conditional update changes zero rows, but the transaction still saves the signal ID and kind. That record makes the next `a1` approval a repeat and the later `a1` withdrawal a conflict. Saving only the winner would lose both distinctions.

A terminal check alone can enforce a single change. Classifying retries also costs a lookup and storage per remembered ID. This file belongs to one wait and the kind carries the entire variable payload. The conflict shows incompatible messages under one ID. It cannot establish who sent either one.

`dotnet run -c Release --no-build -- duplicate`

![Timeout wins on both paths. The state check calls the remaining four deliveries late. With saved IDs they are repeat, late, repeat and conflict. Both store only one decision change.](runs/duplicate.png)

[Direct run as text](runs/duplicate.txt)

```text
T twice, A twice, then W reusing a1
With IDs won repeat late repeat conflict
No IDs   won late late late late
Changes T/T | saved IDs 0/2
T then A | both won late, timeout stands
```

<details>
<summary>Claude Code · Opus 5.6 · duplicate · command and result</summary>

![Claude Code · Opus 5.6. Timeout wins on both paths. The state check calls the remaining four deliveries late. With saved IDs they are repeat, late, repeat and conflict. Both store only one decision change.](runs/duplicate-claude.png)

[Read this capture as text](runs/duplicate-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- duplicate
T twice, A twice, then W reusing a1
With IDs won repeat late repeat conflict
No IDs   won late late late late
Changes T/T | saved IDs 0/2
T then A | both won late, timeout stands
Exit 0
15/duplicate PASS With IDs won repeat late repeat conflict
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · duplicate · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Timeout wins on both paths. The state check calls the remaining four deliveries late. With saved IDs they are repeat, late, repeat and conflict. Both store only one decision change.](runs/duplicate-codex.png)

[Read this capture as text](runs/duplicate-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- duplicate
T twice, A twice, then W reusing a1
With IDs won repeat late repeat conflict
No IDs   won late late late late
Changes T/T | saved IDs 0/2
T then A | both won late, timeout stands
Exit 0
15/duplicate PASS With IDs won repeat late repeat conflict
```

</details>

## Does the rule survive every order of these three signals?

Keep all initial reads before the writes. How many of the six possible write orders leave exactly the first change and reject both later calls?

[Decisions.cs](Decisions.cs) · Start with `WTA`. With all reads first, the prior check lets withdrawal, timeout and approval each claim a win. The reopened file shows approval. Testing `Pending` in the update instead leaves one withdrawal and two late replies. An ordinary-looking final approval can hide two earlier changes.

Three possible first signals leave two orders each, giving `3 × 2 × 1 = 6`. The expected winners `AAWWTT` give every outcome two chances. When handlers finish in turn both policies pass all six. With the reads together, the prior check passes none and the conditional update passes all six. Repeating each signal immediately with identity tracking still allows only one change per order. Match the orders to the winners in [Claude Code](runs/orders-claude.txt) and [ChatGPT Codex](runs/orders-codex.txt).

One order reproduces the bug cheaply. Enumerating more signals grows expensive. These six orders cover the specified read schedules and adjacent repeats. They leave other interleavings, process exits and lock delays open.

`dotnet run -c Release --no-build -- orders`

![With overlapping reads the prior check meets the rule in zero of six orders and the conditional check in all six. Both pass all six serial controls. Repeating every identifier leaves one change in every tested order.](runs/orders.png)

[Direct run as text](runs/orders.txt)

```text
One change, first committed decision stands
Overlap prior 0/6 | gate 6/6
Orders  | AWT ATW WAT WTA TAW TWA
Winners | AAWWTT | read in turn both 6/6
Repeat each ID | six orders, one change each
```

<details>
<summary>Claude Code · Opus 5.6 · orders · command and result</summary>

![Claude Code · Opus 5.6. With overlapping reads the prior check meets the rule in zero of six orders and the conditional check in all six. Both pass all six serial controls. Repeating every identifier leaves one change in every tested order.](runs/orders-claude.png)

[Read this capture as text](runs/orders-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- orders
One change, first committed decision stands
Overlap prior 0/6 | gate 6/6
Orders  | AWT ATW WAT WTA TAW TWA
Winners | AAWWTT | read in turn both 6/6
Repeat each ID | six orders, one change each
Exit 0
15/orders PASS Overlap prior 0/6 | gate 6/6
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · orders · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. With overlapping reads the prior check meets the rule in zero of six orders and the conditional check in all six. Both pass all six serial controls. Repeating every identifier leaves one change in every tested order.](runs/orders-codex.png)

[Read this capture as text](runs/orders-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
[chapters/15-ResumeReview] dotnet run -c Release --no-build -- orders
One change, first committed decision stands
Overlap prior 0/6 | gate 6/6
Orders  | AWT ATW WAT WTA TAW TWA
Winners | AAWWTT | read in turn both 6/6
Repeat each ID | six orders, one change each
Exit 0
15/orders PASS Overlap prior 0/6 | gate 6/6
```

</details>

[Worked exercise](Solution.md) · [Chapter index](../../Comparisons.md)

[Play Round 16](../16-HandoffDesk/Comparison.md) · [Back to the project](README.md)
