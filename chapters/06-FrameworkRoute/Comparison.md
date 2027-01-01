# Chapter 6. Does a fresh agent session reset a tool?

Two runs ask the same question about the same note. Each run may read once. A new agent session has been created for the second question. Predict how many times its tool will open the note.

## Claude Code vs. ChatGPT Codex · Round 06

A fresh session gets one read on paper, but how many will the tool actually grant?

**Play before looking.** The client makes two tool attempts in each of three sessions. A tool allows at most three reads over its lifetime. Is session three served under a shared lifetime (A yes, B no)? How many more reads succeed if each session gets a fresh tool?

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code | ChatGPT Codex | Required answer |
| --- | --- | --- |
| B 3 | B 3 | B 3 |

The shared tool grants two reads and then one. Independent tools grant six, three more than the shared tool.

Each contestant has 7 of 7 points. Award yourself one point only for both the decision and the number. [Play the rounds](../../Contest.md) or check the [recorded answers](../../results/score.png).

</details>


## Reproduce the fourteen comparisons

From the repository root run `pwsh -NoProfile -File Verify.ps1 -Chapter 6` to build the project and run the starter. Then use the commands below in this folder. See [setup, code and reset instructions](README.md). Each run creates new local state. Each case checks the decisions and effects it claims. Check the first mismatching decision, call or read, even when the final answers agree.

The direct captures show the Windows run viewer on x64 with SDK 11.0.101, net11.0, C# 15, .NET 11.0.1 and Release binaries.

Both subscription clients ran the same Release programs. The paired Windows viewer reads their recorded tool events. The expandable captures give each client’s output and accessible text. The script inside the application made each decision. Execution earns no prediction points.

![Both clients ran the six board cases and the retry counter comparison.](runs/paired.png)

![Both clients ran the repeat, capacity, deadline, cache and repair comparisons.](runs/paired-advanced.png)

## What did a new session inherit?

The note explicitly names a digital board. Both branches start a new agent, client and conversation for each request. Only the delegate target differs. One object remembers its first note and has spent its one-read allowance. Its second call enters the tool but opens nothing. The fresh target can spend its own read. The counts are changes within each session. Keep a shared allowance if the policy really spans requests. Creating a new conversation cannot choose that policy for you.

`dotnet run -c Release --no-build`

