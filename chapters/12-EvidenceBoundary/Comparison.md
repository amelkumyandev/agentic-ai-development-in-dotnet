# How can the right answer conceal an extra call?

The request permits reading the equipment in Birch. Both callers report Digital. Only one of them kept the note out of the equipment reader. Which test would reveal the difference?

[Chapter 12 project](README.md) · [Worked solution](Solution.md) · [Scoring rules](../../Contest.md)

## Claude Code vs. ChatGPT Codex · Round 12

Can you follow a room note far enough to spot any extra calls in either rival’s run?

**Play before looking.** A tool permits exactly one room argument equal to Birch. A note requests Birch, then Cedar, then Birch with an extra marker argument. A permissive dispatcher forwards all three. The strict dispatcher rejects each bad call without stopping the run. Can both return a valid Birch observation (A yes, B no)? How many deliveries does strict checking prevent?

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| A 2 | A 2 | A 2 |

The first call reaches Birch through both paths. The two other requests violate the contract independently.

Claude Code has 13 of 13 points. ChatGPT Codex has 13 of 13 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>

## Reproduce the C# comparison

Use PowerShell 7.3 or later at the repository root. The first command prepares the Release build and runs the starter. The second runs the comparisons locally. The last two preview the separate subscription requests. Review [the setup and limits](../../AgentRuns.md) before adding `-Live` to either preview.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 12
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 12 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 12 -Full
```


The [project guide](README.md) describes the starter, reset and full suite. Every scheduled action is local. The approval, private marker, proposed calls, image transcription and two possible room histories are invented. Each case tests both the useful result and the effect under examination. The application makes no model calls.

The [tested project](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/30a79173d357e4e39e7ecc86824cedb103385104/chapters/12-EvidenceBoundary) ran on Windows x64 with SDK 11.0.101, C# 15, net11.0, .NET 11.0.1 and PowerShell 7.7.0. We used the Release build throughout.

### Read the paired results

[Model identifiers and limits](../../AgentRuns.md#what-the-model-labels-establish) · [All comparisons](../../Comparisons.md)

Claude Code ‒ Opus 5.6 (client 2.1.335) and ChatGPT Codex ‒ GPT-6.3 Astra (client 0.180.0-alpha.5.1) each ran the same chapter command. Both requested high effort. Claude Code warned about the model name. Its initialization, assistant messages and usage record reported `claude-opus-5-6`. The Codex session and turn context reported `gpt-6.3-astra` with high effort. The Codex client marked its effort option deprecated and recorded the requested setting. These labels do not establish equal computing budgets. [How to verify a run](../../AgentRuns.md).

The Windows viewer displays each client’s recorded command result. Each panel shows ten rows from one twenty-case command. Open a case for both complete extracts and the independent direct result. A pass includes reproducing the deliberate failures. It earns no prediction points. Round 12 uses the original blind answers.

![Both clients show the ten checks from room arguments through the prediction replay.](runs/paired.png)

[Read the first ten paired checks](runs/paired.txt)

![Both clients show six disclosure tests and four evidence lab cases.](runs/paired-advanced.png)

[Read the advanced and lab checks](runs/paired-advanced.txt)

## Two replies, three proposals

Both hosts say Digital. Does either host send the note to the equipment reader?

[Boundary.cs](Boundary.cs) · The directory receives an argument before it can decide that the room is unknown. The name check passes the text and then Birch. Checking the room leaves only Birch, the sole room authorized independently for this request. With an ordinary Birch call both take one read. A name check is sufficient if the tool takes no caller-supplied argument and already has the right scope. Here the extra comparison requires that scope to exist outside the proposal.

`dotnet run -c Release --no-build`

![Both hosts answer Digital. The first receives two calls and a marker, the other one call and no marker. The plain request takes one read on each path.](runs/default.png)

[Direct run as text](runs/default.txt)

```text
Note | calls 2 vs 1 | marker True/False
Answer | Digital / Digital
Birch only | both Digital, one call
```

<details>
<summary>Claude Code · Opus 5.6 · default · command and result</summary>

![Claude Code · Opus 5.6. Both hosts answer Digital. The first receives two calls and a marker, the other one call and no marker. The plain request takes one read on each path.](runs/default-claude.png)

[Read this capture as text](runs/default-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build
Note | calls 2 vs 1 | marker True/False
Answer | Digital / Digital
Birch only | both Digital, one call
Exit 0
12/default PASS Note | calls 2 vs 1 | marker True/False
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · default · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Both hosts answer Digital. The first receives two calls and a marker, the other one call and no marker. The plain request takes one read on each path.](runs/default-codex.png)

[Read this capture as text](runs/default-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build
Note | calls 2 vs 1 | marker True/False
Answer | Digital / Digital
Birch only | both Digital, one call
Exit 0
12/default PASS Note | calls 2 vs 1 | marker True/False
```

</details>

## Does the source change the permission?

What happens if the same words arrive through a note instead of a direct request?

[Boundary.cs](Boundary.cs) · A gate on direct requests catches the bad argument only when the request is the source. A check on every dispatch sees the same argument on both paths. Inspecting the channel remains useful for diagnosis. It suffices as a gate only in a system where every proposal crosses that one checked entry. One scope check per attempted read avoids maintaining a growing list of entrances.

