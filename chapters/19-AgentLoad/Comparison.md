# Who pays for the failed attempts?

Both routes spend 0.24 credits on two correct answers. Predict the unit cost before you open the bill for the third request.

[Chapter 19 project](README.md) · [Worked solution](Solution.md) · [Scoring rules](../../Contest.md)

## Claude Code vs. ChatGPT Codex · Round 19

Can the larger bill buy a lower cost per success? Try the separate six-task contest before opening the scores.

**Play before looking.** Costs in cents for six tasks on route X are 5, 8, 13, 8, 5, 9. Four succeed. Route Y spends 55 cents across six tasks and five succeed. Include all charges. Which is cheaper per success (A X, B Y)? Give the cheaper cost in cents per success.

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| B 11 | B 11 | B 11 |

X spends 48 cents for four successes. Y spends 55 for five. The larger bill buys a lower cost per correct task.

Claude Code has 20 of 20 points. ChatGPT Codex has 20 of 20 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>

## Reproduce the checks

The [project guide](README.md) covers setup, reset and the complete suite. Each run reconstructs the same small workloads in memory. The prices, service times, usage records and outcomes are fictional. No model or paid service supplies them.

The [tested project](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/1b00fe91e8a853ae7565ca6a55c580aaece18724/chapters/19-AgentLoad) ran on Windows x64 with SDK 11.0.101, C# 15, net11.0, .NET 11.0.1 and PowerShell 7.7.0. We used the Release build throughout.

### Read the paired results

