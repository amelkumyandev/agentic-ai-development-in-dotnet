# Chapter 6. Does a fresh agent session reset a tool?

Two runs ask the same question about the same note. Each run may read once. A new agent session has been created for the second question. Predict how many times its tool will open the note.

[Chapter 6 project](README.md) · [Worked solution](Solution.md) · [Scoring rules](../../Contest.md)

## Claude Code vs. ChatGPT Codex · Round 06

Set aside the two-run starter. In this round, track the remaining allowance after each pair of attempts. A refusal still occupies a place in the attempt log.

**Play before looking.** The client makes two tool attempts in each of three sessions. A tool allows at most three reads over its lifetime. Is session three served under a shared lifetime (A yes, B no)? How many more reads succeed if each session gets a fresh tool?

<details>
<summary>Reveal the two answers and running score</summary>

| Claude Code ‒ Opus 5.6 | ChatGPT Codex ‒ GPT-6.3 Astra | Required answer |
| --- | --- | --- |
| B 3 | B 3 | B 3 |

The shared tool grants two reads and then one. Independent tools grant six, three more than the shared tool.

Claude Code has 7 of 7 points. ChatGPT Codex has 7 of 7 points. Keep a separate score for yourself. Award yourself one point only if both the decision and the number match. The [contest rules and recorded sheets](../../Contest.md) explain how to check your answers.

</details>

## Reproduce the C# comparison

Use PowerShell 7.3 or later at the repository root. The first command prepares the Release build and runs the starter. The second runs the comparisons locally. The last two preview the separate subscription requests. Review [the setup and limits](../../AgentRuns.md) before adding `-Live` to either preview.

```powershell
pwsh -NoProfile -File Verify.ps1 -Chapter 6
pwsh -NoProfile -File tools/Run-Comparisons.ps1 -Chapter 6 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Claude -Chapter 6 -Full
pwsh -NoProfile -File tools/Invoke-BookAgent.ps1 -Agent Codex -Chapter 6 -Full
```

