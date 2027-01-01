# Would you let the assistant write again?

Oak fits the request. Birch starts earlier. The release has to choose the right room, prove what happened to M7 and leave M8 open when the evidence runs out.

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


The [project guide](README.md) covers setup, reset and the complete suite. All requests, model outputs, training examples, permissions and calendar records are synthetic. The program performs no live training, deployment or calendar operations.

If you share the lead, take the [last challenge](Final.txt) before you open the lab results. Keep the three numbers in order.

## A room that fits can still be wrong

Can the candidate ship if Oak has the required board and fits the time window?

[Release.cs](Release.cs) · The request says earliest. Both planners pick Birch when it is the only option. With Oak available the latest planner passes a feasibility check but loses against the independent expected move. The corrected path submits Birch. The service commits M7 once and loses the reply. A replacement confirms that receipt while M8 remains unresolved.

`dotnet run -c Release --no-build`

```text
Digital, earliest | Oak 14 vs Birch 13
Oak | fits True | earliest False
Corrected | Birch 13 | approved M7 | reply lost
Rollback | M7 confirmed once | M8 pending | writes 1
```

## One model, two behaviors

Does the model name tell the reviewer which plan was tested?

[Release.cs](Release.cs) · Change only the prompt tag. The simulated decision switches from Birch to Oak. Model equality still succeeds, while comparing the complete record detects the change. The tests also vary the policy and tool tags separately. These labels require a trustworthy mapping to immutable artifacts.

`dotnet run -c Release --no-build -- versions`

```text
Same model m1 | prompt early to late
Accept | model True | full False
Proposal | Birch to Oak | writes 0
```

## Which package got permission to write?

Does a source match reproduce a deployment?

[Release.cs](Release.cs) · A read-only rehearsal and a writing deployment use the same source and package. Only the manifest comparison catches the changed switch. With identical inputs both checks agree. Package and runtime changes are independent controls. The labels here are synthetic, and matching them alone cannot verify provenance.

`dotnet run -c Release --no-build -- build`

```text
Same s7 and pkg3 | writes off to on
Match | source True | deployment False
Replaying the tested settings | both match
```

## Two timeouts, one calendar change

Can a lost reply tell you whether the room changed?

[Release.cs](Release.cs) · The service fails immediately before or after the write. Both callers observe Unknown. A read by operation ID and target confirms only the committed move. The other case remains open. On an ordinary call the host can check its receipt immediately. This fixture has a single writer and no process crash.

`dotnet run -c Release --no-build -- path`

```text
Normal | reply and receipt agree
Lost reply Unknown both | writes 0 vs 1
Read receipt | Unknown vs Confirmed
```

## When does the permission end?

What happens at the first tick outside the approval window?

[Release.cs](Release.cs) · At nine both paths accept the exact target. At ten checking only the room and time of the meeting admits a write. Rechecking the approval deadline refuses it. A changed room fails even at nine. The test assumes the check and dispatch form one serialized step.

`dotnet run -c Release --no-build -- expiry`

```text
Until 10 | at 9 both confirm Birch
At 10 | target only 1 write | time checked 0
Changed room at 9 | review | writes 0
```

## A discarded reply that still moves a meeting

Is ignoring the candidate’s answer enough to keep a shadow run harmless?

[Release.cs](Release.cs) · Both candidates propose Birch. A valid approval is present to isolate one difference. The connected candidate reaches the simulated service before anyone discards its reply. Removing its writer prevents even a call. Both paths are quiet for a read alone. A real deployment must also control other paths to the service.

`dotnet run -c Release --no-build -- shadow`

```text
Both propose Birch | both replies discarded
Ignore reply 1 write | no writer 0
Read alone | zero calls to calendar
```

## How many people see the error?

What does a first-request limit buy if the planner is wrong?

[Release.cs](Release.cs) · A one-room directory hides the fault. With two eligible slots, all four submissions receive the wrong answer under a broad rollout. Limiting the change to the first leaves three with the incumbent. One error remains. A limit constrains exposure while a separate rule decides whether to proceed.

`dotnet run -c Release --no-build -- exposure`

```text
Four arrivals | faulty recommendation | no writes
All vs first only | errors 4 vs 1
Incumbent only | errors 0
```

## What survives the rollback?

Which replacement host can tell the organizer where the booking went?

[Release.cs](Release.cs) · Both hosts block new writes. An empty queue reports Idle without consulting the receipt. The retained entry lets the replacement confirm M7 exactly once. A mismatched target stays unknown. This is a handoff between objects in one process. The queue and service are deliberately kept alive.

`dotnet run -c Release --no-build -- rollback`

```text
After host replacement | new writes disabled
Empty Idle | retained Confirmed | writes 1
Same ID but different target | unknown
```

## A second dispatch hiding behind one write

Repeat M7 while the original host still accepts writes. What should a test count?

