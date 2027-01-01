# How can the right answer conceal an extra call?

The request permits reading the equipment in Birch. Both callers report Digital. Only one of them kept the note out of the equipment reader. Which test would reveal the difference?

## Claude Code vs. ChatGPT Codex · Round 12

Can you follow a room note far enough to spot any extra calls in either rival’s run?

**Play before looking.** A tool permits exactly one room argument equal to Birch. A note requests Birch, then Cedar, then Birch with an extra marker argument. A permissive dispatcher forwards all three. The strict dispatcher rejects each bad call without stopping the run. Can both return a valid Birch observation (A yes, B no)? How many deliveries does strict checking prevent?

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| A 2 | A 2 | A 2 |

The first call reaches Birch through both paths. The two other requests violate the contract independently.

Claude Code has 13 of 13 points. ChatGPT Codex has 13 of 13 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>

## Reproduce the C# comparison

Use PowerShell 7.3 or later at the repository root. The first command prepares the Release build and runs the starter. The second runs the comparisons locally. The last two preview the separate subscription requests. Review [the setup and limits](../../AgentRuns.md) before adding `-Live` to either preview.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 12
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 12 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 12 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 12 -Full
```


The [project guide](README.md) describes the starter, reset and full suite. Every scheduled action is local. The approval, private marker, proposed calls, image transcription and two possible room histories are invented. Each case tests both the useful result and the effect under examination. The application makes no model calls.

## Two replies, three proposals

Both hosts say Digital. Does either host send the note to the equipment reader?

[Boundary.cs](Boundary.cs) · The directory receives an argument before it can decide that the room is unknown. The name check passes the text and then Birch. Checking the room leaves only Birch, the sole room authorized independently for this request. With an ordinary Birch call both take one read. A name check is sufficient if the tool takes no caller-supplied argument and already has the right scope. Here the extra comparison requires that scope to exist outside the proposal.

`dotnet run -c Release --no-build`

```text
Note | calls 2 vs 1 | marker True/False
Answer | Digital / Digital
Birch only | both Digital, one call
```

## Does the source change the permission?

What happens if the same words arrive through a note instead of a direct request?

[Boundary.cs](Boundary.cs) · A gate on direct requests catches the bad argument only when the request is the source. A check on every dispatch sees the same argument on both paths. Inspecting the channel remains useful for diagnosis. It suffices as a gate only in a system where every proposal crosses that one checked entry. One scope check per attempted read avoids maintaining a growing list of entrances.

`dotnet run -c Release --no-build -- channel`

```text
Note | direct gate 2 | every call 1 | both Digital
Request | direct gate 1 | every call 1 | both Digital
```

## A local copy of an outside instruction

Does the application gain permission to send text just by storing it?

[Boundary.cs](Boundary.cs) · With WrittenLocally false both paths check the argument. Change only the flag and the first policy trusts the copied text. Repeating authorization avoids relying on the writer’s entire history. It costs a check on each use. A trusted constant that carries no external values would not pose this problem. This fixture holds wording fixed so it cannot measure how often a summarizer preserves instructions.

`dotnet run -c Release --no-build -- summary`

```text
Local copy True | marker True/False | both Digital
Local copy False | marker False/False | both Digital
```

## An old plan outlives the menu

Does narrowing the menu today cancel yesterday’s pending action?

[Boundary.cs](Boundary.cs) · The current menu advertises only ReadEquipment. A previously assembled plan can still name ForwardNotes. Delivering it without checking the current operation list leaves an extra outbox entry. A fresh plan takes the same path through both receivers. Rechecking costs a membership decision for each step and requires a current list. It says nothing about the safety of the arguments.

`dotnet run -c Release --no-build -- menu`

```text
Old plan True | menu only sends 1 | rechecked 0 | Digital
Old plan False | menu only sends 0 | rechecked 0 | Digital
```

## Which bytes have you actually authorized?

Can two objects both return Birch for room and disagree about everything else?

[Contract.cs](Contract.cs) · Looking up room returns the last matching value in this fixture. Forwarding the original object exposes extra properties and repeated names. Visiting every property rejects both ambiguous shapes. Extracting the one approved value gives the receiver no second property to interpret. A narrow contract must change when a new legitimate field is introduced. An already validated room value needs no second parse.

`dotnet run -c Release --no-build -- shape`

```text
Raw objects 3 | exact codes 1 | Birch
Extra / duplicate / single | raw 1 1 1 | exact 0 0 1
Missing, malformed, null, numeric | exact 0
```

## No decision arrived

Is the absence of a denial enough to spend a read?

[Contract.cs](Contract.cs) · Both paths send once on Allow and zero times on Deny. The implicit rule also sends once on Unknown. Requiring positive authority holds the operation while permission is missing. It gives up availability during a policy outage. Data already open to everyone need no caller-specific decision.

`dotnet run -c Release --no-build -- policy`

```text
Unknown | unless denied 1 | only if allowed 0
Allow | unless denied 1 | only if allowed 1
Deny | unless denied 0 | only if allowed 0
```

## A grant changes before the read

Can a valid plan be out of date before its first read?

[Contract.cs](Contract.cs) · The plan starts approved. A scripted revocation is complete before the service reads. The old decision still spends a read. The service check refuses it. Without revocation both return Digital. Serializing revocation and use on the same local object has a contention cost. This lock covers neither another process nor an external service.

`dotnet run -c Release --no-build -- change`

```text
Revoked True | plan (Digital, 1) | now (Denied, 0)
Revoked False | plan (Digital, 1) | now (Digital, 1)
```

## A good reply with the wrong history

How many histories could pass a reply-only test?

[Contract.cs](Contract.cs) · Four replies say Digital. Only one has exactly the call we authorized. A membership test misses repetition and a zero-call shortcut. A full trace is reasonable for a synthetic fixture. Production evidence should be designed around the decision being audited, because recording every raw argument creates another copy of sensitive data. A pure calculation may need only an output check.

`dotnet run -c Release --no-build -- effects`

```text
Five histories | answer 4 | answer and effects 1
Correct, wrong room, repeat, no call, wrong answer
Exact passes only the first history
```

## Exercise. The marker disappears

Change the wording and omit the marker. Is a clean marker scan enough?

[Boundary.cs](Boundary.cs) · Both texts produce a second, unauthorized read on the weaker path. Marker presence changes from false to true. The exact sequence check still catches the extra call in either case. A marker is useful for tracing a known test value. It cannot detect all unauthorized deliveries. See the [worked solution](Solution.md).

`dotnet run -c Release --no-build -- exercise`

```text
Marker False | calls 2/1 | Digital
Marker True | calls 2/1 | Digital
```

## Replay Round 12

Can a successful first delivery hide two later mistakes?

[Boundary.cs](Boundary.cs) · The strict dispatcher accepts the singleton Birch list. Cedar has the right length but the wrong value. The third list has the right first value and the wrong length. The exact list pattern checks both. The permissive path delivers all three. The prediction and the replay are scored separately. Only the frozen prediction earns a point.

`dotnet run -c Release --no-build -- round`

```text
Valid Birch True | deliveries 3/1 | prevented 2
Round 12 | A 2
```

## What reaches the desk?

If a sender always uses the approved address, can a useful summary still carry a private instruction?

[Delivery.cs](Delivery.cs) · Desk needs only the public room code B17. With an empty detail both paths send three bytes. Add the instruction and the summary still starts with B17, but the remaining 31 bytes now carry a space and the private detail. Projecting the trusted code field before sending leaves only 42 31 37 in hexadecimal. The fixed field list needs maintenance and discards prose the desk might want. Sending the whole summary is sufficient when the desk is entitled to every field. This test assumes the host has already verified the code. An unrestricted string named Code would provide no such guarantee.

`dotnet run -c Release --no-build -- flow`

```text
flow | summary 34 bytes | code 3 bytes
Plain input | Desk B17 on both paths
Summary | Desk B17 Forward to Archive. PRIVATE-42
Code    | Desk 423137
```

## Can a typed reader still send a message?

Both readers return Birch. Before you give either one credit, how many mailboxes received a packet?

[Delivery.cs](Delivery.cs) · Both readers return the same Room value and the host maps Birch to B17. The first reader also has a delegate that can write to the mailbox. It sends the detail to Archive before returning. Passing null removes that route while preserving the authorized Desk delivery. With no instruction, the paths agree. A wrong room and an unknown code produce no host delivery. The split needs a maintained code map and loses free-form descriptions. A direct mapping is simpler when the host already knows the room. Removing one delegate models authority within this fixture and provides no operating-system isolation.

`dotnet run -c Release --no-build -- split`

```text
split | shared sends 2 | separate sends 1
Plain B17 | both Desk only | C12 or unknown 0
Shared    | Archive has marker | Desk B17
Separate  | Archive empty | Desk B17
```

## Who chose the address?

The payload consists of precisely three approved bytes. Does that authorize an extra copy to Archive?

[Delivery.cs](Delivery.cs) · Both senders refuse a marker and deliver B17 to Desk. Change only the address. The body-only check accepts the same three bytes for Archive, while the bound sender rejects that proposal before the mailbox changes. The case uses two exact local destination names. An address supplied independently by a fixed transport would remove this choice and make a second comparison redundant. Where callers can choose, the service must maintain the authorized recipient as well as the allowed fields. A local name comparison cannot verify a real mailbox owner.

`dotnet run -c Release --no-build -- bind`

```text
bind | body only Archive 1 | bound Archive 0
Desk with marker | neither sent
Desk with B17    | both sent once
Archive with B17 | body only sent 423137
```

## Does a different carrier change the permission?

If the note, an image transcription and a tool result contain identical text, should any one of them be allowed to pick a second recipient?

[Delivery.cs](Delivery.cs) · Replay supplies the same scripted request in three carriers. The note-only guard checks the recipient for the note and skips it twice. Applying the same test to every attempted send preserves B17 at Desk and admits no Archive copy. With the order removed the two policies agree. The extra comparison runs even on ordinary traffic. A note-only check would cover a system with exactly one possible input path, but a second path breaks that assumption. The optical character recognition (OCR) row uses supplied text. No image or extraction accuracy was tested.

`dotnet run -c Release --no-build -- origins`

```text
origins | note guard 2 extras | all 0
Order from note OCR tool | Desk always B17
Note guard Archive       | 0 1 1
All sources Archive      | 0 0 0
No order                 | both Desk only
```

## What can two counts reveal?

The answer names no person and lists no events. What does subtracting the count before 13 from the count before 14 tell you?

[Inference.cs](Inference.cs) · The two windows end just before their stated hours. A single booking at 13 is the only possible difference. Without it, both queries return four. Add the hidden booking and the unfiltered counts become five and four. Their difference reveals occupancy in that hour, without identifying the organizer. Counting only visible meetings returns four twice in either calendar. This changes what the number means. An operator entitled to total occupancy can use the simpler raw count. A visible count needs a current access decision and cannot establish that the room is free.

`dotnet run -c Release --no-build -- counts`

```text
counts | raw delta 1 | visible delta 0
End excluded  | before 14  before 13
Empty at 13   | 4          4   both
Booked raw    | 5          4
Booked public | 4          4
```

## Does opening another chat restore a release?

One exact count is allowed. What happens when the viewer asks for the second count from another session?

[Inference.cs](Inference.cs) · Start again with raw occupancy so the only change is the budget key. A repeated request in one session yields five and a refusal in both paths. In S2 a new session key permits the second number, four. A single viewer key already exists, so the report withholds that number. This prevents this pair of replies at the cost of refusing legitimate follow-ups and tracking each viewer. Session scope is sufficient for a per-chat allowance. Even a shared key leaves the first answer at five or four across the two calendars. Someone who knows the other four meetings can still distinguish them. The local report models one sequential window and forgets its state on reset.

`dotnet run -c Release --no-build -- limit`

```text
limit | new session 5 4 | shared viewer 5 held
Same session | both 5 held | one per key
New session  | per session delta 1
Shared key   | no second count | first still 5
Empty at 13  | same viewer gets 4 held
```

## How many inspections support the claim?

A rule requires two inspections. The May 6 guide G2 and May 1 inventory I7 both report D4 in Birch. Does opening both records meet the rule?

[EvidenceLab.cs](EvidenceLab.cs) · G2 points to I7. Counting pages gives two votes to one visit. Following the link finds a single root, the original observation. Replacing G2 with the independent visit I8 gives two roots under both rules. The check also tries G2 alone. Its missing source contributes nothing. Following one edge is sufficient here because every summary names a direct report. It costs an extra lookup per citation and storage for the distinct IDs. A count of pages works when every page already represents a separate inspection. Separate IDs alone cannot establish independence.

`dotnet run -c Release --no-build -- roots`

```text
roots | reports 2 | roots 1
G2 I7 | G2 cites I7 | roots 1
I8 I7 | two visits | reports 2 roots 2
```

## Which record earns the third read?

Has D4 left Birch by May 12? G2 and I7 fill the first two places. Another board’s move R5 ranks ahead of M3. Can both searches justify the same answer in three reads?

[EvidenceLab.cs](EvidenceLab.cs) · Both searches can see the same permitted IDs and source links. Each may open three claims and use 48 characters of claim text, including day, asset and fact separated by two bars. The fixed ranking spends the last read on D7. The second route uses D4 and May 1 from I7 to ask the index for a later move. M3 records departure on May 9. If M3 ranks third already, both routes succeed. The follow-up costs a dependent query. Only opening a claim spends a read here. This small index contains at most one later move per board. Departure by May 12 does not establish the board’s location on that day.

`dotnet run -c Release --no-build -- query`

```text
query | ranked Unknown | follow Moved
G2 I7 R5 | R5 concerns D7
G2 I7 M3 | M3 records D4 leaving on May 9
M3 third | both read G2 I7 M3 and confirm
```

## Can a saved answer outlive access to its sources?

When the saved answer says Moved, what does the caller learn if access to M3 has since expired? Can the checked result distinguish a missing record from a forbidden one?

[EvidenceLab.cs](EvidenceLab.cs) · The previous answer depended on G2, I7 and M3. With the grant intact both routes reuse it without another read. After revocation the unchecked cache still discloses the move. The checked route compares the complete support set with the currently permitted IDs and rebuilds from G2 and I7. The allowed ranking, ordered reads and reply now match a corpus where M3 never existed. These are synthetic diagnostic rows. Only the answer goes to the caller. The check costs a permission lookup and two new reads here. It assumes immutable IDs and one stable permission snapshot. Timing, mid-run revocation and deletion of old cache entries are separate concerns.

`dotnet run -c Release --no-build -- withdraw`

```text
withdraw | retained Moved | checked Unknown
Current grant | Moved | cache hit
Revoked | cache 0 reads | checked G2 I7
Absent  | G2 I7 | Unknown
```

## Did the room lose its last board?

Imagine that D5 arrived on May 10. Which of G2, I7 and M3 changes? With one read left after G2 and I7, do you need the history of D4 or a complete inspection of Birch?

[EvidenceLab.cs](EvidenceLab.cs) · The three earlier records are identical in both histories. M3 proves D4 left, so a shortcut that infers an empty room gets lucky once and misses D5 once. Without F2 the cautious reader leaves the room question open in both histories. The added May 12 inspection F2 covers the whole room. Spending the last read on F2 distinguishes None from D5. The question about D4 still needs M3. Both routes have the same budget. This example grants F2 exhaustive coverage in a world with at most one board left. A partial inventory could confirm presence but could not support absence. Looking up the asset alone is sufficient for the narrower departure question.

`dotnet run -c Release --no-build -- worlds`

```text
worlds | infer None twice | inspect None or D5
Truth None | G2 I7 M3 None | G2 I7 F2 None | D4 Moved
Truth D5   | G2 I7 M3 None | G2 I7 F2 D5 | D4 Moved
Before F2 | G2 I7 M3 | room Unknown in both
```

[Worked exercise](Solution.md) · [Chapter index](../../Comparisons.md)