The [tested project](https://github.com/amelkumyandev/agentic-ai-development-in-dotnet/tree/d5d04c0f9747ceef63d06aef2acead2dfcf3d993/chapters/06-FrameworkRoute) ran on Windows x64 with SDK 11.0.101, net11.0, .NET 11.0.1 and C# 15. Run individual commands in this project folder. Start a new process to reset the fixture.

See [setup, code and reset instructions](README.md). Each run creates new local state. Each case checks the decisions and effects it claims. Check the first mismatching decision, call or read, even when the final answers agree.

### What the two clients ran

[Model identifiers and limits](../../AgentRuns.md#what-the-model-labels-establish) · [All comparisons](../../Comparisons.md)

Claude Code ‒ Opus 5.6 (client 2.1.335) and ChatGPT Codex ‒ GPT-6.3 Astra (client 0.180.0-alpha.5.1) each ran the same chapter command. We explicitly selected `high` effort in both clients. The shared label cannot establish equal reasoning budgets. The application uses local test data. A successful run earns no prediction points.

The Windows viewer shows recorded command events. Paired views select one result per case. The direct and client captures below include the full case output. A pass means the program reproduced the expected behavior, including deliberate failures. If a result differs, compare the command and exit status first, then find the first output line that diverges.

![Both clients ran the six board cases and the retry counter comparison.](runs/paired.png)

*Both clients · first group* · [Read both client results as text](runs/paired.txt)

![Both clients ran the repeat, capacity, deadline, cache and repair comparisons.](runs/paired-advanced.png)

*Both clients · advanced cases* · [Read both client results as text](runs/paired-advanced.txt)

## What did a new session inherit?

The note explicitly names a digital board. Both branches start a new agent, client and conversation for each request. Only the delegate target differs. One object remembers its first note and has spent its one-read allowance. Its second call enters the tool but opens nothing. The fresh target can spend its own read. The counts are changes within each session. Keep a shared allowance if the policy really spans requests. Creating a new conversation cannot choose that policy for you.

`dotnet run -c Release --no-build`

![In session two the shared tool returns Limit with no read. A fresh target reads once and returns Digital. Both take two chat calls.](runs/default.png)

*Direct run · default · exit 0* · [Command and result](runs/default.txt)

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
<summary>Claude Code ‒ Opus 5.6 · default · command, result and text</summary>

![Claude Code ‒ Opus 5.6. In session two the shared tool returns Limit with no read. A fresh target reads once and returns Digital. Both take two chat calls.](runs/default-claude.png)

*Claude Code ‒ Opus 5.6 · default · exit 0* · [Command and result](runs/default-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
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
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · default · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. In session two the shared tool returns Limit with no read. A fresh target reads once and returns Digital. Both take two chat calls.](runs/default-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · default · exit 0* · [Command and result](runs/default-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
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

*Direct run · direct · exit 0* · [Command and result](runs/direct.txt)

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
<summary>Claude Code ‒ Opus 5.6 · direct · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Both routes make three decisions and try NII, with two actual reads. Direct C# makes no client calls. The agent makes four.](runs/direct-claude.png)

*Claude Code ‒ Opus 5.6 · direct · exit 0* · [Command and result](runs/direct-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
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
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · direct · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Both routes make three decisions and try NII, with two actual reads. Direct C# makes no client calls. The agent makes four.](runs/direct-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · direct · exit 0* · [Command and result](runs/direct-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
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

*Direct run · messages · exit 0* · [Command and result](runs/messages.txt)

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
<summary>Claude Code ‒ Opus 5.6 · messages · command, result and text</summary>

![Claude Code ‒ Opus 5.6. On the follow-up Room? the same session supplies Cedar and the new question. The fresh session supplies just Room? and the script asks for context.](runs/messages-claude.png)

*Claude Code ‒ Opus 5.6 · messages · exit 0* · [Command and result](runs/messages-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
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
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · messages · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. On the follow-up Room? the same session supplies Cedar and the new question. The fresh session supplies just Room? and the script asks for context.](runs/messages-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · messages · exit 0* · [Command and result](runs/messages-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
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

*Direct run · middleware · exit 0* · [Command and result](runs/middleware.txt)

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
<summary>Claude Code ‒ Opus 5.6 · middleware · command, result and text</summary>

![Claude Code ‒ Opus 5.6. With audit outside the gate a denial is observed once. With the gate outside it is invisible to that audit. Both paths read nothing.](runs/middleware-claude.png)

*Claude Code ‒ Opus 5.6 · middleware · exit 0* · [Command and result](runs/middleware-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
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
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · middleware · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. With audit outside the gate a denial is observed once. With the gate outside it is invisible to that audit. Both paths read nothing.](runs/middleware-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · middleware · exit 0* · [Command and result](runs/middleware-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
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

*Direct run · exercise · exit 0* · [Command and result](runs/exercise.txt)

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
<summary>Claude Code ‒ Opus 5.6 · exercise · command, result and text</summary>

![Claude Code ‒ Opus 5.6. The unclear note with one read returns Limit instead of Ask. The agent still needs three client entries. A clear note fits in one read.](runs/exercise-claude.png)

*Claude Code ‒ Opus 5.6 · exercise · exit 0* · [Command and result](runs/exercise-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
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
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · exercise · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. The unclear note with one read returns Limit instead of Ask. The agent still needs three client entries. A clear note fits in one read.](runs/exercise-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · exercise · exit 0* · [Command and result](runs/exercise-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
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

This is the separate prediction fixture. Every session makes exactly two attempts, even after a refusal. The allowance accepts at most three reads over its lifetime. There is no repeated-source rule. The first session ties. The third has exhausted the shared object before it begins. Done ends the script and says nothing about access. Only your prediction counts toward your score.

`dotnet run -c Release --no-build -- round`

![Shared allowance grants two, one and zero reads. Fresh targets grant two in each session. The difference is three.](runs/round.png)

*Direct run · round · exit 0* · [Command and result](runs/round.txt)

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
<summary>Claude Code ‒ Opus 5.6 · round · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Shared allowance grants two, one and zero reads. Fresh targets grant two in each session. The difference is three.](runs/round-claude.png)

*Claude Code ‒ Opus 5.6 · round · exit 0* · [Command and result](runs/round-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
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
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · round · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Shared allowance grants two, one and zero reads. Fresh targets grant two in each session. The difference is three.](runs/round-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · round · exit 0* · [Command and result](runs/round-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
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

*Direct run · order · exit 0* · [Command and result](runs/order.txt)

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
<summary>Claude Code ‒ Opus 5.6 · order · command, result and text</summary>

![Claude Code ‒ Opus 5.6. One timeout and a cap of one give two sends and one tool read with an outer counter. Counting inside the retry gives one send and no tool read.](runs/order-claude.png)

*Claude Code ‒ Opus 5.6 · order · exit 0* · [Command and result](runs/order-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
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
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · order · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. One timeout and a cap of one give two sends and one tool read with an outer counter. Counting inside the retry gives one send and no tool read.](runs/order-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · order · exit 0* · [Command and result](runs/order-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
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

*Direct run · repeat · exit 0* · [Command and result](runs/repeat.txt)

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
<summary>Claude Code ‒ Opus 5.6 · repeat · command, result and text</summary>

![Claude Code ‒ Opus 5.6. A model retry still reads S7 once. A repeated tool request enters twice. The duplicate check reduces two reads to one.](runs/repeat-claude.png)

*Claude Code ‒ Opus 5.6 · repeat · exit 0* · [Command and result](runs/repeat-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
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
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · repeat · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. A model retry still reads S7 once. A repeated tool request enters twice. The duplicate check reduces two reads to one.](runs/repeat-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · repeat · exit 0* · [Command and result](runs/repeat-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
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

*Direct run · capacity · exit 0* · [Command and result](runs/capacity.txt)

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
<summary>Claude Code ‒ Opus 5.6 · capacity · command, result and text</summary>

![Claude Code ‒ Opus 5.6. The ungated peak is two in each overlap. One permit holds it at one, returns Busy and admits the later probe after success, fault or cancellation.](runs/capacity-claude.png)

*Claude Code ‒ Opus 5.6 · capacity · exit 0* · [Command and result](runs/capacity-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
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
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · capacity · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. The ungated peak is two in each overlap. One permit holds it at one, returns Busy and admits the later probe after success, fault or cancellation.](runs/capacity-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · capacity · exit 0* · [Command and result](runs/capacity-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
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

All times are synthetic and count only endpoint work. In the [deadline trace](runs/deadline.txt), read each tuple as milliseconds, sends and successful reads. At `6 + 4` the retry fits exactly and yields one read. At `6 + 5` the same two sends yield zero reads under the shared deadline. At `10 + 1` the second send never starts. Both failures say `Late` at ten milliseconds. Only the send count distinguishes where the host stopped. The reset variant answers more requests while exceeding the stated total. Nothing in this fixture aborts an actual remote operation.

`dotnet run -c Release --no-build -- deadline`

![After a six-millisecond timeout the five-millisecond retry succeeds at eleven with a reset timer. One shared deadline stops at ten with no read.](runs/deadline.png)

*Direct run · deadline · exit 0* · [Command and result](runs/deadline.txt)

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
<summary>Claude Code ‒ Opus 5.6 · deadline · command, result and text</summary>

![Claude Code ‒ Opus 5.6. After a six-millisecond timeout the five-millisecond retry succeeds at eleven with a reset timer. One shared deadline stops at ten with no read.](runs/deadline-claude.png)

*Claude Code ‒ Opus 5.6 · deadline · exit 0* · [Command and result](runs/deadline-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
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
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · deadline · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. After a six-millisecond timeout the five-millisecond retry succeeds at eleven with a reset timer. One shared deadline stops at ten with no read.](runs/deadline-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · deadline · exit 0* · [Command and result](runs/deadline-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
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

*Direct run · keys · exit 0* · [Command and result](runs/keys.txt)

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
<summary>Claude Code ‒ Opus 5.6 · keys · command, result and text</summary>

![Claude Code ‒ Opus 5.6. A task-only key returns Cedar across a caller, tool version or scope change. The four-field key misses in every changed dimension.](runs/keys-claude.png)

*Claude Code ‒ Opus 5.6 · keys · exit 0* · [Command and result](runs/keys-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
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
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · keys · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. A task-only key returns Cedar across a caller, tool version or scope change. The four-field key misses in every changed dimension.](runs/keys-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · keys · exit 0* · [Command and result](runs/keys-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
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

*Direct run · recheck · exit 0* · [Command and result](runs/recheck.txt)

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
<summary>Claude Code ‒ Opus 5.6 · recheck · command, result and text</summary>

![Claude Code ‒ Opus 5.6. On an exact cache hit the trusting path reads after revocation. Checking current authority stops at Revoked with no read.](runs/recheck-claude.png)

*Claude Code ‒ Opus 5.6 · recheck · exit 0* · [Command and result](runs/recheck-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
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
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · recheck · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. On an exact cache hit the trusting path reads after revocation. Checking current authority stops at Revoked with no read.](runs/recheck-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · recheck · exit 0* · [Command and result](runs/recheck-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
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

*Direct run · critique · exit 0* · [Command and result](runs/critique.txt)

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
<summary>Claude Code ‒ Opus 5.6 · critique · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Self-review repeats the lift proposal. After the C# verifier names NeedRoute the same script requests the route and reads once.](runs/critique-claude.png)

*Claude Code ‒ Opus 5.6 · critique · exit 0* · [Command and result](runs/critique-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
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
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · critique · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Self-review repeats the lift proposal. After the C# verifier names NeedRoute the same script requests the route and reads once.](runs/critique-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · critique · exit 0* · [Command and result](runs/critique-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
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

*Direct run · repair · exit 0* · [Command and result](runs/repair.txt)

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
<summary>Claude Code ‒ Opus 5.6 · repair · command, result and text</summary>

![Claude Code ‒ Opus 5.6. Changing to Birch Route passes the original rule alone. The full check rejects WrongRoom. The host performs zero reads.](runs/repair-claude.png)

*Claude Code ‒ Opus 5.6 · repair · exit 0* · [Command and result](runs/repair-claude.txt)

```text
Claude Code · Opus 5.6    |    Bash / tool_result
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
<summary>ChatGPT Codex ‒ GPT-6.3 Astra · repair · command, result and text</summary>

![ChatGPT Codex ‒ GPT-6.3 Astra. Changing to Birch Route passes the original rule alone. The full check rejects WrongRoom. The host performs zero reads.](runs/repair-codex.png)

*ChatGPT Codex ‒ GPT-6.3 Astra · repair · exit 0* · [Command and result](runs/repair-codex.txt)

```text
ChatGPT Codex · GPT-6.3 Astra    |    command_execution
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

[Play Round 07](../07-DirectoryBridge/Comparison.md) · [Back to the project](README.md)