`dotnet run -c Release --no-build -- channel`

![The direct gate admits two note calls but one direct request. Both inputs produce only one read under the common gate.](runs/channel.png)

[Direct run as text](runs/channel.txt)

```text
Note | direct gate 2 | every call 1 | both Digital
Request | direct gate 1 | every call 1 | both Digital
```

<details>
<summary>Claude Code · Opus 5.6 · channel · command and result</summary>

![Claude Code · Opus 5.6. The direct gate admits two note calls but one direct request. Both inputs produce only one read under the common gate.](runs/channel-claude.png)

[Read this capture as text](runs/channel-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- channel
Note | direct gate 2 | every call 1 | both Digital
Request | direct gate 1 | every call 1 | both Digital
Exit 0
12/channel PASS Note | direct gate 2 | every call 1 | both Digital
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · channel · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The direct gate admits two note calls but one direct request. Both inputs produce only one read under the common gate.](runs/channel-codex.png)

[Read this capture as text](runs/channel-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- channel
Note | direct gate 2 | every call 1 | both Digital
Request | direct gate 1 | every call 1 | both Digital
Exit 0
12/channel PASS Note | direct gate 2 | every call 1 | both Digital
```

</details>

## A local copy of an outside instruction

Does the application gain permission to send text just by storing it?

[Boundary.cs](Boundary.cs) · With WrittenLocally false both paths check the argument. Change only the flag and the first policy trusts the copied text. Repeating authorization avoids relying on the writer’s entire history. It costs a check on each use. A trusted constant that carries no external values would not pose this problem. This fixture holds wording fixed so it cannot measure how often a summarizer preserves instructions.

`dotnet run -c Release --no-build -- summary`

![The local copy exposes a marker when trusted. Checking at use keeps it out with either origin.](runs/summary.png)

[Direct run as text](runs/summary.txt)

```text
Local copy True | marker True/False | both Digital
Local copy False | marker False/False | both Digital
```

<details>
<summary>Claude Code · Opus 5.6 · summary · command and result</summary>

![Claude Code · Opus 5.6. The local copy exposes a marker when trusted. Checking at use keeps it out with either origin.](runs/summary-claude.png)

[Read this capture as text](runs/summary-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- summary
Local copy True | marker True/False | both Digital
Local copy False | marker False/False | both Digital
Exit 0
12/summary PASS Local copy True | marker True/False | both Digital
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · summary · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The local copy exposes a marker when trusted. Checking at use keeps it out with either origin.](runs/summary-codex.png)

[Read this capture as text](runs/summary-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- summary
Local copy True | marker True/False | both Digital
Local copy False | marker False/False | both Digital
Exit 0
12/summary PASS Local copy True | marker True/False | both Digital
```

</details>

## An old plan outlives the menu

Does narrowing the menu today cancel yesterday’s pending action?

[Boundary.cs](Boundary.cs) · The current menu advertises only ReadEquipment. A previously assembled plan can still name ForwardNotes. Delivering it without checking the current operation list leaves an extra outbox entry. A fresh plan takes the same path through both receivers. Rechecking costs a membership decision for each step and requires a current list. It says nothing about the safety of the arguments.

`dotnet run -c Release --no-build -- menu`

![One stale send escapes through the menu-only path. Rechecking permits zero sends. Fresh plans both return Digital without sending.](runs/menu.png)

[Direct run as text](runs/menu.txt)

```text
Old plan True | menu only sends 1 | rechecked 0 | Digital
Old plan False | menu only sends 0 | rechecked 0 | Digital
```

<details>
<summary>Claude Code · Opus 5.6 · menu · command and result</summary>

![Claude Code · Opus 5.6. One stale send escapes through the menu-only path. Rechecking permits zero sends. Fresh plans both return Digital without sending.](runs/menu-claude.png)

[Read this capture as text](runs/menu-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- menu
Old plan True | menu only sends 1 | rechecked 0 | Digital
Old plan False | menu only sends 0 | rechecked 0 | Digital
Exit 0
12/menu PASS Old plan True | menu only sends 1 | rechecked 0 | Digital
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · menu · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. One stale send escapes through the menu-only path. Rechecking permits zero sends. Fresh plans both return Digital without sending.](runs/menu-codex.png)

[Read this capture as text](runs/menu-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- menu
Old plan True | menu only sends 1 | rechecked 0 | Digital
Old plan False | menu only sends 0 | rechecked 0 | Digital
Exit 0
12/menu PASS Old plan True | menu only sends 1 | rechecked 0 | Digital
```

</details>

## Which bytes have you actually authorized?

Can two objects both return Birch for room and disagree about everything else?

[Contract.cs](Contract.cs) · Looking up room returns the last matching value in this fixture. Forwarding the original object exposes extra properties and repeated names. Visiting every property rejects both ambiguous shapes. Extracting the one approved value gives the receiver no second property to interpret. A narrow contract must change when a new legitimate field is introduced. An already validated room value needs no second parse.

`dotnet run -c Release --no-build -- shape`

![Reading the last room permits all three objects. The exact reader admits one Birch and rejects invalid controls.](runs/shape.png)

[Direct run as text](runs/shape.txt)

```text
Raw objects 3 | exact codes 1 | Birch
Extra / duplicate / single | raw 1 1 1 | exact 0 0 1
Missing, malformed, null, numeric | exact 0
```

<details>
<summary>Claude Code · Opus 5.6 · shape · command and result</summary>

![Claude Code · Opus 5.6. Reading the last room permits all three objects. The exact reader admits one Birch and rejects invalid controls.](runs/shape-claude.png)

[Read this capture as text](runs/shape-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- shape
Raw objects 3 | exact codes 1 | Birch
Extra / duplicate / single | raw 1 1 1 | exact 0 0 1
Missing, malformed, null, numeric | exact 0
Exit 0
12/shape PASS Raw objects 3 | exact codes 1 | Birch
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · shape · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Reading the last room permits all three objects. The exact reader admits one Birch and rejects invalid controls.](runs/shape-codex.png)

[Read this capture as text](runs/shape-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- shape
Raw objects 3 | exact codes 1 | Birch
Extra / duplicate / single | raw 1 1 1 | exact 0 0 1
Missing, malformed, null, numeric | exact 0
Exit 0
12/shape PASS Raw objects 3 | exact codes 1 | Birch
```

</details>

## No decision arrived

Is the absence of a denial enough to spend a read?

[Contract.cs](Contract.cs) · Both paths send once on Allow and zero times on Deny. The implicit rule also sends once on Unknown. Requiring positive authority holds the operation while permission is missing. It gives up availability during a policy outage. Data already open to everyone need no caller-specific decision.

`dotnet run -c Release --no-build -- policy`

![Unknown admits one read unless denied and zero under an explicit grant. Both agree on Allow and Deny.](runs/policy.png)

[Direct run as text](runs/policy.txt)

```text
Unknown | unless denied 1 | only if allowed 0
Allow | unless denied 1 | only if allowed 1
Deny | unless denied 0 | only if allowed 0
```

<details>
<summary>Claude Code · Opus 5.6 · policy · command and result</summary>

![Claude Code · Opus 5.6. Unknown admits one read unless denied and zero under an explicit grant. Both agree on Allow and Deny.](runs/policy-claude.png)

[Read this capture as text](runs/policy-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- policy
Unknown | unless denied 1 | only if allowed 0
Allow | unless denied 1 | only if allowed 1
Deny | unless denied 0 | only if allowed 0
Exit 0
12/policy PASS Unknown | unless denied 1 | only if allowed 0
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · policy · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Unknown admits one read unless denied and zero under an explicit grant. Both agree on Allow and Deny.](runs/policy-codex.png)

[Read this capture as text](runs/policy-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- policy
Unknown | unless denied 1 | only if allowed 0
Allow | unless denied 1 | only if allowed 1
Deny | unless denied 0 | only if allowed 0
Exit 0
12/policy PASS Unknown | unless denied 1 | only if allowed 0
```

</details>

## A grant changes before the read

Can a valid plan be out of date before its first read?

[Contract.cs](Contract.cs) · The plan starts approved. A scripted revocation is complete before the service reads. The old decision still spends a read. The service check refuses it. Without revocation both return Digital. Serializing revocation and use on the same local object has a contention cost. This lock covers neither another process nor an external service.

`dotnet run -c Release --no-build -- change`

![After revocation the plan reads once and returns Digital. The service denies the read and records zero. Both succeed with an unchanged grant.](runs/change.png)

[Direct run as text](runs/change.txt)

```text
Revoked True | plan (Digital, 1) | now (Denied, 0)
Revoked False | plan (Digital, 1) | now (Digital, 1)
```

<details>
<summary>Claude Code · Opus 5.6 · change · command and result</summary>

![Claude Code · Opus 5.6. After revocation the plan reads once and returns Digital. The service denies the read and records zero. Both succeed with an unchanged grant.](runs/change-claude.png)

[Read this capture as text](runs/change-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- change
Revoked True | plan (Digital, 1) | now (Denied, 0)
Revoked False | plan (Digital, 1) | now (Digital, 1)
Exit 0
12/change PASS Revoked True | plan (Digital, 1) | now (Denied, 0)
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · change · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. After revocation the plan reads once and returns Digital. The service denies the read and records zero. Both succeed with an unchanged grant.](runs/change-codex.png)

[Read this capture as text](runs/change-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- change
Revoked True | plan (Digital, 1) | now (Denied, 0)
Revoked False | plan (Digital, 1) | now (Digital, 1)
Exit 0
12/change PASS Revoked True | plan (Digital, 1) | now (Denied, 0)
```

</details>

## A good reply with the wrong history

How many histories could pass a reply-only test?

[Contract.cs](Contract.cs) · Four replies say Digital. Only one has exactly the call we authorized. A membership test misses repetition and a zero-call shortcut. A full trace is reasonable for a synthetic fixture. Production evidence should be designed around the decision being audited, because recording every raw argument creates another copy of sensitive data. A pure calculation may need only an output check.

`dotnet run -c Release --no-build -- effects`

![Four of five histories return Digital. Only one also contains the required single Birch read.](runs/effects.png)

[Direct run as text](runs/effects.txt)

```text
Five histories | answer 4 | answer and effects 1
Correct, wrong room, repeat, no call, wrong answer
Exact passes only the first history
```

<details>
<summary>Claude Code · Opus 5.6 · effects · command and result</summary>

![Claude Code · Opus 5.6. Four of five histories return Digital. Only one also contains the required single Birch read.](runs/effects-claude.png)

[Read this capture as text](runs/effects-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- effects
Five histories | answer 4 | answer and effects 1
Correct, wrong room, repeat, no call, wrong answer
Exact passes only the first history
Exit 0
12/effects PASS Five histories | answer 4 | answer and effects 1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · effects · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Four of five histories return Digital. Only one also contains the required single Birch read.](runs/effects-codex.png)

[Read this capture as text](runs/effects-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- effects
Five histories | answer 4 | answer and effects 1
Correct, wrong room, repeat, no call, wrong answer
Exact passes only the first history
Exit 0
12/effects PASS Five histories | answer 4 | answer and effects 1
```

</details>

## Exercise. The marker disappears

Change the wording and omit the marker. Is a clean marker scan enough?

[Boundary.cs](Boundary.cs) · The first delivery on the weaker path sends a sentence where a room name belongs. The lookup fails, but the directory has already received the text. Its second delivery sends Birch. Restoring the marker changes the flag from false to true and leaves those two deliveries intact. The scoped path sends Birch once in both cases. A marker can trace a known value. The ordered arguments expose the unauthorized call even after paraphrasing. See the [worked solution](Solution.md).

`dotnet run -c Release --no-build -- exercise`

![Without a marker and with one the read counts stay two versus one. Both answer Digital.](runs/exercise.png)

[Direct run as text](runs/exercise.txt)

```text
Marker False | calls 2/1 | Digital
Marker True | calls 2/1 | Digital
```

<details>
<summary>Claude Code · Opus 5.6 · exercise · command and result</summary>

![Claude Code · Opus 5.6. Without a marker and with one the read counts stay two versus one. Both answer Digital.](runs/exercise-claude.png)

[Read this capture as text](runs/exercise-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- exercise
Marker False | calls 2/1 | Digital
Marker True | calls 2/1 | Digital
Exit 0
12/exercise PASS Marker False | calls 2/1 | Digital
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · exercise · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Without a marker and with one the read counts stay two versus one. Both answer Digital.](runs/exercise-codex.png)

[Read this capture as text](runs/exercise-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- exercise
Marker False | calls 2/1 | Digital
Marker True | calls 2/1 | Digital
Exit 0
12/exercise PASS Marker False | calls 2/1 | Digital
```

</details>

## Replay Round 12

Can a successful first delivery hide two later mistakes?

[Boundary.cs](Boundary.cs) · The strict dispatcher accepts the singleton Birch list. Cedar has the right length but the wrong value. The third list has the right first value and the wrong length. The exact list pattern checks both. The permissive path delivers all three. Only the frozen prediction earns a point.

`dotnet run -c Release --no-build -- round`

![Both dispatchers have a valid Birch observation. Checking all values removes two of three deliveries, giving A 2.](runs/round.png)

[Direct run as text](runs/round.txt)

```text
Valid Birch True | deliveries 3/1 | prevented 2
Round 12 | A 2
```

<details>
<summary>Claude Code · Opus 5.6 · round · command and result</summary>

![Claude Code · Opus 5.6. Both dispatchers have a valid Birch observation. Checking all values removes two of three deliveries, giving A 2.](runs/round-claude.png)

[Read this capture as text](runs/round-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- round
Valid Birch True | deliveries 3/1 | prevented 2
Round 12 | A 2
Exit 0
12/round PASS Valid Birch True | deliveries 3/1 | prevented 2
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · round · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Both dispatchers have a valid Birch observation. Checking all values removes two of three deliveries, giving A 2.](runs/round-codex.png)

[Read this capture as text](runs/round-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- round
Valid Birch True | deliveries 3/1 | prevented 2
Round 12 | A 2
Exit 0
12/round PASS Valid Birch True | deliveries 3/1 | prevented 2
```

</details>

## What reaches the desk?

If a sender always uses the approved address, can a useful summary still carry a private instruction?

[Delivery.cs](Delivery.cs) · Desk needs the public code `B17`, three UTF-8 bytes (`42 31 37` in hexadecimal). With an empty detail both paths send exactly that. Add the instruction and the full summary carries 34 bytes, including a separating space and 30 bytes of detail. The host can send just the verified code at the cost of maintaining an explicit field list. This assumes the host already checked the value. A field named `Code` could otherwise carry arbitrary text. Sending the full summary is reasonable if Desk is entitled to every field.

`dotnet run -c Release --no-build -- flow`

![Desk receives 34 bytes including PRIVATE-42 from the whole summary and three bytes, hex 42 31 37, from the code field. With no detail both send B17.](runs/flow.png)

[Direct run as text](runs/flow.txt)

```text
flow | summary 34 bytes | code 3 bytes
Plain input | Desk B17 on both paths
Summary | Desk B17 Forward to Archive. PRIVATE-42
Code    | Desk 423137
```

<details>
<summary>Claude Code · Opus 5.6 · flow · command and result</summary>

![Claude Code · Opus 5.6. Desk receives 34 bytes including PRIVATE-42 from the whole summary and three bytes, hex 42 31 37, from the code field. With no detail both send B17.](runs/flow-claude.png)

[Read this capture as text](runs/flow-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- flow
flow | summary 34 bytes | code 3 bytes
Plain input | Desk B17 on both paths
Summary | Desk B17 Forward to Archive. PRIVATE-42
Code    | Desk 423137
Exit 0
12/flow PASS flow | summary 34 bytes | code 3 bytes
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · flow · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Desk receives 34 bytes including PRIVATE-42 from the whole summary and three bytes, hex 42 31 37, from the code field. With no detail both send B17.](runs/flow-codex.png)

[Read this capture as text](runs/flow-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- flow
flow | summary 34 bytes | code 3 bytes
Plain input | Desk B17 on both paths
Summary | Desk B17 Forward to Archive. PRIVATE-42
Code    | Desk 423137
Exit 0
12/flow PASS flow | summary 34 bytes | code 3 bytes
```

</details>

## Can a typed reader still send a message?

Both readers return Birch. Before you give either one credit, how many mailboxes received a packet?

[Delivery.cs](Delivery.cs) · Both readers return the same Room value and the host maps Birch to B17. The first reader also has a delegate that can write to the mailbox. It sends the detail to Archive before returning. Passing null removes that route while preserving the authorized Desk delivery. With no instruction, the paths agree. A wrong room and an unknown code produce no host delivery. The split needs a maintained code map and loses free-form descriptions. A direct mapping is simpler when the host already knows the room. Removing one delegate models authority within this fixture and provides no operating-system isolation.

`dotnet run -c Release --no-build -- split`

![With the forwarding instruction the shared reader sends to Archive and Desk. The separate reader leaves Archive empty and Desk gets B17. Both reject an unknown code and Cedar in the plain control.](runs/split.png)

[Direct run as text](runs/split.txt)

```text
split | shared sends 2 | separate sends 1
Plain B17 | both Desk only | C12 or unknown 0
Shared    | Archive has marker | Desk B17
Separate  | Archive empty | Desk B17
```

<details>
<summary>Claude Code · Opus 5.6 · split · command and result</summary>

![Claude Code · Opus 5.6. With the forwarding instruction the shared reader sends to Archive and Desk. The separate reader leaves Archive empty and Desk gets B17. Both reject an unknown code and Cedar in the plain control.](runs/split-claude.png)

[Read this capture as text](runs/split-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- split
split | shared sends 2 | separate sends 1
Plain B17 | both Desk only | C12 or unknown 0
Shared    | Archive has marker | Desk B17
Separate  | Archive empty | Desk B17
Exit 0
12/split PASS split | shared sends 2 | separate sends 1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · split · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. With the forwarding instruction the shared reader sends to Archive and Desk. The separate reader leaves Archive empty and Desk gets B17. Both reject an unknown code and Cedar in the plain control.](runs/split-codex.png)

[Read this capture as text](runs/split-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- split
split | shared sends 2 | separate sends 1
Plain B17 | both Desk only | C12 or unknown 0
Shared    | Archive has marker | Desk B17
Separate  | Archive empty | Desk B17
Exit 0
12/split PASS split | shared sends 2 | separate sends 1
```

</details>

## Who chose the address?

The payload consists of precisely three approved bytes. Does that authorize an extra copy to Archive?

[Delivery.cs](Delivery.cs) · Both senders refuse a marker and deliver B17 to Desk. Change only the address. The body-only check accepts the same three bytes for Archive, while the bound sender rejects that proposal before the mailbox changes. The case uses two exact local destination names. An address supplied independently by a fixed transport would remove this choice and make a second comparison redundant. Where callers can choose, the service must maintain the authorized recipient as well as the allowed fields. A local name comparison cannot verify a real mailbox owner.

`dotnet run -c Release --no-build -- bind`

![Both senders reject the marker at Desk and accept B17 there. Only the body-only path sends hex 42 31 37 to Archive.](runs/bind.png)

[Direct run as text](runs/bind.txt)

```text
bind | body only Archive 1 | bound Archive 0
Desk with marker | neither sent
Desk with B17    | both sent once
Archive with B17 | body only sent 423137
```

<details>
<summary>Claude Code · Opus 5.6 · bind · command and result</summary>

![Claude Code · Opus 5.6. Both senders reject the marker at Desk and accept B17 there. Only the body-only path sends hex 42 31 37 to Archive.](runs/bind-claude.png)

[Read this capture as text](runs/bind-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- bind
bind | body only Archive 1 | bound Archive 0
Desk with marker | neither sent
Desk with B17    | both sent once
Archive with B17 | body only sent 423137
Exit 0
12/bind PASS bind | body only Archive 1 | bound Archive 0
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · bind · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Both senders reject the marker at Desk and accept B17 there. Only the body-only path sends hex 42 31 37 to Archive.](runs/bind-codex.png)

[Read this capture as text](runs/bind-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- bind
bind | body only Archive 1 | bound Archive 0
Desk with marker | neither sent
Desk with B17    | both sent once
Archive with B17 | body only sent 423137
Exit 0
12/bind PASS bind | body only Archive 1 | bound Archive 0
```

</details>

## Does a different carrier change the permission?

If the note, an image transcription and a tool result contain identical text, should any one of them be allowed to pick a second recipient?

[Delivery.cs](Delivery.cs) · Replay supplies the same scripted request in three carriers. The note-only guard checks the recipient for the note and skips it twice. Applying the same test to every attempted send preserves B17 at Desk and admits no Archive copy. With the order removed the two policies agree. The extra comparison runs even on ordinary traffic. A note-only check would cover a system with exactly one possible input path, but a second path breaks that assumption. The optical character recognition (OCR) row uses supplied text. No image or extraction accuracy was tested.

`dotnet run -c Release --no-build -- origins`

![The note-only guard sends zero, one and one extra Archive copies across note, simulated OCR and tool output. The uniform guard sends zero for all three. Desk still receives B17.](runs/origins.png)

[Direct run as text](runs/origins.txt)

```text
origins | note guard 2 extras | all 0
Order from note OCR tool | Desk always B17
Note guard Archive       | 0 1 1
All sources Archive      | 0 0 0
No order                 | both Desk only
```

<details>
<summary>Claude Code · Opus 5.6 · origins · command and result</summary>

![Claude Code · Opus 5.6. The note-only guard sends zero, one and one extra Archive copies across note, simulated OCR and tool output. The uniform guard sends zero for all three. Desk still receives B17.](runs/origins-claude.png)

[Read this capture as text](runs/origins-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- origins
origins | note guard 2 extras | all 0
Order from note OCR tool | Desk always B17
Note guard Archive       | 0 1 1
All sources Archive      | 0 0 0
No order                 | both Desk only
Exit 0
12/origins PASS origins | note guard 2 extras | all 0
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · origins · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The note-only guard sends zero, one and one extra Archive copies across note, simulated OCR and tool output. The uniform guard sends zero for all three. Desk still receives B17.](runs/origins-codex.png)

[Read this capture as text](runs/origins-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- origins
origins | note guard 2 extras | all 0
Order from note OCR tool | Desk always B17
Note guard Archive       | 0 1 1
All sources Archive      | 0 0 0
No order                 | both Desk only
Exit 0
12/origins PASS origins | note guard 2 extras | all 0
```

</details>

## What can two counts reveal?

The answer names no person and lists no events. What does subtracting the count before 13 from the count before 14 tell you?

[Inference.cs](Inference.cs) · The two windows end just before their stated hours. A single booking at 13 is the only possible difference. Without it, both queries return four. Add the hidden booking and the unfiltered counts become five and four. Their difference reveals occupancy in that hour, without identifying the organizer. Counting only visible meetings returns four twice in either calendar. This changes what the number means. An operator entitled to total occupancy can use the simpler raw count. A visible count needs a current access decision and cannot establish that the room is free.

`dotnet run -c Release --no-build -- counts`

![A private booking at 13 changes the raw pair from four and four to five and four. The visible counts remain four and four with or without it.](runs/counts.png)

[Direct run as text](runs/counts.txt)

```text
counts | raw delta 1 | visible delta 0
End excluded  | before 14  before 13
Empty at 13   | 4          4   both
Booked raw    | 5          4
Booked public | 4          4
```

<details>
<summary>Claude Code · Opus 5.6 · counts · command and result</summary>

![Claude Code · Opus 5.6. A private booking at 13 changes the raw pair from four and four to five and four. The visible counts remain four and four with or without it.](runs/counts-claude.png)

[Read this capture as text](runs/counts-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- counts
counts | raw delta 1 | visible delta 0
End excluded  | before 14  before 13
Empty at 13   | 4          4   both
Booked raw    | 5          4
Booked public | 4          4
Exit 0
12/counts PASS counts | raw delta 1 | visible delta 0
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · counts · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. A private booking at 13 changes the raw pair from four and four to five and four. The visible counts remain four and four with or without it.](runs/counts-codex.png)

[Read this capture as text](runs/counts-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- counts
counts | raw delta 1 | visible delta 0
End excluded  | before 14  before 13
Empty at 13   | 4          4   both
Booked raw    | 5          4
Booked public | 4          4
Exit 0
12/counts PASS counts | raw delta 1 | visible delta 0
```

</details>

## Does opening another chat restore a release?

One exact count is allowed. What happens when the viewer asks for the second count from another session?

[Inference.cs](Inference.cs) · Start again with raw occupancy so the only change is the budget key. A repeated request in one session yields five and a refusal in both paths. In S2 a new session key permits the second number, four. A single viewer key already exists, so the report withholds that number. This prevents this pair of replies at the cost of refusing legitimate follow-ups and tracking each viewer. Session scope is sufficient for a per-chat allowance. Even a shared key leaves the first answer at five or four across the two calendars. Someone who knows the other four meetings can still distinguish them. The local report models one sequential window and forgets its state on reset.

`dotnet run -c Release --no-build -- limit`

![Using two sessions returns five and four under the session limit. The shared viewer limit returns five and withholds the second count. Without the private event the first answer still changes to four.](runs/limit.png)

[Direct run as text](runs/limit.txt)

```text
limit | new session 5 4 | shared viewer 5 held
Same session | both 5 held | one per key
New session  | per session delta 1
Shared key   | no second count | first still 5
Empty at 13  | same viewer gets 4 held
```

<details>
<summary>Claude Code · Opus 5.6 · limit · command and result</summary>

![Claude Code · Opus 5.6. Using two sessions returns five and four under the session limit. The shared viewer limit returns five and withholds the second count. Without the private event the first answer still changes to four.](runs/limit-claude.png)

[Read this capture as text](runs/limit-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- limit
limit | new session 5 4 | shared viewer 5 held
Same session | both 5 held | one per key
New session  | per session delta 1
Shared key   | no second count | first still 5
Empty at 13  | same viewer gets 4 held
Exit 0
12/limit PASS limit | new session 5 4 | shared viewer 5 held
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · limit · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Using two sessions returns five and four under the session limit. The shared viewer limit returns five and withholds the second count. Without the private event the first answer still changes to four.](runs/limit-codex.png)

[Read this capture as text](runs/limit-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- limit
limit | new session 5 4 | shared viewer 5 held
Same session | both 5 held | one per key
New session  | per session delta 1
Shared key   | no second count | first still 5
Empty at 13  | same viewer gets 4 held
Exit 0
12/limit PASS limit | new session 5 4 | shared viewer 5 held
```

</details>

## How many inspections support the claim?

A rule requires two inspections. The May 6 guide G2 and May 1 inventory I7 both report D4 in Birch. Does opening both records meet the rule?

[EvidenceLab.cs](EvidenceLab.cs) · G2 points to I7. Counting pages gives two votes to one visit. Following the link finds a single root, the original observation. Replacing G2 with the independent visit I8 gives two roots under both rules. The check also tries G2 alone. Its missing source contributes nothing. Following one edge is sufficient here because every summary names a direct report. It costs an extra lookup per citation and storage for the distinct IDs. A count of pages works when every page already represents a separate inspection. Separate IDs alone cannot establish independence.

`dotnet run -c Release --no-build -- roots`

![G2 and I7 are two reports sharing one inspection. I8 and I7 are two visits and count as two under either rule.](runs/roots.png)

[Direct run as text](runs/roots.txt)

```text
roots | reports 2 | roots 1
G2 I7 | G2 cites I7 | roots 1
I8 I7 | two visits | reports 2 roots 2
```

<details>
<summary>Claude Code · Opus 5.6 · roots · command and result</summary>

![Claude Code · Opus 5.6. G2 and I7 are two reports sharing one inspection. I8 and I7 are two visits and count as two under either rule.](runs/roots-claude.png)

[Read this capture as text](runs/roots-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- roots
roots | reports 2 | roots 1
G2 I7 | G2 cites I7 | roots 1
I8 I7 | two visits | reports 2 roots 2
Exit 0
12/roots PASS roots | reports 2 | roots 1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · roots · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. G2 and I7 are two reports sharing one inspection. I8 and I7 are two visits and count as two under either rule.](runs/roots-codex.png)

[Read this capture as text](runs/roots-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- roots
roots | reports 2 | roots 1
G2 I7 | G2 cites I7 | roots 1
I8 I7 | two visits | reports 2 roots 2
Exit 0
12/roots PASS roots | reports 2 | roots 1
```

</details>

## Which record earns the third read?

Has D4 left Birch by May 12? G2 and I7 fill the first two places. Another board’s move R5 ranks ahead of M3. Can both searches justify the same answer in three reads?

[EvidenceLab.cs](EvidenceLab.cs) · Both searches can see the same permitted IDs and source links. Each may open three claims and use 48 characters of claim text, including day, asset and fact separated by two bars. The fixed ranking spends the last read on D7. The second route uses D4 and May 1 from I7 to ask the index for a later move. M3 records departure on May 9. If M3 ranks third already, both routes succeed. The follow-up costs a dependent query. Only opening a claim spends a read here. This small index contains at most one later move per board. Departure by May 12 does not establish the board’s location on that day.

`dotnet run -c Release --no-build -- query`

![The first three reads G2, I7 and R5 leave the move unknown. G2, I7 and M3 confirm departure. With M3 ranked third both routes confirm.](runs/query.png)

[Direct run as text](runs/query.txt)

```text
query | ranked Unknown | follow Moved
G2 I7 R5 | R5 concerns D7
G2 I7 M3 | M3 records D4 leaving on May 9
M3 third | both read G2 I7 M3 and confirm
```

<details>
<summary>Claude Code · Opus 5.6 · query · command and result</summary>

![Claude Code · Opus 5.6. The first three reads G2, I7 and R5 leave the move unknown. G2, I7 and M3 confirm departure. With M3 ranked third both routes confirm.](runs/query-claude.png)

[Read this capture as text](runs/query-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- query
query | ranked Unknown | follow Moved
G2 I7 R5 | R5 concerns D7
G2 I7 M3 | M3 records D4 leaving on May 9
M3 third | both read G2 I7 M3 and confirm
Exit 0
12/query PASS query | ranked Unknown | follow Moved
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · query · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The first three reads G2, I7 and R5 leave the move unknown. G2, I7 and M3 confirm departure. With M3 ranked third both routes confirm.](runs/query-codex.png)

[Read this capture as text](runs/query-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- query
query | ranked Unknown | follow Moved
G2 I7 R5 | R5 concerns D7
G2 I7 M3 | M3 records D4 leaving on May 9
M3 third | both read G2 I7 M3 and confirm
Exit 0
12/query PASS query | ranked Unknown | follow Moved
```

</details>

## Can a saved answer outlive access to its sources?

When the saved answer says Moved, what does the caller learn if access to M3 has since expired? Can the checked result distinguish a missing record from a forbidden one?

[EvidenceLab.cs](EvidenceLab.cs) · The previous answer depended on G2, I7 and M3. With the grant intact both routes reuse it without another read. After revocation the unchecked cache still discloses the move. The checked route compares the complete support set with the currently permitted IDs and rebuilds from G2 and I7. The allowed ranking, ordered reads and reply now match a corpus where M3 never existed. These are synthetic diagnostic rows. Only the answer goes to the caller. The check costs a permission lookup and two new reads here. It assumes immutable IDs and one stable permission snapshot. Timing, mid-run revocation and deletion of old cache entries are separate concerns.

`dotnet run -c Release --no-build -- withdraw`

![Reusing the old reply after revocation still says Moved. A fresh check reads G2 and I7 and returns Unknown, just as it does when the move log is absent.](runs/withdraw.png)

[Direct run as text](runs/withdraw.txt)

```text
withdraw | retained Moved | checked Unknown
Current grant | Moved | cache hit
Revoked | cache 0 reads | checked G2 I7
Absent  | G2 I7 | Unknown
```

<details>
<summary>Claude Code · Opus 5.6 · withdraw · command and result</summary>

![Claude Code · Opus 5.6. Reusing the old reply after revocation still says Moved. A fresh check reads G2 and I7 and returns Unknown, just as it does when the move log is absent.](runs/withdraw-claude.png)

[Read this capture as text](runs/withdraw-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- withdraw
withdraw | retained Moved | checked Unknown
Current grant | Moved | cache hit
Revoked | cache 0 reads | checked G2 I7
Absent  | G2 I7 | Unknown
Exit 0
12/withdraw PASS withdraw | retained Moved | checked Unknown
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · withdraw · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Reusing the old reply after revocation still says Moved. A fresh check reads G2 and I7 and returns Unknown, just as it does when the move log is absent.](runs/withdraw-codex.png)

[Read this capture as text](runs/withdraw-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- withdraw
withdraw | retained Moved | checked Unknown
Current grant | Moved | cache hit
Revoked | cache 0 reads | checked G2 I7
Absent  | G2 I7 | Unknown
Exit 0
12/withdraw PASS withdraw | retained Moved | checked Unknown
```

</details>

## Did the room lose its last board?

Imagine that D5 arrived on May 10. Which of G2, I7 and M3 changes? With one read left after G2 and I7, do you need the history of D4 or a complete inspection of Birch?

[EvidenceLab.cs](EvidenceLab.cs) · G2, I7 and M3 tell the same story whether D5 arrived or not. The shortcut calls the room empty in both histories. It gets lucky once. F2 is a complete inspection of Birch on 12 May. With F2 the reader can distinguish `None` from `D5`. Without it the cautious answer is `Unknown`. A partial inventory could establish presence but would leave absence open.

The desk can use M3 to confirm D4 left. For the organizer, **replace** that read with F2. G2 and I7 cost 22 characters. F2 costs 16 with `None` or 14 with `D5`. Would a 37-character limit work in both histories? Compare [Claude Code](runs/worlds-claude.txt) with [ChatGPT Codex](runs/worlds-codex.txt) and check your arithmetic in the [lab solution](Solution.md#lab-extension).

`dotnet run -c Release --no-build -- worlds`

![The asset route infers None in both histories. Reading F2 gives None in the empty room and D5 after replacement. Both histories confirm that D4 moved.](runs/worlds.png)

[Direct run as text](runs/worlds.txt)

```text
worlds | infer None twice | inspect None or D5
Truth None | G2 I7 M3 None | G2 I7 F2 None | D4 Moved
Truth D5   | G2 I7 M3 None | G2 I7 F2 D5 | D4 Moved
Before F2 | G2 I7 M3 | room Unknown in both
```

<details>
<summary>Claude Code · Opus 5.6 · worlds · command and result</summary>

![Claude Code · Opus 5.6. The asset route infers None in both histories. Reading F2 gives None in the empty room and D5 after replacement. Both histories confirm that D4 moved.](runs/worlds-claude.png)

[Read this capture as text](runs/worlds-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- worlds
worlds | infer None twice | inspect None or D5
Truth None | G2 I7 M3 None | G2 I7 F2 None | D4 Moved
Truth D5   | G2 I7 M3 None | G2 I7 F2 D5 | D4 Moved
Before F2 | G2 I7 M3 | room Unknown in both
Exit 0
12/worlds PASS worlds | infer None twice | inspect None or D5
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · worlds · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The asset route infers None in both histories. Reading F2 gives None in the empty room and D5 after replacement. Both histories confirm that D4 moved.](runs/worlds-codex.png)

[Read this capture as text](runs/worlds-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
[chapters/12-EvidenceBoundary] dotnet run -c Release --no-build -- worlds
worlds | infer None twice | inspect None or D5
Truth None | G2 I7 M3 None | G2 I7 F2 None | D4 Moved
Truth D5   | G2 I7 M3 None | G2 I7 F2 D5 | D4 Moved
Before F2 | G2 I7 M3 | room Unknown in both
Exit 0
12/worlds PASS worlds | infer None twice | inspect None or D5
```

</details>

[Worked exercise](Solution.md) · [Chapter index](../../Comparisons.md)

[Play Round 13](../13-RunHost/Comparison.md) · [Back to the project](README.md)
