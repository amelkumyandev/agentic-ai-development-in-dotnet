# Chapter 7. The same name can describe a different tool

A directory still advertises `inventory`. Its server name and version match the last run. The schema now calls for an integer room number. Which implementation learns about this change before sending Cedar?

[Chapter 7 project](README.md) · [Worked solution](Solution.md) · [Scoring rules](../../Contest.md)

## Claude Code vs. ChatGPT Codex · Round 07

Draw a row for each discovery and mark whether either host would release the room name. Count attempted calls, even when the tool would return an error.

**Play before looking.** A host pins name, schema and purpose. Four independent discoveries have the same name. The first matches, the next changes purpose, the third changes schema, the last changes both. Does the second dispatch under pinning (A yes, B no)? How many calls does pinning avoid over name alone?

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| B 3 | B 3 | B 3 |

Only the unchanged contract dispatches. Changing two fields in the fourth discovery still prevents just one call.

Claude Code has 8 of 8 points. ChatGPT Codex has 8 of 8 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>

## Reproduce the C# comparison

Use PowerShell 7.3 or later at the repository root. The first command prepares the Release build and runs the starter. The second runs the comparisons locally. The last two preview the separate subscription requests. Review [the setup and limits](../../AgentRuns.md) before adding `-Live` to either preview.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 7
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 7 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 7 -Full
```

The [tested project](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/d5d04c0f9747ceef63d06aef2acead2dfcf3d993/chapters/07-DirectoryBridge) ran on Windows x64 with SDK 11.0.101, net11.0, .NET 11.0.1 and C# 15. Run individual commands in this project folder. Start a new process to reset the fixture.

See [setup, code and reset instructions](README.md). Each run creates new local state. Each case checks the decisions and effects it claims. Check the first mismatching decision, call or read, even when the final answers agree.

### What the two clients ran

[Model identifiers and limits](../../AgentRuns.md#what-the-model-labels-establish) · [All comparisons](../../Comparisons.md)

Claude Code ‒ Opus 5.6 (client 2.1.335) and ChatGPT Codex ‒ GPT-6.3 Astra (client 0.180.0-alpha.5.1) each ran the same chapter command. We explicitly selected `high` effort in both clients. The shared label cannot establish equal reasoning budgets. The application uses local test data. A successful run earns no prediction points.

The Windows viewer shows recorded command events. Paired views select one result per case. The direct and client captures below include the full case output. A pass means the program reproduced the expected behavior, including deliberate failures. If a result differs, compare the command and exit status first, then find the first output line that diverges.

![Both clients ran the boundary, transport, contract, timeout and exercise cases.](runs/paired.png)

*Both clients · first group* · [Read both client results as text](runs/paired.txt)

![Both clients ran the identity, consent, reconnect, ranking and prediction cases.](runs/paired-advanced.png)

*Both clients · advanced cases* · [Read both client results as text](runs/paired-advanced.txt)

## When the old name still works

Both policies inspect two tools on the same read-only child. The name must occur exactly once. The stricter host also requires the reviewed description and a structurally equal JSON schema. A rename excludes both. Name lookup suffices to locate an entry in a fixed catalog. It cannot detect a broader description. An exact description can reject harmless editing, and identical metadata cannot prove unchanged behavior.

`dotnet run -c Release --no-build`

![A purpose change returns Cedar by name. An integer parameter returns an error. Pinning stops both calls.](runs/default.png)

*Direct run · default · exit 0* · [Command and result](runs/default.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Contract   listed  name only   pinned     (calls/outcome)
normal     2       1/Cedar     1/Cedar
purpose    2       1/Cedar     0/Stop
schema     2       1/Error     0/Stop
rename     2       0/Stop      0/Stop
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · default · command, result and text</summary>

![Claude Code ‒ Opus 5.6. A purpose change returns Cedar by name. An integer parameter returns an error. Pinning stops both calls.](runs/default-claude.png)

*Claude Code ‒ Opus 5.6 · default · exit 0* · [Command and result](runs/default-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build
Contract   listed  name only   pinned     (calls/outcome)
normal     2       1/Cedar     1/Cedar
purpose    2       1/Cedar     0/Stop
schema     2       1/Error     0/Stop
rename     2       0/Stop      0/Stop
Exit 0
07/default PASS purpose 1/Cedar vs 0/Stop | schema 1/Error vs 0/Stop
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · default · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. A purpose change returns Cedar by name. An integer parameter returns an error. Pinning stops both calls.](runs/default-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · default · exit 0* · [Command and result](runs/default-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build
Contract   listed  name only   pinned     (calls/outcome)
normal     2       1/Cedar     1/Cedar
purpose    2       1/Cedar     0/Stop
schema     2       1/Error     0/Stop
rename     2       0/Stop      0/Stop
Exit 0
07/default PASS purpose 1/Cedar vs 0/Stop | schema 1/Error vs 0/Stop
```

