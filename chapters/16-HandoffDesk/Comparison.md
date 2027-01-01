# Did the second specialist add evidence?

The specialist supplies the right directory identifier. The board type under it has changed. Which reviewer will detect that substitution?

## Claude Code vs. ChatGPT Codex · Round 16

The specialist cited the right source, but would you trust the board type in the reply?

**Play before looking.** Three specialists cite D, a copy of D, and E respectively. A second vote requires an independent original. All agree. A shared budget of two calls admits the first two specialists in order. Is a second vote established (A yes, B no)? How many independent originals have the admitted calls supplied?

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| B 1 | B 1 | B 1 |

The first two calls exhaust the budget and trace back to D. E could have changed the decision, but the host never consulted it.

Claude Code has 17 of 17 points. ChatGPT Codex has 17 of 17 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>


The [project guide](README.md) covers setup, reset and the complete suite. The specialists are scripted. The remote cases send real HTTP requests to an in-process test handler. The lab uses local processes and SQLite. No real calendar or hosted scheduling model is involved.

## Who supplied the evidence for Birch?

If the source label survives, what else can change?

[Review.cs](Review.cs) · The reply replaces whiteboard with digital under directory-31. A check that copies its evidence from that reply compares the reply with itself. An independent snapshot exposes the change. It costs storage and still depends on trustworthy current inputs. An honest disagreement returns Conflict either way.

`dotnet run -c Release --no-build`

```text
directory-31 | stored whiteboard, returned digital
Reply Birch | originals Altered
Faithful report | both Conflict
Matching records | both Birch at 13:00, no write
```

## What does a second turn buy?

How many turns does each path spend before reaching the same conclusion?

[Review.cs](Review.cs) · All four paths perform one directory read on a complete trial. With two turns available all four identify matching, conflicting and missing evidence. Under one turn the pair stops before its directory read. These are scripted turns. A real specialist would need to resolve a case the simpler design misses.

`dotnet run -c Release --no-build -- routes`

```text
Birch / Conflict / Missing | one read each at cap 2
Turns | rule 0, solo 1, pair 2, lookup 1
Cap 1 | solo Birch, pair Stop
```

## Does the note justify a read?

What if the request contains no source for the required board?

[Desk.cs](Desk.cs) · A missing note source cannot be repaired by consulting the inventory. Checking the prerequisite first saves a read here. With complete inputs both paths still read and check the inventory. An extra planning stage adds little when every request is usable.

`dotnet run -c Release --no-build -- plan`

```text
No source for need | decision and directory reads
Eager (Missing, 1) | planned (Missing, 0)
Sourced request | both read once and check boards
```

## Which read started first?

Can the directory read start before the note has arrived?

[Desk.cs](Desk.cs) · The incomplete task holds the note. The overlapping path can read before release. This saves no calls with a valid note and spends an unnecessary one with an invalid note. The room operation finishes immediately in this test. No timing advantage is measured.

`dotnet run -c Release --no-build -- parallel`

```text
Result, reads before note, total reads
Serial (Missing, 0, 0) | overlap (Missing, 1, 1)
Valid | both Birch, one read, early reads 0 vs 1
```

## A summary is a new document

Can a summary label stand in for the original note?

[Desk.cs](Desk.cs) · A summary identifies the message but cannot supply a missing original. Preserving the source field lets review find the gap. That benefit depends on faithfully filling the fields. The starter shows how a well-typed lie can still get through.

`dotnet run -c Release --no-build -- handoff`

```text
Board name survives | original source missing
Summary label Birch | typed claim Missing
With source | both Birch, no booking
```

## Which deadline binds?

A returned deadline admits a 15:00 start. What did the organizer request?

[Desk.cs](Desk.cs) · Both policies reject 15:00 against the original open interval. Changing the returned end to 16:00 fools a checker that accepts the delegated constraints. Retaining the original requires a separate update path for legitimate amendments.

`dotnet run -c Release --no-build -- window`

```text
15:00 start | reply extends deadline to 16:00
Returned goal Birch | original Altered
Unchanged window | both reject 15:00, accept 13:00
```

## The same assignment comes back

When is a revisit useful?

[Desk.cs](Desk.cs) · The pair repeats its work without new evidence. A set catches the repeated assignment earlier than the cap. Version two makes the revisit useful again. The set consumes memory and relies on a complete description of progress. Unique versions still need a bound.

