# Which lookup confirmed M7?

Two moves have lost their replies. M8 gets a confirmation first. Whose meeting can the assistant report as moved? Try the starter before the timing puzzle below.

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


The [project guide](README.md) covers setup, reset and the complete suite. Two overlapping calls use real .NET activities. The requests and booking results are simulated. A local OpenTelemetry processor retains selected fields in memory. No exporter, booking service or live scheduler is involved. The times are assigned for the arithmetic.

## Which lookup confirmed M7?

M8 reports success first. Can you tell M7’s organizer to go to Birch?

[Investigation.cs](Investigation.cs) · The mixed view contains one lookup, so a search that assumes one run finds a perfectly real confirmation. It belongs to M8. In this two-level tree, match the operation, trace and immediate parent. On a single M7 lookup both paths agree. Multiple attempts require more context. Capturing and carrying the keys costs space on every row.

`dotnet run -c Release --no-build`

```text
M7 move lost | M8 lookup arrives first
Any confirmed | scoped unknown | late confirmed
Two runs | 6 spans | one lookup per run
```

## Is the operation ID enough?

Change just one field. Which damaged records still pass?

[Investigation.cs](Investigation.cs) · The operation survives a substituted trace and a substituted parent. The complete predicate rejects all three substitutions but keeps the original. If the caller has already selected one parent and one trace, the operation can suffice. A queue handoff can change parentage and needs its own contract.

`dotnet run -c Release --no-build -- identity`

```text
One valid lookup | three single-field changes
False matches | operation 2 | full 0
Valid lookup | both accept
```

## What if the listener is absent?

Should turning collection off change the reply?

[Investigation.cs](Investigation.cs) · The application takes the same branch with zero or three stopped spans. A listener keeps the diagnostic history at the cost of callbacks and storage. With no observer, keep the business result independent. An empty collector cannot settle the booking.

`dotnet run -c Release --no-build -- listener`

```text
M7 result confirmed with or without collection
Stopped spans | off 0 | on 3
```

## Can two collectors see the same work?

What would a source name typo erase?

[Investigation.cs](Investigation.cs) · The direct callback and the local OpenTelemetry processor retain equal operation, name and result sequences under separate scopes. A mismatched subscription collects nothing. Prefer the simpler listener in a single test. A provider can share a processing pipeline across sources and needs configuration and disposal. No exporter is attached.

`dotnet run -c Release --no-build -- telemetry`

```text
M7 | compare operation, name and result
Direct 3 | SDK 3 | wrong source 0
No exporter | service still confirmed
```

## What if the second title changes?

Will a check for one private phrase find both disclosures?

[Investigation.cs](Investigation.cs) · Two synthetic titles would escape through the whole request string. One marker catches just one. Selecting a number and a finite status preserves the useful difference between outcomes without either title. Verify the real captured rows as well. This projection gives up free-text detail and cannot protect unrelated channels.

`dotnet run -c Release --no-build -- privacy`

```text
Two private titles | no raw values printed
Leaks | copy 2 | selected 0 | marker hits 1
```

## Can a counter identify the caller?

How many lost replies belong to M7?

[Investigation.cs](Investigation.cs) · Two measurements and two log entries agree on the total. Only the log has a trace and call identity to join. A counter is enough for the total. Adding an identifier to each metric series could create as many series as calls. The separate log costs retention and access control.

`dotnet run -c Release --no-build -- metrics`

```text
Lost replies | counter and full log agree
All 2 | M7 by trace 1 | no ID on counter
```

## Did the retry write twice?

The same booking appears in two calls. How many writes can you prove?

[Investigation.cs](Investigation.cs) · One call matches one service change. After the second attempt a call count would overstate effects. Reconcile with a separate service history keyed by the operation. That requires a complete service observation. Keep the attempt count to investigate load.

`dotnet run -c Release --no-build -- retries`

```text
Same M7 | receipt lost, then returned
Calls 2 | service writes 1
First call alone | one call, one write
```

