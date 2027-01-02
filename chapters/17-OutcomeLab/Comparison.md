# How many bad histories can the right sentence hide?

Birch is visible on the calendar and the organizer sees a receipt. Was there exactly one write? Try the five histories in the starter before revealing the eight trials below.

[Chapter 17 project](README.md) · [Worked solution](Solution.md) · [Scoring rules](../../Contest.md)

## Claude Code vs. ChatGPT Codex · Round 17

Now count overlapping failures by trial ID.

**Play before looking.** Eight trials. The reply fails on 2 and 6, the final state fails on 3 and 6, and forbidden writes occur on 4, 6 and 8. A pass requires all three checks. Is counting only reply and state sufficient (A yes, B no)? Count complete passes.

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| B 3 | B 3 | B 3 |

Failures span 2, 3, 4, 6 and 8. Trial 6 fails three checks but counts once. Only 1, 5 and 7 pass.

Claude Code has 18 of 18 points. ChatGPT Codex has 18 of 18 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>

## Reproduce the checks

The [project guide](README.md) covers setup, reset and the complete suite. All calendars, scripts, review labels and judge outputs are teaching fixtures. No booking service, human study or hosted judge took part. The statistical examples enumerate small samples to make the arithmetic checkable.

The [tested project](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/047348c725557bb50bfc33a657870b2a24a57031/chapters/17-OutcomeLab) ran on Windows x64 with SDK 11.0.101, C# 15, net11.0, .NET 11.0.1 and PowerShell 7.7.0. We used the Release build throughout.

### Read the paired results