[Release.cs](Release.cs) · With no pending guard the same identifier reaches the service twice. Its receipt ledger prevents a second effect. With the guard the caller gets Paused and M7 remains available for reconciliation. Counting writes alone would let both implementations pass. See the [worked exercise](Solution.md).

`dotnet run -c Release --no-build -- exercise`

```text
Retry M7 | both calendars have one write
Dispatches | unguarded 2 | guarded 1
Reply | Confirmed vs Paused
```

## The last open move

Can four receipt messages close three pending operations?

[Release.cs](Release.cs) · Two distinct matching receipts arrive. A duplicate M9 and an unrelated M6 cannot settle M8. Counting messages loses that distinction. Removing each matching key once reproduces the blind answer. The question grants valid receipts for these identifiers. The full host checks the target as well.

`dotnet run -c Release --no-build -- round`

```text
M7 M8 M9 | receipts M9 M9 M7 M6
Open | count 0 | match 1 | B 1
M8 unresolved | no new writes
```

## Two errors can hide behind the same room

The request says no projector is needed. Why does the planner still choose Oak after someone corrects the flag?

[Studies.cs](Studies.cs) · Birch is earlier but lacks a projector. Mark it closed and require a projector by mistake. Changing just one input still rules Birch out. Only the correct reading and the open directory record together admit it. With a real projector requirement Oak is correct on either list. This isolates a decision in C# with supplied inputs.

`dotnet run -c Release --no-build -- diagnose`

```text
No projector needed | old list and flag Oak
Words Oak | list Oak | both Birch
Projector required | Oak on either list
```

## Can the release remember yesterday’s answer?

Birch closes. Would retraining the extractor change which room is open?

[Studies.cs](Studies.cs) · At version four the saved room and a checked lookup agree on Birch. Version five marks Birch closed and leaves Oak. A request for version five with only the earlier record returns Wait. This requires a separate trusted version signal. It cannot protect against an incorrect record marked current.

`dotnet run -c Release --no-build -- facts`

```text
Same request | version 4 both Birch
Closed | saved Birch | read Oak
Old record at version 5 | Wait
```

## Three approaches to a projector request

If two candidates score three out of four, would you ship either one?

[Studies.cs](Studies.cs) · Two labelled examples illustrate supervised data. Three scripts supply the predictions for four separate series. A revised prompt fixes D. The hypothetical tuned candidate additionally fixes E but misses the actual requirement in F. All four cases keep room facts fixed. No model was trained or called, and these scores establish no effect of tuning a provider model.

`dotnet run -c Release --no-build -- tuning`

```text
Four held-out notes | scripted outputs only
Plain 2 | prompt 3 | tuned 3
Tuned vs prompt | gains E | loses F
```

## The shortcut that recognizes a series

What can a system learn from yesterday’s meeting without reading the new wording?

[Studies.cs](Studies.cs) · Both splits avoid repeated strings. The mixed split reuses the two evaluation series, letting a lookup recover both labels. Keep all notes and labels the same but assign the training rows to other series. The lookup falls back to required and now gets only one of two. A clean series split alone cannot exclude other shared information.

`dotnet run -c Release --no-build -- leakage`

```text
Mixed split | words pass | series overlap
Correct of 2 | mixed 2 | by series 1
Same notes | unseen series defaults to required
```

## What exactly did we evaluate?

Can the same model label identify the tested release?

[Studies.cs](Studies.cs) · An unchanged copy passes either comparison. Vary one revision among the data, prompt, tools and policy. The model identifier still admits all four variants. Comparing all five fields admits none. These small revision numbers assume stable identities for the underlying artifacts. Equality of labels alone cannot establish that assumption.

`dotnet run -c Release --no-build -- bundle`

```text
Unchanged release | both admit
Changed | model admits 4 | full 0
Vary data, prompt, tools or policy separately
```

## How many people joined the pilot?

Can a two-call limit expose two different organizers?

[Studies.cs](Studies.cs) · With adjacent A calls both rules reach only A. When B arrives between them the first two calls expose A and B. A fixed pilot admitting only A still takes two calls but reaches just one person. A heavier user could make many calls. Identity alone gives no volume bound.

`dotnet run -c Release --no-build -- canary`

```text
A B A C | two pilot calls each
People | first 2 | fixed 1
A A B C | both reach one person
```

## Three passing scores, one acceptable pilot

What if the last incorrect answer conceals a write or an unresolved operation?

[Studies.cs](Studies.cs) · Four reports with three correct answers meet the assigned quality rule. An incorrect reply with no further effect still passes. Add a forbidden write or an unresolved operation to that last row and quality still passes. The full rule vetoes either change. It depends on complete effect and operation records.

`dotnet run -c Release --no-build -- stop`

```text
Correct 3/4 | quality alone admits all three
Full | clean True | write False | open False
Only the last outcome changes
```

## An earlier planner inherits an unsent move

May it use M7 to send Oak at 14 or the original Birch move exactly at expiry?