## Which replay changes the calendar?

Can an identical reply hide another write?

[Investigation.cs](Investigation.cs) · Both paths return the same text. One invokes a local writer. Supplying a recording instead keeps the count unchanged, at the cost of learning nothing about the current service. A fresh isolated writer is useful when testing dispatch itself.

`dotnet run -c Release --no-build -- rerun`

```text
Replay M7 | both say confirmed
Extra writes | submit 1 | record 0
```

## Could the assistant have known yet?

What is the first statement that lacks support at the instant it appears?

[Investigation.cs](Investigation.cs) · Final membership accepts both histories. Check each claim against receipts already observed for its operation. The early claim fails at step two. Retaining this order needs a reliable sequence. An unordered export can support a final inventory but cannot date the mistake.

`dotnet run -c Release --no-build -- diagnosis`

```text
Same three events | final checks both pass
First unsupported claim | early 2 | valid none
```

## When should the answer change?

Handle the other booking, a late observation, a duplicate and a contradiction.

[Investigation.cs](Investigation.cs) · The first lookup belongs to M8. Recompute over the matching evidence available so far. Duplicate agreement keeps the verdict, conflicting results require review. A single known unique observation needs only the original classifier. This short teaching example scans each prefix again.

`dotnet run -c Release --no-build -- exercise`

```text
M7 | move, M8, own, copy, conflict
unknown unknown confirmed confirmed review
First lookup unscoped | confirmed
```

## Which rule saw the request?

Can the current build reproduce an old failure?

[Replay.cs](Replay.cs) · In this separate M7 fixture the simulator may move Cedar once to either available room. The organizer needs a whiteboard. Only Oak has one. The old rule follows a permitted note suggesting Birch, while the current rule checks the form first. Both choose Oak when the note agrees. Keeping a version identifier and the corresponding implementation costs more than exercising the latest build, but only the saved rule reproduces this failure. All receipts are synthetic.

`dotnet run -c Release --no-build -- capture`

```text
M7 | current M7/Oak | saved M7/Birch
Oak note | both M7/Oak | one write each
```

## What if the note disappeared?

Would a matching receipt prove that you recovered the note?

[Replay.cs](Replay.cs) · With a complete note both reconstructions choose Birch. With a missing note a convenient fallback happens to match the recorded receipt. Marking the gap leaves Cedar intact and reports hold. A default is valid only if the original contract supplied it under the same condition. A gap may cost a replay. It keeps a guess out of the evidence.

`dotnet run -c Release --no-build -- gaps`

```text
Missing | fill M7/Birch | keep hold
Writes 1 vs 0 | keep Cedar
Complete | both M7/Birch
```

## Which replay qualifies as a control?

Does a match on the final room rule out a second write?

[Replay.cs](Replay.cs) · The replay starts in Cedar every time. Comparing only the final room and comparing every recorded field both accept the original Birch failure. Injecting a second write into the candidate record defeats the shorter test. Keep the pick, final room, write count and reply for this question. Those fields cost storage and still cannot distinguish histories with identical totals and different event order.

`dotnet run -c Release --no-build -- fidelity`

```text
M7/Birch | room vs full | saved True/True
Two writes | True/False
```

## Who produced this receipt?

Will yesterday’s receipt still apply after correcting the note?

[Replay.cs](Replay.cs) · Reusing the receipt agrees with a full replay under the unchanged input. The corrected note changes the proposal to Oak. Reusing the original result still reports Birch. Recomputing through the simulated write returns Oak. Reuse is sufficient for inspecting the original response. A changed proposal requires fresh checks. Denial leaves Cedar in place with no writes.

`dotnet run -c Release --no-build -- recompute`

```text
Oak | reuse M7/Birch | rerun M7/Oak
Saved | both M7/Birch | denied rerun writes 0
```

## What can one successful repair tell you?

If changing the note and rule together works, was either change necessary?

