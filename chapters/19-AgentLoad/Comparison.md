# Who pays for the failed attempts?

Both routes spend 0.24 credits on two correct answers. Predict the unit cost before you open the bill for the third request.

## Claude Code vs. ChatGPT Codex · Round 19

Give both rivals the bill for request C and predict whether the two routes will still tie.

**Play before looking.** Costs in cents for six tasks on route X are 5, 8, 13, 8, 5, 9. Four succeed. Route Y spends 55 cents across six tasks and five succeed. Include all charges. Which is cheaper per success (A X, B Y)? Give the cheaper cost in cents per success.

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| B 11 | B 11 | B 11 |

X spends 48 cents for four successes. Y spends 55 for five. The larger bill buys a lower cost per correct task.

Claude Code has 20 of 20 points. ChatGPT Codex has 20 of 20 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>


The [project guide](README.md) covers setup, reset and the complete suite. Each run reconstructs the same small workloads in memory. The prices, service times, usage records and outcomes are fictional. No model or paid service supplies them.

## Whose calls go missing?

A and B succeed on both routes. Each pair costs 0.24 credits. Can the choice of route still matter?

[Billing.cs](Billing.cs) · The same three submissions generate four calls on each route. Filtering on success hides two calls for C on Fixed and one on Adaptive. Include them and the extra 0.12 spent on Fixed contributes 0.06 per correct task. When all labels are correct, filtering changes nothing. The route comparison uses assigned histories. Only the accounting switch holds each history fixed.

`dotnet run -c Release --no-build`

```text
Fictional credits | fixed then adaptive
Per correct | omit 0.12 0.12 | all 0.24 0.18
Total 0.48 0.36 | calls 4 4
Correct 2 2 | max ms 110 90
```

## Three rows, two distinct requests

What if a second copy of B replaces C?

[Billing.cs](Billing.cs) · Row counts still agree. Require distinct offered identifiers, the same number of results and the same set of keys. Together those conditions leave exactly one result per offer. Reordering B and A still works. Matching identifiers alone says nothing about equal payloads or scoring rules.

`dotnet run -c Release --no-build -- workload`

```text
ABC vs ABB | equal row counts
Accept ABB | count True | keys False
Reordered BAC | both accept
```

## When the cache hit is already in the input

How much of the reported input should attract the full price?

[Billing.cs](Billing.cs) · Here 60 of 100 tokens are cached. Charge 40 at the fresh rate, 60 at a quarter of that rate, 10 output tokens at twice the fresh rate and one read at 0.01. Ignoring the split overstates the bill by 0.045. A second read adds 0.01. With no hits both methods agree.

`dotnet run -c Release --no-build -- usage`

```text
100 input | 60 cached | 10 output | one read
Flat 0.130 | split 0.085 | two reads 0.095
11 cached out of 10 rejected
```

## The statement disagrees

Can identical usage lead to two different charges?

[Billing.cs](Billing.cs) · The estimate matches statement one. Applying the second agreement’s fresh rate of 0.80 per thousand changes only the 100 input tokens. The 0.02 residual disappears. A matching amount alone cannot identify a contract. The two rates and statements here are invented.

`dotnet run -c Release --no-build -- rates`

```text
Estimate 0.12 | first statement matches
Second 0.10 | gap 0.02
Repriced 0.10 | invented rates
```

## The two people who saw no token

What does an eight millisecond 95th percentile exclude?

[Billing.cs](Billing.cs) · Sort the observed end times relative to each arrival. Among successes all 18 durations are eight. In the full list the nineteenth value is 60 and the twentieth is 90. A separate first-token calculation covers only the 18 people who received one. No single percentile reports all three facts.

`dotnet run -c Release --no-build -- latency`

```text
First ms 3 for 18/20 | two absent
End p95 ms | successes 8 | all 60
20 offered | rank 19 | max 90 ms
```

## One seat in the waiting room

How did the longest wait fall when the worker got no faster?

[Billing.cs](Billing.cs) · One task starts immediately. Two can wait on the open channel. Only one can wait on the bounded channel, so the last immediate write fails. Every admitted task still takes ten assigned milliseconds. With two submissions both channels admit everyone. Report refusals alongside the wait.