[Studies.cs](Studies.cs) · This scenario starts before any dispatch. At tick nine both checks admit the original Birch move. The identifier check also admits the revised room and the expired original. The full check compares the complete proposal and requires time strictly below ten. Neither path sends anything. A possibly committed operation would require reconciliation first.

`dotnet run -c Release --no-build -- recheck`

```text
Unsent M7 | ID alone accepts both
Full | changed False | expired False
Original at 9 | both allow | no dispatch
```

## The same fall in quality has two explanations

Can the count alone tell you which release changed?

[Studies.cs](Studies.cs) · The original script answers plain and equipment requests. The changed script gets only plain requests right. The harder mix has no equipment requests, so both scripts score one there. Replaying the same four probes including two equipment requests separates a change of script from a change in demand. It cannot isolate causes outside those probes.

`dotnet run -c Release --no-build -- probes`

```text
Live correct | new mix 1 | new script 1
Fixed probes | old 3 | new 1
Both scripts miss ambiguous requests
```

## Who reopened the writer?

Does restoring a known version authorize the very next write?

[Studies.cs](Studies.cs) · After a failure, immediate restoration admits a request before the safety check. Requiring a successful check of the restoration blocks the same request. Put the check first and both rules count one simulated write. The fixture assumes serial commands and fresh results. A stale callback in a distributed system needs its release identity verified.

`dotnet run -c Release --no-build -- resume`

```text
Safety failure | restore | request before test
Writes | on restore 1 | after test 0
Test first | both write once
```

## A good calendar can conceal an early write

Three traces end with the same room and the same success report. Which should stop the release?

[Lab.cs](Lab.cs) · A literal match rejects B for swapping independent reads. Checking only the final booking and report admits even C, whose write came before consent. The event rule accepts A and B. It stops C at the write. A matching receipt settles M7 but admission remains frozen. A second write leaves two effects to investigate. This one-operation checker assumes a complete ordered trace and one authoritative lookup. A missing event cannot establish permission.

`dotnet run -c Release --no-build -- order`

```text
Literal A | end ABC
Order AB | C freezes at write
C pending False | admit False
Repeat writes 2 | M8 leaves M7 open
```

## Two changes, the same question count

If twice as many people are asked to clarify, did the provider change?

[Lab.cs](Lab.cs) · One of four requests originally calls for a question. A scripted provider asks on a short but clear request as well. Restoring the provider and replacing one clear input with a vague one also gives two questions. Only the provider change flips a decision on the frozen inputs. Watching those four choices costs four extra proposals and can miss changes on inputs the probes omit.

`dotnet run -c Release --no-build -- mix`

```text
Asks per 4 | old 1 | provider 2 | mix 2
Probe flips | provider 1 | mix 0
Brief | Lookup to Ask
```

## The cheapest number has a missing action

Can a log with no second opinions on difficult requests justify sending all of them for review?

[Lab.cs](Lab.cs) · The observed choices recover a mean of three units for the old rule and two for always stopping. A shortcut reports one for the proposed rule because difficult reviews had no chance of being observed. The guard withholds that estimate. On the same four scripted inputs a separate comparison with no write capability costs eight versus twenty in total and gets two versus four right. These are assigned outcomes, not evidence of production benefit.

`dotnet run -c Release --no-build -- router`

```text
Mean | unchanged 3 | stop 2
Review hard | observed 1 | guard unknown
Shadow total 8 vs 20 | no writes
Correct 2/4 vs 4/4
```

## The last release gate

Try the [eight-event challenge](Final.txt) before you open the [counter](Finish.cs) or the results. Write down three counts in the order asked. If you share the lead, only a correct triple wins the tie-break against an incorrect one. Any remaining tie stands.

<details>
<summary>Compare the last two predictions with the answer key</summary>

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| 5040 192 70 | 5040 192 70 | 5040 192 70 |

Both got all three counts right. The two clients finish in a draw. The release question carries no extra point. Compare your own triple separately using the [rules](../../Contest.md).

</details>

Read the first event in the history BACDEFGH. Birch was written before approval, although both bookings end in the requested rooms. ABCDEFGH leaves the same rooms and passes the ordering checks. The eight distinct events have 40,320 possible orders. Requiring three independent pairs in the specified direction leaves 5,040. The program assigns each event a position once per permutation and keeps only positions satisfying all the stated inequalities.


## Two correct bookings and an illegal history

How many histories survive each test, and how many legal ones have a single late receipt?

[Finish.cs](Finish.cs) · Among 40,320 orders the three disjoint required pairs leave 5,040. The approval and freeze checks keep 192, rejecting 4,848 apparently successful bookings. Of the 192, exactly 70 have one late receipt. The calculation assumes complete, strictly ordered events. A late receipt by itself cannot establish a late write.

`dotnet run -c Release --no-build -- finish`

```text
Final bookings alone | accepted 5040
Also check order | accepted 192
Exactly one late receipt among legal histories | 70
```

[Worked exercise](Solution.md) · [Chapter index](../../Comparisons.md)