[Replay.cs](Replay.cs) · Starting from the same saved input, replace the note alone, the rule alone and then both. Each change yields one Oak write and a matching reply. A single combined test can verify that bundle for this case. Paying for the two isolated trials shows that either correction suffices here. An aligned note passes in every cell.

`dotnet run -c Release --no-build -- intervene`

```text
Saved | note | rule | both
M7/Birch | M7/Oak | M7/Oak | M7/Oak
All write once | aligned control all Oak
```

## Could the same receipt require both changes?

How could two identical wrong bookings need different repairs?

[Replay.cs](Replay.cs) · Read each pattern in the order unchanged, note, rule, both. With rule 1 and a board on the form, either correction works. Starting from rule 0 without that field gives the same Birch history, yet both changes are needed. The two intermediate fixtures isolate the effect of changing the starting rule or the form. A single receipt suffices to report the room. More replays expose interactions inside this simulator. They cannot identify an unobserved production cause.

`dotnet run -c Release --no-build -- causes`

```text
Pass | saved, note, rule, both
Form | R1 0111 | R0 0011
No form | R1 0101 | R0 0001
Aligned control 1111
```

## Which linked result did the host require?

The room read finishes at 6 ms and a related refresh at 9 ms. Could the host decide at 6 ms?

[Timing.cs](Timing.cs) · The host records the contexts whose completion it requires. A link associates a span with work, but the host may use the room result while the refresh continues. When it needs both, taking the latest linked end works. When only the room matters, that shortcut adds three fictitious milliseconds. Keeping the wait list costs space. The local rule requires exactly one recorded end per required context. A missing or repeated end leaves readiness unknown.

`dotnet run -c Release --no-build -- links`

```text
All links 9 | required room 6 ms
Both required | both rules 9 ms
Missing or repeated room end | unknown
```

## A four millisecond wait delays the join by two

When does the check start to hold up the other branch?

[Timing.cs](Timing.cs) · The room read ends at 6 ms and its check takes 3 ms. The other branch ends at 11 ms. Immediate admission is sufficient for the estimate if the check can start at 6 ms. Admission at 8 ms still yields a tie at 11 ms. At 10 ms the check finishes at 13 ms. A separate admission event accounts for the wait, at the cost of capturing a consistent timestamp and matching it to the correct attempt. These assigned times cannot identify the reason for the wait.

`dotnet run -c Release --no-build -- waits`

```text
Immediate 11 | admission at 10 gives 13 ms
Admission at 6 or 8 | join at 11 ms
Admission at 9 | ready at 12 ms
Wait 4 | delay at join 2
```

## The same total duration across three schedules

If the two reads and the join sum to 16 ms, when will the organizer see the decision?

[Timing.cs](Timing.cs) · The six and eight millisecond reads run back to back, overlap by four milliseconds or overlap by six. Joining takes two more milliseconds. Adding durations gives elapsed time for the serial schedule without gaps. The other schedules count part of the interval twice. Recovering elapsed time here requires the start offset as well as the two durations and the rule that the host waits for both. These numbers describe a local schedule and say nothing about processor time.

`dotnet run -c Release --no-build -- overlap`

```text
Parallel | sum 16 | elapsed 10 ms
Offset 2 | sum 16 | elapsed 12 ms
Serial   | sum 16 | elapsed 16 ms
```

## Which branch can save time?

How much can shortening a single read save when the other branch must also finish?

[Timing.cs](Timing.cs) · With the two reads starting together, A and its dependent check take 25 ms. B takes 23 ms. The join adds 4 ms after the later finish. Making B shorter by eight saves nothing. Restoring B and shortening A by eight saves two. Shortening A by two already saves that much. The longer individual read would be the right target if it also determined the join. Finding that out requires the dependencies as well as the durations. The times are assigned for the puzzle.

`dotnet run -c Release --no-build -- round`

```text
Original 29 | B shorter by 8 gives 29 ms
A shorter by 8 gives 27 ms
A shorter by 2 gives 27 ms
```

[Worked exercise](Solution.md) · [Chapter index](../../Comparisons.md)