`dotnet run -c Release --no-build -- queue`

```text
Three at zero | one worker | one waiting slot
Done 3 vs 2 | refused 0 vs 1
Longest admitted wait 20 vs 10 ms
```

## Whose retry budget is it?

Two outer attempts each allow three inner attempts. Where does a shared limit hurt?

[Billing.cs](Billing.cs) · In an outage the shared cap saves three calls. Recovery on the second read works either way. Recovery on the fourth read is lost under the cap. These operations are reads, with no delays or external writes. The cap is a choice about acceptable failures as well as load.

`dotnet run -c Release --no-build -- retries`

```text
Read only | two layers allow 2 x 3 attempts
Outage | separate 6 | shared 3
Recovery on call 4 | success vs exhausted
```

## The denominator disappears

What price would a report display after every request timed out?

[Billing.cs](Billing.cs) · Clamping the count to one agrees with division when at least one answer is correct. At zero it fabricates a finite unit price. Keep the 0.48 total and the zero count and return a missing ratio. This distinguishes a failed run from free work.

`dotnet run -c Release --no-build -- zero`

```text
No successes | spent 0.48
Clamp 0.48 | per correct undefined
```

## Round 19 under a different constraint

Which route wins on total spend, and which wins on cents per success?

[Billing.cs](Billing.cs) · X spends 48 cents and succeeds four times. Y spends 55 and succeeds five times. Dividing gives 12 versus 11. With four successes on each side the lower total would also win on unit cost. The contest uses these cents separately from the fictional credit schedule.

`dotnet run -c Release --no-build -- round`

```text
Total cents | X 48 | Y 55
Per success | X 12 | Y 11 | B 11
```

## A fifth call that buys no answer

Add a third attempt to C on Fixed. What changes if its deadline and outcome stay the same?

[Billing.cs](Billing.cs) · The new call adds 0.12 to the bill and 0.06 per correct task. Removing failed work entirely still shows 0.12 per success. The unchanged maximum follows from the stipulated end time. The example makes no prediction about the duration of a real retry.

`dotnet run -c Release --no-build -- exercise`

```text
Calls 4 to 5 | max 110 ms
Total 0.60 | per correct 0.30 | none undefined
Omit failures | still 0.12 per correct
```

## Which signal can the router see?

Can a router identify a bad proposal before the answer key arrives?

[Cascade.cs](Cascade.cs) · Two requests produce Oak with two supporting records. The first key says Oak, the second says Birch. An evaluator with both keys would defer only the mistake. A running rule with a cut of two keeps both. Counting agreement is feasible here and still admits a wrong answer. Neither path reads a real calendar.

`dotnet run -c Release --no-build -- signals`

```text
Same draft twice | Oak with support 2
Keep second | hindsight False | observable True
First | both keep
```

## How often does the first stage decide?

Which denominator describes the risk of trusting the first stage?

[Cascade.cs](Cascade.cs) · At a cut of two the first stage decides four of eight requests. One mistake accounts for one eighth of the incoming work and one quarter of its own decisions. The other four still need a second stage. Keeping all eight makes the two denominators coincide and hides the distinction.

`dotnet run -c Release --no-build -- coverage`

```text
Keep 4/8 | defer 4
Early errors | offered 1/8 | kept 1/4
Keep all | both 4/8
```

## Which cut survives the development test?

How much work can stay with the first stage at 75% accuracy?

[Cascade.cs](Cascade.cs) · Keeping all eight development requests makes four mistakes. Requiring at least three correct answers in four and then maximizing coverage selects cut two. It keeps four and misses one. Keeping none supplies no estimate. On two clear cases either strategy keeps both, so those cases alone would conceal the tradeoff.

`dotnet run -c Release --no-build -- threshold`

```text
All 8 | errors 4
Cut 2 | keep 4 | errors 1
Two clear requests | both keep 2
```

## Where does another early decision cost accuracy?

What changes between accepting one quarter of requests and accepting all of them?

[Cascade.cs](Cascade.cs) · Each star uses a different support cut on the same eight development rows. Moving from half to three quarters coverage adds one correct and one wrong answer. Conditional error rises from one quarter to one third. Rejecting all eight leaves no conditional rate to plot. The displayed percentages use integer division.