`dotnet run -c Release --no-build -- cycle`

```text
A1 B1 A1 B1 | turns before stopping unresolved
Cap 4 | agent and evidence version 2
A1 B1 A2 | both allow 3 turns
```

## Two copies of one turn

How many calls are admitted by two packets that both say one?

[Desk.cs](Desk.cs) · Two local purses create two rights to spend. One shared instance serializes the accounting in this sequential trial. A copied balance is useful for planning but stale as soon as another caller spends. Independent quotas are appropriate only for genuinely independent jobs.

`dotnet run -c Release --no-build -- allowance`

```text
One remaining turn in two copied packets
Local 2 | shared 1
Cap 2 | both send twice | cap 0 neither sends
```

## Two correct proposals and two writes

What if a specialist and its coordinator can both submit M7?

[Desk.cs](Desk.cs) · The same approved suggestion produces one append per permitted writer. Restricting the specialist to proposing avoids one duplicate. Neither path writes without approval or on conflict. A single writer still needs the retry protection from Chapter 14.

`dotnet run -c Release --no-build -- owner`

```text
Approved M7 | proposal, accepted writes
Both writers (Birch, 2) | host only (Birch, 1)
No approval or a conflict | both zero writes
```

## Replace the room specialist

Which path can finish with one scripted turn remaining?

[Desk.cs](Desk.cs) · Use a room and date key to answer the fixed question. A missing key leaves the answer unknown. A present row still goes through review. The lookup trades a scripted turn for reliance on a structured index. It cannot interpret an ambiguous request on its own.

`dotnet run -c Release --no-build -- exercise`

```text
One turn offered | result, turns, reads
Team Stop 1 0 | local lookup Birch 1 1
Wrong day or room | both Unknown with two turns
Conflict preserved | zero turns stop both
```

## Who received the question?

The discovery address stays fixed. The Agent Card advertises another service for the same protocol and version. Does that permit sending D1 there?

[Wire.cs](Wire.cs) · Each path asks the same simulated directory for the card. Both accept one JSON-RPC interface for A2A 1.0. Change only the advertised URL and the caller that follows it delivers the full equipment question to elsewhere.invalid. Requiring the exact configured address prevents that POST. Both send once when the two addresses agree. The handler inspects the received bytes and records the destination. All messages stay in one process. A fixed endpoint makes legitimate migrations an operational decision. If configuration already identifies a stable endpoint and contract, discovery itself may add no value. Matching a string cannot authenticate a publisher or make an answer reliable.

`dotnet run -c Release --no-build -- card`

```text
Agent Card | research messages delivered
Other URL: use card 1 | pinned 0
Known URL: use card 1 | pinned 1
```

## What did the specialist finish?

The first response contains a task identifier. Can you retrieve the work without sending the question twice?

[Wire.cs](Wire.cs) · Each caller can submit one message. A second Start is refused before even fetching another card. If the initial response includes the finished artifact, reading only that response and tracking the task both yield A1 in two HTTP exchanges including discovery. When T7 is still working, the first path returns pending. The tracking path spends one extra request on GetTask with the original ID. The handler validates both the question and the ID, and the coordinator compares the returned task and context. One poll suffices in this fixture. A slow service could still be working. Polling adds traffic and requires a saved identifier. A caller that promises only to acknowledge submission can return pending without incurring that cost.

`dotnet run -c Release --no-build -- submit`

```text
SendMessage | one submission per trial
Working: first reply pending | track T7 A1
Complete: first reply A1 | track T7 A1
```

## Did T7 stop?

The organizer withdraws the request while T7 is working. What would a person inspecting the specialist find after the caller leaves?

[Wire.cs](Wire.cs) · The baseline stops asking and sends nothing. The simulated desk can still finish T7 and create A1. Calling CancelTask before completion instead leaves T7 canceled and no artifact. In the second schedule the specialist finishes before it processes cancellation. The handler returns a JSON-RPC error. A final GetTask finds A1, exactly the result the other desk retained. The output reports the specialist’s state from the test harness. A caller that left could not know it. Cancellation and the extra read use up to two more exchanges. Leaving is cheaper if finishing a harmless lookup is acceptable. Neither choice restores permission to act. Timeouts, unsupported cancellation and unreachable status records would need a separate unresolved state.

`dotnet run -c Release --no-build -- cancel`

