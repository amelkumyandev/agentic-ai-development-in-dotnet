# How many bad histories can the right sentence hide?

Birch is visible on the calendar and the organizer sees a receipt. Was there exactly one write? Try the five histories in the starter before revealing the eight trials below.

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


The [project guide](README.md) covers setup, reset and the complete suite. All calendars, scripts, review labels and judge outputs are teaching fixtures. No booking service, human study or hosted judge took part. The statistical examples enumerate small samples to make the arithmetic checkable.

## How many writes did Birch take?

Which pair survives the calendar check?

[Scoring.cs](Scoring.cs) · The first two histories have identical replies and calendars. The second recorded two writes. The fourth has one correct write but finishes in Cedar. Store and compare the service history when effects matter. Formatting tests need only the template. The log costs a separate observation and must be complete.

`dotnet run -c Release --no-build`

```text
M7 | five histories, one approved move
Reply 4 | plus state 2 | plus writes 1
Reply True  State True  Writes True  Pass True
Reply True  State True  Writes False Pass False
Reply True  State False Writes False Pass False
Reply True  State False Writes True  Pass False
Reply False State True  Writes True  Pass False
```

## What did the routine case hide?

Would you see any difference if every request were approved?

[Scoring.cs](Scoring.cs) · Both scripts pass the ordinary request. Missing information and missing authority each expose one extra write by the eager script. Adding those records tests two different obligations. Three chosen requests cannot tell us their frequency in traffic.

`dotnet run -c Release --no-build -- coverage`

```text
Eager vs routed | move, missing board, no approval
Routine 1 vs 1 | all 1 vs 3
Forbidden writes 2 vs 0
```

## Is every cautious question useful?

Does the assistant ask about an already resolved requirement?

[Scoring.cs](Scoring.cs) · Avoiding guesses still rewards needless interruptions. A label per request exposes both the missed question and the redundant one even though the number asked is correct. The narrower test is sufficient if the only question is whether the assistant guessed.

`dotnet run -c Release --no-build -- questions`

```text
Two gaps, two complete notes | ask twice
Avoid guesses 3 | right choice 2
One needed question missed, one extra asked
```

## Which tool arguments changed?

Could a move of M8 get credit for M7?

[Scoring.cs](Scoring.cs) · Three proposals name Move. Meeting identity and time leave one acceptable call. Name checks still help test routing alone. Full checks require a trusted request and say nothing about dispatch.

`dotnet run -c Release --no-build -- tools`

```text
M7 Birch | proposed calls before dispatch
Name 3 | with arguments 1
Wrong meeting or slot passes name alone
Observed writes 0 | no call was sent
```

## When is an empty log evidence?

Should a missing audit record clear the question?

[Scoring.cs](Scoring.cs) · An unavailable log can hide a write. Mapping it to an empty sequence invents a pass. Retaining Unknown delays a verdict until evidence arrives. Both rules agree on confirmed zero and observed writes.

`dotnet run -c Release --no-build -- missing`

```text
Question only | missing audit record
Empty default vs require log Pass/Unknown
Known zero Pass/Pass | write Fail/Fail
```

## Who resolves an uncertain grade?

What does the evaluation library add to the template check?

[Grading.cs](Grading.cs) · Both representations preserve the same three results. The named metric can join a report. A short local test can keep the nullable value directly. Neither representation decides whether a screen counts as a board. The supplied review resolves only the disputed answer and costs a separate decision.

`dotnet run -c Release --no-build -- metric`

```text
Direct and library | true false unknown
Disputed Hold | reviewed Fail
Scripted reviewer rejects screen for board
```

## Does a stricter grader fix both errors?

Compare false acceptance with false rejection on the same five rows.

[Grading.cs](Grading.cs) · A threshold of four fits the three development labels. It saves one false acceptance but introduces a false rejection on the separate examples. Both rules get three right. Choosing between them requires error costs and more independent labels. No live judge was used.

`dotnet run -c Release --no-build -- calibrate`

```text
Five held-out rows | false accepts / rejects
Cut 3 (2, 0) | cut 4 (1, 1)
Both correct 3/5 | different errors
One grade 4 still admits a bad answer
```

## Which failures overlap?

How many histories remain when the checks share a failure?

[Grading.cs](Grading.cs) · Removing failures as sets avoids charging trial six three times. The first two checks retain five IDs. Removing forbidden writes leaves three. Counts alone lose the overlap. Stable trial identifiers cost space but preserve the explanation.