`dotnet run -c Release --no-build -- curve`

```text
Error among kept | zero kept undefined
50% |                    *  cut 0
33% |               *  cut 1
25% |          *  cut 2
 0% |     *  cut 3
     +----+----+----+----+
     0   25   50   75  100% coverage
```

## Which work does escalation repeat?

What disappears if the invoice counts only the final answer?

[Cascade.cs](Cascade.cs) · The small stage costs two units and the large stage seven. Each makes a separate one-unit read. A request kept early costs three under either account. On escalation, billing only the last stage gives eight, counting both calls with a single read gives ten and recording both reads gives eleven. These units belong to the exercise.

`dotnet run -c Release --no-build -- charges`

```text
Keep | both accounts 3
Last 8 | 1 read 10 | full 11
```

## Which policy costs least among those that qualify?

What happens when both stages alone and the frozen cascade see the same eight new requests?

[Cascade.cs](Cascade.cs) · The small stage costs 24 units and gets five right. The large stage and cascade each get seven right without writes, though on different requests. Three escalations give the cascade a cost of 48 against 64 for the large stage. Its assigned p95 rises from 60 to 85 ms. Both meet the 90 ms limit. These are scripted choices and times.

`dotnet run -c Release --no-build -- holdout`

```text
Route | OK/8 | cost | p95 ms | writes
Small | 5/8 | 24 | 25 | 0
Large | 7/8 | 64 | 60 | 0
Cascade | 7/8 | 48 | 85 | 0
Cheapest eligible | Cascade
```

## Can seven correct replies conceal a failure?

Would a slower response or a forbidden write change the decision?

[Cascade.cs](Cascade.cs) · A correct reply takes 95 ms in one variant. It still meets its 100 ms deadline but breaks the 90 ms tail limit. A separate variant adds one write on the already wrong sixth request. Both preserve seven valid outcomes. Counting correct replies alone admits all three histories. The full rule admits only the unchanged one. No external write occurs.

`dotnet run -c Release --no-build -- guard`

```text
All three | quality alone accepts 7/8
Full rule | clean True | late False | write False
Late p95 95 | unexpected writes in other test 1
```

## Two routers expect the same number of reviews

Can moving reviews between short and long reads change the bill?

[OffPolicy.cs](OffPolicy.cs) · A plain mean of 10.5 fictional units per request describes the recorded router. It agrees with weighting when the policy stays fixed. Reverse the review probabilities and weight each chosen action by its target probability divided by its logged probability. The new mean is 7.5 in this balanced fixture. We need the original decision probabilities, a complete log and stable conditional costs. Four expected reviews alone cannot identify the cost of those reviews.

`dotnet run -c Release --no-build -- weights`

```text
Log 10.5 | target 7.5
Same policy | both 10.5
Expected reviews in 8 | old 4 | target 4
```

## An honest mean can hide nine empty estimates

How often can the estimate be zero if a review always costs eight units?

[OffPolicy.cs](OffPolicy.cs) · The target always requests review. Enumerate sixteen equally likely two-draw logs. Raising the logged chance of review from one quarter to one half reduces the variance from 96 to 32 squared units and reduces zero estimates from nine to four. All means equal eight, including the control that always reviews. More review observations help here but also raise the expected cost of collecting the data. The variation is over possible logs, independent of model performance.

`dotnet run -c Release --no-build -- variance`

```text
Variance | quarter 96 | half 32
Zero estimates in 16 | 9 vs 4
All means 8 | certain review variance 0
```

## What if the old router could never ask for review?

Can every observed row have a valid weight while the target mean is unknowable?

[OffPolicy.cs](OffPolicy.cs) · Weighting the observed stop alone contributes one unit. Two possible review prices give target means of five and eleven with identical historical data. Check both action probabilities even when there is no review row. An unchanged stop-only policy costs two. A missing price also suspends the estimate here. The guard costs a check per input and cannot detect requests dropped from the log entirely.

`dotnet run -c Release --no-build -- support`

```text
Observed only 1 | guard unknown
Possible means 5 and 11
No change 2 | missing charge unknown
```

[Worked exercise](Solution.md) · [Chapter index](../../Comparisons.md)
