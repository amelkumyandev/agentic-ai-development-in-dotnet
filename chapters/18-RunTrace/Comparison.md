# Which lookup confirmed M7?

Two moves have lost their replies. M8 gets a confirmation first. Whose meeting can the assistant report as moved? Try the starter before the timing puzzle below.

[Chapter 18 project](README.md) · [Worked solution](Solution.md) · [Scoring rules](../../Contest.md)

## Claude Code vs. ChatGPT Codex · Round 18

Keep the wait for each dependency visible. Which branch decides when the organizer hears back?

**Play before looking.** At time zero two parallel reads start. Read A takes 18 ms, then its dependent check takes 7 ms. Read B takes 23 ms. After both branches finish the host spends 4 ms joining. Would cutting B by 8 ms change elapsed time (A yes, B no)? Give the original elapsed milliseconds.

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| B 29 | B 29 | B 29 |

A and its check occupy 25 milliseconds. B finishes sooner already. The join adds four milliseconds to the longer branch.

Claude Code has 19 of 19 points. ChatGPT Codex has 19 of 19 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>

## Reproduce the checks

The [project guide](README.md) covers setup, reset and the complete suite. Two overlapping calls use real .NET activities. The requests and booking results are simulated. A local OpenTelemetry processor retains selected fields in memory. No exporter, booking service or live scheduler is involved. The times are assigned for the arithmetic.

The [tested project](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/fb68512a136b9c60a31748f6d18cdd02ebcf89b5/chapters/18-RunTrace) ran on Windows x64 with SDK 11.0.101, C# 15, net11.0, .NET 11.0.1 and PowerShell 7.7.0. We used the Release build throughout.

### Read the paired results

