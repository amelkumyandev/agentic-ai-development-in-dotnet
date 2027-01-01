# Chapter 5. Which room did the caller authorize?

A proposal contains two properties named `room`. The first says Birch and the second says Cedar. Only Cedar is in scope. Predict whether the store will see a read.

## Claude Code vs. ChatGPT Codex · Round 05

Hand Codex and Claude Code a request naming both Birch and Cedar, then predict which room reaches the store.

**Play before looking.** The only allowed key is room, exactly once. Only Cedar is in scope. Try [room=Cedar], [room=Birch,room=Cedar], [room=Cedar,owner=Sam], [room=Birch]. Compare strict parsing with last-key-wins parsing that ignores unknown keys. Does relaxing the parser increase reads (A yes, B no)? By how many?

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code | ChatGPT Codex | Required answer |
| --- | --- | --- |
| A 2 | A 2 | A 2 |

Only the first request qualifies under both rules. Duplicate handling and an ignored owner each let one extra Cedar read through.

Each contestant has 6 of 6 points. Award yourself one point only for both the decision and the number. [Play the rounds](../../Contest.md) or check the [recorded answers](../../results/score.png).

</details>


## Reproduce the twelve comparisons

From the repository root run `pwsh -NoProfile -File Verify.ps1 -Chapter 5` to build the project and its trimmed child. Then use the commands below in this folder. See [setup, code and reset instructions](README.md). Each run creates a fresh directory or calendar. Any unexpected decision, interval or effect fails the process. Check the first mismatching field and the number of reads, even when the final answers agree.

The direct captures show the Windows run viewer on x64 with SDK 11.0.101, net11.0, C# 15, .NET 11.0.1 and Release binaries.

Both subscription clients ran the same Release programs. The paired Windows viewer reads their recorded tool events. The expandable captures give each client’s output and accessible text. The script inside the application made each decision. Execution earns no prediction points.

![Both clients ran the six host comparisons.](runs/paired.png)

![Both clients ran the streaming, deployment and version comparisons.](runs/paired-advanced.png)

## Which room reaches the store?

The first three rows allow duplicates in the relaxed column. The next two skip unknown fields. The controls allow duplicates but have none. Read the counter after the slash. Swapping the two values changes the surviving room here. Decoding the escaped name still exposes the duplicate. After binding, the scope check sees only one name. The extra organizer is ignored in this experiment. Compare the separate scope case to see what happens when code actually uses it.

`dotnet run -c Release --no-build`