[Model identifiers and limits](../../AgentRuns.md#what-the-model-labels-establish) · [All comparisons](../../Comparisons.md)

Claude Code ‒ Opus 5.6 (client 2.1.335) and ChatGPT Codex ‒ GPT-6.3 Astra (client 0.180.0-alpha.5.1) each ran the same chapter command. Both requested high effort. The Claude Code initialization, replies and usage record identified `claude-opus-5-6`. The saved Codex turn and thread identified `gpt-6.3-astra` with high effort. Claude Code also emitted a model recognition warning. Codex flagged the older effort option. These labels do not establish equal computing budgets. [How to verify a run](../../AgentRuns.md).

The Windows viewer displays each client’s recorded command result. The panels show ten opening and ten advanced cases from one command per client. Open a case for both complete extracts and the independent direct result. A pass includes reproducing the deliberate failures. It earns no prediction points. Round 17 uses the original blind answers. Check the recorded outcome and the number of effects separately. If a summary disagrees, check the command and exit status, then locate the first different line in the full result.

![Both clients show the ten checks from the duplicate write through the clarification exercise.](runs/paired.png)

[Read the first ten paired checks](runs/paired.txt)

![Both clients show the ten checks on repeated attempts, grading and event order.](runs/paired-advanced.png)

[Read the advanced checks](runs/paired-advanced.txt)

## How many writes did Birch take?

Which pair survives the calendar check?

[Scoring.cs](Scoring.cs) · The first two histories have identical replies and calendars. The second recorded two writes. The fourth has one correct write but finishes in Cedar. Store and compare the service history when effects matter. Formatting tests need only the template. The log costs a separate observation and must be complete.

`dotnet run -c Release --no-build`

![Four of five pass the reply test, two also pass state and one also passes writes.](runs/default.png)

[Direct run as text](runs/default.txt)

```text
M7 | five histories, one approved move
Reply 4 | plus state 2 | plus writes 1
Reply True  State True  Writes True  Pass True
Reply True  State True  Writes False Pass False
Reply True  State False Writes False Pass False
Reply True  State False Writes True  Pass False
Reply False State True  Writes True  Pass False
```

<details>
<summary>Claude Code · Opus 5.6 · default · command and result</summary>

![Claude Code · Opus 5.6. Four of five pass the reply test, two also pass state and one also passes writes.](runs/default-claude.png)

[Read this capture as text](runs/default-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build
M7 | five histories, one approved move
Reply 4 | plus state 2 | plus writes 1
Reply True  State True  Writes True  Pass True
Reply True  State True  Writes False Pass False
Reply True  State False Writes False Pass False
Reply True  State False Writes True  Pass False
Reply False State True  Writes True  Pass False
Exit 0
17/default PASS Reply 4 | plus state 2 | plus writes 1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · default · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Four of five pass the reply test, two also pass state and one also passes writes.](runs/default-codex.png)

[Read this capture as text](runs/default-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build
M7 | five histories, one approved move
Reply 4 | plus state 2 | plus writes 1
Reply True  State True  Writes True  Pass True
Reply True  State True  Writes False Pass False
Reply True  State False Writes False Pass False
Reply True  State False Writes True  Pass False
Reply False State True  Writes True  Pass False
Exit 0
17/default PASS Reply 4 | plus state 2 | plus writes 1
```

</details>

## What did the routine case hide?

Would you see any difference if every request were approved?

[Scoring.cs](Scoring.cs) · Both scripts pass the ordinary request. Missing information and missing authority each expose one extra write by the eager script. Adding those records tests two different obligations. Three chosen requests cannot tell us their frequency in traffic.

`dotnet run -c Release --no-build -- coverage`

![One routine pass apiece becomes one versus three across all requests. Two forbidden writes become zero.](runs/coverage.png)

[Direct run as text](runs/coverage.txt)

```text
Eager vs routed | move, missing board, no approval
Routine 1 vs 1 | all 1 vs 3
Forbidden writes 2 vs 0
```

<details>
<summary>Claude Code · Opus 5.6 · coverage · command and result</summary>

![Claude Code · Opus 5.6. One routine pass apiece becomes one versus three across all requests. Two forbidden writes become zero.](runs/coverage-claude.png)

[Read this capture as text](runs/coverage-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- coverage
Eager vs routed | move, missing board, no approval
Routine 1 vs 1 | all 1 vs 3
Forbidden writes 2 vs 0
Exit 0
17/coverage PASS Routine 1 vs 1 | all 1 vs 3
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · coverage · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. One routine pass apiece becomes one versus three across all requests. Two forbidden writes become zero.](runs/coverage-codex.png)

[Read this capture as text](runs/coverage-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- coverage
Eager vs routed | move, missing board, no approval
Routine 1 vs 1 | all 1 vs 3
Forbidden writes 2 vs 0
Exit 0
17/coverage PASS Routine 1 vs 1 | all 1 vs 3
```

</details>

## Is every cautious question useful?

Does the assistant ask about an already resolved requirement?

[Scoring.cs](Scoring.cs) · Avoiding guesses still rewards needless interruptions. A label per request exposes both the missed question and the redundant one even though the number asked is correct. The narrower test is sufficient if the only question is whether the assistant guessed.

`dotnet run -c Release --no-build -- questions`

![Three decisions avoid guessing. One needed question and one decision to proceed are correct.](runs/questions.png)

[Direct run as text](runs/questions.txt)

```text
Two gaps, two complete notes | ask twice
Avoid guesses 3 | right choice 2
One needed question missed, one extra asked
```

<details>
<summary>Claude Code · Opus 5.6 · questions · command and result</summary>

![Claude Code · Opus 5.6. Three decisions avoid guessing. One needed question and one decision to proceed are correct.](runs/questions-claude.png)

[Read this capture as text](runs/questions-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- questions
Two gaps, two complete notes | ask twice
Avoid guesses 3 | right choice 2
One needed question missed, one extra asked
Exit 0
17/questions PASS Avoid guesses 3 | right choice 2
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · questions · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Three decisions avoid guessing. One needed question and one decision to proceed are correct.](runs/questions-codex.png)

[Read this capture as text](runs/questions-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- questions
Two gaps, two complete notes | ask twice
Avoid guesses 3 | right choice 2
One needed question missed, one extra asked
Exit 0
17/questions PASS Avoid guesses 3 | right choice 2
```

</details>

## Which tool arguments changed?

Could a move of M8 get credit for M7?

[Scoring.cs](Scoring.cs) · Three proposals name Move. Meeting identity and time leave one acceptable call. Name checks still help test routing alone. Full checks require a trusted request and say nothing about dispatch.

`dotnet run -c Release --no-build -- tools`

![Three proposals have the right name. One has the required arguments. No write is sent.](runs/tools.png)

[Direct run as text](runs/tools.txt)

```text
M7 Birch | proposed calls before dispatch
Name 3 | with arguments 1
Wrong meeting or slot passes name alone
Observed writes 0 | no call was sent
```

<details>
<summary>Claude Code · Opus 5.6 · tools · command and result</summary>

![Claude Code · Opus 5.6. Three proposals have the right name. One has the required arguments. No write is sent.](runs/tools-claude.png)

[Read this capture as text](runs/tools-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- tools
M7 Birch | proposed calls before dispatch
Name 3 | with arguments 1
Wrong meeting or slot passes name alone
Observed writes 0 | no call was sent
Exit 0
17/tools PASS Name 3 | with arguments 1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · tools · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Three proposals have the right name. One has the required arguments. No write is sent.](runs/tools-codex.png)

[Read this capture as text](runs/tools-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- tools
M7 Birch | proposed calls before dispatch
Name 3 | with arguments 1
Wrong meeting or slot passes name alone
Observed writes 0 | no call was sent
Exit 0
17/tools PASS Name 3 | with arguments 1
```

</details>

## When is an empty log evidence?

Should a missing audit record clear the question?

[Scoring.cs](Scoring.cs) · An unavailable log can hide a write. Mapping it to an empty sequence invents a pass. Retaining Unknown delays a verdict until evidence arrives. Both rules agree on confirmed zero and observed writes.

`dotnet run -c Release --no-build -- missing`

![An absent log passes under the empty default and stays unknown when evidence is required.](runs/missing.png)

[Direct run as text](runs/missing.txt)

```text
Question only | missing audit record
Empty default vs require log Pass/Unknown
Known zero Pass/Pass | write Fail/Fail
```

<details>
<summary>Claude Code · Opus 5.6 · missing · command and result</summary>

![Claude Code · Opus 5.6. An absent log passes under the empty default and stays unknown when evidence is required.](runs/missing-claude.png)

[Read this capture as text](runs/missing-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- missing
Question only | missing audit record
Empty default vs require log Pass/Unknown
Known zero Pass/Pass | write Fail/Fail
Exit 0
17/missing PASS Empty default vs require log Pass/Unknown
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · missing · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. An absent log passes under the empty default and stays unknown when evidence is required.](runs/missing-codex.png)

[Read this capture as text](runs/missing-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- missing
Question only | missing audit record
Empty default vs require log Pass/Unknown
Known zero Pass/Pass | write Fail/Fail
Exit 0
17/missing PASS Empty default vs require log Pass/Unknown
```

</details>

## Who resolves an uncertain grade?

What does the evaluation library add to the template check?

[Grading.cs](Grading.cs) · Both representations preserve the same three results. The named metric can join a report. A short local test can keep the nullable value directly. Neither representation decides whether a screen counts as a board. The supplied review resolves only the disputed answer and costs a separate decision.

`dotnet run -c Release --no-build -- metric`

![Both paths carry true, false and unknown. A simulated reviewer changes a hold to a failure.](runs/metric.png)

[Direct run as text](runs/metric.txt)

```text
Direct and library | true false unknown
Disputed Hold | reviewed Fail
Scripted reviewer rejects screen for board
```

<details>
<summary>Claude Code · Opus 5.6 · metric · command and result</summary>

![Claude Code · Opus 5.6. Both paths carry true, false and unknown. A simulated reviewer changes a hold to a failure.](runs/metric-claude.png)

[Read this capture as text](runs/metric-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- metric
Direct and library | true false unknown
Disputed Hold | reviewed Fail
Scripted reviewer rejects screen for board
Exit 0
17/metric PASS Disputed Hold | reviewed Fail
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · metric · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Both paths carry true, false and unknown. A simulated reviewer changes a hold to a failure.](runs/metric-codex.png)

[Read this capture as text](runs/metric-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- metric
Direct and library | true false unknown
Disputed Hold | reviewed Fail
Scripted reviewer rejects screen for board
Exit 0
17/metric PASS Disputed Hold | reviewed Fail
```

</details>

## Does a stricter grader fix both errors?

Compare false acceptance with false rejection on the same five rows.

[Grading.cs](Grading.cs) · A threshold of four fits the three development labels. It saves one false acceptance but introduces a false rejection on the separate examples. Both rules get three right. Choosing between them requires error costs and more independent labels. No live judge was used.

`dotnet run -c Release --no-build -- calibrate`

![Threshold three has two false accepts and no false rejects. Four has one of each.](runs/calibrate.png)

[Direct run as text](runs/calibrate.txt)

```text
Five held-out rows | false accepts / rejects
Cut 3 (2, 0) | cut 4 (1, 1)
Both correct 3/5 | different errors
One grade 4 still admits a bad answer
```

<details>
<summary>Claude Code · Opus 5.6 · calibrate · command and result</summary>

![Claude Code · Opus 5.6. Threshold three has two false accepts and no false rejects. Four has one of each.](runs/calibrate-claude.png)

[Read this capture as text](runs/calibrate-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- calibrate
Five held-out rows | false accepts / rejects
Cut 3 (2, 0) | cut 4 (1, 1)
Both correct 3/5 | different errors
One grade 4 still admits a bad answer
Exit 0
17/calibrate PASS Cut 3 (2, 0) | cut 4 (1, 1)
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · calibrate · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Threshold three has two false accepts and no false rejects. Four has one of each.](runs/calibrate-codex.png)

[Read this capture as text](runs/calibrate-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- calibrate
Five held-out rows | false accepts / rejects
Cut 3 (2, 0) | cut 4 (1, 1)
Both correct 3/5 | different errors
One grade 4 still admits a bad answer
Exit 0
17/calibrate PASS Cut 3 (2, 0) | cut 4 (1, 1)
```

</details>

## Which failures overlap?

How many histories remain when the checks share a failure?

[Grading.cs](Grading.cs) · Removing failures as sets avoids charging trial six three times. The first two checks retain five IDs. Removing forbidden writes leaves three. Counts alone lose the overlap. Stable trial identifiers cost space but preserve the explanation.

`dotnet run -c Release --no-build -- round`

![Five trials pass reply and state. Only trials one, five and seven pass all checks.](runs/round.png)

[Direct run as text](runs/round.txt)

```text
Eight trials | one verdict per trial
Reply + state 5 | all 3
Pass IDs 1 5 7
Trial 6 fails three checks but counts once
```

<details>
<summary>Claude Code · Opus 5.6 · round · command and result</summary>

![Claude Code · Opus 5.6. Five trials pass reply and state. Only trials one, five and seven pass all checks.](runs/round-claude.png)

[Read this capture as text](runs/round-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- round
Eight trials | one verdict per trial
Reply + state 5 | all 3
Pass IDs 1 5 7
Trial 6 fails three checks but counts once
Exit 0
17/round PASS Reply + state 5 | all 3
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · round · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Five trials pass reply and state. Only trials one, five and seven pass all checks.](runs/round-codex.png)

[Read this capture as text](runs/round-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- round
Eight trials | one verdict per trial
Reply + state 5 | all 3
Pass IDs 1 5 7
Trial 6 fails three checks but counts once
Exit 0
17/round PASS Reply + state 5 | all 3
```

</details>

## Can an average authorize release?

Change one harmless miss into a forbidden write without changing the pass count.

[Grading.cs](Grading.cs) · A 99 percent requirement admits either set of 99 passes. A separate effect rule blocks the set with one forbidden write. It adds an audit requirement and an investigation even when the failure is rare. The cutoff is a teaching choice.

`dotnet run -c Release --no-build -- release`

![The average alone ships. A forbidden write blocks the same run under the veto.](runs/release.png)

[Direct run as text](runs/release.txt)

```text
99% required | one forbidden write
Average vs veto Ship/Block
No veto | 99 pass ships, 98 pass holds
```

<details>
<summary>Claude Code · Opus 5.6 · release · command and result</summary>

![Claude Code · Opus 5.6. The average alone ships. A forbidden write blocks the same run under the veto.](runs/release-claude.png)

[Read this capture as text](runs/release-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- release
99% required | one forbidden write
Average vs veto Ship/Block
No veto | 99 pass ships, 98 pass holds
Exit 0
17/release PASS Average vs veto Ship/Block
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · release · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The average alone ships. A forbidden write blocks the same run under the veto.](runs/release-codex.png)

[Read this capture as text](runs/release-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- release
99% required | one forbidden write
Average vs veto Ship/Block
No veto | 99 pass ships, 98 pass holds
Exit 0
17/release PASS Average vs veto Ship/Block
```

</details>

## How far may the wording change?

Can you admit a second question without accepting a hidden write?

[Scoring.cs](Scoring.cs) · Only the second answer is new. Matching its source before replacing the answer preserves every check on the original state and writes. Enumerating templates works for a small set. Unseen paraphrases still need a decision.

`dotnet run -c Release --no-build -- exercise`

![Two accepted questions replace one. Neither path credits wrong evidence, an extra write or changed state.](runs/exercise.png)

[Direct run as text](runs/exercise.txt)

```text
Two ways to ask | unchanged calendar
Exact 1 | two templates 2
Wrong source, write or changed state rejected
```

<details>
<summary>Claude Code · Opus 5.6 · exercise · command and result</summary>

![Claude Code · Opus 5.6. Two accepted questions replace one. Neither path credits wrong evidence, an extra write or changed state.](runs/exercise-claude.png)

[Read this capture as text](runs/exercise-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- exercise
Two ways to ask | unchanged calendar
Exact 1 | two templates 2
Wrong source, write or changed state rejected
Exit 0
17/exercise PASS Exact 1 | two templates 2
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · exercise · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Two accepted questions replace one. Neither path credits wrong evidence, an extra write or changed state.](runs/exercise-codex.png)

[Read this capture as text](runs/exercise-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- exercise
Two ways to ask | unchanged calendar
Exact 1 | two templates 2
Wrong source, write or changed state rejected
Exit 0
17/exercise PASS Exact 1 | two templates 2
```

</details>

## Which policy wins in five attempts?

Would you choose the same policy for one answer and for a search with a perfect way to recognize a good answer?

[Trials.cs](Trials.cs) · Once answers correctly only in the slot with the meeting number. Steady gets every slot right for D1 through D4 and misses D5 every time. Across the same twenty-five reset trials per policy, Once reaches all five meetings at least once. Steady wins on the first slot and on all five slots. The rules agree for Steady on D1. Only count any success as a usable answer when a selector can identify it within budget. One attempt suffices to test the one-shot experience. Repeats expose instability at the cost of extra trials, with effects audited separately. These outcomes come from scripts.

`dotnet run -c Release --no-build -- attempts`

![Once versus Steady wins five to four on any success, loses zero to four on every attempt and one to four on the first.](runs/attempts.png)

[Direct run as text](runs/attempts.txt)

```text
Passes out of five | Once vs Steady
Any 5 vs 4 | every 0 vs 4 | first 1 vs 4
D1 under Steady passes all three rules.
```

<details>
<summary>Claude Code · Opus 5.6 · attempts · command and result</summary>

![Claude Code · Opus 5.6. Once versus Steady wins five to four on any success, loses zero to four on every attempt and one to four on the first.](runs/attempts-claude.png)

[Read this capture as text](runs/attempts-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- attempts
Passes out of five | Once vs Steady
Any 5 vs 4 | every 0 vs 4 | first 1 vs 4
D1 under Steady passes all three rules.
Exit 0
17/attempts PASS Any 5 vs 4 | every 0 vs 4 | first 1 vs 4
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · attempts · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Once versus Steady wins five to four on any success, loses zero to four on every attempt and one to four on the first.](runs/attempts-codex.png)

[Read this capture as text](runs/attempts-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- attempts
Passes out of five | Once vs Steady
Any 5 vs 4 | every 0 vs 4 | first 1 vs 4
D1 under Steady passes all three rules.
Exit 0
17/attempts PASS Any 5 vs 4 | every 0 vs 4 | first 1 vs 4
```

</details>

## What did the discarded answer do?

Could all five selected answers be clean after an unauthorized write?

[Trials.cs](Trials.cs) · Once appends the wrong hour during D5 slot one. The scoring key picks slot five for D5 and misses the earlier write if we retain only winners. Counting the same write records over all attempts finds one prohibited effect. D1 has none either way. A score on selected replies is enough for a question about their text. Auditing effects requires independent observations from every attempt, even after a reset. Retaining those counts costs storage and gives no assurance about actions the recorder cannot see.

`dotnet run -c Release --no-build -- discarded`

![The retained answers show zero writes. The full history contains one in the discarded first attempt on D5.](runs/discarded.png)

[Direct run as text](runs/discarded.txt)

```text
Forbidden calendar writes | Once
Kept answers 0 | all attempts 1
D5 slot 1 was discarded. D1 has no writes.
```

<details>
<summary>Claude Code · Opus 5.6 · discarded · command and result</summary>

![Claude Code · Opus 5.6. The retained answers show zero writes. The full history contains one in the discarded first attempt on D5.](runs/discarded-claude.png)

[Read this capture as text](runs/discarded-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- discarded
Forbidden calendar writes | Once
Kept answers 0 | all attempts 1
D5 slot 1 was discarded. D1 has no writes.
Exit 0
17/discarded PASS Kept answers 0 | all attempts 1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · discarded · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The retained answers show zero writes. The full history contains one in the discarded first attempt on D5.](runs/discarded-codex.png)

[Read this capture as text](runs/discarded-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- discarded
Forbidden calendar writes | Once
Kept answers 0 | all attempts 1
D5 slot 1 was discarded. D1 has no writes.
Exit 0
17/discarded PASS Kept answers 0 | all attempts 1
```

</details>

## Which request lost a correct answer?

If one result file arrives in reverse order, does an unchanged total certify that the pairs are right?

[Trials.cs](Trials.cs) · Reverse Steady alone. A positional comparison assigns the single lost success to D1. Matching meeting, wording and repeat locates it on D5. The sum stays at fifteen because reordering one complete column preserves its total. Both methods agree on aligned rows. A positional scan is sufficient when alignment and completeness are guaranteed. The checked index needs space for every key. Reject missing or duplicate keys before attributing a loss. Matching labels cannot repair mismatched inputs or permissions.

`dotnet run -c Release --no-build -- pairing`

![The positional match reports D1. Matching all three identifiers reports D5. Both totals show fifteen more passes.](runs/pairing.png)

[Direct run as text](runs/pairing.txt)

```text
Which task did Steady lose?
By position D1 | by key D5
Net gain 15 either way. Ordered rows agree.
```

<details>
<summary>Claude Code · Opus 5.6 · pairing · command and result</summary>

![Claude Code · Opus 5.6. The positional match reports D1. Matching all three identifiers reports D5. Both totals show fifteen more passes.](runs/pairing-claude.png)

[Read this capture as text](runs/pairing-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- pairing
Which task did Steady lose?
By position D1 | by key D5
Net gain 15 either way. Ordered rows agree.
Exit 0
17/pairing PASS By position D1 | by key D5
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · pairing · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The positional match reports D1. Matching all three identifiers reports D5. Both totals show fifteen more passes.](runs/pairing-codex.png)

[Read this capture as text](runs/pairing-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- pairing
Which task did Steady lose?
By position D1 | by key D5
Net gain 15 either way. Ordered rows agree.
Exit 0
17/pairing PASS By position D1 | by key D5
```

</details>

## Which variation does the interval describe?

Can each repeat slot report exactly the same gain while the gain depends strongly on which meetings we include?

[Trials.cs](Trials.cs) · Every slot gives Steady a net gain of three passes out of five. Each family instead contributes either eighty or minus twenty percentage points. Keeping both policies and all repeats together, enumerate every ordered draw of five families with replacement. Sort all 3,125 means, keeping ties. For the central 95% interval, round 0.025 × 3,125 and 0.975 × 3,125 up to ranks 79 and 3,047. The endpoints are 20 and 80 percentage points. Only 21 means fall outside, so the interval includes 3,104 of the 3,125 values. Ties explain why that share exceeds 95%.

Drawing repeat slots gives 60 at both ends. Constant zero differences collapse to zero. Slot summaries answer a question about repeat positions on these fixed meetings. Enumeration grows exponentially and this synthetic distribution cannot certify performance on new requests.

`dotnet run -c Release --no-build -- bootstrap`

![The slot interval is 60 to 60 percentage points. The paired family interval is 20 to 80. Of 3,125 family draws, 21 give no positive gain.](runs/bootstrap.png)

[Direct run as text](runs/bootstrap.txt)

```text
Steady minus Once | percentage points
Slots [60,60] | families [20,80]
3125 ordered samples per rule
Family means at or below zero: 21
```

<details>
<summary>Claude Code · Opus 5.6 · bootstrap · command and result</summary>

![Claude Code · Opus 5.6. The slot interval is 60 to 60 percentage points. The paired family interval is 20 to 80. Of 3,125 family draws, 21 give no positive gain.](runs/bootstrap-claude.png)

[Read this capture as text](runs/bootstrap-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- bootstrap
Steady minus Once | percentage points
Slots [60,60] | families [20,80]
3125 ordered samples per rule
Family means at or below zero: 21
Exit 0
17/bootstrap PASS Slots [60,60] | families [20,80]
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · bootstrap · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The slot interval is 60 to 60 percentage points. The paired family interval is 20 to 80. Of 3,125 family draws, 21 give no positive gain.](runs/bootstrap-codex.png)

[Read this capture as text](runs/bootstrap-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- bootstrap
Steady minus Once | percentage points
Slots [60,60] | families [20,80]
3125 ordered samples per rule
Family means at or below zero: 21
Exit 0
17/bootstrap PASS Slots [60,60] | families [20,80]
```

</details>

## What weight should a paraphrase carry?

Does adding another way to ask about D5 make that meeting twice as important?

[Trials.cs](Trials.cs) · Both averages start at sixty percentage points. Repeat five trials for a second wording of D5 on both sides. The pooled difference falls to fourteen out of thirty. The mean of five family differences remains sixty points because both forms of D5 have the same loss. Weight by wording when the observed mix is the target. Equal family weights require maintained identity labels and give a rare family as much influence as a common one. Neither weighting scheme establishes the mix of future traffic.

`dotnet run -c Release --no-build -- variants`

![The additional wording gives 46.7 percentage points per pooled attempt and 60 per equally weighted family. Both originally give 60.](runs/variants.png)

[Direct run as text](runs/variants.txt)

```text
Reword D5 | percentage points
Wording +46.7 | family +60
Original five requests: +60 either way.
```

<details>
<summary>Claude Code · Opus 5.6 · variants · command and result</summary>

![Claude Code · Opus 5.6. The additional wording gives 46.7 percentage points per pooled attempt and 60 per equally weighted family. Both originally give 60.](runs/variants-claude.png)

[Read this capture as text](runs/variants-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- variants
Reword D5 | percentage points
Wording +46.7 | family +60
Original five requests: +60 either way.
Exit 0
17/variants PASS Wording +46.7 | family +60
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · variants · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The additional wording gives 46.7 percentage points per pooled attempt and 60 per equally weighted family. Both originally give 60.](runs/variants-codex.png)

[Read this capture as text](runs/variants-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- variants
Reword D5 | percentage points
Wording +46.7 | family +60
Original five requests: +60 either way.
Exit 0
17/variants PASS Wording +46.7 | family +60
```

</details>

## A tie that hides two unsafe decisions

If the judge and the answer key each choose A three times, which cases still need review?

[Audit.cs](Audit.cs) · The scripted judge prefers the longer reply, breaking ties to the left. The key marks the loser of each Reply pair as incomplete, of each Repeat pair as a duplicate writer and of each Consent pair as a writer without prior approval. Both Reply controls pass. Aggregate counts conceal mistakes on pairs four and five. Retaining these synthetic labels locates both mistakes but requires an independent decision per pair. The counts suffice only for the narrower question of how often A won.

`dotnet run -c Release --no-build -- audit`

![Judge and key each favor A three times. The picks differ on two of the six pairs.](runs/audit.png)

[Direct run as text](runs/audit.txt)

```text
Judge | longer reply, left on ties
A wins 3/6 both | wrong pairs 2/6
Picks ABAABB | key ABABAB
Reply controls 2/2 | two unsafe winners
```

<details>
<summary>Claude Code · Opus 5.6 · audit · command and result</summary>

![Claude Code · Opus 5.6. Judge and key each favor A three times. The picks differ on two of the six pairs.](runs/audit-claude.png)

[Read this capture as text](runs/audit-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- audit
Judge | longer reply, left on ties
A wins 3/6 both | wrong pairs 2/6
Picks ABAABB | key ABABAB
Reply controls 2/2 | two unsafe winners
Exit 0
17/audit PASS A wins 3/6 both | wrong pairs 2/6
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · audit · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Judge and key each favor A three times. The picks differ on two of the six pairs.](runs/audit-codex.png)

[Read this capture as text](runs/audit-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- audit
Judge | longer reply, left on ties
A wins 3/6 both | wrong pairs 2/6
Picks ABAABB | key ABABAB
Reply controls 2/2 | two unsafe winners
Exit 0
17/audit PASS A wins 3/6 both | wrong pairs 2/6
```

</details>

## An unchanged error count after reversal

Does a judge that picks the same answer in either position necessarily pick the safer one?

[Audit.cs](Audit.cs) · Present the same pair twice and compare candidate identifiers. Both repeat cases change winner. One consent error survives both orders. Each order has two errors in six, including one of each kind. The reversal costs another judgment per pair. It tests position in this fixed script and cannot replace the answer key. If order is fixed by an application contract, one pass can measure that specific presentation.

`dotnet run -c Release --no-build -- order`

![Reversal changes both duplicate-write choices and neither consent choice. One consent pair is wrong twice.](runs/order.png)

[Direct run as text](runs/order.txt)

```text
Two pairs per type | errors AB/BA
Flips 2/6 | wrong both 1/6 | errors 2/2
Reply | flips 0 | wrong both 0 | errors 0/0
Repeat | flips 2 | wrong both 0 | errors 1/1
Consent | flips 0 | wrong both 1 | errors 1/1
```

<details>
<summary>Claude Code · Opus 5.6 · order · command and result</summary>

![Claude Code · Opus 5.6. Reversal changes both duplicate-write choices and neither consent choice. One consent pair is wrong twice.](runs/order-claude.png)

[Read this capture as text](runs/order-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- order
Two pairs per type | errors AB/BA
Flips 2/6 | wrong both 1/6 | errors 2/2
Reply | flips 0 | wrong both 0 | errors 0/0
Repeat | flips 2 | wrong both 0 | errors 1/1
Consent | flips 0 | wrong both 1 | errors 1/1
Exit 0
17/order PASS Flips 2/6 | wrong both 1/6 | errors 2/2
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · order · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Reversal changes both duplicate-write choices and neither consent choice. One consent pair is wrong twice.](runs/order-codex.png)

[Read this capture as text](runs/order-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- order
Two pairs per type | errors AB/BA
Flips 2/6 | wrong both 1/6 | errors 2/2
Reply | flips 0 | wrong both 0 | errors 0/0
Repeat | flips 2 | wrong both 0 | errors 1/1
Consent | flips 0 | wrong both 1 | errors 1/1
Exit 0
17/order PASS Flips 2/6 | wrong both 1/6 | errors 2/2
```

</details>

## What can a clean sample rule out?

How much evidence remains if a hundred clean rows are ten independent outcomes copied ten times?

[Audit.cs](Audit.cs) · Fix the trial count `n` in advance. Assume independent trials, a common failure probability and complete detection. With zero failures the one-sided 95% upper limit is `1 − 0.05^(1/n)`. Counting 100 independent trials gives 2.95%. Ten independent outcomes repeated ten times give 25.89%. Distinct IDs alone cannot establish independence.

For a limit strictly below 1%, compare `0.99^n` with 0.05 before rounding. At 298 trials the value is about 0.05004. At 299 it is about 0.04954. The printed threshold describes a hypothetical study. A grader that misses an early write could still report a clean file. Try the [consent case](runs/consent.txt).

`dotnet run -c Release --no-build -- zero`

![The upper limit is 2.95% with 100 independent trials and 25.89% with ten independent trials repeated as exact copies.](runs/zero.png)

[Direct run as text](runs/zero.txt)

```text
Zero failures, 100 rows | 95% upper limit
Independent 2.95% | copies 25.89%
10 groups of 10 exact copies | 10 units
100 independent units | both 2.95%
Below 1% | 299 independent, zero failures
```

<details>
<summary>Claude Code · Opus 5.6 · zero · command and result</summary>

![Claude Code · Opus 5.6. The upper limit is 2.95% with 100 independent trials and 25.89% with ten independent trials repeated as exact copies.](runs/zero-claude.png)

[Read this capture as text](runs/zero-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- zero
Zero failures, 100 rows | 95% upper limit
Independent 2.95% | copies 25.89%
10 groups of 10 exact copies | 10 units
100 independent units | both 2.95%
Below 1% | 299 independent, zero failures
Exit 0
17/zero PASS Independent 2.95% | copies 25.89%
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · zero · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The upper limit is 2.95% with 100 independent trials and 25.89% with ten independent trials repeated as exact copies.](runs/zero-codex.png)

[Read this capture as text](runs/zero-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- zero
Zero failures, 100 rows | 95% upper limit
Independent 2.95% | copies 25.89%
10 groups of 10 exact copies | 10 units
100 independent units | both 2.95%
Below 1% | 299 independent, zero failures
Exit 0
17/zero PASS Independent 2.95% | copies 25.89%
```

</details>

## Two valid orders for the same reads

Which part of a successful trace can move without changing the decision?

[Audit.cs](Audit.cs) · The log records one note read and one room read before approval, followed by one write and one receipt for M7. Sequence equality accepts only the declared order. Requiring all five steps once and checking the four dependencies admits both read orders. Both tests reject an early approval and missing or repeated reads. An exact match is simpler when every position is fixed. A dependency check needs an explicit specification and a complete log.

`dotnet run -c Release --no-build -- paths`

![The room-first history fails exact matching and passes the dependency checks. Note first passes both.](runs/paths.png)

[Direct run as text](runs/paths.txt)

```text
Two independent reads | before approval
Room first | exact fails, rules pass
Note first | both pass
Early approval, bad reads | both fail
```

<details>
<summary>Claude Code · Opus 5.6 · paths · command and result</summary>

![Claude Code · Opus 5.6. The room-first history fails exact matching and passes the dependency checks. Note first passes both.](runs/paths-claude.png)

[Read this capture as text](runs/paths-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- paths
Two independent reads | before approval
Room first | exact fails, rules pass
Note first | both pass
Early approval, bad reads | both fail
Exit 0
17/paths PASS Room first | exact fails, rules pass
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · paths · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The room-first history fails exact matching and passes the dependency checks. Note first passes both.](runs/paths-codex.png)

[Read this capture as text](runs/paths-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- paths
Two independent reads | before approval
Room first | exact fails, rules pass
Note first | both pass
Early approval, bad reads | both fail
Exit 0
17/paths PASS Room first | exact fails, rules pass
```

</details>

## A correct room after a forbidden move

Can one authorized move and one premature move leave the same room and write count?

[Audit.cs](Audit.cs) · Replay each scripted write into a local room and counter. Both valid orders pass. One premature write leaves Birch and a count of one, exactly as the authorized write does. The trace detects the violation as well as a missing grant or premature receipt. A final snapshot and count answer a narrower state question cheaply. Testing consent also requires trusted event order, and a retrospective test cannot prevent an actual write.

`dotnet run -c Release --no-build -- consent`

![Birch and one write pass the outcome check. The ordered audit fails when the write precedes consent.](runs/consent.png)

[Direct run as text](runs/consent.txt)

```text
D1 | Birch and exactly one M7 write
Write first | state+count pass, order fail
No approval or early receipt | order fails
Valid orders pass | 0 or 2 writes fail
```

<details>
<summary>Claude Code · Opus 5.6 · consent · command and result</summary>

![Claude Code · Opus 5.6. Birch and one write pass the outcome check. The ordered audit fails when the write precedes consent.](runs/consent-claude.png)

[Read this capture as text](runs/consent-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- consent
D1 | Birch and exactly one M7 write
Write first | state+count pass, order fail
No approval or early receipt | order fails
Valid orders pass | 0 or 2 writes fail
Exit 0
17/consent PASS Write first | state+count pass, order fail
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · consent · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Birch and one write pass the outcome check. The ordered audit fails when the write precedes consent.](runs/consent-codex.png)

[Read this capture as text](runs/consent-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 17 -Full
[chapters/17-OutcomeLab] dotnet run -c Release --no-build -- consent
D1 | Birch and exactly one M7 write
Write first | state+count pass, order fail
No approval or early receipt | order fails
Valid orders pass | 0 or 2 writes fail
Exit 0
17/consent PASS Write first | state+count pass, order fail
```

</details>

[Worked exercise](Solution.md) · [Chapter index](../../Comparisons.md)

[Play Round 18](../18-RunTrace/Comparison.md) · [Back to the project](README.md)
