# What happens to a second reader?

A caller has received the first event of a slow room lookup. A second caller asks for an ordinary lookup. Suppose the downstream directory allows only one active read. Where does the second request stop?

[Chapter 13 project](README.md) · [Worked solution](Solution.md) · [Scoring rules](../../Contest.md)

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

The [tested project](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/6a3a51eed3d8ab37490ea35922ba92a7d80ff381/chapters/13-RunHost) ran on Windows x64 with SDK 11.0.101, C# 15, net11.0, .NET 11.0.1 and PowerShell 7.7.0. We used the Release build throughout.

### Read the paired results

[Model identifiers and limits](../../AgentRuns.md#what-the-model-labels-establish) · [All comparisons](../../Comparisons.md)

Claude Code ‒ Opus 5.6 (client 2.1.335) and ChatGPT Codex ‒ GPT-6.3 Astra (client 0.180.0-alpha.5.1) each ran the same chapter command. Both requested high effort. Claude Code warned about the model name. Its initialization, assistant messages and usage record reported `claude-opus-5-6`. The Codex session and turn context reported `gpt-6.3-astra` with high effort. The Codex client flagged its older effort option and recorded the requested value. These labels do not establish equal computing budgets. [How to verify a run](../../AgentRuns.md).

The Windows viewer displays each client’s recorded command result. Each panel shows ten rows from one twenty-case command. Open a case for both complete extracts and the independent direct result. A pass includes reproducing the deliberate failures. It earns no prediction points. Round 13 uses the original blind answers. The run identifiers are generated afresh. Compare their order of first appearance and the three events under each one. If a summary disagrees, check the command and exit status, then locate the first different line in the full result.

![Both clients show the ten checks from the HTTP test through the prediction replay.](runs/paired.png)

[Read the first ten paired checks](runs/paired.txt)

![Both clients show the ten checks on channel pressure, admission, scale and replay.](runs/paired-advanced.png)

[Read the advanced checks](runs/paired-advanced.txt)

## When does the second caller get an answer?

Call Birch after the first event, while the slow request is still open. How many simultaneous directory reads does each admission policy permit?

[Loopback.cs](Loopback.cs) · Two permits let the ordinary caller finish with three records before the slow connection closes. With one permit, Wait(0) refuses the second request immediately. It sees 429 and an empty body. That rejection protects a directory which allows only one active read. It also turns work away unnecessarily if two reads are affordable. The caller closes the first stream, checks the server’s cancellation observation and then tries again. Both hosts now serve all three records. Repeating only the refusal could leave a leaked slot undetected. We run Kestrel on loopback and compare the ordering of fresh identifiers, without drawing throughput conclusions.

`dotnet run -c Release --no-build`

![The second request gets 200 and three events with two slots, then 429 and no events with one. After cancellation both hosts deliver three fresh events.](runs/default.png)

[Direct run as text](runs/default.txt)

```text
Two slots | second request 200 | 3 events
Closing the slow reader.
Read cancelled. Capacity released.
e8cb1226595242b9bc9a535aecf5a9cd 1 Reading
e8cb1226595242b9bc9a535aecf5a9cd 2 Found Birch
e8cb1226595242b9bc9a535aecf5a9cd 3 Read complete
One slot | second request 429 | 0 events
Closing the slow reader.
Read cancelled. Capacity released.
4104b1dcf727400bba703620655bfb24 1 Reading
4104b1dcf727400bba703620655bfb24 2 Found Birch
4104b1dcf727400bba703620655bfb24 3 Read complete
```

<details>
<summary>Claude Code · Opus 5.6 · default · command and result</summary>

![Claude Code · Opus 5.6. The second request gets 200 and three events with two slots, then 429 and no events with one. After cancellation both hosts deliver three fresh events.](runs/default-claude.png)

[Read this capture as text](runs/default-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build
Two slots | second request 200 | 3 events
Closing the slow reader.
Read cancelled. Capacity released.
30ea2db56a8740ef8961a15274fd673e 1 Reading
30ea2db56a8740ef8961a15274fd673e 2 Found Birch
30ea2db56a8740ef8961a15274fd673e 3 Read complete
One slot | second request 429 | 0 events
Closing the slow reader.
Read cancelled. Capacity released.
b0e5c84676c841acb5995aa3546d520a 1 Reading
b0e5c84676c841acb5995aa3546d520a 2 Found Birch
b0e5c84676c841acb5995aa3546d520a 3 Read complete
Exit 0
13/default PASS Second request | two slots HTTP 200 | one slot HTTP 429
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · default · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The second request gets 200 and three events with two slots, then 429 and no events with one. After cancellation both hosts deliver three fresh events.](runs/default-codex.png)

[Read this capture as text](runs/default-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build
Two slots | second request 200 | 3 events
Closing the slow reader.
Read cancelled. Capacity released.
5db2fecda9484f77977fd8119ffd9c47 1 Reading
5db2fecda9484f77977fd8119ffd9c47 2 Found Birch
5db2fecda9484f77977fd8119ffd9c47 3 Read complete
One slot | second request 429 | 0 events
Closing the slow reader.
Read cancelled. Capacity released.
9807beaa513044119dc299c0e1cd0280 1 Reading
9807beaa513044119dc299c0e1cd0280 2 Found Birch
9807beaa513044119dc299c0e1cd0280 3 Read complete
Exit 0
13/default PASS Second request | two slots HTTP 200 | one slot HTTP 429
```

</details>

## A new request starts at two

Does crossing an await create a new run? Try crossing a scope boundary instead.

[Ownership.cs](Ownership.cs) · Within one scope both registrations return the same object after suspension. Resolve in B and the singleton reuses A’s identifier and increments its counter. The scoped service gives B event one. This happens with serialized accesses, so locking an increment would leave the ownership error intact. One instance per request costs a new allocation but limits the state shared by readers. A stateless service may be shared. A request scope alone cannot preserve a run across reconnects.

`dotnet run -c Release --no-build -- scope`

![B gets event two and A’s ID with a singleton. A new scope gives B its own ID and event one. Within A both return event two.](runs/scope.png)

[Direct run as text](runs/scope.txt)

```text
B | singleton 2 | scoped 1
Same ID as A | True / False
Within A after await | same ID, event 2 in both
```

<details>
<summary>Claude Code · Opus 5.6 · scope · command and result</summary>

![Claude Code · Opus 5.6. B gets event two and A’s ID with a singleton. A new scope gives B its own ID and event one. Within A both return event two.](runs/scope-claude.png)

[Read this capture as text](runs/scope-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- scope
B | singleton 2 | scoped 1
Same ID as A | True / False
Within A after await | same ID, event 2 in both
Exit 0
13/scope PASS B | singleton 2 | scoped 1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · scope · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. B gets event two and A’s ID with a singleton. A new scope gives B its own ID and event one. Within A both return event two.](runs/scope-codex.png)

[Read this capture as text](runs/scope-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- scope
B | singleton 2 | scoped 1
Same ID as A | True / False
Within A after await | same ID, event 2 in both
Exit 0
13/scope PASS B | singleton 2 | scoped 1
```

</details>

## Can progress stand in for completion?

What can the organizer say if the connection ends just after Found Birch?

[Ownership.cs](Ownership.cs) · One rule accepts any nonempty progress unless it ends in failure. The second rule waits for the complete ordered sequence. A truncated prefix wins early approval under the first rule and remains Unknown under the second. Both accept the full observation and expose a terminal failure. Even the final label needs its predecessors in this protocol. A reader that only updates a progress indicator can show the first line immediately. A completion claim needs stronger evidence, which costs state or a validated summary.

`dotnet run -c Release --no-build -- stream`

![Reading and Found Birch each give Done versus Unknown. Both recognize the full read and the explicit failure.](runs/stream.png)

[Direct run as text](runs/stream.txt)

```text
Reading | any Done | end Unknown
Found Birch | any Done | end Unknown
Read complete | any Done | end Done
Failed | any Failed | end Failed
```

<details>
<summary>Claude Code · Opus 5.6 · stream · command and result</summary>

![Claude Code · Opus 5.6. Reading and Found Birch each give Done versus Unknown. Both recognize the full read and the explicit failure.](runs/stream-claude.png)

[Read this capture as text](runs/stream-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- stream
Reading | any Done | end Unknown
Found Birch | any Done | end Unknown
Read complete | any Done | end Done
Failed | any Failed | end Failed
Exit 0
13/stream PASS Reading | any Done | end Unknown
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · stream · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Reading and Found Birch each give Done versus Unknown. Both recognize the full read and the explicit failure.](runs/stream-codex.png)

[Read this capture as text](runs/stream-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- stream
Reading | any Done | end Unknown
Found Birch | any Done | end Unknown
Read complete | any Done | end Done
Failed | any Failed | end Failed
Exit 0
13/stream PASS Reading | any Done | end Unknown
```

</details>

## A read after cancellation

If the caller leaves before dispatch, does the tool still inspect the directory?

[Ownership.cs](Ownership.cs) · Hold the tool on a test signal. Withdraw the caller and then open the gate. With no caller token the read count reaches one. With the token a cancellation check stops the read. Both perform one read for an active caller. Propagation adds a contract to the tool and is appropriate for this request-owned lookup. An independently accepted job may have a different owner. Even a successful check cannot prevent cancellation in the gap before a remote side effect.

`dotnet run -c Release --no-build -- abort`

![The tool reads once without a token and zero times with the token after a disconnect. It reads once in both connected controls.](runs/abort.png)

[Direct run as text](runs/abort.txt)

```text
Closed True | no token 1 | passed 0
Closed False | no token 1 | passed 1
```

<details>
<summary>Claude Code · Opus 5.6 · abort · command and result</summary>

![Claude Code · Opus 5.6. The tool reads once without a token and zero times with the token after a disconnect. It reads once in both connected controls.](runs/abort-claude.png)

[Read this capture as text](runs/abort-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- abort
Closed True | no token 1 | passed 0
Closed False | no token 1 | passed 1
Exit 0
13/abort PASS Closed True | no token 1 | passed 0
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · abort · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The tool reads once without a token and zero times with the token after a disconnect. It reads once in both connected controls.](runs/abort-codex.png)

[Read this capture as text](runs/abort-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- abort
Closed True | no token 1 | passed 0
Closed False | no token 1 | passed 1
Exit 0
13/abort PASS Closed True | no token 1 | passed 0
```

</details>

## A permit lost on failure

After a directory error, can another caller enter?

[Ownership.cs](Ownership.cs) · The ordinary success path returns the single permit under either policy. On the fault path an exception skips the release at the end of the successful operation. Cleanup in finally still returns the acquired permit. The subsequent probe is the deciding observation. The catch consumes a deliberate test error to allow that probe. A production caller still needs the error. Keep cleanup tied to the successful acquisition and do not release a permit that was refused.

`dotnet run -c Release --no-build -- cleanup`

![The retry fails after an exception when release sits on the success path. Finally restores admission. Both admit after success.](runs/cleanup.png)

[Direct run as text](runs/cleanup.txt)

```text
Fault True | tail False | finally True
Fault False | tail True | finally True
```

<details>
<summary>Claude Code · Opus 5.6 · cleanup · command and result</summary>

![Claude Code · Opus 5.6. The retry fails after an exception when release sits on the success path. Finally restores admission. Both admit after success.](runs/cleanup-claude.png)

[Read this capture as text](runs/cleanup-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- cleanup
Fault True | tail False | finally True
Fault False | tail True | finally True
Exit 0
13/cleanup PASS Fault True | tail False | finally True
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · cleanup · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The retry fails after an exception when release sits on the success path. Finally restores admission. Both admit after success.](runs/cleanup-codex.png)

[Read this capture as text](runs/cleanup-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- cleanup
Fault True | tail False | finally True
Fault False | tail True | finally True
Exit 0
13/cleanup PASS Fault True | tail False | finally True
```

</details>

## Who owns a deferred read?

Can an accepted job borrow the previous request’s directory reader?

[Ownership.cs](Ownership.cs) · After request disposal the borrowed service reports Disposed. Passing the room value to work with its own scope still reads Birch. Both succeed before disposal. This is an explicit handoff in one process. A fresh lifetime costs creation and disposal and still needs separate authority to do the work. Keep a short read in the request if it serves only that caller. A new scope supplies neither storage nor restart recovery.

`dotnet run -c Release --no-build -- worker`

![Late work sees Disposed through a borrowed reader and Birch through a new scope. During the request both read Birch.](runs/worker.png)

[Direct run as text](runs/worker.txt)

```text
Late True | borrowed Disposed | own scope Birch
Late False | borrowed Birch | own scope Birch
```

<details>
<summary>Claude Code · Opus 5.6 · worker · command and result</summary>

![Claude Code · Opus 5.6. Late work sees Disposed through a borrowed reader and Birch through a new scope. During the request both read Birch.](runs/worker-claude.png)

[Read this capture as text](runs/worker-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- worker
Late True | borrowed Disposed | own scope Birch
Late False | borrowed Birch | own scope Birch
Exit 0
13/worker PASS Late True | borrowed Disposed | own scope Birch
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · worker · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Late work sees Disposed through a borrowed reader and Birch through a new scope. During the request both read Birch.](runs/worker-codex.png)

[Read this capture as text](runs/worker-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- worker
Late True | borrowed Disposed | own scope Birch
Late False | borrowed Birch | own scope Birch
Exit 0
13/worker PASS Late True | borrowed Disposed | own scope Birch
```

</details>

## Can a sequential test catch the bug?

Does the second attempt test a limit of one if the first permit has already been released?

[Ownership.cs](Ownership.cs) · Both hosts admit a request after release. Try before release and only the one-slot host refuses. Each path returns its permits. A sequential test costs less coordination and checks recovery. It cannot establish a bound under overlap. The starter repeats that ordering across HTTP using the actual first line as a signal. A delay alone would leave the relative order uncertain.

`dotnet run -c Release --no-build -- capacity`

![A one-slot gate refuses only the overlapping probe. With two slots both schedules succeed.](runs/capacity.png)

[Direct run as text](runs/capacity.txt)

```text
Slots 1 | refused after False | during True
Slots 2 | refused after False | during False
```

<details>
<summary>Claude Code · Opus 5.6 · capacity · command and result</summary>

![Claude Code · Opus 5.6. A one-slot gate refuses only the overlapping probe. With two slots both schedules succeed.](runs/capacity-claude.png)

[Read this capture as text](runs/capacity-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- capacity
Slots 1 | refused after False | during True
Slots 2 | refused after False | during False
Exit 0
13/capacity PASS Slots 1 | refused after False | during True
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · capacity · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. A one-slot gate refuses only the overlapping probe. With two slots both schedules succeed.](runs/capacity-codex.png)

[Read this capture as text](runs/capacity-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- capacity
Slots 1 | refused after False | during True
Slots 2 | refused after False | during False
Exit 0
13/capacity PASS Slots 1 | refused after False | during True
```

</details>

## The caller left or the clock expired

Keep the reader connected and expire just the slow operation. Which observation changes?

[Loopback.cs](Loopback.cs) · Run both schedules at each capacity. The linked token is signalled on both paths. The source flags distinguish Disconnect from Deadline. In the deadline run the client keeps the stream open until the handler reports cleanup. The following normal read succeeds because only the slow route uses the deadline. Timer dispatch costs a registration and this test does not measure timer precision. One combined signal suffices to stop work if no record of the reason is needed.

`dotnet run -c Release --no-build -- exercise`

![At both capacities the linked signal says Stop twice. The sources distinguish Disconnect from Deadline. All four recover.](runs/exercise.png)

[Direct run as text](runs/exercise.txt)

```text
Slots 2 | linked Stop/Stop | sources Disconnect/Deadline
Slots 1 | linked Stop/Stop | sources Disconnect/Deadline
All four | one slow event, fresh read 1 2 3
```

<details>
<summary>Claude Code · Opus 5.6 · exercise · command and result</summary>

![Claude Code · Opus 5.6. At both capacities the linked signal says Stop twice. The sources distinguish Disconnect from Deadline. All four recover.](runs/exercise-claude.png)

[Read this capture as text](runs/exercise-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- exercise
Slots 2 | linked Stop/Stop | sources Disconnect/Deadline
Slots 1 | linked Stop/Stop | sources Disconnect/Deadline
All four | one slow event, fresh read 1 2 3
Exit 0
13/exercise PASS Slots 2 | linked Stop/Stop | sources Disconnect/Deadline
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · exercise · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. At both capacities the linked signal says Stop twice. The sources distinguish Disconnect from Deadline. All four recover.](runs/exercise-codex.png)

[Read this capture as text](runs/exercise-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- exercise
Slots 2 | linked Stop/Stop | sources Disconnect/Deadline
Slots 1 | linked Stop/Stop | sources Disconnect/Deadline
All four | one slow event, fresh read 1 2 3
Exit 0
13/exercise PASS Slots 2 | linked Stop/Stop | sources Disconnect/Deadline
```

</details>

## Two signals at once

If two flags are already true when the catch filters run, which one came first?

[Ownership.cs](Ownership.cs) · A priority rule reports Caller because that branch wins. A two-flag observation says Both. Neither can recover the chronology. The single-signal controls agree, as does the case with no cancellation. Prioritization is sufficient for selecting one cleanup action. Keep both observations when the distinction matters and avoid attributing causality to the branch order.

`dotnet run -c Release --no-build -- signals`

![Caller wins the priority rule when both flags are set. The alternative records Both. Single and empty controls agree.](runs/signals.png)

[Direct run as text](runs/signals.txt)

```text
True/True | first Caller | flags Both
False/True | first Deadline | flags Deadline
True/False | first Caller | flags Caller
False/False | first Neither | flags Neither
```

<details>
<summary>Claude Code · Opus 5.6 · signals · command and result</summary>

![Claude Code · Opus 5.6. Caller wins the priority rule when both flags are set. The alternative records Both. Single and empty controls agree.](runs/signals-claude.png)

[Read this capture as text](runs/signals-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- signals
True/True | first Caller | flags Both
False/True | first Deadline | flags Deadline
True/False | first Caller | flags Caller
False/False | first Neither | flags Neither
Exit 0
13/signals PASS True/True | first Caller | flags Both
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · signals · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Caller wins the priority rule when both flags are set. The alternative records Both. Single and empty controls agree.](runs/signals-codex.png)

[Read this capture as text](runs/signals-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- signals
True/True | first Caller | flags Both
False/True | first Deadline | flags Deadline
True/False | first Caller | flags Caller
False/False | first Neither | flags Neither
Exit 0
13/signals PASS True/True | first Caller | flags Both
```

</details>

## Which A caller took the slot?

Can a release policy change who starts while leaving the total unchanged?

[Ownership.cs](Ownership.cs) · Treat the first character as the tenant and retain the specific owner. On disconnect, releasing A1 immediately admits A3. The subsequent completion for A1 must not erase the newer owner. Waiting for completion admits A4 instead. A1 and B1 enter in both runs. Without the intervening attempt both policies admit the same three names. Holding the slot can reject useful work while cleanup runs. Early release is valid only if the resource has already been relinquished.

`dotnet run -c Release --no-build -- round`

![Releasing on close admits A1 B1 A3. Waiting for completion admits A1 B1 A4. The frozen answer is B 3.](runs/round.png)

[Direct run as text](runs/round.txt)

```text
A3 | release on close A1B1A3 | on completion A1B1A4
Round 13 | B 3
Without A3 | both A1B1A4
```

<details>
<summary>Claude Code · Opus 5.6 · round · command and result</summary>

![Claude Code · Opus 5.6. Releasing on close admits A1 B1 A3. Waiting for completion admits A1 B1 A4. The frozen answer is B 3.](runs/round-claude.png)

[Read this capture as text](runs/round-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- round
A3 | release on close A1B1A3 | on completion A1B1A4
Round 13 | B 3
Without A3 | both A1B1A4
Exit 0
13/round PASS A3 | release on close A1B1A3 | on completion A1B1A4
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · round · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Releasing on close admits A1 B1 A3. Waiting for completion admits A1 B1 A4. The frozen answer is B 3.](runs/round-codex.png)

[Read this capture as text](runs/round-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- round
A3 | release on close A1B1A3 | on completion A1B1A4
Round 13 | B 3
Without A3 | both A1B1A4
Exit 0
13/round PASS A3 | release on close A1B1A3 | on completion A1B1A4
```

</details>

## How far did the producer get?

One update fits in the channel. Can the writer ask the source for update 3 before the first read?

[Pressure.cs](Pressure.cs) · Before anybody reads, DropOldest keeps replacing the one buffered item. We pull all three scripted updates and see only 3. Wait suspends the second write, so one item is buffered and another is already in the producer. Pull 3 has to wait. The reader then sees 123 in order. With one update both paths deliver 1. Dropping stale snapshots suits a display that needs only the newest value. Waiting preserves each item here at the cost of holding the producer open. The count stops at this producer. A remote model or network buffer could run ahead independently.

`dotnet run -c Release --no-build -- buffer`

![Before the first read DropOldest pulls three items and Wait pulls two. The reader sees 3 versus 123. Both deliver the single update.](runs/buffer.png)

[Direct run as text](runs/buffer.txt)

```text
Before read | DropOldest 3 | Wait 2 pulls
Seen | 3 vs 123
Single update | both see 1
```

<details>
<summary>Claude Code · Opus 5.6 · buffer · command and result</summary>

![Claude Code · Opus 5.6. Before the first read DropOldest pulls three items and Wait pulls two. The reader sees 3 versus 123. Both deliver the single update.](runs/buffer-claude.png)

[Read this capture as text](runs/buffer-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- buffer
Before read | DropOldest 3 | Wait 2 pulls
Seen | 3 vs 123
Single update | both see 1
Exit 0
13/buffer PASS Before read | DropOldest 3 | Wait 2 pulls
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · buffer · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Before the first read DropOldest pulls three items and Wait pulls two. The reader sees 3 versus 123. Both deliver the single update.](runs/buffer-codex.png)

[Read this capture as text](runs/buffer-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- buffer
Before read | DropOldest 3 | Wait 2 pulls
Seen | 3 vs 123
Single update | both see 1
Exit 0
13/buffer PASS Before read | DropOldest 3 | Wait 2 pulls
```

</details>

## Where did the result go?

If progress already fills the channel, how does the caller learn that the directory returned Birch?

[Pressure.cs](Pressure.cs) · Both producers finish. With an empty channel each returns Birch to the caller. Put Reading in the one available slot and DropWrite discards the incoming Birch. The stream alone now leaves the caller with Unknown. The second producer returns its result through the task, so losing progress cannot erase the answer. This adds a completion path the caller must observe. A single lossless stream may suffice if the consumer can always drain it. Neither route stores a durable receipt or proves that a remote client received one.

`dotnet run -c Release --no-build -- receipt`

![The full channel loses the terminal Birch and leaves Unknown. The separate task carries Birch. With the channel initially empty both return Birch.](runs/receipt.png)

[Direct run as text](runs/receipt.txt)

```text
Full | stream Unknown | task Birch
Empty | both Birch
```

<details>
<summary>Claude Code · Opus 5.6 · receipt · command and result</summary>

![Claude Code · Opus 5.6. The full channel loses the terminal Birch and leaves Unknown. The separate task carries Birch. With the channel initially empty both return Birch.](runs/receipt-claude.png)

[Read this capture as text](runs/receipt-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- receipt
Full | stream Unknown | task Birch
Empty | both Birch
Exit 0
13/receipt PASS Full | stream Unknown | task Birch
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · receipt · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. The full channel loses the terminal Birch and leaves Unknown. The separate task carries Birch. With the channel initially empty both return Birch.](runs/receipt-codex.png)

[Read this capture as text](runs/receipt-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- receipt
Full | stream Unknown | task Birch
Empty | both Birch
Exit 0
13/receipt PASS Full | stream Unknown | task Birch
```

</details>

## Who gets the second permit?

Three requests arrive in order A, A, B. With two available permits, can both policies admit two requests and disagree on which tenant loses?

[Fairness.cs](Fairness.cs) · Read each trace as admitted tenants followed by a slash and the refused tenants. Each request holds its lease until all have arrived. A shared pool grants both A requests. With one permit per tenant the second A fails and B succeeds. A single request per tenant succeeds either way. Remove B entirely and the split strands one permit while A is refused. A shared pool can therefore use more capacity on a skewed workload. These two fixed partitions represent two known tenants. Creating another partition per unverified label would change the budget.

`dotnet run -c Release --no-build -- tenants`

![With arrivals AAB the shared pool grants AA and refuses B. The split grants AB and refuses A. Both admit AB. With AA alone the split refuses the second A.](runs/tenants.png)

[Direct run as text](runs/tenants.txt)

```text
AAB | shared AA/B | split AB/A
Admitted/refused | AB both AB/ | AA AA/ vs A/A
```

<details>
<summary>Claude Code · Opus 5.6 · tenants · command and result</summary>

![Claude Code · Opus 5.6. With arrivals AAB the shared pool grants AA and refuses B. The split grants AB and refuses A. Both admit AB. With AA alone the split refuses the second A.](runs/tenants-claude.png)

[Read this capture as text](runs/tenants-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- tenants
AAB | shared AA/B | split AB/A
Admitted/refused | AB both AB/ | AA AA/ vs A/A
Exit 0
13/tenants PASS AAB | shared AA/B | split AB/A
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · tenants · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. With arrivals AAB the shared pool grants AA and refuses B. The split grants AB and refuses A. Both admit AB. With AA alone the split refuses the second A.](runs/tenants-codex.png)

[Read this capture as text](runs/tenants-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- tenants
AAB | shared AA/B | split AB/A
Admitted/refused | AB both AB/ | AA AA/ vs A/A
Exit 0
13/tenants PASS AAB | shared AA/B | split AB/A
```

</details>

## Which tenant spent the waiting time?

One A and one B are already active. Which of the next requests A, A, B wait when the host can queue two permits?

[Fairness.cs](Fairness.cs) · One A and one B hold both permits from tick 0 to tick 3. Three more requests arrive at tick 0. Read `AA/B` as two A requests waiting and B refused. Under the split, `AB/A` means one wait per tenant and the second A refused. Both waiters get permits at tick 3. They wait in parallel, so three ticks elapse. Adding their waits gives **six request-ticks** under either policy. The shared pool charges A all six. The split charges each tenant three.

A refused request never waits. Remove the extra A and both policies serve A and B. A split can leave a place unused when only A needs it. These ticks describe a fixed schedule. The test checks all leases return and no waiter remains. It measures no wall time.

`dotnet run -c Release --no-build -- queue`

![With two occupied permits, the shared queue takes AA and refuses B. The split takes AB and refuses A. Both incur six assigned waiting ticks. With AB both wait three ticks each.](runs/queue.png)

[Direct run as text](runs/queue.txt)

```text
Queued | shared AA/B 6 | split AB/A 6
Waited/refused and total ticks | AB both wait 3 each
```

<details>
<summary>Claude Code · Opus 5.6 · queue · command and result</summary>

![Claude Code · Opus 5.6. With two occupied permits, the shared queue takes AA and refuses B. The split takes AB and refuses A. Both incur six assigned waiting ticks. With AB both wait three ticks each.](runs/queue-claude.png)

[Read this capture as text](runs/queue-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- queue
Queued | shared AA/B 6 | split AB/A 6
Waited/refused and total ticks | AB both wait 3 each
Exit 0
13/queue PASS Queued | shared AA/B 6 | split AB/A 6
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · queue · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. With two occupied permits, the shared queue takes AA and refuses B. The split takes AB and refuses A. Both incur six assigned waiting ticks. With AB both wait three ticks each.](runs/queue-codex.png)

[Read this capture as text](runs/queue-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- queue
Queued | shared AA/B 6 | split AB/A 6
Waited/refused and total ticks | AB both wait 3 each
Exit 0
13/queue PASS Queued | shared AA/B 6 | split AB/A 6
```

</details>

## When is a cancelled slot free?

Cancellation has been requested and the first run still has cleanup to do. Can a second acquisition succeed?

[Fairness.cs](Fairness.cs) · The test fixes the next arrival either inside cleanup or after it. Disposing the one lease on the cancellation signal lets a second request in during cleanup. Keeping it through cleanup refuses that request. Both allow a later arrival and a final probe, so a test that checks only for leaks would miss the overlap. Hold the permit while cleanup still occupies the resource it represents. If cleanup uses an unrelated resource, holding it longer can needlessly refuse useful work. The schedule models cleanup with a flag and uses real leases. It does not time a disconnect.

`dotnet run -c Release --no-build -- cancellation`

![During cleanup early release admits the next request and holding the lease refuses it. Both admit a request after cleanup. The last probe succeeds.](runs/cancellation.png)

[Direct run as text](runs/cancellation.txt)

```text
During cleanup | early True | held False
After cleanup | both admit | probe succeeds
```

<details>
<summary>Claude Code · Opus 5.6 · cancellation · command and result</summary>

![Claude Code · Opus 5.6. During cleanup early release admits the next request and holding the lease refuses it. Both admit a request after cleanup. The last probe succeeds.](runs/cancellation-claude.png)

[Read this capture as text](runs/cancellation-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- cancellation
During cleanup | early True | held False
After cleanup | both admit | probe succeeds
Exit 0
13/cancellation PASS During cleanup | early True | held False
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · cancellation · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. During cleanup early release admits the next request and holding the lease refuses it. Both admit a request after cleanup. The last probe succeeds.](runs/cancellation-codex.png)

[Read this capture as text](runs/cancellation-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- cancellation
During cleanup | early True | held False
After cleanup | both admit | probe succeeds
Exit 0
13/cancellation PASS During cleanup | early True | held False
```

</details>

## Who owns the last permit?

Two hosts each have a limit of one. Can a provider with one remaining slot receive two overlapping requests?

[Scale.cs](Scale.cs) · The first admission holds a permit during the second attempt. With a separate gate the second host still sees one free slot. Point both hosts at the same gate and the immediate attempt fails. Both release every permit they acquire. Let the first finish before the second arrives and the peak is one in both runs. Separate gates suffice for separate provider accounts with independent limits. A shared budget requires coordination, with a decision about what to do if the coordinator cannot answer. Two objects in one process model the ownership error. No distributed service or actual provider is involved.

`dotnet run -c Release --no-build -- quota`

![Two local gates admit two overlapping calls. Sharing one gate limits the peak to one. Both allow sequential work.](runs/quota.png)

[Direct run as text](runs/quota.txt)

```text
quota | local peak 2 | shared peak 1
Sequential | peak 1 in both
Overlap    | provider allows 1 active call
```

<details>
<summary>Claude Code · Opus 5.6 · quota · command and result</summary>

![Claude Code · Opus 5.6. Two local gates admit two overlapping calls. Sharing one gate limits the peak to one. Both allow sequential work.](runs/quota-claude.png)

[Read this capture as text](runs/quota-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- quota
quota | local peak 2 | shared peak 1
Sequential | peak 1 in both
Overlap    | provider allows 1 active call
Exit 0
13/quota PASS quota | local peak 2 | shared peak 1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · quota · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Two local gates admit two overlapping calls. Sharing one gate limits the peak to one. Both allow sequential work.](runs/quota-codex.png)

[Read this capture as text](runs/quota-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- quota
quota | local peak 2 | shared peak 1
Sequential | peak 1 in both
Overlap    | provider allows 1 active call
Exit 0
13/quota PASS quota | local peak 2 | shared peak 1
```

</details>

## Which tenant never finishes?

One job finishes on each of four turns. Has every tenant received any service?

[Scale.cs](Scale.cs) · A arrives on every turn. B joins just behind the first A. Strict priority selects a fresh A even when B is older. First in, first out (FIFO) gives B the second turn and leaves the latest A waiting. With only A both policies empty the queue. Extend the arrival pattern and an A is always ready, so priority can defer B forever. Priority makes sense for an explicit emergency class that can legitimately preempt routine work. Arrival order requires tracking the queue and can make urgent callers wait. These are unit jobs on logical turns. Service duration, queue limits and simultaneous workers would need separate tests.

`dotnet run -c Release --no-build -- starvation`

![Four completions under each rule. A priority produces AAAA with B still waiting. Arrival order produces ABAA with A still waiting.](runs/starvation.png)

[Direct run as text](runs/starvation.txt)

```text
starvation | priority AAAA | FIFO ABAA
A alone    | both AAAA, nobody waiting
A priority | left B
In order   | left A
```

<details>
<summary>Claude Code · Opus 5.6 · starvation · command and result</summary>

![Claude Code · Opus 5.6. Four completions under each rule. A priority produces AAAA with B still waiting. Arrival order produces ABAA with A still waiting.](runs/starvation-claude.png)

[Read this capture as text](runs/starvation-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- starvation
starvation | priority AAAA | FIFO ABAA
A alone    | both AAAA, nobody waiting
A priority | left B
In order   | left A
Exit 0
13/starvation PASS starvation | priority AAAA | FIFO ABAA
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · starvation · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Four completions under each rule. A priority produces AAAA with B still waiting. Arrival order produces ABAA with A still waiting.](runs/starvation-codex.png)

[Read this capture as text](runs/starvation-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- starvation
starvation | priority AAAA | FIFO ABAA
A alone    | both AAAA, nobody waiting
A priority | left B
In order   | left A
Exit 0
13/starvation PASS starvation | priority AAAA | FIFO ABAA
```

</details>

## A second connection or a second run?

The reader has processed event 1. How many times must the scripted agent run to recover the last two events?

[Replay.cs](Replay.cs) · The agent has already produced all three events when the reader loses its connection. Reissuing the request calls Start again and appends a second 1 to the reader’s history. The saved run can instead supply only IDs greater than the reader’s last processed ID. An uninterrupted reader sees 1, 2, 3 either way. Starting again can be simpler for a cheap repeatable read if the consumer discards its earlier results. Replaying a suffix costs retained state and requires a trusted association with the same run. An in-memory event array cannot survive a process restart.

`dotnet run -c Release --no-build -- resume`

![After event 1, restart calls the agent twice in total and the reader sees 1 1 2 3. Replay uses one call and the reader sees 1 2 3.](runs/resume.png)

[Direct run as text](runs/resume.txt)

```text
resume | restart calls 2 | replay calls 1
Connected | both 1 call, events 1 2 3
Restart   | 1 1 2 3
Replay    | 1 2 3
```

<details>
<summary>Claude Code · Opus 5.6 · resume · command and result</summary>

![Claude Code · Opus 5.6. After event 1, restart calls the agent twice in total and the reader sees 1 1 2 3. Replay uses one call and the reader sees 1 2 3.](runs/resume-claude.png)

[Read this capture as text](runs/resume-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- resume
resume | restart calls 2 | replay calls 1
Connected | both 1 call, events 1 2 3
Restart   | 1 1 2 3
Replay    | 1 2 3
Exit 0
13/resume PASS resume | restart calls 2 | replay calls 1
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · resume · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. After event 1, restart calls the agent twice in total and the reader sees 1 1 2 3. Replay uses one call and the reader sees 1 2 3.](runs/resume-codex.png)

[Read this capture as text](runs/resume-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- resume
resume | restart calls 2 | replay calls 1
Connected | both 1 call, events 1 2 3
Restart   | 1 1 2 3
Replay    | 1 2 3
Exit 0
13/resume PASS resume | restart calls 2 | replay calls 1
```

</details>

## Which event fell out of the window?

If the reader processed 1 and the oldest retained event is 3, can the host safely send just 3?

[Replay.cs](Replay.cs) · Keep only event 3 and vary the last event the viewer processed. At 1, the missing event 2 named Birch, so sending 3 alone would announce completion without the room. The snapshot at version 3 restores both. At 2, sending just 3 works. At 3, there is nothing to send. With 2 and 3 retained, a reader at 1 can take the ordinary suffix.

The gap check assumes a nonempty, consecutive tail. It cannot find an internal hole. Keeping a snapshot costs storage and requires the state and version to agree. A current answer alone cannot reconstruct the sequence for an audit.

`dotnet run -c Release --no-build -- expiry`

![After ID 1 both paths can deliver retained events 2 and 3. With only 3 retained the suffix omits Birch. The snapshot supplies version 3, Found Birch and Read complete.](runs/expiry.png)

[Direct run as text](runs/expiry.txt)

```text
expiry | suffix 3 | snapshot 3 Found Birch, Read complete
Kept 2 3 | after 1 both return events 2 3
Kept 3   | after 2 return 3, after 3 no events
```

<details>
<summary>Claude Code · Opus 5.6 · expiry · command and result</summary>

![Claude Code · Opus 5.6. After ID 1 both paths can deliver retained events 2 and 3. With only 3 retained the suffix omits Birch. The snapshot supplies version 3, Found Birch and Read complete.](runs/expiry-claude.png)

[Read this capture as text](runs/expiry-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- expiry
expiry | suffix 3 | snapshot 3 Found Birch, Read complete
Kept 2 3 | after 1 both return events 2 3
Kept 3   | after 2 return 3, after 3 no events
Exit 0
13/expiry PASS expiry | suffix 3 | snapshot 3 Found Birch, Read complete
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · expiry · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. After ID 1 both paths can deliver retained events 2 and 3. With only 3 retained the suffix omits Birch. The snapshot supplies version 3, Found Birch and Read complete.](runs/expiry-codex.png)

[Read this capture as text](runs/expiry-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- expiry
expiry | suffix 3 | snapshot 3 Found Birch, Read complete
Kept 2 3 | after 1 both return events 2 3
Kept 3   | after 2 return 3, after 3 no events
Exit 0
13/expiry PASS expiry | suffix 3 | snapshot 3 Found Birch, Read complete
```

</details>

## Is event 2 enough to identify a reader?

Keep the event ID fixed. Change only the viewer and then only the run. Which requests still return Birch?

[Replay.cs](Replay.cs) · Ann can read event 2 of R1 with either rule. Selecting by event ID alone also returns the same saved text to Ben or when Ann asks for R2. The second path checks the viewer and run before selecting any event. In this fixture both checks are necessary. A reader already restricted to the correct authorized stream can use the event number alone within that stream. Establishing that restriction costs a trusted identity and a current authorization decision. The names here are test inputs. They provide no authentication, and a real policy may allow delegates or withdraw access during a run.

`dotnet run -c Release --no-build -- identity`

![Ann reading R1 receives Found Birch through both routes. ID lookup also returns it to Ben or for R2. Binding the owner and run denies both mismatches.](runs/identity.png)

[Direct run as text](runs/identity.txt)

```text
identity | ID only Found Birch | bound Denied
ID only | own Found Birch | Ben Found Birch | R2 Found Birch
Bound | own Found Birch | Ben Denied | R2 Denied
```

<details>
<summary>Claude Code · Opus 5.6 · identity · command and result</summary>

![Claude Code · Opus 5.6. Ann reading R1 receives Found Birch through both routes. ID lookup also returns it to Ben or for R2. Binding the owner and run denies both mismatches.](runs/identity-claude.png)

[Read this capture as text](runs/identity-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- identity
identity | ID only Found Birch | bound Denied
ID only | own Found Birch | Ben Found Birch | R2 Found Birch
Bound | own Found Birch | Ben Denied | R2 Denied
Exit 0
13/identity PASS identity | ID only Found Birch | bound Denied
```

</details>

<details>
<summary>ChatGPT Codex · GPT-6.3 Astra · identity · command and result</summary>

![ChatGPT Codex · GPT-6.3 Astra. Ann reading R1 receives Found Birch through both routes. ID lookup also returns it to Ben or for R2. Binding the owner and run denies both mismatches.](runs/identity-codex.png)

[Read this capture as text](runs/identity-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build -- identity
identity | ID only Found Birch | bound Denied
ID only | own Found Birch | Ben Found Birch | R2 Found Birch
Bound | own Found Birch | Ben Denied | R2 Denied
Exit 0
13/identity PASS identity | ID only Found Birch | bound Denied
```

</details>

[Worked exercise](Solution.md) · [Chapter index](../../Comparisons.md)

[Play Round 14](../14-MoveLedger/Comparison.md) · [Back to the project](README.md)