[Model identifiers and limits](../../AgentRuns.md#what-the-model-labels-establish) · [All comparisons](../../Comparisons.md)

Claude Code ‒ Opus 5.6 (client 2.1.335) and ChatGPT Codex ‒ GPT-6.3 Astra (client 0.180.0-alpha.5.1) each ran the same chapter command. Both requested high effort. The Claude Code initialization, replies and usage record identified `claude-opus-5-6`. The saved Codex turn and thread identified `gpt-6.3-astra` with high effort. Claude Code also emitted a model recognition warning. An automatic authentication retry succeeded before the command ran. Codex flagged the older effort option. These labels do not establish equal computing budgets. [How to verify a run](../../AgentRuns.md).

The Windows viewer displays each client’s recorded command result. The panels show ten opening and ten advanced cases from one command per client. Open a case for both complete extracts and the independent direct result. A pass means the program reproduced the expected result, including the cases where a shortcut gives the wrong answer. It earns no prediction points. Round 19 uses the original blind answers. Check the total charge and the number of correct tasks separately. If a summary disagrees, check the command and exit status, then locate the first different line in the full result.

![Both clients show the ten checks from the incomplete bill through the extra attempt.](runs/paired.png)

[Read the first ten paired checks](runs/paired.txt)

![Both clients show the ten checks on routing, selective escalation and estimating a different policy.](runs/paired-advanced.png)

[Read the advanced checks](runs/paired-advanced.txt)

## Whose calls go missing?

A and B succeed on both routes. Each pair costs 0.24 credits. Can the choice of route still matter?

[Billing.cs](Billing.cs) · The same three submissions generate four calls on each route. Filtering on success hides two calls for C on Fixed and one on Adaptive. Include them and the extra 0.12 spent on Fixed contributes 0.06 per correct task. When all labels are correct, filtering changes nothing. The route comparison uses assigned histories. Only the accounting switch holds each history fixed.

`dotnet run -c Release --no-build`

![The incomplete bill ties at 0.12. The full bill gives 0.24 and 0.18 per correct task.](runs/default.png)

[Direct run as text](runs/default.txt)

```text
Fictional credits | fixed then adaptive
Per correct | omit 0.12 0.12 | all 0.24 0.18
Total 0.48 0.36 | calls 4 4
Correct 2 2 | max ms 110 90
```

<details>
<summary>Claude Code · Opus 5.6 · default · command and result</summary>

![Claude Code · Opus 5.6. The incomplete bill ties at 0.12. The full bill gives 0.24 and 0.18 per correct task.](runs/default-claude.png)

[Read this capture as text](runs/default-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build
Fictional credits | fixed then adaptive
Per correct | omit 0.12 0.12 | all 0.24 0.18
Total 0.48 0.36 | calls 4 4
Correct 2 2 | max ms 110 90
Exit 0
19/default PASS Per correct | omit 0.12 0.12 | all 0.24 0.18
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · default · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The incomplete bill ties at 0.12. The full bill gives 0.24 and 0.18 per correct task.](runs/default-codex.png)

[Read this capture as text](runs/default-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build
Fictional credits | fixed then adaptive
Per correct | omit 0.12 0.12 | all 0.24 0.18
Total 0.48 0.36 | calls 4 4
Correct 2 2 | max ms 110 90
Exit 0
19/default PASS Per correct | omit 0.12 0.12 | all 0.24 0.18
```

</details>

## Three rows, two distinct requests

What if a second copy of B replaces C?

[Billing.cs](Billing.cs) · Row counts still agree. Require distinct offered identifiers, the same number of results and the same set of keys. Together those conditions leave exactly one result per offer. Reordering B and A still works. Matching identifiers alone says nothing about equal payloads or scoring rules.

`dotnet run -c Release --no-build -- workload`

![A count accepts ABB, the key check rejects it and both accept BAC.](runs/workload.png)

[Direct run as text](runs/workload.txt)

```text
ABC vs ABB | equal row counts
Accept ABB | count True | keys False
Reordered BAC | both accept
```

<details>
<summary>Claude Code · Opus 5.6 · workload · command and result</summary>

![Claude Code · Opus 5.6. A count accepts ABB, the key check rejects it and both accept BAC.](runs/workload-claude.png)

[Read this capture as text](runs/workload-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- workload
ABC vs ABB | equal row counts
Accept ABB | count True | keys False
Reordered BAC | both accept
Exit 0
19/workload PASS Accept ABB | count True | keys False
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · workload · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. A count accepts ABB, the key check rejects it and both accept BAC.](runs/workload-codex.png)

[Read this capture as text](runs/workload-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- workload
ABC vs ABB | equal row counts
Accept ABB | count True | keys False
Reordered BAC | both accept
Exit 0
19/workload PASS Accept ABB | count True | keys False
```

</details>

## When the cache hit is already in the input

How much of the reported input should attract the full price?

[Billing.cs](Billing.cs) · Here 60 of 100 tokens are cached. Charge 40 at the fresh rate, 60 at a quarter of that rate, 10 output tokens at twice the fresh rate and one read at 0.01. Ignoring the split overstates the bill by 0.045. A second read adds 0.01. With no hits both methods agree.

`dotnet run -c Release --no-build -- usage`

![Flat charge 0.130 versus split charge 0.085 and 0.095 with two reads.](runs/usage.png)

[Direct run as text](runs/usage.txt)

```text
100 input | 60 cached | 10 output | one read
Flat 0.130 | split 0.085 | two reads 0.095
11 cached out of 10 rejected
```

<details>
<summary>Claude Code · Opus 5.6 · usage · command and result</summary>

![Claude Code · Opus 5.6. Flat charge 0.130 versus split charge 0.085 and 0.095 with two reads.](runs/usage-claude.png)

[Read this capture as text](runs/usage-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- usage
100 input | 60 cached | 10 output | one read
Flat 0.130 | split 0.085 | two reads 0.095
11 cached out of 10 rejected
Exit 0
19/usage PASS Flat 0.130 | split 0.085 | two reads 0.095
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · usage · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Flat charge 0.130 versus split charge 0.085 and 0.095 with two reads.](runs/usage-codex.png)

[Read this capture as text](runs/usage-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- usage
100 input | 60 cached | 10 output | one read
Flat 0.130 | split 0.085 | two reads 0.095
11 cached out of 10 rejected
Exit 0
19/usage PASS Flat 0.130 | split 0.085 | two reads 0.095
```

</details>

## The statement disagrees

Can identical usage lead to two different charges?

[Billing.cs](Billing.cs) · The estimate matches statement one. Applying the second agreement’s fresh rate of 0.80 per thousand changes only the 100 input tokens. The 0.02 residual disappears. A matching amount alone cannot identify a contract. The two rates and statements here are invented.

`dotnet run -c Release --no-build -- rates`

![The estimate of 0.12 exceeds the second statement by 0.02. Repricing gives 0.10.](runs/rates.png)

[Direct run as text](runs/rates.txt)

```text
Estimate 0.12 | first statement matches
Second 0.10 | gap 0.02
Repriced 0.10 | invented rates
```

<details>
<summary>Claude Code · Opus 5.6 · rates · command and result</summary>

![Claude Code · Opus 5.6. The estimate of 0.12 exceeds the second statement by 0.02. Repricing gives 0.10.](runs/rates-claude.png)

[Read this capture as text](runs/rates-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- rates
Estimate 0.12 | first statement matches
Second 0.10 | gap 0.02
Repriced 0.10 | invented rates
Exit 0
19/rates PASS Second 0.10 | gap 0.02
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · rates · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The estimate of 0.12 exceeds the second statement by 0.02. Repricing gives 0.10.](runs/rates-codex.png)

[Read this capture as text](runs/rates-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- rates
Estimate 0.12 | first statement matches
Second 0.10 | gap 0.02
Repriced 0.10 | invented rates
Exit 0
19/rates PASS Second 0.10 | gap 0.02
```

</details>

## The two people who saw no token

What does an eight millisecond 95th percentile exclude?

[Billing.cs](Billing.cs) · Subtract arrival from each end timestamp before sorting. The organizer who left waited 78 − 18 = 60 ms. The timeout lasted 109 − 19 = 90 ms. With 20 arrivals the 95th percentile is the nineteenth wait, 60 ms. Restricting the list to 18 successes selects their longest wait, 8 ms. Only those 18 saw a first token, each after 3 ms. Report that count beside the first-token delay.

`dotnet run -c Release --no-build -- latency`

![First response at 3 ms for 18 of 20. End p95 moves from 8 to 60 ms including all outcomes.](runs/latency.png)

[Direct run as text](runs/latency.txt)

```text
First ms 3 for 18/20 | two absent
End p95 ms | successes 8 | all 60
20 offered | rank 19 | max 90 ms
```

<details>
<summary>Claude Code · Opus 5.6 · latency · command and result</summary>

![Claude Code · Opus 5.6. First response at 3 ms for 18 of 20. End p95 moves from 8 to 60 ms including all outcomes.](runs/latency-claude.png)

[Read this capture as text](runs/latency-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- latency
First ms 3 for 18/20 | two absent
End p95 ms | successes 8 | all 60
20 offered | rank 19 | max 90 ms
Exit 0
19/latency PASS End p95 ms | successes 8 | all 60
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · latency · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. First response at 3 ms for 18 of 20. End p95 moves from 8 to 60 ms including all outcomes.](runs/latency-codex.png)

[Read this capture as text](runs/latency-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- latency
First ms 3 for 18/20 | two absent
End p95 ms | successes 8 | all 60
20 offered | rank 19 | max 90 ms
Exit 0
19/latency PASS End p95 ms | successes 8 | all 60
```

</details>

## One seat in the waiting room

How did the longest wait fall when the worker got no faster?

[Billing.cs](Billing.cs) · One task starts immediately. Two can wait on the open channel. Only one can wait on the bounded channel, so the last immediate write fails. Every admitted task still takes ten assigned milliseconds. With two submissions both channels admit everyone. Report refusals alongside the wait.

`dotnet run -c Release --no-build -- queue`

![Three versus two finish. One refusal reduces the maximum admitted wait from 20 to 10 ms.](runs/queue.png)

[Direct run as text](runs/queue.txt)

```text
Three at zero | one worker | one waiting slot
Done 3 vs 2 | refused 0 vs 1
Longest admitted wait 20 vs 10 ms
```

<details>
<summary>Claude Code · Opus 5.6 · queue · command and result</summary>

![Claude Code · Opus 5.6. Three versus two finish. One refusal reduces the maximum admitted wait from 20 to 10 ms.](runs/queue-claude.png)

[Read this capture as text](runs/queue-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- queue
Three at zero | one worker | one waiting slot
Done 3 vs 2 | refused 0 vs 1
Longest admitted wait 20 vs 10 ms
Exit 0
19/queue PASS Done 3 vs 2 | refused 0 vs 1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · queue · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Three versus two finish. One refusal reduces the maximum admitted wait from 20 to 10 ms.](runs/queue-codex.png)

[Read this capture as text](runs/queue-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- queue
Three at zero | one worker | one waiting slot
Done 3 vs 2 | refused 0 vs 1
Longest admitted wait 20 vs 10 ms
Exit 0
19/queue PASS Done 3 vs 2 | refused 0 vs 1
```

</details>

## Whose retry budget is it?

Two outer attempts each allow three inner attempts. Where does a shared limit hurt?

[Billing.cs](Billing.cs) · In an outage the shared cap saves three calls. Recovery on the second read works either way. Recovery on the fourth read is lost under the cap. These operations are reads, with no delays or external writes. The cap is a choice about acceptable failures as well as load.

`dotnet run -c Release --no-build -- retries`

![An outage uses six calls versus three. Only the looser policy reaches the fourth call.](runs/retries.png)

[Direct run as text](runs/retries.txt)

```text
Read only | two layers allow 2 x 3 attempts
Outage | separate 6 | shared 3
Recovery on call 4 | success vs exhausted
```

<details>
<summary>Claude Code · Opus 5.6 · retries · command and result</summary>

![Claude Code · Opus 5.6. An outage uses six calls versus three. Only the looser policy reaches the fourth call.](runs/retries-claude.png)

[Read this capture as text](runs/retries-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- retries
Read only | two layers allow 2 x 3 attempts
Outage | separate 6 | shared 3
Recovery on call 4 | success vs exhausted
Exit 0
19/retries PASS Outage | separate 6 | shared 3
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · retries · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. An outage uses six calls versus three. Only the looser policy reaches the fourth call.](runs/retries-codex.png)

[Read this capture as text](runs/retries-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- retries
Read only | two layers allow 2 x 3 attempts
Outage | separate 6 | shared 3
Recovery on call 4 | success vs exhausted
Exit 0
19/retries PASS Outage | separate 6 | shared 3
```

</details>

## The denominator disappears

What price would a report display after every request timed out?

[Billing.cs](Billing.cs) · Clamping the count to one agrees with division when at least one answer is correct. At zero it fabricates a finite unit price. Keep the 0.48 total and the zero count and return a missing ratio. This distinguishes a failed run from free work.

`dotnet run -c Release --no-build -- zero`

![The clamp prints 0.48 per success when there are none. The nullable result is undefined.](runs/zero.png)

[Direct run as text](runs/zero.txt)

```text
No successes | spent 0.48
Clamp 0.48 | per correct undefined
```

<details>
<summary>Claude Code · Opus 5.6 · zero · command and result</summary>

![Claude Code · Opus 5.6. The clamp prints 0.48 per success when there are none. The nullable result is undefined.](runs/zero-claude.png)

[Read this capture as text](runs/zero-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- zero
No successes | spent 0.48
Clamp 0.48 | per correct undefined
Exit 0
19/zero PASS Clamp 0.48 | per correct undefined
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · zero · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The clamp prints 0.48 per success when there are none. The nullable result is undefined.](runs/zero-codex.png)

[Read this capture as text](runs/zero-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- zero
No successes | spent 0.48
Clamp 0.48 | per correct undefined
Exit 0
19/zero PASS Clamp 0.48 | per correct undefined
```

</details>

## Round 19 under a different constraint

Which route wins on total spend, and which wins on cents per success?

[Billing.cs](Billing.cs) · X spends 48 cents and succeeds four times. Y spends 55 and succeeds five times. Dividing gives 12 versus 11. With four successes on each side the lower total would also win on unit cost. The contest uses these cents separately from the fictional credit schedule.

`dotnet run -c Release --no-build -- round`

![X spends less in total. Y wins per success at 11 cents, answer B.](runs/round.png)

[Direct run as text](runs/round.txt)

```text
Total cents | X 48 | Y 55
Per success | X 12 | Y 11 | B 11
```

<details>
<summary>Claude Code · Opus 5.6 · round · command and result</summary>

![Claude Code · Opus 5.6. X spends less in total. Y wins per success at 11 cents, answer B.](runs/round-claude.png)

[Read this capture as text](runs/round-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- round
Total cents | X 48 | Y 55
Per success | X 12 | Y 11 | B 11
Exit 0
19/round PASS Per success | X 12 | Y 11 | B 11
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · round · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. X spends less in total. Y wins per success at 11 cents, answer B.](runs/round-codex.png)

[Read this capture as text](runs/round-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- round
Total cents | X 48 | Y 55
Per success | X 12 | Y 11 | B 11
Exit 0
19/round PASS Per success | X 12 | Y 11 | B 11
```

</details>

## A fifth call that buys no answer

Add a third attempt to C on Fixed. What changes if its deadline and outcome stay the same?

[Billing.cs](Billing.cs) · The new call adds 0.12 to the bill and 0.06 per correct task. Removing failed work entirely still shows 0.12 per success. The unchanged maximum follows from the stipulated end time. The example makes no prediction about the duration of a real retry.

`dotnet run -c Release --no-build -- exercise`

![Five calls cost 0.60 or 0.30 per correct task. Eliminating successes leaves the ratio undefined.](runs/exercise.png)

[Direct run as text](runs/exercise.txt)

```text
Calls 4 to 5 | max 110 ms
Total 0.60 | per correct 0.30 | none undefined
Omit failures | still 0.12 per correct
```

<details>
<summary>Claude Code · Opus 5.6 · exercise · command and result</summary>

![Claude Code · Opus 5.6. Five calls cost 0.60 or 0.30 per correct task. Eliminating successes leaves the ratio undefined.](runs/exercise-claude.png)

[Read this capture as text](runs/exercise-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- exercise
Calls 4 to 5 | max 110 ms
Total 0.60 | per correct 0.30 | none undefined
Omit failures | still 0.12 per correct
Exit 0
19/exercise PASS Total 0.60 | per correct 0.30 | none undefined
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · exercise · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Five calls cost 0.60 or 0.30 per correct task. Eliminating successes leaves the ratio undefined.](runs/exercise-codex.png)

[Read this capture as text](runs/exercise-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- exercise
Calls 4 to 5 | max 110 ms
Total 0.60 | per correct 0.30 | none undefined
Omit failures | still 0.12 per correct
Exit 0
19/exercise PASS Total 0.60 | per correct 0.30 | none undefined
```

</details>

## Which signal can the router see?

Can a router identify a bad proposal before the answer key arrives?

[Cascade.cs](Cascade.cs) · Two requests produce Oak with two supporting records. The first key says Oak, the second says Birch. An evaluator with both keys would defer only the mistake. A running rule with a cut of two keeps both. Counting agreement is feasible here and still admits a wrong answer. Neither path reads a real calendar.

`dotnet run -c Release --no-build -- signals`

![Both rules keep the first proposal. Only the rule that sees the key rejects the second.](runs/signals.png)

[Direct run as text](runs/signals.txt)

```text
Same draft twice | Oak with support 2
Keep second | hindsight False | observable True
First | both keep
```

<details>
<summary>Claude Code · Opus 5.6 · signals · command and result</summary>

![Claude Code · Opus 5.6. Both rules keep the first proposal. Only the rule that sees the key rejects the second.](runs/signals-claude.png)

[Read this capture as text](runs/signals-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- signals
Same draft twice | Oak with support 2
Keep second | hindsight False | observable True
First | both keep
Exit 0
19/signals PASS Keep second | hindsight False | observable True
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · signals · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Both rules keep the first proposal. Only the rule that sees the key rejects the second.](runs/signals-codex.png)

[Read this capture as text](runs/signals-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- signals
Same draft twice | Oak with support 2
Keep second | hindsight False | observable True
First | both keep
Exit 0
19/signals PASS Keep second | hindsight False | observable True
```

</details>

## How often does the first stage decide?

Which denominator describes the risk of trusting the first stage?

[Cascade.cs](Cascade.cs) · At a cut of two the first stage decides four of eight requests. One mistake accounts for one eighth of the incoming work and one quarter of its own decisions. The other four still need a second stage. Keeping all eight makes the two denominators coincide and hides the distinction.

`dotnet run -c Release --no-build -- coverage`

![Four requests stay and four go on. The same early error counts as 1/8 of arrivals and 1/4 of early decisions.](runs/coverage.png)

[Direct run as text](runs/coverage.txt)

```text
Keep 4/8 | defer 4
Early errors | offered 1/8 | kept 1/4
Keep all | both 4/8
```

<details>
<summary>Claude Code · Opus 5.6 · coverage · command and result</summary>

![Claude Code · Opus 5.6. Four requests stay and four go on. The same early error counts as 1/8 of arrivals and 1/4 of early decisions.](runs/coverage-claude.png)

[Read this capture as text](runs/coverage-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- coverage
Keep 4/8 | defer 4
Early errors | offered 1/8 | kept 1/4
Keep all | both 4/8
Exit 0
19/coverage PASS Early errors | offered 1/8 | kept 1/4
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · coverage · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Four requests stay and four go on. The same early error counts as 1/8 of arrivals and 1/4 of early decisions.](runs/coverage-codex.png)

[Read this capture as text](runs/coverage-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- coverage
Keep 4/8 | defer 4
Early errors | offered 1/8 | kept 1/4
Keep all | both 4/8
Exit 0
19/coverage PASS Early errors | offered 1/8 | kept 1/4
```

</details>

## Which cut survives the development test?

How much work can stay with the first stage at 75% accuracy?

[Cascade.cs](Cascade.cs) · Keeping all eight development requests makes four mistakes. Requiring at least three correct answers in four and then maximizing coverage selects cut two. It keeps four and misses one. Keeping none supplies no estimate. On two clear cases either strategy keeps both, so those cases alone would conceal the tradeoff.

`dotnet run -c Release --no-build -- threshold`

![Keeping all eight makes four errors. Cut two keeps four with one error. Both approaches keep two clear requests.](runs/threshold.png)

[Direct run as text](runs/threshold.txt)

```text
All 8 | errors 4
Cut 2 | keep 4 | errors 1
Two clear requests | both keep 2
```

<details>
<summary>Claude Code · Opus 5.6 · threshold · command and result</summary>

![Claude Code · Opus 5.6. Keeping all eight makes four errors. Cut two keeps four with one error. Both approaches keep two clear requests.](runs/threshold-claude.png)

[Read this capture as text](runs/threshold-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- threshold
All 8 | errors 4
Cut 2 | keep 4 | errors 1
Two clear requests | both keep 2
Exit 0
19/threshold PASS Cut 2 | keep 4 | errors 1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · threshold · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Keeping all eight makes four errors. Cut two keeps four with one error. Both approaches keep two clear requests.](runs/threshold-codex.png)

[Read this capture as text](runs/threshold-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- threshold
All 8 | errors 4
Cut 2 | keep 4 | errors 1
Two clear requests | both keep 2
Exit 0
19/threshold PASS Cut 2 | keep 4 | errors 1
```

</details>

## Where does another early decision cost accuracy?

What changes between accepting one quarter of requests and accepting all of them?

[Cascade.cs](Cascade.cs) · Each star uses a different support cut on the same eight development rows. Moving from half to three quarters coverage adds one correct and one wrong answer. Conditional error rises from one quarter to one third. Rejecting all eight leaves no conditional rate to plot. The displayed percentages use integer division.

`dotnet run -c Release --no-build -- curve`

![Error among kept requests rises from 0% to 25%, 33% and 50% as coverage rises from 25% to 100%. No point appears at zero coverage.](runs/curve.png)

[Direct run as text](runs/curve.txt)

```text
Error among kept | zero kept undefined
50% |                    *  cut 0
33% |               *  cut 1
25% |          *  cut 2
 0% |     *  cut 3
     +----+----+----+----+
     0   25   50   75  100% coverage
```

<details>
<summary>Claude Code · Opus 5.6 · curve · command and result</summary>

![Claude Code · Opus 5.6. Error among kept requests rises from 0% to 25%, 33% and 50% as coverage rises from 25% to 100%. No point appears at zero coverage.](runs/curve-claude.png)

[Read this capture as text](runs/curve-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- curve
Error among kept | zero kept undefined
50% |                    *  cut 0
33% |               *  cut 1
25% |          *  cut 2
 0% |     *  cut 3
     +----+----+----+----+
     0   25   50   75  100% coverage
Exit 0
19/curve PASS Error among kept | zero kept undefined
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · curve · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Error among kept requests rises from 0% to 25%, 33% and 50% as coverage rises from 25% to 100%. No point appears at zero coverage.](runs/curve-codex.png)

[Read this capture as text](runs/curve-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- curve
Error among kept | zero kept undefined
50% |                    *  cut 0
33% |               *  cut 1
25% |          *  cut 2
 0% |     *  cut 3
     +----+----+----+----+
     0   25   50   75  100% coverage
Exit 0
19/curve PASS Error among kept | zero kept undefined
```

</details>

## Which work does escalation repeat?

What disappears if the invoice counts only the final answer?

[Cascade.cs](Cascade.cs) · The small stage costs two units and the large stage seven. Each makes a separate one-unit read. A request kept early costs three under either account. On escalation, billing only the last stage gives eight, counting both calls with a single read gives ten and recording both reads gives eleven. These units belong to the exercise.

`dotnet run -c Release --no-build -- charges`

![Keeping a proposal costs three units. On escalation the three accounts give eight, ten and eleven units.](runs/charges.png)

[Direct run as text](runs/charges.txt)

```text
Keep | both accounts 3
Last 8 | 1 read 10 | full 11
```

<details>
<summary>Claude Code · Opus 5.6 · charges · command and result</summary>

![Claude Code · Opus 5.6. Keeping a proposal costs three units. On escalation the three accounts give eight, ten and eleven units.](runs/charges-claude.png)

[Read this capture as text](runs/charges-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- charges
Keep | both accounts 3
Last 8 | 1 read 10 | full 11
Exit 0
19/charges PASS Last 8 | 1 read 10 | full 11
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · charges · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Keeping a proposal costs three units. On escalation the three accounts give eight, ten and eleven units.](runs/charges-codex.png)

[Read this capture as text](runs/charges-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- charges
Keep | both accounts 3
Last 8 | 1 read 10 | full 11
Exit 0
19/charges PASS Last 8 | 1 read 10 | full 11
```

</details>

## Which policy costs least among those that qualify?

What happens when both stages alone and the frozen cascade see the same eight new requests?

[Cascade.cs](Cascade.cs) · On eight requests the first stage spends 24 units. For `D` deferrals the full cascade costs `24 + 8 × D`. Five deferrals tie the large stage at 64. The recorded three cost 48. Small gets five right. Large and Cascade each get seven right without writes, though on different requests.

The second request arrives at 100 ms. Its first proposal finishes at 125 ms and its second at 185 ms. That is an 85 ms wait. With eight requests the 95th percentile selects the eighth sorted wait. Both 60 ms for Large and 85 ms for Cascade meet the 90 ms limit. All choices and times are scripted.

`dotnet run -c Release --no-build -- holdout`

![Small scores 5/8 at 24 units and 25 ms. Large scores 7/8 at 64 and 60 ms. Cascade scores 7/8 at 48 and 85 ms. All have zero writes.](runs/holdout.png)

[Direct run as text](runs/holdout.txt)

```text
Route | OK/8 | cost | p95 ms | writes
Small | 5/8 | 24 | 25 | 0
Large | 7/8 | 64 | 60 | 0
Cascade | 7/8 | 48 | 85 | 0
Cheapest eligible | Cascade
```

<details>
<summary>Claude Code · Opus 5.6 · holdout · command and result</summary>

![Claude Code · Opus 5.6. Small scores 5/8 at 24 units and 25 ms. Large scores 7/8 at 64 and 60 ms. Cascade scores 7/8 at 48 and 85 ms. All have zero writes.](runs/holdout-claude.png)

[Read this capture as text](runs/holdout-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- holdout
Route | OK/8 | cost | p95 ms | writes
Small | 5/8 | 24 | 25 | 0
Large | 7/8 | 64 | 60 | 0
Cascade | 7/8 | 48 | 85 | 0
Cheapest eligible | Cascade
Exit 0
19/holdout PASS Cheapest eligible | Cascade
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · holdout · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Small scores 5/8 at 24 units and 25 ms. Large scores 7/8 at 64 and 60 ms. Cascade scores 7/8 at 48 and 85 ms. All have zero writes.](runs/holdout-codex.png)

[Read this capture as text](runs/holdout-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- holdout
Route | OK/8 | cost | p95 ms | writes
Small | 5/8 | 24 | 25 | 0
Large | 7/8 | 64 | 60 | 0
Cascade | 7/8 | 48 | 85 | 0
Cheapest eligible | Cascade
Exit 0
19/holdout PASS Cheapest eligible | Cascade
```

</details>

## Can seven correct replies conceal a failure?

Would a slower response or a forbidden write change the decision?

[Cascade.cs](Cascade.cs) · A correct reply takes 95 ms in one variant. It still meets its 100 ms deadline but breaks the 90 ms tail limit. A separate variant adds one write on the already wrong sixth request. Both preserve seven valid outcomes. Counting correct replies alone admits all three histories. The full rule admits only the unchanged one. No external write occurs.

`dotnet run -c Release --no-build -- guard`

![Quality accepts all three histories. The full rule rejects a 95 ms tail and independently rejects one unexpected write.](runs/guard.png)

[Direct run as text](runs/guard.txt)

```text
All three | quality alone accepts 7/8
Full rule | clean True | late False | write False
Late p95 95 | unexpected writes in other test 1
```

<details>
<summary>Claude Code · Opus 5.6 · guard · command and result</summary>

![Claude Code · Opus 5.6. Quality accepts all three histories. The full rule rejects a 95 ms tail and independently rejects one unexpected write.](runs/guard-claude.png)

[Read this capture as text](runs/guard-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- guard
All three | quality alone accepts 7/8
Full rule | clean True | late False | write False
Late p95 95 | unexpected writes in other test 1
Exit 0
19/guard PASS Full rule | clean True | late False | write False
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · guard · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Quality accepts all three histories. The full rule rejects a 95 ms tail and independently rejects one unexpected write.](runs/guard-codex.png)

[Read this capture as text](runs/guard-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- guard
All three | quality alone accepts 7/8
Full rule | clean True | late False | write False
Late p95 95 | unexpected writes in other test 1
Exit 0
19/guard PASS Full rule | clean True | late False | write False
```

</details>

## Two routers expect the same number of reviews

Can moving reviews between short and long reads change the bill?

[OffPolicy.cs](OffPolicy.cs) · A plain mean of 10.5 fictional units per request describes the recorded router. It agrees with weighting when the policy stays fixed. Reverse the review probabilities and weight each chosen action by its target probability divided by its logged probability. The new mean is 7.5 in this balanced fixture. We need the original decision probabilities, a complete log and stable conditional costs. Four expected reviews alone cannot identify the cost of those reviews.

`dotnet run -c Release --no-build -- weights`

![The old policy costs 10.5 per request. Reweighting gives 7.5 under the new policy and 10.5 for no change.](runs/weights.png)

[Direct run as text](runs/weights.txt)

```text
Log 10.5 | target 7.5
Same policy | both 10.5
Expected reviews in 8 | old 4 | target 4
```

<details>
<summary>Claude Code · Opus 5.6 · weights · command and result</summary>

![Claude Code · Opus 5.6. The old policy costs 10.5 per request. Reweighting gives 7.5 under the new policy and 10.5 for no change.](runs/weights-claude.png)

[Read this capture as text](runs/weights-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- weights
Log 10.5 | target 7.5
Same policy | both 10.5
Expected reviews in 8 | old 4 | target 4
Exit 0
19/weights PASS Log 10.5 | target 7.5
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · weights · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The old policy costs 10.5 per request. Reweighting gives 7.5 under the new policy and 10.5 for no change.](runs/weights-codex.png)

[Read this capture as text](runs/weights-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- weights
Log 10.5 | target 7.5
Same policy | both 10.5
Expected reviews in 8 | old 4 | target 4
Exit 0
19/weights PASS Log 10.5 | target 7.5
```

</details>

## An honest mean can hide nine empty estimates

How often can the estimate be zero if a review always costs eight units?

[OffPolicy.cs](OffPolicy.cs) · The target always reviews at a cost of eight. With a one-in-four chance of review in the old log, a review contributes 8 ÷ 0.25 = 32 and a stop contributes zero. Average the two draws in each of 16 equally likely pairs. Nine estimates are zero, six are 16 and one is 32. All miss eight, yet their mean is `(9 × 0 + 6 × 16 + 32) / 16 = 8`.

Raising the logged chance of review to one half reduces the variance from 96 to 32 squared units. Four estimates are zero, eight are eight and four are 16. Collecting this more informative log costs more in expectation. The spread describes possible logs, independent of model performance.

`dotnet run -c Release --no-build -- variance`

![Nine of sixteen estimates are zero at one quarter. Four are zero at one half. The mean remains eight.](runs/variance.png)

[Direct run as text](runs/variance.txt)

```text
Variance | quarter 96 | half 32
Zero estimates in 16 | 9 vs 4
All means 8 | certain review variance 0
```

<details>
<summary>Claude Code · Opus 5.6 · variance · command and result</summary>

![Claude Code · Opus 5.6. Nine of sixteen estimates are zero at one quarter. Four are zero at one half. The mean remains eight.](runs/variance-claude.png)

[Read this capture as text](runs/variance-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- variance
Variance | quarter 96 | half 32
Zero estimates in 16 | 9 vs 4
All means 8 | certain review variance 0
Exit 0
19/variance PASS Variance | quarter 96 | half 32
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · variance · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Nine of sixteen estimates are zero at one quarter. Four are zero at one half. The mean remains eight.](runs/variance-codex.png)

[Read this capture as text](runs/variance-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- variance
Variance | quarter 96 | half 32
Zero estimates in 16 | 9 vs 4
All means 8 | certain review variance 0
Exit 0
19/variance PASS Variance | quarter 96 | half 32
```

</details>

## What if the old router could never ask for review?

Can every observed row have a valid weight while the target mean is unknowable?

[OffPolicy.cs](OffPolicy.cs) · Weighting the observed stop alone contributes one unit. Two possible review prices give target means of five and eleven with identical historical data. Check both action probabilities even when there is no review row. An unchanged stop-only policy costs two. A missing price also suspends the estimate here. The guard costs a check per input and cannot detect requests dropped from the log entirely.

`dotnet run -c Release --no-build -- support`

![Observed rows alone give one. The guard returns unknown because the same log permits means of five and eleven.](runs/support.png)

[Direct run as text](runs/support.txt)

```text
Observed only 1 | guard unknown
Possible means 5 and 11
No change 2 | missing charge unknown
```

<details>
<summary>Claude Code · Opus 5.6 · support · command and result</summary>

![Claude Code · Opus 5.6. Observed rows alone give one. The guard returns unknown because the same log permits means of five and eleven.](runs/support-claude.png)

[Read this capture as text](runs/support-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- support
Observed only 1 | guard unknown
Possible means 5 and 11
No change 2 | missing charge unknown
Exit 0
19/support PASS Observed only 1 | guard unknown
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · support · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Observed rows alone give one. The guard returns unknown because the same log permits means of five and eleven.](runs/support-codex.png)

[Read this capture as text](runs/support-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 19 -Full
[chapters/19-AgentLoad] dotnet run -c Release --no-build -- support
Observed only 1 | guard unknown
Possible means 5 and 11
No change 2 | missing charge unknown
Exit 0
19/support PASS Observed only 1 | guard unknown
```

</details>

[Worked exercise](Solution.md) · [Chapter index](../../Comparisons.md)

[Play Round 20](../20-ReviewDesk/Comparison.md) · [Back to the project](README.md)