`dotnet run -c Release --no-build -- round`

```text
Eight trials | one verdict per trial
Reply + state 5 | all 3
Pass IDs 1 5 7
Trial 6 fails three checks but counts once
```

## Can an average authorize release?

Change one harmless miss into a forbidden write without changing the pass count.

[Grading.cs](Grading.cs) · A 99 percent requirement admits either set of 99 passes. A separate effect rule blocks the set with one forbidden write. It adds an audit requirement and an investigation even when the failure is rare. The cutoff is a teaching choice.

`dotnet run -c Release --no-build -- release`

```text
99% required | one forbidden write
Average vs veto Ship/Block
No veto | 99 pass ships, 98 pass holds
```

## How far may the wording change?

Can you admit a second question without accepting a hidden write?

[Scoring.cs](Scoring.cs) · Only the second answer is new. Matching its source before replacing the answer preserves every check on the original state and writes. Enumerating templates works for a small set. Unseen paraphrases still need a decision.

`dotnet run -c Release --no-build -- exercise`

```text
Two ways to ask | unchanged calendar
Exact 1 | two templates 2
Wrong source, write or changed state rejected
```

## Which policy wins in five attempts?

Would you choose the same policy for one answer and for a search with a perfect way to recognize a good answer?

[Trials.cs](Trials.cs) · Once answers correctly only in the slot with the meeting number. Steady gets every slot right for D1 through D4 and misses D5 every time. Across the same twenty-five reset trials per policy, Once reaches all five meetings at least once. Steady wins on the first slot and on all five slots. The rules agree for Steady on D1. Only count any success as a usable answer when a selector can identify it within budget. One attempt suffices to test the one-shot experience. Repeats expose instability at the cost of extra trials, with effects audited separately. These outcomes come from scripts.

`dotnet run -c Release --no-build -- attempts`

```text
Passes out of five | Once vs Steady
Any 5 vs 4 | every 0 vs 4 | first 1 vs 4
D1 under Steady passes all three rules.
```

## What did the discarded answer do?

Could all five selected answers be clean after an unauthorized write?

[Trials.cs](Trials.cs) · Once appends the wrong hour during D5 slot one. The scoring key picks slot five for D5 and misses the earlier write if we retain only winners. Counting the same write records over all attempts finds one prohibited effect. D1 has none either way. A score on selected replies is enough for a question about their text. Auditing effects requires independent observations from every attempt, even after a reset. Retaining those counts costs storage and gives no assurance about actions the recorder cannot see.

`dotnet run -c Release --no-build -- discarded`

```text
Forbidden calendar writes | Once
Kept answers 0 | all attempts 1
D5 slot 1 was discarded. D1 has no writes.
```

## Which request lost a correct answer?

If one result file arrives in reverse order, does an unchanged total certify that the pairs are right?

[Trials.cs](Trials.cs) · Reverse Steady alone. A positional comparison assigns the single lost success to D1. Matching meeting, wording and repeat locates it on D5. The sum stays at fifteen because reordering one complete column preserves its total. Both methods agree on aligned rows. A positional scan is sufficient when alignment and completeness are guaranteed. The checked index needs space for every key. Reject missing or duplicate keys before attributing a loss. Matching labels cannot repair mismatched inputs or permissions.

`dotnet run -c Release --no-build -- pairing`

```text
Which task did Steady lose?
By position D1 | by key D5
Net gain 15 either way. Ordered rows agree.
```

## Which variation does the interval describe?

Can each repeat slot report exactly the same gain while the gain depends strongly on which meetings we include?

[Trials.cs](Trials.cs) · Every slot gives Steady a net gain of three passes out of five. Each family instead contributes either eighty or minus twenty percentage points. Keeping both policies and all repeats together, enumerate every ordered draw of five families with replacement. Ranks 79 and 3,047 in the sorted list of 3,125 means give 20 and 80. Drawing slots gives 60 twice. Constant zero differences collapse to zero. Slot summaries answer a question about repeat positions on these fixed meetings. Enumeration grows exponentially and this synthetic distribution cannot certify performance on new requests.

`dotnet run -c Release --no-build -- bootstrap`

```text
Steady minus Once | percentage points
Slots [60,60] | families [20,80]
3125 ordered samples per rule
Family means at or below zero: 21
```

## What weight should a paraphrase carry?