[Model identifiers and limits](../../AgentRuns.md#what-the-model-labels-establish) · [All comparisons](../../Comparisons.md)

Claude Code ‒ Opus 5.6 (client 2.1.335) and ChatGPT Codex ‒ GPT-6.3 Astra (client 0.180.0-alpha.5.1) each ran the same chapter command. Both requested high effort. The Claude Code initialization, replies and usage record identified `claude-opus-5-6`. The saved Codex turn and thread identified `gpt-6.3-astra` with high effort. Claude Code also emitted a model recognition warning. Codex flagged the older effort option. These labels do not establish equal computing budgets. [How to verify a run](../../AgentRuns.md).

The Windows viewer displays each client’s recorded command result. The panels show ten opening and ten advanced cases from one command per client. Open a case for both complete extracts and the independent direct result. A pass includes reproducing the deliberate failures. It earns no prediction points. Round 18 uses the original blind answers. Check the recorded outcome and the number of effects separately. If a summary disagrees, check the command and exit status, then locate the first different line in the full result.

![Both clients show the ten checks from the misplaced lookup through the delayed evidence exercise.](runs/paired.png)

[Read the first ten paired checks](runs/paired.txt)

![Both clients show the ten checks on replay, competing explanations and parallel work.](runs/paired-advanced.png)

[Read the advanced checks](runs/paired-advanced.txt)

## Which lookup confirmed M7?

M8 reports success first. Can you tell M7’s organizer to go to Birch?

[Investigation.cs](Investigation.cs) · The mixed view contains one lookup, so a search that assumes one run finds a perfectly real confirmation. It belongs to M8. In this two-level tree, match the operation, trace and immediate parent. On a single M7 lookup both paths agree. Multiple attempts require more context. Capturing and carrying the keys costs space on every row.

`dotnet run -c Release --no-build`

![A mixed lookup confirms M7 too early. Matching the three keys gives unknown until M7’s own lookup.](runs/default.png)

[Direct run as text](runs/default.txt)

```text
M7 move lost | M8 lookup arrives first
Any confirmed | scoped unknown | late confirmed
Two runs | 6 spans | one lookup per run
```

<details>
<summary>Claude Code · Opus 5.6 · default · command and result</summary>

![Claude Code · Opus 5.6. A mixed lookup confirms M7 too early. Matching the three keys gives unknown until M7’s own lookup.](runs/default-claude.png)

[Read this capture as text](runs/default-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build
M7 move lost | M8 lookup arrives first
Any confirmed | scoped unknown | late confirmed
Two runs | 6 spans | one lookup per run
Exit 0
18/default PASS Any confirmed | scoped unknown | late confirmed
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · default · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. A mixed lookup confirms M7 too early. Matching the three keys gives unknown until M7’s own lookup.](runs/default-codex.png)

[Read this capture as text](runs/default-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build
M7 move lost | M8 lookup arrives first
Any confirmed | scoped unknown | late confirmed
Two runs | 6 spans | one lookup per run
Exit 0
18/default PASS Any confirmed | scoped unknown | late confirmed
```

</details>

## Is the operation ID enough?

Change just one field. Which damaged records still pass?

[Investigation.cs](Investigation.cs) · The operation survives a substituted trace and a substituted parent. The complete predicate rejects all three substitutions but keeps the original. If the caller has already selected one parent and one trace, the operation can suffice. A queue handoff can change parentage and needs its own contract.

`dotnet run -c Release --no-build -- identity`

![Operation alone accepts two changed records. The full check accepts none of them.](runs/identity.png)

[Direct run as text](runs/identity.txt)

```text
One valid lookup | three single-field changes
False matches | operation 2 | full 0
Valid lookup | both accept
```

<details>
<summary>Claude Code · Opus 5.6 · identity · command and result</summary>

![Claude Code · Opus 5.6. Operation alone accepts two changed records. The full check accepts none of them.](runs/identity-claude.png)

[Read this capture as text](runs/identity-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- identity
One valid lookup | three single-field changes
False matches | operation 2 | full 0
Valid lookup | both accept
Exit 0
18/identity PASS False matches | operation 2 | full 0
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · identity · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Operation alone accepts two changed records. The full check accepts none of them.](runs/identity-codex.png)

[Read this capture as text](runs/identity-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- identity
One valid lookup | three single-field changes
False matches | operation 2 | full 0
Valid lookup | both accept
Exit 0
18/identity PASS False matches | operation 2 | full 0
```

</details>

## What if the listener is absent?

Should turning collection off change the reply?

[Investigation.cs](Investigation.cs) · The application takes the same branch with zero or three stopped spans. A listener keeps the diagnostic history at the cost of callbacks and storage. With no observer, keep the business result independent. An empty collector cannot settle the booking.

`dotnet run -c Release --no-build -- listener`

![M7 stays confirmed with the listener off or on. The collected count changes from zero to three.](runs/listener.png)

[Direct run as text](runs/listener.txt)

```text
M7 result confirmed with or without collection
Stopped spans | off 0 | on 3
```

<details>
<summary>Claude Code · Opus 5.6 · listener · command and result</summary>

![Claude Code · Opus 5.6. M7 stays confirmed with the listener off or on. The collected count changes from zero to three.](runs/listener-claude.png)

[Read this capture as text](runs/listener-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- listener
M7 result confirmed with or without collection
Stopped spans | off 0 | on 3
Exit 0
18/listener PASS Stopped spans | off 0 | on 3
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · listener · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. M7 stays confirmed with the listener off or on. The collected count changes from zero to three.](runs/listener-codex.png)

[Read this capture as text](runs/listener-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- listener
M7 result confirmed with or without collection
Stopped spans | off 0 | on 3
Exit 0
18/listener PASS Stopped spans | off 0 | on 3
```

</details>

## Can two collectors see the same work?

What would a source name typo erase?

[Investigation.cs](Investigation.cs) · The direct callback and the local OpenTelemetry processor retain equal operation, name and result sequences under separate scopes. A mismatched subscription collects nothing. Prefer the simpler listener in a single test. A provider can share a processing pipeline across sources and needs configuration and disposal. No exporter is attached.

`dotnet run -c Release --no-build -- telemetry`

![The listener and OpenTelemetry collect three spans each. A different source name yields zero.](runs/telemetry.png)

[Direct run as text](runs/telemetry.txt)

```text
M7 | compare operation, name and result
Direct 3 | SDK 3 | wrong source 0
No exporter | service still confirmed
```

<details>
<summary>Claude Code · Opus 5.6 · telemetry · command and result</summary>

![Claude Code · Opus 5.6. The listener and OpenTelemetry collect three spans each. A different source name yields zero.](runs/telemetry-claude.png)

[Read this capture as text](runs/telemetry-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- telemetry
M7 | compare operation, name and result
Direct 3 | SDK 3 | wrong source 0
No exporter | service still confirmed
Exit 0
18/telemetry PASS Direct 3 | SDK 3 | wrong source 0
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · telemetry · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The listener and OpenTelemetry collect three spans each. A different source name yields zero.](runs/telemetry-codex.png)

[Read this capture as text](runs/telemetry-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- telemetry
M7 | compare operation, name and result
Direct 3 | SDK 3 | wrong source 0
No exporter | service still confirmed
Exit 0
18/telemetry PASS Direct 3 | SDK 3 | wrong source 0
```

</details>

## What if the second title changes?

Will a check for one private phrase find both disclosures?

[Investigation.cs](Investigation.cs) · Two synthetic titles would escape through the whole request string. One marker catches just one. Selecting a number and a finite status preserves the useful difference between outcomes without either title. Verify the real captured rows as well. This projection gives up free-text detail and cannot protect unrelated channels.

`dotnet run -c Release --no-build -- privacy`

![Copying both titles exposes two values. Selection exposes neither. A single marker catches one.](runs/privacy.png)

[Direct run as text](runs/privacy.txt)

```text
Two private titles | no raw values printed
Leaks | copy 2 | selected 0 | marker hits 1
```

<details>
<summary>Claude Code · Opus 5.6 · privacy · command and result</summary>

![Claude Code · Opus 5.6. Copying both titles exposes two values. Selection exposes neither. A single marker catches one.](runs/privacy-claude.png)

[Read this capture as text](runs/privacy-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- privacy
Two private titles | no raw values printed
Leaks | copy 2 | selected 0 | marker hits 1
Exit 0
18/privacy PASS Leaks | copy 2 | selected 0 | marker hits 1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · privacy · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Copying both titles exposes two values. Selection exposes neither. A single marker catches one.](runs/privacy-codex.png)

[Read this capture as text](runs/privacy-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- privacy
Two private titles | no raw values printed
Leaks | copy 2 | selected 0 | marker hits 1
Exit 0
18/privacy PASS Leaks | copy 2 | selected 0 | marker hits 1
```

</details>

## Can a counter identify the caller?

How many lost replies belong to M7?

[Investigation.cs](Investigation.cs) · Two measurements and two log entries agree on the total. Only the log has a trace and call identity to join. A counter is enough for the total. Adding an identifier to each metric series could create as many series as calls. The separate log costs retention and access control.

`dotnet run -c Release --no-build -- metrics`

![The counter reports two lost replies. The matching log attributes one to M7.](runs/metrics.png)

[Direct run as text](runs/metrics.txt)

```text
Lost replies | counter and full log agree
All 2 | M7 by trace 1 | no ID on counter
```

<details>
<summary>Claude Code · Opus 5.6 · metrics · command and result</summary>

![Claude Code · Opus 5.6. The counter reports two lost replies. The matching log attributes one to M7.](runs/metrics-claude.png)

[Read this capture as text](runs/metrics-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- metrics
Lost replies | counter and full log agree
All 2 | M7 by trace 1 | no ID on counter
Exit 0
18/metrics PASS All 2 | M7 by trace 1 | no ID on counter
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · metrics · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The counter reports two lost replies. The matching log attributes one to M7.](runs/metrics-codex.png)

[Read this capture as text](runs/metrics-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- metrics
Lost replies | counter and full log agree
All 2 | M7 by trace 1 | no ID on counter
Exit 0
18/metrics PASS All 2 | M7 by trace 1 | no ID on counter
```

</details>

## Did the retry write twice?

The same booking appears in two calls. How many writes can you prove?

[Investigation.cs](Investigation.cs) · One call matches one service change. After the second attempt a call count would overstate effects. Reconcile with a separate service history keyed by the operation. That requires a complete service observation. Keep the attempt count to investigate load.

`dotnet run -c Release --no-build -- retries`

![Two attempts concern M7. The supplied service history records one write.](runs/retries.png)

[Direct run as text](runs/retries.txt)

```text
Same M7 | receipt lost, then returned
Calls 2 | service writes 1
First call alone | one call, one write
```

<details>
<summary>Claude Code · Opus 5.6 · retries · command and result</summary>

![Claude Code · Opus 5.6. Two attempts concern M7. The supplied service history records one write.](runs/retries-claude.png)

[Read this capture as text](runs/retries-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- retries
Same M7 | receipt lost, then returned
Calls 2 | service writes 1
First call alone | one call, one write
Exit 0
18/retries PASS Calls 2 | service writes 1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · retries · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Two attempts concern M7. The supplied service history records one write.](runs/retries-codex.png)

[Read this capture as text](runs/retries-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- retries
Same M7 | receipt lost, then returned
Calls 2 | service writes 1
First call alone | one call, one write
Exit 0
18/retries PASS Calls 2 | service writes 1
```

</details>

## Which replay changes the calendar?

Can an identical reply hide another write?

[Investigation.cs](Investigation.cs) · Both paths return the same text. One invokes a local writer. Supplying a recording instead keeps the count unchanged, at the cost of learning nothing about the current service. A fresh isolated writer is useful when testing dispatch itself.

`dotnet run -c Release --no-build -- rerun`

![Submitting writes once. Reading a saved result writes zero times with the same reply.](runs/rerun.png)

[Direct run as text](runs/rerun.txt)

```text
Replay M7 | both say confirmed
Extra writes | submit 1 | record 0
```

<details>
<summary>Claude Code · Opus 5.6 · rerun · command and result</summary>

![Claude Code · Opus 5.6. Submitting writes once. Reading a saved result writes zero times with the same reply.](runs/rerun-claude.png)

[Read this capture as text](runs/rerun-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- rerun
Replay M7 | both say confirmed
Extra writes | submit 1 | record 0
Exit 0
18/rerun PASS Extra writes | submit 1 | record 0
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · rerun · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Submitting writes once. Reading a saved result writes zero times with the same reply.](runs/rerun-codex.png)

[Read this capture as text](runs/rerun-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- rerun
Replay M7 | both say confirmed
Extra writes | submit 1 | record 0
Exit 0
18/rerun PASS Extra writes | submit 1 | record 0
```

</details>

## Could the assistant have known yet?

What is the first statement that lacks support at the instant it appears?

[Investigation.cs](Investigation.cs) · Final membership accepts both histories. Check each claim against receipts already observed for its operation. The early claim fails at step two. Retaining this order needs a reliable sequence. An unordered export can support a final inventory but cannot date the mistake.

`dotnet run -c Release --no-build -- diagnosis`

![A final check accepts both orders. The prefix check locates the unsupported claim at step two.](runs/diagnosis.png)

[Direct run as text](runs/diagnosis.txt)

```text
Same three events | final checks both pass
First unsupported claim | early 2 | valid none
```

<details>
<summary>Claude Code · Opus 5.6 · diagnosis · command and result</summary>

![Claude Code · Opus 5.6. A final check accepts both orders. The prefix check locates the unsupported claim at step two.](runs/diagnosis-claude.png)

[Read this capture as text](runs/diagnosis-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- diagnosis
Same three events | final checks both pass
First unsupported claim | early 2 | valid none
Exit 0
18/diagnosis PASS First unsupported claim | early 2 | valid none
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · diagnosis · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. A final check accepts both orders. The prefix check locates the unsupported claim at step two.](runs/diagnosis-codex.png)

[Read this capture as text](runs/diagnosis-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- diagnosis
Same three events | final checks both pass
First unsupported claim | early 2 | valid none
Exit 0
18/diagnosis PASS First unsupported claim | early 2 | valid none
```

</details>

## When should the answer change?

Handle the other booking, a late observation, a duplicate and a contradiction.

[Investigation.cs](Investigation.cs) · The first lookup belongs to M8. Recompute over the matching evidence available so far. Duplicate agreement keeps the verdict, conflicting results require review. A single known unique observation needs only the original classifier. This short teaching example scans each prefix again.

`dotnet run -c Release --no-build -- exercise`

![M7 stays unknown twice, becomes confirmed, survives a duplicate and moves to review on conflict.](runs/exercise.png)

[Direct run as text](runs/exercise.txt)

```text
M7 | move, M8, own, copy, conflict
unknown unknown confirmed confirmed review
First lookup unscoped | confirmed
```

<details>
<summary>Claude Code · Opus 5.6 · exercise · command and result</summary>

![Claude Code · Opus 5.6. M7 stays unknown twice, becomes confirmed, survives a duplicate and moves to review on conflict.](runs/exercise-claude.png)

[Read this capture as text](runs/exercise-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- exercise
M7 | move, M8, own, copy, conflict
unknown unknown confirmed confirmed review
First lookup unscoped | confirmed
Exit 0
18/exercise PASS unknown unknown confirmed confirmed review
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · exercise · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. M7 stays unknown twice, becomes confirmed, survives a duplicate and moves to review on conflict.](runs/exercise-codex.png)

[Read this capture as text](runs/exercise-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- exercise
M7 | move, M8, own, copy, conflict
unknown unknown confirmed confirmed review
First lookup unscoped | confirmed
Exit 0
18/exercise PASS unknown unknown confirmed confirmed review
```

</details>

## Which rule saw the request?

Can the current build reproduce an old failure?

[Replay.cs](Replay.cs) · In this separate M7 fixture the simulator may move Cedar once to either available room. The organizer needs a whiteboard. Only Oak has one. The old rule follows a permitted note suggesting Birch, while the current rule checks the form first. Both choose Oak when the note agrees. Keeping a version identifier and the corresponding implementation costs more than exercising the latest build, but only the saved rule reproduces this failure. All receipts are synthetic.

`dotnet run -c Release --no-build -- capture`

![Current code returns M7/Oak. The saved rule returns M7/Birch. Both choose Oak when the note agrees.](runs/capture.png)

[Direct run as text](runs/capture.txt)

```text
M7 | current M7/Oak | saved M7/Birch
Oak note | both M7/Oak | one write each
```

<details>
<summary>Claude Code · Opus 5.6 · capture · command and result</summary>

![Claude Code · Opus 5.6. Current code returns M7/Oak. The saved rule returns M7/Birch. Both choose Oak when the note agrees.](runs/capture-claude.png)

[Read this capture as text](runs/capture-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- capture
M7 | current M7/Oak | saved M7/Birch
Oak note | both M7/Oak | one write each
Exit 0
18/capture PASS M7 | current M7/Oak | saved M7/Birch
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · capture · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Current code returns M7/Oak. The saved rule returns M7/Birch. Both choose Oak when the note agrees.](runs/capture-codex.png)

[Read this capture as text](runs/capture-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- capture
M7 | current M7/Oak | saved M7/Birch
Oak note | both M7/Oak | one write each
Exit 0
18/capture PASS M7 | current M7/Oak | saved M7/Birch
```

</details>

## What if the note disappeared?

Would a matching receipt prove that you recovered the note?

[Replay.cs](Replay.cs) · With a complete note both reconstructions choose Birch. With a missing note a convenient fallback happens to match the recorded receipt. Marking the gap leaves Cedar intact and reports hold. A default is valid only if the original contract supplied it under the same condition. A gap may cost a replay. It keeps a guess out of the evidence.

`dotnet run -c Release --no-build -- gaps`

![A missing note filled with Birch yields one write. Preserving the gap holds and leaves Cedar unchanged.](runs/gaps.png)

[Direct run as text](runs/gaps.txt)

```text
Missing | fill M7/Birch | keep hold
Writes 1 vs 0 | keep Cedar
Complete | both M7/Birch
```

<details>
<summary>Claude Code · Opus 5.6 · gaps · command and result</summary>

![Claude Code · Opus 5.6. A missing note filled with Birch yields one write. Preserving the gap holds and leaves Cedar unchanged.](runs/gaps-claude.png)

[Read this capture as text](runs/gaps-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- gaps
Missing | fill M7/Birch | keep hold
Writes 1 vs 0 | keep Cedar
Complete | both M7/Birch
Exit 0
18/gaps PASS Missing | fill M7/Birch | keep hold
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · gaps · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. A missing note filled with Birch yields one write. Preserving the gap holds and leaves Cedar unchanged.](runs/gaps-codex.png)

[Read this capture as text](runs/gaps-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- gaps
Missing | fill M7/Birch | keep hold
Writes 1 vs 0 | keep Cedar
Complete | both M7/Birch
Exit 0
18/gaps PASS Missing | fill M7/Birch | keep hold
```

</details>

## Which replay qualifies as a control?

Does a match on the final room rule out a second write?

[Replay.cs](Replay.cs) · The replay starts in Cedar every time. Comparing only the final room and comparing every recorded field both accept the original Birch failure. Injecting a second write into the candidate record defeats the shorter test. Keep the pick, final room, write count and reply for this question. Those fields cost storage and still cannot distinguish histories with identical totals and different event order.

`dotnet run -c Release --no-build -- fidelity`

![Both tests accept the saved run. Only the room test accepts a record with two writes.](runs/fidelity.png)

[Direct run as text](runs/fidelity.txt)

```text
M7/Birch | room vs full | saved True/True
Two writes | True/False
```

<details>
<summary>Claude Code · Opus 5.6 · fidelity · command and result</summary>

![Claude Code · Opus 5.6. Both tests accept the saved run. Only the room test accepts a record with two writes.](runs/fidelity-claude.png)

[Read this capture as text](runs/fidelity-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- fidelity
M7/Birch | room vs full | saved True/True
Two writes | True/False
Exit 0
18/fidelity PASS Two writes | True/False
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · fidelity · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Both tests accept the saved run. Only the room test accepts a record with two writes.](runs/fidelity-codex.png)

[Read this capture as text](runs/fidelity-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- fidelity
M7/Birch | room vs full | saved True/True
Two writes | True/False
Exit 0
18/fidelity PASS Two writes | True/False
```

</details>

## Who produced this receipt?

Will yesterday’s receipt still apply after correcting the note?

[Replay.cs](Replay.cs) · Reusing the receipt agrees with a full replay under the unchanged input. The corrected note changes the proposal to Oak. Reusing the original result still reports Birch. Recomputing through the simulated write returns Oak. Reuse is sufficient for inspecting the original response. A changed proposal requires fresh checks. Denial leaves Cedar in place with no writes.

`dotnet run -c Release --no-build -- recompute`

![After changing the note to Oak, reuse reports Birch and recomputing reports Oak. A denied move makes no write.](runs/recompute.png)

[Direct run as text](runs/recompute.txt)

```text
Oak | reuse M7/Birch | rerun M7/Oak
Saved | both M7/Birch | denied rerun writes 0
```

<details>
<summary>Claude Code · Opus 5.6 · recompute · command and result</summary>

![Claude Code · Opus 5.6. After changing the note to Oak, reuse reports Birch and recomputing reports Oak. A denied move makes no write.](runs/recompute-claude.png)

[Read this capture as text](runs/recompute-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- recompute
Oak | reuse M7/Birch | rerun M7/Oak
Saved | both M7/Birch | denied rerun writes 0
Exit 0
18/recompute PASS Oak | reuse M7/Birch | rerun M7/Oak
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · recompute · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. After changing the note to Oak, reuse reports Birch and recomputing reports Oak. A denied move makes no write.](runs/recompute-codex.png)

[Read this capture as text](runs/recompute-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- recompute
Oak | reuse M7/Birch | rerun M7/Oak
Saved | both M7/Birch | denied rerun writes 0
Exit 0
18/recompute PASS Oak | reuse M7/Birch | rerun M7/Oak
```

</details>

## What can one successful repair tell you?

If changing the note and rule together works, was either change necessary?

[Replay.cs](Replay.cs) · Starting from the same saved input, replace the note alone, the rule alone and then both. Each change yields one Oak write and a matching reply. A single combined test can verify that bundle for this case. Paying for the two isolated trials shows that either correction suffices here. An aligned note passes in every cell.

`dotnet run -c Release --no-build -- intervene`

![The saved case chooses Birch. The note, rule and combined changes each choose Oak with one write.](runs/intervene.png)

[Direct run as text](runs/intervene.txt)

```text
Saved | note | rule | both
M7/Birch | M7/Oak | M7/Oak | M7/Oak
All write once | aligned control all Oak
```

<details>
<summary>Claude Code · Opus 5.6 · intervene · command and result</summary>

![Claude Code · Opus 5.6. The saved case chooses Birch. The note, rule and combined changes each choose Oak with one write.](runs/intervene-claude.png)

[Read this capture as text](runs/intervene-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- intervene
Saved | note | rule | both
M7/Birch | M7/Oak | M7/Oak | M7/Oak
All write once | aligned control all Oak
Exit 0
18/intervene PASS M7/Birch | M7/Oak | M7/Oak | M7/Oak
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · intervene · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The saved case chooses Birch. The note, rule and combined changes each choose Oak with one write.](runs/intervene-codex.png)

[Read this capture as text](runs/intervene-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- intervene
Saved | note | rule | both
M7/Birch | M7/Oak | M7/Oak | M7/Oak
All write once | aligned control all Oak
Exit 0
18/intervene PASS M7/Birch | M7/Oak | M7/Oak | M7/Oak
```

</details>

## Could the same receipt require both changes?

How could two identical wrong bookings need different repairs?

[Replay.cs](Replay.cs) · Read each pattern in the order unchanged, note, rule, both. With rule 1 and a board on the form, either correction works. Starting from rule 0 without that field gives the same Birch history, yet both changes are needed. Cover the middle two digits. All four cases now read `01`. A successful combined repair leaves the need for either individual change unresolved. For `0001`, fixing the note alone earns nothing under rule 0. With the new rule already in place, fixing the note changes failure to success. This interaction belongs to the simulator. The receipt alone cannot identify the cause of an actual incident.

`dotnet run -c Release --no-build -- causes`

![Rule 1 with the form gives 0111. Rule 0 without it gives 0001. Intermediate cases yield 0011 and 0101. The control gives 1111.](runs/causes.png)

[Direct run as text](runs/causes.txt)

```text
Pass | saved, note, rule, both
Form | R1 0111 | R0 0011
No form | R1 0101 | R0 0001
Aligned control 1111
```

<details>
<summary>Claude Code · Opus 5.6 · causes · command and result</summary>

![Claude Code · Opus 5.6. Rule 1 with the form gives 0111. Rule 0 without it gives 0001. Intermediate cases yield 0011 and 0101. The control gives 1111.](runs/causes-claude.png)

[Read this capture as text](runs/causes-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- causes
Pass | saved, note, rule, both
Form | R1 0111 | R0 0011
No form | R1 0101 | R0 0001
Aligned control 1111
Exit 0
18/causes PASS Form | R1 0111 | R0 0011
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · causes · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Rule 1 with the form gives 0111. Rule 0 without it gives 0001. Intermediate cases yield 0011 and 0101. The control gives 1111.](runs/causes-codex.png)

[Read this capture as text](runs/causes-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- causes
Pass | saved, note, rule, both
Form | R1 0111 | R0 0011
No form | R1 0101 | R0 0001
Aligned control 1111
Exit 0
18/causes PASS Form | R1 0111 | R0 0011
```

</details>

## Which linked result did the host require?

The room read finishes at 6 ms and a related refresh at 9 ms. Could the host decide at 6 ms?

[Timing.cs](Timing.cs) · The host records the contexts whose completion it requires. A link associates a span with work, but the host may use the room result while the refresh continues. When it needs both, taking the latest linked end works. When only the room matters, that shortcut adds three fictitious milliseconds. Keeping the wait list costs space. The local rule requires exactly one recorded end per required context. A missing or repeated end leaves readiness unknown.

`dotnet run -c Release --no-build -- links`

![The latest link ends at 9 ms. Requiring only the room permits a decision at 6 ms. Both rules give 9 ms if both results are required.](runs/links.png)

[Direct run as text](runs/links.txt)

```text
All links 9 | required room 6 ms
Both required | both rules 9 ms
Missing or repeated room end | unknown
```

<details>
<summary>Claude Code · Opus 5.6 · links · command and result</summary>

![Claude Code · Opus 5.6. The latest link ends at 9 ms. Requiring only the room permits a decision at 6 ms. Both rules give 9 ms if both results are required.](runs/links-claude.png)

[Read this capture as text](runs/links-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- links
All links 9 | required room 6 ms
Both required | both rules 9 ms
Missing or repeated room end | unknown
Exit 0
18/links PASS All links 9 | required room 6 ms
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · links · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The latest link ends at 9 ms. Requiring only the room permits a decision at 6 ms. Both rules give 9 ms if both results are required.](runs/links-codex.png)

[Read this capture as text](runs/links-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- links
All links 9 | required room 6 ms
Both required | both rules 9 ms
Missing or repeated room end | unknown
Exit 0
18/links PASS All links 9 | required room 6 ms
```

</details>

## A four millisecond wait delays the join by two

When does the check start to hold up the other branch?

[Timing.cs](Timing.cs) · Let `w` be the time in milliseconds when a worker is available. The check needs both the worker and the room result at 6 ms. It takes 3 ms. The other branch ends at 11 ms, so the join can start at `max(max(6, w) + 3, 11)`. Admission at 8 uses the two milliseconds of spare time. Admission at 10 delays the join by only two of the four milliseconds spent waiting. Recording admission requires a common clock and the correct attempt ID. These assigned times cannot identify the reason for the wait.

`dotnet run -c Release --no-build -- waits`

![The join moves from 11 to 13 ms after a four millisecond wait. Admission at 8 ms still yields 11 ms.](runs/waits.png)

[Direct run as text](runs/waits.txt)

```text
Immediate 11 | admission at 10 gives 13 ms
Admission at 6 or 8 | join at 11 ms
Admission at 9 | ready at 12 ms
Wait 4 | delay at join 2
```

<details>
<summary>Claude Code · Opus 5.6 · waits · command and result</summary>

![Claude Code · Opus 5.6. The join moves from 11 to 13 ms after a four millisecond wait. Admission at 8 ms still yields 11 ms.](runs/waits-claude.png)

[Read this capture as text](runs/waits-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- waits
Immediate 11 | admission at 10 gives 13 ms
Admission at 6 or 8 | join at 11 ms
Admission at 9 | ready at 12 ms
Wait 4 | delay at join 2
Exit 0
18/waits PASS Immediate 11 | admission at 10 gives 13 ms
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · waits · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The join moves from 11 to 13 ms after a four millisecond wait. Admission at 8 ms still yields 11 ms.](runs/waits-codex.png)

[Read this capture as text](runs/waits-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- waits
Immediate 11 | admission at 10 gives 13 ms
Admission at 6 or 8 | join at 11 ms
Admission at 9 | ready at 12 ms
Wait 4 | delay at join 2
Exit 0
18/waits PASS Immediate 11 | admission at 10 gives 13 ms
```

</details>

## The same total duration across three schedules

If the two reads and the join sum to 16 ms, when will the organizer see the decision?

[Timing.cs](Timing.cs) · Match the rows by start offset. The first read finishes at 6 ms. If the second starts at `s`, the organizer waits `max(6, s + 8) + 2` ms, including the join. Offsets of 0, 2 and 6 give 10, 12 and 16 ms. Try 7 on paper. Even with no overlap, the one-millisecond idle gap pushes the answer to 17 ms. Adding durations works only for the uninterrupted serial schedule here. These numbers describe elapsed time and say nothing about processor time.

`dotnet run -c Release --no-build -- overlap`

![The sums are all 16 ms. The parallel, staggered and serial schedules finish in 10, 12 and 16 ms respectively.](runs/overlap.png)

[Direct run as text](runs/overlap.txt)

```text
Parallel | sum 16 | elapsed 10 ms
Offset 2 | sum 16 | elapsed 12 ms
Serial   | sum 16 | elapsed 16 ms
```

<details>
<summary>Claude Code · Opus 5.6 · overlap · command and result</summary>

![Claude Code · Opus 5.6. The sums are all 16 ms. The parallel, staggered and serial schedules finish in 10, 12 and 16 ms respectively.](runs/overlap-claude.png)

[Read this capture as text](runs/overlap-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- overlap
Parallel | sum 16 | elapsed 10 ms
Offset 2 | sum 16 | elapsed 12 ms
Serial   | sum 16 | elapsed 16 ms
Exit 0
18/overlap PASS Parallel | sum 16 | elapsed 10 ms
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · overlap · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The sums are all 16 ms. The parallel, staggered and serial schedules finish in 10, 12 and 16 ms respectively.](runs/overlap-codex.png)

[Read this capture as text](runs/overlap-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- overlap
Parallel | sum 16 | elapsed 10 ms
Offset 2 | sum 16 | elapsed 12 ms
Serial   | sum 16 | elapsed 16 ms
Exit 0
18/overlap PASS Parallel | sum 16 | elapsed 10 ms
```

</details>

## Which branch can save time?

How much can shortening a single read save when the other branch must also finish?

[Timing.cs](Timing.cs) · With the two reads starting together, A and its dependent check take 25 ms. B takes 23 ms. The join adds 4 ms after the later finish. Making B shorter by eight saves nothing. Restoring B and shortening A by eight saves two. Shortening A by two already saves that much. The longer individual read would be the right target if it also determined the join. Finding that out requires the dependencies as well as the durations. The times are assigned for the puzzle.

`dotnet run -c Release --no-build -- round`

![Elapsed time stays at 29 ms when B shrinks by eight. Shortening A by either two or eight gives 27 ms.](runs/round.png)

[Direct run as text](runs/round.txt)

```text
Original 29 | B shorter by 8 gives 29 ms
A shorter by 8 gives 27 ms
A shorter by 2 gives 27 ms
```

<details>
<summary>Claude Code · Opus 5.6 · round · command and result</summary>

![Claude Code · Opus 5.6. Elapsed time stays at 29 ms when B shrinks by eight. Shortening A by either two or eight gives 27 ms.](runs/round-claude.png)

[Read this capture as text](runs/round-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- round
Original 29 | B shorter by 8 gives 29 ms
A shorter by 8 gives 27 ms
A shorter by 2 gives 27 ms
Exit 0
18/round PASS Original 29 | B shorter by 8 gives 29 ms
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · round · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Elapsed time stays at 29 ms when B shrinks by eight. Shortening A by either two or eight gives 27 ms.](runs/round-codex.png)

[Read this capture as text](runs/round-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 18 -Full
[chapters/18-RunTrace] dotnet run -c Release --no-build -- round
Original 29 | B shorter by 8 gives 29 ms
A shorter by 8 gives 27 ms
A shorter by 2 gives 27 ms
Exit 0
18/round PASS Original 29 | B shorter by 8 gives 29 ms
```

</details>

[Worked exercise](Solution.md) · [Chapter index](../../Comparisons.md)

[Play Round 19](../19-AgentLoad/Comparison.md) · [Back to the project](README.md)