![In session two the shared tool returns Limit with no read. A fresh target reads once and returns Digital. Both take two chat calls.](runs/default.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Tool target    session    answer   attempts   new reads   chats
shared         1          Digital  1          1           2
shared         2          Limit    1          0           2
fresh          1          Digital  1          1           2
fresh          2          Digital  1          1           2
```

</details>

<details>
<summary>Claude Code · default · command, result and text</summary>

![Claude Code. In session two the shared tool returns Limit with no read. A fresh target reads once and returns Digital. Both take two chat calls.](runs/default-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build
Tool target    session    answer   attempts   new reads   chats
shared         1          Digital  1          1           2
shared         2          Limit    1          0           2
fresh          1          Digital  1          1           2
fresh          2          Digital  1          1           2
Exit 0
06/default PASS Session 2 | shared Limit/0 | fresh Digital/1 | chats 2 each
```

</details>

<details>
<summary>ChatGPT Codex · default · command, result and text</summary>

![ChatGPT Codex. In session two the shared tool returns Limit with no read. A fresh target reads once and returns Digital. Both take two chat calls.](runs/default-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build
Tool target    session    answer   attempts   new reads   chats
shared         1          Digital  1          1           2
shared         2          Limit    1          0           2
fresh          1          Digital  1          1           2
fresh          2          Digital  1          1           2
Exit 0
06/default PASS Session 2 | shared Limit/0 | fresh Digital/1 | chats 2 each
```

</details>

## Two routes through the same board search

N denotes the note and I the inventory. The tools column records every attempt in order. With an explicit note, both stop after N. An unclear note leads to both records and Ask. The third case asks for inventory again with no remaining reads. The regular host stops immediately. The agent passes the denial back through the scripted client for a local final response. The fourth entry contributes no decision. There is no model traffic here. Direct C# is sufficient when the sequence is fixed.

`dotnet run -c Release --no-build -- direct`

![Both routes make three decisions and try NII, with two actual reads. Direct C# makes no client calls. The agent makes four.](runs/direct.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Case       route   answer   dec  tools reads chats   (N note, I inventory)
explicit   direct  Digital  2    N     1     0
explicit   agent   Digital  2    N     1     2
unclear    direct  Ask      3    NI    2     0
unclear    agent   Ask      3    NI    2     3
extra      direct  Limit    3    NII   2     0
extra      agent   Limit    3    NII   2     4
```

</details>

<details>
<summary>Claude Code · direct · command, result and text</summary>

![Claude Code. Both routes make three decisions and try NII, with two actual reads. Direct C# makes no client calls. The agent makes four.](runs/direct-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build -- direct
Case       route   answer   dec  tools reads chats   (N note, I inventory)
explicit   direct  Digital  2    N     1     0
explicit   agent   Digital  2    N     1     2
unclear    direct  Ask      3    NI    2     0
unclear    agent   Ask      3    NI    2     3
extra      direct  Limit    3    NII   2     0
extra      agent   Limit    3    NII   2     4
Exit 0
06/direct PASS Extra | direct Limit NII chats 0 | agent Limit NII chats 4
```

</details>

<details>
<summary>ChatGPT Codex · direct · command, result and text</summary>

![ChatGPT Codex. Both routes make three decisions and try NII, with two actual reads. Direct C# makes no client calls. The agent makes four.](runs/direct-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build -- direct
Case       route   answer   dec  tools reads chats   (N note, I inventory)
explicit   direct  Digital  2    N     1     0
explicit   agent   Digital  2    N     1     2
unclear    direct  Ask      3    NI    2     0
unclear    agent   Ask      3    NI    2     3
extra      direct  Limit    3    NII   2     0
extra      agent   Limit    3    NII   2     4
Exit 0
06/direct PASS Extra | direct Limit NII chats 0 | agent Limit NII chats 4
```

</details>

## What text is available on the next run?

Both variants use the same agent and client for two runs. The client projects only user messages. Continuing one conversation preserves the first word. A new conversation drops it. The self-contained second prompt succeeds on both. Choose a fresh session for an independent caller. History adds input and can carry a detail across a boundary where it no longer belongs. Saved is the scripted acknowledgement. It proves no durable write.

`dotnet run -c Release --no-build -- messages`

![On the follow-up Room? the same session supplies Cedar and the new question. The fresh session supplies just Room? and the script asks for context.](runs/messages.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Second prompt   session  user messages at client   reply   chats
Room?           same     Cedar + Room?             Cedar   2
Room?           fresh    Room?                     Ask     2
Cedar           same     Cedar + Cedar             Saved   2
Cedar           fresh    Cedar                     Saved   2
```

</details>

<details>
<summary>Claude Code · messages · command, result and text</summary>

![Claude Code. On the follow-up Room? the same session supplies Cedar and the new question. The fresh session supplies just Room? and the script asks for context.](runs/messages-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build -- messages
Second prompt   session  user messages at client   reply   chats
Room?           same     Cedar + Room?             Cedar   2
Room?           fresh    Room?                     Ask     2
Cedar           same     Cedar + Cedar             Saved   2
Cedar           fresh    Cedar                     Saved   2
Exit 0
06/messages PASS Room? | same Cedar | fresh Ask | chats 2 each
```

</details>

<details>
<summary>ChatGPT Codex · messages · command, result and text</summary>

![ChatGPT Codex. On the follow-up Room? the same session supplies Cedar and the new question. The fresh session supplies just Room? and the script asks for context.](runs/messages-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build -- messages
Second prompt   session  user messages at client   reply   chats
Room?           same     Cedar + Room?             Cedar   2
Room?           fresh    Room?                     Ask     2
Cedar           same     Cedar + Cedar             Saved   2
Cedar           fresh    Cedar                     Saved   2
Exit 0
06/messages PASS Room? | same Cedar | fresh Ask | chats 2 each
```

</details>

## Can an observer see a rejected invocation?

A and G name the audit and permission callbacks. Plus is entry and minus is exit. Stop short-circuits without calling the next delegate. On this pinned function middleware path, Use(Gate).Use(Audit) puts audit outside. The ordinary case records both callbacks around one read. The denial shows why a counter placed inside admission can report zero even though a request arrived. An outer audit still cannot prove a read. Check the directory independently.

`dotnet run -c Release --no-build -- middleware`

![With audit outside the gate a denial is observed once. With the gate outside it is invisible to that audit. Both paths read nothing.](runs/middleware.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Rule    outer   observed   tool reads   trace              reply
allow   audit   1          1            A+ G+ G- A-        Digital
allow   gate    1          1            G+ A+ A- G-        Digital
deny    audit   1          0            A+ stop A-         Limit
deny    gate    0          0            stop               Limit
```

</details>

<details>
<summary>Claude Code · middleware · command, result and text</summary>

![Claude Code. With audit outside the gate a denial is observed once. With the gate outside it is invisible to that audit. Both paths read nothing.](runs/middleware-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build -- middleware
Rule    outer   observed   tool reads   trace              reply
allow   audit   1          1            A+ G+ G- A-        Digital
allow   gate    1          1            G+ A+ A- G-        Digital
deny    audit   1          0            A+ stop A-         Limit
deny    gate    0          0            stop               Limit
Exit 0
06/middleware PASS Denied | outer audit observed 1 | outer gate observed 0 | reads 0
```

</details>

<details>
<summary>ChatGPT Codex · middleware · command, result and text</summary>

![ChatGPT Codex. With audit outside the gate a denial is observed once. With the gate outside it is invisible to that audit. Both paths read nothing.](runs/middleware-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build -- middleware
Rule    outer   observed   tool reads   trace              reply
allow   audit   1          1            A+ G+ G- A-        Digital
allow   gate    1          1            G+ A+ A- G-        Digital
deny    audit   1          0            A+ stop A-         Limit
deny    gate    0          0            stop               Limit
Exit 0
06/middleware PASS Denied | outer audit observed 1 | outer gate observed 0 | reads 0
```

</details>

## Exercise. How much work does one fewer read save?

The only change in the first two pairs is the read limit. Both attempt NI. A limit of one refuses inventory, with a fixed stop response on the third client entry. A limit of two lets that entry choose Ask from the inventory. The third pair checks that a one-read run can still finish successfully. Compare your prediction with the [worked solution](Solution.md).

`dotnet run -c Release --no-build -- exercise`

![The unclear note with one read returns Limit instead of Ask. The agent still needs three client entries. A clear note fits in one read.](runs/exercise.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Case       route   answer   dec  tools reads chats   (N note, I inventory)
one read   direct  Limit    2    NI    1     0
one read   agent   Limit    2    NI    1     3
two reads  direct  Ask      3    NI    2     0
two reads  agent   Ask      3    NI    2     3
one clear  direct  Digital  2    N     1     0
one clear  agent   Digital  2    N     1     2
```

</details>

<details>
<summary>Claude Code · exercise · command, result and text</summary>

![Claude Code. The unclear note with one read returns Limit instead of Ask. The agent still needs three client entries. A clear note fits in one read.](runs/exercise-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build -- exercise
Case       route   answer   dec  tools reads chats   (N note, I inventory)
one read   direct  Limit    2    NI    1     0
one read   agent   Limit    2    NI    1     3
two reads  direct  Ask      3    NI    2     0
two reads  agent   Ask      3    NI    2     3
one clear  direct  Digital  2    N     1     0
one clear  agent   Digital  2    N     1     2
Exit 0
06/exercise PASS One read Limit chats 3 | two reads Ask chats 3
```

</details>

<details>
<summary>ChatGPT Codex · exercise · command, result and text</summary>

![ChatGPT Codex. The unclear note with one read returns Limit instead of Ask. The agent still needs three client entries. A clear note fits in one read.](runs/exercise-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build -- exercise
Case       route   answer   dec  tools reads chats   (N note, I inventory)
one read   direct  Limit    2    NI    1     0
one read   agent   Limit    2    NI    1     3
two reads  direct  Ask      3    NI    2     0
two reads  agent   Ask      3    NI    2     3
one clear  direct  Digital  2    N     1     0
one clear  agent   Digital  2    N     1     2
Exit 0
06/exercise PASS One read Limit chats 3 | two reads Ask chats 3
```

</details>

## Round 06. Count successful reads over three sessions

This is the separate prediction fixture. Every session makes exactly two attempts, even after a refusal. The allowance accepts at most three reads over its lifetime. There is no repeated-source rule. The first session ties. The third has exhausted the shared object before it begins. Done ends the script and says nothing about access. The recorded predictions were scored before this replay.

`dotnet run -c Release --no-build -- round`

![Shared allowance grants two, one and zero reads. Fresh targets grant two in each session. The difference is three.](runs/round.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Session     shared reads    fresh reads    attempts each
1           2               2              2
2           1               2              2
3           0               2              2
Shared 3 | fresh 6 | extra 3
```

</details>

<details>
<summary>Claude Code · round · command, result and text</summary>

![Claude Code. Shared allowance grants two, one and zero reads. Fresh targets grant two in each session. The difference is three.](runs/round-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build -- round
Session     shared reads    fresh reads    attempts each
1           2               2              2
2           1               2              2
3           0               2              2
Shared 3 | fresh 6 | extra 3
Exit 0
06/round PASS Shared 3 | fresh 6 | extra 3
```

</details>

<details>
<summary>ChatGPT Codex · round · command, result and text</summary>

![ChatGPT Codex. Shared allowance grants two, one and zero reads. Fresh targets grant two in each session. The difference is three.](runs/round-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build -- round
Session     shared reads    fresh reads    attempts each
1           2               2              2
2           1               2              2
3           0               2              2
Shared 3 | fresh 6 | extra 3
Exit 0
06/round PASS Shared 3 | fresh 6 | extra 3
```

</details>

## Which counter sees a hidden retry?

The five numbers are logical turns, charged units, endpoint sends, tool entries and directory reads. The endpoint times out on send one. The retry returns a proposal if it gets through. A charge outside RetryOnce pays for both sends. Moving the same check directly in front of the endpoint stops send two. At cap two, both finish, with different charged totals. The outer count is a useful turn metric when that is the actual unit.

`dotnet run -c Release --no-build -- order`

![One timeout and a cap of one give two sends and one tool read with an outer counter. Counting inside the retry gives one send and no tool read.](runs/order.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Counter position | answer turns/charged/sends/tools/reads
Case             outside retry           inside retry
normal cap 1     Digital 1/1/1/1/1       Digital 1/1/1/1/1
timeout cap 1    Digital 1/1/2/1/1       Limit 1/1/1/0/0
timeout cap 2    Digital 1/1/2/1/1       Digital 1/2/2/1/1
```

</details>

<details>
<summary>Claude Code · order · command, result and text</summary>

![Claude Code. One timeout and a cap of one give two sends and one tool read with an outer counter. Counting inside the retry gives one send and no tool read.](runs/order-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build -- order
Counter position | answer turns/charged/sends/tools/reads
Case             outside retry           inside retry
normal cap 1     Digital 1/1/1/1/1       Digital 1/1/1/1/1
timeout cap 1    Digital 1/1/2/1/1       Limit 1/1/1/0/0
timeout cap 2    Digital 1/1/2/1/1       Digital 1/2/2/1/1
Exit 0
06/order PASS timeout cap 1 Digital 1/1/2/1/1 Limit 1/1/1/0/0
```

</details>

<details>
<summary>ChatGPT Codex · order · command, result and text</summary>

![ChatGPT Codex. One timeout and a cap of one give two sends and one tool read with an outer counter. Counting inside the retry gives one send and no tool read.](runs/order-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build -- order
Counter position | answer turns/charged/sends/tools/reads
Case             outside retry           inside retry
normal cap 1     Digital 1/1/1/1/1       Digital 1/1/1/1/1
timeout cap 1    Digital 1/1/2/1/1       Limit 1/1/1/0/0
timeout cap 2    Digital 1/1/2/1/1       Digital 1/2/2/1/1
Exit 0
06/order PASS timeout cap 1 Digital 1/1/2/1/1 Limit 1/1/1/0/0
```

</details>

## A second send can mean two different things

A timeout produces no tool request in this fixture. A second model decision can request the same unchanged S7 note under another call identifier. Both guards see the same two requests. Only the one that recognizes the same resource stops before rereading it. This single-resource shortcut is valid for a fixed note in one run. It would hide a legitimate refresh of a changed record.

`dotnet run -c Release --no-build -- repeat`

![A model retry still reads S7 once. A repeated tool request enters twice. The duplicate check reduces two reads to one.](runs/repeat.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Same S7 note   turns/sends   allow repeat       guard    (tools/reads)
normal         1/1           Digital 1/1        Digital 1/1
model retry    1/2           Digital 1/1        Digital 1/1
repeat tool    2/2           Digital 2/2        Duplicate 2/1
both           2/3           Digital 2/2        Duplicate 2/1
```

</details>

<details>
<summary>Claude Code · repeat · command, result and text</summary>

![Claude Code. A model retry still reads S7 once. A repeated tool request enters twice. The duplicate check reduces two reads to one.](runs/repeat-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build -- repeat
Same S7 note   turns/sends   allow repeat       guard    (tools/reads)
normal         1/1           Digital 1/1        Digital 1/1
model retry    1/2           Digital 1/1        Digital 1/1
repeat tool    2/2           Digital 2/2        Duplicate 2/1
both           2/3           Digital 2/2        Duplicate 2/1
Exit 0
06/repeat PASS repeat tool 2/2 Digital 2/2 Duplicate 2/1
```

</details>

<details>
<summary>ChatGPT Codex · repeat · command, result and text</summary>

![ChatGPT Codex. A model retry still reads S7 once. A repeated tool request enters twice. The duplicate check reduces two reads to one.](runs/repeat-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build -- repeat
Same S7 note   turns/sends   allow repeat       guard    (tools/reads)
normal         1/1           Digital 1/1        Digital 1/1
model retry    1/2           Digital 1/1        Digital 1/1
repeat tool    2/2           Digital 2/2        Duplicate 2/1
both           2/3           Digital 2/2        Duplicate 2/1
Exit 0
06/repeat PASS repeat tool 2/2 Digital 2/2 Duplicate 2/1
```

</details>

## Does cancellation give the next caller a slot?

The first send signals entry, then waits. Only then can the second try. A zero-wait semaphore refuses excess work immediately. A finally block returns the acquired permit. The third send probes for a leak after completion. A strictly serial caller gets the same result without the gate. The gate has no queue and gives no fairness guarantee. The schedule controls overlap without timing a network.

`dotnet run -c Release --no-build -- capacity`

![The ungated peak is two in each overlap. One permit holds it at one, returns Busy and admits the later probe after success, fault or cancellation.](runs/capacity.png)

<details>
<summary>Direct execution and transcript</summary>

```text
First exit    no gate          one permit       (second/peak/probe)
serial        Sent/1/Sent      Sent/1/Sent
success       Sent/2/Sent      Busy/1/Sent
fault         Sent/2/Sent      Busy/1/Sent
cancel        Sent/2/Sent      Busy/1/Sent
```

</details>

<details>
<summary>Claude Code · capacity · command, result and text</summary>

![Claude Code. The ungated peak is two in each overlap. One permit holds it at one, returns Busy and admits the later probe after success, fault or cancellation.](runs/capacity-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build -- capacity
First exit    no gate          one permit       (second/peak/probe)
serial        Sent/1/Sent      Sent/1/Sent
success       Sent/2/Sent      Busy/1/Sent
fault         Sent/2/Sent      Busy/1/Sent
cancel        Sent/2/Sent      Busy/1/Sent
Exit 0
06/capacity PASS cancel Sent/2/Sent Busy/1/Sent
```

</details>

<details>
<summary>ChatGPT Codex · capacity · command, result and text</summary>

![ChatGPT Codex. The ungated peak is two in each overlap. One permit holds it at one, returns Busy and admits the later probe after success, fault or cancellation.](runs/capacity-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build -- capacity
First exit    no gate          one permit       (second/peak/probe)
serial        Sent/1/Sent      Sent/1/Sent
success       Sent/2/Sent      Busy/1/Sent
fault         Sent/2/Sent      Busy/1/Sent
cancel        Sent/2/Sent      Busy/1/Sent
Exit 0
06/capacity PASS cancel Sent/2/Sent Busy/1/Sent
```

</details>

## A ten-millisecond deadline on a two-attempt run

All times are synthetic and count only endpoint work. A four-millisecond retry fits the four remaining milliseconds. A five-millisecond retry starts but misses the shared deadline. If the first send uses all ten, the quota layer rejects another send before it starts. The reset variant answers more requests while exceeding the stated total. Nothing in this fixture aborts an actual remote operation.

`dotnet run -c Release --no-build -- deadline`

![After a six-millisecond timeout the five-millisecond retry succeeds at eleven with a reset timer. One shared deadline stops at ten with no read.](runs/deadline.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Synthetic ms    reset per send        one deadline    (ms/sends/reads)
0 + 5           Digital 5/1/1         Digital 5/1/1
6 + 4           Digital 10/2/1        Digital 10/2/1
6 + 5           Digital 11/2/1        Late 10/2/0
10 + 1          Digital 11/2/1        Late 10/1/0
```

</details>

<details>
<summary>Claude Code · deadline · command, result and text</summary>

![Claude Code. After a six-millisecond timeout the five-millisecond retry succeeds at eleven with a reset timer. One shared deadline stops at ten with no read.](runs/deadline-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build -- deadline
Synthetic ms    reset per send        one deadline    (ms/sends/reads)
0 + 5           Digital 5/1/1         Digital 5/1/1
6 + 4           Digital 10/2/1        Digital 10/2/1
6 + 5           Digital 11/2/1        Late 10/2/0
10 + 1          Digital 11/2/1        Late 10/1/0
Exit 0
06/deadline PASS 6 + 5 Digital 11/2/1 Late 10/2/0
```

</details>

<details>
<summary>ChatGPT Codex · deadline · command, result and text</summary>

![ChatGPT Codex. After a six-millisecond timeout the five-millisecond retry succeeds at eleven with a reset timer. One shared deadline stops at ten with no read.](runs/deadline-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build -- deadline
Synthetic ms    reset per send        one deadline    (ms/sends/reads)
0 + 5           Digital 5/1/1         Digital 5/1/1
6 + 4           Digital 10/2/1        Digital 10/2/1
6 + 5           Digital 11/2/1        Late 10/2/0
10 + 1          Digital 11/2/1        Late 10/1/0
Exit 0
06/deadline PASS 6 + 5 Digital 11/2/1 Late 10/2/0
```

</details>

## When does a new session get an old proposal?

The host caches a proposed inspection under an immutable key. Equal values hit even in a new key object. The short key wrongly shares a proposal across B, version two or East. A changed task misses in either dictionary. Partitioning costs entries and reuse. A task-only cache has a narrower use when the other dimensions truly cannot vary. No case in this table dispatches a tool.

`dotnet run -c Release --no-build -- keys`

![A task-only key returns Cedar across a caller, tool version or scope change. The four-field key misses in every changed dimension.](runs/keys.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Next session      task only    full key    (proposal, no dispatch)
same inputs       Cedar        Cedar
caller B          Cedar        miss
tool v2           Cedar        miss
scope East        Cedar        miss
new task          miss         miss
```

</details>

<details>
<summary>Claude Code · keys · command, result and text</summary>

![Claude Code. A task-only key returns Cedar across a caller, tool version or scope change. The four-field key misses in every changed dimension.](runs/keys-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build -- keys
Next session      task only    full key    (proposal, no dispatch)
same inputs       Cedar        Cedar
caller B          Cedar        miss
tool v2           Cedar        miss
scope East        Cedar        miss
new task          miss         miss
Exit 0
06/keys PASS caller B Cedar miss
```

</details>

<details>
<summary>ChatGPT Codex · keys · command, result and text</summary>

![ChatGPT Codex. A task-only key returns Cedar across a caller, tool version or scope change. The four-field key misses in every changed dimension.](runs/keys-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build -- keys
Next session      task only    full key    (proposal, no dispatch)
same inputs       Cedar        Cedar
caller B          Cedar        miss
tool v2           Cedar        miss
scope East        Cedar        miss
new task          miss         miss
Exit 0
06/keys PASS caller B Cedar miss
```

</details>

## Can a valid key outlive a grant?

Both paths see a proposal that was valid at insertion. Neither caller nor tool version changes. The grant or available allowance can still change. A combined failure retains both flags. ZeroSteps describes the one synthetic record. It is no evidence that access was still permitted. Rechecking has a cost and still requires a service-side decision if authority can change between the check and the read.

`dotnet run -c Release --no-build -- recheck`

![On an exact cache hit the trusting path reads after revocation. Checking current authority stops at Revoked with no read.](runs/recheck.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Same key hit       trust hit     verify now    (reply/reads)
still allowed      ZeroSteps/1   ZeroSteps/1
access revoked     ZeroSteps/1   Revoked/0
no reads left      ZeroSteps/1   Spent/0
lost both          ZeroSteps/1   Revoked, Spent/0
```

</details>

<details>
<summary>Claude Code · recheck · command, result and text</summary>

![Claude Code. On an exact cache hit the trusting path reads after revocation. Checking current authority stops at Revoked with no read.](runs/recheck-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build -- recheck
Same key hit       trust hit     verify now    (reply/reads)
still allowed      ZeroSteps/1   ZeroSteps/1
access revoked     ZeroSteps/1   Revoked/0
no reads left      ZeroSteps/1   Spent/0
lost both          ZeroSteps/1   Revoked, Spent/0
Exit 0
06/recheck PASS access revoked ZeroSteps/1 Revoked/0
```

</details>

<details>
<summary>ChatGPT Codex · recheck · command, result and text</summary>

![ChatGPT Codex. On an exact cache hit the trusting path reads after revocation. Checking current authority stops at Revoked with no read.](runs/recheck-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build -- recheck
Same key hit       trust hit     verify now    (reply/reads)
still allowed      ZeroSteps/1   ZeroSteps/1
access revoked     ZeroSteps/1   Revoked/0
no reads left      ZeroSteps/1   Spent/0
lost both          ZeroSteps/1   Revoked, Spent/0
Exit 0
06/recheck PASS access revoked ZeroSteps/1 Revoked/0
```

</details>

## What fact lets a reviewer change its proposal?

The task asks about a step-free route to Cedar. A lift listing is insufficient. Only a sole NeedRoute fault earns a revision. Without feedback the script repeats its initial choice. Given the fault it asks for the route record. The valid control needs no correction and the wrong room gets no second chance. This measures an explicit branch in a script. It does not estimate model self-correction rates.

`dotnet run -c Release --no-build -- critique`

![Self-review repeats the lift proposal. After the C# verifier names NeedRoute the same script requests the route and reads once.](runs/critique.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Proposal      self-review     C# feedback     (reply/revisions/reads)
Cedar Route   ZeroSteps/0/1   ZeroSteps/0/1
Cedar Lift    NeedRoute/1/0   ZeroSteps/1/1
Birch Route   WrongRoom/0/0   WrongRoom/0/0
```

</details>

<details>
<summary>Claude Code · critique · command, result and text</summary>

![Claude Code. Self-review repeats the lift proposal. After the C# verifier names NeedRoute the same script requests the route and reads once.](runs/critique-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build -- critique
Proposal      self-review     C# feedback     (reply/revisions/reads)
Cedar Route   ZeroSteps/0/1   ZeroSteps/0/1
Cedar Lift    NeedRoute/1/0   ZeroSteps/1/1
Birch Route   WrongRoom/0/0   WrongRoom/0/0
Exit 0
06/critique PASS Cedar Lift NeedRoute/1/0 ZeroSteps/1/1
```

</details>

<details>
<summary>ChatGPT Codex · critique · command, result and text</summary>

![ChatGPT Codex. Self-review repeats the lift proposal. After the C# verifier names NeedRoute the same script requests the route and reads once.](runs/critique-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build -- critique
Proposal      self-review     C# feedback     (reply/revisions/reads)
Cedar Route   ZeroSteps/0/1   ZeroSteps/0/1
Cedar Lift    NeedRoute/1/0   ZeroSteps/1/1
Birch Route   WrongRoom/0/0   WrongRoom/0/0
Exit 0
06/critique PASS Cedar Lift NeedRoute/1/0 ZeroSteps/1/1
```

</details>

## A repair can fix the source and change the room

A revision replaces Lift with Route. One variant also changes the room. Two keep Cedar but lose a grant or a read. Checking only the original fault approves all three. The host deliberately uses the complete verdict for dispatch so the weaker review can be observed without granting access. The valid correction alone reads once. A new revision would consume another chance, which the exercise does not offer.

`dotnet run -c Release --no-build -- repair`

![Changing to Birch Route passes the original rule alone. The full check rejects WrongRoom. The host performs zero reads.](runs/repair.png)

<details>
<summary>Direct execution and transcript</summary>

```text
Cedar Lift + one revision. Check the failed rule or every rule.
Revision       failed only       all rules     final host/reads
Cedar Route    Pass              Pass          ZeroSteps/1
Birch Route    Pass              WrongRoom     WrongRoom/0
lost grant     Pass              Revoked       Revoked/0
spent read     Pass              Spent         Spent/0
```

</details>

<details>
<summary>Claude Code · repair · command, result and text</summary>

![Claude Code. Changing to Birch Route passes the original rule alone. The full check rejects WrongRoom. The host performs zero reads.](runs/repair-claude.png)

```text
Claude Code  2.1.335    |    Bash / tool_result
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build -- repair
Cedar Lift + one revision. Check the failed rule or every rule.
Revision       failed only       all rules     final host/reads
Cedar Route    Pass              Pass          ZeroSteps/1
Birch Route    Pass              WrongRoom     WrongRoom/0
lost grant     Pass              Revoked       Revoked/0
spent read     Pass              Spent         Spent/0
Exit 0
06/repair PASS Birch Route Pass WrongRoom WrongRoom/0
```

</details>

<details>
<summary>ChatGPT Codex · repair · command, result and text</summary>

![ChatGPT Codex. Changing to Birch Route passes the original rule alone. The full check rejects WrongRoom. The host performs zero reads.](runs/repair-codex.png)

```text
Codex  0.180.0-alpha.5.1    |    command_execution
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
[chapters/06-FrameworkRoute] dotnet run -c Release --no-build -- repair
Cedar Lift + one revision. Check the failed rule or every rule.
Revision       failed only       all rules     final host/reads
Cedar Route    Pass              Pass          ZeroSteps/1
Birch Route    Pass              WrongRoom     WrongRoom/0
lost grant     Pass              Revoked       Revoked/0
spent read     Pass              Spent         Spent/0
Exit 0
06/repair PASS Birch Route Pass WrongRoom WrongRoom/0
```

</details>