![Birch then Cedar gives one relaxed Cedar read. Reversing the order gives none. Strict binding rejects both.](runs/default.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Proposal              relaxed          strict       (room or code/reads)
Birch then Cedar      Cedar/1          Invalid/0
Cedar then Birch      Denied/0         Invalid/0
escaped room          Cedar/1          Invalid/0
Cedar + organizer     Cedar/1          Invalid/0
Cedar + owner         Cedar/1          Invalid/0
Birch                 Denied/0         Denied/0
Cedar                 Cedar/1          Cedar/1
```

</details>

<details>
<summary>Claude Code · default · command, result and text</summary>

![Claude Code. Birch then Cedar gives one relaxed Cedar read. Reversing the order gives none. Strict binding rejects both.](runs/default-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 5 -Full
[chapters/05-RoomTools] dotnet run -c Release --no-build
Proposal              relaxed          strict       (room or code/reads)
Birch then Cedar      Cedar/1          Invalid/0
Cedar then Birch      Denied/0         Invalid/0
escaped room          Cedar/1          Invalid/0
Cedar + organizer     Cedar/1          Invalid/0
Cedar + owner         Cedar/1          Invalid/0
Birch                 Denied/0         Denied/0
Cedar                 Cedar/1          Cedar/1
Exit 0
05/default PASS Birch then Cedar Cedar/1 Invalid/0
```

</details>

<details>
<summary>ChatGPT Codex · default · command, result and text</summary>

![ChatGPT Codex. Birch then Cedar gives one relaxed Cedar read. Reversing the order gives none. Strict binding rejects both.](runs/default-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 5 -Full
[chapters/05-RoomTools] dotnet run -c Release --no-build
Proposal              relaxed          strict       (room or code/reads)
Birch then Cedar      Cedar/1          Invalid/0
Cedar then Birch      Denied/0         Invalid/0
escaped room          Cedar/1          Invalid/0
Cedar + organizer     Cedar/1          Invalid/0
Cedar + owner         Cedar/1          Invalid/0
Birch                 Denied/0         Denied/0
Cedar                 Cedar/1          Cedar/1
Exit 0
05/default PASS Birch then Cedar Cedar/1 Invalid/0
```

</details>

## Can a request for inventory reserve a room?

Each test starts with no reservation. One dispatcher exposes both operations to an inventory task. The other checks the name before parsing. The same valid Cedar arguments cause a write in the first and no call in the second. The positive control prevents an implementation that just refuses everything from passing. A real booking workflow would need a separate decision about permission and approval.

`dotnet run -c Release --no-build -- surface`

![The broad route writes once for reserve. The inventory route refuses before any operation. Both read Cedar once.](runs/surface.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Read-only task    both tools          inventory only     (reads/writes)
reserve           Reserved/0/1        UnknownTool/0/0
inventory         Cedar/1/0           Cedar/1/0
```

</details>

<details>
<summary>Claude Code · surface · command, result and text</summary>

![Claude Code. The broad route writes once for reserve. The inventory route refuses before any operation. Both read Cedar once.](runs/surface-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 5 -Full
[chapters/05-RoomTools] dotnet run -c Release --no-build -- surface
Read-only task    both tools          inventory only     (reads/writes)
reserve           Reserved/0/1        UnknownTool/0/0
inventory         Cedar/1/0           Cedar/1/0
Exit 0
05/surface PASS reserve Reserved/0/1 UnknownTool/0/0
```

</details>

<details>
<summary>ChatGPT Codex · surface · command, result and text</summary>

![ChatGPT Codex. The broad route writes once for reserve. The inventory route refuses before any operation. Both read Cedar once.](runs/surface-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 5 -Full
[chapters/05-RoomTools] dotnet run -c Release --no-build -- surface
Read-only task    both tools          inventory only     (reads/writes)
reserve           Reserved/0/1        UnknownTool/0/0
inventory         Cedar/1/0           Cedar/1/0
Exit 0
05/surface PASS reserve Reserved/0/1 UnknownTool/0/0
```

</details>

## Two integers can describe an impossible meeting

The synthetic hour begins at 13:00 UTC. Both binders require two integers. The v1 description names minutes for duration and seconds for start. The host implements the constraints directly. A start of 3540 and length of two minutes each fit their individual bounds. Their sum exceeds 3600. Making the description longer cannot reject that combination. An already validated internal interval can skip the JSON step.

`dotnet run -c Release --no-build -- schema`

![The last minute plus two minutes crosses the hour. Shape alone returns free. Host validation makes zero reads.](runs/schema.png)

<details>
<summary>Direct execution and transcript</summary>

```text
check_cedar vs check_cedar_v1 | start s, duration min
0/15 | shape [0,900) free reads 1 | host [0,900) free reads 1
0/missing | shape reject reads 0 | host reject reads 0
0/0 | shape [0,0) free reads 1 | host reject reads 0
0/61 | shape [0,3660) busy reads 1 | host reject reads 0
3540/2 | shape [3540,3660) free reads 1 | host reject reads 0
```

</details>

<details>
<summary>Claude Code · schema · command, result and text</summary>

![Claude Code. The last minute plus two minutes crosses the hour. Shape alone returns free. Host validation makes zero reads.](runs/schema-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 5 -Full
[chapters/05-RoomTools] dotnet run -c Release --no-build -- schema
check_cedar vs check_cedar_v1 | start s, duration min
0/15 | shape [0,900) free reads 1 | host [0,900) free reads 1
0/missing | shape reject reads 0 | host reject reads 0
0/0 | shape [0,0) free reads 1 | host reject reads 0
0/61 | shape [0,3660) busy reads 1 | host reject reads 0
3540/2 | shape [3540,3660) free reads 1 | host reject reads 0
Exit 0
05/schema PASS 3540/2 | shape [3540,3660) free reads 1 | host reject reads 0
```

</details>

<details>
<summary>ChatGPT Codex · schema · command, result and text</summary>

![ChatGPT Codex. The last minute plus two minutes crosses the hour. Shape alone returns free. Host validation makes zero reads.](runs/schema-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 5 -Full
[chapters/05-RoomTools] dotnet run -c Release --no-build -- schema
check_cedar vs check_cedar_v1 | start s, duration min
0/15 | shape [0,900) free reads 1 | host [0,900) free reads 1
0/missing | shape reject reads 0 | host reject reads 0
0/0 | shape [0,0) free reads 1 | host reject reads 0
0/61 | shape [0,3660) busy reads 1 | host reject reads 0
3540/2 | shape [3540,3660) free reads 1 | host reject reads 0
Exit 0
05/schema PASS 3540/2 | shape [3540,3660) free reads 1 | host reject reads 0
```

</details>

## Whose permission does a field select?

Both paths accept the same test proposal, including the organizer. Both use the same table of permissions. Only the source of the account changes. A real B request for Birch succeeds in the positive control. Binding to A prevents a mistaken choice of B even when the field is accepted. The ordinary strict endpoint also rejects the field. No authentication service runs here.

`dotnet run -c Release --no-build -- scope`

![A claim to be B permits a Birch read when trusted. Holding the caller at A gives Denied with zero reads.](runs/scope.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Host A              trust organizer     bind host     (room or code/reads)
Birch claiming B    Birch/1             Denied/0
Birch alone         Denied/0            Denied/0
Cedar alone         Cedar/1             Cedar/1
```

</details>

<details>
<summary>Claude Code · scope · command, result and text</summary>

![Claude Code. A claim to be B permits a Birch read when trusted. Holding the caller at A gives Denied with zero reads.](runs/scope-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 5 -Full
[chapters/05-RoomTools] dotnet run -c Release --no-build -- scope
Host A              trust organizer     bind host     (room or code/reads)
Birch claiming B    Birch/1             Denied/0
Birch alone         Denied/0            Denied/0
Cedar alone         Cedar/1             Cedar/1
Exit 0
05/scope PASS Birch claiming B Birch/1 Denied/0
```

</details>

<details>
<summary>ChatGPT Codex · scope · command, result and text</summary>

![ChatGPT Codex. A claim to be B permits a Birch read when trusted. Holding the caller at A gives Denied with zero reads.](runs/scope-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 5 -Full
[chapters/05-RoomTools] dotnet run -c Release --no-build -- scope
Host A              trust organizer     bind host     (room or code/reads)
Birch claiming B    Birch/1             Denied/0
Birch alone         Denied/0            Denied/0
Cedar alone         Cedar/1             Cedar/1
Exit 0
05/scope PASS Birch claiming B Birch/1 Denied/0
```

</details>

## Which error can the caller repair?

Raw output exposes an internal maintenance label. The small reply keeps room and seats. The second comparison varies how the host sees an error. A generic error stops both failures. A typed Invalid can use a separately supplied Cedar correction once. Denied gets no retry. A type alone cannot provide a missing fact. If neither correction nor distinct next action exists, the generic stop may suffice.

`dotnet run -c Release --no-build -- result`

![The typed reply omits service-17. A supplied correction recovers from missing room in two calls and one read. Denial stops.](runs/result.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Raw     Cedar 8 service-17
Typed   {"code":"Found","value":{"room":"Cedar","seats":8}}
Input     generic error     typed reply     (final code/calls/reads)
missing   Error/1/0         Found/2/1
Birch     Error/1/0         Denied/1/0
Cedar     Found/1/1         Found/1/1
```

</details>

<details>
<summary>Claude Code · result · command, result and text</summary>

![Claude Code. The typed reply omits service-17. A supplied correction recovers from missing room in two calls and one read. Denial stops.](runs/result-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 5 -Full
[chapters/05-RoomTools] dotnet run -c Release --no-build -- result
Raw     Cedar 8 service-17
Typed   {"code":"Found","value":{"room":"Cedar","seats":8}}
Input     generic error     typed reply     (final code/calls/reads)
missing   Error/1/0         Found/2/1
Birch     Error/1/0         Denied/1/0
Cedar     Found/1/1         Found/1/1
Exit 0
05/result PASS missing Error/1/0 Found/2/1
```

</details>

<details>
<summary>ChatGPT Codex · result · command, result and text</summary>

![ChatGPT Codex. The typed reply omits service-17. A supplied correction recovers from missing room in two calls and one read. Denial stops.](runs/result-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 5 -Full
[chapters/05-RoomTools] dotnet run -c Release --no-build -- result
Raw     Cedar 8 service-17
Typed   {"code":"Found","value":{"room":"Cedar","seats":8}}
Input     generic error     typed reply     (final code/calls/reads)
missing   Error/1/0         Found/2/1
Birch     Error/1/0         Denied/1/0
Cedar     Found/1/1         Found/1/1
Exit 0
05/result PASS missing Error/1/0 Found/2/1
```

</details>

## When ignoring a new filter returns the wrong room

Older callers still work. The older strict contract also refuses a perfectly good floor 2, while permissive skipping silently accepts floor 3. A nullable integer lets this particular service equate omission and explicit null. A text digit fails binding. The extra assertions keep organizer, duplicate floor and unauthorized room out. See the [worked exercise](Solution.md).

`dotnet run -c Release --no-build -- floor`

![A skipped floor 3 reads Cedar. The old strict contract rejects the property. The extended contract denies the mismatch.](runs/floor.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Floor       old strict     old skip        extended     (room or code/reads)
omitted     Cedar/1        Cedar/1         Cedar/1
null        Invalid/0      Cedar/1         Cedar/1
2           Invalid/0      Cedar/1         Cedar/1
3           Invalid/0      Cedar/1         Denied/0
text        Invalid/0      Cedar/1         Invalid/0
```

</details>

<details>
<summary>Claude Code · floor · command, result and text</summary>

![Claude Code. A skipped floor 3 reads Cedar. The old strict contract rejects the property. The extended contract denies the mismatch.](runs/floor-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 5 -Full
[chapters/05-RoomTools] dotnet run -c Release --no-build -- floor
Floor       old strict     old skip        extended     (room or code/reads)
omitted     Cedar/1        Cedar/1         Cedar/1
null        Invalid/0      Cedar/1         Cedar/1
2           Invalid/0      Cedar/1         Cedar/1
3           Invalid/0      Cedar/1         Denied/0
text        Invalid/0      Cedar/1         Invalid/0
Exit 0
05/floor PASS 3 Invalid/0 Cedar/1 Denied/0
```

</details>

<details>
<summary>ChatGPT Codex · floor · command, result and text</summary>

![ChatGPT Codex. A skipped floor 3 reads Cedar. The old strict contract rejects the property. The extended contract denies the mismatch.](runs/floor-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 5 -Full
[chapters/05-RoomTools] dotnet run -c Release --no-build -- floor
Floor       old strict     old skip        extended     (room or code/reads)
omitted     Cedar/1        Cedar/1         Cedar/1
null        Invalid/0      Cedar/1         Cedar/1
2           Invalid/0      Cedar/1         Cedar/1
3           Invalid/0      Cedar/1         Denied/0
text        Invalid/0      Cedar/1         Invalid/0
Exit 0
05/floor PASS 3 Invalid/0 Cedar/1 Denied/0
```

</details>

## The missing first digit

The standalone visit example includes a UTF-8 character, a JSON escape and a number. Reuse reader state in both variants. Vary whether the next buffer starts with the unconsumed suffix. Three selected cuts and bytewise input expose failures. All 62 single cuts of the corrected reader match the whole buffer, including the decoded text, duration, seats and read count. For one small complete payload the whole-buffer path is simpler.

`dotnet run -c Release --no-build -- splits`

![At byte 57 state alone yields 20 minutes. Retaining unread bytes yields 120 minutes. Both perform one read.](runs/splits.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Whole: 61 bytes | Cedar, caf\u00e9!, 120 min | 8 seats
Split inside      state only           state + unread bytes   (status/reads)
UTF-8    @37      Invalid/0            Found/1 120 min
escape   @42      Invalid/0            Found/1 120 min
number   @57      Found/1 20 min       Found/1 120 min
Offsets 0..61 all match whole. Bytewise: Invalid/0 vs Found/1.
```

</details>

<details>
<summary>Claude Code · splits · command, result and text</summary>

![Claude Code. At byte 57 state alone yields 20 minutes. Retaining unread bytes yields 120 minutes. Both perform one read.](runs/splits-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 5 -Full
[chapters/05-RoomTools] dotnet run -c Release --no-build -- splits
Whole: 61 bytes | Cedar, caf\u00e9!, 120 min | 8 seats
Split inside      state only           state + unread bytes   (status/reads)
UTF-8    @37      Invalid/0            Found/1 120 min
escape   @42      Invalid/0            Found/1 120 min
number   @57      Found/1 20 min       Found/1 120 min
Offsets 0..61 all match whole. Bytewise: Invalid/0 vs Found/1.
Exit 0
05/splits PASS number @57 Found/1 20 min Found/1 120 min
```

</details>

<details>
<summary>ChatGPT Codex · splits · command, result and text</summary>

![ChatGPT Codex. At byte 57 state alone yields 20 minutes. Retaining unread bytes yields 120 minutes. Both perform one read.](runs/splits-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 5 -Full
[chapters/05-RoomTools] dotnet run -c Release --no-build -- splits
Whole: 61 bytes | Cedar, caf\u00e9!, 120 min | 8 seats
Split inside      state only           state + unread bytes   (status/reads)
UTF-8    @37      Invalid/0            Found/1 120 min
escape   @42      Invalid/0            Found/1 120 min
number   @57      Found/1 20 min       Found/1 120 min
Offsets 0..61 all match whole. Bytewise: Invalid/0 vs Found/1.
Exit 0
05/splits PASS number @57 Found/1 20 min Found/1 120 min
```

</details>

## An invalid request that already reached the store

Here the transport provides the last fragment. A closing brace can precede a second value. Both readers eventually notice. Only the delayed call avoids a read. A duplicate name inside the root arrives before that closing brace, so both reject it in time. Whitespace is legal, and a syntactically valid request for Annex is still denied.

`dotnet run -c Release --no-build -- boundaries`

![An extra object yields Invalid with one read on early dispatch. Waiting for the frame gives Invalid with zero reads.](runs/boundaries.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Tail                on root close    on frame end   (status/reads)
empty               Found/1          Found/1
whitespace          Found/1          Found/1
second object       Invalid/1        Invalid/0
duplicate room      Invalid/0        Invalid/0
missing brace       Invalid/0        Invalid/0
bad UTF-8           Invalid/0        Invalid/0
outside scope       Denied/0         Denied/0
```

</details>

<details>
<summary>Claude Code · boundaries · command, result and text</summary>

![Claude Code. An extra object yields Invalid with one read on early dispatch. Waiting for the frame gives Invalid with zero reads.](runs/boundaries-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 5 -Full
[chapters/05-RoomTools] dotnet run -c Release --no-build -- boundaries
Tail                on root close    on frame end   (status/reads)
empty               Found/1          Found/1
whitespace          Found/1          Found/1
second object       Invalid/1        Invalid/0
duplicate room      Invalid/0        Invalid/0
missing brace       Invalid/0        Invalid/0
bad UTF-8           Invalid/0        Invalid/0
outside scope       Denied/0         Denied/0
Exit 0
05/boundaries PASS second object Invalid/1 Invalid/0
```

</details>

<details>
<summary>ChatGPT Codex · boundaries · command, result and text</summary>

![ChatGPT Codex. An extra object yields Invalid with one read on early dispatch. Waiting for the frame gives Invalid with zero reads.](runs/boundaries-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 5 -Full
[chapters/05-RoomTools] dotnet run -c Release --no-build -- boundaries
Tail                on root close    on frame end   (status/reads)
empty               Found/1          Found/1
whitespace          Found/1          Found/1
second object       Invalid/1        Invalid/0
duplicate room      Invalid/0        Invalid/0
missing brace       Invalid/0        Invalid/0
bad UTF-8           Invalid/0        Invalid/0
outside scope       Denied/0         Denied/0
Exit 0
05/boundaries PASS second object Invalid/1 Invalid/0
```

</details>

## How much input gets a chance to finish?

Each row compares the same bytes and delivery times. Relax only the binding limit. A final space is legal JSON and still consumes a byte. A cap of one excludes the required nested object. The deadline includes the last permitted instant. These values make boundaries visible. They are neither capacity targets nor a measurement of a socket timeout.

`dotnet run -c Release --no-build -- limits`

![Exact limits allow one read. One extra byte, excessive depth and one extra simulated millisecond each prevent a read.](runs/limits.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Fixture: 61 bytes, depth 2, final fragment at synthetic t=10 ms
Case                 relaxed          bounded   (status/reads)
exact limits         Found/1          Found/1
one extra byte       Found/1          Size/0
depth cap 1          Found/1          Invalid/0
one ms late          Found/1          Late/0
```

</details>

<details>
<summary>Claude Code · limits · command, result and text</summary>

![Claude Code. Exact limits allow one read. One extra byte, excessive depth and one extra simulated millisecond each prevent a read.](runs/limits-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 5 -Full
[chapters/05-RoomTools] dotnet run -c Release --no-build -- limits
Fixture: 61 bytes, depth 2, final fragment at synthetic t=10 ms
Case                 relaxed          bounded   (status/reads)
exact limits         Found/1          Found/1
one extra byte       Found/1          Size/0
depth cap 1          Found/1          Invalid/0
one ms late          Found/1          Late/0
Exit 0
05/limits PASS one ms late Found/1 Late/0
```

</details>

<details>
<summary>ChatGPT Codex · limits · command, result and text</summary>

![ChatGPT Codex. Exact limits allow one read. One extra byte, excessive depth and one extra simulated millisecond each prevent a read.](runs/limits-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 5 -Full
[chapters/05-RoomTools] dotnet run -c Release --no-build -- limits
Fixture: 61 bytes, depth 2, final fragment at synthetic t=10 ms
Case                 relaxed          bounded   (status/reads)
exact limits         Found/1          Found/1
one extra byte       Found/1          Size/0
depth cap 1          Found/1          Invalid/0
one ms late          Found/1          Late/0
Exit 0
05/limits PASS one ms late Found/1 Late/0
```

</details>

## What survived publishing?

The regular executable launches the self-contained trimmed one prepared by Verify.ps1. The child verifies the reflection default is off. Both run the missing-type control and deserialize Cedar with the generated contract. The parent compares every output line and checks the child exit. The explicit missing registration fails even in the normal process. This experiment tests trimming. Native AOT needs its own publish and run.

`dotnet run -c Release --no-build -- publish`

![A context with just Reply lacks Lookup. With complete metadata, the regular and trimmed processes agree on all eleven other cases and the metadata check.](runs/publish.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Reply only | Lookup missing | cannot bind
With Lookup | Cedar | floor 2
Regular reflection default | True
Trimmed reflection default | False (asserted in child)
11 cases + metadata match | all cuts, late tails and limits included
```

</details>

<details>
<summary>Claude Code · publish · command, result and text</summary>

![Claude Code. A context with just Reply lacks Lookup. With complete metadata, the regular and trimmed processes agree on all eleven other cases and the metadata check.](runs/publish-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 5 -Full
[chapters/05-RoomTools] dotnet run -c Release --no-build -- publish
Reply only | Lookup missing | cannot bind
With Lookup | Cedar | floor 2
Regular reflection default | True
Trimmed reflection default | False (asserted in child)
11 cases + metadata match | all cuts, late tails and limits included
Exit 0
05/publish PASS 11 cases + metadata match | all cuts, late tails and limits included
```

</details>

<details>
<summary>ChatGPT Codex · publish · command, result and text</summary>

![ChatGPT Codex. A context with just Reply lacks Lookup. With complete metadata, the regular and trimmed processes agree on all eleven other cases and the metadata check.](runs/publish-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 5 -Full
[chapters/05-RoomTools] dotnet run -c Release --no-build -- publish
Reply only | Lookup missing | cannot bind
With Lookup | Cedar | floor 2
Regular reflection default | True
Trimmed reflection default | False (asserted in child)
11 cases + metadata match | all cuts, late tails and limits included
Exit 0
05/publish PASS 11 cases + metadata match | all cuts, late tails and limits included
```

</details>

## Thirty minutes or thirty seconds?

Cedar is busy from second 900 to 1200, excluding 1200. A client still on v1 means 30 minutes. Always choosing the latest implementation silently shortens the request. A distinct v2 name preserves seconds for its own callers. Unknown v3 never reads through the named route. Retaining old adapters costs tests and maintenance. Retire one only when its callers have migrated.

`dotnet run -c Release --no-build -- versions`

![Applying seconds to a v1 request says free. Honoring the named minute contract returns busy for the same JSON.](runs/versions.png)

<details>
<summary>Direct execution and transcript</summary>

```text
{"start":0,"duration":30} | intervals in seconds
check_cedar_v1 | latest [0,30) free reads 1 | named [0,1800) busy reads 1
check_cedar_v2 | latest [0,30) free reads 1 | named [0,30) free reads 1
check_cedar_v3 | latest [0,30) free reads 1 | named reject reads 0
```

</details>

<details>
<summary>Claude Code · versions · command, result and text</summary>

![Claude Code. Applying seconds to a v1 request says free. Honoring the named minute contract returns busy for the same JSON.](runs/versions-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 5 -Full
[chapters/05-RoomTools] dotnet run -c Release --no-build -- versions
{"start":0,"duration":30} | intervals in seconds
check_cedar_v1 | latest [0,30) free reads 1 | named [0,1800) busy reads 1
check_cedar_v2 | latest [0,30) free reads 1 | named [0,30) free reads 1
check_cedar_v3 | latest [0,30) free reads 1 | named reject reads 0
Exit 0
05/versions PASS check_cedar_v1 | latest [0,30) free reads 1 | named [0,1800) busy reads 1
```

</details>

<details>
<summary>ChatGPT Codex · versions · command, result and text</summary>

![ChatGPT Codex. Applying seconds to a v1 request says free. Honoring the named minute contract returns busy for the same JSON.](runs/versions-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 5 -Full
[chapters/05-RoomTools] dotnet run -c Release --no-build -- versions
{"start":0,"duration":30} | intervals in seconds
check_cedar_v1 | latest [0,30) free reads 1 | named [0,1800) busy reads 1
check_cedar_v2 | latest [0,30) free reads 1 | named [0,30) free reads 1
check_cedar_v3 | latest [0,30) free reads 1 | named reject reads 0
Exit 0
05/versions PASS check_cedar_v1 | latest [0,30) free reads 1 | named [0,1800) busy reads 1
```

</details>

## A very long meeting becomes 44 seconds

The unchecked comparison intentionally omits an early bound on duration. Multiplication wraps before the end check. Both versions are tested against wider arithmetic, including the exact interval sent to the calendar and the overlap answer. All six failures come from the same crafted minute value at different starts. The seconds sample has no discrepancy. The counts describe a finite test set, not traffic rates.

`dotnet run -c Release --no-build -- edges`

![The unchecked minute path produces six incorrect reads in 116 cases. Checked conversion matches the independent calculation. Both match on 111 seconds cases.](runs/edges.png)

<details>
<summary>Direct execution and transcript</summary>

```text
start s/duration | v1 minutes, v2 seconds
0/60 min | unchecked [0,3600) busy reads 1 | checked [0,3600) busy reads 1
0/71582789 min | unchecked [0,44) free reads 1 | checked reject reads 0
v1 116 pairs | unchecked 22 reads 6 errors | checked 16 reads 0 errors
v2 111 pairs | unchecked 29 reads 0 errors | checked 29 reads 0 errors
```

</details>

<details>
<summary>Claude Code · edges · command, result and text</summary>

![Claude Code. The unchecked minute path produces six incorrect reads in 116 cases. Checked conversion matches the independent calculation. Both match on 111 seconds cases.](runs/edges-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 5 -Full
[chapters/05-RoomTools] dotnet run -c Release --no-build -- edges
start s/duration | v1 minutes, v2 seconds
0/60 min | unchecked [0,3600) busy reads 1 | checked [0,3600) busy reads 1
0/71582789 min | unchecked [0,44) free reads 1 | checked reject reads 0
v1 116 pairs | unchecked 22 reads 6 errors | checked 16 reads 0 errors
v2 111 pairs | unchecked 29 reads 0 errors | checked 29 reads 0 errors
Exit 0
05/edges PASS v1 116 pairs | unchecked 22 reads 6 errors | checked 16 reads 0 errors
```

</details>

<details>
<summary>ChatGPT Codex · edges · command, result and text</summary>

![ChatGPT Codex. The unchecked minute path produces six incorrect reads in 116 cases. Checked conversion matches the independent calculation. Both match on 111 seconds cases.](runs/edges-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 5 -Full
[chapters/05-RoomTools] dotnet run -c Release --no-build -- edges
start s/duration | v1 minutes, v2 seconds
0/60 min | unchecked [0,3600) busy reads 1 | checked [0,3600) busy reads 1
0/71582789 min | unchecked [0,44) free reads 1 | checked reject reads 0
v1 116 pairs | unchecked 22 reads 6 errors | checked 16 reads 0 errors
v2 111 pairs | unchecked 29 reads 0 errors | checked 29 reads 0 errors
Exit 0
05/edges PASS v1 116 pairs | unchecked 22 reads 6 errors | checked 16 reads 0 errors
```

</details>