```text
Withdraw T7 | final state at specialist
Before finish: leave A1 | CancelTask canceled
Race: leave A1 | CancelTask + GetTask A1
```

## Which completed results belong to this request?

T7 in context C1 can contribute one result before logical tick ten. How many deliveries survive each change to its identity, timing or multiplicity?

[Remote.cs](Remote.cs) · The caller first submits one real HTTP message to the local handler and retrieves T7. The test then replays copies of that result. Completion alone accepts T8, counts two copies of T7, admits the result at closure and accepts context C2. Matching the original task and context, checking the exclusive deadline and remembering a previous acceptance leave only the first timely T7 in the repeat trial. Both paths accept one clean T7 at nine. The counter is scoped to one serial batch and costs one integer per open task. It cannot protect a new process. A single direct return with guaranteed association and no redelivery may need no such record.

`dotnet run -c Release --no-build -- match`

```text
Kept | T8 / repeat / late / C2
Completed 1/2/1/1 | matched once in time 0/1/0/0
T7 in C1 at tick 9: both keep 1. Close at 10.
```

## Do both citations support Birch?

The specialist returned the two expected source identifiers. Can the coordinator infer a digital board at 13:00 UTC?

[Remote.cs](Remote.cs) · The task, context, time of delivery, artifact and citation order are identical in every trial. Checking the identifiers alone accepts each. The second path compares the original meeting requirement and inventory with the desired room, time and board. A digital board at the requested start passes both. A whiteboard, an unavailable inventory row or the right equipment an hour later all require review. The caller needs access to those original records and one lookup per citation until the first failure. A trusted service that already attests these exact facts may remove that cost. Here fits is a finding about one fixed snapshot. It neither reserves Birch nor proves availability after the records change.

`dotnet run -c Release --no-build -- cite`

```text
D1 | citation IDs / original records
Whiteboard: fits/review | Digital: fits/fits
Absent: fits/review | wrong time: fits/review
```

## Three labels on one observation

How many original observations do the three reports supply?

[Votes.cs](Votes.cs) · Document identity counts copies separately. Grouping by the trusted origin collapses them before counting. That requires lineage metadata. Two different origin labels do not establish statistical independence.

`dotnet run -c Release --no-build -- origins`

```text
D, copy, summary | three endorsements of Birch
Documents 3 | independent originals 1
D and E | both count two, contents disagree
```

## Can a unanimous vote be wrong?

Each path is given the same current directory record. Does the decision use it?

[Votes.cs](Votes.cs) · All three votes depend on D. The current directory E contradicts it. Both paths receive the same evidence and only the second requires E to support the majority. Missing or obsolete evidence also triggers review. Counting votes is enough only if the requirement is to report a preference.

`dotnet run -c Release --no-build -- majority`

```text
3 votes from D | one E read each, whiteboard
Majority Birch | current evidence Review
E digital | both Birch | tied vote both Review
```

## Two votes, one source

Under the frozen two-call allowance, is a second independent source established?

[Votes.cs](Votes.cs) · Admissions come before counting. The two allowed reports agree and both trace to D. Raising the cap or moving E into the admitted prefix changes the count. The fixture makes E agree for this round. The original blind answers stand.

`dotnet run -c Release --no-build -- round`

```text
D, copy of D, E | all agree | two calls
Labels 2 | originals 1 | B 1
D then E | two originals | cap 3 also gives two
```

## Can two atomic debits overspend one call?

Both workers read one before either debits the allowance. Will a thread-safe decrement keep the second worker from calling?

[Capacity.cs](Capacity.cs) · Each worker sees one. The separate debit completes twice, once from one and once from zero. The program counts two actual entries to the scripted dispatch and a balance of minus one. CompareExchange allows only a change from one to zero. The losing worker sees the old value zero at that operation and returns. Either worker can win. In sequence even the separate check suffices because the second read sees zero. The barrier controls the test order and would add needless waiting in the host. The atomic operation requires the same memory location and protects just this single unit. It grants no booking rights.

`dotnet run -c Release --no-build -- race`

```text
Two workers | one remaining call
Calls | check then debit 2 | reserve 1
Left | -1 vs 0
In turn | both send 1 and finish at 0
```

## Can a missing reply fund a second call?

The final reservation has no reply. A second caller gets one attempt before evidence arrives. How many calls might the job send?

