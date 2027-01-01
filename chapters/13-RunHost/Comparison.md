# What happens to a second reader?

A caller has received the first event of a slow room lookup. A second caller asks for an ordinary lookup. Suppose the downstream directory allows only one active read. Where does the second request stop?

Run the checks from this project directory.

```sh
dotnet run -c Release
```

## Hold the first call open

[Program.cs](Program.cs) starts two independent loopback hosts in succession. Both stream the same events. The only configuration change is the number of available slots. The caller waits for the slow stream’s first event before issuing its next request, so no sleep or timing guess is needed.

[Comparison.cs](Comparison.cs) checks the competing HTTP response before the first caller disconnects. The two-slot run omits the tighter one-read limit. It still has a finite ceiling so the example only needs two callers.

| Slots | Competing response | Events in that response | After the slow reader disconnects |
| --- | --- | --- | --- |
| Two | 200 | Reading, Found Birch, Read complete | A fresh read completes |
| One | 429 | None | A fresh read completes |

The two-slot run completes a second read while the first remains active. If the downstream service permits one, the host has already admitted more work than it should. In the one-slot run the immediate attempt to acquire capacity fails. The handler returns before emitting any progress. That protects the slot limit at the cost of turning away useful work. If two simultaneous reads are affordable, the second run is unnecessarily restrictive.

## Verify recovery

Closing the unfinished response triggers the cancellation check. The slow operation waits on a token linked to the request and the test deadline. The handler releases capacity in its cleanup block and reports whether cancellation happened after exactly one event. The caller then checks that a new read starts at event one with a different run ID and finishes in order. IDs vary between runs.

A refusal alone would also pass a test against a permanently stuck host. The subsequent successful request rules that out in the single-slot case. A fresh process resets the host, port and slot counter. The 20-second guard limits a stalled test. The worked exercise checks the difference between an elapsed tool deadline and a disconnected reader.

These are admission and recovery checks under a chosen overlap. They establish no throughput target, cross-host limit or fairness guarantee. A waiting queue would need a separate bound and tests for requests abandoned while waiting.

[Project guide](README.md)    [Worked exercise](Solution.md)

## Claude Code vs. ChatGPT Codex · Round 13

Let the slow reader receive one event, then predict what the server will send the second caller.

**Play before looking.** One slot per tenant. A1 opens, B1 opens, A2 tries, A1 disconnects, A3 tries, cancellation of A1 completes, A4 tries. Rejected requests never queue. Release a slot only on completed cancellation. Does A3 start (A yes, B no)? Count admitted requests across both tenants.

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code | ChatGPT Codex | Required answer |
| --- | --- | --- |
| B 3 | B 3 | B 3 |

A1 still owns its slot when A3 arrives. A1, B1 and A4 start. A disconnect alone cannot prove that capacity is free.

Each contestant has 14 of 14 points. Award yourself one point only for both the decision and the number. [Play the rounds](../../Contest.md) or check the [recorded answers](../../results/score.png).

</details>

## Reproduce the C# comparison

From the repository root, prepare the [Release build and optional subscription sessions](../../AgentRuns.md). Chapter 13 selects this project. These previews show the instruction before you send it. Add `-Live` only to the last two commands for an actual service request.

```powershell
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 13 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 13 -Full
```

### Was the first reader still active?

With two slots the second request gets HTTP 200 and three events. With one slot it gets HTTP 429 and no events while the slow reader holds the first slot.

![The two command events agree on 1 case. With two slots the second request gets HTTP 200 and three events. With one slot it gets HTTP 429 and no events while the slow reader holds the first slot.](runs/paired.png)

If both slot limits admit the competing request, check that it arrived after the first event and before disconnection. Then follow the fresh read through all three events after cancellation. A refusal alone could also come from a host that never releases capacity.

The chapter view above selects actual rows from the complete 30-case run. Open the two records below for each case. The viewer displays the clients’ tool events. Only the separate prediction round earns a point.

<details>
<summary>Claude Code · default · command, result and text</summary>

![Claude Code default result. Two slots allow three events for the competing reader. One slot returns 429. A fresh read completes after cancellation.](runs/default-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build
Two slots | second request 200 | 3 events
Closing the slow reader.
Read cancelled. Capacity released.
94e4f3cb5e934eb9bdad3e1426ef651c 1 Reading
94e4f3cb5e934eb9bdad3e1426ef651c 2 Found Birch
94e4f3cb5e934eb9bdad3e1426ef651c 3 Read complete
One slot | second request 429 | 0 events
Closing the slow reader.
Read cancelled. Capacity released.
107338e0a1c0463ca4787d8533c0a761 1 Reading
107338e0a1c0463ca4787d8533c0a761 2 Found Birch
107338e0a1c0463ca4787d8533c0a761 3 Read complete
Exit 0
13/default PASS Second request | two slots HTTP 200 | one slot HTTP 429
```

</details>

<details>
<summary>ChatGPT Codex · default · command, result and text</summary>

![ChatGPT Codex default result. Two slots allow three events for the competing reader. One slot returns 429. A fresh read completes after cancellation.](runs/default-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build
Two slots | second request 200 | 3 events
Closing the slow reader.
Read cancelled. Capacity released.
06bcf8fe00134797a904f25ef1485b4d 1 Reading
06bcf8fe00134797a904f25ef1485b4d 2 Found Birch
06bcf8fe00134797a904f25ef1485b4d 3 Read complete
One slot | second request 429 | 0 events
Closing the slow reader.
Read cancelled. Capacity released.
b552e873c071462c8e2cc75d325c5a48 1 Reading
b552e873c071462c8e2cc75d325c5a48 2 Found Birch
b552e873c071462c8e2cc75d325c5a48 3 Read complete
Exit 0
13/default PASS Second request | two slots HTTP 200 | one slot HTTP 429
```

</details>

## Captured runs

The screenshots show both paths in the Windows run viewer. Build this project with `dotnet build -c Release` first. The examples ran on Windows x64 with SDK 11.0.101, .NET 11.0.1 and C# 15. Rerun to reset. An exit code of zero means the checks passed, including the expected limitations of the simpler path.

`dotnet run -c Release --no-build`

![Two slots allow three events for the competing reader. One slot returns 429. A fresh read completes after cancellation.](runs/default.png)

<details>
<summary>Read the output as text</summary>

```text
Two slots | second request 200 | 3 events
Closing the slow reader.
Read cancelled. Capacity released.
758d447cb2df4cf2aa3d90ad78c597e0 1 Reading
758d447cb2df4cf2aa3d90ad78c597e0 2 Found Birch
758d447cb2df4cf2aa3d90ad78c597e0 3 Read complete
One slot | second request 429 | 0 events
Closing the slow reader.
Read cancelled. Capacity released.
4af7ec6a08b14567894b06a61c015d6e 1 Reading
4af7ec6a08b14567894b06a61c015d6e 2 Found Birch
4af7ec6a08b14567894b06a61c015d6e 3 Read complete
```

</details>
