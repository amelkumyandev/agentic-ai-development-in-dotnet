# What happens to a second reader?

A caller has received the first event of a slow room lookup. A second caller asks for an ordinary lookup. Suppose the downstream directory allows only one active read. Where does the second request stop?

## Claude Code vs. ChatGPT Codex · Round 13

Let the slow reader receive one event, then predict what the server will send the second caller.

**Play before looking.** One slot per tenant. A1 opens, B1 opens, A2 tries, A1 disconnects, A3 tries, cancellation of A1 completes, A4 tries. Rejected requests never queue. Release a slot only on completed cancellation. Does A3 start (A yes, B no)? Count admitted requests across both tenants.

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| B 3 | B 3 | B 3 |

A1 still owns its slot when A3 arrives. A1, B1 and A4 start. A disconnect alone cannot prove that capacity is free.

Claude Code has 14 of 14 points. ChatGPT Codex has 14 of 14 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>

## Reproduce the C# comparison

Use PowerShell 7.3 or later at the repository root. The first command prepares the Release build and runs the starter. The second runs the comparisons locally. The last two preview the separate subscription requests. Review [the setup and limits](../../AgentRuns.md) before adding `-Live` to either preview.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 13
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 13 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 13 -Full
```


The [project guide](README.md) describes the starter, reset and full suite. Every scheduled action is local. Only the starter and exercise use real HTTP. Other cases isolate scheduling decisions in memory. The synthetic directory makes no bookings. Each case tests both the useful result and the effect under examination. The application makes no model calls.

## When does the second caller get an answer?

Call Birch after the first event, while the slow request is still open. How many simultaneous directory reads does each admission policy permit?

[Loopback.cs](Loopback.cs) · Two permits let the ordinary caller finish with three records before the slow connection closes. With one permit, Wait(0) refuses the second request immediately. It sees 429 and an empty body. That rejection protects a directory which allows only one active read. It also turns work away unnecessarily if two reads are affordable. The caller closes the first stream, checks the server’s cancellation observation and then tries again. Both hosts now serve all three records. Repeating only the refusal could leave a leaked slot undetected. We run Kestrel on loopback and compare the ordering of fresh identifiers, without drawing throughput conclusions.

`dotnet run -c Release --no-build`

```text
Two slots | second request 200 | 3 events
Closing the slow reader.
Read cancelled. Capacity released.
c2fee2dac62d47c294933cbf4c6893bd 1 Reading
c2fee2dac62d47c294933cbf4c6893bd 2 Found Birch
c2fee2dac62d47c294933cbf4c6893bd 3 Read complete
One slot | second request 429 | 0 events
Closing the slow reader.
Read cancelled. Capacity released.
1da68ca9bd1143708d0961024fcbab3c 1 Reading
1da68ca9bd1143708d0961024fcbab3c 2 Found Birch
1da68ca9bd1143708d0961024fcbab3c 3 Read complete
```

## A new request starts at two

Does crossing an await create a new run? Try crossing a scope boundary instead.

[Ownership.cs](Ownership.cs) · Within one scope both registrations return the same object after suspension. Resolve in B and the singleton reuses A’s identifier and increments its counter. The scoped service gives B event one. This happens with serialized accesses, so locking an increment would leave the ownership error intact. One instance per request costs a new allocation but limits the state shared by readers. A stateless service may be shared. A request scope alone cannot preserve a run across reconnects.

`dotnet run -c Release --no-build -- scope`

```text
B | singleton 2 | scoped 1
Same ID as A | True / False
Within A after await | same ID, event 2 in both
```

## Can progress stand in for completion?

What can the organizer say if the connection ends just after Found Birch?

[Ownership.cs](Ownership.cs) · One rule accepts any nonempty progress unless it ends in failure. The second rule waits for the complete ordered sequence. A truncated prefix wins early approval under the first rule and remains Unknown under the second. Both accept the full observation and expose a terminal failure. Even the final label needs its predecessors in this protocol. A reader that only updates a progress indicator can show the first line immediately. A completion claim needs stronger evidence, which costs state or a validated summary.

`dotnet run -c Release --no-build -- stream`

```text
Reading | any Done | end Unknown
Found Birch | any Done | end Unknown
Read complete | any Done | end Done
Failed | any Failed | end Failed
```

## A read after cancellation

If the caller leaves before dispatch, does the tool still inspect the directory?

[Ownership.cs](Ownership.cs) · Hold the tool on a test signal. Withdraw the caller and then open the gate. With no caller token the read count reaches one. With the token a cancellation check stops the read. Both perform one read for an active caller. Propagation adds a contract to the tool and is appropriate for this request-owned lookup. An independently accepted job may have a different owner. Even a successful check cannot prevent cancellation in the gap before a remote side effect.

`dotnet run -c Release --no-build -- abort`

```text
Closed True | no token 1 | passed 0
Closed False | no token 1 | passed 1
```

## A permit lost on failure

After a directory error, can another caller enter?

[Ownership.cs](Ownership.cs) · The ordinary success path returns the single permit under either policy. On the fault path an exception skips the release at the end of the successful operation. Cleanup in finally still returns the acquired permit. The subsequent probe is the deciding observation. The catch consumes a deliberate test error to allow that probe. A production caller still needs the error. Keep cleanup tied to the successful acquisition and do not release a permit that was refused.

`dotnet run -c Release --no-build -- cleanup`

```text
Fault True | tail False | finally True
Fault False | tail True | finally True
```

## Who owns a deferred read?

Can an accepted job borrow the previous request’s directory reader?

[Ownership.cs](Ownership.cs) · After request disposal the borrowed service reports Disposed. Passing the room value to work with its own scope still reads Birch. Both succeed before disposal. This is an explicit handoff in one process. A fresh lifetime costs creation and disposal and still needs separate authority to do the work. Keep a short read in the request if it serves only that caller. A new scope supplies neither storage nor restart recovery.

`dotnet run -c Release --no-build -- worker`

```text
Late True | borrowed Disposed | own scope Birch
Late False | borrowed Birch | own scope Birch
```

## Can a sequential test catch the bug?

Does the second attempt test a limit of one if the first permit has already been released?

[Ownership.cs](Ownership.cs) · Both hosts admit a request after release. Try before release and only the one-slot host refuses. Each path returns its permits. A sequential test costs less coordination and checks recovery. It cannot establish a bound under overlap. The starter repeats that ordering across HTTP using the actual first line as a signal. A delay alone would leave the relative order uncertain.

`dotnet run -c Release --no-build -- capacity`

```text
Slots 1 | refused after False | during True
Slots 2 | refused after False | during False
```

## The caller left or the clock expired

Keep the reader connected and expire just the slow operation. Which observation changes?

[Loopback.cs](Loopback.cs) · Run both schedules at each capacity. The linked token is signalled on both paths. The source flags distinguish Disconnect from Deadline. In the deadline run the client keeps the stream open until the handler reports cleanup. The following normal read succeeds because only the slow route uses the deadline. Timer dispatch costs a registration and this test does not measure timer precision. One combined signal suffices to stop work if no record of the reason is needed.

`dotnet run -c Release --no-build -- exercise`

```text
Slots 2 | linked Stop/Stop | sources Disconnect/Deadline
Slots 1 | linked Stop/Stop | sources Disconnect/Deadline
All four | one slow event, fresh read 1 2 3
```

## Two signals at once

If two flags are already true when the catch filters run, which one came first?

[Ownership.cs](Ownership.cs) · A priority rule reports Caller because that branch wins. A two-flag observation says Both. Neither can recover the chronology. The single-signal controls agree, as does the case with no cancellation. Prioritization is sufficient for selecting one cleanup action. Keep both observations when the distinction matters and avoid attributing causality to the branch order.

`dotnet run -c Release --no-build -- signals`

```text
True/True | first Caller | flags Both
False/True | first Deadline | flags Deadline
True/False | first Caller | flags Caller
False/False | first Neither | flags Neither
```

## Which A caller took the slot?

Can a release policy change who starts while leaving the total unchanged?

[Ownership.cs](Ownership.cs) · Treat the first character as the tenant and retain the specific owner. On disconnect, releasing A1 immediately admits A3. The subsequent completion for A1 must not erase the newer owner. Waiting for completion admits A4 instead. A1 and B1 enter in both runs. Without the intervening attempt both policies admit the same three names. Holding the slot can reject useful work while cleanup runs. Early release is valid only if the resource has already been relinquished.

`dotnet run -c Release --no-build -- round`

```text
A3 | release on close A1B1A3 | on completion A1B1A4
Round 13 | B 3
Without A3 | both A1B1A4
```

## How far did the producer get?

One update fits in the channel. Can the writer ask the source for update 3 before the first read?

[Pressure.cs](Pressure.cs) · Before anybody reads, DropOldest keeps replacing the one buffered item. We pull all three scripted updates and see only 3. Wait suspends the second write, so one item is buffered and another is already in the producer. Pull 3 has to wait. The reader then sees 123 in order. With one update both paths deliver 1. Dropping stale snapshots suits a display that needs only the newest value. Waiting preserves each item here at the cost of holding the producer open. The count stops at this producer. A remote model or network buffer could run ahead independently.

`dotnet run -c Release --no-build -- buffer`

```text
Before read | DropOldest 3 | Wait 2 pulls
Seen | 3 vs 123
Single update | both see 1
```

## Where did the result go?

If progress already fills the channel, how does the caller learn that the directory returned Birch?

[Pressure.cs](Pressure.cs) · Both producers finish. With an empty channel each returns Birch to the caller. Put Reading in the one available slot and DropWrite discards the incoming Birch. The stream alone now leaves the caller with Unknown. The second producer returns its result through the task, so losing progress cannot erase the answer. This adds a completion path the caller must observe. A single lossless stream may suffice if the consumer can always drain it. Neither route stores a durable receipt or proves that a remote client received one.

`dotnet run -c Release --no-build -- receipt`

```text
Full | stream Unknown | task Birch
Empty | both Birch
```

## Who gets the second permit?

Three requests arrive in order A, A, B. With two available permits, can both policies admit two requests and disagree on which tenant loses?

[Fairness.cs](Fairness.cs) · Read each trace as admitted tenants followed by a slash and the refused tenants. Each request holds its lease until all have arrived. A shared pool grants both A requests. With one permit per tenant the second A fails and B succeeds. A single request per tenant succeeds either way. Remove B entirely and the split strands one permit while A is refused. A shared pool can therefore use more capacity on a skewed workload. These two fixed partitions represent two known tenants. Creating another partition per unverified label would change the budget.

`dotnet run -c Release --no-build -- tenants`

```text
AAB | shared AA/B | split AB/A
Admitted/refused | AB both AB/ | AA AA/ vs A/A
```

## Which tenant spent the waiting time?

One A and one B are already active. Which of the next requests A, A, B wait when the host can queue two permits?

[Fairness.cs](Fairness.cs) · Both active requests hold their permits from tick 0 to tick 3. Every extra request asks for one permit at tick 0. The shared queue admits two A waiters and rejects B. The split reserves one waiting place for each tenant, so the second A is refused and B waits. Read the letters as waited/refused. Each policy charges two waiters three ticks apiece. The total of six hides which tenant got service. With only A and B arriving both wait. The three ticks are assigned to this schedule. Wall time is unmeasured. Splitting can leave a place unused when all demand comes from A. The test checks that all leases return and no waiter remains.

`dotnet run -c Release --no-build -- queue`

```text
Queued | shared AA/B 6 | split AB/A 6
Waited/refused and total ticks | AB both wait 3 each
```

## When is a cancelled slot free?

Cancellation has been requested and the first run still has cleanup to do. Can a second acquisition succeed?

[Fairness.cs](Fairness.cs) · The test fixes the next arrival either inside cleanup or after it. Disposing the one lease on the cancellation signal lets a second request in during cleanup. Keeping it through cleanup refuses that request. Both allow a later arrival and a final probe, so a test that checks only for leaks would miss the overlap. Hold the permit while cleanup still occupies the resource it represents. If cleanup uses an unrelated resource, holding it longer can needlessly refuse useful work. The schedule models cleanup with a flag and uses real leases. It does not time a disconnect.

`dotnet run -c Release --no-build -- cancellation`

```text
During cleanup | early True | held False
After cleanup | both admit | probe succeeds
```

## Who owns the last permit?

Two hosts each have a limit of one. Can a provider with one remaining slot receive two overlapping requests?

[Scale.cs](Scale.cs) · The first admission holds a permit during the second attempt. With a separate gate the second host still sees one free slot. Point both hosts at the same gate and the immediate attempt fails. Both release every permit they acquire. Let the first finish before the second arrives and the peak is one in both runs. Separate gates suffice for separate provider accounts with independent limits. A shared budget requires coordination, with a decision about what to do if the coordinator cannot answer. Two objects in one process model the ownership error. No distributed service or actual provider is involved.

`dotnet run -c Release --no-build -- quota`

```text
quota | local peak 2 | shared peak 1
Sequential | peak 1 in both
Overlap    | provider allows 1 active call
```

## Which tenant never finishes?

One job finishes on each of four turns. Has every tenant received any service?

[Scale.cs](Scale.cs) · A arrives on every turn. B joins just behind the first A. Strict priority selects a fresh A even when B is older. First in, first out (FIFO) gives B the second turn and leaves the latest A waiting. With only A both policies empty the queue. Extend the arrival pattern and an A is always ready, so priority can defer B forever. Priority makes sense for an explicit emergency class that can legitimately preempt routine work. Arrival order requires tracking the queue and can make urgent callers wait. These are unit jobs on logical turns. Service duration, queue limits and simultaneous workers would need separate tests.

`dotnet run -c Release --no-build -- starvation`

```text
starvation | priority AAAA | FIFO ABAA
A alone    | both AAAA, nobody waiting
A priority | left B
In order   | left A
```

## A second connection or a second run?

The reader has processed event 1. How many times must the scripted agent run to recover the last two events?

[Replay.cs](Replay.cs) · The agent has already produced all three events when the reader loses its connection. Reissuing the request calls Start again and appends a second 1 to the reader’s history. The saved run can instead supply only IDs greater than the reader’s last processed ID. An uninterrupted reader sees 1, 2, 3 either way. Starting again can be simpler for a cheap repeatable read if the consumer discards its earlier results. Replaying a suffix costs retained state and requires a trusted association with the same run. An in-memory event array cannot survive a process restart.

`dotnet run -c Release --no-build -- resume`

```text
resume | restart calls 2 | replay calls 1
Connected | both 1 call, events 1 2 3
Restart   | 1 1 2 3
Replay    | 1 2 3
```

## Which event fell out of the window?

If the reader processed 1 and the oldest retained event is 3, can the host safely send just 3?

[Replay.cs](Replay.cs) · The missing event was the one that named Birch. Filtering by the reader’s position returns 3 even though 2 has expired. The gap check expects a contiguous tail and accepts the boundary where the next expected ID is exactly the first retained ID. With a gap, the host returns a snapshot at version 3 containing both the room and the completion state. A snapshot costs storage and has to agree with the event version. A suffix is sufficient if retention covers every admitted reconnect. A state snapshot alone cannot reconstruct a required audit trail.

`dotnet run -c Release --no-build -- expiry`

```text
expiry | suffix 3 | snapshot 3 Found Birch, Read complete
Kept 2 3 | after 1 both return events 2 3
Kept 3   | after 2 return 3, after 3 no events
```

## Is event 2 enough to identify a reader?

Keep the event ID fixed. Change only the viewer and then only the run. Which requests still return Birch?

[Replay.cs](Replay.cs) · Ann can read event 2 of R1 with either rule. Selecting by event ID alone also returns the same saved text to Ben or when Ann asks for R2. The second path checks the viewer and run before selecting any event. In this fixture both checks are necessary. A reader already restricted to the correct authorized stream can use the event number alone within that stream. Establishing that restriction costs a trusted identity and a current authorization decision. The names here are test inputs. They provide no authentication, and a real policy may allow delegates or withdraw access during a run.

`dotnet run -c Release --no-build -- identity`

```text
identity | ID only Found Birch | bound Denied
ID only | own Found Birch | Ben Found Birch | R2 Found Birch
Bound | own Found Birch | Ben Denied | R2 Denied
```

[Worked exercise](Solution.md) · [Chapter index](../../Comparisons.md)