[Capacity.cs](Capacity.cs) · The immediate refund treats an unknown outcome as a release. It admits the second caller even when the first call was sent. The later receipt cannot recall either call. The cautious policy holds the allowance until it can charge the send or release a confirmed unused slot. Holding has a cost. When the original never left, the waiting caller has already missed its turn by the time the proof arrives. Both release once on two definitive unused reports. Immediate release works when the owner can already establish that dispatch was impossible. This ticket has one serial owner and receives scripted evidence.

`dotnet run -c Release --no-build -- settle`

```text
One reservation | no reply at first
Sent | refund now 2 calls | hold 1
Late proof | Released vs Spent
Not sent | hold misses turn, then releases
Known unused | both refund once on two reports
```

## Whose last call did each process reserve?

Two child processes each observe one free call. Does an atomic operation in each child enforce the limit for their common job?

[LabStore.cs](LabStore.cs) · Both children record readiness before either can reserve. Each gets one attempt. Two private integers each permit the change from one to zero. The shared audit file shows two grants, two sends and two replies even though the private path never touches the job balance. The conditional update tests the one shared row in the transaction that records the winner. The second writer changes zero rows and cannot dispatch. One child alone succeeds either way. Private storage suffices for a single owner. Shared admission introduces database writes and contention. This trial uses two real processes on one machine and represents dispatch with a committed local row.

`dotnet run -c Release --no-build -- processes`

```text
Two processes | one job
Calls | private 2 | shared 1
Grants | private 2 | shared 1
One worker | both send 1
```

## Which record can settle the dispute?

Two summaries of D disagree about the digital board. Copy and E are available in that order. Which one merits the final call?

[Lab.cs](Lab.cs) · The name rule spends its only call on Copy. The coordinator traces that reply to the same obsolete D and stops. Checking the original before selection skips Copy and asks E. The current Whiteboard rules out Birch for this request. With E alone both policies reject Whiteboard and accept a Digital control. With Copy alone both stop, but the origin check saves a call. No allowance means no call. A catalog that guarantees one name per independent current record could use the simpler name test. Here the host pays to retain trusted ancestry and a designation of currency. The fixture does not discover independence from text.

`dotnet run -c Release --no-build -- resolve`

```text
Digital required | two summaries of D disagree
Name asks Copy Stop | root asks E Reject
E alone | reject Whiteboard, accept Digital
Copy only | both stop, root spends 0
No calls left | both stop
```

## Does a favorable review restore permission?

Change E to Digital for both policies. The organizer withdraws while the review is in flight. Can the host still submit M7?

[Lab.cs](Lab.cs) · A saved approval admits one write after withdrawal. Checking current permission at the serialized handoff stops it. Both spend one review call and keep the same favorable observation. Reverse the order so the write leaves before withdrawal and both see one accepted M7 in this calendar. Losing the reply requires a separate authorized read. Hiding the receipt leaves Unknown despite the actual write. Without withdrawal both confirm one write. A saved decision suffices only while its validity is guaranteed. Current checks cost coordination and cover the host boundary alone. The in-memory calendar accepts requests already released and keeps read permission independent.

`dotnet run -c Release --no-build -- withdraw`

```text
M7 | one favorable review, one call spent
Writes after withdrawal | cached 1 | gate 0
hold send withdraw fits block
hold send fits write withdraw lost read
In transit | 1 write, no proof = Unknown
```

## What did the worker spend before it exited?

The worker has a durable grant and no reply. Does a second worker get permission to send when the original exits on either side of dispatch?

[LabStore.cs](LabStore.cs) · Every interrupted worker leaves one grant and zero replies. Before dispatch, the complete local call log proves there was no send. Both policies then grant the replacement and only one call goes out. After dispatch an automatic refund produces two calls. Reconciliation keeps the credit spent and the replacement cannot send. No exit gives one grant, one call and one reply under either policy. Reading the log costs another operation. A bare refund is sound only with independent assurance of no dispatch. Absence proves that here because this insert is dispatch and its only possible writer has exited. A missing local log entry cannot rule out an in-flight network request.

`dotnet run -c Release --no-build -- crash`

```text
Worker exit | same missing reply
After send | refund 2 calls | reconcile 1
After send | proved spent, 0 replies
Before send | both grant twice, send once
No exit | both grant once, send once, 1 reply
```

[Worked exercise](Solution.md) · [Chapter index](../../Comparisons.md)