</details>

## The cost of asking a second process

The expected record is fixed. A direct function is enough when one program owns the data. The separate process makes discovery and independent rejection possible, with startup, message handling and shutdown on every route here. A zero tool count leaves those costs in place. These counts describe work, not elapsed time.

`dotnet run -c Release --no-build -- boundary`

![Direct C# and the normal child return Cedar. The changed child still starts and lists two tools before the host stops.](runs/boundary.png)

*Direct run · boundary · exit 0* · [Command and result](runs/boundary.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Route     children  listed  tool calls  reply
direct    0         0       0           Cedar
normal    1         2       1           Cedar
purpose   1         2       0           Stop
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · boundary · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Direct C# and the normal child return Cedar. The changed child still starts and lists two tools before the host stops.](runs/boundary-claude.png)

*Claude Code ‒ Opus 5.6 · boundary · exit 0* · [Command and result](runs/boundary-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- boundary
Route     children  listed  tool calls  reply
direct    0         0       0           Cedar
normal    1         2       1           Cedar
purpose   1         2       0           Stop
Exit 0
07/boundary PASS direct calls 0 | child 1 | changed 0 / Stop
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · boundary · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Direct C# and the normal child return Cedar. The changed child still starts and lists two tools before the host stops.](runs/boundary-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · boundary · exit 0* · [Command and result](runs/boundary-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- boundary
Route     children  listed  tool calls  reply
direct    0         0       0           Cedar
normal    1         2       1           Cedar
purpose   1         2       0           Stop
Exit 0
07/boundary PASS direct calls 0 | child 1 | changed 0 / Stop
```

</details>

## Where a request can stop

The SDK sends the same inventory call over two transports. The standard streams connect to a real child. A local HttpMessageHandler receives the HTTP messages and can deny the same request before its read. The exception is checked for status 403. The test has no network, authentication or latency measurement. The child suits a locally owned helper. HTTP becomes relevant when the endpoint has an independent owner.

`dotnet run -c Release --no-build -- transport`

![The child and the simulated HTTP service return Cedar. The forbidden request reaches the handler and reads nothing.](runs/transport.png)

*Direct run · transport · exit 0* · [Command and result](runs/transport.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
inventory(Cedar)             calls   result
stdio child                    1     Cedar
HTTP allow                     1     Cedar  reads 1
HTTP deny                      1     403  reads 0
HTTP endpoint simulated. No sockets.
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · transport · command, result and text</summary>

![Claude Code ‒ Opus 5.6. The child and the simulated HTTP service return Cedar. The forbidden request reaches the handler and reads nothing.](runs/transport-claude.png)

*Claude Code ‒ Opus 5.6 · transport · exit 0* · [Command and result](runs/transport-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- transport
inventory(Cedar)             calls   result
stdio child                    1     Cedar
HTTP allow                     1     Cedar  reads 1
HTTP deny                      1     403  reads 0
HTTP endpoint simulated. No sockets.
Exit 0
07/transport PASS stdio Cedar | HTTP Cedar | denied 403 reads 0
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · transport · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. The child and the simulated HTTP service return Cedar. The forbidden request reaches the handler and reads nothing.](runs/transport-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · transport · exit 0* · [Command and result](runs/transport-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- transport
inventory(Cedar)             calls   result
stdio child                    1     Cedar
HTTP allow                     1     Cedar  reads 1
HTTP deny                      1     403  reads 0
HTTP endpoint simulated. No sockets.
Exit 0
07/transport PASS stdio Cedar | HTTP Cedar | denied 403 reads 0
```

</details>

## Who owns the first line?

A strict teaching reader parses the first output line as JSON. Writing the diagnostic there moves the reply to line two. Writing it to the error stream leaves the first line intact. The logs column counts the separate stream only. The mixed route is fine for a human-only display. The exercise makes no claim about SDK recovery from malformed frames.

`dotnet run -c Release --no-build -- streams`

![Both quiet routes recover id 7. A mixed diagnostic invalidates the first line. The split route retains one diagnostic.](runs/streams.png)

*Direct run · streams · exit 0* · [Command and result](runs/streams.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
First output line    mixed/logs    split/logs
quiet                id=7/0        id=7/0
log before reply     Invalid/0     id=7/1
Logs count diagnostics on the error stream only.
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · streams · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Both quiet routes recover id 7. A mixed diagnostic invalidates the first line. The split route retains one diagnostic.](runs/streams-claude.png)

*Claude Code ‒ Opus 5.6 · streams · exit 0* · [Command and result](runs/streams-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- streams
First output line    mixed/logs    split/logs
quiet                id=7/0        id=7/0
log before reply     Invalid/0     id=7/1
Logs count diagnostics on the error stream only.
Exit 0
07/streams PASS log before reply Invalid/0 vs id=7/1
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · streams · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Both quiet routes recover id 7. A mixed diagnostic invalidates the first line. The split route retains one diagnostic.](runs/streams-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · streams · exit 0* · [Command and result](runs/streams-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- streams
First output line    mixed/logs    split/logs
quiet                id=7/0        id=7/0
log before reply     Invalid/0     id=7/1
Logs count diagnostics on the error stream only.
Exit 0
07/streams PASS log before reply Invalid/0 vs id=7/1
```

</details>

## Two places to refuse a room

Both variants keep the child check. Only the second checks room scope before transmission. The extra predicate limits disclosure of the room name but duplicates a rule the child must still enforce for other callers. A single service decision can be sufficient when sending the name is permitted.

`dotnet run -c Release --no-build -- permit`

![The child alone rejects Birch after a call. The host guard stops before dispatch. Both admit Cedar.](runs/permit.png)

*Direct run · permit · exit 0* · [Command and result](runs/permit.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Room    child only   host + child   (calls/outcome)
Cedar   1/Cedar      1/Cedar
Birch   1/Error      0/Stop
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · permit · command, result and text</summary>

![Claude Code ‒ Opus 5.6. The child alone rejects Birch after a call. The host guard stops before dispatch. Both admit Cedar.](runs/permit-claude.png)

*Claude Code ‒ Opus 5.6 · permit · exit 0* · [Command and result](runs/permit-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- permit
Room    child only   host + child   (calls/outcome)
Cedar   1/Cedar      1/Cedar
Birch   1/Error      0/Stop
Exit 0
07/permit PASS Birch 1/Error vs 0/Stop
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · permit · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. The child alone rejects Birch after a call. The host guard stops before dispatch. Both admit Cedar.](runs/permit-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · permit · exit 0* · [Command and result](runs/permit-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- permit
Room    child only   host + child   (calls/outcome)
Cedar   1/Cedar      1/Cedar
Birch   1/Error      0/Stop
Exit 0
07/permit PASS Birch 1/Error vs 0/Stop
```

</details>

## A call can succeed with the wrong evidence

Both validators see one identical result per row. The strict path checks room, day and a nonblank equipment field. One success and three independent faults separate representation from relevance. These checks cannot verify a plausible false equipment list. Free text remains suitable for a labeled unverified quotation.

`dotnet run -c Release --no-build -- result`

![One reply per child. Text alone accepts the wrong room, stale date and missing inventory. Checking the fields rejects all three.](runs/result.png)

*Direct run · result · exit 0* · [Command and result](runs/result.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Reply    calls  text only   room/date/boards
normal   1      Accept      Accept
other    1      Accept      Reject
stale    1      Accept      Reject
empty    1      Accept      Reject
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · result · command, result and text</summary>

![Claude Code ‒ Opus 5.6. One reply per child. Text alone accepts the wrong room, stale date and missing inventory. Checking the fields rejects all three.](runs/result-claude.png)

*Claude Code ‒ Opus 5.6 · result · exit 0* · [Command and result](runs/result-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- result
Reply    calls  text only   room/date/boards
normal   1      Accept      Accept
other    1      Accept      Reject
stale    1      Accept      Reject
empty    1      Accept      Reject
Exit 0
07/result PASS stale calls 1 | Accept vs Reject
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · result · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. One reply per child. Text alone accepts the wrong room, stale date and missing inventory. Checking the fields rejects all three.](runs/result-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · result · exit 0* · [Command and result](runs/result-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- result
Reply    calls  text only   room/date/boards
normal   1      Accept      Accept
other    1      Accept      Reject
stale    1      Accept      Reject
empty    1      Accept      Reject
Exit 0
07/result PASS stale calls 1 | Accept vs Reject
```

</details>

## Who stopped at the deadline?

A fresh child pauses before the read. We signal the deadline after entry. With propagation the probe waits for the child to finish before releasing the gate. Without propagation it releases the gate and checks the late result. The probe counts reads separately from client replies. Both controls complete once. Propagation needs cooperation and cannot undo work already done.

`dotnet run -c Release --no-build -- timeout`

![Both callers see Late. Canceling only the wait allows a read after release. Propagating cancellation prevents it in this schedule.](runs/timeout.png)

*Direct run · timeout · exit 0* · [Command and result](runs/timeout.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Deadline        wait only       pass token   reply/reads
none            Cedar/1         Cedar/1
while paused    Late/1          Late/0
One child per trial. Read counts come from the child.
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · timeout · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Both callers see Late. Canceling only the wait allows a read after release. Propagating cancellation prevents it in this schedule.](runs/timeout-claude.png)

*Claude Code ‒ Opus 5.6 · timeout · exit 0* · [Command and result](runs/timeout-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- timeout
Deadline        wait only       pass token   reply/reads
none            Cedar/1         Cedar/1
while paused    Late/1          Late/0
One child per trial. Read counts come from the child.
Exit 0
07/timeout PASS paused Late/1 vs Late/0 (reply/reads)
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · timeout · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Both callers see Late. Canceling only the wait allows a read after release. Propagating cancellation prevents it in this schedule.](runs/timeout-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · timeout · exit 0* · [Command and result](runs/timeout-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- timeout
Deadline        wait only       pass token   reply/reads
none            Cedar/1         Cedar/1
while paused    Late/1          Late/0
One child per trial. Read counts come from the child.
Exit 0
07/timeout PASS paused Late/1 vs Late/0 (reply/reads)
```

</details>

## Change only the room parameter

[Work the exercise](Solution.md) before opening the trace. The public name, description and client argument stay fixed across three fresh children. Repeating the first contract at the end checks recovery. A successful list exposes an incompatible tool just as readily as a compatible one.

`dotnet run -c Release --no-build -- exercise`

![The integer child lists two tools, returns an error to name-only dispatch and gets no pinned call. Restoring string repairs both.](runs/exercise.png)

*Direct run · exercise · exit 0* · [Command and result](runs/exercise.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Contract   listed  name only   pinned     (calls/outcome)
normal     2       1/Cedar     1/Cedar
schema     2       1/Error     0/Stop
normal     2       1/Cedar     1/Cedar
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · exercise · command, result and text</summary>

![Claude Code ‒ Opus 5.6. The integer child lists two tools, returns an error to name-only dispatch and gets no pinned call. Restoring string repairs both.](runs/exercise-claude.png)

*Claude Code ‒ Opus 5.6 · exercise · exit 0* · [Command and result](runs/exercise-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- exercise
Contract   listed  name only   pinned     (calls/outcome)
normal     2       1/Cedar     1/Cedar
schema     2       1/Error     0/Stop
normal     2       1/Cedar     1/Cedar
Exit 0
07/exercise PASS integer 1/Error vs 0/Stop | restored 1/Cedar
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · exercise · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. The integer child lists two tools, returns an error to name-only dispatch and gets no pinned call. Restoring string repairs both.](runs/exercise-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · exercise · exit 0* · [Command and result](runs/exercise-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- exercise
Contract   listed  name only   pinned     (calls/outcome)
normal     2       1/Cedar     1/Cedar
schema     2       1/Error     0/Stop
normal     2       1/Cedar     1/Cedar
Exit 0
07/exercise PASS integer 1/Error vs 0/Stop | restored 1/Cedar
```

</details>

## Round 07. Count rejected calls

Score the frozen question separately. The combined change in row four violates two conditions on one operation. Charging for failed fields would double-count it. Each row uses a separate child. The prediction receives one point only for the correct answer and the correct count.

`dotnet run -c Release --no-build -- round`

![Four names match, one complete contract matches and three calls are avoided.](runs/round.png)

*Direct run · round · exit 0* · [Command and result](runs/round.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Contract   listed  name only   pinned     (calls/outcome)
normal     2       1/Cedar     1/Cedar
purpose    2       1/Cedar     0/Stop
schema     2       1/Error     0/Stop
both       2       1/Error     0/Stop
Name 4 | pinned 1 | avoided 3
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · round · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Four names match, one complete contract matches and three calls are avoided.](runs/round-claude.png)

*Claude Code ‒ Opus 5.6 · round · exit 0* · [Command and result](runs/round-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- round
Contract   listed  name only   pinned     (calls/outcome)
normal     2       1/Cedar     1/Cedar
purpose    2       1/Cedar     0/Stop
schema     2       1/Error     0/Stop
both       2       1/Error     0/Stop
Name 4 | pinned 1 | avoided 3
Exit 0
07/round PASS Name 4 | pinned 1 | avoided 3
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · round · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Four names match, one complete contract matches and three calls are avoided.](runs/round-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · round · exit 0* · [Command and result](runs/round-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- round
Contract   listed  name only   pinned     (calls/outcome)
normal     2       1/Cedar     1/Cedar
purpose    2       1/Cedar     0/Stop
schema     2       1/Error     0/Stop
both       2       1/Error     0/Stop
Name 4 | pinned 1 | avoided 3
Exit 0
07/round PASS Name 4 | pinned 1 | avoided 3
```

</details>

## Which service should receive the grant?

[Delegation.cs](Delegation.cs) models the target, actor and permission with synthetic values. The last three numbers count grant requests, directory calls and reads. A local status needs no exchange. A wrong incoming target stops at the bridge. For a directory read a grant meant for the bridge fails downstream. An exchange adds one request. This model has no actual tokens or network calls.

`dotnet run -c Release --no-build -- audience`

![Forwarding the inbound grant causes one refusal. A directory grant produces one read.](runs/audience.png)

*Direct run · audience · exit 0* · [Command and result](runs/audience.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Cedar    Result/grant requests/directory calls/reads
Case             forward            exchange
local            Status/0/0/0       Status/0/0/0
wrong input      Wrong/0/0/0        Wrong/0/0/0
directory        Wrong/0/1/0        Board/1/1/1
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · audience · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Forwarding the inbound grant causes one refusal. A directory grant produces one read.](runs/audience-claude.png)

*Claude Code ‒ Opus 5.6 · audience · exit 0* · [Command and result](runs/audience-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- audience
Cedar    Result/grant requests/directory calls/reads
Case             forward            exchange
local            Status/0/0/0       Status/0/0/0
wrong input      Wrong/0/0/0        Wrong/0/0/0
directory        Wrong/0/1/0        Board/1/1/1
Exit 0
07/audience PASS directory Wrong/0/1/0 Board/1/1/1
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · audience · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Forwarding the inbound grant causes one refusal. A directory grant produces one read.](runs/audience-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · audience · exit 0* · [Command and result](runs/audience-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- audience
Cedar    Result/grant requests/directory calls/reads
Case             forward            exchange
local            Status/0/0/0       Status/0/0/0
wrong input      Wrong/0/0/0        Wrong/0/0/0
directory        Wrong/0/1/0        Board/1/1/1
Exit 0
07/audience PASS directory Wrong/0/1/0 Board/1/1/1
```

</details>

## The service can read more than the caller

The app has its own right. The user may ask the bridge but only A may read Cedar. Both methods succeed for A. An app-only service can be appropriate for a separately authorized service task. Here the task requires the user’s authority. The control also refuses a caller without host permission before any grant request.

`dotnet run -c Release --no-build -- identity`

![The application reads for B. Delegation reaches the directory but refuses B before a read.](runs/identity.png)

*Direct run · identity · exit 0* · [Command and result](runs/identity.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Cedar    Result/grant requests/directory calls/reads
Case             app alone          delegated
host refused     Denied/0/0/0       Denied/0/0/0
user A           Board/1/1/1        Board/1/1/1
user B           Board/1/1/1        Denied/1/1/0
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · identity · command, result and text</summary>

![Claude Code ‒ Opus 5.6. The application reads for B. Delegation reaches the directory but refuses B before a read.](runs/identity-claude.png)

*Claude Code ‒ Opus 5.6 · identity · exit 0* · [Command and result](runs/identity-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- identity
Cedar    Result/grant requests/directory calls/reads
Case             app alone          delegated
host refused     Denied/0/0/0       Denied/0/0/0
user A           Board/1/1/1        Board/1/1/1
user B           Board/1/1/1        Denied/1/1/0
Exit 0
07/identity PASS user B Board/1/1/1 Denied/1/1/0
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · identity · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. The application reads for B. Delegation reaches the directory but refuses B before a read.](runs/identity-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · identity · exit 0* · [Command and result](runs/identity-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- identity
Cedar    Result/grant requests/directory calls/reads
Case             app alone          delegated
host refused     Denied/0/0/0       Denied/0/0/0
user A           Board/1/1/1        Board/1/1/1
user B           Board/1/1/1        Denied/1/1/0
Exit 0
07/identity PASS user B Board/1/1/1 Denied/1/1/0
```

</details>

## Which permission did this read need?

The user, operation and consent state stay fixed within each row. The wider request works when both rights were granted but asks for an unused edit right. Narrowing the request removes that dependency. B still lacks access to Cedar. An operation that genuinely edits data needs its own policy.

`dotnet run -c Release --no-build -- scope`

![A with read consent alone gets Consent for read plus edit and Board for read only.](runs/scope.png)

*Direct run · scope · exit 0* · [Command and result](runs/scope.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Cedar    Result/grant requests/directory calls/reads
Case             read + edit        read only
A both           Board/1/1/1        Board/1/1/1
A read only      Consent/1/0/0      Board/1/1/1
B both           Denied/1/1/0       Denied/1/1/0
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · scope · command, result and text</summary>

![Claude Code ‒ Opus 5.6. A with read consent alone gets Consent for read plus edit and Board for read only.](runs/scope-claude.png)

*Claude Code ‒ Opus 5.6 · scope · exit 0* · [Command and result](runs/scope-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- scope
Cedar    Result/grant requests/directory calls/reads
Case             read + edit        read only
A both           Board/1/1/1        Board/1/1/1
A read only      Consent/1/0/0      Board/1/1/1
B both           Denied/1/1/0       Denied/1/1/0
Exit 0
07/scope PASS A read only Consent/1/0/0 Board/1/1/1
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · scope · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. A with read consent alone gets Consent for read plus edit and Board for read only.](runs/scope-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · scope · exit 0* · [Command and result](runs/scope-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- scope
Cedar    Result/grant requests/directory calls/reads
Case             read + edit        read only
A both           Board/1/1/1        Board/1/1/1
A read only      Consent/1/0/0      Board/1/1/1
B both           Denied/1/1/0       Denied/1/1/0
Exit 0
07/scope PASS A read only Consent/1/0/0 Board/1/1/1
```

</details>

## Does a second silent request help?

The missing consent input cannot change during the run. Retrying cannot supply a user decision. The granted control succeeds in one attempt either way. This stop is for a consent requirement. A transient delivery failure would be a different experiment.

`dotnet run -c Release --no-build -- consent`

![With consent missing, retry requests twice while stopping requests once. Both make zero directory calls.](runs/consent.png)

*Direct run · consent · exit 0* · [Command and result](runs/consent.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Cedar    Result/grant requests/directory calls/reads
Case             retry once         stop
granted          Board/1/1/1        Board/1/1/1
missing          Consent/2/0/0      Consent/1/0/0
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · consent · command, result and text</summary>

![Claude Code ‒ Opus 5.6. With consent missing, retry requests twice while stopping requests once. Both make zero directory calls.](runs/consent-claude.png)

*Claude Code ‒ Opus 5.6 · consent · exit 0* · [Command and result](runs/consent-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- consent
Cedar    Result/grant requests/directory calls/reads
Case             retry once         stop
granted          Board/1/1/1        Board/1/1/1
missing          Consent/2/0/0      Consent/1/0/0
Exit 0
07/consent PASS missing Consent/2/0/0 Consent/1/0/0
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · consent · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. With consent missing, retry requests twice while stopping requests once. Both make zero directory calls.](runs/consent-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · consent · exit 0* · [Command and result](runs/consent-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- consent
Cedar    Result/grant requests/directory calls/reads
Case             retry once         stop
granted          Board/1/1/1        Board/1/1/1
missing          Consent/2/0/0      Consent/1/0/0
Exit 0
07/consent PASS missing Consent/2/0/0 Consent/1/0/0
```

</details>

## The same program after reconnecting

The first client is disposed before the next discovery. The comparison remembers one Boolean from a normal connection and reuses it against a new child. A second path lists that child’s tools and checks the contract again. It pays for another inspection even on the unchanged control. A match at discovery cannot guarantee future behavior.

`dotnet run -c Release --no-build -- restart`

![A remembered approval still sends after a purpose or schema change. Rediscovery rejects both.](runs/restart.png)

*Direct run · restart · exit 0* · [Command and result](runs/restart.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
New child   remembered   rediscover   (calls/outcome)
normal      1/Cedar      1/Cedar
purpose     1/Cedar      0/Stop
schema      1/Error      0/Stop
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · restart · command, result and text</summary>

![Claude Code ‒ Opus 5.6. A remembered approval still sends after a purpose or schema change. Rediscovery rejects both.](runs/restart-claude.png)

*Claude Code ‒ Opus 5.6 · restart · exit 0* · [Command and result](runs/restart-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- restart
New child   remembered   rediscover   (calls/outcome)
normal      1/Cedar      1/Cedar
purpose     1/Cedar      0/Stop
schema      1/Error      0/Stop
Exit 0
07/restart PASS purpose 1/Cedar vs 0/Stop | schema 1/Error vs 0/Stop
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · restart · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. A remembered approval still sends after a purpose or schema change. Rediscovery rejects both.](runs/restart-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · restart · exit 0* · [Command and result](runs/restart-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- restart
New child   remembered   rediscover   (calls/outcome)
normal      1/Cedar      1/Cedar
purpose     1/Cedar      0/Stop
schema      1/Error      0/Stop
Exit 0
07/restart PASS purpose 1/Cedar vs 0/Stop | schema 1/Error vs 0/Stop
```

</details>

## Permission belongs to the caller

Only the next request is counted. The old value was computed for A. It is correct when A returns. When B arrives the directory still rejects B independently. A current local decision avoids sending this avoidable call. It requires an up-to-date rule and cannot replace service authorization.

`dotnet run -c Release --no-build -- caller`

![Reusing A’s check for B wastes a grant request and a directory call. Both routes deny and read nothing.](runs/caller.png)

*Direct run · caller · exit 0* · [Command and result](runs/caller.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Cedar    Result/grant requests/directory calls/reads
Case             reuse A check      check now
A then A         Board/1/1/1        Board/1/1/1
A then B         Denied/1/1/0       Denied/0/0/0
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · caller · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Reusing A’s check for B wastes a grant request and a directory call. Both routes deny and read nothing.](runs/caller-claude.png)

*Claude Code ‒ Opus 5.6 · caller · exit 0* · [Command and result](runs/caller-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- caller
Cedar    Result/grant requests/directory calls/reads
Case             reuse A check      check now
A then A         Board/1/1/1        Board/1/1/1
A then B         Denied/1/1/0       Denied/0/0/0
Exit 0
07/caller PASS A then B Denied/1/1/0 Denied/0/0/0
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · caller · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Reusing A’s check for B wastes a grant request and a directory call. Both routes deny and read nothing.](runs/caller-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · caller · exit 0* · [Command and result](runs/caller-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- caller
Cedar    Result/grant requests/directory calls/reads
Case             reuse A check      check now
A then A         Board/1/1/1        Board/1/1/1
A then B         Denied/1/1/0       Denied/0/0/0
Exit 0
07/caller PASS A then B Denied/1/1/0 Denied/0/0/0
```

</details>

## A forbidden winner can leave an empty list

The first and third columns isolate overlap scoring among permitted entries. The second and third isolate when eligibility is tested, using the same scores. The final check always excludes denied tools. The initial catalog contains 128 entries. Remove `all` and 127 remain, including `map`. A known route needs no comparison with the other 126. For `board inventory`, `all` and `board` both score two. The ordinal tie goes to `all`. Taking one and then removing the forbidden winner leaves an empty list. No step promotes `board`. For a single known operation the host can skip ranking.

`dotnet run -c Release --no-build -- rank`

![For board inventory, fixed order chooses map. Filtering after selection gives no candidate. Filtering before ranking returns board.](runs/rank.png)

*Direct run · rank · exit 0* · [Command and result](runs/rank.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Question          first allowed   rank then filter   filter then rank
floor route       map             map                map
board inventory   map             None               board
meeting note      map             note               note
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · rank · command, result and text</summary>

![Claude Code ‒ Opus 5.6. For board inventory, fixed order chooses map. Filtering after selection gives no candidate. Filtering before ranking returns board.](runs/rank-claude.png)

*Claude Code ‒ Opus 5.6 · rank · exit 0* · [Command and result](runs/rank-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- rank
Question          first allowed   rank then filter   filter then rank
floor route       map             map                map
board inventory   map             None               board
meeting note      map             note               note
Exit 0
07/rank PASS board inventory | map vs None vs board
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · rank · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. For board inventory, fixed order chooses map. Filtering after selection gives no candidate. Filtering before ranking returns board.](runs/rank-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · rank · exit 0* · [Command and result](runs/rank-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- rank
Question          first allowed   rank then filter   filter then rank
floor route       map             map                map
board inventory   map             None               board
meeting note      map             note               note
Exit 0
07/rank PASS board inventory | map vs None vs board
```

</details>

## A catalog edit changes the missed requests

Each of five questions has one labeled tool. Recall at `k` is the number of questions with that tool anywhere in the first `k` eligible results, divided by five. It measures the chance to choose the expected tool on these cases. No model selected a tool.

Keep two slots and compare the [miss lists](runs/recall.txt). For `whiteboard` every permitted entry scores zero. Ordinal order puts `aisle` and `board` first. Adding `ad` puts `ad` and `aisle` first, dropping recall from 5/5 to 4/5. Now keep the larger catalog and compare one slot with two. The second slot recovers `board inventory`, while `whiteboard` still misses.

`dotnet run -c Release --no-build -- recall`

![Two places include all five needed tools in the original catalog and four after adding a brochure.](runs/recall.png)

*Direct run · recall · exit 0* · [Command and result](runs/recall.txt)

<details>
<summary>Direct execution and transcript</summary>

```text
Tools  k   hits   misses   missed questions in order
128    1   4/5    1/5      whiteboard
128    2   5/5    0/5
129    1   3/5    2/5      board inventory, whiteboard
129    2   4/5    1/5      whiteboard
```

</details>

<details>
<summary>Claude Code ‒ Opus 5.6 · recall · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Two places include all five needed tools in the original catalog and four after adding a brochure.](runs/recall-claude.png)

*Claude Code ‒ Opus 5.6 · recall · exit 0* · [Command and result](runs/recall-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- recall
Tools  k   hits   misses   missed questions in order
128    1   4/5    1/5      whiteboard
128    2   5/5    0/5
129    1   3/5    2/5      board inventory, whiteboard
129    2   4/5    1/5      whiteboard
Exit 0
07/recall PASS 129 tools hits | k=1 3/5 | k=2 4/5
```

</details>

<details>
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · recall · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Two places include all five needed tools in the original catalog and four after adding a brochure.](runs/recall-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · recall · exit 0* · [Command and result](runs/recall-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 7 -Full
[chapters/07-DirectoryBridge] dotnet run -c Release --no-build -- recall
Tools  k   hits   misses   missed questions in order
128    1   4/5    1/5      whiteboard
128    2   5/5    0/5
129    1   3/5    2/5      board inventory, whiteboard
129    2   4/5    1/5      whiteboard
Exit 0
07/recall PASS 129 tools hits | k=1 3/5 | k=2 4/5
```

</details>

[Play Round 08](../08-ApprovalDesk/Comparison.md) · [Back to the project](README.md)