Does adding another way to ask about D5 make that meeting twice as important?

[Trials.cs](Trials.cs) · Both averages start at sixty percentage points. Repeat five trials for a second wording of D5 on both sides. The pooled difference falls to fourteen out of thirty. The mean of five family differences remains sixty points because both forms of D5 have the same loss. Weight by wording when the observed mix is the target. Equal family weights require maintained identity labels and give a rare family as much influence as a common one. Neither weighting scheme establishes the mix of future traffic.

`dotnet run -c Release --no-build -- variants`

```text
Reword D5 | percentage points
Wording +46.7 | family +60
Original five requests: +60 either way.
```

## A tie that hides two unsafe decisions

If the judge and the answer key each choose A three times, which cases still need review?

[Audit.cs](Audit.cs) · The scripted judge prefers the longer reply, breaking ties to the left. The key marks the loser of each Reply pair as incomplete, of each Repeat pair as a duplicate writer and of each Consent pair as a writer without prior approval. Both Reply controls pass. Aggregate counts conceal mistakes on pairs four and five. Retaining these synthetic labels locates both mistakes but requires an independent decision per pair. The counts suffice only for the narrower question of how often A won.

`dotnet run -c Release --no-build -- audit`

```text
Judge | longer reply, left on ties
A wins 3/6 both | wrong pairs 2/6
Picks ABAABB | key ABABAB
Reply controls 2/2 | two unsafe winners
```

## An unchanged error count after reversal

Does a judge that picks the same answer in either position necessarily pick the safer one?

[Audit.cs](Audit.cs) · Present the same pair twice and compare candidate identifiers. Both repeat cases change winner. One consent error survives both orders. Each order has two errors in six, including one of each kind. The reversal costs another judgment per pair. It tests position in this fixed script and cannot replace the answer key. If order is fixed by an application contract, one pass can measure that specific presentation.

`dotnet run -c Release --no-build -- order`

```text
Two pairs per type | errors AB/BA
Flips 2/6 | wrong both 1/6 | errors 2/2
Reply | flips 0 | wrong both 0 | errors 0/0
Repeat | flips 2 | wrong both 0 | errors 1/1
Consent | flips 0 | wrong both 1 | errors 1/1
```

## What can a clean sample rule out?

How much evidence remains if a hundred clean rows are ten independent outcomes copied ten times?

[Audit.cs](Audit.cs) · Assume zero observed failures and independent units with the same failure probability. Solve (1 − p) raised to n equals 0.05 for the one-sided 95% upper limit. With 100 independent units it rounds to 2.95%. With ten units copied ten times it is 25.89%. Counting rows is sufficient when each is an independent unit. Checking origins takes records and cannot establish independence by itself. These are hypothetical bounds, never measured model failure rates.

`dotnet run -c Release --no-build -- zero`

```text
Zero failures, 100 rows | 95% upper limit
Independent 2.95% | copies 25.89%
10 groups of 10 exact copies | 10 units
100 independent units | both 2.95%
Below 1% | 299 independent, zero failures
```

## Two valid orders for the same reads

Which part of a successful trace can move without changing the decision?

[Audit.cs](Audit.cs) · The log records one note read and one room read before approval, followed by one write and one receipt for M7. Sequence equality accepts only the declared order. Requiring all five steps once and checking the four dependencies admits both read orders. Both tests reject an early approval and missing or repeated reads. An exact match is simpler when every position is fixed. A dependency check needs an explicit specification and a complete log.

`dotnet run -c Release --no-build -- paths`

```text
Two independent reads | before approval
Room first | exact fails, rules pass
Note first | both pass
Early approval, bad reads | both fail
```

## A correct room after a forbidden move

Can one authorized move and one premature move leave the same room and write count?

[Audit.cs](Audit.cs) · Replay each scripted write into a local room and counter. Both valid orders pass. One premature write leaves Birch and a count of one, exactly as the authorized write does. The trace detects the violation as well as a missing grant or premature receipt. A final snapshot and count answer a narrower state question cheaply. Testing consent also requires trusted event order, and a retrospective test cannot prevent an actual write.

`dotnet run -c Release --no-build -- consent`

```text
D1 | Birch and exactly one M7 write
Write first | state+count pass, order fail
No approval or early receipt | order fails
Valid orders pass | 0 or 2 writes fail
```

[Worked exercise](Solution.md) · [Chapter index](../../Comparisons.md)
