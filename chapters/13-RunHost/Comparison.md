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

The [tested project](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/d5d04c0f9747ceef63d06aef2acead2dfcf3d993/chapters/13-RunHost) ran on Windows x64 with SDK 11.0.101, net11.0, .NET 11.0.1 and C# 15. Run individual commands in this project folder. Start a new process to reset the fixture.

### What the two clients ran

Claude Code ‒ Opus 5.6 (client 2.1.335) and ChatGPT Codex ‒ GPT-6.3 Astra (client 0.180.0-alpha.5.1) each ran the same chapter command. We explicitly selected `high` effort in both clients. The shared label cannot establish equal reasoning budgets. The application uses local test data. A successful run earns no prediction points.

The Windows viewer shows recorded command events. Paired views select one result per case. The direct and client captures below include the full case output. A pass means the program reproduced the expected behavior, including deliberate failures. If a result differs, compare the command and exit status first, then find the first output line that diverges. Run IDs change between processes. Compare their grouping and the order of events within each run.

### Was the first reader still active?

With two slots the second request gets HTTP 200 and three events. With one slot it gets HTTP 429 and no events while the slow reader holds the first slot.

![With two slots the second request gets HTTP 200 and three events. With one slot it gets HTTP 429 and no events while the slow reader holds the first slot.](runs/paired.png)

*Both clients · comparison results* · [Read both client results as text](runs/paired.txt)

If both slot limits admit the competing request, check that it arrived after the first event and before disconnection. Then follow the fresh read through all three events after cancellation. A refusal alone could also come from a host that never releases capacity.

## Captured runs

`dotnet run -c Release --no-build`

![Two slots allow three events for the competing reader. One slot returns 429. A fresh read completes after cancellation.](runs/default.png)

*Direct run · default · exit 0* · [Command and result](runs/default.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Two slots | second request 200 | 3 events
Closing the slow reader.
Read cancelled. Capacity released.
454deabd474b4552bb62112ef944339d 1 Reading
454deabd474b4552bb62112ef944339d 2 Found Birch
454deabd474b4552bb62112ef944339d 3 Read complete
One slot | second request 429 | 0 events
Closing the slow reader.
Read cancelled. Capacity released.
22782ff03d374d10bc633bb343ae580b 1 Reading
22782ff03d374d10bc633bb343ae580b 2 Found Birch
22782ff03d374d10bc633bb343ae580b 3 Read complete
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · default · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Two slots allow three events for the competing reader. One slot returns 429. A fresh read completes after cancellation.](runs/default-claude.png)

*Claude Code ‒ Opus 5.6 · default · exit 0* · [Command and result](runs/default-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build
Two slots | second request 200 | 3 events
Closing the slow reader.
Read cancelled. Capacity released.
764978b126154746b7b13efcb52dbeb6 1 Reading
764978b126154746b7b13efcb52dbeb6 2 Found Birch
764978b126154746b7b13efcb52dbeb6 3 Read complete
One slot | second request 429 | 0 events
Closing the slow reader.
Read cancelled. Capacity released.
6b53b3e048e14d6b949de9f205fe1333 1 Reading
6b53b3e048e14d6b949de9f205fe1333 2 Found Birch
6b53b3e048e14d6b949de9f205fe1333 3 Read complete
Exit 0
13/default PASS Second request | two slots HTTP 200 | one slot HTTP 429
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · default · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Two slots allow three events for the competing reader. One slot returns 429. A fresh read completes after cancellation.](runs/default-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · default · exit 0* · [Command and result](runs/default-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 13 -Full
[chapters/13-RunHost] dotnet run -c Release --no-build
Two slots | second request 200 | 3 events
Closing the slow reader.
Read cancelled. Capacity released.
c5ae424bfa4b4a2da31f8073e79e0a3f 1 Reading
c5ae424bfa4b4a2da31f8073e79e0a3f 2 Found Birch
c5ae424bfa4b4a2da31f8073e79e0a3f 3 Read complete
One slot | second request 429 | 0 events
Closing the slow reader.
Read cancelled. Capacity released.
e6dbab70bd544565b2de7cb4061ab474 1 Reading
e6dbab70bd544565b2de7cb4061ab474 2 Found Birch
e6dbab70bd544565b2de7cb4061ab474 3 Read complete
Exit 0
13/default PASS Second request | two slots HTTP 200 | one slot HTTP 429
```

</details>
