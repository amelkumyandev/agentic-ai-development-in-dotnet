# Did M7 already happen?

A worker restarts just as approval expires. Is the meeting in Birch, and should the worker submit another move?

## Claude Code vs. ChatGPT Codex · Round 15

Keep a running maximum as the commands arrive. Check how each contender handles the tie.

**Play before looking.** A lease issues increasing fences. The store accepts a command only if its fence exceeds the largest previously accepted fence. Starting at zero, arrivals are 2, 1, 4, 4, 3, 5, 2. Does the second 4 commit (A yes, B no)? Count accepted commands.

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| B 3 | B 3 | B 3 |

Only new highs 2, 4 and 5 pass. A duplicate fence four fails the strict comparison.

Claude Code has 16 of 16 points. ChatGPT Codex has 16 of 16 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>

## Reproduce the C# comparison

Use PowerShell 7.3 or later at the repository root. The first command prepares the Release build and runs the starter. The second runs the comparisons locally. The last two preview the separate subscription requests. Review [the setup and limits](../../AgentRuns.md) before adding `-Live` to either preview.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 15
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 15 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 15 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 15 -Full
```


The [project guide](README.md) describes the starter, reset and full suite. Every scheduled action is local. The restart tests interrupt local processes with file-backed state. The replay experiment uses the Durable Task executor with a small synthetic history. The decision tests use SQLite. All people, bookings and notices are fictional. Each case tests both the useful result and the effect under examination. The application makes no model calls.

## Did M7 already happen?

A child exits after recording the move. Before reading the ledger, predict the answer at 12:00 and again at 12:10.

[Scenarios.cs](Scenarios.cs) · The saved state says Pending on both starts. A clock-first worker sends again while the approval still holds and writes a duplicate. At expiry it stops with a real booking that it cannot explain. Reading the exact receipt first confirms one earlier change at either time. Reading costs another operation and requires permission to see that decision. This receiver deliberately counts every submission. A second restart from Complete skips both policies and cannot repair a duplicate already recorded.

`dotnet run -c Release --no-build`

```text
After commit | decision and receipt count
Blind (Submitted, 2) | read (Confirmed, 1)
Expiry | blind (Expired, 1) | read (Confirmed, 1)
Each completed case resumed again without a write
```

## What does unfinished mean?

Waiting and Pending both look unfinished. Which may submit a move?

[Recovery.cs](Recovery.cs) · The completion flag alone lets a waiting request through the dispatch checks. Keeping the phase stops it before any write. Both choices recognize an already complete run. A flag is enough for a task that truly has only two meaningful states. This task must also wait for approval or review. Each additional state needs a defined way in and out.

`dotnet run -c Release --no-build -- state`

```text
Waiting for approval | submissions
Flag 1 | phase 0
Complete | both skip | Review holds
```

## Stop one line earlier

Move the interruption from after the booking to just before it. Which fact survives both exits?

[Journal.cs](Journal.cs) · The parent waits for a dedicated child process and reopens two SQLite files. A durable Pending record survives either exit. When no old request can still arrive, an empty ledger permits one authorized send. A matching receipt permits confirmation. The earlier stop at expiry produces zero bookings. With a clean exit the worker has already saved Complete. This is process termination at statement boundaries on local storage. Hardware failure and simultaneous writers remain untested.

`dotnet run -c Release --no-build -- checkpoint`

```text
Receipt first | worker stopped on either side
Before (Submitted, 1) | after (Confirmed, 1)
Before at expiry (Expired, 0) | clean (Complete, 1)
```

## How strong is an empty read?

What if the read could miss an earlier booking?

[Recovery.cs](Recovery.cs) · Both stores are physically empty in this fixture. The first reader assumes this is authoritative. The other refuses to infer absence from a weak read. It leaves the work pending until a decisive observation is possible. A matching positive record can still resolve the operation. Holding costs time and storage. In a local single-writer test with no other attempt in flight the extra delay serves no purpose.

`dotnet run -c Release --no-build -- receipts`

```text
Same empty read | decision and receipt count
Assume final (Submitted, 1) | weak (Unknown, 0)
Matching receipt (Confirmed, 1)
```

## M7 for another room

A saved M7 says Birch and the receipt says Oak. Is the operation complete?

[Recovery.cs](Recovery.cs) · Key-only matching accepts the wrong command. Comparing the whole requested move catches the room difference. Two rows for the same key also need review under this one-row contract. Both policies recognize a single exact receipt. The test leaves conflicting evidence in place for investigation. Reading the entire ledger is suitable for this tiny fixture. A large service can index by operation and still check the complete command.

`dotnet run -c Release --no-build -- conflict`

```text
M7 names Oak | checkpoint asks for Birch
ID Confirmed | full Conflict
Two M7 rows Conflict | one exact row Confirmed
```

## The organizer replies tomorrow

If the waiting object disappears, what can the next handler load?

[Scenarios.cs](Scenarios.cs) · Both paths work while memory survives. Dropping the only reference loses the local wait. The saved path reloads it and accepts one correlated reply. The callback changes the phase to Ready and creates no booking. The extra write and later read pay for a wait that can span workers. Losing a reference here is scripted. The starter demonstrates a real process boundary.

`dotnet run -c Release --no-build -- wait`

```text
Reached Ready after losing the waiting object
Local False | checkpoint True
Object retained | both Ready | no calendar write
```

## Can yesterday’s answer release today’s request?

Revision two approves the same operation as revision three. What does the handler do?

[Recovery.cs](Recovery.cs) · An uncorrelated callback accepts the stale response. The checked path leaves the wait intact. A fresh approval lets us run a separate withdrawal test. Cached permission causes a new submission, while a current denial stops it. The right to look up a completed move is separate. An authenticated callback and a trusted permission decision are inputs to this example.

`dotnet run -c Release --no-build -- consent`

```text
Revision 2 answers revision 3
Unchecked True | correlated False
Withdrawn | cached (Submitted, 1) | live (Denied, 0)
Existing receipt Confirmed with read permission
```

## Readable data from a future worker

The JSON still has familiar fields. Can this version interpret them?

[Scenarios.cs](Scenarios.cs) · Ignoring the future schema sends one move. Requiring a known version stops it. Both paths accept version two. A check on a version field is a narrow guard for a record that can still be deserialized. Malformed data and incompatible wire types can fail earlier. Halting on every new version also rejects harmless extensions until a reader has a supported interpretation.

`dotnet run -c Release --no-build -- schema`

```text
Future format with the same readable fields
Ignore (Submitted, 1) | check (Incompatible, 0)
Schema 2 | one write either way
```

## Exercise. The rules changed overnight

A checkpoint has the right format but cites policy six. Can a worker running policy seven dispatch it?

[Scenarios.cs](Scenarios.cs) · A format check alone accepts old authority. Comparing policy revisions holds a new effect for review. An absent revision also stops a new send. An exact receipt still proves a completed operation under the older grant. This ordering assumes the caller can read the receipt. Checking revision equality is conservative when policy changes are harmless. Deciding compatibility needs an explicit rule.

`dotnet run -c Release --no-build -- exercise`

```text
Saved policy 6 | current policy 7
Skip (Submitted, 1) | enforce (Review, 0)
Missing Review | current Submitted | past Confirmed
```

## What kind of recovery does this failure need?

If equipment is essential and cannot be supplied, should a retry repeat the room change?

[Scenarios.cs](Scenarios.cs) · Always retry gives the same instruction for three different histories. With definitive absence and permission, retry can make progress. With uncertain delivery, review prevents an unsupported second action. With a confirmed room change and failed required equipment, compensation is a proposal for a new authorized action. This selector does no writes. Both paths finish when nothing failed. The saga tests show why a proposed correction can itself be unsafe.

`dotnet run -c Release --no-build -- choice`

```text
No move / uncertain / moved but equipment required
Blind Retry/Retry/Retry | Retry/Review/Compensate
Success | both Done | no plan executes a write
```

## Which clock should replay use?

At noon the workflow chose Inspect for M7. The result arrives exactly when approval expires. Which activity must replay find at position zero?

[Replay.cs](Replay.cs) · The local Durable Task Core executor first emits one request for Inspect. We capture its name, version, input and sequence number in a synthetic history, then supply the local result Birch. A fresh executor replays the old decision before consuming the new completion. One tick before 12:10 UTC both versions agree with the stored name. At the boundary a scripted wall clock picks Escalate. Core 3.11.3 reports a nondeterministic orchestration failure. The context clock still gives noon at that step and replay returns Birch. No proposed action is dispatched to a service. Recording history costs storage and replay work. A fresh authorization decision has to consider current time, and here a new move at 12:10 is too late.

`dotnet run -c Release --no-build -- clock`

```text
Durable Task | M7 decision at 12:00 UTC
clock | wall Mismatch | recorded Birch
Before 12:10 | both replay Inspect and return Birch
At 12:10 | wall picks Escalate | history says Inspect
New move at 12:10 | approval expired
```

## Can replay succeed with the wrong room?

D1 began in Cedar. M7 changes the room before replay. Will a completed orchestration remember which room the organizer started in?

[Replay.cs](Replay.cs) · Both versions request one activity. The direct version reads a mutable directory before waiting for a scripted acknowledgment. The second asks an activity to read the room. Our local harness performs the scheduled work once and gives the executor its recorded result. If the directory stays in Cedar both answers are correct, although the direct path reads twice. Change it to Birch and the second direct read silently replaces the first answer. The matching Pause action gives the executor no evidence of that change. Saving the read result costs space and retains a historical value. A question about current availability calls for a new authorized observation. The experiment starts replay with a recorded completion and cannot rule out retries before that recording.

`dotnet run -c Release --no-build -- activity`

```text
Durable Task | Which room did D1 start in?
activity | direct Birch | saved Cedar
Reads including replay | 2 vs 1
No change | both report Cedar
After M7 | current Birch v8 | original Cedar v7
```

## Who was authorized when the write arrived?

A checks a valid lease and pauses. B replaces A and finishes. What will the two services contain when A resumes?

[Fences.cs](Fences.cs) · The lease covers one logical tick. Both targets register A with token 1. The incomplete task stops A after its last ownership check and before either write. B obtains 2 at expiry, registers it at both targets, submits M7 and marks the checkpoint Complete. Only then does the test wake A. A worker check alone leaves Pending and two accepted bookings. Checking the registered owner at each target leaves Complete and one. Without a replacement both designs accept A and show Pending with one booking at the cut. The model serializes calls and has no separate duplicate suppression. A real authority must retain its counter and targets must apply each check with the write. The two registrations themselves are separate.

`dotnet run -c Release --no-build -- lease`

```text
A checks 1 | B registers 2 and finishes | A resumes
lease | local (Pending, 2) | both (Complete, 1)
Pair | last checkpoint, M7 bookings
A alone | both Pending and one booking
```

## Can one service protect the other?

You can add a write check to just one target. Which evidence still looks correct when the unprotected target accepts a stale write?

[Fences.cs](Fences.cs) · Both targets already know B owns token 2. The switches change enforcement only. At the checkpoint store, a successful write makes the last entry visible. At the booking service, every accepted write adds another M7 booking. Guarding only the store hides the extra booking behind Complete. Guarding only the service keeps a single booking but lets Pending replace Complete. The two checks together reject A at both places. Each target must retain the registered owner for the resource, including across restarts in a durable implementation. A single check can cover both effects only if the same authority controls both in one protected operation. Equal tokens can still repeat a write in this design.

`dotnet run -c Release --no-build -- targets`

```text
Fence checks | last checkpoint, M7 bookings
targets | neither (Pending, 2) | both (Complete, 1)
State only   | (Complete, 2)
Service only | (Pending, 1)
```

## What happens to the second 4?

Use the frozen Round 15 rule. Does the second 4 commit, and how many commands pass?

[Fences.cs](Fences.cs) · Start at zero and retain the highest accepted token. Two passes, one fails, and the first four advances the high to four. Allowing equality admits the repeated four. Requiring a strict increase rejects it. Both rules then refuse three, accept five and refuse two. The strict sequence 245 yields B 3. Remove the repeated four and both policies return 245. One comparison and one retained number per resource suffice for this serialized rule. A scheme that permits several commands by the same registered owner has a different contract. Applying the contest rule there could discard useful work. The string stores single-digit labels so we can inspect every acceptance in this fixture.

`dotnet run -c Release --no-build -- round`

```text
Round 15 | 2 1 4 4 3 5 2 | initial high 0
round | >= 2445 | > 245 | B 3
Remove the second 4 | both accept 245
```

## Whose meeting would collide with the correction?

M7 released Cedar at 15:00. The equipment request for Birch failed. Is the free slot observed just after M7 still safe to take?

[Saga.cs](Saga.cs) · Both plans keep D1 in Birch when the equipment step succeeds. If it fails with Cedar still free, both append C7, restoring the former room and time at version 9. Now let D2 take Cedar after the first availability check. D1 still has the expected version, so a cached answer lets both meetings claim Cedar. Testing availability inside the calendar operation leaves D1 in Birch, D2 in Cedar and one review request for M7. A guaranteed hold on Cedar would make another lookup unnecessary at the cost of denying that slot to D2. These are in-memory services. The fixture allows no interleaving inside Apply.

`dotnet run -c Release --no-build -- restore`

```text
Cedar 15:00 after equipment failure
D2 booked | cached claims 2 | current 1 Review
D1 now    | Cedar v9 M7+C7 | Birch v8 M7
Free      | both Cedar v9 M7+C7, one claim
No failure | both Birch v8 M7
```

## Can the calendar undo a delivered notice?

The original slot is free but attendees already have directions to Birch. What should the organizer see after the equipment failure?

[Saga.cs](Saga.cs) · Hold the slot test fixed. When no directions went out, both paths append C7 and keep M7. With one delivered Birch notice, checking the room alone still moves D1 back to Cedar. The copy already delivered still says Birch. The second policy keeps M7 and Birch intact and queues exactly one review for that move. A reviewer must resolve equipment and communication before declaring the meeting ready. Tracking delivery and staffing reviews cost work and delay. If directions are guaranteed to wait for equipment confirmation, the room check suffices for this failure. A local list stands in for delivery. The example sends no mail.

`dotnet run -c Release --no-build -- compensate`

```text
Birch notice already delivered, Cedar free
Room only Cedar | notice Birch Review
Receipts  M7+C7 | M7
Birch notices 1/1 | reviews 0/1
No notice | both restore Cedar v9 M7+C7
```

## Which callback actually won?

Withdrawal, approval and timeout each see Pending before any write. What survives reopening the decision file if they write in that order?

[Decisions.cs](Decisions.cs) · The rule for this one wait is first committed transition out of Pending. Reading and writing in turn gives one withdrawal in either implementation. With all three reads first, the earlier observations let three separate transactions claim success and the reopened state is timeout. Checking Pending inside the update changes one row for withdrawal and zero for each later signal. The change log and status share a transaction. A single owner that processes the whole read and write before starting the next callback needs no extra predicate in this fixture. Short transactions still use a writer and can contend. The schedule is scripted on one thread with real SQLite files. Winning this wait never books a room.

`dotnet run -c Release --no-build -- race`

```text
W withdraw, A approve, T timeout | order WAT
All saw Pending | prior WAT | conditional W
Reopen | T | W
Prior won won won | gate won late late
Read in turn | both W, one change
```

## Can two identical refusals hide a conflict?

The wait has timed out. Did a later signal repeat an earlier one, arrive for the first time or reuse an identifier for a different choice?

[Decisions.cs](Decisions.cs) · Both conditional updates preserve timeout. With one timeout followed by approval both report a win and a late signal. Repeating each signal and then reusing the approval key for withdrawal exposes a diagnostic gap. The state check alone reports every later delivery as late. Remembering the identifier and kind in the decision transaction recognizes two repeats and a conflict, even though the first approval itself was late. The extra table costs a lookup and retained data. A terminal check alone meets the narrower requirement of one change. The key space here belongs to one wait. We assume the kind captures all variable payload fields.

`dotnet run -c Release --no-build -- duplicate`

```text
T twice, A twice, then W reusing a1
With IDs won repeat late repeat conflict
No IDs   won late late late late
Changes T/T | saved IDs 0/2
T then A | both won late, timeout stands
```

## Does the rule survive every order of these three signals?

Keep all initial reads before the writes. How many of the six possible write orders leave exactly the first change and reject both later calls?

[Decisions.cs](Decisions.cs) · Three choices for the first kind and two for the second give six orders. A fixed list checks that the generator omitted none. The expected winners are approval twice, withdrawal twice and timeout twice. Both plans pass all six when each callback finishes before the next read. With overlapping reads the prior check passes none and the conditional update passes all six. Repeating every signal immediately with identity tracking still records one change per order. Enumeration costs more file operations and grows rapidly with additional events. One fixed schedule can reproduce the bug cheaply. These six cover the specified write orders only. They leave lock timing, lost messages and process failures untested.

`dotnet run -c Release --no-build -- orders`

```text
One change, first committed decision stands
Overlap prior 0/6 | gate 6/6
Orders  | AWT ATW WAT WTA TAW TWA
Winners | AAWWTT | read in turn both 6/6
Repeat each ID | six orders, one change each
```

[Worked exercise](Solution.md) · [Chapter index](../../Comparisons.md)
