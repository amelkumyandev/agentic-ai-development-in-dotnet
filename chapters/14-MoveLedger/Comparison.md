# Did a stale replay mean the original move failed?

The service moves meeting D1 from Cedar to Birch, then loses the reply. The host resends the identical approved move M7. Why might the service now say the request is stale?

## Claude Code vs. ChatGPT Codex · Round 14

A second attempt comes back stale, so what would you tell the organizer about the first?

**Play before looking.** The service deduplicates an operation ID while a receipt lives, for exactly ten minutes from the original commit. Replays never extend expiry. No version guard. M7 arrives at minutes 0, 9, 10 and 19. The interval excludes its end. Is minute 10 a new write (A yes, B no)? Count writes.

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| A 2 | A 2 | A 2 |

The receipt at zero covers minute nine. The write at ten starts another ten-minute interval covering minute nineteen.

Claude Code has 15 of 15 points. ChatGPT Codex has 15 of 15 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>

## Reproduce the C# comparison

Use PowerShell 7.3 or later at the repository root. The first command prepares the Release build and runs the starter. The second runs the comparisons locally. The last two preview the separate subscription requests. Review [the setup and limits](../../AgentRuns.md) before adding `-Live` to either preview.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 14
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 14 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 14 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 14 -Full
```


The [project guide](README.md) describes the starter, reset and full suite. Every scheduled action is local. The five outbox cases stop and restart local .NET processes with SQLite files. The partition and feed examples are local models of selected Azure Cosmos DB rules. The calendar and reminder data are synthetic. Each case tests both the useful result and the effect under examination. The application makes no model calls.

## Who moved D1?

If the replay is stale, can the host safely announce that M7 failed?

[Ledger.cs](Ledger.cs) · Each service starts at Cedar v7. The approved move reaches Birch v8, but the caller loses the reply. Without retention, the old precondition now fails. A stale retry protects the new version while leaving the cause of the first write unresolved. With the receipt, lookup and retry both return Committed. The second send is a diagnostic probe. A caller that has already confirmed the first operation can finish without sending again. A receipt costs space for a command and an outcome over the retry window.

`dotnet run -c Release --no-build`

```text
Receipts 0 | first Unknown | lookup Unknown | replay Stale
Birch v8 | writes 1
Receipts 1 | first Unknown | lookup Committed | replay Committed
Birch v8 | writes 1
```

## Can M7 overwrite Oak?

Both callers saw version 7. M8 gets there first. Which action owns version 8?

[Comparison.cs](Comparison.cs) · A lone M7 works under both policies. After M8 commits, accepting M7 on its own merits overwrites Oak, advancing the row twice. Guarding on the expected version rejects M7 as Stale. The guarded ledger has two receipts and only one write. A rejection can also be a final decision for a command. The policy serializes evaluation locally. Comparing a value at a client followed by an unconditional remote update would leave a race.

`dotnet run -c Release --no-build -- version`

```text
Guard False | M7 Committed | Birch | writes 2
Guard True | M7 Stale | Oak | writes 1
```

## Two valid versions, one seat

D1 and D2 ask for the same room at 13:00. Can checking each meeting separately keep them apart?

[Comparison.cs](Comparison.cs) · Both meetings are unchanged since the initial reads. Their versions can both pass. Ignoring the failed insertion admits both to the same slot. Enforcing the return value accepts only D1. With different hours both fit. This models a single serialized decision on fixed one-hour slots. Variable durations would need overlap checks. A room without exclusive use would have a different constraint.

`dotnet run -c Release --no-build -- room`

```text
Same slot | read D1,D2 | reserve D1
Separate slots | both admit D1,D2
```

## A retry with a new name

Keep the room and time fixed but mint a new operation ID for a second send. Does the write count stay at one?

[Comparison.cs](Comparison.cs) · Turn off version checking on both paths to isolate identity. A fresh operation looks like new work, so the same visible room hides a second write. Reuse M7 for the retry and the service finds its decision. Both paths write once if there is no retry. A genuinely new action needs its own key even when it requests the same value. The service must scope keys to the right caller and retain them for the supported interval.

`dotnet run -c Release --no-build -- key`

```text
Retry | fresh ID 2 writes | same ID 1
One send | one write either way | version guard off
```

## Exercise. M7 returns for Oak

An earlier M7 booked Birch. Which field changes when M7 returns for Oak?

[Comparison.cs](Comparison.cs) · The ID-only lookup lends Oak the receipt for Birch and returns Committed with no Oak booking. Binding all fields rejects the changed command as Conflict. Both versions answer an exact replay and leave one write, one receipt and Birch. The saved decision belongs to the original command. Overwriting it with the conflict would break a later valid replay.

`dotnet run -c Release --no-build -- exercise`

```text
Bound False | M7 Oak Committed | actual Birch | writes 1
Bound True | M7 Oak Conflict | actual Birch | writes 1
```

## Move the interruption

What does a lost reply have in common with a request that never reached the service?

[Comparison.cs](Comparison.cs) · Both start Unknown. Before delivery there is no write or receipt and the authorized retry makes the first change. After commit the host finds the saved result and sends nothing more. The uninterrupted path gives the same one-write end state. A missing record is inconclusive in a live system with requests still in flight. This fixture controls the precise cut.

`dotnet run -c Release --no-build -- loss`

```text
None | Committed -> Committed | writes 1
BeforeDelivery | Unknown -> Unknown | writes 0
AfterCommit | Unknown -> Committed | writes 1
After recovery | all Birch at 13:00 | one write
```

## What if the missing request arrives late?

After an empty lookup for M7, let the host send M8. Deliver M7 last.

[Comparison.cs](Comparison.cs) · Sending M8 immediately lets Oak win while the earlier request becomes stale. Pausing a different request leaves room for the delayed M7 to commit Birch. Each result has one write, so testing only the count misses the change. The gate is local, assumes one outstanding intent, and can block indefinitely. An operator needs a way to investigate a permanently missing operation.

`dotnet run -c Release --no-build -- pending`

```text
M8 Committed | late M7 Stale | Oak | writes 1
M8 Paused | late M7 Committed | Birch | writes 1
```

## When permission runs out

The original permission has expired. Does the right to inspect a receipt allow a new write?

[Comparison.cs](Comparison.cs) · The cached decision lets a previously undelivered M7 change the calendar after expiry. Checking the current grant blocks that write. A separate saved receipt can still confirm a prior move for an authorized reader. This is a test of dispatch policy using two supplied decisions. A real service must enforce its own authority when it accepts work.

`dotnet run -c Release --no-build -- consent`

```text
Check expiry False | Committed | writes 1
Check expiry True | Denied | writes 0
Read permission retained | existing M7 Committed
```

## An identical room, a different writer

If D1 is in Birch at 13:00 and even the version agrees, whose move was accepted?

[Comparison.cs](Comparison.cs) · M9 and M7 produce the exact same record in separate trials. Reading it suffices for a current-room question. Only the receipt distinguishes the claim that M7 committed. When M9 wrote the row the lookup for M7 remains Unknown. A view of the latest calendar and a record of command history answer different questions.

`dotnet run -c Release --no-build -- report`

```text
M9 wrote | room says Committed | M7 receipt Unknown
M7 wrote | room says Committed | M7 receipt Committed
```

## Round 14. What happens at minute ten?

One receipt lives ten minutes. Does reading it at minute nine buy another ten?

[Comparison.cs](Comparison.cs) · The fixed window runs from zero up to but excluding ten. Minute nine reuses the receipt. At ten a new write starts another window and covers nineteen. A sliding policy extends the deadline on each arrival and writes only at zero for this schedule. With just zero and ten both write twice. Sliding expiry can retain a frequently retried key indefinitely. Neither policy makes an unlimited promise.

`dotnet run -c Release --no-build -- round`

```text
Write minutes | fixed 0,10 | sliding 0
No intervening replay | both write at 0 and 10
```

## Which write can the next process find?

The calendar commits a move and the process exits. What tells another process to send a reminder for Birch?

[Outbox.cs](Outbox.cs) · All three uninterrupted paths leave version 8 and one reminder. Stop after the first commit instead. Saving the move first leaves a receipt with no record of work to send. Publishing first leaves a reminder for Birch while D1 still says Cedar. With a transactional outbox the same commit saves the move, its receipt and pending event M7:8. A fresh process reads that row, delivers it and marks it sent. This costs storage, a relay and some delay. Direct publication is adequate when the notification is explicitly optional. The two local SQLite files stand in for separate stores. A reminder is a row, with no mail sent.

`dotnet run -c Release --no-build -- publish`

```text
Restart | version/reminders | no stop all 8/1
Book first 8/0 | send first 7/1 | outbox 8/1
Attempts 0 1 1 | outbox ack 1
```

## Can a pending insert rescue a committed move?

Stop after the database accepts the event insert but before its transaction commits. Which booking and receipt survive?

[Outbox.cs](Outbox.cs) · With no fault, both paths leave version 8 and a receipt. In the split path the move and receipt commit first. When the child exits, the event in the open transaction disappears. A restart sees version 8 and no event to forward. In the joined path the move, receipt and event share the open transaction. The reopened ledger still shows Cedar at version 7 with no receipt. No reminder belongs to this uncommitted move. A wider transaction extends the interval in which other writers may wait. Separate transactions are sufficient when either outcome is allowed to survive independently. This test covers application exit with local storage still available.

`dotnet run -c Release --no-build -- rollback`

```text
Stop before event commit | version/receipts
Split 8/1 | joined 7/0
Both 0 events, 0 reminders | no stop both 8/1
```

## Which identity crosses a restart?

The consumer already has its reminder when the relay exits. Should the inbox key identify the delivery attempt or the booking event?

[Outbox.cs](Outbox.cs) · The relay reads M7:8 and delivers it. The first consumer transaction commits, then the child exits before the relay updates Sent. The next child finds M7:8 pending again. With the attempt number included in the inbox key, the consumer records M7:8/1 and M7:8/2 and writes two reminders. With the event key alone the second insertion changes zero rows and the reminder count stays at one. Both relays finish with one acknowledgment. Attempt identifiers are useful for diagnostics. Remembering completed effects needs a stable identity and retention across possible replays. The test assumes one immutable payload per event.

`dotnet run -c Release --no-build -- relay`

```text
Inbox key | attempts/reminders | no stop 1/1
Attempt 2/2 | event 2/1
Each stop 1 reminder, ack 0 | restart ack 1
```

## Can a consumer suppress the only useful attempt?

Stop immediately after the inbox insert. What does the second process conclude from a row that survived without its reminder?

[Outbox.cs](Outbox.cs) · Both normal runs make one reminder. Committing the inbox first leaves a surviving mark when the child stops. The replay then looks like a duplicate. The relay records success, yet the reminder table stays empty. A single consumer transaction loses the tentative mark on exit. Retry then adds both the mark and one Birch reminder. Each variant counts two attempts because the test records arrivals outside that transaction. A separate mark can be useful as a record of receipt if nobody interprets it as completed work. Local atomicity cannot include an unrelated email service.

`dotnet run -c Release --no-build -- inbox`

```text
Stop after inbox insert | attempts/reminders
Split 2/0 | joined 2/1
Both ack 1 on restart | no stop both 1/1
```

## Which count tells the organizer what happened?

The relay presents M7:8 twice. Is one booking receipt enough to conclude that there is one reminder?

[Outbox.cs](Outbox.cs) · Keep the event ID fixed and stop after delivering the reminder but before recording acknowledgment. Both versions record two attempts and one calendar receipt. An unconditional insert makes two reminders. With the inbox, only the first delivery changes the local reminder table. Without a stop, one delivery gives one reminder either way. If repeated notifications are acceptable, unconditional appends avoid retaining processed identifiers. Here the organizer requires one reminder per move. Storage and a retention policy are part of that promise. Neither a receipt nor an acknowledgment alone measures the visible effect.

`dotnet run -c Release --no-build -- duplicate`

```text
Same M7:8 twice | attempts/reminders
No inbox 2/2 | inbox 2/1
One booking receipt each | no stop both 1/1
```

## Where can the event commit?

The booking is in Moves under key D1. The pending event goes to Queue. What survives if its write fails?

[Partition.cs](Partition.cs) · This local model applies the ordinary Azure Cosmos DB for NoSQL transactional batch rule. The project makes no Azure calls. Give the two items different keys and our fixture uses two independent saves. If the second fails, Birch survives without an event. With the same container and key we choose one batch and that failure leaves Cedar with zero events. Putting D1 in another container also forces the split in this model. Without the fault both layouts yield Birch and one event. Grouping by meeting puts the associated writes together, but cannot put two different meeting partitions in that same batch. Separate saves suit data that can be reconstructed independently.

`dotnet run -c Release --no-build -- batch`

```text
batch | local model | event write fails
split (Birch, 0) | one batch (Cedar, 0)
Healthy | Birch and 1 event in both
Same D1 in another container | Birch and 0
```

## Can a relay replay the same event?

The receiver saw M7, but the relay missed its acknowledgment. How many distinct keys will the receiver see by the end of M8?

[Partition.cs](Partition.cs) · The sender advances its cursor only after acknowledgment. With no loss, two calls carry two different keys. Lose the first acknowledgment and both schedules send M7 twice, then M8. Appending the call number makes all three keys distinct. Retaining the original event ID gives the receiver two keys for the same three calls. A per-attempt ID can help diagnose retries. It cannot by itself identify two attempts at the same event. This local set assumes unique IDs and stable payloads. It costs one entry per remembered key and disappears on exit. Distinct key counts alone say nothing about how many reminders were stored.

`dotnet run -c Release --no-build -- identity`

```text
identity | first acknowledgment lost
Attempt keys 3 | stable keys 2 | calls 3
Next position 2 in both
Healthy | 2 calls and 2 keys in both
```

## Which room should the assistant show?

Oak at version 9 arrives before Birch at version 8. Each operation ID occurs only once. Will duplicate detection protect the display?

[Ordering.cs](Ordering.cs) · Start at Cedar, version 7. With versions 8 and 9 in order both readers show Oak. Reverse them and the last distinct arrival overwrites Oak with Birch. A version check keeps Oak. Both records are genuine. The late one still proves that M7 happened. The display needs only the highest version because each receipt contains the complete room for the same meeting. Relative edits or separate meetings would require different rules. A source that guarantees ordered delivery through the final update can use the simpler overwrite.

`dotnet run -c Release --no-build -- reverse`

```text
reverse | v9 then v8
Arrival Birch v8 | version Oak v9
v8 then v9 | Oak v9 in both
```

## Can Oak confirm the earlier move?

The view starts at version 7 and receives only 9. What evidence shows that M7 supplied version 8?

[Ordering.cs](Ordering.cs) · With both receipts, the exact M7 record supplies the answer and neither reader consults the ledger. With only M8, a guess based on the version reports Confirmed. A different operation could have occupied version 8. The second path spends one lookup on that gap. A missing entry or the M8 receipt leaves M7 unknown. Only the matching Birch receipt confirms it. The scripted ledger stands for a read authorized for D1. This question concerns the history of M7. Asking for the latest room alone would not justify the extra lookup.

`dotnet run -c Release --no-build -- gap`

```text
gap | v9 only | did M7 commit?
Infer Confirmed | verify Unknown
M7 receipt | Confirmed after 1 read
v8 then v9 | Confirmed without lookup in both
```

## Can the successful schedules hide the error?

Each receipt arrives twice. How many distinct orders leave Oak on screen after both duplicates have been discarded?

[Ordering.cs](Ordering.cs) · Choose two of four positions for Birch. Fill the others with Oak. These six orders cover exactly the fixed multiset. The last new ID wins under arrival order, so the three orders beginning with Birch succeed. The other three begin with Oak and end up showing Birch even when the last delivery repeats Oak. Keeping the greatest version succeeds in all six. Materializing the schedules keeps both passes identical and costs space for every sequence. The counts describe this tiny input space. They give no estimate of how frequently any order occurs in production.

`dotnet run -c Release --no-build -- history`

```text
history | v8 twice and v9 twice
Oak by arrival 3/6 | by version 6/6
Both suppress repeated operation IDs
```

[Worked exercise](Solution.md) · [Chapter index](../../Comparisons.md)
